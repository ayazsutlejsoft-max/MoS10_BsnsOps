using NTPS5.BsnsOps.BarEventsOps;
using S5NTP.BarCommandBsnsOps;
using S5NTP.RoomsBsnsOps;
using UserBsnsOps;

namespace NTPS5.Controllers
{
    public class RoomController : Controller
    {
        private ApplicationDefaults appDflts;
        helper_repository helper = new();
        private BarCommandOps brcmdOps;
        public RoomController(IOptions<ApplicationDefaults> ApplicationDefaults)
        {
            appDflts = new ApplicationDefaults();
            appDflts = ApplicationDefaults.Value;
            brcmdOps = new(appDflts);
        }

        /// <summary>
        /// GP- GtAllRooms - changed new methods - Get All Room Info
        /// </summary>
        /// <param name="rmcommodel"></param>
        /// <returns></returns>
        [Route("Room/GtAllRooms_new")]
        [HttpPost]
        public List<RoomComModel> GtAllRooms_new(RoomComModel rmcommodel)
        {
            RoomsOps rm = new(appDflts);
            List<RoomComModel> LstRoles = new();
            try
            {
                /// <summary>
                /// ADH -- 09/03/2022 -- addition of session validation for every api call
                /// Before doing any operation check for session expires or not
                /// 1 - session check flag should be true for this operation. if flag is true then check for session validation otherwise just skip the session validation step.
                /// 2 - if session does not expire then generate a new one and pass to front end.
                /// 3 - if expires then doesnot aliow to do any operation and log out.
                /// 4 - if wrong session passed then Check and pass invalid session.
                /// </summary>
                /// <returns>
                /// [Comretvalues] - Flag (Success/Fail) for Session
                /// </returns>


                string Session = helper.GenerateSession(rmcommodel.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, rmcommodel.UserID.ToString(), appDflts.TimeOut.ToString());
                //string SessionChk = helper.SessionCheckWithFlag(rmcommodel.SessionId, rmcommodel.UserID.ToString(), appDflts.TimeOut.ToString());


                if (SessionChk.Contains("-5"))
                {
                    /// <summary>
                    /// session expired
                    /// </summary>
                    rmcommodel.ErrorDesc = SessionChk;
                    LstRoles.Add(rmcommodel);
                }
                else if (SessionChk.Contains("-6"))
                {

                    /// <summary>
                    /// invalid session
                    /// </summary>
                    rmcommodel.ErrorDesc = SessionChk;
                    LstRoles.Add(rmcommodel);
                }
                /// <summary>
                ///  if sessioncheckflag is false -- dont check for session validation and pass the old session object back again
                /// </summary>
                else if (SessionChk == "false")
                {
                    LstRoles = rm.GetAllRoomInfo_new();


                    if (LstRoles.Count > 0)
                    {

                        LstRoles.First().SessionId = rmcommodel.SessionId;
                        //LstUP.First().ErrorDesc = "0";
                    }
                    else
                    {

                        LstRoles.First().SessionId = rmcommodel.SessionId;
                        //up.ErrorDesc = "0";
                        LstRoles.Add(rmcommodel);
                    }

                }
                else
                {

                    LstRoles = rm.GetAllRoomInfo_new();


                    if (LstRoles.Count > 0)
                    {

                        string[] arrval = SessionChk.Split('|');
                        LstRoles.First().SessionId = arrval[1];
                        //LstUP.First().ErrorDesc = "0";
                    }
                    else
                    {
                        /// <summary>
                        ///  Pass the new generated session object
                        /// </summary>
                        string[] arrval = SessionChk.Split('|');
                        LstRoles.First().SessionId = arrval[1];


                    }

                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GtAllRooms", this.GetType().Name);
                LstRoles = new List<RoomComModel> { new RoomComModel { ErrorDesc = helper_repository.strinternalerror + "- GtAllRooms" } };
            }
            return LstRoles;
        }

       

        /// <summary>
        /// GP - 06/03/2023 - Save bulk room info with bar and menu information
        /// </summary>
        /// <param name="LstRmObj">[List<Room>]</param>
        /// <returns>
        /// Comretvalues - Flag - Success(ID) / Fail (-1)
        /// </returns>

        [Route("Room/InsBulkRoom_new")]
        [HttpPost]
        public Comretvalues InsBulkRoom_new([FromBody] List<Room_new> LstRmObj)
        {
            RoomsOps rm = new(appDflts);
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


                string Session = helper.GenerateSession(LstRmObj.First().UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, LstRmObj.First().UserID.ToString(), appDflts.TimeOut.ToString());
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
                    cmrt = rm.InsertBulkRoomInfo_new(LstRmObj);
                    cmrt.SessionId = LstRmObj.First().SessionId;
                }
                else
                {
                    cmrt = rm.InsertBulkRoomInfo_new(LstRmObj);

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
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- InsBulkRoom", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- InsBulkRoom" };
            }
            return cmrt;
        }

        

       
      

