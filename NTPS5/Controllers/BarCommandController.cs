using NTPS5.BsnsOps.BarEventsOps;
using NTPS5.BsnsOps.Model.Events;
using S5NTP.BarCommandBsnsOps;
using UserBsnsOps;

namespace NTPS5.Controllers
{
    public class BarCommandController : Controller
    {
        private ApplicationDefaults appDflts;
        helper_repository helper = new();

        /// <summary>
        /// Pick Config setting from appsettings.json
        /// </summary>
        /// <param name="ApplicationDefaults"></param>
        public BarCommandController(IOptions<ApplicationDefaults> ApplicationDefaults)
        {
            appDflts = new ApplicationDefaults();
            appDflts = ApplicationDefaults.Value;
        }

        /// <summary>
        /// SMR - 08/20/2022 - Send Bar Commands
        /// </summary>
        /// <param name="BarObj"></param>
        /// <returns></returns>
        [Route("BarCmd/BrCmdSnd")]
        [HttpPost]
        public List<Comretvalues> BarCommandSend([FromBody] BarCmdWrpr BarObj)
        {
            BarCommandOps bmdops = new(appDflts);
            List<Comretvalues> cmrt = new();
            try
            {
                /// <summary>
                /// ADR -- 09/03/2022 -- addition of session validation for every api call
                /// Before doing any operation check for session expires or not
                /// 1 - session check flag should be true for this operation. if flag is true then check for session validation otherwise just skip the session validation step.
                /// 2 - if session does not expire then generate a new one and pass to front end.
                /// 3 - if expires then doesnot aliow to do any operation and log out.
                /// 4 - if wrong session passed then Check and pass invalid session.
                /// </summary>
                /// <returns>
                /// [Comretvalues] - Flag (Success/Fail) for Session
                /// </returns>
                string Session = helper.GenerateSession(BarObj.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, BarObj.UserID.ToString(), appDflts.TimeOut.ToString());
                //string SessionChk = helper.SessionCheckWithFlag(BarmdlObj.SessionId, BarmdlObj.UserID.ToString(), appDflts.TimeOut.ToString());

                if (SessionChk.Contains("-5"))
                {
                    /// <summary>
                    /// session expired
                    /// </summary>
                    cmrt = new List<Comretvalues> { new Comretvalues { Comm_ErrorDesc = SessionChk } };
                }
                else if (SessionChk.Contains("-6"))
                {
                    /// <summary>
                    /// invalid session
                    /// </summary>
                    cmrt = new List<Comretvalues> { new Comretvalues { Comm_ErrorDesc = SessionChk } };
                }

                /// <summary>
                ///  if sessioncheckflag is false -- dont check for session validation and pass the old session object back again
                /// </summary>

                else if (SessionChk == "false")
                {
                    cmrt = bmdops.SendBarCommands(BarObj);
                    cmrt.First().SessionId = BarObj.SessionId;
                }
                else
                {
                    cmrt = bmdops.SendBarCommands(BarObj);
                    /// <summary>
                    ///  Pass the new generated session object
                    /// </summary>
                    string[] arrval = SessionChk.Split('|');
                    cmrt.First().SessionId = arrval[1];
                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + " - BarCommandSend()", this.GetType().Name);
                cmrt = new List<Comretvalues> { new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- BarCommandSend()" } };
                //bmdops.ErrorDesc = "-1 | Internal Server Error - UserLogin";
            }
            return cmrt;
        }

        /// <summary>
        /// SMR - 08/20/2022 - get bar comand status
        /// </summary>
        /// <param name="BarObj"></param>
        /// <returns></returns>
        [Route("BarCmd/CmdSts")]
        [HttpPost]
        public List<BarCommandInProcess_SS> GtCmdSts([FromBody] BarCmdWrpr BarObj)
        {
            List<BarCommandInProcess_SS> cmrt = new();
            BarCommandOps bmdops = new(appDflts);
            try
            {
               // cmrt = bmdops.getCommandLog(BarObj);
                cmrt = bmdops.GetCommandStatus(BarObj);
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + " - GtCmdSts()", this.GetType().Name);
                cmrt = new List<BarCommandInProcess_SS> { new BarCommandInProcess_SS { ErrorDesc = helper_repository.strinternalerror + "- GtCmdSts()" } };
                //bmdops.ErrorDesc = "-1 | Internal Server Error - UserLogin";
            }
            return cmrt;
        }

