

using MySql.Data.MySqlClient;
using NTPS5.BsnsOps.Model;
using S5NTP.ErrorPublisher;
using System.Data;
using System.Text;
using System.Transactions;

namespace S5NTP.DBManagement
{
    /*
     * RD 07/25/2023
     * Removed conDBString and cmddb check for null and empty --
        Used using during creation of connection_string and creation of sqlcommand.
     * */
    public class S5NTPDBMngt
    {
        private string conDBString;
        private ApplicationDefaults _appDflts;
        public enum IsnLevel : int
        {
            ReadCommited = 1,
            Snapshot = 2,
            Serializable = 3,
            ReadUncommitted = 4,
            RepeatableRead = 5

        };
        S5NTPErrorPublisher errorpublish;
        public S5NTPDBMngt(ApplicationDefaults configuration)
        {
            _appDflts = configuration;
            conDBString = Convert.ToString(_appDflts.ConnectionStrings.DBConnection);
            errorpublish = new S5NTPErrorPublisher(configuration);
        }

        /// <summary>
        /// Executes single sps ...

        /// </summary>
        public DataSet DBTransact(string spName, string spParams, MySql.Data.MySqlClient.MySqlCommand cmdDB1, IsnLevel IsnLeve2)
        {
            MySql.Data.MySqlClient.MySqlConnection? conDB = null;
            MySql.Data.MySqlClient.MySqlCommand? cmdDB = null;
            DataSet dstDB;
            //MySqlCommand resetCMD=null;
            DataSet dstDBret = new DataSet();
            dstDB = new DataSet();
            MySqlDataAdapter darDB = new MySqlDataAdapter();
            string[] arrdbkey;
            Boolean comitTransaction = true;
            TransactionOptions options = new TransactionOptions();
            int retryCount = 0;
            int maxRetries = 3;
            switch (IsnLeve2)
            {

                case IsnLevel.ReadCommited:
                    options.IsolationLevel = System.Transactions.IsolationLevel.ReadCommitted;
                    break;
                case IsnLevel.Snapshot:
                    options.IsolationLevel = System.Transactions.IsolationLevel.Snapshot;
                    break;
                case IsnLevel.Serializable:
                    options.IsolationLevel = System.Transactions.IsolationLevel.Serializable;
                    break;
                case IsnLevel.RepeatableRead:
                    options.IsolationLevel = System.Transactions.IsolationLevel.RepeatableRead;
                    break;
                case IsnLevel.ReadUncommitted:
                    options.IsolationLevel = System.Transactions.IsolationLevel.ReadUncommitted;
                    break;
            }

            //TransactionScope ts = new TransactionScope(TransactionScopeOption.Required, options);

            using (TransactionScope ts = new TransactionScope(TransactionScopeOption.Required, options))
            {
                try
                {
                    TimeSpan timeout = TimeSpan.FromSeconds(Convert.ToDouble(_appDflts.TimeOut));


                    options.Timeout = timeout;
                    arrdbkey = spName.Split(".".ToCharArray());

                    if (BlnGetSPCheck(arrdbkey[1], _appDflts.NONTRNSCPSPS) == true)
                    {
                        using (TransactionScope ts2 = new TransactionScope(TransactionScopeOption.Suppress))
                        {
                            using (conDB = new MySqlConnection(conDBString))
                            {
                                using (cmdDB = new MySqlCommand())
                                {

                                    cmdDB.CommandType = CommandType.StoredProcedure;
                                    cmdDB.CommandTimeout = Convert.ToInt32(_appDflts.TimeOut);
                                    cmdDB.CommandText = arrdbkey[1];



                                    for (int ipcount = 0; ipcount < cmdDB1.Parameters.Count; ipcount++)
                                    {
                                        cmdDB.Parameters.Add(cmdDB1.Parameters[ipcount].ParameterName, cmdDB1.Parameters[ipcount].MySqlDbType);
                                        cmdDB.Parameters[ipcount].Value = cmdDB1.Parameters[ipcount].Value;

                                    }

                                    //conDB.Open();
                                    while (retryCount <= maxRetries)
                                    {
                                        try
                                        {
                                            if (retryCount == 0)
                                            {
                                                conDB.Open();
                                                cmdDB.Connection = conDB;
                                            }


                                            try
                                            {
                                                darDB.SelectCommand = cmdDB;
                                                try
                                                {
                                                    dstDB = new DataSet();
                                                    darDB.Fill(dstDB);
                                                }
                                                catch (Exception excsqlDB)
                                                {
                                                    dstDB = errorpublish.ErrorPublish(excsqlDB, "", " SP-Name:" + spName + " + ", false);  /// user id and class name to be decided !
                                                    //end
                                                    retryCount = 4;
                                                }

                                            }
                                            catch (Exception excsqlDB)
                                            {
                                                ts.Dispose();
                                                dstDB = errorpublish.ErrorPublish(excsqlDB, "", " SP-Name:" + spName + " + ", false);  /// user id and class name to be decided !
                                                //end
                                                retryCount = 4;
                                            }
                                            for (int inti = 0; inti < dstDB.Tables.Count; inti++)
                                            {
                                                if (dstDB.Tables[inti].Rows.Count > 0)
                                                {
                                                    if (dstDB.Tables[inti].Rows[0][0].ToString() != "0")
                                                    {
                                                        //if (dstDB.Tables[inti].Columns.Count > 1)
                                                        //{
                                                        //    //errormessage = dstDB.Tables[inti].Rows[0][1].ToString();  //roll back on -2 
                                                        //    //if ((errormessage != "-2") && (errormessage.Trim().Length > 0))
                                                        //    //{
                                                        //    //    dstDB.Tables[inti].Rows[0][1] = errormessage;
                                                        //    //}
                                                        //}
                                                        if (dstDB.Tables[inti].Rows[0][0].ToString() == "-2") //roll back on -2 
                                                        {
                                                            comitTransaction = false;
                                                            break;
                                                        }
                                                    }

                                                }
                                            }

                                            //****************************************************************************
                                            if (comitTransaction)
                                            {
                                                ts.Complete();

                                                retryCount = 4;
                                            }

                                            conDB.Close();
                                            conDB.Dispose();

                                        }
                                        catch (MySqlException excsqlDB)
                                        {
                                            dstDB = errorpublish.ErrorPublish(excsqlDB, "", " SP-Name:" + spName + " + ", false);  /// user id and class name to be decided !
                                            // 1213 - Deadlock
                                            // 1205 - Lock wait timeout
                                            // 2006 - Server connection closed
                                            // 2013 - Lost connection during query
                                            // 2055 - Lost connection at handshake
                                            // 1040 - Too many connections
                                            if (excsqlDB.Number == 1213 || excsqlDB.Number == 1205 || excsqlDB.Number == 2006 || excsqlDB.Number == 2013 || excsqlDB.Number == 2055 || excsqlDB.Number == 1040)
                                            {
                                                dstDB = errorpublish.ErrorPublish(excsqlDB, "", "Retry SP-Name:" + spName + " + " + retryCount.ToString(), false);
                                                darDB = new MySqlDataAdapter();
                                                dstDB = new DataSet();
                                                retryCount++;
                                            }
                                            else
                                            {
                                                retryCount = 4;
                                            }

                                            //end
                                        }

                                    }
                                    //conDB.Close();
                                }
                            }
                        }
                    }
                    else
                    {
                        using (conDB = new MySqlConnection(conDBString))
                        {
                            using (cmdDB = new MySqlCommand())
                            {

                                cmdDB.CommandType = CommandType.StoredProcedure;
                                cmdDB.CommandTimeout = Convert.ToInt32(_appDflts.TimeOut);
                                cmdDB.CommandText = arrdbkey[1];

                                for (int ipcount = 0; ipcount < cmdDB1.Parameters.Count; ipcount++)
                                {
                                    cmdDB.Parameters.Add(cmdDB1.Parameters[ipcount].ParameterName, cmdDB1.Parameters[ipcount].MySqlDbType);
                                    cmdDB.Parameters[ipcount].Value = cmdDB1.Parameters[ipcount].Value;

                                }

                                //conDB.Open();
                                while (retryCount <= maxRetries)
                                {
                                    try
                                    {
                                        if (retryCount == 0)
                                        {
                                            conDB.Open();
                                            cmdDB.Connection = conDB;
                                        }
                                        darDB.SelectCommand = cmdDB;
                                        try
                                        {
                                            dstDB = new DataSet();
                                            darDB.Fill(dstDB);
                                        }
                                        catch (Exception excsqlDB)
                                        {
                                            //ts.Dispose();
                                            dstDB = errorpublish.ErrorPublish(excsqlDB, "", " SP-Name:" + spName + " + ", false);  /// user id and class name to be decided !
                                            //end
                                            retryCount = 4;
                                        }

                                        for (int inti = 0; inti < dstDB.Tables.Count; inti++)
                                        {
                                            if (dstDB.Tables[inti].Rows.Count > 0)
                                            {
                                                if (dstDB.Tables[inti].Rows[0][0].ToString() != "0")
                                                {
                                                    //if (dstDB.Tables[inti].Columns.Count > 1)
                                                    //{
                                                    //    //errormessage = dstDB.Tables[inti].Rows[0][1].ToString();  //roll back on -2 
                                                    //    //if ((errormessage != "-2") && (errormessage.Trim().Length > 0))
                                                    //    //{
                                                    //    //    dstDB.Tables[inti].Rows[0][1] = errormessage;
                                                    //    //}
                                                    //}
                                                    if (dstDB.Tables[inti].Rows[0][0].ToString() == "-2") //roll back on -2 
                                                    {
                                                        comitTransaction = false;
                                                        break;
                                                    }
                                                }

                                            }
                                        }

                                        //****************************************************************************
                                        if (comitTransaction)
                                        {
                                            ts.Complete();

                                            retryCount = 4;
                                        }
                                    }
                                    catch (MySqlException excsqlDB)
                                    {
                                        //ts.Dispose();
                                        dstDB = errorpublish.ErrorPublish(excsqlDB, "", " SP-Name:" + spName + " + ", false);  /// user id and class name to be decided !
                                        // 1213 - Deadlock
                                        // 1205 - Lock wait timeout
                                        // 2006 - Server connection closed
                                        // 2013 - Lost connection during query
                                        // 2055 - Lost connection at handshake
                                        // 1040 - Too many connections
                                        if (excsqlDB.Number == 1213 || excsqlDB.Number == 1205 || excsqlDB.Number == 2006 || excsqlDB.Number == 2013 || excsqlDB.Number == 2055 || excsqlDB.Number == 1040)
                                        {
                                            dstDB = errorpublish.ErrorPublish(excsqlDB, "", "Retry SP-Name:" + spName + " + " + retryCount.ToString(), false);
                                            darDB = new MySqlDataAdapter();
                                            dstDB = new DataSet();
                                            Task.Delay(100).ConfigureAwait(continueOnCapturedContext: false);
                                            retryCount++;
                                        }
                                        else
                                        {
                                            retryCount = 4;
                                        }

                                        //end
                                    }

                                }
                                //conDB.Close();
                            }
                        }
                    }
                }

                catch (MySqlException excsqlDB)
                {
                    //ts.Dispose();
                    dstDB = errorpublish.ErrorPublish(excsqlDB, "", " SP-Name:" + spName + " + ", false);  /// user id and class name to be decided !
                    //end
                }

                catch (TransactionAbortedException ex)
                {
                    dstDB = errorpublish.ErrorPublish(ex, "", " SP-Name:" + spName + " + ", false);
                }
                catch (ApplicationException ex)
                {
                    dstDB = errorpublish.ErrorPublish(ex, "", " SP-Name:" + spName + " + ", false);
                }
                /*end*/

                catch (Exception excDB)
                {
                    //ts.Dispose();
                    dstDB = errorpublish.ErrorPublish(excDB, "", " SP-Name:" + spName + " + ", false); /// user id and class name to be decided !
                }
                finally
                {
                    ts.Dispose();
                }
            }

            return dstDB;
        }

