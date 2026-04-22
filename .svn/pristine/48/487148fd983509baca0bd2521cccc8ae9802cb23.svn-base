using System;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.IO.Compression;
using System.Text;

namespace S5NTP.ErrorPublisher
{
    #region CustomisedErrorHandler
    /// <summary>
    /// Locate the text file on given path and write the error init. 
    /// </summary>
    internal class CustomisedErrorHandler
    {
        /// <summary>
        /// Locate the text file on given path and write the error init. 
        /// </summary>
        /// 

        string ERPath = "";
        //static Random random = new Random();
        static readonly object localLock = new object(); // intra-process lock
        static readonly string globalMutexName = "Global\\ELogFileArchiveLock"; // must start with "Global\\" for cross-process
        public CustomisedErrorHandler()
        {
            ERPath = ConfigurationManager.AppSettings[ErrPath.ErrPathValue];
        }

        private void ArchiveAndClearFile(string filePath)
        {
            try
            {
                string directory = Path.GetDirectoryName(filePath);
                string fileName = Path.GetFileNameWithoutExtension(filePath);
                string zipPath = Path.Combine(directory, $"{fileName}_{DateTime.Now:yyyyMMdd_HHmmss}.zip");

                using (FileStream zipStream = new FileStream(zipPath, FileMode.Create))
                using (ZipArchive archive = new ZipArchive(zipStream, ZipArchiveMode.Create))
                {
                    archive.CreateEntryFromFile(filePath, Path.GetFileName(filePath));
                }

                File.WriteAllText(filePath, string.Empty);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to archive file: {ex.Message}", ex);
            }
        }

        public string WriteToFile_org(string fileContent, string path)
        {
            string message = "";

            try
            {
                if (path == "" || path == null)
                {
                    path = "D:\\MoS 10\\ELog\\ERRORFILE.txt";
                }
                else if (path.Contains("Windows"))
                {
                    path = "D:\\MoS 10\\ELog\\ERRORFILE.txt";
                }
                if (!Directory.Exists(path[0..(path.LastIndexOf("\\"))]))
                {
                    Directory.CreateDirectory(path[0..(path.LastIndexOf("\\"))]);
                }
                if (!File.Exists(path))
                {
                    FileStream fs1 = File.Create(path);
                    fs1.Close();
                }
                using (StreamWriter fs = new StreamWriter(path, true))
                {
                    fs.WriteLine("------------------------------------------------");
                    fs.WriteLine(fileContent);
                }
            }
            catch (Exception ex)
            {
                message = DateTime.Now.ToString() + " | [ CustomisedErrorHandler : WriteToFile ] " + ex.ToString();
                using (StreamWriter fs = new StreamWriter("D:\\MoS 10\\Elog\\ERRORFILE.txt", true))
                {
                    fs.WriteLine("------------------------------------------------");
                    fs.WriteLine("-1|Exception during writing to file - " + DateTime.Now.ToString() + " ; ");
                }
            }
            return message;
        }