        //Call to trigger bar commands -- A Bar Command API running as a windows    service
        [Route("BarCmd/Trgwnapisrvc")]
        [HttpPost]
        //public Comretvalues TrgWinApiSrvc([FromBody] BarCmdWrpr BarObj)
        //{
        //    Comretvalues cmrt = new();
        //    BarCommandOps bmdops = new(appDflts);
        //    try
        //    {
        //        BarCmdStbWrprSrvc obj = new BarCmdStbWrprSrvc { 
        //                        BrcmdStbObj = new BarCommandInProcess_SS 
        //                            { 
        //                                BCS_CmdStr = "02 82 02 14 32 30 31 00 00 00 00 00 00 00 00 00 00 00 00 00 2e 6e 00 00 0f 5a 03", 
        //                                BCS_IPAddrs = "192.168.0.111", 
        //                            BCS_Session = "ygyfasy76" 
        //                            } 
        //                        };
        //        bmdops.ExtApicall("http://localhost:5120", "/Home/HmeTest", obj);
        //    }
        //    catch (Exception ex)
        //    {
        //        S5NTPErrorPublisher ErrorPublish = new(appDflts);
        //        DataSet dstDB = new();
        //        dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + " - GtCmdSts()", this.GetType().Name);
        //      //  cmrt = new List<BarCommandInProcess_SS> { new BarCommandInProcess_SS { ErrorDesc = helper_repository.strinternalerror + "- GtCmdSts()" } };
        //        //bmdops.ErrorDesc = "-1 | Internal Server Error - UserLogin";
        //    }
        //    return cmrt;
        //}

        /// <summary>
        ///  Anl-18-08-2022,Api to get data from GetBarCommlog function and from BarCommandInProcess_SS DB table
        ///  <param name="BarObj">Pass only for use of Error and Session Check</param>
        ///  <returns>
        ///     [List<BarCommandInProcess_SS>]list from BarCommandInProcess_SS Table
        /// </returns>
        /// </summary>

        [Route("BarCmd/GtMntrLp")]
        [HttpPost]
        public List<BarCommandInProcess_SS> GtMntrLp([FromBody] BarCommandInProcess_SS BarObj)
        {
            List<BarCommandInProcess_SS> cmrt = new();
            BarCommandOps bmdops = new(appDflts);
            //try
            //{
            //    cmrt = bmdops.GetBarCommlog();
            //}
            try
            {
                string Session = helper.GenerateSession(BarObj.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, BarObj.UserID.ToString(), appDflts.TimeOut.ToString());
                //string SessionChk = helper.SessionCheckWithFlag(BarmdlObj.SessionId, BarmdlObj.UserID.ToString(), appDflts.TimeOut.ToString());

                if (SessionChk.Contains("-5"))
                {
                    /// <summary>
                    /// session expired
                    /// </summary>
                    cmrt = new List<BarCommandInProcess_SS> { new BarCommandInProcess_SS { ErrorDesc = SessionChk } };
                }
                else if (SessionChk.Contains("-6"))
                {
                    /// <summary>
                    /// invalid session
                    /// </summary>
                    cmrt = new List<BarCommandInProcess_SS> { new BarCommandInProcess_SS { ErrorDesc = SessionChk } };
                }

                /// <summary>
                ///  if sessioncheckflag is false -- dont check for session validation and pass the old session object back again
                /// </summary>

                else if (SessionChk == "false")
                {
                    cmrt = bmdops.GetBarCommlog();
                    cmrt.First().SessionId = BarObj.SessionId;
                }
                else
                {
                    cmrt = bmdops.GetBarCommlog();
                    /// <summary>
                    ///  Pass the new generated session object
                    /// </summary>
                    string[] arrval = SessionChk.Split('|');
                    cmrt.First().SessionId = arrval[1];
                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + " - GtMntrLp()", this.GetType().Name);
                cmrt = new List<BarCommandInProcess_SS> { new BarCommandInProcess_SS { ErrorDesc = helper_repository.strinternalerror + "- GtMntrLp()" } };
                //bmdops.ErrorDesc = "-1 | Internal Server Error - UserLogin";
            }
            return cmrt;
        }