        /// <summary>
        /// Executes multiple sps at one go...

        /// </summary>


        public async Task<DataSet> DBTransactAsync(string spName, string spParams, MySql.Data.MySqlClient.MySqlCommand cmdDB1, IsnLevel IsnLeve2)
        {
            MySql.Data.MySqlClient.MySqlConnection? conDB = null;
            MySql.Data.MySqlClient.MySqlCommand? cmdDB = null;
            DataSet dstDB;
            //MySqlCommand resetCMD=null;
            DataSet dstDBret = new DataSet();
            dstDB = new DataSet();
            MySqlDataAdapter darDB = new MySqlDataAdapter();
            string[] arrdbkey;
            Boolean comitTransaction = true;
            TransactionOptions options = new TransactionOptions();
            int retryCount = 0;
            int maxRetries = 3;
            switch (IsnLeve2)
            {

                case IsnLevel.ReadCommited:
                    options.IsolationLevel = System.Transactions.IsolationLevel.ReadCommitted;
                    break;
                case IsnLevel.Snapshot:
                    options.IsolationLevel = System.Transactions.IsolationLevel.Snapshot;
                    break;
                case IsnLevel.Serializable:
                    options.IsolationLevel = System.Transactions.IsolationLevel.Serializable;
                    break;
                case IsnLevel.RepeatableRead:
                    options.IsolationLevel = System.Transactions.IsolationLevel.RepeatableRead;
                    break;
                case IsnLevel.ReadUncommitted:
                    options.IsolationLevel = System.Transactions.IsolationLevel.ReadUncommitted;
                    break;
            }

            //TransactionScope ts = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            try
            {
                TimeSpan timeout = TimeSpan.FromSeconds(Convert.ToDouble(_appDflts.TimeOut));


                options.Timeout = timeout;
                arrdbkey = spName.Split(".".ToCharArray());

                using (conDB = new MySqlConnection(conDBString))
                {
                    using (cmdDB = new MySqlCommand())
                    {

                        cmdDB.CommandType = CommandType.StoredProcedure;
                        cmdDB.CommandTimeout = 300;// Convert.ToInt32(_appDflts.TimeOut);
                        cmdDB.CommandText = arrdbkey[1];

                        for (int ipcount = 0; ipcount < cmdDB1.Parameters.Count; ipcount++)
                        {
                            cmdDB.Parameters.Add(cmdDB1.Parameters[ipcount].ParameterName, cmdDB1.Parameters[ipcount].MySqlDbType);
                            cmdDB.Parameters[ipcount].Value = cmdDB1.Parameters[ipcount].Value;
                        }

                        //conDB.Open();
                        while (retryCount <= maxRetries)
                        {
                            try
                            {
                                if (retryCount == 0)
                                {
                                    await conDB.OpenAsync();
                                    cmdDB.Connection = conDB;
                                }

                                try
                                {
                                    darDB.SelectCommand = cmdDB;
                                    await darDB.FillAsync(dstDB);
                                }
                                catch (Exception excsqlDB)
                                {
                                    //ts.Dispose();
                                    dstDB = errorpublish.ErrorPublish(excsqlDB, "", " SP-Name:" + spName + " + ", false);  /// user id and class name to be decided !
                                    //end
                                }
                                //conDB.Close();
                                //conDB.Dispose();
                                //for (int inti = 0; inti < dstDB.Tables.Count; inti++)
                                //{
                                //    if (dstDB.Tables[inti].Rows.Count > 0)
                                //    {
                                //        if (dstDB.Tables[inti].Rows[0][0].ToString() != "0")
                                //        {
                                //            //if (dstDB.Tables[inti].Columns.Count > 1)
                                //            //{
                                //            //    //errormessage = dstDB.Tables[inti].Rows[0][1].ToString();  //roll back on -2 
                                //            //    //if ((errormessage != "-2") && (errormessage.Trim().Length > 0))
                                //            //    //{
                                //            //    //    dstDB.Tables[inti].Rows[0][1] = errormessage;
                                //            //    //}
                                //            //}
                                //            //if (dstDB.Tables[inti].Rows[0][0].ToString() == "-2") //roll back on -2 
                                //            //{
                                //            //    comitTransaction = false;
                                //            //    break;
                                //            //}
                                //        }

                                //    }
                                //}

                                //****************************************************************************
                                if (comitTransaction)
                                {
                                    //ts.Complete();

                                    retryCount = 4;
                                }
                            }
                            catch (MySqlException excsqlDB)
                            {
                                //ts.Dispose();
                                dstDB = errorpublish.ErrorPublish(excsqlDB, "", " SP-Name:" + spName + " + ", false);  /// user id and class name to be decided !
                                // 1213 - Deadlock
                                // 1205 - Lock wait timeout
                                // 2006 - Server connection closed
                                // 2013 - Lost connection during query
                                // 2055 - Lost connection at handshake
                                // 1040 - Too many connections
                                if (excsqlDB.Number == 1213 || excsqlDB.Number == 1205 || excsqlDB.Number == 2006 || excsqlDB.Number == 2013 || excsqlDB.Number == 2055 || excsqlDB.Number == 1040)
                                {
                                    dstDB = errorpublish.ErrorPublish(excsqlDB, "", "Retry SP-Name:" + spName + " + " + retryCount.ToString(), false);
                                    darDB = new MySqlDataAdapter();
                                    dstDB = new DataSet();
                                    Task.Delay(100).ConfigureAwait(continueOnCapturedContext: false);
                                    retryCount++;
                                }
                                else
                                {
                                    retryCount = 4;
                                }

                                //end
                            }

                        }
                        conDB.Close();
                    }
                }
            }

            catch (MySqlException excsqlDB)
            {
                //ts.Dispose();
                dstDB = errorpublish.ErrorPublish(excsqlDB, "", " SP-Name:" + spName + " + ", false);  /// user id and class name to be decided !
                //end
            }

            catch (TransactionAbortedException ex)
            {
                dstDB = errorpublish.ErrorPublish(ex, "", " SP-Name:" + spName + " + ", false);
            }
            catch (ApplicationException ex)
            {
                dstDB = errorpublish.ErrorPublish(ex, "", " SP-Name:" + spName + " + ", false);
            }
            /*end*/

            catch (Exception excDB)
            {
                //ts.Dispose();
                dstDB = errorpublish.ErrorPublish(excDB, "", " SP-Name:" + spName + " + ", false); /// user id and class name to be decided !
            }
            finally
            {
                //ts.Dispose();
            }

            return dstDB;
        }