        /// <summary>
        /// GP - 10/04/2023 - Get individual room info
        /// </summary>
        /// <param name="RmObj">Room</param>
        /// <returns>
        /// Room - Detailed Room info with PMS, Refill, Bar, Menu
        /// </returns>
        [Route("Room/GtRoomById_new")]
        [HttpPost]
        public Room_new GtRoomById_new([FromBody] Room_new RmObj)
        {
            RoomsOps rmsops = new(appDflts);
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


                string Session = helper.GenerateSession(RmObj.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, RmObj.UserID.ToString(), appDflts.TimeOut.ToString());
                //string SessionChk = helper.SessionCheckWithFlag(RmObj.SessionId, RmObj.UserID.ToString(), appDflts.TimeOut.ToString());

                if (SessionChk.Contains("-5"))
                {
                    /// <summary>
                    /// session expired
                    /// </summary>
                    RmObj.ErrorDesc = SessionChk;
                }
                else if (SessionChk.Contains("-6"))
                {
                    /// <summary>
                    /// invalid session
                    /// </summary>

                    RmObj.ErrorDesc = SessionChk;
                }

                /// <summary>
                ///  if sessioncheckflag is false -- dont check for session validation and pass the old session object back again
                /// </summary>

                else if (SessionChk == "false")
                {
                    RmObj = rmsops.GetIndividualRoomDtls_new(RmObj);
                    RmObj.SessionId = RmObj.SessionId;
                }
                else
                {
                    RmObj = rmsops.GetIndividualRoomDtls_new(RmObj);



                    /// <summary>
                    ///  Pass the new generated session object
                    /// </summary>
                    string[] arrval = SessionChk.Split('|');
                    RmObj.SessionId = arrval[1];
                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GtRoomById", this.GetType().Name);
                RmObj = new Room_new { ErrorDesc = helper_repository.strinternalerror + "- GtRoomById" };
            }
            return RmObj;
        }

        /// <summary>
        /// GP - New method to combine bar menu pms refiller info
        /// KRTK - 12/27/2023 - MS-43 - Progating UserID to sub methods and added event generation
        /// KRTK - 01/11/2024 - MS-43 - Passing user name as null if user ID is not passed from UI
        /// </summary>
        /// <param name="RmObj"></param>
        /// <returns></returns>
        [Route("Room/SaveIndividualRoomInfo")]
        [HttpPost]
        public Comretvalues SaveIndividualRoomInfo([FromBody] Room_new RmObj)
        {
            RoomsOps rm = new(appDflts);
            Comretvalues cmrt = new();
            string temp = "";
            UserOps userops = new(appDflts);
            EventOps evntOps = new(appDflts);
            string RoomIds_For_IR = "";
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


                string Session = helper.GenerateSession(RmObj.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, RmObj.UserID.ToString(), appDflts.TimeOut.ToString());
                //string SessionChk = helper.SessionCheckWithFlag(pobj.SessionId, pobj.UserID.ToString(), appDflts.TimeOut.ToString());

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
                    if (RmObj.LstBarInfo.Count > 0)
                    {
                        //method(bar list, menu list, roomid, rooset id, insert flag(1))

                        //if (RmObj.LstBarInfo.First().Bar_RmBar_BarModelID > 0 && RmObj.LstBarInfo.First().Bar_RmMenu_MenuId > 0)
                        //{
                            RmObj.LstBarInfo.First().UserID = RmObj.UserID;
                            // KRTK - passing true to distinguish between individual and bulk save
                            cmrt = rm.SaveBarAndMenuandRefillerInfoForEachRoom_new(RmObj.LstBarInfo, RmObj.RoomId, RmObj.RoomSetID, RmObj.RoomSet_Name, 1, out RoomIds_For_IR, RmObj.RoomNumber, true);
                       // }
                        //else
                        //{
                           // cmrt.Comm_ErrorDesc = "0|Success";
                        //}
                    }
                   
                    else
                    {
                        cmrt.Comm_ErrorDesc = "0|Updated Successfully";
                    }
                    temp = rm.EditIndividualRoomInfo_pms_new(RmObj).Comm_ErrorDesc;
                    cmrt.Comm_ErrorDesc += "|" + temp;
                    cmrt.SessionId = RmObj.SessionId;
                }
                else
                {
                    if (RmObj.LstBarInfo.Count > 0)
                    {
                        //method(bar list, menu list, roomid, rooset id, insert flag(1))

                        //if (RmObj.LstBarInfo.First().Bar_RmBar_BarModelID > 0 && RmObj.LstBarInfo.First().Bar_RmMenu_MenuId > 0)
                        //{
                            RmObj.LstBarInfo.First().UserID = RmObj.UserID;
                            // KRTK - passing true to distinguish between individual and bulk save
                            cmrt = rm.SaveBarAndMenuandRefillerInfoForEachRoom_new(RmObj.LstBarInfo, RmObj.RoomId, RmObj.RoomSetID, RmObj.RoomSet_Name, 1, out RoomIds_For_IR, RmObj.RoomNumber, true);
                        //}
                        /*else
                        {
                            cmrt.Comm_ErrorDesc = "0|Success";
                        }*/
                    }
                    
                    else
                    {
                        cmrt.Comm_ErrorDesc = "0|Updated Successfully";
                    }
                    temp = rm.EditIndividualRoomInfo_pms_new(RmObj).Comm_ErrorDesc;
                    cmrt.Comm_ErrorDesc += "|" + temp;
                    //Thread.Sleep(1000);
                    //generate CommandObj for IR when Perform Immediate Change is checked
                    //if (RoomIds_For_IR != "")
                    //{
                    //    brcmdOps.SendBarCommands(new BarCmdWrpr { BCW_CmdTyp = "Suspend", BCW_RmIds = RoomIds_For_IR, Token = "avdfdrt43g2" });
                    //    Thread.Sleep(1000);
                    //    brcmdOps.SendBarCommands(new BarCmdWrpr { BCW_CmdTyp = "InitialiseRelease", BCW_RmIds = RoomIds_For_IR, BCW_SkipRfl = 1, Token = "avdfdrt43g2" });
                    //}
                    /// <summary>
                    ///  Pass the new generated session object
                    /// </summary>
                    string[] arrval = SessionChk.Split('|');
                    cmrt.SessionId = arrval[1];
                }