        /// <summary>
        /// SMR - 08/20/2022 - api to be call from api service 
        /// - once the bar commands are sent - then update the status of it in db
        /// </summary>
        /// <param name="BarObj"></param>
        /// <returns></returns>
        [Route("BarCmd/SndBrCmdRplySts")]
        [HttpPost]
        public Comretvalues UpdtBarCmdSts([FromBody] BarCmdStbWrprSrvc BarObj)
        {
            Comretvalues cmrt = new();
            BarCommandOps bmdops = new(appDflts);
            try
            {
                //cmrt = bmdops.UpdateCommandStatusAfterSend(BarObj.BrcmdStbObj);
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + " - UpdtBarCmdSts()", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- UpdtBarCmdSts()" } ;
                //bmdops.ErrorDesc = "-1 | Internal Server Error - UserLogin";
            }
            return cmrt;
        }

        [Route("BarCmd/GetPmsStatus")]
        [HttpPost]
        public Comretvalues GetPmsStatus()
        {
            Comretvalues cmrt = new();
            BarCommandOps bmdops = new(appDflts);
            try
            {
                cmrt = bmdops.ExtApicallForPmsStatusDown();
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + " - GetPmsStatus()", this.GetType().Name);
                cmrt.Comm_ErrorDesc = helper_repository.strinternalerror + " - GetPmsStatus()";
                //bmdops.ErrorDesc = "-1 | Internal Server Error - UserLogin";
            }
            return cmrt;
        }