        public DataSet DBTransact(string[] spName, string[] spParams, MySqlCommand[] cmdDB2, IsnLevel IsnLeve2)
        {

            MySqlConnection conDB = null;
            MySqlCommand cmdDB = null;
            DataSet dstDB;
            DataSet dstDBret = new DataSet();
            //MySqlCommand resetCMD=null;

            dstDB = new DataSet();
            MySqlDataAdapter darDB = new MySqlDataAdapter();
            string[] arrdbkey;
            Boolean comitTransaction = true;
            TransactionOptions options = new TransactionOptions();
            TimeSpan timeout = TimeSpan.FromSeconds(Convert.ToDouble(_appDflts.TimeOut));
            string spName1 = string.Empty;

            options.Timeout = timeout;

            switch (IsnLeve2)
            {

                case IsnLevel.ReadCommited:
                    options.IsolationLevel = System.Transactions.IsolationLevel.ReadCommitted;
                    break;
                case IsnLevel.Snapshot:
                    options.IsolationLevel = System.Transactions.IsolationLevel.Snapshot;
                    break;
                case IsnLevel.Serializable:
                    options.IsolationLevel = System.Transactions.IsolationLevel.Serializable;
                    break;
            }

            //TransactionScope ts = new TransactionScope(TransactionScopeOption.Required, options);

            try
            {
                string colSeperator = ((char)195).ToString();
                string rowSeperator = ((char)196).ToString();
                char[] paramColSeperator = colSeperator.ToCharArray();
                char[] paramRowSeperator = rowSeperator.ToCharArray();
                List<DataTable> lstdt = new List<DataTable>();
                string spParams1;
                int intblcontr = 0;
                TransactionScope ts;
                conDB = new MySqlConnection(conDBString);
                using (ts = new TransactionScope(TransactionScopeOption.Required, options))
                {
                    for (int int_i = 0; int_i < spName.GetLength(0); int_i++)
                    {
                        //conDBString = Convert.ToString(_appDflts.ConnectionStrings.DBConnection);                                                             

                        spName1 = spName[int_i].ToString();
                        spParams1 = spParams[int_i].ToString();
                        arrdbkey = spName1.Split(".".ToCharArray());
                        //using ( ts = new TransactionScope(TransactionScopeOption.Required))
                        //{
                        if (BlnGetSPCheck(arrdbkey[1], _appDflts.NONTRNSCPSPS) == true)
                        {
                            using (TransactionScope ts2 = new TransactionScope(TransactionScopeOption.Suppress))
                            {
                                using (cmdDB = new MySqlCommand())
                                {
                                    MySqlCommand cmdDB1 = cmdDB2[int_i];
                                    cmdDB.CommandType = CommandType.StoredProcedure;
                                    cmdDB.CommandTimeout = Convert.ToInt32(_appDflts.TimeOut);
                                    cmdDB.CommandText = arrdbkey[1];

                                    for (int ipcount = 0; ipcount < cmdDB1.Parameters.Count; ipcount++)
                                    {
                                        cmdDB.Parameters.Add(cmdDB1.Parameters[ipcount].ParameterName, cmdDB1.Parameters[ipcount].MySqlDbType);
                                        cmdDB.Parameters[ipcount].Value = cmdDB1.Parameters[ipcount].Value;

                                    }

                                    conDB.Open();
                                    cmdDB.Connection = conDB;

                                    try
                                    {
                                        darDB.SelectCommand = cmdDB;
                                        if (darDB is not null)
                                            darDB.Fill(dstDB);
                                        conDB.Close();
                                    }
                                    catch (MySqlException excsqlDB)
                                    {
                                        //ts.Dispose();
                                        dstDB = errorpublish.ErrorPublish(excsqlDB, "", " SP-Name:" + spName1 + "");  /// user id and class name to be decided !
                                    }
                                    catch (Exception excsqlDB)
                                    {
                                        //ts.Dispose();
                                        dstDB = errorpublish.ErrorPublish(excsqlDB, "", " SP-Name:" + spName1 + "");  /// user id and class name to be decided !
                                    }
                                }
                            }
                        }
                        else
                        {
                            //using (TransactionScope ts3 =   new TransactionScope(TransactionScopeOption.RequiresNew, options))
                            //{
                            using (cmdDB = new MySqlCommand())
                            {
                                MySqlCommand cmdDB1 = cmdDB2[int_i];
                                cmdDB.CommandType = CommandType.StoredProcedure;
                                cmdDB.CommandTimeout = Convert.ToInt32(_appDflts.TimeOut);
                                cmdDB.CommandText = arrdbkey[1];

                                for (int ipcount = 0; ipcount < cmdDB1.Parameters.Count; ipcount++)
                                {
                                    cmdDB.Parameters.Add(cmdDB1.Parameters[ipcount].ParameterName, cmdDB1.Parameters[ipcount].MySqlDbType);
                                    cmdDB.Parameters[ipcount].Value = cmdDB1.Parameters[ipcount].Value;

                                }

                                conDB.Open();
                                cmdDB.Connection = conDB;

                                try
                                {
                                    darDB.SelectCommand = cmdDB;
                                    if (darDB is not null)
                                        darDB.Fill(dstDB);
                                    conDB.Close();
                                }
                                catch (MySqlException excsqlDB)
                                {
                                    //ts3.Dispose();
                                    dstDB = errorpublish.ErrorPublish(excsqlDB, "", " SP-Name:" + spName1 + "");  /// user id and class name to be decided !
                                }
                                catch (Exception excsqlDB)
                                {
                                    //ts3.Dispose();
                                    dstDB = errorpublish.ErrorPublish(excsqlDB, "", " SP-Name:" + spName1 + "");  /// user id and class name to be decided !
                                }
                                for (int inti = 0; inti < dstDB.Tables.Count; inti++)
                                {
                                    DataTable dt = new DataTable();

                                    if (dstDB.Tables[inti].Rows.Count > 0)
                                    {
                                        if (dstDB.Tables[inti].Rows[0][0].ToString() != "0")
                                        {
                                            if (dstDB.Tables[inti].Columns.Count > 1)
                                            {
                                                //errormessage = dstDB.Tables[inti].Rows[0][1].ToString();
                                                //if ((errormessage != "-2") && (errormessage.Trim().Length > 0))  //roll back on -2 
                                                //{
                                                //    dstDB.Tables[inti].Rows[0][1] = errormessage;
                                                //}
                                                dt = dstDB.Tables[inti];
                                                lstdt.Add(dt);
                                            }
                                            if (dstDB.Tables[inti].Rows[0][0].ToString() == "-2")//roll back on -2 
                                            {
                                                comitTransaction = false;
                                                break;
                                            }
                                        }
                                        else
                                        {
                                            dt = dstDB.Tables[inti];
                                            lstdt.Add(dt);
                                        }
                                    }
                                }

                                //****************************************************************************     
                            }
                            //****************************************************************************

                            //}

                            dstDB = new DataSet();

                            foreach (DataTable dtsing in lstdt)
                            {
                                DataTable dtcp = dtsing.Copy();
                                intblcontr++;
                                dtcp.TableName = "table " + intblcontr.ToString();
                                dstDBret.Tables.Add(dtcp);
                            }
                            lstdt = new List<DataTable>();

                        }


                    }
                    if (comitTransaction)
                    {
                        ts.Complete();

                    }

                }

            }

            catch (MySqlException excsqlDB)
            {
                //ts.Dispose();
                dstDB = errorpublish.ErrorPublish(excsqlDB, "", " SP-Name:" + spName1 + "");  /// user id and class name to be decided !
            }

            /*/04/05/2017 to handle system.null reference*
                                   Start */
            catch (TransactionAbortedException ex)
            {
                dstDB = errorpublish.ErrorPublish(ex, "", " SP-Name:" + spName1 + "");
            }
            catch (ApplicationException ex)
            {
                dstDB = errorpublish.ErrorPublish(ex, "", " SP-Name:" + spName1 + "");
            }
            /*end*/

            catch (Exception excDB)
            {
                //ts.Dispose();
                dstDB = errorpublish.ErrorPublish(excDB, "", " SP-Name:" + spName1 + "");  /// user id and class name to be decided !
            }
            finally
            {
                //conDB.Close();
                //ts.Dispose();
            }

            return dstDBret;
        }


