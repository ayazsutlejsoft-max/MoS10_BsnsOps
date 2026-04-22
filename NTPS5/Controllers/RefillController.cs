using RefillBsnsOps;
using NTPS5.BsnsOps.Model.Events;
using Newtonsoft.Json;

namespace NTPS5.Controllers
{
    public class RefillController : Controller
    {
        private ApplicationDefaults appDflts;
        /// <summary>
        /// Pick Config setting from appsettings.json
        /// </summary>
        /// <param name="ApplicationDefaults"></param>
        public RefillController(IOptions<ApplicationDefaults> ApplicationDefaults)
        {
            appDflts = new ApplicationDefaults();
            appDflts = ApplicationDefaults.Value;
        }

        [Route("Refill/ScheduleRfl")]
        [HttpPost]
        public Comretvalues ScheduleRfl([FromBody] Refill rf)
        {

            RefillOps rfo = new(appDflts);
            helper_repository helper = new();
            Comretvalues cmrt = new();
            try
            {
                string Session = helper.GenerateSession(rf.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, rf.UserID.ToString(), appDflts.TimeOut.ToString());
                //string SessionChk = helper.SessionCheckWithFlag(mn.SessionId, mn.UserID.ToString(), appDflts.TimeOut.ToString());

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
                    //SMR - 09/22/2025
                    //MS-1201 Print Room Numbers for Inspect Mode, Confirm Refills and Scheduled bar Events
                    //Logging the data while scheduling the refill
                    helper_repository.WriteToFile($"{DateTime.Now} Postdata for scheduled Refill is {JsonConvert.SerializeObject(rf)}", appDflts.POSTDATAPATH,  appDflts.LOGFILESIZEMB  );
                    // KRTK - 04/07/2026 - Added data to make sure we are receiving bar data from UI
                    if(rf.RoomBarsLst != null && rf.RoomBarsLst.Count > 0)
                    {
                        cmrt = rfo.InsertRefillInfo(rf);
                    }
                    else
                    {
                        cmrt.Comm_ErrorDesc = "-1|Invalid data passed";
                    }
                    cmrt.SessionId = rf.SessionId;

                }
                else
                {
                    //SMR - 09/22/2025
                    //MS-1201 Print Room Numbers for Inspect Mode, Confirm Refills and Scheduled bar Events
                    //Logging the data while scheduling the refill
                    helper_repository.WriteToFile($"{DateTime.Now} Postdata for scheduled Refill is {JsonConvert.SerializeObject(rf)}", appDflts.POSTDATAPATH, appDflts.LOGFILESIZEMB);
                    // KRTK - 04/07/2026 - Added data to make sure we are receiving bar data from UI
                    if (rf.RoomBarsLst != null && rf.RoomBarsLst.Count > 0)
                    {
                        cmrt = rfo.InsertRefillInfo(rf);
                    }
                    else
                    {
                        cmrt.Comm_ErrorDesc = "-1|Invalid data passed";
                    }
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
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- ScheduleRfl", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- ScheduleRfl" };
            }

            return cmrt;
        }