                //if (!temp.Contains("-1"))
                //{
                //    Users user = new();
                //    List<Users> LstUsers = new();
                //    if (RmObj.UserID > 0)
                //    {
                //        user.UserID = RmObj.UserID;
                //        LstUsers = userops.GetUserInformation(user);
                //        user = LstUsers.First();
                //    }
                //    string sts = RmObj.RoomSts == 1 ? "Check In" : "Check Out";
                //    Events evnt = new Events
                //    {
                //        Event_Type = "Edited room",
                //        Event_RoomID = RmObj.RoomId,
                //        Event_RoomNumber = RmObj.RoomNumber,
                //        Event_UserName = user.User_FirstName,
                //        Event_DoorCode = "NONE",
                //        Event_SafeCode = "NONE",
                //        Event_Desc = $"Edited room {RmObj.RoomNumber} {sts}",
                //        Event_CreateTime = DateTime.Now
                //    };
                //    evntOps.Events_Save(evnt);
                //}
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- SaveIndividualRoomInfo", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- SaveIndividualRoomInfo" };
            }
            return cmrt;
        }







        /// <summary>
        /// RD -- 04/03/2022  -- RoomsetGt
        /// KRTK - 03/11/2024 - MS-294 - When empty object is passed, returns "-1|No Post Data Found"
        /// </summary>
        /// <param name="LstRmstobj">List<RoomSet></param>
        /// <returns>
        /// [List<RoomSet>] - List object contaiining data object or error message if no data is found
        /// </returns>
        [Route("Room/RoomstGt")]
        [HttpPost]
        public List<RoomSet> RoomsetGt([FromBody] List<RoomSet> LstRmstobj)
        {
            RoomsOps rm = new(appDflts);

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

                // MS-294 - When empty object is passed, returns "-1|No Post Data Found"
                if (LstRmstobj.Count == 0)
                {
                    LstRmstobj = new List<RoomSet>() { new RoomSet() { ErrorDesc = "-1|No Post Data Found"} };
                    return LstRmstobj;
                }

                string Session = helper.GenerateSession(LstRmstobj.First().UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, LstRmstobj.First().UserID.ToString(), appDflts.TimeOut.ToString());
                //string SessionChk = helper.SessionCheckWithFlag(LstRmstobj.First().SessionId, LstRmstobj.First().UserID, appDflts.TimeOut.ToString());


                if (SessionChk.Contains("-5"))
                {

                    LstRmstobj.First().ErrorDesc = SessionChk;

                }
                else if (SessionChk.Contains("-6"))
                {

                    /// <summary>
                    /// invalid session
                    /// </summary>
                    LstRmstobj.First().ErrorDesc = SessionChk;
                }
                /// <summary>
                ///  if sessioncheckflag is false -- dont check for session validation and pass the old session object back again
                /// </summary>
                else if (SessionChk == "false")
                {
                    LstRmstobj = rm.GetRoomSet(LstRmstobj);

                    LstRmstobj.First().SessionId = LstRmstobj.First().SessionId;
                }
                else
                {

                    LstRmstobj = rm.GetRoomSet(LstRmstobj);


                    /// <summary>
                    ///  Pass the new generated session object
                    /// </summary>
                    string[] arrval = SessionChk.Split('|');
                    LstRmstobj.First().SessionId = arrval[1];
                    //LstRmstobj.First().ErrorDesc = "0";
                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "  - RoomsetGt", this.GetType().Name);
                LstRmstobj = new List<RoomSet> { new RoomSet { ErrorDesc = helper_repository.strinternalerror + "- RoomsetGt()" } };
            }
            return LstRmstobj;

        }

        /// <summary>
        /// RD -- 04/03/2022  -- RoomSetdtSave
        /// </summary>
        /// <param name="RmsetObj">RoomSet></param>
        /// <returns>
        /// [Comretvalues - error message on sucess or failure 
        /// </returns>
        [Route("Room/RoomstSave")]
        [HttpPost]
        public Comretvalues RoomSetdtSave([FromBody] RoomSet RmsetObj)
        {
            RoomsOps rm = new(appDflts);
            Comretvalues cmrt = new Comretvalues();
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


                string Session = helper.GenerateSession(RmsetObj.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, RmsetObj.UserID.ToString(), appDflts.TimeOut.ToString());
                //string SessionChk = helper.SessionCheckWithFlag(RmsetObj.SessionId, RmsetObj.UserID.ToString(), appDflts.TimeOut.ToString());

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
                    cmrt = rm.RoomSetdtlsSave(RmsetObj);
                    cmrt.SessionId = RmsetObj.SessionId;
                }
                else
                {
                      cmrt = rm.RoomSetdtlsSave(RmsetObj);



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
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + " - RoomSetdtSave", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- RoomSetdtSave" };
            }
            return cmrt;

        }

        /// <summary>
        /// RD -- 04/03/2022  -- RoomSetdel
        /// </summary>
        /// <param name="RoomSetdel">RoomSet></param>
        /// <returns>
        /// [Comretvalues - error message on sucess or failure 
        /// </returns>
        [Route("Room/RoomstDel")]
        [HttpPost]
        public Comretvalues RoomSetdel([FromBody] RoomSet RmsetObj)
        {
            RoomsOps rm = new(appDflts);
            Comretvalues cmrt = new Comretvalues();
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


                string Session = helper.GenerateSession(RmsetObj.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, RmsetObj.UserID.ToString(), appDflts.TimeOut.ToString());
                //string SessionChk = helper.SessionCheckWithFlag(pobj.SessionId, pobj.UserID.ToString(), appDflts.TimeOut.ToString());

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
                    cmrt = rm.DelRoomSetSave(RmsetObj.RoomSetID, RmsetObj.RoomsetSvflg);
                    cmrt.SessionId = RmsetObj.SessionId;
                }
                else
                {
                    cmrt = rm.DelRoomSetSave(RmsetObj.RoomSetID, RmsetObj.RoomsetSvflg);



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
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + " - RoomSetdel", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- RoomSetdel" };
            }
            return cmrt;

        }

        /// <summary>
        /// GP - 10/03/2023 - new controller got RoomBulkUpdt - Update Bar info, Menu info and room status of multiple rooms
        /// </summary>
        /// <param name="RmObj"></param>
        /// <returns></returns>
        [Route("Room/RoomBulkUpdt_new")]
        [HttpPost]
        public Comretvalues RoomBulkUpdt_new([FromBody] RoomBulkInfo RmObj)
        {
            RoomsOps rm = new(appDflts);
            Comretvalues cmrt = new Comretvalues();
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
                string Session = helper.GenerateSession(RmObj.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, RmObj.UserID.ToString(), appDflts.TimeOut.ToString());
                //string SessionChk = helper.SessionCheckWithFlag(pobj.SessionId, pobj.UserID.ToString(), appDflts.TimeOut.ToString());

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
                    cmrt = rm.UpdateBulkRoomInfo_new(RmObj);
                    cmrt.SessionId = RmObj.SessionId;
                }
                else
                {
                    cmrt = rm.UpdateBulkRoomInfo_new(RmObj);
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
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + " - RoomBulkUpdt", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- RoomBulkUpdt" };
            }
            return cmrt;

        }

        /// <summary>
        /// SMR - 03/17/2022 - Get filtered room list with bar and menu info - for Bulk room edit screen
        /// </summary>
        /// <param name="rf">RoomFilter</param>
        /// <returns>
        /// [List<RoomComModel>] - list of rooms
        /// </returns>
        [Route("Room/GtFltredRmLst")]
        [HttpPost]
        public List<RoomComModel> GtFltredRmLst([FromBody] RoomFilter rf)
        {
            RoomsOps rm = new(appDflts);
            List<RoomComModel> LstRmstobj = new();
            try
            {
                /// <summary>
                /// ADR -- 09/03/2022 -- addition of session validation for every api call
                /// Before doing any operation check for session expires or not
                /// 1 - session check flag should be true for this operation. if flag is true then check for session validation otherwise just skip the session validation step.
                /// 2 - if session does not expire then generate a new one and pass to front end.
                /// 3 - if expires then doesnot aliow to do any operation and log out.
                /// 4 - if wrong session passed then Check and pass invalid session.
                string Session = helper.GenerateSession(rf.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, rf.UserID.ToString(), appDflts.TimeOut.ToString());
                //string SessionChk = helper.SessionCheckWithFlag(rf.SessionId, rf.UserID, appDflts.TimeOut.ToString());
                if (SessionChk.Contains("-5"))
                {
                    LstRmstobj.First().ErrorDesc = SessionChk;
                }
                else if (SessionChk.Contains("-6"))
                {
                    /// <summary>
                    /// invalid session
                    /// </summary>
                    LstRmstobj.First().ErrorDesc = SessionChk;
                }
                /// <summary>
                ///  if sessioncheckflag is false -- dont check for session validation and pass the old session object back again
                /// </summary>
                else if (SessionChk == "false")
                {
                    LstRmstobj = rm.GetFilteredRoomBasedOnRange(rf);
                    if (LstRmstobj.Count > 0)
                    {
                        LstRmstobj.First().SessionId = LstRmstobj.First().SessionId;
                        LstRmstobj.First().ErrorDesc = "0";
                    }
                    else
                    {
                        LstRmstobj.First().SessionId = LstRmstobj.First().SessionId;
                        LstRmstobj.First().ErrorDesc = "0";
                    }
                }
                else
                {
                    LstRmstobj = rm.GetFilteredRoomBasedOnRange(rf);
                    if (LstRmstobj.Count > 0)
                    {
                        string[] arrval = SessionChk.Split('|');
                        LstRmstobj.First().SessionId = arrval[1];
                    }
                    else
                    {
                        /// <summary>
                        ///  Pass the new generated session object
                        /// </summary>
                        string[] arrval = SessionChk.Split('|');
                        LstRmstobj.First().SessionId = arrval[1];
                    }
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "  - GtFltredRmLst", this.GetType().Name);
                LstRmstobj = new List<RoomComModel> { new RoomComModel { ErrorDesc = helper_repository.strinternalerror + "- GtFltredRmLst()" } };
            }
            return LstRmstobj;
        }



        /// <summary>
        /// GP - 23/5/2023 - Get filtered room list with bar and menu info - for Bulk room edit screen - with compatible bar menus.
        /// </summary>
        /// <param name="rf">RoomFilter</param>
        /// <returns>
        /// [List<RoomComModel>] - list of rooms
        /// </returns>
        [Route("Room/GtFltredRmLst_BulkUpdate")]
        [HttpPost]
        public RoomComModel_Barmenu GtFltredRmLst_BulkUpdate([FromBody] RoomFilter rf)
        {
            RoomsOps rm = new(appDflts);
            RoomComModel_Barmenu roomComModel_Barmenu = new();
            try
            {
                /// <summary>
                /// ADR -- 09/03/2022 -- addition of session validation for every api call
                /// Before doing any operation check for session expires or not
                /// 1 - session check flag should be true for this operation. if flag is true then check for session validation otherwise just skip the session validation step.
                /// 2 - if session does not expire then generate a new one and pass to front end.
                /// 3 - if expires then doesnot aliow to do any operation and log out.
                /// 4 - if wrong session passed then Check and pass invalid session.
                string Session = helper.GenerateSession(rf.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, rf.UserID.ToString(), appDflts.TimeOut.ToString());
                //string SessionChk = helper.SessionCheckWithFlag(rf.SessionId, rf.UserID, appDflts.TimeOut.ToString());
                if (SessionChk.Contains("-5"))
                {
                    roomComModel_Barmenu.ErrorDesc = SessionChk;
                }
                else if (SessionChk.Contains("-6"))
                {
                    /// <summary>
                    /// invalid session
                    /// </summary>
                    roomComModel_Barmenu.ErrorDesc = SessionChk;
                }
                /// <summary>
                ///  if sessioncheckflag is false -- dont check for session validation and pass the old session object back again
                /// </summary>
                else if (SessionChk == "false")
                {
                    roomComModel_Barmenu.LstRoomComModel = rm.GetFilteredRoomBasedOnRange(rf);
                    if (roomComModel_Barmenu.LstRoomComModel.Count > 0)
                    {
                        if (roomComModel_Barmenu.LstRoomComModel.FirstOrDefault().ErrorDesc.Split("|")[0] == "0")
                        {
                            roomComModel_Barmenu.LstMenu = rm.GetBarmodelMenu(roomComModel_Barmenu.LstRoomComModel);
                        }
                        roomComModel_Barmenu.SessionId = roomComModel_Barmenu.SessionId;
                        roomComModel_Barmenu.ErrorDesc = "0";
                    }
                    else
                    {
                        roomComModel_Barmenu.SessionId = roomComModel_Barmenu.SessionId;
                        roomComModel_Barmenu.ErrorDesc = "0";
                    }
                }
                else
                {
                    roomComModel_Barmenu.LstRoomComModel = rm.GetFilteredRoomBasedOnRange(rf);
                    if (roomComModel_Barmenu.LstRoomComModel.Count > 0 )
                    {
                        if (roomComModel_Barmenu.LstRoomComModel.FirstOrDefault().ErrorDesc.Split("|")[0] == "0")
                        {
                            roomComModel_Barmenu.LstMenu = rm.GetBarmodelMenu(roomComModel_Barmenu.LstRoomComModel);
                        }

                        string[] arrval = SessionChk.Split('|');
                        roomComModel_Barmenu.SessionId = arrval[1];
                    }
                    else
                    {
                        /// <summary>
                        ///  Pass the new generated session object
                        /// </summary>
                        string[] arrval = SessionChk.Split('|');
                        roomComModel_Barmenu.SessionId = arrval[1];
                    }
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "  - GtFltredRmLst_BulkUpdate", this.GetType().Name);
                roomComModel_Barmenu = new RoomComModel_Barmenu { ErrorDesc = helper_repository.strinternalerror + "- GtFltredRmLst_BulkUpdate()" } ;
            }
            return roomComModel_Barmenu;
        }








        /// <summary>
        /// SMR - 10/31/2022 - Get PMS Log
        /// </summary>
        /// <param name="pmslg">PMSLog</param>
        /// <returns>
        /// [List<RoomComModel>] - list of rooms
        /// </returns>
        [Route("Room/GtPMSLog")]
        [HttpPost]
        public List<PMSLog> GtPmsLogDtks(PMSLog pmslogobj)
        {
            RoomPMS rmpmsinfo = new(appDflts);
            List<PMSLog> LstPmsobj = new();
            try
            {
                /// <summary>
                /// ADR -- 09/03/2022 -- addition of session validation for every api call
                /// Before doing any operation check for session expires or not
                /// 1 - session check flag should be true for this operation. if flag is true then check for session validation otherwise just skip the session validation step.
                /// 2 - if session does not expire then generate a new one and pass to front end.
                /// 3 - if expires then doesnot aliow to do any operation and log out.
                /// 4 - if wrong session passed then Check and pass invalid session.



                string Session = helper.GenerateSession(pmslogobj.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, pmslogobj.UserID.ToString(), appDflts.TimeOut.ToString());
                //string SessionChk = helper.SessionCheckWithFlag(rf.SessionId, rf.UserID, appDflts.TimeOut.ToString());
                if (SessionChk.Contains("-5"))
                {
                    LstPmsobj.First().ErrorDesc = SessionChk;
                }
                else if (SessionChk.Contains("-6"))
                {
                    /// <summary>
                    /// invalid session
                    /// </summary>
                    LstPmsobj.First().ErrorDesc = SessionChk;
                }
                /// <summary>
                ///  if sessioncheckflag is false -- dont check for session validation and pass the old session object back again
                /// </summary>
                else if (SessionChk == "false")
                {
                    LstPmsobj = rmpmsinfo.GetPMSLog(1);
                    if (LstPmsobj.Count > 0)
                    {
                        LstPmsobj.First().SessionId = LstPmsobj.First().SessionId;
                        LstPmsobj.First().ErrorDesc = "0";
                    }
                    else
                    {
                        LstPmsobj.First().SessionId = LstPmsobj.First().SessionId;
                        LstPmsobj.First().ErrorDesc = "0";
                    }
                }
                else
                {
                    LstPmsobj = rmpmsinfo.GetPMSLog(1);
                    if (LstPmsobj.Count > 0)
                    {
                        string[] arrval = SessionChk.Split('|');
                        LstPmsobj.First().SessionId = arrval[1];
                    }
                    else
                    {
                        /// <summary>
                        ///  Pass the new generated session object
                        /// </summary>
                        string[] arrval = SessionChk.Split('|');
                        LstPmsobj.First().SessionId = arrval[1];
                    }
                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "  - GtFltredRmLst", this.GetType().Name);
                LstPmsobj = new List<PMSLog> { new PMSLog { ErrorDesc = helper_repository.strinternalerror + "- GtFltredRmLst()" } };
            }
            return LstPmsobj;
        }


        /// <summary>
        /// KRTK - 07/15/2024 - Gets MAC address of last bar added to the room
        /// </summary>
        /// <param name="rm">string</param>
        /// <returns>
        /// Comretvalues
        /// </returns>
        [Route("Room/GetBarMAC")]
        [HttpPost]
        public Comretvalues GetBarMAC([FromBody] Room_new RmObj)
        {
            RoomsOps rm = new(appDflts);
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


                string Session = helper.GenerateSession(RmObj.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, RmObj.UserID.ToString(), appDflts.TimeOut.ToString());
                //string SessionChk = helper.SessionCheckWithFlag(pobj.SessionId, pobj.UserID.ToString(), appDflts.TimeOut.ToString());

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
                    cmrt.SessionId = RmObj.SessionId;
                    cmrt.Comm_ErrorDesc = rm.GetBarMACFromRoomNo(RmObj.RoomNumber).Comm_ErrorDesc;
                }
                else
                {
                    cmrt.Comm_ErrorDesc = rm.GetBarMACFromRoomNo(RmObj.RoomNumber).Comm_ErrorDesc;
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
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GetBarMAC", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- GetBarMAC" };
            }
            return cmrt;
        }


        #region RoomOldCodeBase_1605023
        /*   /// <summary>
           /// SMR - 03/02/2022 - Get All Room Info
           /// </summary>
           /// <returns>
           /// [List<RoomComModel>] - Get A list of all room if data present else single object with ErrorDesc in list
           /// </returns>
           [Route("Room/GtAllRooms")]
           [HttpPost]
           public List<RoomComModel> GtAllRooms(RoomComModel rmcommodel)
           {
               RoomsOps rm = new(appDflts);
               List<RoomComModel> LstRoles = new();
               try
               {
                   /// <summary>
                   /// ADH -- 09/03/2022 -- addition of session validation for every api call
                   /// Before doing any operation check for session expires or not
                   /// 1 - session check flag should be true for this operation. if flag is true then check for session validation otherwise just skip the session validation step.
                   /// 2 - if session does not expire then generate a new one and pass to front end.
                   /// 3 - if expires then doesnot aliow to do any operation and log out.
                   /// 4 - if wrong session passed then Check and pass invalid session.
                   /// </summary>
                   /// <returns>
                   /// [Comretvalues] - Flag (Success/Fail) for Session
                   /// </returns>


                   string Session = helper.GenerateSession(rmcommodel.UserID.ToString());
                   string SessionChk = helper.SessionCheckWithFlag(Session, rmcommodel.UserID.ToString(), appDflts.TimeOut.ToString());
                   //string SessionChk = helper.SessionCheckWithFlag(rmcommodel.SessionId, rmcommodel.UserID.ToString(), appDflts.TimeOut.ToString());


                   if (SessionChk.Contains("-5"))
                   {
                       /// <summary>
                       /// session expired
                       /// </summary>
                       rmcommodel.ErrorDesc = SessionChk;
                       LstRoles.Add(rmcommodel);
                   }
                   else if (SessionChk.Contains("-6"))
                   {

                       /// <summary>
                       /// invalid session
                       /// </summary>
                       rmcommodel.ErrorDesc = SessionChk;
                       LstRoles.Add(rmcommodel);
                   }
                   /// <summary>
                   ///  if sessioncheckflag is false -- dont check for session validation and pass the old session object back again
                   /// </summary>
                   else if (SessionChk == "false")
                   {
                       LstRoles = rm.GetAllRoomInfo();


                       if (LstRoles.Count > 0)
                       {

                           LstRoles.First().SessionId = rmcommodel.SessionId;
                           //LstUP.First().ErrorDesc = "0";
                       }
                       else
                       {

                           LstRoles.First().SessionId = rmcommodel.SessionId;
                           //up.ErrorDesc = "0";
                           LstRoles.Add(rmcommodel);
                       }

                   }
                   else
                   {

                       LstRoles = rm.GetAllRoomInfo();


                       if (LstRoles.Count > 0)
                       {

                           string[] arrval = SessionChk.Split('|');
                           LstRoles.First().SessionId = arrval[1];
                           //LstUP.First().ErrorDesc = "0";
                       }
                       else
                       {
                           /// <summary>
                           ///  Pass the new generated session object
                           /// </summary>
                           string[] arrval = SessionChk.Split('|');
                           LstRoles.First().SessionId = arrval[1];


                       }

                   }

               }
               catch (Exception ex)
               {
                   S5NTPErrorPublisher ErrorPublish = new(appDflts);
                   DataSet dstDB = new();
                   dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GtAllRooms", this.GetType().Name);
                   LstRoles = new List<RoomComModel> { new RoomComModel { ErrorDesc = helper_repository.strinternalerror + "- GtAllRooms" } };
               }
               return LstRoles;
           }

           /// <summary>
           /// SMR - 03/02/2022 - Save bulk room info with bar and menu information
           /// </summary>
           /// <param name="LstRmObj">[List<Room>]</param>
           /// <returns>
           /// Comretvalues - Flag - Success(ID) / Fail (-1)
           /// </returns>
           [Route("Room/InsBulkRoom")]
           [HttpPost]
           public Comretvalues InsBulkRoom([FromBody] List<Room> LstRmObj)
           {
               RoomsOps rm = new(appDflts);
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


                   string Session = helper.GenerateSession(LstRmObj.First().UserID.ToString());
                   string SessionChk = helper.SessionCheckWithFlag(Session, LstRmObj.First().UserID.ToString(), appDflts.TimeOut.ToString());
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
                       cmrt = rm.InsertBulkRoomInfo(LstRmObj);
                       cmrt.SessionId = LstRmObj.First().SessionId;
                   }
                   else
                   {
                       cmrt = rm.InsertBulkRoomInfo(LstRmObj);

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
                   dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- InsBulkRoom", this.GetType().Name);
                   cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- InsBulkRoom" };
               }
               return cmrt;
           }


           /// <summary>
           /// SMR - 03/04/2022 - Get individual room info
           /// </summary>
           /// <param name="RmObj">Room</param>
           /// <returns>
           /// Room - Detailed Room info with PMS, Refill, Bar, Menu
           /// </returns>
           [Route("Room/GtRoomById")]
           [HttpPost]
           public Room GtRoomById([FromBody] Room RmObj)
           {
               RoomsOps rmsops = new(appDflts);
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


                   string Session = helper.GenerateSession(RmObj.UserID.ToString());
                   string SessionChk = helper.SessionCheckWithFlag(Session, RmObj.UserID.ToString(), appDflts.TimeOut.ToString());
                   //string SessionChk = helper.SessionCheckWithFlag(RmObj.SessionId, RmObj.UserID.ToString(), appDflts.TimeOut.ToString());

                   if (SessionChk.Contains("-5"))
                   {
                       /// <summary>
                       /// session expired
                       /// </summary>
                       RmObj.ErrorDesc = SessionChk;
                   }
                   else if (SessionChk.Contains("-6"))
                   {
                       /// <summary>
                       /// invalid session
                       /// </summary>

                       RmObj.ErrorDesc = SessionChk;
                   }

                   /// <summary>
                   ///  if sessioncheckflag is false -- dont check for session validation and pass the old session object back again
                   /// </summary>

                   else if (SessionChk == "false")
                   {
                       RmObj = rmsops.GetIndividualRoomDtls(RmObj);
                       RmObj.SessionId = RmObj.SessionId;
                   }
                   else
                   {
                       RmObj = rmsops.GetIndividualRoomDtls(RmObj);



                       /// <summary>
                       ///  Pass the new generated session object
                       /// </summary>
                       string[] arrval = SessionChk.Split('|');
                       RmObj.SessionId = arrval[1];
                   }

               }
               catch (Exception ex)
               {
                   S5NTPErrorPublisher ErrorPublish = new(appDflts);
                   DataSet dstDB = new();
                   dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GtRoomById", this.GetType().Name);
                   RmObj = new Room { ErrorDesc = helper_repository.strinternalerror + "- GtRoomById" };
               }
               return RmObj;
           }


           /// <summary>
           /// SMR - 03/16/2022 - Update Bar info, Menu info and room status of multiple rooms
           /// </summary>
           /// <param name="RmObj">RoomBulkInfo</param>
           /// <returns>
           /// [Comretvalues] - Flag - success(0), fail(-1)
           /// </returns>
           [Route("Room/RoomBulkUpdt")]
           [HttpPost]
           public Comretvalues RoomBulkUpdt([FromBody] RoomBulkInfo RmObj)
           {
               RoomsOps rm = new(appDflts);
               Comretvalues cmrt = new Comretvalues();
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
                   string Session = helper.GenerateSession(RmObj.UserID.ToString());
                   string SessionChk = helper.SessionCheckWithFlag(Session, RmObj.UserID.ToString(), appDflts.TimeOut.ToString());
                   //string SessionChk = helper.SessionCheckWithFlag(pobj.SessionId, pobj.UserID.ToString(), appDflts.TimeOut.ToString());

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
                       cmrt = rm.UpdateBulkRoomInfo(RmObj);
                       cmrt.SessionId = RmObj.SessionId;
                   }
                   else
                   {
                       cmrt = rm.UpdateBulkRoomInfo(RmObj);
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
                   dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + " - RoomBulkUpdt", this.GetType().Name);
                   cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- RoomBulkUpdt" };
               }
               return cmrt;

           }

           /// <summary>
           /// SMR - 03/04/2022 - Save BAr and menu info for individual room
           /// </summary>
           /// <param name="RmObj"></param>
           /// <returns></returns>
           [Route("Room/SaveBrNMnuInfoFrRm")]
           [HttpPost]
           public Comretvalues SaveBrNMnuInfoFrRm([FromBody] Room RmObj)
           {
               RoomsOps rm = new(appDflts);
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


                   string Session = helper.GenerateSession(RmObj.UserID.ToString());
                   string SessionChk = helper.SessionCheckWithFlag(Session, RmObj.UserID.ToString(), appDflts.TimeOut.ToString());
                   //string SessionChk = helper.SessionCheckWithFlag(pobj.SessionId, pobj.UserID.ToString(), appDflts.TimeOut.ToString());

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
                       if(RmObj.LstBarModelInfo.Count > 0 && RmObj.LstMenuInfo.Count > 0)
                       {
                           //method(bar list, menu list, roomid, rooset id, insert flag(1))

                           if (RmObj.LstBarModelInfo.First().BarModelID > 0 && RmObj.LstMenuInfo.First().RmMenu_MenuId > 0)
                           {
                               cmrt = rm.SaveBarAndMenuInfoForEachRoom(RmObj.LstBarModelInfo, RmObj.LstMenuInfo, RmObj.RoomId, RmObj.RoomSetID, RmObj.RoomSet_Name, 1);
                           }
                           else
                           {
                               cmrt.Comm_ErrorDesc = "0|Success";
                           }
                       }
                       else
                       {
                           cmrt.Comm_ErrorDesc = "-1|Some associated bar menu details has not received";
                       }
                       cmrt.SessionId = RmObj.SessionId;
                   }
                   else
                   {
                       if (RmObj.LstBarModelInfo.Count > 0 && RmObj.LstMenuInfo.Count > 0)
                       {
                           //method(bar list, menu list, roomid, rooset id, insert flag(1))
                           if (RmObj.LstBarModelInfo.First().BarModelID > 0 && RmObj.LstMenuInfo.First().RmMenu_MenuId > 0)
                           {
                               cmrt = rm.SaveBarAndMenuInfoForEachRoom(RmObj.LstBarModelInfo, RmObj.LstMenuInfo, RmObj.RoomId, RmObj.RoomSetID, RmObj.RoomSet_Name, 1);
                           }
                           else
                           {
                               cmrt.Comm_ErrorDesc = "0|Success";
                           }
                       }
                       else
                       {
                           cmrt.Comm_ErrorDesc = "-1|Some associated bar menu details has not received";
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
                   dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- SaveBrNMnuInfoFrRm", this.GetType().Name);
                   cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- SaveBrNMnuInfoFrRm" };
               }
               return cmrt;
           }

        
        /// <summary>
        /// SMR - 03/04/2022 - Save PMS and Refiller info for individual room
        /// </summary>
        /// <param name="RmObj">Room</param>
        /// <returns>
        /// Comretvalues - Flag - Success(ID) / Fail (-1)
        /// </returns>
        [Route("Room/SavePmsRefilrInfoFrRm")]
        [HttpPost]
        public Comretvalues SavePmsRefilrInfoFrRm([FromBody] Room RmObj)
        {
            RoomsOps rm = new(appDflts);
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


                string Session = helper.GenerateSession(RmObj.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, RmObj.UserID.ToString(), appDflts.TimeOut.ToString());
                //string SessionChk = helper.SessionCheckWithFlag(pobj.SessionId, pobj.UserID.ToString(), appDflts.TimeOut.ToString());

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
                    cmrt = rm.EditIndividualRoomInfo(RmObj);
                    cmrt.SessionId = RmObj.SessionId;
                }
                else
                {
                    cmrt = rm.EditIndividualRoomInfo(RmObj);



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
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- SavePmsRefilrInfoFrRm", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- SavePmsRefilrInfoFrRm" };
            }
            return cmrt;
        }
        
        /// <summary>
        /// SMR - 28/10/2022 - Add bar/menu to multiple rooms at a time
        /// </summary>
        /// <param name="pRmCmdl"></param>
        /// <returns>
        /// [Comretvalues] - Flag - success(0), fail(-1)
        /// </returns>
        [Route("Room/AddBarAndMenuDtlsBulk")]
        [HttpPost]
        public Comretvalues AddBarAndMenuDtlsBulk([FromBody] List<RoomComModel> pRmCmdl)
        {
            RoomsOps rm = new(appDflts);
            Comretvalues cmrt = new();
            try
            {
                /// <summary>
                /// ADH -- 09/03/2022 -- addition of session validation for every api call
                /// Before doing any operation check for session expires or not
                /// 1 - session check flag should be true for this operation. if flag is true then check for session validation otherwise just skip the session validation step.
                /// 2 - if session does not expire then generate a new one and pass to front end.
                /// 3 - if expires then doesnot aliow to do any operation and log out.
                /// 4 - if wrong session passed then Check and pass invalid session.
                /// </summary>
                /// <returns>
                /// [Comretvalues] - Flag (Success/Fail) for Session
                /// </returns>
                string Session = helper.GenerateSession(pRmCmdl.First().UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, pRmCmdl.First().UserID.ToString(), appDflts.TimeOut.ToString());
                //string SessionChk = helper.SessionCheckWithFlag(rmcommodel.SessionId, rmcommodel.UserID.ToString(), appDflts.TimeOut.ToString());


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
                    cmrt = rm.SaveBarAndMenuInfoForBulkRm(pRmCmdl);
                    cmrt.SessionId = pRmCmdl.First().SessionId;
                }
                else
                {
                    cmrt = rm.SaveBarAndMenuInfoForBulkRm(pRmCmdl);
                    cmrt.SessionId = pRmCmdl.First().SessionId;
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- AddBarAndMenuDtlsBulk", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- AddBarAndMenuDtlsBulk" } ;
            }
            return cmrt;
        }

         */
        #endregion


    }
}