        // KRTK - 07/23/2025 - Added event generation
        // KRTK - 07/24/2025 - Added session check
        // KRTK - Fixed issue with event generation
        [Route("BarCmd/PmsRestart")]
        [HttpPost]
        public Comretvalues PmsRestart([FromBody] Comretvalues cmrt)
        {
            BarCommandOps bmdops = new(appDflts);
            EventOps evntOps = new(appDflts);
            UserOps usrOps = new(appDflts);
            try
            {
                /// <summary>
                /// ADR -- 09/03/2022 -- addition of session validation for every api call
                /// Before doing any operation check for session expires or not
                /// 1 - session check flag should be true for this operation. if flag is true then check for session validation otherwise just skip the session validation step.
                /// 2 - if session does not expire then generate a new one and pass to front end.
                /// 3 - if expires then doesnot aliow to do any operation and log out.
                /// 4 - if wrong session passed then Check and pass invalid session.
                /// </summary>
                /// <returns>
                /// [Comretvalues] - Flag (Success/Fail) for Session
                /// </returns>
                string Session = helper.GenerateSession(cmrt.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, cmrt.UserID.ToString(), appDflts.TimeOut.ToString());
                //string SessionChk = helper.SessionCheckWithFlag(BarmdlObj.SessionId, BarmdlObj.UserID.ToString(), appDflts.TimeOut.ToString());

                if (SessionChk.Contains("-5"))
                {
                    /// <summary>
                    /// session expired
                    /// </summary>
                    cmrt.Comm_ErrorDesc = SessionChk;
                }
                else if (SessionChk.Contains("-6"))
                {
                    /// <summary>
                    /// invalid session
                    /// </summary>
                    cmrt.Comm_ErrorDesc = SessionChk;
                }

                /// <summary>
                ///  if sessioncheckflag is false -- dont check for session validation and pass the old session object back again
                /// </summary>

                else if (SessionChk == "false")
                {
                    cmrt.Comm_ErrorDesc = bmdops.ExtApicallToPmsRestart().Comm_ErrorDesc;
                    cmrt.SessionId = cmrt.SessionId;
                }
                else
                {
                    cmrt.Comm_ErrorDesc = bmdops.ExtApicallToPmsRestart().Comm_ErrorDesc;
                    /// <summary>
                    ///  Pass the new generated session object
                    /// </summary>
                    string[] arrval = SessionChk.Split('|');
                    cmrt.SessionId = arrval[1];
                }

                string temp = usrOps.GetUserInformation(new Users() { UserID = cmrt.UserID }).First().User_FirstName;
                Events evnt = new Events
                {
                    Event_Type = "PMS Restart Request",
                    Event_RoomID = 0,
                    Event_RoomNumber = "",
                    Event_UserID = cmrt.UserID,
                    Event_UserName = $"{temp}",
                    Event_DoorCode = "NONE",
                    Event_SafeCode = "NONE",
                    Event_Desc = $"PMS Restart request has been initiated by {temp}",
                    Event_CreateTime = DateTime.Now
                };
                evntOps.Events_Save(evnt);

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + " - PmsRestart()", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + " - PmsRestart()" };
                //bmdops.ErrorDesc = "-1 | Internal Server Error - UserLogin";
            }
            return cmrt;
        }

        [Route("BarCmd/GetInnerState")]
        [HttpPost]
        public Comretvalues GetInnerState()
        {
            Comretvalues cmrt = new();
            BarCommandOps bmdops = new(appDflts);
            try
            {
                cmrt = bmdops.ExtApicallToGetInnerState();
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + " - GetInnerState()", this.GetType().Name);
                cmrt.Comm_ErrorDesc = helper_repository.strinternalerror + " - GetInnerState()";
            }
            return cmrt;
        }

        [Route("BarCmd/EnableOfflineMode")]
        [HttpPost]
        public Comretvalues EnableOfflineMode()
        {
            Comretvalues cmrt = new();
            BarCommandOps bmdops = new(appDflts);
            try
            {
                cmrt = bmdops.ExtApicallToEnableOfflineMode();
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + " - EnableOfflineMode()", this.GetType().Name);
                cmrt.Comm_ErrorDesc = helper_repository.strinternalerror + " - EnableOfflineMode()";
            }
            return cmrt;
        }

        /// <summary>
        /// KRTK - 11/22/2023 - Gets alarm info for Front-end from BarCmdAPI
        /// </summary>
        /// <returns>List<AlarmReport></returns>
        [Route("BarCmd/GetAlarmReports")]
        [HttpPost]
        public List<AlarmReport> GetAlarmReports()
        {
            List<AlarmReport> result = new();
            BarCommandOps bmdops = new(appDflts);
            try
            {
                result = bmdops.ExtApicallForAlarmReports();
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + " - GetAlarmReports()", this.GetType().Name);
                result = new() { new() { ErrorDesc = helper_repository.strinternalerror + " - GetAlarmReports()" } };
            }
            return result;
        }

        /// <summary>
        /// KRTK - 11/22/2023 - Deletes info of bars from given alarm reports from BarCmdAPI
        /// </summary>
        /// <returns>Comretvalues</returns>
        [Route("BarCmd/DelAlarmReports")]
        [HttpPost]
        public Comretvalues DelAlarmReports([FromBody] List<AlarmReport> ar)
        {
            Comretvalues cmrt = new();
            BarCommandOps bmdops = new(appDflts);
            try
            {
                cmrt = bmdops.ExtApicallToDelAlarmReports(ar);
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + " - DelAlarmReports()", this.GetType().Name);
                cmrt = new() { Comm_ErrorDesc = helper_repository.strinternalerror + " - DelAlarmReports()" };
            }
            return cmrt;
        }

        /// <summary>
        /// KRTK - 09/17/2024 - Gets Database backup files from Alarm service
        /// </summary>
        /// <returns>List<string></returns>
        [Route("BarCmd/GetBackupFiles")]
        [HttpPost]
        public List<string> GetBackupFiles([FromBody] Comretvalues cmrt)
        {
            List<string> result = new();
            BarCommandOps bmdops = new(appDflts);
            try
            {
                /// <summary>
                /// ADR -- 09/03/2022 -- addition of session validation for every api call
                /// Before doing any operation check for session expires or not
                /// 1 - session check flag should be true for this operation. if flag is true then check for session validation otherwise just skip the session validation step.
                /// 2 - if session does not expire then generate a new one and pass to front end.
                /// 3 - if expires then doesnot aliow to do any operation and log out.
                /// 4 - if wrong session passed then Check and pass invalid session.
                /// </summary>
                /// <returns>
                /// [Comretvalues] - Flag (Success/Fail) for Session
                /// </returns>
                string Session = helper.GenerateSession(cmrt.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, cmrt.UserID.ToString(), appDflts.TimeOut.ToString());

                if (SessionChk.Contains("-5"))
                {
                    /// <summary>
                    /// session expired
                    /// </summary>
                    cmrt = new() { Comm_ErrorDesc = SessionChk };
                }
                else if (SessionChk.Contains("-6"))
                {
                    /// <summary>
                    /// invalid session
                    /// </summary>
                    cmrt = new() { Comm_ErrorDesc = SessionChk };
                }

                /// <summary>
                ///  if sessioncheckflag is false -- dont check for session validation and pass the old session object back again
                /// </summary>

                else if (SessionChk == "false")
                {
                    result = bmdops.ExtApicallToGetBackupFiles();
                }
                else
                {
                    result = bmdops.ExtApicallToGetBackupFiles();
                    /// <summary>
                    ///  Pass the new generated session object
                    /// </summary>
                    string[] arrval = SessionChk.Split('|');
                    cmrt.SessionId = arrval[1];
                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + " - GetBackupFiles()", this.GetType().Name);
            }
            return result;
        }

        /// <summary>
        /// KRTK - 09/17/2024 - Restores a backup file
        /// </summary>
        /// <returns>Comretvalues</returns>
        [Route("BarCmd/RestoreBackup")]
        [HttpPost]
        public Comretvalues RestoreBackup([FromBody] Comretvalues cmrt)
        {
            BarCommandOps bmdops = new(appDflts);
            Comretvalues cmrt1 = new();
            try
            {
                /// <summary>
                /// ADR -- 09/03/2022 -- addition of session validation for every api call
                /// Before doing any operation check for session expires or not
                /// 1 - session check flag should be true for this operation. if flag is true then check for session validation otherwise just skip the session validation step.
                /// 2 - if session does not expire then generate a new one and pass to front end.
                /// 3 - if expires then doesnot aliow to do any operation and log out.
                /// 4 - if wrong session passed then Check and pass invalid session.
                /// </summary>
                /// <returns>
                /// [Comretvalues] - Flag (Success/Fail) for Session
                /// </returns>
                string Session = helper.GenerateSession(cmrt.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, cmrt.UserID.ToString(), appDflts.TimeOut.ToString());

                if (SessionChk.Contains("-5"))
                {
                    /// <summary>
                    /// session expired
                    /// </summary>
                    cmrt1 = new Comretvalues(){ Comm_ErrorDesc = SessionChk };
                }
                else if (SessionChk.Contains("-6"))
                {
                    /// <summary>
                    /// invalid session
                    /// </summary>
                    cmrt1 = new Comretvalues(){ Comm_ErrorDesc = SessionChk };
                }

                /// <summary>
                ///  if sessioncheckflag is false -- dont check for session validation and pass the old session object back again
                /// </summary>

                else if (SessionChk == "false")
                {
                    cmrt1 = bmdops.ExtApicallToRestoreBackup(cmrt);
                    cmrt1.SessionId = cmrt.SessionId;
                }
                else
                {
                    cmrt1 = bmdops.ExtApicallToRestoreBackup(cmrt);
                    /// <summary>
                    ///  Pass the new generated session object
                    /// </summary>
                    string[] arrval = SessionChk.Split('|');
                    cmrt1.SessionId = arrval[1];
                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + " - RestoreBackup()", this.GetType().Name);
                cmrt1 = new() { Comm_ErrorDesc = helper_repository.strinternalerror + " - RestoreBackup()" };
            }
            return cmrt1;
        }

        /// <summary>
        /// KRTK - 09/17/2024 - Deletes a backup file
        /// </summary>
        /// <returns>Comretvalues</returns>
        [Route("BarCmd/DeleteBackup")]
        [HttpPost]
        public Comretvalues DeleteBackup([FromBody] Comretvalues cmrt)
        {
            BarCommandOps bmdops = new(appDflts);
            Comretvalues cmrt1 = new();
            try
            {
                /// <summary>
                /// ADR -- 09/03/2022 -- addition of session validation for every api call
                /// Before doing any operation check for session expires or not
                /// 1 - session check flag should be true for this operation. if flag is true then check for session validation otherwise just skip the session validation step.
                /// 2 - if session does not expire then generate a new one and pass to front end.
                /// 3 - if expires then doesnot aliow to do any operation and log out.
                /// 4 - if wrong session passed then Check and pass invalid session.
                /// </summary>
                /// <returns>
                /// [Comretvalues] - Flag (Success/Fail) for Session
                /// </returns>
                string Session = helper.GenerateSession(cmrt.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, cmrt.UserID.ToString(), appDflts.TimeOut.ToString());

                if (SessionChk.Contains("-5"))
                {
                    /// <summary>
                    /// session expired
                    /// </summary>
                    cmrt1 = new Comretvalues() { Comm_ErrorDesc = SessionChk };
                }
                else if (SessionChk.Contains("-6"))
                {
                    /// <summary>
                    /// invalid session
                    /// </summary>
                    cmrt1 = new Comretvalues() { Comm_ErrorDesc = SessionChk };
                }

                /// <summary>
                ///  if sessioncheckflag is false -- dont check for session validation and pass the old session object back again
                /// </summary>

                else if (SessionChk == "false")
                {
                    cmrt1 = bmdops.ExtApicallToDeleteBackup(cmrt);
                    cmrt1.SessionId = cmrt.SessionId;
                }
                else
                {
                    cmrt1 = bmdops.ExtApicallToDeleteBackup(cmrt);
                    /// <summary>
                    ///  Pass the new generated session object
                    /// </summary>
                    string[] arrval = SessionChk.Split('|');
                    cmrt1.SessionId = arrval[1];
                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + " - DeleteBackup()", this.GetType().Name);
                cmrt1 = new() { Comm_ErrorDesc = helper_repository.strinternalerror + " - DeleteBackup()" };
            }
            return cmrt1;
        }

        /// <summary>
        /// Madhu - 08/oct/2025 - Gets Data from barstatuslkup table
        /// </summary>
        /// <returns>List<BarStatusLkUp></returns>
        [Route("BarCmd/GetBarStatusLkUp")]
        [HttpPost]
        public List<BarStatusLkUp> GetBarStatusLkUp([FromBody] BarStatusLkUp BarObj)
        {
            List<BarStatusLkUp> cmrt = new();
            BarCommandOps bmdops = new(appDflts);

            try
            {
                string Session = helper.GenerateSession(BarObj.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, BarObj.UserID.ToString(), appDflts.TimeOut.ToString());
                
                if (SessionChk.Contains("-5"))
                {
                    /// <summary>
                    /// session expired
                    /// </summary>
                    cmrt = new List<BarStatusLkUp> { new BarStatusLkUp { ErrorDesc = SessionChk } };
                }
                else if (SessionChk.Contains("-6"))
                {
                    /// <summary>
                    /// invalid session
                    /// </summary>
                    cmrt = new List<BarStatusLkUp> { new BarStatusLkUp { ErrorDesc = SessionChk } };
                }

                /// <summary>
                ///  if sessioncheckflag is false -- dont check for session validation and pass the old session object back again
                /// </summary>

                else if (SessionChk == "false")
                {
                    cmrt = bmdops.GetBarStatusLp();
                    cmrt.First().SessionId = BarObj.SessionId;
                }
                else
                {
                    cmrt = bmdops.GetBarStatusLp();
                    /// <summary>
                    ///  Pass the new generated session object
                    /// </summary>
                    string[] arrval = SessionChk.Split('|');
                    cmrt.First().SessionId = arrval[1];
                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + " - BarStatusLkUp()", this.GetType().Name);
                cmrt = new List<BarStatusLkUp> { new BarStatusLkUp { ErrorDesc = helper_repository.strinternalerror + "- BarStatusLkUp()" } };
            }
            return cmrt;

        }

        /// <summary>
        /// KRTK - 10/16/2025 - Gets no of Get Bar Status in outgoing queue
        /// </summary>
        /// <returns>Comretvalues</returns>
        [Route("BarCmd/GtBarStsPndg")]
        [HttpPost]
        public Comretvalues GtBarStsPndg([FromBody] Comretvalues cmrt)
        {
            BarCommandOps bmdops = new(appDflts);
            Comretvalues cmrt1 = new();
            try
            {
                /// <summary>
                /// ADR -- 09/03/2022 -- addition of session validation for every api call
                /// Before doing any operation check for session expires or not
                /// 1 - session check flag should be true for this operation. if flag is true then check for session validation otherwise just skip the session validation step.
                /// 2 - if session does not expire then generate a new one and pass to front end.
                /// 3 - if expires then doesnot aliow to do any operation and log out.
                /// 4 - if wrong session passed then Check and pass invalid session.
                /// </summary>
                /// <returns>
                /// [Comretvalues] - Flag (Success/Fail) for Session
                /// </returns>
                string Session = helper.GenerateSession(cmrt.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, cmrt.UserID.ToString(), appDflts.TimeOut.ToString());

                if (SessionChk.Contains("-5"))
                {
                    /// <summary>
                    /// session expired
                    /// </summary>
                    cmrt1 = new Comretvalues() { Comm_ErrorDesc = SessionChk };
                }
                else if (SessionChk.Contains("-6"))
                {
                    /// <summary>
                    /// invalid session
                    /// </summary>
                    cmrt1 = new Comretvalues() { Comm_ErrorDesc = SessionChk };
                }

                /// <summary>
                ///  if sessioncheckflag is false -- dont check for session validation and pass the old session object back again
                /// </summary>

                else if (SessionChk == "false")
                {
                    cmrt1 = bmdops.ExtApicallForBarStsPndg();
                    cmrt1.SessionId = cmrt.SessionId;
                }
                else
                {
                    cmrt1 = bmdops.ExtApicallForBarStsPndg();
                    /// <summary>
                    ///  Pass the new generated session object
                    /// </summary>
                    string[] arrval = SessionChk.Split('|');
                    cmrt1.SessionId = arrval[1];
                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + " - GtBarStsPndg()", this.GetType().Name);
                cmrt1 = new() { Comm_ErrorDesc = helper_repository.strinternalerror + " - GtBarStsPndg()" };
            }
            return cmrt1;
        }
    }
}