        /// <summary>
        /// Madhu - 20-08-2025 - Added the condition when file size exceeds 500MB, the file will be zipped and  also introduced a method WriteLogEntryWithRetry
        /// Madhu - 10/13/2025 - Applied lock by mutex (for processes) and lock by localLock (for threads in a process)
        /// <summary>
        public string WriteToFile(string fileContent, string path)
        {
            string message = "";
            long maxFileSize = 500L * 1024 * 1024;
            //int maxRetries = 3;

            try
            {
                if(path == "" || path == null)
                {
                    path = "D:\\MoS 10\\ELog\\ERNTPS5.txt";
                }
                else if (path.Contains("Windows"))
                {
                    path = "D:\\MoS 10\\ELog\\ERNTPS5.txt";
                }
                if (!Directory.Exists(path[0..(path.LastIndexOf("\\"))]))
                {
                    Directory.CreateDirectory(path[0..(path.LastIndexOf("\\"))]);
                }
                if (!File.Exists(path))
                {
                    FileStream fs1 = File.Create(path);
                    fs1.Close();
                }


                //FileInfo fileInfo = new FileInfo(path);
                //if (fileInfo.Length > maxFileSize)
                //{
                //    ArchiveAndClearFile(path);
                //}

                //using (FileStream file = new FileStream(path, FileMode.Append, FileAccess.Write, FileShare.ReadWrite))
                //using (StreamWriter fs = new StreamWriter(file, Encoding.Unicode))
                ////using (StreamWriter fs = new StreamWriter(path, true))
                //{
                //    fs.WriteLine("------------------------------------------------");
                //    fs.WriteLine(fileContent);
                //}


                FileInfo fileInfo = new FileInfo(path);
                using (var mutex = new Mutex(false, globalMutexName))
                {
                    bool globalLockAcquired = false;
                    try
                    {
                        // Wait for 10 seconds for other process to finish archiving
                        globalLockAcquired = mutex.WaitOne(TimeSpan.FromSeconds(10));
                        if (globalLockAcquired)
                        {
                            lock (localLock)
                            {
                                // Recheck size (in case another process already archived)
                                fileInfo.Refresh();
                                if (fileInfo.Length > maxFileSize) 
                                {
                                    ArchiveAndClearFile(path);
                                }
                                else 
                                {
                                    // write to the file
                                    using (FileStream file = new FileStream(path, FileMode.Append, FileAccess.Write, FileShare.ReadWrite))
                                    using (StreamWriter fs = new StreamWriter(file, Encoding.Unicode))
                                    {
                                        fs.WriteLine("------------------------------------------------");
                                        fs.WriteLine(fileContent);
                                    }
                                }
                            }
                        }
                    }
                    finally
                    {
                        if (globalLockAcquired)
                        {
                            mutex.ReleaseMutex();
                        }
                    }
                }


                //WriteLogEntryWithRetry(path, fileContent, maxRetries);

            }
            catch (Exception ex)
            {
                message = DateTime.Now.ToString() + " | [ CustomisedErrorHandler : WriteToFile ] " + ex.ToString();
                using (FileStream file = new FileStream("D:\\MoS 10\\Elog\\ERNTPS5.txt", FileMode.Append, FileAccess.Write, FileShare.ReadWrite))
                using (StreamWriter fs = new StreamWriter("D:\\MoS 10\\Elog\\ERNTPS5.txt", true))
                {
                    fs.WriteLine("------------------------------------------------");
                    fs.WriteLine("-1|Exception during writing to file - " + DateTime.Now.ToString() + " ; ");
                }
            }
            return message;
        }


        /// <summary>
        /// MR - 21-08-2025 - In this method, process try to acquire lock on file(by StreamWriter) if it fails doing so, it try for another 2 times (total 3 times)
        /// </summary>
        //static void WriteLogEntryWithRetry(string path, string fileContent, int maxRetries)
        //{
        //    for (int retry = 1; retry <= maxRetries; retry++)
        //    {
        //        try
        //        {
        //            using (FileStream file = new FileStream(path, FileMode.Append, FileAccess.Write, FileShare.ReadWrite))
        //            using (StreamWriter fs = new StreamWriter(file, Encoding.Unicode))
        //            {
        //                fs.WriteLine("------------------------------------------------");
        //                fs.WriteLine($"PID {Environment.ProcessId} - Acquired the lock on file during {retry} st/nd attempt - {DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}");
        //                fs.WriteLine(fileContent);
        //            }
        //            return; // Success - exit retry loop
        //        }
        //        catch (IOException)
        //        {
        //            if (retry < maxRetries)
        //            {
        //                Thread.Sleep(random.Next(10, 50)); // retry again
        //            }
        //            else
        //            {
        //                throw new IOException($"PID {Environment.ProcessId} - Failed after {maxRetries} attempts");
        //            }
        //        }
        //    }
        //}



        private string ErrPathCheck(string defErPath)
        {
            if (ERPath != null && ERPath != String.Empty)
            {
                return ERPath;
            }
            else
            {
                return defErPath;
            }
        }

