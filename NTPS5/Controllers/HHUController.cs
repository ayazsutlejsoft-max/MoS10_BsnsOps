using HHUBsnsOps;
using Newtonsoft.Json;
using NTPS5.BsnsOps.Model.Events;
using System.IO;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;

namespace NTPS5.Controllers
{
    public class HHUController : Controller
    {
        private ApplicationDefaults appDflts;
        public helper_repository helper = new();
        public HHUController(IOptions<ApplicationDefaults> ApplicationDefaults)
        {
            appDflts = new ApplicationDefaults();
            appDflts = ApplicationDefaults.Value;
        }

        /// <summary>
        /// ANL - 22/08/2022 - Sync Required Data for HHU
        /// KRTK - 14/02/2023 - Changed input type to the API and modified it to save HHU events
        /// KRTK - 16/02/2023 - Added null object check, gets all sync data if no data is sent to API
        /// ADH  - 05/17/2024 - Added new check to  save user hhu login inactitvity and last login 
        /// <param name="SyncWrpr">to check the sessions and error</param>
        /// </summary>
        /// <returns>
        /// List<SyncWrapper> it's returning a list of user, room, roomset data for HHU
        /// </returns>

        //[Route("HHU/GtSyncAllDtls")]
        //[HttpPost]
        //public SyncWrapper_new GtSyncAllDtls([FromBody] HHUEvntLgrWrpper hhuevntlgr)
        //{
        //    HHUOps hhuops = new(appDflts);
        //    SyncWrapper_new SyncWrpr = new();
        //    string filecontent = "";
        //    //helper_repository 
        //    //BarCommandOps bcops = new(appDflts);

        //    try
        //    {
        //        if (hhuevntlgr.LstPrdExp != null)
        //        {
        //            if (hhuevntlgr.LstPrdExp.Count > 0)
        //                filecontent = $"Date: {DateTime.Now}\r\nUser ID: {0}\r\nPost Data After Sync(JSON Format):";
        //            filecontent += JsonConvert.SerializeObject(hhuevntlgr.LstPrdExp);
        //            helper_repository.WriteToFile(filecontent, appDflts.POSTDATAPATH, appDflts.LOGFILESIZEMB);
        //            hhuops.Save_RmBrInvtoryPrdExp(hhuevntlgr.LstPrdExp);
        //        }
        //        if (hhuevntlgr.LstSyncUser != null)
        //        {
        //            if (hhuevntlgr.LstSyncUser.Count > 0)
        //                filecontent = $"Date: {DateTime.Now}\r\nUser ID: {0}\r\nPost Data After Sync(JSON Format):";
        //            filecontent += JsonConvert.SerializeObject(hhuevntlgr.LstSyncUser);
        //            helper_repository.WriteToFile(filecontent, appDflts.POSTDATAPATH, appDflts.LOGFILESIZEMB);
        //            hhuops.HHUUserLog_Insert(hhuevntlgr.LstSyncUser);
        //        }

        //        if (hhuevntlgr.LstEvnts != null)
        //        {
        //            if (hhuevntlgr.LstEvnts.Count > 0)
        //            {
        //                //Task.Factory.StartNew(() =>
        //                //{
        //                filecontent = $"Date: {DateTime.Now}\r\nUser ID: {0}\r\nPost Data After Sync(JSON Format):";
        //                filecontent += JsonConvert.SerializeObject(hhuevntlgr.LstEvnts);
        //                helper_repository.WriteToFile(filecontent, appDflts.POSTDATAPATH, appDflts.LOGFILESIZEMB);
        //                Comretvalues cmrt = hhuops.SvHhuEvents(hhuevntlgr.LstEvnts, 2);
        //                //    Thread.Yield();
        //                //}, TaskCreationOptions.DenyChildAttach);                        