        public async Task<DataSet> DBTransactAsync(string[] spName, string[] spParams, MySqlCommand[] cmdDB2, IsnLevel IsnLeve2)
        {

            MySqlConnection conDB = null;
            MySqlCommand cmdDB = null;
            DataSet dstDB;
            DataSet dstDBret = new DataSet();
            //MySqlCommand resetCMD=null;

            dstDB = new DataSet();
            MySqlDataAdapter darDB = new MySqlDataAdapter();
            string[] arrdbkey;
            Boolean comitTransaction = true;
            TransactionOptions options = new TransactionOptions();
            TimeSpan timeout = TimeSpan.FromSeconds(Convert.ToDouble(_appDflts.TimeOut));
            string spName1 = string.Empty;

            options.Timeout = timeout;

            switch (IsnLeve2)
            {

                case IsnLevel.ReadCommited:
                    options.IsolationLevel = System.Transactions.IsolationLevel.ReadCommitted;
                    break;
                case IsnLevel.Snapshot:
                    options.IsolationLevel = System.Transactions.IsolationLevel.Snapshot;
                    break;
                case IsnLevel.Serializable:
                    options.IsolationLevel = System.Transactions.IsolationLevel.Serializable;
                    break;
            }

            TransactionScope ts = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            try
            {
                string colSeperator = ((char)195).ToString();
                string rowSeperator = ((char)196).ToString();
                char[] paramColSeperator = colSeperator.ToCharArray();
                char[] paramRowSeperator = rowSeperator.ToCharArray();
                List<DataTable> lstdt = new List<DataTable>();
                string spParams1;
                int intblcontr = 0;


                for (int int_i = 0; int_i < spName.GetLength(0); int_i++)
                {

                    using (conDB = new MySqlConnection(conDBString))
                    {
                        spName1 = spName[int_i].ToString();
                        spParams1 = spParams[int_i].ToString();
                        arrdbkey = spName1.Split(".".ToCharArray());

                        using (cmdDB = new MySqlCommand())
                        {
                            MySqlCommand cmdDB1 = cmdDB2[int_i];
                            cmdDB.CommandType = CommandType.StoredProcedure;
                            cmdDB.CommandText = arrdbkey[1];

                            for (int ipcount = 0; ipcount < cmdDB1.Parameters.Count; ipcount++)
                            {
                                cmdDB.Parameters.Add(cmdDB1.Parameters[ipcount].ParameterName, cmdDB1.Parameters[ipcount].MySqlDbType);
                                cmdDB.Parameters[ipcount].Value = cmdDB1.Parameters[ipcount].Value;

                            }

                            //conDB.Open();
                            await conDB.OpenAsync();
                            cmdDB.Connection = conDB;
                            darDB.SelectCommand = cmdDB;
                            await darDB.FillAsync(dstDB);
                            conDB.Close();
                            for (int inti = 0; inti < dstDB.Tables.Count; inti++)
                            {
                                DataTable dt = new DataTable();

                                if (dstDB.Tables[inti].Rows.Count > 0)
                                {
                                    if (dstDB.Tables[inti].Rows[0][0].ToString() != "0")
                                    {
                                        if (dstDB.Tables[inti].Columns.Count > 1)
                                        {
                                            //errormessage = dstDB.Tables[inti].Rows[0][1].ToString();
                                            //if ((errormessage != "-2") && (errormessage.Trim().Length > 0))  //roll back on -2 
                                            //{
                                            //    dstDB.Tables[inti].Rows[0][1] = errormessage;
                                            //}
                                            dt = dstDB.Tables[inti];
                                            lstdt.Add(dt);
                                        }
                                        if (dstDB.Tables[inti].Rows[0][0].ToString() == "-2")//roll back on -2 
                                        {
                                            comitTransaction = false;
                                            break;
                                        }
                                    }
                                    else
                                    {
                                        dt = dstDB.Tables[inti];
                                        lstdt.Add(dt);
                                    }
                                }
                            }
                            dstDB = new DataSet();

                            foreach (DataTable dtsing in lstdt)
                            {
                                DataTable dtcp = dtsing.Copy();
                                intblcontr++;
                                dtcp.TableName = "table " + intblcontr.ToString();
                                dstDBret.Tables.Add(dtcp);
                            }
                            lstdt = new List<DataTable>();
                            //****************************************************************************     
                        }
                    }
                }
                //****************************************************************************
                //if (comitTransaction)
                //{
                //    //ts.Complete();

                //}
            }

            catch (MySqlException excsqlDB)
            {
                //ts.Dispose();
                dstDB = errorpublish.ErrorPublish(excsqlDB, "", " SP-Name:" + spName1 + "");  /// user id and class name to be decided !
            }

            /*/04/05/2017 to handle system.null reference*
                                   Start */
            catch (TransactionAbortedException ex)
            {
                dstDB = errorpublish.ErrorPublish(ex, "", "");
            }
            catch (ApplicationException ex)
            {
                dstDB = errorpublish.ErrorPublish(ex, "", "");
            }
            /*end*/

            catch (Exception excDB)
            {
                //ts.Dispose();
                dstDB = errorpublish.ErrorPublish(excDB, "", ""); /// user id and class name to be decided !
            }
            finally
            {
                //ts.Dispose();
            }

            return dstDBret;
        }