        /// <summary>
        /// This methods returns dataset contains the Error information, used for custom exceptions..
        /// </summary>
        /// <param name="excError"></param>
        /// <returns></returns>
        public DataSet Publish(string strexcError, ApplicationDefaults _ApplicationDefaults)
        {
            DataSet dstErrors = new DataSet();
            string sqlerror = string.Empty;
            try
            {

                Random rn = new Random(323);
                string strtblno = rn.Next().ToString();
                dstErrors.Tables.Add("excErrorTable" + strtblno);
                DataColumn dclErrorStatus = new DataColumn("slintError", Type.GetType("System.Int16"));
                dstErrors.Tables["excErrorTable" + strtblno].Columns.Add(dclErrorStatus);
                //DataColumn dclErrorCode = new DataColumn("interrorcode", Type.GetType("System.Int16"));
                //dstErrors.Tables["excErrorTable"].Columns.Add(dclErrorCode);
                DataColumn dclErrorMsg = new DataColumn("nVarErrorMsg", Type.GetType("System.String"));
                dstErrors.Tables["excErrorTable" + strtblno].Columns.Add(dclErrorMsg);
                //DataColumn dclPkValue = new DataColumn("intPkVal", Type.GetType("System.Int32"));
                //dstErrors.Tables["excErrorTable"].Columns.Add(dclPkValue);

                DataRow drwErrorRow = dstErrors.Tables["excErrorTable" + strtblno].NewRow();
                drwErrorRow[0] = -1;


                drwErrorRow[1] = "-9999" + "  " + strexcError;

                //drwErrorRow[3] = -1;
                dstErrors.Tables["excErrorTable" + strtblno].Rows.Add(drwErrorRow);

                if (_ApplicationDefaults.LOGERROR.ToString() == "1")
                {
                    WriteToFile(" Core Error Message: " + strexcError + Environment.NewLine + " Source: " + strexcError + Environment.NewLine + " Stack Trace: " + strexcError +
                     " " + " Date Time: " + DateTime.Now + " "
                    + Environment.NewLine, ErrPathCheck(_ApplicationDefaults.ERPATH.ToString()));
                }

                dclErrorStatus = null;
                //dclErrorCode = null;
                dclErrorMsg = null;
                //dclPkValue = null;
                drwErrorRow = null;
            }


            catch (Exception excErr)
            {
                Random rn = new Random(123);
                string strtblno2 = rn.Next().ToString();
                dstErrors.Tables.Add("excErrorTable" + strtblno2);
                DataColumn dclErrorStatus = new DataColumn("slintError", Type.GetType("System.Int16"));
                dstErrors.Tables["excErrorTable" + strtblno2].Columns.Add(dclErrorStatus);
                //DataColumn dclErrorCode = new DataColumn("interrorcode", Type.GetType("System.Int16"));
                //dstErrors.Tables["excErrorTable"].Columns.Add(dclErrorCode);
                DataColumn dclErrorMsg = new DataColumn("nVarErrorMsg", Type.GetType("System.String"));
                dstErrors.Tables["excErrorTable" + strtblno2].Columns.Add(dclErrorMsg);
                //DataColumn dclPkValue = new DataColumn("intPkVal", Type.GetType("System.Int32"));
                //dstErrors.Tables["excErrorTable"].Columns.Add(dclPkValue);

                DataRow drwErrorRow = dstErrors.Tables["excErrorTable" + strtblno2].NewRow();
                drwErrorRow[0] = -1;
                drwErrorRow[1] = "-9999" + "  " + excErr.Message;
                dstErrors.Tables["excErrorTable" + strtblno2].Rows.Add(drwErrorRow);

                if (_ApplicationDefaults.LOGERROR.ToString() == "1")
                {
                    WriteToFile(" Core Error Message: " + excErr.Message + Environment.NewLine + " Source: " + excErr.Message + Environment.NewLine + " Stack Trace: " + strexcError
                                                + " Error Publish " + " Date Time: " + DateTime.Now + " " + Environment.NewLine, ErrPathCheck("D:\\MoS 10\\Elog\\ERNTPS5.txt"));

                }
            }


            return dstErrors;
        }