        [Route("Refill/GtRflData")]
        [HttpPost]
        public List<Refill> GtRflData([FromBody] Refill rf)
        {
            RefillOps rfo = new(appDflts);
            helper_repository helper = new();
            List<Refill> LstRfl = new();
            try
            {
                string Session = helper.GenerateSession(rf.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, rf.UserID.ToString(), appDflts.TimeOut.ToString());

                if (SessionChk.Contains("-5"))
                {
                    rf.ErrorDesc = SessionChk;
                    LstRfl.Add(rf);
                }
                else if (SessionChk.Contains("-6"))
                {
                    rf.ErrorDesc = SessionChk;
                    LstRfl.Add(rf);
                }
                else if (SessionChk == "false")
                {
                    LstRfl = rfo.GetRefillDataRooms(rf);


                    if (LstRfl.Count > 0)
                    {

                        LstRfl.First().SessionId = rf.SessionId;
                        //LstRfl.First().ErrorDesc = "0";
                    }
                    else
                    {

                        rf.SessionId = rf.SessionId;
                        //mn.ErrorDesc = "0";
                        LstRfl.Add(rf);
                    }

                }
                else
                {

                    LstRfl = rfo.GetRefillDataRooms(rf);


                    if (LstRfl.Count > 0)
                    {

                        string[] arrval = SessionChk.Split('|');
                        //LstRfl.First().SessionId = arrval[1];
                        //LstRfl.First().ErrorDesc = "0";
                    }
                    else
                    {
                        /// <summary>
                        ///  Pass the new generated session object
                        /// </summary>
                        string[] arrval = SessionChk.Split('|');
                        rf.SessionId = arrval[1];
                        //mn.SessionId = "0";
                        LstRfl.Add(rf);
                    }

                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GtRflData", this.GetType().Name);
                LstRfl = new List<Refill> { new Refill { ErrorDesc = helper_repository.strinternalerror + " - GtRflData" } };
            }
            return LstRfl;
        }

        [Route("Refill/FinishRfl")]
        [HttpPost]
        public Comretvalues FinishRfl([FromBody] Refill rf)
        {

            RefillOps rfo = new(appDflts);
            helper_repository helper = new();
            Comretvalues cmrt = new();
            try
            {
                string Session = helper.GenerateSession(rf.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, rf.UserID.ToString(), appDflts.TimeOut.ToString());
                //string SessionChk = helper.SessionCheckWithFlag(mn.SessionId, mn.UserID.ToString(), appDflts.TimeOut.ToString());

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
                    //SMR - 09/22/2025
                    //MS-1201 Print Room Numbers for Inspect Mode, Confirm Refills and Scheduled bar Events
                    //Logging the data while Confirming the refill
                    helper_repository.WriteToFile($"{DateTime.Now} Postdata for Confirm Refill is {JsonConvert.SerializeObject(rf)}", appDflts.POSTDATAPATH, appDflts.LOGFILESIZEMB);
                    cmrt = rfo.FinishRefillOps(rf);
                    cmrt.SessionId = rf.SessionId;
                }
                else
                {
                    //SMR - 09/22/2025
                    //MS-1201 Print Room Numbers for Inspect Mode, Confirm Refills and Scheduled bar Events
                    //Logging the data while Confirming the refill
                    helper_repository.WriteToFile($"{DateTime.Now} Postdata for Confirm Refill is {JsonConvert.SerializeObject(rf)}", appDflts.POSTDATAPATH, appDflts.LOGFILESIZEMB);

                    cmrt = rfo.FinishRefillOps(rf);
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
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- FinishRfl", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- FinishRfl" };
            }

            return cmrt;
        }

