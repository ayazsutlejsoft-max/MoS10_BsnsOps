using MySql.Data.MySqlClient;
using S5NTP.ErrorPublisher;
using S5NTP.MySQLCmdPrms;
using S5NTP.ResourcesBsnsOps;
using System.Data;
using System.IO.Compression;
using System.Text.RegularExpressions;
using System.Text;
using NTPS5.BsnsOps.Model;
using Newtonsoft.Json.Linq;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace NTPS5.BsnsOps.DevTaskOps
{
    public class DevOps : MySQLCmdRet
    {
        private ApplicationDefaults appDflts;
        public DevOps(ApplicationDefaults applicationDefaults)
        {
            appDflts = applicationDefaults;
        }

        #region FileSystem Access

        /// <summary>
        /// SMR - 02/10/2025
        /// The ListFilesAndFolders method retrieves a list of files and directories from a specified file path, filtering the results based on the provided dateModified parameter. The method performs the following steps:
        /// 1. Initialize Variables: A list(fileSysLstObj) is initialized to hold the file and folder results.The path to search is passed in through the parms.filePath.
        /// 2. Get Directories: The method first retrieves all directories in the specified path using Directory.GetDirectories(). For each directory, it checks if the directory's last modification date is greater than or equal to the provided dateModified filter. For each matching directory, a FileSystemResultSet object is created with details such as the full directory path, last modified date, and type("Folder"), and added to the result list.
        /// 3. Get Files: The method then retrieves all files in the specified path using Directory.GetFiles(). Similar to directories, it checks if the file's last modification date meets the provided filter. For each matching file, a FileSystemResultSet object is created with details like the full file path, file name, last modified date, type(file extension), and size, then added to the result list.
        /// 4. Error Handling: If an exception occurs during directory or file retrieval, an error message is logged using S5NTPErrorPublisher, and a list with a single error message is returned. 
        /// 5. Return Value:The method returns a list of FileSystemResultSet objects containing the file and folder details or an error message if an exception was encountered.
        /// </summary>
        /// <param name="parms"></param>
        /// <returns></returns>
        public List<FileSystemResultSet> ListFilesAndFolders(FileSystemFilter parms)
        {
            List<FileSystemResultSet> fileSysLstObj = new();
            string path = parms.filePath;
            try
            {
                // Get directories  
                string[] directories = Directory.GetDirectories(path);
                if (directories.Length > 0)
                {
                    foreach (string directory in directories)
                    {
                        DirectoryInfo dirInfo = new DirectoryInfo(directory);
                        if (dirInfo.Exists)
                        {
                            if (dirInfo.LastWriteTime >= parms.dateModified)
                            {
                                FileSystemResultSet flSysObj = new FileSystemResultSet
                                {
                                    LogFile_Path = dirInfo.FullName,
                                    LogFile_lasModified = dirInfo.LastWriteTime,
                                    logFile_Name = dirInfo.Name,
                                    LogFile_Type = "Folder",
                                    ErrorDesc = "0|Success"
                                };
                                //fileSysLstObj.Add(flSysObj);
                                string[] intrnlfiles = Directory.GetFiles(directory);

                                if (intrnlfiles.Length > 0)
                                {
                                    flSysObj.nstdFilesLst = new List<FileSystemResultSet>();
                                    foreach (string file in intrnlfiles)
                                    {
                                        FileInfo fileInfo = new FileInfo(file);

                                        if (fileInfo.Exists)
                                        {
                                            if (fileInfo.LastWriteTime >= parms.dateModified)
                                            {
                                                FileSystemResultSet flSysObj2 = new FileSystemResultSet
                                                {
                                                    LogFile_Path = fileInfo.FullName,
                                                    logFile_Name = fileInfo.Name,
                                                    LogFile_lasModified = fileInfo.LastWriteTime,
                                                    LogFile_Type = fileInfo.Extension,
                                                    LogFile_Size = getTheFormattedSize(fileInfo.Length),
                                                    ErrorDesc = "0|Success"
                                                };
                                                flSysObj.nstdFilesLst.Add(flSysObj2);
                                            }
                                        }
                                    }
                                }
                                fileSysLstObj.Add(flSysObj);
                            }
                        }
                    }
                }
                // Get files  
                string[] files = Directory.GetFiles(path);

                if (files.Length > 0)
                {
                    foreach (string file in files)
                    {
                        FileInfo fileInfo = new FileInfo(file);

                        if (fileInfo.Exists)
                        {
                            if (fileInfo.LastWriteTime >= parms.dateModified)
                            {
                                FileSystemResultSet flSysObj = new FileSystemResultSet
                                {
                                    LogFile_Path = fileInfo.FullName,
                                    logFile_Name = fileInfo.Name,
                                    LogFile_lasModified = fileInfo.LastWriteTime,
                                    LogFile_Type = fileInfo.Extension,
                                    LogFile_Size = getTheFormattedSize(fileInfo.Length),
                                    ErrorDesc = "0|Success"
                                };
                                fileSysLstObj.Add(flSysObj);
                            }
                        }
                    }
                }

                if (fileSysLstObj.Count == 0)
                {
                    fileSysLstObj = new List<FileSystemResultSet> { new FileSystemResultSet { ErrorDesc = "-1|No filles or Folders found" } };
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- ListFilesAndFolders", this.GetType().Name);
                fileSysLstObj = new List<FileSystemResultSet> { new FileSystemResultSet { ErrorDesc = "-1|Either path is incorrect or the files are not accessible." } };
            }
            return fileSysLstObj;
        }

        private string getTheFormattedSize(long pLength)
        {
            string fileLength = string.Empty;

            if (pLength >= 1024 * 1024 * 1024)
            {
                return $"{(double)pLength / (1024 * 1024 * 1024):F2} GB";
            }
            else if (pLength >= 1024 * 1024)
            {
                return $"{(double)pLength / (1024 * 1024):F2} MB";
            }
            else if (pLength >= 1024)
            {
                return $"{(double)pLength / 1024:F2} KB";
            }
            else
            {
                return $"{pLength} bytes";
            }

            return fileLength;
        }


        /// <summary>
        /// SMR - 02/10/2025
        /// The CreateZipFile method creates a ZIP archive from a list of file paths and saves it to a specified location. The method performs the following steps:
        /// 1. File and Directory Check: It first checks if a ZIP file already exists at the specified zipFilePath.If it does, the existing file is deleted. It also checks if the directory for the ZIP file exists; if not, the directory is created.
        /// 2. Create the ZIP Archive: The method creates a new FileStream for the specified zipFilePath in write mode(FileMode.Create), ensuring the ZIP file is created. It then uses a ZipArchive to create the ZIP file. For each file in the filePaths list, it adds the file to the ZIP archive using CreateEntryFromFile, which adds only the file name(not the full path) to the archive. 
        /// 3. Set Result: After successfully creating the ZIP file, the method sets fileFolder_Paths in the finalPath object to the path of the created ZIP file, and sets ErrorDesc to "0|Success".
        /// 4. Error Handling: If any exception occurs during the process, an error is captured and logged using S5NTPErrorPublisher. The ErrorDesc in finalPath is updated to indicate an error. 
        /// 5. Return Value:The method returns a FilePaths object, which contains the path to the created ZIP file if successful, or an error description if an exception occurred.
        /// </summary>
        /// <param name="filePaths"></param>
        /// <param name="zipFilePath"></param>
        /// <returns></returns>
        public FilePaths CreateZipFile(List<string> filePaths, string zipPath)
        {
            FilePaths finalPath = new();
            string folderPath = Path.GetDirectoryName(zipPath);
            try
            {
                // Ensure the zip file does not already exist  
                if (File.Exists(zipPath))
                {
                    File.Delete(zipPath);
                }

                if (!Directory.Exists(Path.GetDirectoryName(zipPath)))
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(zipPath));
                }

                using (FileStream zipToOpen = new FileStream(zipPath, FileMode.Create))
                {
                    using (ZipArchive archive = new ZipArchive(zipToOpen, ZipArchiveMode.Create))
                    {
                        foreach (string path in filePaths)
                        {
                            if (Directory.Exists(path))
                            {
                                AddDirectoryToZip(archive, path, Path.GetFileName(path));
                            }
                            else if (File.Exists(path))
                            {
                                archive.CreateEntryFromFile(path, Path.GetFileName(path));
                            }
                        }
                    }
                }

                finalPath.fileFolder_Paths = new List<string> { zipPath };
                finalPath.ErrorDesc = "0|Success";
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- CreateZipFile", this.GetType().Name);
                finalPath.ErrorDesc = helper_repository.strinternalerror + "- CreateZipFile";
            }
            return finalPath;
        }

        /// <summary>
        /// SMR - 02/11/2025
        /// adds a directory and its contents to a ZipArchive. It takes three parameters: the ZipArchive object, the source directory path, and the entry name for the directory in the zip file.
        /// 1. DirectoryInfo: Creates a DirectoryInfo object for the source directory. 
        /// 2. Files Loop: Iterates through each file in the directory, creating an entry in the zip archive for each file. 
        /// 3. Subdirectories Loop: Recursively calls AddDirectoryToZip for each subdirectory, ensuring all nested directories and their contents are added to the zip archive.
        /// This method effectively zips an entire directory, including all its files and subdirectories.
        /// </summary>
        /// <param name="archive"></param>
        /// <param name="sourceDir"></param>
        /// <param name="entryName"></param>
        public void AddDirectoryToZip(ZipArchive archive, string sourceDir, string entryName)
        {
            DirectoryInfo dir = new DirectoryInfo(sourceDir);

            foreach (FileInfo file in dir.GetFiles())
            {
                string entryPath = Path.Combine(entryName, file.Name);
                archive.CreateEntryFromFile(file.FullName, entryPath);
            }

            foreach (DirectoryInfo subDir in dir.GetDirectories())
            {
                string subDirEntryName = Path.Combine(entryName, subDir.Name);
                AddDirectoryToZip(archive, subDir.FullName, subDirEntryName);
            }
        }

        public MemoryStream ZipFilesAndFolders(string[] filePaths)
        {
            // MemoryStream to hold the zip content
            MemoryStream zipMemoryStream = new MemoryStream();

            using (ZipArchive archive = new ZipArchive(zipMemoryStream, ZipArchiveMode.Create, true))
            {
                foreach (var filePath in filePaths)
                {
                    // If it's a directory, zip its contents recursively
                    if (Directory.Exists(filePath))
                    {
                        ZipDirectory(archive, filePath, Path.GetFileName(filePath));
                    }
                    // If it's a file, add it directly to the zip
                    else if (File.Exists(filePath))
                    {
                        ZipFile(archive, filePath);
                    }
                }
            }

            // Reset the position of the memory stream before returning it
            zipMemoryStream.Seek(0, SeekOrigin.Begin);
            return zipMemoryStream;
        }

        // Method to add files from a directory recursively
        private void ZipDirectory(ZipArchive archive, string directoryPath, string entryName)
        {
            foreach (var file in Directory.GetFiles(directoryPath))
            {
                ZipFile(archive, file, Path.Combine(entryName, Path.GetFileName(file)));
            }

            // Recursively add subdirectories
            foreach (var subDirectory in Directory.GetDirectories(directoryPath))
            {
                ZipDirectory(archive, subDirectory, Path.Combine(entryName, Path.GetFileName(subDirectory)));
            }
        }

        // Method to add a file to the archive
        private void ZipFile(ZipArchive archive, string filePath, string entryName = null)
        {
            entryName = entryName ?? Path.GetFileName(filePath);

            // Create a new zip entry and copy the file content into it
            ZipArchiveEntry zipEntry = archive.CreateEntry(entryName);
            using (var entryStream = zipEntry.Open())
            using (var fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read))
            {
                fileStream.CopyTo(entryStream);
            }
        }

        #endregion

        #region DBTransaction

        /// <summary>
        /// SMR - 02/10/2025
        /// The runTheSQLQuery method executes multiple SQL queries provided in an array, processes the results, and returns the results as a StringBuilder. The method performs the following steps: 
        /// 1. Initialization: A StringBuilder(sb) is used to accumulate the results. A DataSet(dst) and a DataTable(dt) are used to store query results. A MySqlCommand (SelectCommand) is used to execute the SQL queries.
        /// 2. Query Processing: The method loops through each query in the provided mltipleQuery array. For each query: Regex checks are performed to ensure the query is safe: Queries containing the keyword SELECT and LIMIT are allowed. Queries containing safeinject are modified to use UPDATE instead of safeinject. A connection to the MySQL database is established using the connection string from appDflts.ConnectionStrings.DBConnection. 
        /// 3. Query Execution: If the query is a SELECT query, the results are filled into the DataTable using MySqlDataAdapter. If the query is an UPDATE query, ExecuteNonQuery is used to perform the update. After execution, the DataTable is added to the DataSet(dst).
        /// 4. Result Handling: After executing all queries, if any DataTable has rows, it is added to the DataSet. If no rows are returned: For a failed SELECT query or UPDATE, an error code and description are added (ErrorCode = -1, ErrorDesc = "Invalid Request"). For a successful UPDATE, the result code(ResultCode = 0) and description(ResultDescription = "Successful") are added. 
        /// 5. Build the Result String: If the DataSet contains tables, the method converts the result set into a string using the getStrBldrFrmDataTable method.
        /// 6.Error Handling: If an exception occurs during query execution, the error is captured and logged using S5NTPErrorPublisher, and an error message is appended to the StringBuilder. 
        /// 7. Return Value: The method returns a StringBuilder containing the result of the SQL queries or an error message if an exception was encountered.
        /// </summary>
        /// <param name="mltipleQuery"></param>
        /// <returns></returns>
        public StringBuilder runTheSQLQuery(string[] mltipleQuery)
        {
            StringBuilder sb = new StringBuilder();
            DataSet dst = new();
            DataTable dt = new DataTable();
            MySqlCommand SelectCommand = new();
            try
            {
                bool allowQuery = false;
                int resultValue = 0;
                foreach (string query in mltipleQuery)
                {
                    dt = new DataTable(query);
                    string statement = query;
                    if (Regex.IsMatch(query, @"\bSELECT\b", RegexOptions.IgnoreCase) && Regex.IsMatch(query, @"\bLIMIT\b", RegexOptions.IgnoreCase))
                    {
                        statement = query;
                        allowQuery = true;
                    }

                    if (Regex.IsMatch(query, @"\bsafeinject\b", RegexOptions.IgnoreCase))
                    {
                        statement = query.Replace("safeinject", "update");
                        allowQuery = true;
                    }

                    if (allowQuery)
                    {
                        //Configure DB connection string in appsetting.json
                        using (MySqlConnection connection = new MySqlConnection(appDflts.ConnectionStrings.DBConnection))
                        {
                            MySqlDataAdapter adapter = new MySqlDataAdapter();
                            connection.Open();
                            using MySqlCommand mySqlCommand = new MySqlCommand(statement, connection);
                            mySqlCommand.CommandTimeout = Convert.ToInt32(appDflts.TimeOut);
                            mySqlCommand.CommandType = CommandType.Text;
                            adapter.SelectCommand = mySqlCommand;
                            if (!Regex.IsMatch(statement, @"\bupdate\b", RegexOptions.IgnoreCase))
                                adapter.Fill(dt);
                            else
                                resultValue = mySqlCommand.ExecuteNonQuery();
                            connection.Close();
                        }
                    }

                    if (dt.Rows.Count > 0)
                        dst.Tables.Add(dt);
                    else
                    {
                        if (resultValue == 0)
                        {
                            dt.Columns.Add("ErrorCode");
                            dt.Columns.Add("ErrorDesc");

                            DataRow dr = dt.NewRow();
                            dr["ErrorCode"] = "-1";
                            dr["ErrorDesc"] = "Invalid Request";

                            dt.Rows.Add(dr);

                            dst.Tables.Add(dt);
                        }
                        else
                        {
                            dt.Columns.Add("ResultCode");
                            dt.Columns.Add("ResultDescription");

                            DataRow dr = dt.NewRow();
                            dr["ResultCode"] = "0";
                            dr["ResultDescription"] = "Successful";

                            dt.Rows.Add(dr);

                            dst.Tables.Add(dt);
                        }
                    }
                }

                if (dst.Tables.Count > 0)
                {
                    sb = getStrBldrFrmDataTable(dst);
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- runTheSQLQuery", this.GetType().Name);
                sb.Append(ex.Message + "- runTheSQLQuery");
            }
            return sb;
        }

        /// <summary>
        /// SMR - 02/10/2025
        /// The getStrBldrFrmDataTable method converts a DataSet (containing one or more DataTable objects) into an HTML string representation, which can be used to display the data in a table format. The method performs the following actions:
        /// 1. HTML Structure Setup: The method begins by setting up the basic HTML structure: starting with a<!DOCTYPE html> declaration and basic styling for tables(border: 1px solid black). 
        /// 2. Processing Each DataTable: It checks if the DataSet contains any tables(dst.Tables.Count > 0). For each DataTable in the DataSet, the method does the following: Adds a header(<h4>) with the name of the DataTable. Creates an HTML table (<table>) with columns defined by the DataColumn names(<th>). Loops through each row in the DataTable and adds the corresponding data to table cells(<td>). 
        /// 3. Closing HTML Tags: After processing all DataTable objects, the method closes the HTML tags for the body and HTML(</body>\r\n</html>).
        /// 4. Error Handling: If an exception occurs, the error is captured and logged using S5NTPErrorPublisher, and an error message is appended to the StringBuilder.
        /// 5. Return Value: The method returns the StringBuilder containing the HTML-formatted data or the error message if an exception was encountered.
        /// </summary>
        /// <param name="dst"></param>
        /// <returns></returns>
        private StringBuilder getStrBldrFrmDataTable(DataSet dst)
        {
            StringBuilder sb = new StringBuilder();
            try
            {
                if (dst.Tables.Count > 0)
                {
                    sb.Append("<!DOCTYPE html>\r\n<html>\r\n<style>\r\ntable, th, td {\r\n  border:1px solid black;\r\n}\r\n</style>\r\n<body>");
                    foreach (DataTable dt1 in dst.Tables)
                    {
                        sb.Append("<h4>").Append(dt1.TableName).Append("</h4>");
                        sb.Append("<table><tr>");
                        foreach (DataColumn dc in dt1.Columns)
                        {
                            sb.Append("<th>");
                            sb.Append(dc.ColumnName);
                            sb.Append("</th>");
                        }
                        sb.Append("</tr>");

                        for (int i = 0; i < dt1.Rows.Count; i++)
                        {
                            sb.Append("<tr>");
                            for (int j = 0; j < dt1.Columns.Count; j++)
                                sb.Append("<td>" + dt1.Rows[i][j].ToString() + "</td>");
                            sb.Append("</tr>");
                        }
                        sb.Append("</table>");
                    }
                    sb.Append("\r\n</body>\r\n</html>");
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- getStrBldrFrmDataTable", this.GetType().Name);
                sb.Append(ex.Message + "- getStrBldrFrmDataTable");
            }
            return sb;
        }
        #endregion

        #region WINService
        public void StartService(SQLInput parms)
        {
            try
            {
                ExtApicallForRestartingTheServer(parms);
            }
            catch(Exception ex) 
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + " -  StartService ", this.GetType().Name);
            }
        }

        public void UpdateConfigFile(ThrottleValue cnfgValue)
        {
            try
            {
                ExtApicallForThrottleValue(cnfgValue);
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + " -  UpdateConfigFile ", this.GetType().Name);
            }
        }

        private Comretvalues ExtApicallForRestartingTheServer(SQLInput parms)
        {
            System.Net.Http.HttpClient client = new System.Net.Http.HttpClient();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            DataSet dst1 = new DataSet();
            Comretvalues cmdObj = new();
            JObject jsonVal = null;
            var post = new object();
            try
            {
                HttpResponseMessage response = client.PostAsJsonAsync(helper_repository.rfladapterserviceApiUrl + "/Home/RestartMoS10Service", parms).Result;
                if (response.IsSuccessStatusCode)
                {
                    string json = response.Content.ReadAsStringAsync().Result.ToString();
                    jsonVal = JObject.Parse(json) as JObject;
                    cmdObj = jsonVal.ToObject<Comretvalues>();
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + " -  ExtApicallForRestartingTheServer ", this.GetType().Name);
                //cmret.Comm_ErrorDesc= "-1 | ExtApicall | " + strcontlrurl;
            }
            return cmdObj;
        }

        private Comretvalues ExtApicallForThrottleValue(ThrottleValue cnfgVal)
        {
            System.Net.Http.HttpClient client = new System.Net.Http.HttpClient();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            DataSet dst1 = new DataSet();
            Comretvalues cmdObj = new();
            JObject jsonVal = null;
            var post = new object();
            try
            {
                HttpResponseMessage response = client.PostAsJsonAsync(helper_repository.rfladapterserviceApiUrl + "/Home/CnfigUpdt", cnfgVal).Result;
                if (response.IsSuccessStatusCode)
                {
                    string json = response.Content.ReadAsStringAsync().Result.ToString();
                    jsonVal = JObject.Parse(json) as JObject;
                    cmdObj = jsonVal.ToObject<Comretvalues>();
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + " -  ExtApicallForThrottleValue ", this.GetType().Name);
                //cmret.Comm_ErrorDesc= "-1 | ExtApicall | " + strcontlrurl;
            }
            return cmdObj;
        }

        #endregion
    }

    #region FileSystemModel
    public class FileSystemFilter
    {
        public DateTime dateModified { get; set; }
        public string fileType { get; set; }
        public string filePath { get; set; }
    }

    public class FileSystemResultSet : IErrorDesc
    {
        public string LogFile_Type { get; set; }
        public string logFile_Name { get; set; }
        public string LogFile_Size { get; set; }
        public string LogFile_Path { get; set; }
        public DateTime LogFile_lasModified { get; set; }
        public List<FileSystemResultSet> nstdFilesLst { get; set; }
        public string? ErrorDesc { get; set; }

    }

    public class FilePaths : IErrorDesc
    {
        public List<string> fileFolder_Paths { get; set; }
        public string? ErrorDesc { get; set; }

    }

    #endregion

    #region SQLEditorModel
    public class SQLInput : IErrorDesc
    {
        public string? SqlQueryInput { get; set; }
        public string? ErrorDesc { get; set; }
    }

    public class ThrottleValue : IErrorDesc
    {
        public int ReadIPFlag { get; set; }
        public int TotalBarCount {  get; set; }
        public int InitialBarCount { get; set; }
        public int IncrementBarCount { get; set; }
        public int IntervalValue { get; set; }


        public int ListenerQueue { get; set; }
        public int SenderQueue { get; set; }
        public string? ErrorDesc { get; set; }

    }

    #endregion
}
