using NTPS5.BsnsOps.DevTaskOps;
using System.Diagnostics;
using System.IO;
using System.Text;

namespace NTPS5.Controllers
{
    public class DevController : Controller
    {
        DevOps dvOps;
        private ApplicationDefaults appDflts;
        /// <summary>
        /// Pick Config setting from appsettings.json
        /// </summary>
        /// <param name="ApplicationDefaults"></param>
        public DevController(IOptions<ApplicationDefaults> ApplicationDefaults)
        {
            appDflts = new ApplicationDefaults();
            appDflts = ApplicationDefaults.Value;
            dvOps = new DevOps(appDflts);
        }

        /// <summary>
        /// SMR - 02/10/2025
        /// handles HTTP POST requests to retrieve a list of files and folders based on the provided filter parameters (FileSystemFilter parms). It performs the following actions:
        /// 1. File Retrieval: It calls dvOps.ListFilesAndFolders(parms) to fetch the file system contents, ordering them by the LogFile_lasModified property in descending order. 
        /// 2. Handling Empty Results: If no files are found, an entry with the error message "No Files" is added to the response list. 
        /// 3. Error Handling: If an exception occurs during the file retrieval process, the error is captured, logged using the S5NTPErrorPublisher, and an error message is added to the result list.  
        /// Return Value: The method returns the list of FileSystemResultSet objects, either containing file details or an error description.
        /// </summary>
        /// <param name="parms"></param>
        /// <returns></returns>
        [Route("Dev/ListFileDtls")]
        [HttpPost]
        public List<FileSystemResultSet> ListFolderContents([FromBody] FileSystemFilter parms)
        {
            List<FileSystemResultSet> fileList = new();
            try
            {
                fileList = dvOps.ListFilesAndFolders(parms).OrderBy(o => o.logFile_Name).ThenByDescending(o => o.LogFile_lasModified).ToList();
                if (fileList.Count == 0)
                {
                    fileList.Add(new FileSystemResultSet { ErrorDesc = "-1|No Files" });
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- ListFolderContents", this.GetType().Name);
                fileList.Add(new FileSystemResultSet { ErrorDesc = ex.Message + "- ListFolderContents" });
            }
            return fileList;
        }

        /// <summary>
        /// SMR - 02/10/2025
        /// The CrtZipFile method is an API endpoint that handles HTTP POST requests to create a ZIP file from specified file paths. It performs the following actions:
        /// 1. Initialize Variables: The method defines a fixed output path for the ZIP file(D:\ELog1\Test.zip) and initializes a FilePaths object(zipFileList) to hold the result. 
        /// 2. Create ZIP File: It calls dvOps.CreateZipFile(parms.fileFolder_Paths, ZipFilePath) to create a ZIP file from the provided folder paths(parms.fileFolder_Paths), saving it to the specified ZipFilePath.  
        /// 3. Error Handling: If an exception occurs during the ZIP file creation process, the error is captured and logged using S5NTPErrorPublisher. A FilePaths object is then returned with the error description. 
        /// 4. Return Value: The method returns the FilePaths object, which either contains the paths of the created ZIP file or an error message if the operation fails.
        /// </summary>
        /// <param name="parms"></param>
        /// <returns></returns>
        [Route("Dev/CrtZipFile_Old")]
        [HttpPost]
        public FilePaths CrtZipFile([FromBody] FilePaths parms)
        {
            string ZipFilePath = $"C:\\inetpub\\wwwroot\\Mos10IIS\\LogZip{DateTime.Now.ToString("MMddyyyy HHmmss")}.zip";
            FilePaths zipFileList = new FilePaths();
            try
            {
                zipFileList = dvOps.CreateZipFile(parms.fileFolder_Paths, ZipFilePath);
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- CrtZipFile", this.GetType().Name);
                zipFileList = new FilePaths { ErrorDesc = ex.Message + "- CrtZipFile" };
            }
            return zipFileList;
        }

        [Route("Dev/CrtZipFile")]
        [HttpPost]
        public IActionResult CrtZipFile2([FromBody] FilePaths parms)
        {
            string ZipFilePath = $"C:\\inetpub\\wwwroot\\Mos10IIS\\LogZip{DateTime.Now.ToString("MMddyyyy HHmmss")}.zip";
            FilePaths zipFileList = new FilePaths();
            MemoryStream zipStream = new();
            try
            {
                // Call the ZipFilesAndFolders method
                zipStream = dvOps.ZipFilesAndFolders(parms.fileFolder_Paths.ToArray());

                //return File(zipStream, "application/zip", "archive.zip");
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- CrtZipFile", this.GetType().Name);
                zipFileList = new FilePaths { ErrorDesc = ex.Message + "- CrtZipFile" };
            }
            return File(zipStream, "application/zip", $"LogZip{DateTime.Now.ToString("MMddyyyy HHmmss")}.zip"); ;
        }

        [Route("Dev/DltZipFile")]
        [HttpPost]
        public FilePaths DltZipFile([FromBody] FilePaths parms)
        {
            string ZipFolderPath = $"C:\\inetpub\\wwwroot\\Mos10IIS\\LogZip{DateTime.Now.ToString("MMddyyyy HHmmss")}.zip";
            FilePaths zipFileList = new FilePaths();
            try
            {
                if (parms.fileFolder_Paths != null)
                {
                    if (parms.fileFolder_Paths.Count > 0)
                    {
                        if (parms.fileFolder_Paths[0] != null)
                        {
                            if (System.IO.File.Exists(parms.fileFolder_Paths[0]))
                            {
                                System.IO.File.Delete(parms.fileFolder_Paths[0]);
                                zipFileList.ErrorDesc = "0|Success";
                            }
                            else
                                zipFileList.ErrorDesc = "-1|No such file available for delete";
                        }
                        else
                            zipFileList.ErrorDesc = "-1|file path is empty";
                    }
                    else
                        zipFileList.ErrorDesc = "-1|file path is empty";
                }
                else
                    zipFileList.ErrorDesc = "-1|Invalid params";
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- DltZipFile", this.GetType().Name);
                zipFileList = new FilePaths { ErrorDesc = ex.Message + "- DltZipFile" };
            }
            return zipFileList;
        }

        /// <summary>
        /// SMR - 02/10/2025
        /// handles HTTP POST requests to execute SQL queries provided by the client. It performs the following actions:
        /// 1. Input Validation: The method checks if the input(parms) and the SQL query(parms.SqlQueryInput) are provided.
        /// 2. Security Check: It scans the SQL query to ensure that certain potentially dangerous commands (like DELETE, TRUNCATE, and SELECT *) are not present in the input query.If any of these words are found, the query will not be executed.
        /// 3. SQL Query Execution: If no dangerous commands are detected, the input SQL query is split using a specified delimiter(helper_repository.Rowsep), and then executed using the dvOps.runTheSQLQuery() method.
        /// 4. Error Handling: If an exception occurs during the execution of the query, the error is captured, logged using S5NTPErrorPublisher, and the error message is appended to the response. 
        /// Return Value: If the query is successfully executed, the result is returned as a string. If there is an error, a "Bad Request" response with the error message is returned.
        /// </summary>
        /// <param name="parms"></param>
        /// <returns></returns>
        [Route("Dev/RtnDbResltSet")]
        [HttpPost]
        public IActionResult RtnDbResltSet([FromBody] SQLInput parms)
        {
            StringBuilder sb = new StringBuilder();
            string[] searchWords = { "DELETE", "TRUNCATE", "SELECT *" };
            try
            {
                if (parms != null)
                {
                    if (parms.SqlQueryInput != null)
                    {
                        bool matchFound = searchWords.Any(word => parms.SqlQueryInput.Contains(word, StringComparison.OrdinalIgnoreCase));

                        if (!matchFound)
                        {
                            string[] queriesArr = parms.SqlQueryInput.Split(helper_repository.Rowsep);
                            sb = dvOps.runTheSQLQuery(queriesArr);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- RtnDbResltSet", this.GetType().Name);
                sb.Append(ex.Message);
            }

            if (sb.Length > 0)
                return Ok(sb.ToString());
            else
                return BadRequest(sb.Append("Error").ToString());
        }


        /// <summary>
        /// CHAI - 11/12/2025 - handles HTTP post request to stop and restart the particular Mos10Service if the service is present in the listed Mos10Services        /// </summary>
        /// <param name="parms"></param>
        /// <returns></returns>
        [Route("Dev/RstrtSrvc")]
        [HttpPost]
        public SQLInput RstrtSrvc([FromBody] SQLInput parms)
        {
            SQLInput result = new();
            var services = appDflts.Services?.Select(s => s.ToLower()).ToList() ?? new();                         // storing services list in a varaiable
            string serviceName = parms.SqlQueryInput.ToLower();

           
            if (string.IsNullOrEmpty(serviceName) || !services.Contains(serviceName))
            {
                result.ErrorDesc = $"-1|Invalid service name: '{serviceName}'";
                return result;
            }

            try
            {
                string homePath = Environment.GetEnvironmentVariable("HOMEDRIVE") ?? "C:";
                string scPath = Path.Combine(homePath, "Windows", "System32", "sc.exe");
              
                // Stop the service
                Process stopProcess = new Process();
                stopProcess.StartInfo.FileName = scPath;
                stopProcess.StartInfo.Arguments = $"stop \"{serviceName}\"";
                stopProcess.StartInfo.UseShellExecute = false;
                stopProcess.StartInfo.RedirectStandardOutput = true;
                stopProcess.StartInfo.RedirectStandardError = true;
                stopProcess.Start();

                string stopOutput = stopProcess.StandardOutput.ReadToEnd();
                string stopError = stopProcess.StandardError.ReadToEnd();
                stopProcess.WaitForExit();

                int exitCode = stopProcess.ExitCode; 

                if (exitCode != 0)
                { 
                    result.ErrorDesc = $"-1|Failed to stop service: {stopError}";
                    return result;
                }

                result.ErrorDesc = $"0|Service stopped successfully. Restart will happen in 10 seconds.";

                // Restart service asynchronously
                Task.Run(async () =>
                {
                    try
                    {
                        await Task.Delay(10000);
                        Process startProcess = new Process();
                        startProcess.StartInfo.FileName = scPath;
                        startProcess.StartInfo.Arguments = $"start \"{serviceName}\"";
                        startProcess.StartInfo.UseShellExecute = false;
                        startProcess.StartInfo.RedirectStandardOutput = true;
                        startProcess.StartInfo.RedirectStandardError = true;
                        startProcess.Start();

                        string startOutput = startProcess.StandardOutput.ReadToEnd();
                        string startError = startProcess.StandardError.ReadToEnd();
                        startProcess.WaitForExit();

                        result.ErrorDesc = $"0|Service restarted successfully: {startOutput.Trim()}";
                    }
                    catch (Exception ex)
                    {

                        S5NTPErrorPublisher ErrorPublish = new(appDflts);
                        DataSet dstDB = new();
                        dstDB = ErrorPublish.ErrorPublish(ex,$"{helper_repository.strinternalerror} - RstrtSrvc",this.GetType().Name);
                        result.ErrorDesc = $"-1|Exception while restarting service {serviceName}: {ex.Message}"; ;
                       //  return new SQLInput { ErrorDesc = "-1|Exception while restarting service {serviceName}" };
                    }
                });
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + " - RstrtSrvc", this.GetType().Name);
                return new SQLInput { ErrorDesc = "-1|Internal Error" };
            }

            return result;
        }


    
        [Route("Dev/ChngThrtleVal")]
        [HttpPost]
        public ThrottleValue ChngThrtleVal([FromBody] ThrottleValue parms)
        {

            try
            {
                //dvOps.UpdateConfigFile(parms);
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- ChngThrtleVal", this.GetType().Name);
                return new ThrottleValue { ErrorDesc = "-1|Internal Error" };
            }

            return new ThrottleValue { ErrorDesc = "0|Success" };
        }

        /// <summary>
        /// CHAI - 11/14/2025 - handles requests to fetch the service names present in the appsettings.json
        /// </summary>
        /// <param name="parms"></param>
        /// <returns></returns>

        [Route("Dev/GetServiceNames")]
        [HttpPost]
        public List<SQLInput> GetServiceNames()
        {
            List<SQLInput> responseList = new();

            // If no services in config
            if (appDflts?.Services == null || appDflts.Services.Count == 0)
            {
                responseList.Add(new SQLInput
                {
                    SqlQueryInput = string.Empty,
                    ErrorDesc = "-1|No service names found in configuration"
                });

                return responseList;
            }

            // If services exist
            foreach (var svc in appDflts.Services)
            {
                responseList.Add(new SQLInput
                {
                    SqlQueryInput = svc,       
                    ErrorDesc = "0|Success"
                });
            }

            return responseList;
        }

    }

}