        /// <summary>
        /// GP - 24/5/2023 - Get Roomset, room and bar info with reason | Gets all refill product list 
        /// </summary>
        /// <param name="refillRoomsetProductlist"></param>
        /// <returns></returns>
        [Route("Refill/CreateRefill")]
        [HttpPost]
        public RefillRoomsetProductlist RefillRoomsetProductlist([FromBody] RefillRoomsetProductlist refillRoomsetProductlist)
        {

            RefillOps rfo = new(appDflts);
            helper_repository helper = new();
            //RefillRoomsetProductlist refillRoomsetProductlist1 = new();
            try
            {
                string Session = helper.GenerateSession(refillRoomsetProductlist.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, refillRoomsetProductlist.UserID.ToString(), appDflts.TimeOut.ToString());
                //string SessionChk = helper.SessionCheckWithFlag(mn.SessionId, mn.UserID.ToString(), appDflts.TimeOut.ToString());

                if (SessionChk.Contains("-5"))
                {
                    /// <summary>
                    /// session expired
                    /// </summary>
                    refillRoomsetProductlist.ErrorDesc = SessionChk;
                }
                else if (SessionChk.Contains("-6"))
                {
                    /// <summary>
                    /// invalid session
                    /// </summary>

                    refillRoomsetProductlist.ErrorDesc = SessionChk;
                }

                /// <summary>
                ///  if sessioncheckflag is false -- dont check for session validation and pass the old session object back again
                /// </summary>

                else if (SessionChk == "false")
                {
                    refillRoomsetProductlist.LstRoomSetReason = rfo.GetRoomSetRoomBar();
                    refillRoomsetProductlist.LstRefillProductList = rfo.GetRefillProductList();

                    refillRoomsetProductlist.SessionId = refillRoomsetProductlist.SessionId;
                }
                else
                {
                    refillRoomsetProductlist.LstRoomSetReason = rfo.GetRoomSetRoomBar();
                    refillRoomsetProductlist.LstRefillProductList = rfo.GetRefillProductList();



                    /// <summary>
                    ///  Pass the new generated session object
                    /// </summary>
                    string[] arrval = SessionChk.Split('|');
                    refillRoomsetProductlist.SessionId = arrval[1];
                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- FinishRfl", this.GetType().Name);
                refillRoomsetProductlist = new RefillRoomsetProductlist { ErrorDesc = helper_repository.strinternalerror + "- FinishRfl" };
            }

            return refillRoomsetProductlist;
        }

        /// <summary>
        /// GP - 27/5/2023 - Gets Room Refill Data 
        /// </summary>
        /// <param name="roomRefillData"></param>
        /// <returns></returns>
        [Route("Refill/GetRoomRefillData")]
        [HttpPost]
        public List<RoomRefillData> GetRoomRefillData([FromBody] RoomRefillData roomRefillData)
        {
            RefillOps rfo = new(appDflts);
            helper_repository helper = new();
            List<RoomRefillData> LstRoomRefillData = new();
            try
            {
                string Session = helper.GenerateSession(roomRefillData.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, roomRefillData.UserID.ToString(), appDflts.TimeOut.ToString());

                if (SessionChk.Contains("-5"))
                {
                    roomRefillData.ErrorDesc = SessionChk;
                    LstRoomRefillData.Add(roomRefillData);
                }
                else if (SessionChk.Contains("-6"))
                {
                    roomRefillData.ErrorDesc = SessionChk;
                    LstRoomRefillData.Add(roomRefillData);
                }
                else if (SessionChk == "false")
                {
                    LstRoomRefillData = rfo.GetRoomRefillData(roomRefillData);


                    if (LstRoomRefillData.Count > 0)
                    {

                        LstRoomRefillData.First().SessionId = roomRefillData.SessionId;
                        //LstRfl.First().ErrorDesc = "0";
                    }
                    else
                    {

                        roomRefillData.SessionId = roomRefillData.SessionId;
                        //mn.ErrorDesc = "0";
                        LstRoomRefillData.Add(roomRefillData);
                    }

                }
                else
                {

                    LstRoomRefillData = rfo.GetRoomRefillData(roomRefillData);


                    if (LstRoomRefillData.Count > 0)
                    {

                        string[] arrval = SessionChk.Split('|');
                        //LstRfl.First().SessionId = arrval[1];
                        //LstRfl.First().ErrorDesc = "0";
                    }
                    else
                    {
                        /// <summary>
                        ///  Pass the new generated session object
                        /// </summary>
                        string[] arrval = SessionChk.Split('|');
                        roomRefillData.SessionId = arrval[1];
                        //mn.SessionId = "0";
                        LstRoomRefillData.Add(roomRefillData);
                    }

                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GetRoomRefillData", this.GetType().Name);
                LstRoomRefillData = new List<RoomRefillData> { new RoomRefillData { ErrorDesc = helper_repository.strinternalerror + " - GetRoomRefillData" } };
            }
            return LstRoomRefillData;
        }

        /// <summary>
        /// GP - 29/05/2023 - Saves RoomRefillData in bulk
        /// </summary>
        /// <param name="LstRmObj">[List<Room>]</param>
        /// <returns>
        /// Comretvalues - Flag - Success(ID) / Fail (-1)
        /// </returns>

        [Route("Refill/SaveRoomRefillData")]
        [HttpPost]
        public Comretvalues SaveRoomRefillData([FromBody] List<RoomRefillData> LstRoomRefillData)
        {
            RefillOps rfo = new(appDflts);
            helper_repository helper = new();
            Comretvalues cmrt = new();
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


                string Session = helper.GenerateSession(LstRoomRefillData.First().UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, LstRoomRefillData.First().UserID.ToString(), appDflts.TimeOut.ToString());
                //string SessionChk = helper.SessionCheckWithFlag(LstSlsTx.First().SessionId, LstSlsTx.First().UserID.ToString(), appDflts.TimeOut.ToString());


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
                    //SMR - 09/22/2025
                    //MS-1201 Print Room Numbers for Inspect Mode, Confirm Refills and Scheduled bar Events
                    //Logging the data while saving refill data for a user
                    helper_repository.WriteToFile($"{DateTime.Now} Postdata for Save Room Refill Data is {JsonConvert.SerializeObject(LstRoomRefillData)}", appDflts.POSTDATAPATH, appDflts.LOGFILESIZEMB);
                    cmrt = rfo.SvRmRflDt(LstRoomRefillData, true);
                    cmrt.SessionId = LstRoomRefillData.First().SessionId;
                }
                else
                {
                    //SMR - 09/22/2025
                    //MS-1201 Print Room Numbers for Inspect Mode, Confirm Refills and Scheduled bar Events
                    //Logging the datawhile saving refill data for a user
                    helper_repository.WriteToFile($"{DateTime.Now} Postdata for Save Room Refill Data is {JsonConvert.SerializeObject(LstRoomRefillData)}", appDflts.POSTDATAPATH, appDflts.LOGFILESIZEMB);
                    cmrt = rfo.SvRmRflDt(LstRoomRefillData, true);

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
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- SaveRoomRefillData", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- SaveRoomRefillData" };
            }
            return cmrt;
        }
    }
}