        //                //if (hhuevntlgr.LstEvnts.First().Event_Src != 1)
        //                //{
        //                //    hhuevntlgr.LstEvnts = null;
        //                //}
        //                //else
        //                //{
        //                //    SyncWrpr.ErrorDesc = "0|Record inserted successfully";
        //                //}
        //            }
        //            //hhuops.Save_HHULogger(HhuEvnts)                    
        //        }
        //        //if(hhuevntlgr.LstHHULogger!=null)
        //        //{
        //        //    if (hhuevntlgr.LstHHULogger.Count > 0)
        //        //        hhuops.Save_HHULogger(hhuevntlgr.LstHHULogger);

        //        //}              

        //        //if (hhuevntlgr.LstEvnts == null)
        //        //{
        //        // SyncWrpr = hhuops.GetAllSyncDtls();
        //        SyncWrpr = hhuops.GetAllSyncDtls_new();
        //        //}
        //    }
        //    catch (Exception ex)
        //    {
        //        S5NTPErrorPublisher ErrorPublish = new(appDflts);
        //        DataSet dstDB = new();
        //        dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GtSyncAllDtls()", this.GetType().Name);
        //        SyncWrpr.ErrorDesc = helper_repository.strinternalerror + "- GtSyncAllDtls()";
        //    }
        //    return SyncWrpr;
        //}

        //[Route("HHUOps/GtSyncRmStRmDtls")]
        //[HttpPost]
        //public SyncRoomSetDtlsWpr GtSyncRmStRmDtls([FromBody] SyncRoomSetDtlsWpr SyncRmStDtls)
        //{
        //    HHUOps GtSyncRmStRmDtls = new(appDflts);

        //    try
        //    {



        //        string Session = helper.GenerateSession(SyncRmStDtls.UserID.ToString());
        //        string SessionChk = helper.SessionCheckWithFlag(Session, SyncRmStDtls.UserID.ToString(), appDflts.TimeOut.ToString());
        //        //string SessionChk = helper.SessionCheckWithFlag(glb.SessionId, glb.UserID.ToString(), appDflts.TimeOut.ToString());


        //        if (SessionChk.Contains("-5"))
        //        {
        //            /// <summary>
        //            /// session expired
        //            /// </summary>
        //            SyncRmStDtls.ErrorDesc = SessionChk;

        //        }
        //        else if (SessionChk.Contains("-6"))
        //        {

        //            /// <summary>
        //            /// invalid session
        //            /// </summary>
        //            SyncRmStDtls.ErrorDesc = SessionChk;

        //        }
        //        /// <summary>
        //        ///  if sessioncheckflag is false -- dont check for session validation and pass the old session object back again
        //        /// </summary>
        //        else if (SessionChk == "false")
        //        {
        //            SyncRmStDtls = GtSyncRmStRmDtls.GetSyncRoomSetDtls();
        //            SyncRmStDtls.SessionId = SyncRmStDtls.SessionId;

        //        }
        //        else
        //        {

        //            SyncRmStDtls = GtSyncRmStRmDtls.GetSyncRoomSetDtls();



        //            /// <summary>
        //            ///  Pass the new generated session object
        //            /// </summary>
        //            string[] arrval = SessionChk.Split('|');
        //            SyncRmStDtls.SessionId = arrval[1];


        //        }



        //    }
        //    catch (Exception ex)
        //    {
        //        S5NTPErrorPublisher ErrorPublish = new(appDflts);
        //        DataSet dstDB = new();
        //        dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GtSyncRmStRmDtls()", this.GetType().Name);
        //        SyncRmStDtls.ErrorDesc = helper_repository.strinternalerror + "- GtSyncRmStRmDtls()";
        //    }
        //    return SyncRmStDtls;
        //}

        /// <summary>
        /// ADH - 16/02/2023 - This Method is used to save HHUEvents along with the Product Expiration
        /// SMR - 06/06/2025 - blocked the insert and Ops process to restrict the API call from BLE app in for MGM
        /// <param name="hhuevntlgr"></param>
        /// </summary>
        /// <returns>
        /// Returns Success or Fail
        /// </returns>