        /// <summary>
        /// Executes dynamic sqls

        /// </summary>

        public DataSet DBTransact(StringBuilder sCommand, IsnLevel IsnLeve2)
        {

            MySqlConnection conDB = null;
            MySqlCommand cmdDB = null;
            DataSet dstDB;
            //MySqlCommand resetCMD=null;

            dstDB = new DataSet();
            MySqlDataAdapter darDB = new MySqlDataAdapter();

            TimeSpan timeout = TimeSpan.FromSeconds(Convert.ToDouble(_appDflts.TimeOut));

            try
            {

                using (conDB = new MySqlConnection(conDBString))
                {
                    using (cmdDB = new MySqlCommand())
                    {
                        cmdDB.Connection = conDB;
                        cmdDB.CommandType = CommandType.Text;
                        cmdDB.CommandTimeout = Convert.ToInt32(_appDflts.TimeOut);
                        conDB.Open();

                        cmdDB.CommandText = sCommand.ToString();
                        //cmdDB.ExecuteNonQuery();
                        darDB.SelectCommand = cmdDB;
                        darDB.Fill(dstDB);

                        conDB.Close();
                    }
                }

            }

            catch (MySqlException excsqlDB)
            {

                dstDB = errorpublish.ErrorPublish(excsqlDB, "", "");  /// user id and class name to be decided !

            }


            catch (TransactionAbortedException ex)
            {
                dstDB = errorpublish.ErrorPublish(ex, "", "");
            }
            catch (ApplicationException ex)
            {
                dstDB = errorpublish.ErrorPublish(ex, "", "");
            }

            catch (Exception excDB)
            {

                dstDB = errorpublish.ErrorPublish(excDB, "", ""); /// user id and class name to be decided !

            }

            return dstDB;
        }
        public DBRetModel.Comretvalues DBTransactAsync(StringBuilder sCommand, bool blnexqry, IsnLevel IsnLeve2)  //EXECUTE NON QUERY! RD 15/04/2017
        {

            MySqlConnection conDB = null;
            MySqlCommand cmdDB = null;
            int intret = 0;
            //MySqlCommand resetCMD=null;
            DataSet dstDB = new DataSet();
            DBRetModel.Comretvalues cmret = new DBRetModel.Comretvalues();
            MySqlDataAdapter darDB = new MySqlDataAdapter();

            TimeSpan timeout = TimeSpan.FromSeconds(Convert.ToDouble(_appDflts.TimeOut));

            try
            {

                using (conDB = new MySqlConnection(conDBString))
                {
                    using (cmdDB = new MySqlCommand())
                    {
                        cmdDB.Connection = conDB;
                        cmdDB.CommandType = CommandType.Text;
                        cmdDB.CommandTimeout = Convert.ToInt32(_appDflts.TimeOut);
                        conDB.Open();

                        cmdDB.CommandText = sCommand.ToString();
                        intret = cmdDB.ExecuteNonQuery();

                        conDB.Close();
                        cmret.Comm_ErrorDesc = intret.ToString();
                    }
                }
            }

            catch (MySqlException excsqlDB)
            {
                dstDB = errorpublish.ErrorPublish(excsqlDB, "", "");  /// user id and class name to be decided !

            }


            catch (TransactionAbortedException ex)
            {
                dstDB = errorpublish.ErrorPublish(ex, "", "");
            }
            catch (ApplicationException ex)
            {
                dstDB = errorpublish.ErrorPublish(ex, "", "");
            }
            /*end*/
            catch (Exception excDB)
            {
                dstDB = errorpublish.ErrorPublish(excDB, "", ""); /// user id and class name to be decided !
            }


            return cmret;
        }