        #region Publish
        /// <summary>
        /// This methods returns dataset contains the Error information
        /// </summary>
        /// <param name="excError"></param>
        /// <returns></returns>
        public DataSet Publish(Exception excError, string userid, object? objName, bool blnoeml, ApplicationDefaults _ApplicationDefaults)
        {
            DataSet dstErrors = new DataSet();
            MySql.Data.MySqlClient.MySqlException sqlex;
            string sqlerror = string.Empty;
            StackTrace st = new StackTrace(true);
            //emailset emst = new emailset();
            //comchannel cm = new comchannel();
            try
            {

                Random rn = new Random(123);
                string strtblno = rn.Next().ToString();

                dstErrors.Tables.Add("excErrorTable" + strtblno);
                DataColumn dclErrorStatus = new DataColumn("slintError", Type.GetType("System.Int16"));
                dstErrors.Tables["excErrorTable" + strtblno].Columns.Add(dclErrorStatus);
                //DataColumn dclErrorCode = new DataColumn("interrorcode", Type.GetType("System.Int16"));
                //dstErrors.Tables["excErrorTable"].Columns.Add(dclErrorCode);
                DataColumn dclErrorMsg = new DataColumn("nVarErrorMsg", Type.GetType("System.String"));
                dstErrors.Tables["excErrorTable" + strtblno].Columns.Add(dclErrorMsg);
                //DataColumn dclPkValue = new DataColumn("intPkVal", Type.GetType("System.Int32"));
                //dstErrors.Tables["excErrorTable"].Columns.Add(dclPkValue);

                DataRow drwErrorRow = dstErrors.Tables["excErrorTable" + strtblno].NewRow();
                drwErrorRow[0] = -1;


                if (excError.GetType().ToString() == "MySql.Data.MySqlClient.MySqlException")
                {
                    sqlex = (MySql.Data.MySqlClient.MySqlException)excError;
                    if (sqlex != null)
                    {

                        sqlerror = "Line No : " + sqlex.Number.ToString();
                        sqlerror += "<BR> Error Description : " + sqlex.Message;
                        sqlerror += "<BR> Stored Procedure : " + sqlex.Source;
                        drwErrorRow[1] = sqlex.Number.ToString() + "   " + sqlerror;
                        //drwErrorRow[2] = sqlerror;
                    }
                    else
                    {
                        drwErrorRow[1] = "-9999" + "  " + excError.Message;
                    }
                }
                else
                {
                    drwErrorRow[1] = "-9999" + "  " + excError.Message;
                }
                if (_ApplicationDefaults.LOGERROR.ToString() == "1")
                {

                    // Type objectType = objName.GetType();

                    string className = objName.ToString(); ;
                    WriteToFile(" User Id: " + userid + Environment.NewLine + " Class Name : " + className + " Core Error Message: " + excError.Message + Environment.NewLine + " Source: " + excError.Source + Environment.NewLine + " Stack Trace: " + excError.StackTrace +
                    Environment.NewLine + " SQL Error: " + sqlerror + Environment.NewLine + " Line No " + st.GetFrame(0) + " " + " Date Time: " + DateTime.Now + " "
                    //+ " Comp Guid: "
                    //+ Ste.repository.helper_repository.strcompguid
                    //+ " User Id: " + Ste.repository.helper_repository.strintuserid + "**********************************"
                    + Environment.NewLine, ErrPathCheck(_ApplicationDefaults.ERPATH.ToString()));
                    /* Send email on error -- Check for email send on error RD 16/11/2017 */
                    //if(blnoeml)
                    //{
                    //if (Convert.ToInt32(ConfigurationManager.AppSettings["LogErrsndeml"].ToString()) == 1)
                    //{
                    //    emst.mailsubject = ConfigurationManager.AppSettings["LogErrSubj"].ToString();
                    //    emst.smtpclient = ConfigurationManager.AppSettings["LogErrSmtmp"].ToString();
                    //    emst.port = Convert.ToInt32(ConfigurationManager.AppSettings["LogErrPort"].ToString());
                    //    emst.mailpwd = ConfigurationManager.AppSettings["LogErrmailpwd"].ToString();
                    //    emst.mailfrom = ConfigurationManager.AppSettings["LogErrmailfrm"].ToString();
                    //    emst.mailtolist = ConfigurationManager.AppSettings["LogErrmailTo"].ToString();
                    //    emst.mailcclist = ConfigurationManager.AppSettings["LogErrmailcc"].ToString();
                    //    emst.mailreplyto = ConfigurationManager.AppSettings["LogErrmailreplyto"].ToString();
                    //    emst.mailbody = " User Id: " + userid + Environment.NewLine + " Class Name : " + className + " Core Error Message: " + excError.Message + Environment.NewLine + " Source: " + excError.Source + Environment.NewLine + " Stack Trace: " + excError.StackTrace +
                    //    Environment.NewLine + " SQL Error: " + sqlerror + Environment.NewLine + " Line No " + st.GetFrame(0) + " " + " Date Time: " + DateTime.Now + " Comp Guid: " + Ste.repository.helper_repository.strcompguid + "User Id: " + Ste.repository.helper_repository.strintuserid + "**********************************" + Environment.NewLine;
                    //    /*   */

                    //    cm.sendmailpop3(emst);
                    //}
                    //}
                }
                //drwErrorRow[3] = -1;
                dstErrors.Tables["excErrorTable" + strtblno].Rows.Add(drwErrorRow);

                dclErrorStatus = null;
                //dclErrorCode = null;
                dclErrorMsg = null;
                //dclPkValue = null;
                drwErrorRow = null;
            }


            catch (Exception excErr)
            {
                Random rn = new Random(323);
                string strtblno2 = rn.Next().ToString();
                dstErrors.Tables.Add("excErrorTable" + strtblno2);
                DataColumn dclErrorStatus = new DataColumn("slintError", Type.GetType("System.Int16"));
                dstErrors.Tables["excErrorTable" + strtblno2].Columns.Add(dclErrorStatus);
                //DataColumn dclErrorCode = new DataColumn("interrorcode", Type.GetType("System.Int16"));
                //dstErrors.Tables["excErrorTable"].Columns.Add(dclErrorCode);
                DataColumn dclErrorMsg = new DataColumn("nVarErrorMsg", Type.GetType("System.String"));
                dstErrors.Tables["excErrorTable" + strtblno2].Columns.Add(dclErrorMsg);
                //DataColumn dclPkValue = new DataColumn("intPkVal", Type.GetType("System.Int32"));
                //dstErrors.Tables["excErrorTable"].Columns.Add(dclPkValue);

                DataRow drwErrorRow = dstErrors.Tables["excErrorTable" + strtblno2].NewRow();
                drwErrorRow[0] = -1;
                drwErrorRow[1] = "-9999" + "  " + excErr.Message;
                dstErrors.Tables["excErrorTable" + strtblno2].Rows.Add(drwErrorRow);

                if (_ApplicationDefaults.TimeOut.ToString() == "1")
                {
                    WriteToFile(" Core Error Message: " + excErr.Message + Environment.NewLine + " Source: " + excErr.Message + Environment.NewLine +
                      " Error Publish " + " Date Time: " + DateTime.Now + " "
                    //+ Environment.NewLine, ErrPathCheck(_ApplicationDefaults.ERPATH.ToString()));
                    + Environment.NewLine, ErrPathCheck("D:\\MoS 10\\Elog\\ERNTPS5.txt"));
                }
            }


            return dstErrors;
        }
        #endregion