        [Route("HHU/SaveHHUEvents")]
        [HttpPost]
        public Comretvalues Sv_HHUEvents([FromBody] HHUEvntLgrWrpper hhuevntlgr)
        {
            HHUOps hhuops = new(appDflts);
            HHUEvntLgrWrpper SyncWrpr = new();
            string filecontent = "";
            Comretvalues cmrt = new();

            try
            {
                if (hhuevntlgr.LstEvnts != null)
                {
                    Task.Factory.StartNew(() =>
                    {
                        if (hhuevntlgr.LstEvnts.Count > 0)
                            filecontent = $"Date: {DateTime.Now}\r\nUser ID: {0}\r\nPost Data After Done(JSON Format):";
                        filecontent += JsonConvert.SerializeObject(hhuevntlgr.LstEvnts);
                        helper_repository.WriteToFile(filecontent, appDflts.POSTDATAPATH, appDflts.LOGFILESIZEMB);
                        cmrt = hhuops.SvHhuEvents(hhuevntlgr.LstEvnts, 1, null);
                    }, TaskCreationOptions.DenyChildAttach).ConfigureAwait(false);
                    cmrt.Comm_ErrorDesc = "0|Record inserted successfully";
                }

                if (hhuevntlgr.LstPrdExp != null)
                {
                    Task.Factory.StartNew(() =>
                    {
                        if (hhuevntlgr.LstPrdExp.Count > 0)
                            hhuops.Save_RmBrInvtoryPrdExp(hhuevntlgr.LstPrdExp, null);
                    }, TaskCreationOptions.DenyChildAttach).ConfigureAwait(false);
                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- Sv_HHUEvents()", this.GetType().Name);
                cmrt.Comm_ErrorDesc = helper_repository.strinternalerror + "- Sv_HHUEvents()";
            }
            return cmrt;
            //return new Comretvalues { Comm_ErrorDesc = "0|Success" };
        }


        /// <summary>
        /// ADH - 01/07/2024 - This Method is used to save HHUEvents and HHUUser Login and its return the zip Download file as as a response for hhu sync
        /// <param name="hhuevntlgr"></param>
        /// </summary>
        /// <returns>
        /// Returns Success or Fail
        /// </returns>
        [Route("HHU/GtSyncAllDtls_New_Org")]
        [HttpPost]
        public IActionResult GtSyncAllDtls_New_Org([FromBody] HHUEvntLgrWrpper hhuevntlgr)
        {
            HHUOps hhuops = new(appDflts);
            SyncWrapper_new SyncWrpr = new();
            string filecontent = "";
            string fileroombarinventoryjson = "";
            string filenonroombarinventoryjson = "";

            try
            {
                if (hhuevntlgr.LstEvnts != null)
                {
                    if (hhuevntlgr.LstEvnts.Count > 0)
                    {
                        filecontent = $"Date: {DateTime.Now}\r\nUser ID: {0}\r\nPost Data After Sync(JSON Format):";
                        filecontent += JsonConvert.SerializeObject(hhuevntlgr.LstEvnts);
                        helper_repository.WriteToFile(filecontent, appDflts.POSTDATAPATH, appDflts.LOGFILESIZEMB);
                        //filecontent = $"Date: {DateTime.Now}\r\nContent: Insert Events  Method is getting called):";
                        //helper_repository.WriteToFile(filecontent, appDflts.POSTDATAPATH, appDflts.LOGFILESIZEMB);

                        Task.Factory.StartNew(() =>
                        {
                            Comretvalues cmrt = hhuops.SvHhuEvents(hhuevntlgr.LstEvnts, 2, null);
                            //filecontent = $"Date: {DateTime.Now}\r\n Api Success: {cmrt.Comm_ErrorDesc}):";
                            //helper_repository.WriteToFile(filecontent, appDflts.POSTDATAPATH, appDflts.LOGFILESIZEMB);
                        }, CancellationToken.None, TaskCreationOptions.DenyChildAttach, System.Threading.Tasks.TaskScheduler.Default).ConfigureAwait(false);
                    }
                }
                if (hhuevntlgr.LstPrdExp != null)
                {
                    if (hhuevntlgr.LstPrdExp.Count > 0)
                    {
                        filecontent = $"Date: {DateTime.Now}\r\nContent: {0}\r\nPost Data After Sync(JSON Format):";
                        filecontent += JsonConvert.SerializeObject(hhuevntlgr.LstPrdExp);
                        helper_repository.WriteToFile(filecontent, appDflts.POSTDATAPATH, appDflts.LOGFILESIZEMB);
                        //filecontent = $"Date: {DateTime.Now}\r\nContent: Save Product Expiration Method is getting called):";
                        //helper_repository.WriteToFile(filecontent, appDflts.POSTDATAPATH, appDflts.LOGFILESIZEMB);
                        Task.Factory.StartNew(() =>
                        {
                            hhuops.Save_RmBrInvtoryPrdExp(hhuevntlgr.LstPrdExp, null);
                        }, CancellationToken.None, TaskCreationOptions.DenyChildAttach, System.Threading.Tasks.TaskScheduler.Default).ConfigureAwait(false);
                    }
                }
                if (hhuevntlgr.LstSyncUser != null)
                {
                    if (hhuevntlgr.LstSyncUser.Count > 0)
                    {
                        filecontent = $"Date: {DateTime.Now}\r\nUser ID: {0}\r\nPost Data After Sync(JSON Format):";
                        filecontent += JsonConvert.SerializeObject(hhuevntlgr.LstSyncUser);
                        helper_repository.WriteToFile(filecontent, appDflts.POSTDATAPATH, appDflts.LOGFILESIZEMB);
                        Task.Factory.StartNew(() =>
                        {
                            hhuops.HHUUserLog_Insert(hhuevntlgr.LstSyncUser, null);
                        }, CancellationToken.None, TaskCreationOptions.DenyChildAttach, System.Threading.Tasks.TaskScheduler.Default).ConfigureAwait(false);
                    }
                }
                filecontent = $"Date: {DateTime.Now}\r\n Content: The GetSync Method is getting called ):";
                helper_repository.WriteToFile(filecontent, appDflts.POSTDATAPATH, appDflts.LOGFILESIZEMB);
                SyncWrpr = hhuops.GetAllSyncDtls_new();
                // Prepare file for LstRoomBarInventory
                if (SyncWrpr.LstRoomBarInventory != null && SyncWrpr.LstRoomBarInventory.Count > 0)
                {
                    //filecontentInventory = $"Date: {DateTime.Now}\r\nUser ID: {0}\r\nLstRoomBarInventory Data (JSON Format):";
                    fileroombarinventoryjson += JsonConvert.SerializeObject(SyncWrpr.LstRoomBarInventory, Formatting.Indented);
                    //helper_repository.WriteToFile(filecontentInventory, appDflts.POSTDATAPATH, appDflts.LOGFILESIZEMB);
                }

                // Remove LstRoomBarInventory from SyncWrpr for non-inventory file content
                var nonInventorySyncWrpr = SyncWrpr;
                nonInventorySyncWrpr.LstRoomBarInventory = null;

                // Serialize SyncWrapper object without LstRoomBarInventory
                string jsonNonInventory = JsonConvert.SerializeObject(nonInventorySyncWrpr, Formatting.Indented);
                filenonroombarinventoryjson += jsonNonInventory;
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GtSyncAllDtls()", this.GetType().Name);
                SyncWrpr.ErrorDesc = helper_repository.strinternalerror + "- GtSyncAllDtls()";
            }

            try
            {
                using (var memoryStream = new MemoryStream())
                {
                    using (var archive = new ZipArchive(memoryStream, ZipArchiveMode.Create, true))
                    {
                        if (!string.IsNullOrEmpty(filenonroombarinventoryjson))
                        {
                            var entry = archive.CreateEntry($"{Guid.NewGuid()}_SyncData_WithoutRoombarInventory.txt");
                            using (var entryStream = entry.Open())
                            using (var streamWriter = new StreamWriter(entryStream))
                            {
                                var fileContent1 = filenonroombarinventoryjson; //(filenonroombarinventoryjson);
                                streamWriter.Write(fileContent1);
                            }
                        }

                        if (!string.IsNullOrEmpty(fileroombarinventoryjson))
                        {
                            var entry = archive.CreateEntry($"{Guid.NewGuid()}_SyncData_WithRoombarInventory.txt");
                            using (var entryStream = entry.Open())
                            using (var streamWriter = new StreamWriter(entryStream))
                            {
                                var fileContent2 = fileroombarinventoryjson;
                                streamWriter.Write(fileContent2);
                            }
                        }
                    }
                    memoryStream.Seek(0, SeekOrigin.Begin);
                    return File(memoryStream.ToArray(), "application/zip", $"{Guid.NewGuid()}_SyncData.zip");
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GtSyncAllDtls_New()", this.GetType().Name);
                SyncWrpr.ErrorDesc = helper_repository.strinternalerror + "- GtSyncAllDtls_New()";
                return StatusCode(500, $"Failed to create ZIP file: {ex.Message}");
            }
        }


        /// <summary>
        /// SMR - 08/05/2025
        /// Processes synchronization data received from a Handheld Unit (HHU), including user logs, event logs,
        /// and product expiration details. Retrieves relevant data from the server, packages it into a ZIP file,
        /// and returns it to the client. Also queues background tasks for data persistence.
        /// SMR - 09/08/2025
        /// 1. Added null check for hhu object
        /// 2. Reduced the delay from 5 mins to 10 sec before pushing the events to the database
        /// 3. Added count check before making the save db call
        /// 4. Collect the logs and print at a time and reduce the file I/O operation
        /// </summary>
        /// <param name="hhuevntlgr">
        /// An object containing lists of HHU events, product expiration data, and user logs to be synchronized with the server.
        /// </param>
        /// <returns>
        /// A ZIP file containing serialized server-side synchronization data, split between roombar and non-roombar inventory.
        /// </returns>
        /// <remarks>
        /// <para>This method performs the following steps:</para>
        /// <list type="number">
        /// <item>Generates a unique traceable ID for logging and processing.</item>
        /// <item>Logs the initiation of the sync process.</item>
        /// <item>If user logs are present, inserts them using <c>HHUUserLog_Insert</c> and pass the unique ID to trace the call when the background task executes it.</item>
        /// <item>Fetches all sync details from the server using <c>GetAllSyncDtls_new</c>.</item>
        /// <item>Updates the <c>RRfDt_Status</c> and <c>RmBar_Status_Str</c> of each room in <c>SyncWrpr.LstSyncRoomDetails</c>
        /// based on refill status events found in <c>hhuevntlgr.LstEvnts</c>.</item>
        /// <item>Serializes sync data, separates roombar inventory from the rest, and logs the processing time.</item>
        /// <item>Creates a ZIP file in memory containing the serialized JSON data.</item>
        /// <item>Logs ZIP file creation steps and any errors during packaging.</item>
        /// <item>Starts background asynchronous tasks (after a delay) to insert events and product expirations and pass the unique ID to trace the call when the background task executes it.</item>
        /// <item>Returns the ZIP file in the HTTP response.</item>
        /// </list>
        /// <para>In case of any exception, errors are logged using <c>S5NTPErrorPublisher</c>.</para>
        /// </remarks>
        /// <response code="200">Returns a ZIP file containing the synchronized data.</response>
        /// <response code="500">If there is an error during ZIP creation or data processing.</response>
        [Route("HHU/GtSyncAllDtls_New")]
        [HttpPost]
        public IActionResult GtSyncAllDtls_New([FromBody] HHUEvntLgrWrpper hhuevntlgr)
        {
            HHUOps hhuops = new(appDflts);
            SyncWrapper_new SyncWrpr = new();
            string fileroombarinventoryjson = "";
            string filenonroombarinventoryjson = "";
            DateTime syncstartTime = DateTime.Now;
            DateTime dt1 = DateTime.Now;
            List<Task> backgroundTasks = new();
            using var memoryStream = new MemoryStream();
            StringBuilder logBldr = new();
            string uniqueId = Convert.ToBase64String(Guid.NewGuid().ToByteArray()).Replace("=", "").Replace("+", "-").Replace("/", "_").Substring(0, 6);
            try
            {
                logBldr.AppendLine($"Date: {syncstartTime}\r\nContent: The GtSyncAllDtls_New Method is getting called with caller ID {uniqueId}");

                if(hhuevntlgr?.LstSyncUser?.Count > 0)
                {
                    logBldr.AppendLine($"Date: {DateTime.Now}\r\nUser Log data is received from HHU with caller ID {uniqueId} : {JsonConvert.SerializeObject(hhuevntlgr.LstSyncUser)}");
                    hhuops.HHUUserLog_Insert(hhuevntlgr.LstSyncUser, uniqueId);
                }

                dt1 = DateTime.Now;
                logBldr.AppendLine($"Date: {DateTime.Now}\r\nContent: sync SP call process started with caller ID {uniqueId} at {dt1}");
                SyncWrpr = hhuops.GetAllSyncDtls_new();
                logBldr.AppendLine(
                    $"Date: {DateTime.Now}\r\nContent: Total time taken for the sync SP call with caller ID {uniqueId} is {DateTime.Now - dt1}"
                );

                dt1 = DateTime.Now;
                logBldr.AppendLine(
                    $"Date: {DateTime.Now}\r\nContent: JSON mapping for refill status with caller ID {uniqueId} started at {dt1}"
                );
                // KRTK - 05/10/2025 - Added to update the RRfDt_Status if it is not matching with HHU data
                if (hhuevntlgr?.LstEvnts?.Count > 0 && SyncWrpr?.LstSyncRoomDetails.Count > 0)
                {
                    //SMR - 06/02/2025
                    //pick the latest refill info in case of multiple refill events are available in the refill list as dictionary wont allow duplicate key
                    //only the last refill status will reflect for the each bar -
                    Dictionary<int, string> DictRflSts = hhuevntlgr.LstEvnts
                        .Where(w => w.Event_Type.StartsWith("REFILL_STATUS_"))
                        .GroupBy(w => w.Bar_ID)
                        .Select(g => g.OrderByDescending(e => e.Event_OccTimeStamp).FirstOrDefault())
                        .Select(w =>
                            {
                                bool _BarID = int.TryParse(w.Bar_ID, out int BarID);
                                string? RmRflDtSts = w.Event_Type.Split("REFILL_STATUS_")[1];
                                return new
                                {
                                    BarID = _BarID ? BarID : -1,
                                    // In HHU we are using VISITED_REFILLED_NONE instead of VISITED_NOT_REFILLED, hence need to replace it if found
                                    RmRflDtSts = RmRflDtSts == "VISITED_REFILLED_NONE" ? "VISITED_NOT_REFILLED" : RmRflDtSts
                                };
                            })
                        .Where(x => x.BarID > 0 && x.RmRflDtSts != null).ToDictionary(w => w.BarID, w => w.RmRflDtSts);

                    if (DictRflSts.Count > 0)
                    {
                        foreach (var i in SyncWrpr.LstSyncRoomDetails)
                        {
                            if (int.TryParse(i.Bar_barId, out int BarID) && BarID > 0 && DictRflSts.TryGetValue(BarID, out string RmRflDtSts) && i.RRfDt_Status.ToString() != RmRflDtSts && Enum.TryParse(RmRflDtSts, out RoomRefillDataStatus result))
                            {
                                i.RRfDt_Status = result;
                                i.RmBar_Status_Str = RmRflDtSts;
                            }
                        }
                    }
                }
                logBldr.AppendLine(
                    $"Date: {DateTime.Now}\r\nContent: Total time taken for the JSON mapping for refill status with caller ID {uniqueId} is {DateTime.Now - dt1}"
                );

                if (SyncWrpr.LstRoomBarInventory?.Count > 0)
                {
                    fileroombarinventoryjson = JsonConvert.SerializeObject(SyncWrpr.LstRoomBarInventory, Formatting.Indented);
                }
                SyncWrpr.LstRoomBarInventory = null;
                filenonroombarinventoryjson = JsonConvert.SerializeObject(SyncWrpr, Formatting.Indented);
                
                try
                {
                    dt1 = DateTime.Now;
                    logBldr.AppendLine(
                        $"Date: {DateTime.Now}\r\nContent: File creation started for sync with caller ID {uniqueId} at {dt1}"
                    );
                    using (var archive = new ZipArchive(memoryStream, ZipArchiveMode.Create, true))
                    {
                        if (!string.IsNullOrWhiteSpace(filenonroombarinventoryjson))
                        {
                            AddToZip(archive, $"{Guid.NewGuid()}_SyncData_WithoutRoombarInventory.txt", filenonroombarinventoryjson);
                        }

                        if (!string.IsNullOrWhiteSpace(fileroombarinventoryjson))
                        {
                            AddToZip(archive, $"{Guid.NewGuid()}_SyncData_WithRoombarInventory.txt", fileroombarinventoryjson);
                        }
                    }
                    memoryStream.Seek(0, SeekOrigin.Begin);
                    logBldr.AppendLine(
                        $"Date: {DateTime.Now}\r\nContent: File creation with caller ID {uniqueId} is completed with in {DateTime.Now - dt1}"
                    );
                }
                catch (Exception ex)
                {
                    S5NTPErrorPublisher errorPublisher = new S5NTPErrorPublisher(appDflts);
                    errorPublisher.ErrorPublish(ex, helper_repository.strinternalerror + "- GtSyncAllDtls_New()", GetType().Name);
                    return StatusCode(500, $"Failed to create ZIP file: {ex.Message}");
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher errorPublisher = new S5NTPErrorPublisher(appDflts);
                errorPublisher.ErrorPublish(ex, helper_repository.strinternalerror + "- GtSyncAllDtls_New()", GetType().Name);
                SyncWrpr.ErrorDesc = helper_repository.strinternalerror + "- GtSyncAllDtls()";
            }


            _ = Task.Run(async () =>
            {
                // KRTK - 08/18/2025 - Reduced delay to 1 sec
                await Task.Delay(TimeSpan.FromSeconds(10)); //Delay for 5 minutes before processing the save operation

                if(hhuevntlgr?.LstEvnts.Count() > 0)
                {
                    await LogAndProcessAsync(hhuevntlgr?.LstEvnts, "Insert Events", data =>
                    {
                        return Task.Run(() => hhuops.SvHhuEvents_newAsync(data, 2, uniqueId));
                    }, backgroundTasks);
                }

                if (hhuevntlgr?.LstPrdExp.Count() > 0)
                {
                    await LogAndProcessAsync(hhuevntlgr?.LstPrdExp, "Product Expiration", data =>
                    {
                        return Task.Run(() => hhuops.Save_RmBrInvtoryPrdExp(data, uniqueId));
                    }, backgroundTasks);
                }
                //await LogAndProcessAsync(hhuevntlgr.LstSyncUser, "User Sync", data =>
                //{
                //    return Task.Run(() => hhuops.HHUUserLog_Insert(data));
                //}, backgroundTasks);
            });
            logBldr.AppendLine($"Date: {DateTime.Now}\r\nContent: Total time taken for the sync process with caller ID {uniqueId} is {DateTime.Now - syncstartTime}");

            helper_repository.WriteToFile(
                    logBldr.ToString(),
                    appDflts.POSTDATAPATH,
                    appDflts.LOGFILESIZEMB
            );

            return File(memoryStream.ToArray(), "application/zip", $"{Guid.NewGuid()}_SyncData.zip");
        }

        /// <summary>
        /// SMR - 05/08/2025
        /// Adds a new file with the specified content to a given <see cref="ZipArchive"/>.
        /// </summary>
        /// <param name="archive">The <see cref="ZipArchive"/> to which the file will be added.</param>
        /// <param name="fileName">The name of the file to be created inside the ZIP archive.</param>
        /// <param name="content">The textual content to be written into the new file.</param>
        /// <remarks>
        /// This method creates a new entry in the specified ZIP archive and writes the provided string content to it.
        /// If an entry with the same name already exists, it will be overwritten depending on the <see cref="ZipArchiveMode"/> used when the archive was created.
        /// </remarks>
        private void AddToZip(ZipArchive archive, string fileName, string content)
        {
            var entry = archive.CreateEntry(fileName);
            using var entryStream = entry.Open();
            using var writer = new StreamWriter(entryStream);
            writer.Write(content);
        }

        /// <summary>
        /// SMR - 05/08/2025
        /// Logs information about the processing context and data, then invokes the provided asynchronous processing function.
        /// </summary>
        /// <typeparam name="T">The type of the data items in the list to be processed.</typeparam>
        /// <param name="dataList">The list of data items to log and process.</param>
        /// <param name="context">A string representing the context or source of the data, used for logging purposes.</param>
        /// <param name="processFunc">An asynchronous function that performs the processing of the data list.</param>
        /// <param name="taskCollector">
        /// A list used to collect the created processing task for later awaiting or tracking. The new task is added only if <paramref name="dataList"/> is non-null and contains items.
        /// </param>
        /// <remarks>
        /// If <paramref name="dataList"/> is null or empty, no processing occurs and no task is added to <paramref name="taskCollector"/>.
        /// This method logs the invocation and contents of <paramref name="dataList"/> (in JSON format) to the log file specified in application defaults.
        /// </remarks>
        private Task LogAndProcessAsync<T>(List<T> dataList, string context, Func<List<T>, Task> processFunc, List<Task> taskCollector)
        {
            helper_repository.WriteToFile(
                    $"Date: {DateTime.Now}\r\nContent: LogAndProcessAsync method is called for {context}",
                    appDflts.POSTDATAPATH,
                    appDflts.LOGFILESIZEMB
                );

            if (dataList?.Count > 0)
            {
                string content = $"Date: {DateTime.Now}\r\nContext: {context}\r\nPost Data (JSON Format): {JsonConvert.SerializeObject(dataList)}";
                helper_repository.WriteToFile(content, appDflts.POSTDATAPATH, appDflts.LOGFILESIZEMB);

                var task = processFunc(dataList); //.ConfigureAwait(false);
                taskCollector.Add(task);
            }

            return Task.CompletedTask;
        }

        /// <summary>
        /// KRTK - 08/18/2025
        /// Saves the zip file uploaded by HHU tablet in a specified location stored in HHUDATAPATH setting, under a folder with tablet's name
        /// Creates the folder path if it doesn't exist
        /// It can save multiple zip files
        /// </summary>
        [Route("HHU/SvHhuData")]
        [HttpPost]
        public Comretvalues SvHhuData()
        {
            Comretvalues cmrt = new();
            try
            {
                if (Request.Form.Files.Count > 0)
                {

                    cmrt.Comm_ErrorDesc = "0|Successfully copied ";
                    List<string> temp = new();
                    for(int i=0; i<Request.Form.Files.Count; i++)
                    {
                        var file = Request.Form.Files[i];

                        if (file.ContentType.Split("/")[1] == "zip")
                        {
                            string fileName = file.FileName.Split(".")[0];
                            string tablet = fileName.Split("_")[0];
                            string folderPath = appDflts.HHUDATAPATH + "\\" + tablet;
                            DirectoryInfo info = new DirectoryInfo(folderPath);
                            if (!info.Exists)
                            {
                                info.Create();
                            }

                            string path = Path.Combine(folderPath, fileName + $"_{DateTime.Now.ToString("MM_dd_yyyy_HH_mm_ss")}.zip");
                            using (FileStream outputFileStream = new FileStream(path, FileMode.Create))
                            {
                                file.CopyTo(outputFileStream);
                                temp.Add(fileName);
                            }
                        }
                        else
                        {
                            cmrt = new Comretvalues { Comm_ErrorDesc = "-1|Not a zip file" };
                        }
                    }
                    cmrt.Comm_ErrorDesc += string.Join(", ", temp); 
                }
                else
                {
                    cmrt = new Comretvalues { Comm_ErrorDesc = "-1|No zip files are present" };
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + " - SvHhuData()", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- SvHhuData()" };
            }
            return cmrt;
        }
    }
}