        public async Task<DBRetModel.Comretvalues> DBTransact(StringBuilder sCommand, bool blnexqry, IsnLevel IsnLeve2)  //EXECUTE NON QUERY! RD 15/04/2017
        {

            MySqlConnection conDB = null;
            MySqlCommand cmdDB = null;
            int intret = 0;
            //MySqlCommand resetCMD=null;
            DataSet dstDB = new DataSet();
            DBRetModel.Comretvalues cmret = new DBRetModel.Comretvalues();
            MySqlDataAdapter darDB = new MySqlDataAdapter();

            TimeSpan timeout = TimeSpan.FromSeconds(Convert.ToDouble(_appDflts.TimeOut));

            try
            {

                using (conDB = new MySqlConnection(conDBString))
                {
                    using (cmdDB = new MySqlCommand())
                    {
                        cmdDB.Connection = conDB;
                        cmdDB.CommandType = CommandType.Text;
                        cmdDB.CommandTimeout = Convert.ToInt32(_appDflts.TimeOut);
                        await conDB.OpenAsync();

                        cmdDB.CommandText = sCommand.ToString();
                        intret = await cmdDB.ExecuteNonQueryAsync();

                        conDB.Close();
                        cmret.Comm_ErrorDesc = intret.ToString();
                    }
                }
            }

            catch (MySqlException excsqlDB)
            {
                dstDB = errorpublish.ErrorPublish(excsqlDB, "", "");  /// user id and class name to be decided !

            }


            catch (TransactionAbortedException ex)
            {
                dstDB = errorpublish.ErrorPublish(ex, "", "");
            }
            catch (ApplicationException ex)
            {
                dstDB = errorpublish.ErrorPublish(ex, "", "");
            }
            /*end*/
            catch (Exception excDB)
            {
                dstDB = errorpublish.ErrorPublish(excDB, "", ""); /// user id and class name to be decided !
            }


            return cmret;
        }
        /*        
           <summary>
           RD -- 15/05/2025
           Check to see if stored procedure sent to be executed does not require Transaaction.
           </summary> 
       */
        private bool BlnGetSPCheck(string strspname, string? spclSps)
        {
            bool blnret = false;
            List<string> lstspstrng = new List<string>();
            if (strspname.Substring(0, 3).ToLower() == "get")
            {
                blnret = true;
            }
            else if (SPSpecialCaseforGet(spclSps)?.Count > 0)
            {
                if (lstspstrng.Contains(strspname.ToLower()))
                {
                    blnret = true;
                }
            }
            return blnret;
        }

        /*        
        </summary>
        RD -- 15/05/2025
        Check for special cases -- to bypass Transaction Scope -- 
        </summary> 
        */
        private List<string> SPSpecialCaseforGet(string? spclSps)
        {
            List<string> lstspstrng = new List<string>();
            if (spclSps != null)
            {
                lstspstrng = spclSps.Split(',').Select(s => s.ToLower()).ToList();
            }
            return lstspstrng;
        }
        private db_connection getConnection()
        {

            return new db_connection
            {
                //connection_string = config.GetSection("AppSettings").GetSection("mongo.connection_string").Value,
                // db = config.GetSection("AppSettings").GetSection("mongo.db").Value,
            };



        }

    }
    class db_connection
    {
        public string connection_string { get; set; }
        public string db { get; set; }
    }
}