        #region Publish
        /// <summary>
        /// This methods returns dataset contains the Error information
        /// </summary>
        /// <param name="excError"></param>
        /// <returns></returns>
        public DataSet Publish(Exception excError, string userid, object? objName, ApplicationDefaults _ApplicationDefaults)
        {
            DataSet dstErrors = new DataSet();
            MySql.Data.MySqlClient.MySqlException sqlex;
            string sqlerror = string.Empty;
            StackTrace st = new StackTrace(true);
            //emailset emst = new emailset();
            //comchannel cm = new comchannel();
            try
            {

                Random rn = new Random(123);
                string strtblno = rn.Next().ToString();

                dstErrors.Tables.Add("excErrorTable" + strtblno);
                DataColumn dclErrorStatus = new DataColumn("slintError", Type.GetType("System.Int16"));
                dstErrors.Tables["excErrorTable" + strtblno].Columns.Add(dclErrorStatus);
                //DataColumn dclErrorCode = new DataColumn("interrorcode", Type.GetType("System.Int16"));
                //dstErrors.Tables["excErrorTable"].Columns.Add(dclErrorCode);
                DataColumn dclErrorMsg = new DataColumn("nVarErrorMsg", Type.GetType("System.String"));
                dstErrors.Tables["excErrorTable" + strtblno].Columns.Add(dclErrorMsg);
                //DataColumn dclPkValue = new DataColumn("intPkVal", Type.GetType("System.Int32"));
                //dstErrors.Tables["excErrorTable"].Columns.Add(dclPkValue);

                DataRow drwErrorRow = dstErrors.Tables["excErrorTable" + strtblno].NewRow();
                drwErrorRow[0] = -1;


                if (excError.GetType().ToString() == "System.Data.SqlClient.SqlException")
                {
                    sqlex = (MySql.Data.MySqlClient.MySqlException)excError;
                    if (sqlex != null)
                    {

                        sqlerror = "Line No : " + sqlex.Number.ToString();
                        sqlerror += "<BR> Error Description : " + sqlex.Message;
                        sqlerror += "<BR> Stored Procedure : " + sqlex.Source;
                        drwErrorRow[1] = sqlex.Number.ToString() + "   " + sqlerror;
                        //drwErrorRow[2] = sqlerror;
                    }
                    else
                    {
                        drwErrorRow[1] = "-9999" + "  " + excError.Message;
                    }
                }
                else
                {
                    drwErrorRow[1] = "-9999" + "  " + excError.Message;
                }
                if (_ApplicationDefaults.LOGERROR.ToString() == "1")
                {

                    // Type objectType = objName.GetType();

                    string className = objName.ToString(); ;
                    WriteToFile(" User Id: " + userid + Environment.NewLine + " Class Name : " + className + " Core Error Message: " + excError.Message + Environment.NewLine + " Source: " + excError.Source + Environment.NewLine + " Stack Trace: " + excError.StackTrace +
                    Environment.NewLine + " SQL Error: " + sqlerror + Environment.NewLine + " Line No " + st.GetFrame(0) + " " + " Date Time: " + DateTime.Now + " " + " Comp Guid: "
                    //+ Ste.repository.helper_repository.strcompguid 
                    //+ " User Id: " 
                    //+ Ste.repository.helper_repository.strintuserid + "**********************************" 
                    + Environment.NewLine, ErrPathCheck(_ApplicationDefaults.ERPATH.ToString()));

                }
                //drwErrorRow[3] = -1;
                dstErrors.Tables["excErrorTable" + strtblno].Rows.Add(drwErrorRow);

                dclErrorStatus = null;
                //dclErrorCode = null;
                dclErrorMsg = null;
                //dclPkValue = null;
                drwErrorRow = null;
            }


            catch (Exception excErr)
            {
                Random rn = new Random(323);
                string strtblno2 = rn.Next().ToString();
                dstErrors.Tables.Add("excErrorTable" + strtblno2);
                DataColumn dclErrorStatus = new DataColumn("slintError", Type.GetType("System.Int16"));
                dstErrors.Tables["excErrorTable" + strtblno2].Columns.Add(dclErrorStatus);
                //DataColumn dclErrorCode = new DataColumn("interrorcode", Type.GetType("System.Int16"));
                //dstErrors.Tables["excErrorTable"].Columns.Add(dclErrorCode);
                DataColumn dclErrorMsg = new DataColumn("nVarErrorMsg", Type.GetType("System.String"));
                dstErrors.Tables["excErrorTable" + strtblno2].Columns.Add(dclErrorMsg);
                //DataColumn dclPkValue = new DataColumn("intPkVal", Type.GetType("System.Int32"));
                //dstErrors.Tables["excErrorTable"].Columns.Add(dclPkValue);

                DataRow drwErrorRow = dstErrors.Tables["excErrorTable" + strtblno2].NewRow();
                drwErrorRow[0] = -1;
                drwErrorRow[1] = "-9999" + "  " + excErr.Message;
                dstErrors.Tables["excErrorTable" + strtblno2].Rows.Add(drwErrorRow);

                if (_ApplicationDefaults.LOGERROR.ToString() == "1")
                {
                    WriteToFile(" Core Error Message: " + excErr.Message + Environment.NewLine + " Source: " + excErr.Message + Environment.NewLine +
                      " Error Publish " + " Date Time: " + DateTime.Now + " "
                    + Environment.NewLine, ErrPathCheck("D:\\MoS 10\\Elog\\ERNTPS5.txt"));
                }
            }


            return dstErrors;
        }
        #endregion

        public DataTable Retdttable()
        {
            DataTable dtTable1 = new DataTable();
            DataSet dstErrors = new DataSet();
            Random rn = new Random(123);
            string strtblno = rn.Next().ToString();

            dstErrors.Tables.Add("excErrorTable" + strtblno);
            DataColumn dclErrorStatus = new DataColumn("slintError", Type.GetType("System.Int16"));
            dstErrors.Tables["excErrorTable" + strtblno].Columns.Add(dclErrorStatus);

            DataColumn dclErrorMsg = new DataColumn("nVarErrorMsg", Type.GetType("System.String"));
            dstErrors.Tables["excErrorTable" + strtblno].Columns.Add(dclErrorMsg);

            DataRow drwErrorRow = dstErrors.Tables["excErrorTable" + strtblno].NewRow();
            drwErrorRow[0] = -1;

            return dtTable1;
        }
    }
    #endregion
}
