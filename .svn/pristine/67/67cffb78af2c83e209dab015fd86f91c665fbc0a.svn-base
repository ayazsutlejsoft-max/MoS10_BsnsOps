using ConfigurationBsnsOps;
using MySql.Data.MySqlClient;
using NTPS5.BsnsOps.BarEventsOps;
using NTPS5.BsnsOps.Model;
using NTPS5.BsnsOps.Model.Events;
using S5NTP.DBManagement;
using S5NTP.ErrorPublisher;
using S5NTP.MySQLCmdPrms;
using S5NTP.ResourcesBsnsOps;
using System.Data;
using System.Text;

namespace RefillBsnsOps
{
    public class RefillOps : MySQLCmdRet
    {
        private ApplicationDefaults _appDflts;
        private static readonly System.DateTime Jan1st1970 = new System.DateTime(1970, 1, 1, 0, 0, 0, System.DateTimeKind.Utc);
        public RefillOps(ApplicationDefaults applicationDefaults)
        {
            _appDflts = applicationDefaults;
        }

        /// <summary>
        /// GP - 27/5/2023 -  Inserts schedule refill info to refill, refillroom, roomrefillData, attendantrefill, attendantrefill_save
        /// KRTK - 28/09/2023 - Made changes to code as per updated refill_save stored procedure
        /// /// KRTK - 11/26/2025 - Passing refill ID to SaveScheduleAttendantRefill method so that we can pick accurate data in refill stock report
        /// Madhu - 12/11/2025 - Fetching roomid, barid, bar_refillreason from postdata instead of calling GetAllRoomDtls(Listrooms, true) method, and making use of them
        /// </summary>
        /// <param name="rf"></param>
        /// <returns>[Comretvalues] -  Gets successful or fail message when updated or inserted</returns>

        public Comretvalues InsertRefillInfo(Refill rf)
        {
            Comretvalues cmrt = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            int refillID = 0;
            DateTime dt_StartTimeStamp;
            //List<Room_new> LstRoom_new;
            List<RoomBars> LstRoom;
            List<RoomRefillData> LstroomRefillData = new();
            List<AttendantRefillEvents> LstAttendantRefillEvents = new();
            List<AttendantRefill> LstAttendantRefill = new();
            List<Room> Listrooms = new();
            List<String> Lststrbuld = new();
            List<String> Lstspname = new();
            List<MySqlCommand> Lsttcmddb = new();
            try
            {
                dictionputassvar.Add("int_CreatorID", (int)DataTypeId.Int);
                dictionputassvar.Add("int_RefillerID", (int)DataTypeId.Int);
                dictionputassvar.Add("dt_CreatedDate", (int)DataTypeId.DateTime);
                dictionputassvar.Add("dt_StartDate", (int)DataTypeId.DateTime);
                dictionputassvar.Add("dt_EndDate", (int)DataTypeId.DateTime);
                dictionputassvar.Add("var_RoomIds", (int)DataTypeId.VarChar);
                dictionputassvar.Add("intnuofrows", (int)DataTypeId.Int);

                /*Replace #C!  with helper_repository.rowsepdesc*/
                rf.RefillRooms = rf.RefillRooms.Replace(helper_repository.Columnsep, helper_repository.rowsepdesc.ToString());

                int result = rf.RefillRooms.ToString().Split(helper_repository.rowsepdesc.ToString()).Count();
                strbuild.Append("1" + helper_repository.colsep + rf.Refill_CreatedBy + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + rf.Refill_RefillerId + helper_repository.colsep);
                strbuild.Append("3" + helper_repository.colsep + DateTime.Now + helper_repository.colsep);
                dt_StartTimeStamp = DateTime.Now;
                strbuild.Append("4" + helper_repository.colsep + dt_StartTimeStamp + helper_repository.colsep);
                strbuild.Append("5" + helper_repository.colsep + helper_repository.datetimedefault() + helper_repository.colsep);
                strbuild.Append("6" + helper_repository.colsep + rf.RefillRooms + helper_repository.colsep);
                strbuild.Append("7" + helper_repository.colsep + rf.RefillRooms.ToString().Split(helper_repository.rowsepdesc.ToString()).Count());

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.Refill_Save", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (Convert.ToInt32(dst1.Tables[0].Rows[0][0].ToString()) > 0)
                    {
                        refillID = Convert.ToInt32(dst1.Tables[0].Rows[0][0].ToString());

                        //Listrooms = dst1.Tables[0].AsEnumerable().Select(dataRow => new Room
                        //{
                        //    RoomId = dataRow.Field<int>("RoomID")
                        //}).ToList();

                        //LstRoom_new = GetAllRoomDtls(Listrooms, true); /*RD 10/17/2023 Require relook and otpimization probably*/

                        LstRoom = rf.RoomBarsLst;

                        // KRTK - 12/23/2025 - Filtering out scheduled rooms for refill
                        List<int> refillRooms = new();
                        refillRooms = dst1.Tables[0].AsEnumerable().Select(row => row.Field<int>("RoomID")).ToList();
                        LstRoom = LstRoom.FindAll(w => refillRooms.Contains(w.RoomId));

                        if (LstRoom.Count() > 0)
                        {
                            foreach (RoomBars roomBars in LstRoom)
                            {
                                foreach (BarsInRoomLst barsInRoomLst in roomBars.BarsInRoom)
                                {
                                    // KRTK - 12/24/2025 - Skipping bar if bar has no reason for refill
                                    if (barsInRoomLst.BR_Bar_RefillReason == Reason.NO_REASON)
                                        continue;

                                    RoomRefillData roomRefillData = new()
                                    {
                                        RefillId = refillID,
                                        RoomId = roomBars.RoomId,
                                        Barid = barsInRoomLst.BR_BarId,
                                        RRfDt_Status = RoomRefillDataStatus.NOT_VISITED,
                                        RRfDt_Reason = barsInRoomLst.BR_Bar_RefillReason,
                                        RRfDt_IsConfirmed = (byte)0,
                                        RRfDt_LastSale = 0
                                    };
                                    LstroomRefillData.Add(roomRefillData);
                                    AttendantRefillEvents attendantRefillEvents = new()
                                    {
                                        AttdntREnt_RefillId = refillID,
                                        AttdntREnt_UserID = rf.Refill_RefillerId,
                                        AttdntREnt_RoomID = roomBars.RoomId,
                                        AttdntREnt_BarId = barsInRoomLst.BR_BarId,
                                        AttdntREnt_Reason = barsInRoomLst.BR_Bar_RefillReason,
                                        AttdntREnt_StrtTimeStamp = dt_StartTimeStamp
                                    };
                                    LstAttendantRefillEvents.Add(attendantRefillEvents);
                                    AttendantRefill attendantRefill = new()
                                    {
                                        AttdntRfl_UserID = rf.Refill_RefillerId,
                                        AttdntRfl_RoomID = roomBars.RoomId,
                                        AttdntRfl_BarId = barsInRoomLst.BR_BarId,
                                        AttdntRfl_PhoneId = 0
                                    };
                                    LstAttendantRefill.Add(attendantRefill);

                                }
                            }

                            SvRmRflDt(LstroomRefillData, ref Lsttcmddb, ref Lstspname, ref Lststrbuld);
                            SaveAttendantRefillEvents(LstAttendantRefillEvents, ref Lsttcmddb, ref Lstspname, ref Lststrbuld);
                            /// KRTK - 11/26/2025 - Passing refill ID
                            SaveScheduleAttendantRefill(LstAttendantRefill, ref Lsttcmddb, ref Lstspname, ref Lststrbuld, refillID);

                            dst1 = db1.DBTransact(Lstspname.ToArray(), Lststrbuld.ToArray(), Lsttcmddb.ToArray(), S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

                            if (dst1.Tables.Count > 0)
                            {
                                cmrt.Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString();
                            }
                            else
                                cmrt.Comm_ErrorDesc = "-1|Failed";


                            //if (LstRoom_new.FirstOrDefault().ErrorDesc.Split("|")[0] == "0")
                            //{
                            //    foreach (Room_new room_New in LstRoom_new)
                            //    {
                            //        foreach (Bar bar in room_New.LstBarInfo)
                            //        {
                            //            RoomRefillData roomRefillData = new()
                            //            {
                            //                RefillId = refillID,
                            //                RoomId = room_New.RoomId,
                            //                Barid = bar.Barid,
                            //                RRfDt_Status = RoomRefillDataStatus.NOT_VISITED,
                            //                RRfDt_Reason = bar.Bar_refillReason,
                            //                RRfDt_IsConfirmed = (byte)0,
                            //                RRfDt_LastSale = 0
                            //            };
                            //            LstroomRefillData.Add(roomRefillData);
                            //            AttendantRefillEvents attendantRefillEvents = new()
                            //            {
                            //                AttdntREnt_RefillId = refillID,
                            //                AttdntREnt_UserID = rf.Refill_RefillerId,
                            //                AttdntREnt_RoomID = room_New.RoomId,
                            //                AttdntREnt_BarId = bar.Barid,
                            //                AttdntREnt_Reason = bar.Bar_refillReason,
                            //                AttdntREnt_StrtTimeStamp = dt_StartTimeStamp
                            //            };
                            //            LstAttendantRefillEvents.Add(attendantRefillEvents);
                            //            AttendantRefill attendantRefill = new()
                            //            {
                            //                AttdntRfl_UserID = rf.Refill_RefillerId,
                            //                AttdntRfl_RoomID = room_New.RoomId,
                            //                AttdntRfl_BarId = bar.Barid,
                            //                AttdntRfl_PhoneId = 0
                            //            };
                            //            LstAttendantRefill.Add(attendantRefill);

                            //        }
                            //    }

                            //    SvRmRflDt(LstroomRefillData, ref Lsttcmddb, ref Lstspname, ref Lststrbuld);
                            //    SaveAttendantRefillEvents(LstAttendantRefillEvents, ref Lsttcmddb, ref Lstspname, ref Lststrbuld);
                            //    /// KRTK - 11/26/2025 - Passing refill ID
                            //    SaveScheduleAttendantRefill(LstAttendantRefill, ref Lsttcmddb, ref Lstspname, ref Lststrbuld, refillID);

                            //    dst1 = db1.DBTransact(Lstspname.ToArray(), Lststrbuld.ToArray(), Lsttcmddb.ToArray(), S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

                            //    if (dst1.Tables.Count > 0)
                            //    {
                            //        cmrt.Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString();
                            //    }
                            //    else
                            //        cmrt.Comm_ErrorDesc = "-1|Failed";
                            //}
                        }
                        else
                        {
                            var rooms = rf.RefillRooms?.Split(helper_repository.Columnsep)?.Select(Int32.Parse)?.ToList();
                            cmrt = new Comretvalues { Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + string.Join(",", rooms) + " Rooms Already Scheduled |" + dst1.Tables[0].Rows[0][1].ToString() };
                        }
                    }
                    else
                    {
                        cmrt = new Comretvalues { Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() };
                    }
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- InsertRefillInfo", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- InsertRefillInfo" };
            }
            return cmrt;
        }


        /// <summary>
        /// GP - 27/5/2023 - Schedule Refill to string of rooms with refillID - Save data in refillroom
        /// </summary>
        /// <param name="rooms"></param>
        /// <param name="refillID"></param>
        /// <returns>[Comretvalues] -  Gets successful or fail message when updated or inserted</returns>

        private Comretvalues ScheduleRoomsForRefill(List<int> rooms, int refillID)
        {
            Comretvalues cmrt = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1;
            S5NTPDBMngt db1 = new(_appDflts);
            string[] arrstrbuld;
            string[] arrspname;
            MySqlCommand[] arrtcmddb;
            int intCount = 0;
            try
            {
                dictionputassvar.Add("bgnt_RflRm_RefillId", (int)DataTypeId.BigInt);
                dictionputassvar.Add("int_RflRm_RoomID", (int)DataTypeId.Int);
                dictionputassvar.Add("ty_RflRm_Sts", (int)DataTypeId.TinyInt);

                arrstrbuld = new string[rooms.Count];
                arrspname = new string[rooms.Count];
                arrtcmddb = new MySqlCommand[rooms.Count];

                foreach (int i in rooms)
                {
                    strbuild.Append("1" + helper_repository.colsep + refillID + helper_repository.colsep);
                    strbuild.Append("2" + helper_repository.colsep + i + helper_repository.colsep);
                    strbuild.Append("3" + helper_repository.colsep + 1);

                    cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                    arrstrbuld[intCount] = strbuild.ToString();
                    arrtcmddb[intCount] = cmddb;
                    arrspname[intCount] = "S5NTP.RefillRoom_Save";

                    strbuild = new StringBuilder();
                    cmddb = new MySqlCommand();

                    intCount++;
                }
                dst1 = db1.DBTransact(arrspname, arrstrbuld, arrtcmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

                if (dst1.Tables.Count > 0)
                {
                    for (int i = 0; i < dst1.Tables.Count; i++)
                    {
                        if (dst1.Tables[i].Columns.Count > 0)
                        {
                            cmrt.Comm_ErrorDesc = cmrt.Comm_ErrorDesc + dst1.Tables[i].Rows[0][0].ToString() + "|" + dst1.Tables[i].Rows[0][1].ToString() + "|";
                        }
                    }
                }
                else
                    cmrt.Comm_ErrorDesc = "-1|Save Failed";
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- ScheduleRoomsForRefill", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- ScheduleRoomsForRefill" };
            }
            return cmrt;
        }

        /// <summary>
        /// GP - 9/6/2023 - Gets Refill data for confirm refill based on RefillId 
        /// CHAI - 04/15/2026 - Changed RefillId from INT to BIGINT
        /// </summary>
        /// <param name="rf"></param>
        /// <returns>[List<Refill>] - Get A LstRfl of all Refill info  if RefillId is 0 if data present else single object with ErrorDesc in list</returns>
        public List<Refill> GetRefillDataRooms(Refill rf)
        {
            List<Refill> LstRfl = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            try
            {
                dictionputassvar.Add("bgnt_RefillId", (int)DataTypeId.BigInt);

                strbuild.Append("1" + helper_repository.colsep + rf.RefillId);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.Refill_Get", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {

                        LstRfl = GetRefillData(dst1);
                    }
                    else
                    {
                        LstRfl = new List<Refill> { new Refill { ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() } };
                    }
                }
                else
                {
                    LstRfl = new List<Refill> { new Refill { RefillId = rf.RefillId, ErrorDesc = "-1|No data found" } };
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GetRefillDataRooms", this.GetType().Name);
                LstRfl = new List<Refill> { new Refill { ErrorDesc = helper_repository.strinternalerror + "-GetRefillDataRooms" } };
            }
            return LstRfl;
        }
        /// <summary>
        /// GP - 9/6/2023 - Gets the list of refill from dataset 
        /// CHAI - 04/15/2026 - Changed RefillId from INT to BIGINT
        /// </summary>
        /// <param name="dst1"></param>
        /// <returns>[List<Refill>] - Get A LstRfl of all Refill info from dataset</returns>
        private List<Refill> GetRefillData(DataSet dst1)
        {
            List<Refill> LstRfl = new();
            DataTable dt = dst1.Tables[0].AsEnumerable().GroupBy(r => r.Field<int>("RefillId")).Select(g => g.First()).CopyToDataTable();
            LstRfl = (from r in dt.AsEnumerable()
                      select new Refill
                      {
                          RefillId = helper_repository.CheckForDBNull(r["RefillId"]) ? Convert.ToInt64(r["RefillId"]) : 0,
                          Refill_CreatedBy = helper_repository.CheckForDBNull(r["Refill_CreatedBy"]) ? Convert.ToInt32(r["Refill_CreatedBy"]) : 0,
                          Refill_RefillerId = helper_repository.CheckForDBNull(r["Refill_RefillerId"]) ? Convert.ToInt32(r["Refill_RefillerId"]) : 0,
                          Refill_RefillerName = helper_repository.CheckForDBNull(r["Refiller_Name"]) ? Convert.ToString(r["Refiller_Name"]) : "",
                          Refill_CreatedDt = helper_repository.CheckForDBNull(r["Refill_CreatedDt"]) ? Convert.ToDateTime(r["Refill_CreatedDt"]) : helper_repository.datetimedefault(),
                          Refill_StartDt = helper_repository.CheckForDBNull(r["Refill_StartDt"]) ? Convert.ToDateTime(r["Refill_StartDt"]) : helper_repository.datetimedefault(),
                          Refill_EndDt = helper_repository.CheckForDBNull(r["Refill_EndDt"]) ? Convert.ToDateTime(r["Refill_EndDt"]) : helper_repository.datetimedefault(),
                          Refill_IsActive = helper_repository.CheckForDBNull(r["Refill_IsActive"]) ? Convert.ToByte(r["Refill_IsActive"]) : (byte)0,
                          Roominfo = getRoomRefillInfo(dst1, r),
                          ErrorDesc = "0|Success"
                      }).ToList();
            return LstRfl;
        }
        /// <summary>
        /// GP - 9/6/2023 - Gets the list of Rooms for a refillid from dataset 
        /// CHAI - 04/15/2026 - Changed RefillId from INT to BIGINT
        /// </summary>
        /// <param name="dst1"></param>
        /// <param name="r"></param>
        /// <returns>[List<Refillroom>] - Get A list of refillrooms info for a refillid from dataset</returns>
        private List<Refillroom> getRoomRefillInfo(DataSet dst1, DataRow r)
        {
            List<Refillroom> rd = (from rw in dst1.Tables[0].AsEnumerable()
                                   where rw.Field<int>("RefillId") == Convert.ToInt64(r["RefillId"])
                                   select new Refillroom
                                   {
                                       RflRm_RoomID = helper_repository.CheckForDBNull(rw["RflRm_RoomID"]) ? Convert.ToInt32(rw["RflRm_RoomID"]) : 0,
                                       RflRm_Sts = helper_repository.CheckForDBNull(rw["RflRm_Sts"]) ? Convert.ToByte(rw["RflRm_Sts"]) : (byte)0,
                                       Room_Number = helper_repository.CheckForDBNull(rw["Room_Number"]) ? Convert.ToString(rw["Room_Number"]) : "",
                                   }).ToList();
            return rd;
        }


        /// <summary>
        /// GP - 9/6/2023 - Confirms refill in refillroom, refill, roomrefilldata Tables
        /// KRTK - 03/18/2024 - MS-305 - Added int_UserID param for event generation
        /// </summary>
        /// <param name="rf"></param>
        /// <returns>[Comretvalues] -  Gets successful or fail message when updated</returns>
        public Comretvalues FinishRefillOps(Refill rf)
        {
            var rflIds = rf.RefillIds.Split(helper_repository.Columnsep)?.Select(Int32.Parse)?.ToList();

            Comretvalues cmrt = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1;
            S5NTPDBMngt db1 = new(_appDflts);
            string[] arrstrbuld;
            string[] arrspname;
            MySqlCommand[] arrtcmddb;
            int intCount = 0;
            try
            {
                dictionputassvar.Add("bgnt_RefillId", (int)DataTypeId.BigInt);
                dictionputassvar.Add("int_UserID", (int)DataTypeId.Int);

                arrstrbuld = new string[rflIds.Count];
                arrspname = new string[rflIds.Count];
                arrtcmddb = new MySqlCommand[rflIds.Count];

                foreach (int i in rflIds)
                {
                    strbuild.Append("1" + helper_repository.colsep + i + helper_repository.colsep);
                    strbuild.Append("2" + helper_repository.colsep + rf.UserID);

                    cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                    arrstrbuld[intCount] = strbuild.ToString();
                    arrtcmddb[intCount] = cmddb;
                    arrspname[intCount] = "S5NTP.Refill_Finish";

                    strbuild = new StringBuilder();
                    cmddb = new MySqlCommand();

                    intCount++;
                }
                dst1 = db1.DBTransact(arrspname, arrstrbuld, arrtcmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

                if (dst1.Tables.Count > 0)
                {
                    cmrt.Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString();
                }
                else
                    cmrt.Comm_ErrorDesc = "-1|Coundn't complete refill";
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- FinishRefillOps", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- FinishRefillOps" };
            }
            return cmrt;
        }
        /// <summary>
        /// GP - 27/5/2023 - Saves RoomRefillData in bulk
        /// KRTK - 03/18/2024 - MS-305 - Added int_UserID param for event generation
        /// CHAI - 04/15/2026 - Changed RRfDt_Id from INT to BIGINT
        /// KRTK - 11/11/2025 - Added fromUI variable to identify if the call is made from UI

        /// </summary>
        /// <param name="dr"></param>
        /// <returns>[Comretvalues] -  Gets successful or fail message when updated or inserted</returns>
        public Comretvalues SvRmRflDt(List<RoomRefillData> dr, bool fromUI = false)
        {
            Comretvalues cmrt = new();
            MySqlCommand cmddb = new();
            MySqlCommand[] arrtcmddb;
            string[] arrspname;
            string[] arrstrbuld;
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1;
            S5NTPDBMngt db1 = new(_appDflts);
            int intCount = 0;

            try
            {
                if (dr.Count > 0)
                {
                    dictionputassvar.Add("bgnt_RRfDt_Id", (int)DataTypeId.BigInt);
                    dictionputassvar.Add("bgnt_RRfDt_RefillId", (int)DataTypeId.BigInt);
                    dictionputassvar.Add("int_RRfDt_RoomId", (int)DataTypeId.Int);
                    dictionputassvar.Add("int_RRfDt_BarId", (int)DataTypeId.Int);
                    dictionputassvar.Add("ty_RRfDt_Status", (int)DataTypeId.TinyInt);
                    dictionputassvar.Add("ty_RRfDt_Reason", (int)DataTypeId.TinyInt);
                    dictionputassvar.Add("ty_RRfDt_IsConfirmed", (int)DataTypeId.TinyInt);
                    dictionputassvar.Add("int_RRfDt_LastSale", (int)DataTypeId.Int);
                    dictionputassvar.Add("int_UserID", (int)DataTypeId.Int);
                    dictionputassvar.Add("ty_Source", (int)DataTypeId.TinyInt);

                    arrstrbuld = new string[dr.Count];
                    arrspname = new string[dr.Count];
                    arrtcmddb = new MySqlCommand[dr.Count];

                    foreach (var i in dr)
                    {
                        strbuild.Append("1" + helper_repository.colsep + i.RRfDt_Id + helper_repository.colsep);
                        strbuild.Append("2" + helper_repository.colsep + i.RefillId + helper_repository.colsep);
                        strbuild.Append("3" + helper_repository.colsep + i.RoomId + helper_repository.colsep);
                        strbuild.Append("4" + helper_repository.colsep + i.Barid + helper_repository.colsep);
                        strbuild.Append("5" + helper_repository.colsep + (i.RRfDt_Status != null ? (byte)i.RRfDt_Status.GetValueOrDefault() : (byte)RoomRefillDataStatus.NOT_VISITED) + helper_repository.colsep);
                        strbuild.Append("6" + helper_repository.colsep + (i.RRfDt_Reason != null ? (byte)i.RRfDt_Reason.GetValueOrDefault() : (byte)Reason.LAST_VISIT_TOO_OLD) + helper_repository.colsep);
                        strbuild.Append("7" + helper_repository.colsep + i.RRfDt_IsConfirmed + helper_repository.colsep);
                        strbuild.Append("8" + helper_repository.colsep + i.RRfDt_LastSale + helper_repository.colsep);
                        strbuild.Append("9" + helper_repository.colsep + i.UserID + helper_repository.colsep);
                        strbuild.Append("10" + helper_repository.colsep + (fromUI ? 1 : 0));

                        cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                        arrstrbuld[intCount] = strbuild.ToString();
                        arrtcmddb[intCount] = cmddb;
                        arrspname[intCount] = "S5NTP.RoomRefillData_Save";


                        strbuild = new StringBuilder();
                        cmddb = new MySqlCommand();
                        intCount++;
                    }
                    dst1 = db1.DBTransact(arrspname, arrstrbuld, arrtcmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

                    if (dst1.Tables.Count > 0)
                    {
                        cmrt.Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString();
                    }
                    else
                        cmrt.Comm_ErrorDesc = "-1|Failed";
                }
                else
                {
                    cmrt.Comm_ErrorDesc = "-1|Failed";
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- SvRmRflDt", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- SvRmRflDt" };
            }
            return cmrt;
        }
        /// <summary>
        /// RD - 10/18/2023 - Inserts RoomRefillData in a batch
        /// CHAI - 04/15/2026 - Changed RRfDt_RefillId , RRfDt_Id from INT to BIGINT
        /// </summary>
        /// <param name="dr"></param>
        /// <returns>[Comretvalues] -  Gets successful or fail message when updated or inserted</returns>
        public Comretvalues SvRmRflDt(List<RoomRefillData> dr, ref List<MySqlCommand> Lsttcmddb, ref List<string> Lstspname, ref List<string> Lststrbuld)
        {
            Comretvalues cmrt = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1;
            S5NTPDBMngt db1 = new(_appDflts);

            try
            {
                dictionputassvar.Add("bgnt_RRfDt_Id", (int)DataTypeId.BigInt);
                dictionputassvar.Add("bgnt_RRfDt_RefillId", (int)DataTypeId.BigInt);
                dictionputassvar.Add("int_RRfDt_RoomId", (int)DataTypeId.Int);
                dictionputassvar.Add("int_RRfDt_BarId", (int)DataTypeId.Int);
                dictionputassvar.Add("ty_RRfDt_Status", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("ty_RRfDt_Reason", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("ty_RRfDt_IsConfirmed", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("int_RRfDt_LastSale", (int)DataTypeId.Int);

                foreach (var i in dr)
                {
                    strbuild.Append("1" + helper_repository.colsep + i.RRfDt_Id + helper_repository.colsep);
                    strbuild.Append("2" + helper_repository.colsep + i.RefillId + helper_repository.colsep);
                    strbuild.Append("3" + helper_repository.colsep + i.RoomId + helper_repository.colsep);
                    strbuild.Append("4" + helper_repository.colsep + i.Barid + helper_repository.colsep);
                    strbuild.Append("5" + helper_repository.colsep + (i.RRfDt_Status != null ? (byte)i.RRfDt_Status.GetValueOrDefault() : (byte)RoomRefillDataStatus.NOT_VISITED) + helper_repository.colsep);
                    strbuild.Append("6" + helper_repository.colsep + (i.RRfDt_Reason != null ? (byte)i.RRfDt_Reason.GetValueOrDefault() : (byte)Reason.LAST_VISIT_TOO_OLD) + helper_repository.colsep);
                    strbuild.Append("7" + helper_repository.colsep + i.RRfDt_IsConfirmed + helper_repository.colsep);
                    strbuild.Append("8" + helper_repository.colsep + i.RRfDt_LastSale);

                    cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                    Lststrbuld.Add(strbuild.ToString());
                    Lsttcmddb.Add(cmddb);
                    Lstspname.Add("S5NTP.RoomRefillData_Ins");
                    strbuild = new StringBuilder();
                    cmddb = new MySqlCommand();
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- SvRmRflDt", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- SvRmRflDt" };
            }
            return cmrt;
        }

        /// <summary>
        /// GP - 05/18/2023 - Save Attendant Refill in bulk
        /// </summary>
        /// <param name="LstattendantRefills"></param>
        /// <returns>[Comretvalues] -  Gets successful or fail message when updated or inserted</returns>
        public Comretvalues SaveAttendantRefill(List<AttendantRefill> LstattendantRefills)
        {
            Comretvalues cmrt = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1;
            S5NTPDBMngt db1 = new(_appDflts);
            string[] arrstrbuld;
            string[] arrspname;
            MySqlCommand[] arrtcmddb;
            int intCount = 0;

            try
            {
                if (LstattendantRefills.Count > 0)
                {
                    dictionputassvar.Add("bgnt_AttdntRflId", (int)DataTypeId.BigInt);
                    dictionputassvar.Add("int_AttdntRfl_UserID", (int)DataTypeId.Int);
                    dictionputassvar.Add("int_AttdntRfl_RoomID", (int)DataTypeId.Int);
                    dictionputassvar.Add("int_AttdntRfl_BarId", (int)DataTypeId.Int);
                    dictionputassvar.Add("int_AttdntRfl_PrdId", (int)DataTypeId.Int);
                    dictionputassvar.Add("int_AttdntRfl_Qty", (int)DataTypeId.Int);
                    dictionputassvar.Add("int_AttdntRfl_PhoneId", (int)DataTypeId.Int);

                    arrstrbuld = new string[LstattendantRefills.Count];
                    arrspname = new string[LstattendantRefills.Count];
                    arrtcmddb = new MySqlCommand[LstattendantRefills.Count];

                    foreach (AttendantRefill attendantRefill in LstattendantRefills)
                    {
                        if (attendantRefill.AttdntRfl_UserID > 0 && attendantRefill.AttdntRfl_BarId > 0 && attendantRefill.AttdntRfl_RoomID > 0 && attendantRefill.AttdntRfl_PrdId > 0)
                        {
                            strbuild.Append("1" + helper_repository.colsep + attendantRefill.AttdntRflId + helper_repository.colsep);
                            strbuild.Append("2" + helper_repository.colsep + attendantRefill.AttdntRfl_UserID + helper_repository.colsep);
                            strbuild.Append("3" + helper_repository.colsep + attendantRefill.AttdntRfl_RoomID + helper_repository.colsep);
                            strbuild.Append("4" + helper_repository.colsep + attendantRefill.AttdntRfl_BarId + helper_repository.colsep);
                            strbuild.Append("5" + helper_repository.colsep + attendantRefill.AttdntRfl_PrdId + helper_repository.colsep);
                            strbuild.Append("6" + helper_repository.colsep + attendantRefill.AttdntRfl_Qty + helper_repository.colsep);
                            strbuild.Append("7" + helper_repository.colsep + attendantRefill.AttdntRfl_PhoneId);
                        }
                        else
                        {
                            cmrt.Comm_ErrorDesc = "-1|Some AttdntRfl_UserID or AttdntRfl_BarId or AttdntRfl_RoomID or AttdntRfl_PrdId values have not passed";
                            return cmrt;
                        }

                        cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                        arrstrbuld[intCount] = strbuild.ToString();
                        arrtcmddb[intCount] = cmddb;
                        arrspname[intCount] = "S5NTP.attendantrefill_save";

                        strbuild = new StringBuilder();
                        cmddb = new MySqlCommand();
                        intCount++;
                    }
                    dst1 = db1.DBTransact(arrspname, arrstrbuld, arrtcmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

                    if (dst1.Tables.Count > 0)
                    {
                        for (int i = 0; i < dst1.Tables.Count; i++)
                        {
                            if (dst1.Tables[i].Columns.Count > 1)
                            {
                                cmrt.Comm_ErrorDesc = cmrt.Comm_ErrorDesc + dst1.Tables[i].Rows[0][0].ToString() + "|" + dst1.Tables[i].Rows[0][1].ToString() + "|";
                            }
                        }
                    }
                    else
                        cmrt.Comm_ErrorDesc = "-1|Failed";
                }
                else
                {
                    cmrt.Comm_ErrorDesc = "-1|No Attendant Refills Selected";
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- SaveAttendantRefill", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- SaveAttendantRefill" };
            }
            return cmrt;
        }


        /// <summary>
        /// GP - 05/18/2023 - Get Attendant Refill based on roomid & userid or roomid or userid
        /// </summary>
        /// <param name="attendantRefill"></param>
        /// <returns>[List<AttendantRefill>] - Get A LstattendantRefill of all Attendant Refill info if data present else single object with ErrorDesc in list</returns>
        public List<AttendantRefill> GetAttendantRefill(AttendantRefill attendantRefill)
        {
            List<AttendantRefill> LstattendantRefill = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            try
            {
                dictionputassvar.Add("int_AttdntRfl_RoomID", (int)DataTypeId.Int);
                dictionputassvar.Add("int_AttdntRfl_UserID", (int)DataTypeId.Int);

                strbuild.Append("1" + helper_repository.colsep + attendantRefill.AttdntRfl_RoomID + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + attendantRefill.AttdntRfl_UserID);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.Get_attendantrefill", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {

                        LstattendantRefill = GetAttendantRefill(dst1);
                    }
                    else
                    {
                        LstattendantRefill = new List<AttendantRefill> { new AttendantRefill { ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() } };
                    }
                }
                else
                {
                    LstattendantRefill = new List<AttendantRefill> { new AttendantRefill { ErrorDesc = "-1|No data found" } };
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GetAttendantRefill", this.GetType().Name);
                LstattendantRefill = new List<AttendantRefill> { new AttendantRefill { ErrorDesc = helper_repository.strinternalerror + "-GetAttendantRefill" } };
            }
            return LstattendantRefill;
        }

        /// <summary>
        /// GP - 05/18/2023 - Gets the list of Attendant Refill from dataset 
        /// CHAI - 04/15/2026 - Changed AttdntRflId from INT to BIGINT
        /// </summary>
        /// <param name="dst1"></param>
        /// <returns>[List<AttendantRefill>] - Get A list of Attendant Refill from dataset</returns>
        private List<AttendantRefill> GetAttendantRefill(DataSet dst1)
        {
            List<AttendantRefill> LstattendantRefills = new();

            LstattendantRefills = (from r in dst1.Tables[0].AsEnumerable()
                                   select new AttendantRefill
                                   {
                                       AttdntRflId = helper_repository.CheckForDBNull(r["AttdntRflId"]) ? Convert.ToInt64(r["AttdntRflId"]) : 0,
                                       AttdntRfl_UserID = helper_repository.CheckForDBNull(r["AttdntRfl_UserID"]) ? Convert.ToInt32(r["AttdntRfl_UserID"]) : 0,
                                       AttdntRfl_RoomID = helper_repository.CheckForDBNull(r["AttdntRfl_RoomID"]) ? Convert.ToInt32(r["AttdntRfl_RoomID"]) : 0,
                                       AttdntRfl_RoomNumber = helper_repository.CheckForDBNull(r["Room_Number"]) ? Convert.ToString(r["Room_Number"]) : "",
                                       AttdntRfl_BarId = helper_repository.CheckForDBNull(r["AttdntRfl_BarId"]) ? Convert.ToInt32(r["AttdntRfl_BarId"]) : 0,
                                       AttdntRfl_Bar_BarId = helper_repository.CheckForDBNull(r["Bar_barId"]) ? Convert.ToString(r["Bar_barId"]) : "",
                                       AttdntRfl_PrdId = helper_repository.CheckForDBNull(r["AttdntRfl_PrdId"]) ? Convert.ToInt32(r["AttdntRfl_PrdId"]) : 0,
                                       AttdntRfl_Qty = helper_repository.CheckForDBNull(r["AttdntRfl_Qty"]) ? Convert.ToInt32(r["AttdntRfl_Qty"]) : 0,
                                       AttdntRfl_PhoneId = helper_repository.CheckForDBNull(r["AttdntRfl_PhoneId"]) ? Convert.ToInt32(r["AttdntRfl_PhoneId"]) : 0,
                                       ErrorDesc = "0|Success"
                                   }).ToList();
            return LstattendantRefills;
        }

        /// <summary>
        /// GP - 05/18/2023 - Save Attendant Refill Events in Bulk
        /// CHAI - 04/15/2026 - Changed AttdntREntId from INT to BIGINT
        /// </summary>
        /// <param name="LstattendantRefillsEvents"></param>
        /// <returns>[Comretvalues] -  Gets successful or fail message when updated or inserted</returns>
        public Comretvalues SaveAttendantRefillEvents(List<AttendantRefillEvents> LstattendantRefillsEvents)
        {
            Comretvalues cmrt = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1;
            S5NTPDBMngt db1 = new(_appDflts);
            int intCount = 0;
            MySqlCommand[] arrtcmddb;
            string[] arrspname;
            string[] arrstrbuld;
            int intlstcount = 0;
            try
            {
                if (LstattendantRefillsEvents.Count > 0)
                {
                    dictionputassvar.Add("bgnt_AttdntREntId", (int)DataTypeId.BigInt);
                    dictionputassvar.Add("int_AttdntREnt_RefillId", (int)DataTypeId.Int);
                    dictionputassvar.Add("int_AttdntREnt_UserID", (int)DataTypeId.Int);
                    dictionputassvar.Add("int_AttdntREnt_RoomID", (int)DataTypeId.Int);
                    dictionputassvar.Add("int_AttdntREnt_BarId", (int)DataTypeId.Int);
                    dictionputassvar.Add("var_AttdntREnt_RoomSts", (int)DataTypeId.VarChar);
                    dictionputassvar.Add("ty_AttdntREnt_Reason", (int)DataTypeId.TinyInt);
                    dictionputassvar.Add("dt_AttdntREnt_StrtTimeStamp", (int)DataTypeId.DateTime);
                    dictionputassvar.Add("dt_AttdntREnt_EndTimeStamp", (int)DataTypeId.DateTime);

                    intlstcount = LstattendantRefillsEvents.Count;

                    arrstrbuld = new string[intlstcount];
                    arrspname = new string[intlstcount];
                    arrtcmddb = new MySqlCommand[intlstcount];

                    foreach (AttendantRefillEvents attendantRefillEvents in LstattendantRefillsEvents)
                    {
                        if (attendantRefillEvents.AttdntREnt_RefillId > 0 && attendantRefillEvents.AttdntREnt_BarId > 0 && attendantRefillEvents.AttdntREnt_RoomID > 0)
                        {
                            strbuild.Append("1" + helper_repository.colsep + attendantRefillEvents.AttdntREntId + helper_repository.colsep);
                            strbuild.Append("2" + helper_repository.colsep + attendantRefillEvents.AttdntREnt_RefillId + helper_repository.colsep);
                            strbuild.Append("3" + helper_repository.colsep + attendantRefillEvents.AttdntREnt_UserID + helper_repository.colsep);
                            strbuild.Append("4" + helper_repository.colsep + attendantRefillEvents.AttdntREnt_RoomID + helper_repository.colsep);
                            strbuild.Append("5" + helper_repository.colsep + attendantRefillEvents.AttdntREnt_BarId + helper_repository.colsep);
                            strbuild.Append("6" + helper_repository.colsep + (attendantRefillEvents.AttdntREnt_RoomSts != null ? attendantRefillEvents.AttdntREnt_RoomSts.GetValueOrDefault().ToString() : RoomRefillDataStatus.NOT_VISITED.ToString()) + helper_repository.colsep);
                            strbuild.Append("7" + helper_repository.colsep + (attendantRefillEvents.AttdntREnt_Reason != null ? (byte)attendantRefillEvents.AttdntREnt_Reason.GetValueOrDefault() : (byte)Reason.BAR_NOT_RELEASED) + helper_repository.colsep);
                            strbuild.Append("8" + helper_repository.colsep + (String.IsNullOrEmpty(attendantRefillEvents.AttdntREnt_StrtTimeStamp.ToString()) ? helper_repository.datetimedefault() : attendantRefillEvents.AttdntREnt_StrtTimeStamp) + helper_repository.colsep);
                            strbuild.Append("9" + helper_repository.colsep + helper_repository.datetimedefault());
                        }
                        else
                        {
                            cmrt.Comm_ErrorDesc = "-1|Some AttdntRfl_UserID or AttdntRfl_BarId or AttdntRfl_RoomID values have not passed";
                            return cmrt;
                        }

                        cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                        arrstrbuld[intCount] = strbuild.ToString();
                        arrtcmddb[intCount] = cmddb;
                        arrspname[intCount] = "S5NTP.attendantrefillevents_save";

                        strbuild = new StringBuilder();
                        cmddb = new MySqlCommand();
                        intCount++;
                    }
                    dst1 = db1.DBTransact(arrspname, arrstrbuld, arrtcmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

                    if (dst1.Tables.Count > 0)
                    {
                        for (int i = 0; i < dst1.Tables.Count; i++)
                        {
                            if (dst1.Tables[i].Columns.Count > 1)
                            {
                                cmrt.Comm_ErrorDesc = cmrt.Comm_ErrorDesc + dst1.Tables[i].Rows[0][0].ToString() + "|" + dst1.Tables[i].Rows[0][1].ToString() + "|";
                            }
                        }
                    }
                    else
                        cmrt.Comm_ErrorDesc = "-1|Failed";
                }
                else
                {
                    cmrt.Comm_ErrorDesc = "-1|No Attendant Refills Events Selected";
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- SaveAttendantRefillEvents", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- SaveAttendantRefillEvents" };
            }
            return cmrt;
        }
        /// <summary>
        /// RD - 05/18/2023 - Insert Attendant Refill Events in a batch
        /// CHAI - 04/15/2026 - Changed AttdntREntId from INT to BIGINT
        /// </summary>
        /// <param name="LstattendantRefillsEvents"></param>
        /// <returns>[Comretvalues] -  Gets successful or fail message when updated or inserted</returns>
        public Comretvalues SaveAttendantRefillEvents(List<AttendantRefillEvents> LstattendantRefillsEvents, ref List<MySqlCommand> Lsttcmddb, ref List<string> Lstspname, ref List<string> Lststrbuld)
        {
            Comretvalues cmrt = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1;
            S5NTPDBMngt db1 = new(_appDflts);
            try
            {
                if (LstattendantRefillsEvents.Count > 0)
                {
                    dictionputassvar.Add("bgnt_AttdntREntId", (int)DataTypeId.BigInt);
                    dictionputassvar.Add("int_AttdntREnt_RefillId", (int)DataTypeId.Int);
                    dictionputassvar.Add("int_AttdntREnt_UserID", (int)DataTypeId.Int);
                    dictionputassvar.Add("int_AttdntREnt_RoomID", (int)DataTypeId.Int);
                    dictionputassvar.Add("int_AttdntREnt_BarId", (int)DataTypeId.Int);
                    dictionputassvar.Add("var_AttdntREnt_RoomSts", (int)DataTypeId.VarChar);
                    dictionputassvar.Add("ty_AttdntREnt_Reason", (int)DataTypeId.TinyInt);
                    dictionputassvar.Add("dt_AttdntREnt_StrtTimeStamp", (int)DataTypeId.DateTime);
                    dictionputassvar.Add("dt_AttdntREnt_EndTimeStamp", (int)DataTypeId.DateTime);

                    foreach (AttendantRefillEvents attendantRefillEvents in LstattendantRefillsEvents)
                    {

                        strbuild.Append("1" + helper_repository.colsep + attendantRefillEvents.AttdntREntId + helper_repository.colsep);
                        strbuild.Append("2" + helper_repository.colsep + attendantRefillEvents.AttdntREnt_RefillId + helper_repository.colsep);
                        strbuild.Append("3" + helper_repository.colsep + attendantRefillEvents.AttdntREnt_UserID + helper_repository.colsep);
                        strbuild.Append("4" + helper_repository.colsep + attendantRefillEvents.AttdntREnt_RoomID + helper_repository.colsep);
                        strbuild.Append("5" + helper_repository.colsep + attendantRefillEvents.AttdntREnt_BarId + helper_repository.colsep);
                        strbuild.Append("6" + helper_repository.colsep + (attendantRefillEvents.AttdntREnt_RoomSts != null ? attendantRefillEvents.AttdntREnt_RoomSts.GetValueOrDefault().ToString() : RoomRefillDataStatus.NOT_VISITED.ToString()) + helper_repository.colsep);
                        strbuild.Append("7" + helper_repository.colsep + (attendantRefillEvents.AttdntREnt_Reason != null ? (byte)attendantRefillEvents.AttdntREnt_Reason.GetValueOrDefault() : (byte)Reason.BAR_NOT_RELEASED) + helper_repository.colsep);
                        strbuild.Append("8" + helper_repository.colsep + (String.IsNullOrEmpty(attendantRefillEvents.AttdntREnt_StrtTimeStamp.ToString()) ? helper_repository.datetimedefault() : attendantRefillEvents.AttdntREnt_StrtTimeStamp) + helper_repository.colsep);
                        strbuild.Append("9" + helper_repository.colsep + helper_repository.datetimedefault());

                        cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                        Lststrbuld.Add(strbuild.ToString());
                        Lsttcmddb.Add(cmddb);
                        Lstspname.Add("S5NTP.Attendantrefillevents_Ins");
                        strbuild = new StringBuilder();
                        cmddb = new MySqlCommand();

                    }
                }
                else
                {
                    cmrt.Comm_ErrorDesc = "-1|No Attendant Refills Events Selected";
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- SaveAttendantRefillEvents", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- SaveAttendantRefillEvents" };
            }
            return cmrt;
        }


        /// <summary>
        ///  GP - 05/18/2023 - Get Attendant Refill Events based on roomid & userid or roomid or userid
        /// </summary>
        /// <param name="attendantRefillEvents"></param>
        /// <returns>[List<AttendantRefillEvents>] - Get A LstattendantRefillEvents of all Attendant Refill Events info if data present else single object with ErrorDesc in list</returns>
        public List<AttendantRefillEvents> GetAttendantRefillEvents(AttendantRefillEvents attendantRefillEvents)
        {
            List<AttendantRefillEvents> LstattendantRefillEvents = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            try
            {
                dictionputassvar.Add("int_AttdntREnt_RoomID", (int)DataTypeId.Int);
                dictionputassvar.Add("int_AttdntREnt_RefillId", (int)DataTypeId.Int);

                strbuild.Append("1" + helper_repository.colsep + attendantRefillEvents.AttdntREnt_RoomID + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + attendantRefillEvents.AttdntREnt_RefillId);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.Get_attendantrefillevents", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
                if (dst1.Tables.Count > 0)
                {
                    if (dst1.Tables[0].Rows.Count > 0)
                    {
                        if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                        {

                            LstattendantRefillEvents = GetAttendantRefillEvents(dst1);
                        }
                        else
                        {
                            LstattendantRefillEvents = new List<AttendantRefillEvents> { new AttendantRefillEvents { ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() } };
                        }
                    }
                    else
                    {
                        LstattendantRefillEvents = new List<AttendantRefillEvents> { new AttendantRefillEvents { ErrorDesc = "-1|No data found" } };
                    }
                }
                else
                {
                    LstattendantRefillEvents = new List<AttendantRefillEvents> { new AttendantRefillEvents { ErrorDesc = "-1|No data found" } };
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GetAttendantRefill", this.GetType().Name);
                LstattendantRefillEvents = new List<AttendantRefillEvents> { new AttendantRefillEvents { ErrorDesc = helper_repository.strinternalerror + "-GetAttendantRefill" } };
            }
            return LstattendantRefillEvents;
        }

        /// <summary>
        /// GP - 05/18/2023 - Gets the list of Attendant Refill Events from dataset 
        /// CHAI - 04/15/2026 - Changed AttdntREntId from INT to BIGINT
        /// </summary>
        /// <param name="dst1"></param>
        /// <returns>[List<AttendantRefillEvents>] - Get A list of Attendant Refill Events from dataset</returns>
        private List<AttendantRefillEvents> GetAttendantRefillEvents(DataSet dst1)
        {
            List<AttendantRefillEvents> LstattendantRefillsEvents = new();


            LstattendantRefillsEvents = (from r in dst1.Tables[0].AsEnumerable()
                                         select new AttendantRefillEvents
                                         {
                                             AttdntREntId = helper_repository.CheckForDBNull(r["AttdntREntId"]) ? Convert.ToInt64(r["AttdntREntId"]) : 0,
                                             AttdntREnt_RefillId = helper_repository.CheckForDBNull(r["AttdntREnt_RefillId"]) ? Convert.ToInt32(r["AttdntREnt_RefillId"]) : 0,
                                             AttdntREnt_UserID = helper_repository.CheckForDBNull(r["AttdntREnt_UserID"]) ? Convert.ToInt32(r["AttdntREnt_UserID"]) : 0,
                                             AttdntREnt_RoomID = helper_repository.CheckForDBNull(r["AttdntREnt_RoomID"]) ? Convert.ToInt32(r["AttdntREnt_RoomID"]) : 0,
                                             AttdntREnt_RoomNumber = helper_repository.CheckForDBNull(r["Room_Number"]) ? Convert.ToString(r["Room_Number"]) : "",
                                             AttdntREnt_BarId = helper_repository.CheckForDBNull(r["AttdntREnt_BarId"]) ? Convert.ToInt32(r["AttdntREnt_BarId"]) : 0,
                                             AttdntREnt_Bar_BarId = helper_repository.CheckForDBNull(r["Bar_barId"]) ? Convert.ToString(r["Bar_barId"]) : "",
                                             //AttdntREnt_RoomSts = helper_repository.CheckForDBNull(r["AttdntREnt_RoomSts"]) ? Convert.ToString(r["AttdntREnt_RoomSts"]) : "",
                                             AttdntREnt_RoomSts = helper_repository.CheckForDBNull(r["AttdntREnt_RoomSts"]) ? (Enum.IsDefined(typeof(RoomRefillDataStatus), Convert.ToString(r["AttdntREnt_RoomSts"])) ? (RoomRefillDataStatus)Enum.Parse(typeof(RoomRefillDataStatus), Convert.ToString(r["AttdntREnt_RoomSts"])) : null) : null,
                                             AttdntREnt_Reason = helper_repository.CheckForDBNull(r["AttdntREnt_Reason"]) ? ((Convert.ToInt32(r["AttdntREnt_Reason"]) > 0) ? (Reason)Convert.ToInt32(r["AttdntREnt_Reason"]) : null) : null,
                                             AttdntREnt_Reason_str = helper_repository.CheckForDBNull(r["AttdntREnt_Reason"]) ? ((Convert.ToInt32(r["AttdntREnt_Reason"]) > 0) ? Convert.ToString((Reason)Convert.ToInt32(r["AttdntREnt_Reason"])) : null) : null,
                                             AttdntREnt_StrtTimeStamp = helper_repository.CheckForDBNull(r["AttdntREnt_StrtTimeStamp"]) ? Convert.ToDateTime(r["AttdntREnt_StrtTimeStamp"]) : helper_repository.datetimedefault(),
                                             AttdntREnt_EndTimeStamp = helper_repository.CheckForDBNull(r["AttdntREnt_EndTimeStamp"]) ? Convert.ToDateTime(r["AttdntREnt_EndTimeStamp"]) : helper_repository.datetimedefault(),
                                             ErrorDesc = "0|Success"
                                         }).ToList();


            return LstattendantRefillsEvents;
        }

        /// <summary>
        /// GP - 29/5/2023 - Gets data from roomrefilldata table using RefillId
        /// KRTK - 20/04/2023 - Gets data from roomrefilldata table using Barid (primary key) and RoomID
        /// Can be used to fetch all records if both Barid and RoomID passed as 0
        /// CHAI - 04/15/2026 - Changed RefillId from INT to BIGINT
        /// </summary>
        /// <param name="rrd"></param>
        /// <returns>
        /// [List<RoomRefillData>] - List of RoomRefillData objects
        /// </returns>
        public List<RoomRefillData> GetRoomRefillData(RoomRefillData rrd)
        {
            List<RoomRefillData> LstRrd = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            try
            {
                dictionputassvar.Add("int_BarID", (int)DataTypeId.Int);
                dictionputassvar.Add("int_RoomID", (int)DataTypeId.Int);
                dictionputassvar.Add("bgnt_RefillId", (int)DataTypeId.BigInt);

                strbuild.Append("1" + helper_repository.colsep + rrd.Barid + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + rrd.RoomId + helper_repository.colsep);
                strbuild.Append("3" + helper_repository.colsep + rrd.RefillId);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.GetRoomRefillData", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {

                        LstRrd = GetRmRflDt(dst1);
                    }
                    else
                    {
                        LstRrd = new List<RoomRefillData> { new RoomRefillData { ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() } };
                    }
                }
                else
                {
                    LstRrd = new List<RoomRefillData> { new RoomRefillData { Barid = rrd.Barid, RoomId = rrd.RoomId, ErrorDesc = "-1|No data found" } };
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GetRoomRefillData", this.GetType().Name);
                LstRrd = new List<RoomRefillData> { new RoomRefillData { ErrorDesc = helper_repository.strinternalerror + "- GetRoomRefillData" } };
            }
            return LstRrd;
        }

        /// <summary>
        /// GP - 29/5/2023 - Gets data from roomrefilldata table from dataset 
        /// SMR - 01/17/2024 - MS -149 - aded refiller id from 
        /// CHAI - 04/15/2026 - Changed RRfDt_Id from INT to BIGINT
        /// </summary>
        /// <param name="dst1"></param>
        /// <returns>[List<RoomRefillData>] - Get A list of RoomRefillData from dataset</returns>
        private List<RoomRefillData> GetRmRflDt(DataSet dst1)
        {
            List<RoomRefillData> LstRrd = new();
            DataTable dt = dst1.Tables[0];
            LstRrd = (from r in dt.AsEnumerable()
                      select new RoomRefillData
                      {
                          RRfDt_Id = helper_repository.CheckForDBNull(r["RRfDt_Id"]) ? Convert.ToInt64(r["RRfDt_Id"]) : 0,
                          RefillId = helper_repository.CheckForDBNull(r["RRfDt_RefillId"]) ? Convert.ToInt32(r["RRfDt_RefillId"]) : 0,
                          RoomId = helper_repository.CheckForDBNull(r["RRfDt_RoomId"]) ? Convert.ToInt32(r["RRfDt_RoomId"]) : 0,
                          Room_Number = helper_repository.CheckForDBNull(r["Room_Number"]) ? Convert.ToString(r["Room_Number"]) : "",
                          Barid = helper_repository.CheckForDBNull(r["RRfDt_BarId"]) ? Convert.ToInt32(r["RRfDt_BarId"]) : 0,
                          Bar_BarId = helper_repository.CheckForDBNull(r["Bar_barId"]) ? Convert.ToString(r["Bar_barId"]) : "",
                          RRfDt_Status = helper_repository.CheckForDBNull(r["RRfDt_Status"]) ? ((Convert.ToString(r["RRfDt_Status"]) != "") ? (RoomRefillDataStatus)Enum.Parse(typeof(RoomRefillDataStatus), (Convert.ToString(r["RRfDt_Status"]))) : null) : null,
                          RRfDt_Status_str = helper_repository.CheckForDBNull(r["RRfDt_Status"]) ? ((Convert.ToString(r["RRfDt_Status"]) != "")
                                     ?
                                      (Convert.ToString(r["RRfDt_Status"]))
                                    :
                                      "")
                                    :
                                      "",
                          RRfDt_Reason = helper_repository.CheckForDBNull(r["RRfDt_Reason"]) ? ((Convert.ToInt32(r["RRfDt_Reason"]) > 0) ? (Reason)Convert.ToInt32(r["RRfDt_Reason"]) : null) : null,
                          RRfDt_Reason_str = helper_repository.CheckForDBNull(r["RRfDt_Reason"]) ? ((Convert.ToInt32(r["RRfDt_Reason"]) > 0)
                                     ?
                                      Enum.GetName(typeof(Reason), (Convert.ToInt32(r["RRfDt_Reason"])))
                                    :
                                      "")
                                    :
                                      "",
                          RRfDt_IsConfirmed = helper_repository.CheckForDBNull(r["RRfDt_IsConfirmed"]) ? Convert.ToByte(r["RRfDt_IsConfirmed"]) : (byte)0,
                          RRfDt_LastSale = helper_repository.CheckForDBNull(r["RRfDt_LastSale"]) ? Convert.ToInt32(r["RRfDt_LastSale"]) : 0,
                          ErrorDesc = "0|Success"
                      }).ToList();
            return LstRrd;
        }

        /*
        public void GetAllRmsWithBrToCrtRfl()
        {
            RoomsOps rmOps = new(_appDflts);
            BarOps barOps = new(_appDflts);
            List<RoomComModel> lstRoomSmry = new();
            Room_new rmObj = new();
            List<Room_new> lstAllRms = new();
            try
            {
                lstRoomSmry = rmOps.GetAllRoomInfo_new();
                if (!lstRoomSmry.First().ErrorDesc.Contains("-1"))
                {
                    foreach (RoomComModel rcm in lstRoomSmry)
                    {
                        rmObj = new();
                        rmObj = rmOps.GetIndividualRoomDtls_new(new Room_new { RoomId = rcm.RoomId });
                        lstAllRms.Add(rmObj);
                    }
                }

                if (lstAllRms.Count > 0)
                {
                    foreach (Room_new rm in lstAllRms)
                    {
                        List<Bar> lstBar = rm.LstBarInfo;
                        if (lstBar.Count > 0)
                        {
                            foreach (Bar br in lstBar)
                            {
                                Reason reason = GetRefillReason(br);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {

            }
        }
        */

        /**
           * MOS10 refill priority is (High to Least): {OLD}
           * REQUIRED             After IR - if skip refill is selected 
           * LAST_VISIT_TOO_OLD	  Maximum Time between Bar Refills(hours) 
           *                      -- for each bar - check last refill end time and compare with aobve time(Global Option)
           * DOOR_OPENED          Events From Bar -- bar open too long - compare in mins
           * REPLACEMENT          Events From Bar
           * MISSING_PRODUCT      Room is noted to have missing products and has already been refilled earlier in that day.
           * 
           * MISCONFIGURED        Any IR command fail
           * COMMS_FAILED         comm test / (Polling???) / (HellMesg ??)
           * MENU_CHANGE          Server / HHU??
           * @return				Reason for refill based on priority list above.
           */

        /**
           * MOS10 refill priority is (High to Least): {NEW}
           * REQUIRED             After IR - if skip refill is selected 
           * MISSING_PRODUCT      Room is noted to have missing products and has already been refilled earlier in that day.
           * COMMS_FAILED         comm test / (Polling???) / (HellMesg ??)
           * MISCONFIGURED        Any IR command fail
           * REPLACEMENT          Events From Bar
           * MENU_CHANGE          Server / HHU??
           * GL_IN_USE
           * DOOR_OPENED          Events From Bar -- bar open too long - compare in mins  
           * LAST_VISIT_TOO_OLD	  Maximum Time between Bar Refills(hours) 
           *                      -- for each bar - check last refill end time and compare with aobve time(Global Option)
           * BAR_NOT_RELEASED     Bars are Tested but not released , (Does it involved Suspended as well??)
           * 
           * @return				Reason for refill based on priority list above.
           */

        /// <summary>
        /// GP - 5/23/2023 -  Gets priority reason for a bar input
        /// SMR - 8/29/2023 - Reason Priority list modified
        /// </summary>
        /// <param name="pBar"></param>
        /// <returns>[Reason] -  Gets priority reason for a bar </returns>

        public Reason GetRefillReason(Bar pBar)
        {
            Reason reason = Reason.NO_REASON;
            ConfigurationOps cnfgOps = new(_appDflts);
            InventoryOps invOps = new(_appDflts);
            bool missingPrd = false, replcmnt = false, glInUse = false;
            try
            {
                HotelModel hotel = cnfgOps.GetHotelData();

                List<RoomBarInventoryLocation> lstAllInvLoc = invOps.GetRoomBarInventoryLocByBarId(pBar.Bar_barId);
                if (lstAllInvLoc.Count > 0 && !lstAllInvLoc.First().ErrorDesc.Contains("-1"))
                {
                    foreach (RoomBarInventoryLocation invLoc in lstAllInvLoc)
                    {
                        LocationState currState = (LocationState)invLoc.RmBrInvLc_RmLocSte;
                        switch (currState)
                        {
                            //OCCLUDED sesors should come up as MISSING_PRODUCT if the includeReplacements is on/off
                            case LocationState.SOLD:
                            case LocationState.EMPTY:
                            case LocationState.OCCLUDED:
                                missingPrd = true;
                                break;
                            case LocationState.REPLACED: // Check if replacement (occlusion) has occurred.
                                bool includeReplacements = hotel.GlbOpn_IncldeRplcmntInReflLst > 0 ? true : false;
                                if (includeReplacements)
                                {
                                    replcmnt = true;
                                } // if InculdeReplacements in refill is disabled but occlusions exist, we do not add the bar for occulusion/"REPLACEMENT" refill.
                                break;
                            case LocationState.GUEST_LOCATION_IN_USE:
                                glInUse = true;
                                break;
                        }
                    }
                }

                #region REQUIRED
                if (pBar.Bar_refillReason == Reason.REQUIRED)
                {
                    return Reason.REQUIRED;
                }
                #endregion

                #region MISSING_PRODUCT
                if (missingPrd)
                    return Reason.MISSING_PRODUCT;
                #endregion

                #region COMMS_FAILED
                if (pBar.Bar_problems != null)
                {
                    if (pBar.Bar_problems.FindIndex(f => f.BarPrblm_Reason == Problem.COMM_FAILED) == -1)
                        return Reason.COMMS_FAILED;
                }
                #endregion

                #region MISCONFIGURED
                if (pBar.Bar_problems != null)
                {
                    if (pBar.Bar_problems.FindIndex(f => f.BarPrblm_Reason == Problem.MISCONFIGURED) != -1)
                        return Reason.MISCONFIGURED;
                }
                #endregion

                #region REPLACEMENT
                if (replcmnt)
                    return Reason.REPLACEMENT;
                #endregion

                #region MENU_CHANGE
                if (pBar.Bar_RmMenu_PrfmMenuChng == 2 && pBar.Bar_DesiredMenuID > 0)
                    return Reason.MENU_CHANGE;
                #endregion

                #region GL_IN_USE
                if (glInUse)
                    return Reason.GL_IN_US;
                #endregion;

                #region DOOR_OPENED
                if (pBar.Bar_problems != null)
                {
                    if (pBar.Bar_problems.FindIndex(f => f.BarPrblm_Reason == Problem.MISCONFIGURED) != -1)
                    {
                        if (hotel.GlbOpn_IncldeMsConfgInReprts == 0)
                        {
                            return Reason.DOOR_OPENED;
                        }
                        else
                        {
                            return Reason.MISCONFIGURED;
                        }
                    }
                }
                #endregion

                #region LAST_VISIT_TOO_OLD
                if (pBar.Bar_refillReason == Reason.LAST_VISIT_TOO_OLD)
                {
                    return Reason.LAST_VISIT_TOO_OLD;
                }
                /*else if (pBar.Bar_refillReason == Reason.REQUIRED)
                {
                    return Reason.LAST_VISIT_TOO_OLD;
                }*/
                else if (DateTime.Now - pBar.Bar_lastRefilled > TimeSpan.FromHours(hotel.GlbOpn_MxmumTmBtwnRfl)) //else if (pBar.Bar_myLastExternalEventTimeStamp == 0 || ((System.DateTime.UtcNow - Jan1st1970).TotalMilliseconds - pBar.Bar_myLastExternalEventTimeStamp) > (60L * 60L * 1000L * hotel.GlbOpn_MxmumTmBtwnRfl)) //
                {
                    return Reason.LAST_VISIT_TOO_OLD;
                }
                #endregion

                #region BAR_NOT_RELEASED
                if (pBar.Bar_stageState != Stage.RELEASED)
                {
                    return Reason.BAR_NOT_RELEASED;
                }
                #endregion

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - GetRefillReason", ex.GetType().FullName);
            }
            return reason;
        }

        /// <summary>
        /// SMR - 01/09/2023 - separate method to get refill reason during schedule refill
        /// during runtime, earlier Db was hit to fetch inventory info for each bar 
        /// to reduce number of DB calls, now inventory data for each bar is fetched during main DB call only and that is passed to this method as input parameter
        /// SMR -- 11/21/2023 -- No Longer in use
        /// </summary>
        /// <param name="pBar"></param>
        /// <param name="pInventryLst"></param>
        /// <returns></returns>
        public Reason GetRefillReason(Bar pBar, Dictionary<string, List<RoomBarInventoryLocation>> pInventryLst)
        {
            Reason reason = Reason.NO_REASON;
            ConfigurationOps cnfgOps = new(_appDflts);
            InventoryOps invOps = new(_appDflts);
            bool missingPrd = false, replcmnt = false, glInUse = false;
            List<RoomBarInventoryLocation> lstAllInvLoc = new();
            try
            {
                HotelModel hotel = cnfgOps.GetHotelData();

                if (pInventryLst.Count > 0)
                {
                    if (pInventryLst.ContainsKey(pBar.Bar_barId))
                    {
                        lstAllInvLoc = pInventryLst[pBar.Bar_barId];
                        if (lstAllInvLoc.Count > 0 && !lstAllInvLoc.First().ErrorDesc.Contains("-1"))
                        {
                            foreach (RoomBarInventoryLocation invLoc in lstAllInvLoc)
                            {
                                LocationState currState = (LocationState)invLoc.RmBrInvLc_RmLocSte;
                                switch (currState)
                                {
                                    //OCCLUDED sesors should come up as MISSING_PRODUCT if the includeReplacements is on/off
                                    case LocationState.SOLD:
                                    case LocationState.EMPTY:
                                    case LocationState.OCCLUDED:
                                        missingPrd = true;
                                        break;
                                    case LocationState.REPLACED: // Check if replacement (occlusion) has occurred.
                                        bool includeReplacements = hotel.GlbOpn_IncldeRplcmntInReflLst > 0 ? true : false;
                                        if (includeReplacements)
                                        {
                                            replcmnt = true;
                                        } // if InculdeReplacements in refill is disabled but occlusions exist, we do not add the bar for occulusion/"REPLACEMENT" refill.
                                        break;
                                    case LocationState.GUEST_LOCATION_IN_USE:
                                        glInUse = true;
                                        break;
                                }

                                if (missingPrd || replcmnt || glInUse)
                                    break;
                            }
                        }
                    }
                }


                #region REQUIRED
                if (pBar.Bar_refillReason == Reason.REQUIRED)
                {
                    return Reason.REQUIRED;
                }
                #endregion

                #region MISSING_PRODUCT
                if (missingPrd)
                    return Reason.MISSING_PRODUCT;
                #endregion

                #region COMMS_FAILED
                if (pBar.Bar_problems != null)
                {
                    if (pBar.Bar_problems.FindIndex(f => f.BarPrblm_Reason == Problem.COMM_FAILED) != -1)
                        return Reason.COMMS_FAILED;
                }
                #endregion

                #region MISCONFIGURED
                if (pBar.Bar_problems != null)
                {
                    if (pBar.Bar_problems.FindIndex(f => f.BarPrblm_Reason == Problem.MISCONFIGURED) != -1)
                        return Reason.MISCONFIGURED;
                }
                #endregion

                #region REPLACEMENT
                if (replcmnt)
                    return Reason.REPLACEMENT;
                #endregion

                #region MENU_CHANGE
                if (pBar.Bar_RmMenu_PrfmMenuChng == 2 && pBar.Bar_DesiredMenuID > 0)
                    return Reason.MENU_CHANGE;
                #endregion

                #region GL_IN_USE
                if (glInUse)
                    return Reason.GL_IN_US;
                #endregion;

                #region DOOR_OPENED
                if (pBar.Bar_problems != null)
                {
                    if (pBar.Bar_problems.FindIndex(f => f.BarPrblm_Reason == Problem.MISCONFIGURED) != -1)
                    {
                        if (hotel.GlbOpn_IncldeMsConfgInReprts == 0)
                        {
                            return Reason.DOOR_OPENED;
                        }
                        else
                        {
                            return Reason.MISCONFIGURED;
                        }
                    }
                }
                #endregion

                #region LAST_VISIT_TOO_OLD
                if (pBar.Bar_refillReason == Reason.LAST_VISIT_TOO_OLD)
                {
                    return Reason.LAST_VISIT_TOO_OLD;
                }
                /*else if (pBar.Bar_refillReason == Reason.REQUIRED)
                {
                    return Reason.LAST_VISIT_TOO_OLD;
                }*/
                else if (DateTime.Now - pBar.Bar_lastRefilled > TimeSpan.FromHours(hotel.GlbOpn_MxmumTmBtwnRfl)) //else if (pBar.Bar_myLastExternalEventTimeStamp == 0 || ((System.DateTime.UtcNow - Jan1st1970).TotalMilliseconds - pBar.Bar_myLastExternalEventTimeStamp) > (60L * 60L * 1000L * hotel.GlbOpn_MxmumTmBtwnRfl)) //
                {
                    return Reason.LAST_VISIT_TOO_OLD;
                }
                #endregion

                #region BAR_NOT_RELEASED
                if (pBar.Bar_stageState != Stage.RELEASED)
                {
                    return Reason.BAR_NOT_RELEASED;
                }
                #endregion

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - GetRefillReason", ex.GetType().FullName);
            }
            return reason;
        }


        /// <summary>
        /// GP - 5/23/2023 - Get Roomset, room, bar info with reason and empty places prd info of each room
        /// </summary>
        /// <returns>[List<RoomSetReason>] -Get A LstRoomSetReason of all RoomSetReason info if data present else single object with ErrorDesc in list</returns>
        public List<RoomSetReason> GetRoomSetRoomBar()
        {

            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            BarOps barOps = new(_appDflts);
            List<RoomSetReason> LstRoomSetReason = new();
            try
            {
                //helper_repository.WriteToFile($"SP Started {DateTime.Now} ", @"C:\ELog\HHU.txt", "500");
                dst1 = db1.DBTransact("S5NTP.GetAllRmStRmsFrRfl", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        //helper_repository.WriteToFile($"Process start {DateTime.Now} ", @"C:\ELog\HHU.txt", "500");
                        LstRoomSetReason = GetRoomSetRoomBar(dst1);
                        //helper_repository.WriteToFile($"Process end {DateTime.Now} ", @"C:\ELog\HHU.txt", "500");
                        LstRoomSetReason = LstRoomSetReason
                                    .OrderBy(r => r.RoomSet_Name.StartsWith("All Rooms") ? 0 : 1) // Prioritize "ALL rooms Roomset"
                                    .ThenBy(r =>
                                    {
                                        // For entries not starting with "ALL rooms Roomset", sort by numeric value
                                        if (int.TryParse(new string(r.RoomSet_Name.TakeWhile(char.IsDigit).ToArray()), out int num))
                                        {
                                            return num;
                                        }
                                        return int.MaxValue; // Non-numeric entries should be sorted at the end
                                    })
                                    .ThenBy(r => r.RoomSet_Name) // Finally, sort alphabetically
                                    .ToList();
                        //LstRoomSetReason = LstRoomSetReason.OrderBy
                    }
                    else
                    {
                        LstRoomSetReason = new List<RoomSetReason> { new RoomSetReason { ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() } };
                    }
                }
                else
                {
                    LstRoomSetReason = new List<RoomSetReason> { new RoomSetReason { ErrorDesc = "-1|No data found" } };
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GetRoomSetRoomBar", this.GetType().Name);
                LstRoomSetReason = new List<RoomSetReason> { new RoomSetReason { ErrorDesc = helper_repository.strinternalerror + "- GetRoomSetRoomBar" } };
            }
            return LstRoomSetReason;
        }


        /// <summary>
        /// GP - 5/23/2023 -  Get Roomset, room, bar info with reason and empty places prd info of each room from dataset
        /// </summary>
        /// <param name="dst1"></param>
        /// <returns>[List<RoomSetReason>] - Get Roomset, room, bar info with reason and empty places prd info of each room from dataset </returns>
        private List<RoomSetReason> GetRoomSetRoomBar_org(DataSet dst1)
        {
            List<RoomSetReason> LstRoomSetReason = new();

            DataTable dt = dst1.Tables[0].AsEnumerable()
                                    .GroupBy(r => new { RoomSetID = r["RoomSetID"] })
                                    .Select(g => g.OrderBy(r => r["RoomSet_Name"]).First())
                                    .OrderBy(r => (helper_repository.CheckForDBNull(r["RoomSetID"]) ? Convert.ToInt32(r["RoomSetID"]) : 0))
                                     .CopyToDataTable();

            LstRoomSetReason = (from r in dt.AsEnumerable()
                                select new RoomSetReason
                                {
                                    RoomSetID = helper_repository.CheckForDBNull(r["RoomSetID"]) ? Convert.ToInt32(r["RoomSetID"]) : 0,
                                    RoomSet_Name = helper_repository.CheckForDBNull(r["RoomSet_Name"]) ? Convert.ToString(r["RoomSet_Name"]) : "All Rooms",
                                    LstRoomSetReason_Room = GetRoomsBars(dst1, helper_repository.CheckForDBNull(r["RoomSetID"]) ? Convert.ToInt32(r["RoomSetID"]) : 0),
                                    ErrorDesc = "0|Success"
                                }).ToList();

            if (!dt.AsEnumerable().Any(myRow => (helper_repository.CheckForDBNull(myRow["RoomSetID"]) ? Convert.ToInt32(myRow["RoomSetID"]) : 0) == 0))
            {
                RoomSetReason roomSetReason = new()
                {
                    RoomSetID = 0,
                    RoomSet_Name = "All Rooms",
                    LstRoomSetReason_Room = new(),
                    ErrorDesc = "0|Success"
                };
                LstRoomSetReason.Add(roomSetReason);

            }
            return LstRoomSetReason.OrderBy(x => x.RoomSetID).ToList();
        }

        /// <summary>
        /// SMR - 11/27/2025 -- Optimised the process of data for faster execution
        /// </summary>
        /// <param name="dst1"></param>
        /// <returns></returns>
        private List<RoomSetReason> GetRoomSetRoomBar(DataSet dst1)
        {
            var table = dst1.Tables[0];
            var groupedRows = table.AsEnumerable()
                .GroupBy(r => helper_repository.CheckForDBNull(r["RoomSetID"]) ? Convert.ToInt32(r["RoomSetID"]) : 0)
                .Select(g => g.OrderBy(r => r["RoomSet_Name"]).First())
                .OrderBy(r => helper_repository.CheckForDBNull(r["RoomSetID"]) ? Convert.ToInt32(r["RoomSetID"]) : 0)
                .ToList();

            var cacheRoomsBars = new Dictionary<int, List<RoomSetReason_Room>>();

            var result = new List<RoomSetReason>();
            foreach (var row in groupedRows)
            {
                int roomSetId = helper_repository.CheckForDBNull(row["RoomSetID"]) ? Convert.ToInt32(row["RoomSetID"]) : 0;
                string roomSetName = helper_repository.CheckForDBNull(row["RoomSet_Name"]) ? Convert.ToString(row["RoomSet_Name"]) : "All Rooms";

                if (!cacheRoomsBars.ContainsKey(roomSetId))
                    cacheRoomsBars[roomSetId] = GetRoomsBars(dst1, roomSetId);

                result.Add(new RoomSetReason
                {
                    RoomSetID = roomSetId,
                    RoomSet_Name = roomSetName,
                    LstRoomSetReason_Room = cacheRoomsBars[roomSetId],
                    ErrorDesc = "0|Success"
                });
            }

            // Add "All Rooms" if not present
            if (!result.Any(x => x.RoomSetID == 0))
            {
                result.Add(new RoomSetReason
                {
                    RoomSetID = 0,
                    RoomSet_Name = "All Rooms",
                    LstRoomSetReason_Room = new(),
                    ErrorDesc = "0|Success"
                });
            }

            return result.OrderBy(x => x.RoomSetID).ToList();
        }



        /// <summary>
        /// GP - 5/23/2023 -  Get room, bar info with reason and empty places prd info of each room from dataset and roomsetid
        /// </summary>
        /// <param name="dst1"></param>
        /// <param name="RoomSetID"></param>
        /// <returns>[List<RoomSetReason_Room>] - Get room, bar info with reason and empty places prd info of each room from dataset and roomsetid</returns>
        private List<RoomSetReason_Room> GetRoomsBars_org(DataSet dst1, int RoomSetID)
        {
            List<RoomSetReason_Room> LstRoomSetReason_Room = new();

            DataTable dst = dst1.Tables[0].AsEnumerable().GroupBy(r => new { RoomID = r["RoomID"], RoomSetID = (helper_repository.CheckForDBNull(r["RoomSetID"]) ? Convert.ToInt32(r["RoomSetID"]) : 0) })
                                    .Select(g => g.OrderBy(r => r["RoomID"]).First())
                                    .Where(myRow => (helper_repository.CheckForDBNull(myRow["RoomSetID"]) ? Convert.ToInt32(myRow["RoomSetID"]) : 0) == RoomSetID).CopyToDataTable();


            foreach (DataRow r in dst.AsEnumerable())
            {
                RoomSetReason_Room roomSetReason_Room = new();
                roomSetReason_Room.RoomId = helper_repository.CheckForDBNull(r["RoomID"]) ? Convert.ToInt32(r["RoomID"]) : 0;
                roomSetReason_Room.RoomNumber = helper_repository.CheckForDBNull(r["Room_Number"]) ? Convert.ToString(r["Room_Number"]) : "";
                // Reason reason_prior = GetBars(dst1, roomSetReason_Room.RoomId);

                //SMR -- 11/21/2023 - Getting refill reason from DB itself -- so skiping the above call
                Reason reason_prior = helper_repository.CheckForDBNull(r["RefillReason"]) ? ((Convert.ToInt32(r["RefillReason"]) > 0)
                                    ?
                                        (Reason)Convert.ToInt32(r["RefillReason"])
                                    :
                                    Reason.NO_REASON) : Reason.NO_REASON;

                if (reason_prior != Reason.NO_REASON)
                {
                    roomSetReason_Room.Reason = reason_prior;
                    roomSetReason_Room.Reason_str = reason_prior.ToString();
                    roomSetReason_Room.ErrorDesc = "0|Success";
                    LstRoomSetReason_Room.Add(roomSetReason_Room);
                }

                if (dst1.Tables[1].Rows.Count > 0)
                {
                    roomSetReason_Room.LstRefillProductList = GetRefillProductListEachRoom(dst1.Tables[1], roomSetReason_Room.RoomId);
                }


            }


            return LstRoomSetReason_Room;
        }

        /// <summary>
        /// SMR - 11/27/2025 -- Optimised the process of data for faster execution
        /// Madhu - 12/11/2025 -- Filtering by RoomSetID and then grouping by RoomID.Added LstBarsInRoomList property 
        /// to fecth bars present in a room
        /// </summary>
        /// <param name="dst1"></param>
        /// <param name="RoomSetID"></param>
        /// <returns></returns>
        private List<RoomSetReason_Room> GetRoomsBars(DataSet dst1, int RoomSetID)
        {
            List<RoomSetReason_Room> LstRoomSetReason_Room = new();

            // KRTK - 01/01/2026 - Added Barid to GroupBy and selecting records by Barid
            DataTable dst = dst1.Tables[0].AsEnumerable().Where(myRow => (helper_repository.CheckForDBNull(myRow["RoomSetID"]) ? Convert.ToInt32(myRow["RoomSetID"]) : 0) == RoomSetID)
                                    .GroupBy(r => new { RoomID = r["RoomID"], Barid = (helper_repository.CheckForDBNull(r["Barid"]) ? Convert.ToInt32(r["Barid"]) : 0) })
                                    .Select(g => g.OrderBy(r => r["Barid"]).First())
                                    .CopyToDataTable();

            // KRTK - 01/01/2026 - To be used to store bars info per room
            List<RoomSetReason_Room> temp = new();
            foreach (DataRow r in dst.AsEnumerable())
            {
                RoomSetReason_Room roomSetReason_Room = new();
                roomSetReason_Room.RoomId = helper_repository.CheckForDBNull(r["RoomID"]) ? Convert.ToInt32(r["RoomID"]) : 0;
                roomSetReason_Room.RoomNumber = helper_repository.CheckForDBNull(r["Room_Number"]) ? Convert.ToString(r["Room_Number"]) : "";
                // Reason reason_prior = GetBars(dst1, roomSetReason_Room.RoomId);

                //SMR -- 11/21/2023 - Getting refill reason from DB itself -- so skiping the above call
                Reason reason_prior = helper_repository.CheckForDBNull(r["RefillReason"]) ? ((Convert.ToInt32(r["RefillReason"]) > 0)
                                    ?
                                        (Reason)Convert.ToInt32(r["RefillReason"])
                                    :
                                    Reason.NO_REASON) : Reason.NO_REASON;

                if (reason_prior != Reason.NO_REASON)
                {
                    roomSetReason_Room.Reason = reason_prior;
                    roomSetReason_Room.Reason_str = reason_prior.ToString();
                    roomSetReason_Room.ErrorDesc = "0|Success";
                    //LstRoomSetReason_Room.Add(roomSetReason_Room);

                    // KRTK - 01/01/2026 - When temp has no elements and new recods has same RoomId adding to temp
                    if (temp.Count == 0 || temp[^1].RoomId == roomSetReason_Room.RoomId)
                        temp.Add(roomSetReason_Room);
                    else
                    {
                        // KRTK - Picking highest priority reason object from temp
                        LstRoomSetReason_Room.Add(temp.MinBy(w => (int)(ReasonPriority_New)Enum.Parse(typeof(ReasonPriority_New), w.Reason.ToString())));
                        if (dst1.Tables[1].Rows.Count > 0)
                            LstRoomSetReason_Room[^1].LstRefillProductList = GetRefillProductListEachRoom(dst1.Tables[1], LstRoomSetReason_Room[^1].RoomId);
                        LstRoomSetReason_Room[^1].LstBarsInRoomList = GetBarsInRoom(dst1.Tables[0], LstRoomSetReason_Room[^1].RoomId, RoomSetID);

                        // KRTK - Since RoomId clearing temp and add new object to the temp
                        temp.Clear();
                        temp.Add(roomSetReason_Room);
                    }
                }

                //if (dst1.Tables[1].Rows.Count > 0)
                //{
                //    roomSetReason_Room.LstRefillProductList = GetRefillProductListEachRoom(dst1.Tables[1], roomSetReason_Room.RoomId);
                //}


            }
            // KRTK - Deal with remnant data in temp
            if (temp.Count > 0)
            {
                RoomSetReason_Room x = temp.MinBy(w => (int)(ReasonPriority_New)Enum.Parse(typeof(ReasonPriority_New), w.Reason.ToString()));
                LstRoomSetReason_Room.Add(x);

                if (dst1.Tables[1].Rows.Count > 0)
                {
                    x.LstRefillProductList = GetRefillProductListEachRoom(dst1.Tables[1], x.RoomId);
                }
                x.LstBarsInRoomList = GetBarsInRoom(dst1.Tables[0], x.RoomId, RoomSetID);
            }


            return LstRoomSetReason_Room;
        }

        /// <summary>
        ///  GP - 5/23/2023 -  Gets priority reason of bar of each room from datatable and roomid
        ///  SMR -- 11/21/2023 -- No Longer in use
        /// </summary>
        /// <param name="dst1"></param>
        /// <param name="RoomId"></param>
        /// <returns>[Reason] - Gets priority reason of bar of each room from datatable and roomid</returns>

        private Reason GetBars(DataSet dst1, int RoomId)
        {
            BarOps barOps = new(_appDflts);
            Reason reason_prior = Reason.NO_REASON;
            Dictionary<string, List<RoomBarInventoryLocation>> invCollctn = new();
            try
            {
                DataTable dst = dst1.Tables[0].AsEnumerable().Where(myRow => (helper_repository.CheckForDBNull(myRow["RoomId"]) ? Convert.ToInt32(myRow["RoomId"]) : 0) == RoomId).CopyToDataTable();

                Dictionary<Reason, int> ReasonPriorityPairs = new Dictionary<Reason, int>()
                {
                    [Reason.REQUIRED] = 1,
                    [Reason.MISSING_PRODUCT] = 2,
                    [Reason.COMMS_FAILED] = 3,
                    [Reason.MISCONFIGURED] = 4,
                    [Reason.REPLACEMENT] = 5,
                    [Reason.MENU_CHANGE] = 6,
                    [Reason.GL_IN_US] = 7,
                    [Reason.DOOR_OPENED] = 8,
                    [Reason.LAST_VISIT_TOO_OLD] = 9,
                    [Reason.BAR_NOT_RELEASED] = 10,
                    [Reason.NO_REASON] = 11,
                };

                foreach (DataRow r in dst.AsEnumerable())
                {
                    Bar bar = new();
                    bar.Barid = helper_repository.CheckForDBNull(r["Barid"]) ? Convert.ToInt32(r["Barid"]) : 0;
                    bar.Bar_barId = helper_repository.CheckForDBNull(r["Bar_barId"]) ? Convert.ToString(r["Bar_barId"]) : "";
                    bar.Bar_refillReason = helper_repository.CheckForDBNull(r["Bar_refillReason"])
                                    ?
                                    ((Convert.ToInt32(r["Bar_refillReason"]) > 0)
                                        ?
                                            (Reason)Convert.ToInt32(r["Bar_refillReason"])
                                        :
                                        null)
                                    :
                                    null;
                    bar.Bar_stageState = helper_repository.CheckForDBNull(r["Bar_stageState"])
                                    ?
                                    ((Convert.ToInt32(r["Bar_stageState"]) > 0)
                                        ?
                                            (Stage)Convert.ToInt32(r["Bar_stageState"])
                                        :
                                        null)
                                    :
                                    null;
                    bar.Bar_myLastExternalEventTimeStamp = helper_repository.CheckForDBNull(r["Bar_myLastExternalEventTimeStamp"]) ? long.Parse(r["Bar_myLastExternalEventTimeStamp"].ToString()) : 0;
                    bar.Bar_RmMenu_PrfmMenuChng = helper_repository.CheckForDBNull(r["Bar_RmMenu_PrfmMenuChng"]) ? Convert.ToByte(r["Bar_RmMenu_PrfmMenuChng"]) : (byte)0;
                    bar.Bar_lastRefilled = helper_repository.CheckForDBNull(r["Bar_lastRefilled"]) ? Convert.ToDateTime(r["Bar_lastRefilled"]) : helper_repository.datetimedefault();
                    bar.Bar_problems = barOps.GetBarProblems(dst1.Tables[0], bar.Barid);

                    //SMR - 01/09/2023 - get Inventory collections for each bar from datatable
                    if (dst1.Tables[2].Rows.Count > 0)
                    {
                        if (dst1.Tables[2].Rows[0][0].ToString() != "-1")
                        {
                            invCollctn[bar.Bar_barId] = getLocationStateListPrBar(dst1.Tables[2], bar.Bar_barId);
                        }
                    }


                    Reason reason = GetRefillReason(bar, invCollctn);

                    if (ReasonPriorityPairs[reason] < ReasonPriorityPairs[reason_prior])
                    {
                        reason_prior = reason;
                    }
                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GetBars", this.GetType().Name);
            }
            return reason_prior;
        }

        private List<RoomBarInventoryLocation> getLocationStateListPrBar(DataTable dt, string barId)
        {
            List<RoomBarInventoryLocation> lstInv = new();
            try
            {
                DataTable datatble = dt.AsEnumerable().Where(myRow => (helper_repository.CheckForDBNull(myRow["Bar_barId"]) ? Convert.ToString(myRow["Bar_barId"]) : "") == barId).CopyToDataTable();

                if (datatble != null && datatble.Rows.Count > 0)
                {
                    foreach (DataRow row in datatble.Rows)
                    {
                        RoomBarInventoryLocation invObj = new RoomBarInventoryLocation
                        {
                            Bar_barId = barId,
                            RmBrInvLc_RmLocSte = helper_repository.CheckForDBNull(row["RmBrInvLoc_SensorState"])
                                    ?
                                        (LocationState)Enum.Parse(typeof(LocationState), Convert.ToString(row["RmBrInvLoc_SensorState"]), true)
                                    :
                                    null,
                            ErrorDesc = "0|Success"
                        };
                        lstInv.Add(invObj);
                    }
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- getLocationStateListPrBar", this.GetType().Name);
                lstInv = new List<RoomBarInventoryLocation> { new RoomBarInventoryLocation { ErrorDesc = "-1|Error" } };
            }
            return lstInv;
        }

        /// <summary>
        /// GP - 5/23/2023 -  Get empty places quantity prd info of each room from datatale
        /// </summary>
        /// <param name="dst1"></param>
        /// <param name="RoomId"></param>
        /// <returns>[List<RefillProductList>] - Get empty places quantity prd info of each room from datatable </returns>

        private List<RefillProductList> GetRefillProductListEachRoom(DataTable dst1, int RoomId)
        {
            List<RefillProductList> LstRefillProductList = new();

            var dst = dst1.AsEnumerable().Where(myRow => (helper_repository.CheckForDBNull(myRow["RoomId"]) ? Convert.ToInt32(myRow["RoomId"]) : 0) == RoomId);


            if (dst.Any())
            {
                DataTable dt = dst.CopyToDataTable();
                LstRefillProductList = (from r in dt.AsEnumerable()
                                        select new RefillProductList
                                        {
                                            RefillProductList_PrdId = helper_repository.CheckForDBNull(r["PrdId"]) ? Convert.ToInt32(r["PrdId"]) : 0,
                                            RefillProductList_Prd_Name = helper_repository.CheckForDBNull(r["Prd_Name"]) ? Convert.ToString(r["Prd_Name"]) : "",
                                            RefillProductList_Parlvl = helper_repository.CheckForDBNull(r["PrdQty"]) ? Convert.ToInt32(r["PrdQty"]) : 0,
                                            RefillProductList_MinLvl = helper_repository.CheckForDBNull(r["PrdMinLvl"]) ? Convert.ToInt32(r["PrdMinLvl"]) : 0,
                                            ErrorDesc = "0|Success"
                                        }).ToList();
            }
            else
            {
                LstRefillProductList = null;
            }
            return LstRefillProductList;
        }


        /// <summary>
        /// Madhu - 12/11/2025 -  Get bars present in a room
        /// SMR - 01/01/2026   -  Pick the bars which are not assigned to any roomset
        /// </summary>
        /// <param name="dst1"></param>
        /// <param name="RoomId"></param>
        /// <param name="RoomSetID"></param>
        /// <returns>List<BarsInRoomLst> - Get bar details from each room from datatable </returns>
        private List<BarsInRoomLst> GetBarsInRoom(DataTable dst1, int RoomId, int RoomSetID)
        {
            List<BarsInRoomLst> LstBarsInRoomList = new List<BarsInRoomLst>();
            List<DataRow> barsInRoom = null;
            // Get all bars for this specific Room and RoomSet combination
            if (RoomSetID > 0)
            {
                barsInRoom = dst1.AsEnumerable()
                .Where(r => helper_repository.CheckForDBNull(r["RoomID"]) &&
                            Convert.ToInt32(r["RoomID"]) == RoomId &&
                            helper_repository.CheckForDBNull(r["RoomSetID"]) &&
                            Convert.ToInt32(r["RoomSetID"]) == RoomSetID &&
                            helper_repository.CheckForDBNull(r["Barid"]))
                .ToList();
            }
            // SMR - 01/01/2026   -  Pick the bars which are not assigned to any roomset
            else
            {
                barsInRoom = dst1.AsEnumerable()
                .Where(r => helper_repository.CheckForDBNull(r["RoomID"]) &&
                            Convert.ToInt32(r["RoomID"]) == RoomId &&
                            !helper_repository.CheckForDBNull(r["RoomSetID"]) &&
                            helper_repository.CheckForDBNull(r["Barid"]))
                .ToList();
            }

            //group by Barid to remove duplicates
            var uniqueBars = barsInRoom
                .GroupBy(r => Convert.ToInt32(r["Barid"]))
                .Select(g => g.First())
                .ToList();

            foreach (DataRow r in uniqueBars)
            {
                var barsInRoomLst = new BarsInRoomLst
                {
                    BR_BarId = Convert.ToInt32(r["Barid"]),
                    BR_Bar_BarId = helper_repository.CheckForDBNull(r["Bar_barId"])
                        ? Convert.ToString(r["Bar_barId"])
                        : "",
                    BR_Bar_RefillReason = helper_repository.CheckForDBNull(r["RefillReason"])
                        ? (Reason)Convert.ToByte(r["RefillReason"])
                        : (Reason)0
                };
                LstBarsInRoomList.Add(barsInRoomLst);
            }

            return LstBarsInRoomList;
        }



        /// <summary>
        /// GP - 5/23/2023 - Gets all refill product requirement list
        /// </summary>
        /// <returns>[List<RefillProductList>] - Get A LstRefillProductList of refill product requirement info if data present else single object with ErrorDesc in list </returns>
        public List<RefillProductList> GetRefillProductList()
        {

            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            BarOps barOps = new(_appDflts);
            List<RefillProductList> LstRefillProductList = new();
            try
            {

                dst1 = db1.DBTransact("S5NTP.GetProdReqForRefill", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {

                        LstRefillProductList = GetRefillProductList(dst1);
                    }
                    else
                    {
                        LstRefillProductList = new List<RefillProductList> { new RefillProductList { ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() } };
                    }
                }
                else
                {
                    LstRefillProductList = new List<RefillProductList> { new RefillProductList { ErrorDesc = "-1|No data found" } };
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GetRefillProductList", this.GetType().Name);
                LstRefillProductList = new List<RefillProductList> { new RefillProductList { ErrorDesc = helper_repository.strinternalerror + "- GetRefillProductList" } };
            }
            return LstRefillProductList;
        }

        /// <summary>
        /// GP - 5/23/2023 - Gets all refill product requirement list from dataset
        /// </summary>
        /// <param name="dst1"></param>
        /// <returns>[List<RefillProductList>] - Get A LstRefillProductList of refill product requirement info from dataset</returns>
        private List<RefillProductList> GetRefillProductList(DataSet dst1)
        {
            List<RefillProductList> LstRefillProductList = new();


            LstRefillProductList = (from r in dst1.Tables[0].AsEnumerable()
                                    select new RefillProductList
                                    {
                                        RefillProductList_PrdId = helper_repository.CheckForDBNull(r["PrdId"]) ? Convert.ToInt32(r["PrdId"]) : 0,
                                        RefillProductList_Prd_Name = helper_repository.CheckForDBNull(r["Prd_Name"]) ? Convert.ToString(r["Prd_Name"]) : "",
                                        RefillProductList_MinLvl = helper_repository.CheckForDBNull(r["MinLvl"]) ? Convert.ToInt32(r["MinLvl"]) : 0,
                                        RefillProductList_Parlvl = helper_repository.CheckForDBNull(r["Parlvl"]) ? Convert.ToInt32(r["Parlvl"]) : 0,
                                        RefillProductList_Requirement = helper_repository.CheckForDBNull(r["Requirement"]) ? Convert.ToInt32(r["Requirement"]) : 0,
                                        RefillProductList_HotelStock = helper_repository.CheckForDBNull(r["HotelStock"]) ? Convert.ToInt32(r["HotelStock"]) : 0,
                                        RefillProductList_ProductOnHand = helper_repository.CheckForDBNull(r["Requirement"]) ? Convert.ToInt32(r["Requirement"]) : 0,
                                        ErrorDesc = "0|Success"
                                    }).ToList();
            return LstRefillProductList;
        }


        /// <summary>
        /// RD - 10/17/2023 - Returns barids with reasons
        /// </summary>
        /// <param name="List<Room>"></param>
        /// <returns>[List<Room_new>] - </returns>
        public List<Room_new> GetAllRoomDtls(List<Room> LstRooms, bool blnrsn)
        {
            List<Room_new> Lstroom = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            MySqlCommand cmddb = new();
            string room_string = "";
            try
            {
                //Combine with helper_repository.rowsepdesc is done to pass appropriate data for SP


                room_string = string.Join(helper_repository.rowsepdesc, LstRooms.Select(o => o.RoomId.ToString()).ToList());

                dictionputassvar.Add("var_roomids", (int)DataTypeId.VarChar);
                dictionputassvar.Add("intnuofrows", (int)DataTypeId.Int);

                strbuild.Append("1" + helper_repository.colsep + room_string + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + LstRooms.Count.ToString());

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.Get_RoomDtlsforRfl", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        Lstroom = GetAllRoomDtls(dst1);
                    }
                    else
                    {
                        Lstroom = new List<Room_new> { new Room_new { ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() } };
                    }
                }
                else
                {
                    Lstroom = new List<Room_new> { new Room_new { ErrorDesc = "-1|Failed" } };
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GetAllRoomDtls", this.GetType().Name);
                Lstroom = new List<Room_new> { new Room_new { ErrorDesc = helper_repository.strinternalerror + "- GetAllRoomDtls" } };
            }
            return Lstroom;
        }



        /// <summary>
        /// GP - 27/5/2023 - Gets rooms info from dataset 
        /// </summary>
        /// <param name="dst"></param>
        /// <returns>[List<Room_new>] - Get A Lstroom_new of rooms info from dataset</returns>
        private List<Room_new> GetAllRoomDtls(DataSet dst)
        {
            List<Room_new> Lstroom_new = new();
            DataTable dt = dst.Tables[0].AsEnumerable()
                                   .GroupBy(r => new { roombar_RoomId = r["roombar_RoomId"] })
                                   .Select(g => g.OrderBy(r => r["roombar_RoomId"]).First())
                                   .OrderBy(r => r["roombar_RoomId"])
                                    .CopyToDataTable();

            foreach (DataRow r in dt.AsEnumerable())
            {
                Room_new room_New = new();
                room_New.RoomId = helper_repository.CheckForDBNull(r["roombar_RoomId"]) ? Convert.ToInt32(r["roombar_RoomId"]) : 0;
                room_New.RoomNumber = helper_repository.CheckForDBNull(r["Room_Number"]) ? Convert.ToString(r["Room_Number"]) : "";
                room_New.LstBarInfo = GetALlBarsofRoom(dst.Tables[0], room_New.RoomId);
                room_New.ErrorDesc = "0|Success";
                Lstroom_new.Add(room_New);

            }

            return Lstroom_new;

        }




        /// <summary>
        /// GP - 27/5/2023 - Gets all bars info for each room (RoomId) from dataset 
        /// </summary>
        /// <param name="dst1"></param>
        /// <param name="RoomId"></param>
        /// <returns>[List<Bar>] - Get A LstBar of all bars info for each room from dataset</returns>
        private List<Bar> GetALlBarsofRoom(DataTable dst1, int RoomId)
        {
            BarOps barOps = new(_appDflts);
            List<Bar> LstBar = new();
            DataTable dst = dst1.AsEnumerable().Where(myRow => (helper_repository.CheckForDBNull(myRow["roombar_RoomId"]) ? Convert.ToInt32(myRow["roombar_RoomId"]) : 0) == RoomId).CopyToDataTable();

            foreach (DataRow r in dst.AsEnumerable())
            {
                Bar bar = new();
                bar.Barid = helper_repository.CheckForDBNull(r["Barid"]) ? Convert.ToInt32(r["Barid"]) : 0;
                bar.Bar_refillReason = helper_repository.CheckForDBNull(r["Bar_refillReason"])
                                ?
                                ((Convert.ToInt32(r["Bar_refillReason"]) > 0)
                                    ?
                                        (Reason)Convert.ToInt32(r["Bar_refillReason"])
                                    :
                                    null)
                                :
                                null;
                bar.ErrorDesc = "0|Success";
                LstBar.Add(bar);

            }

            return LstBar;
        }
        /// GP - 05/18/2023 - Save Attendant Refill for schedule refill in Bulk without passing prd id
        /// CHAI - 04/15/2026 - Changed AttdntRflId from INT to BIGINT
        /// </summary>
        /// <param name="LstattendantRefills"></param>
        /// <returns>[Comretvalues] -  Gets successful or fail message when updated or inserted</returns>
        public Comretvalues SaveScheduleAttendantRefill(List<AttendantRefill> LstattendantRefills)
        {
            Comretvalues cmrt = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1;
            S5NTPDBMngt db1 = new(_appDflts);
            int intCount = 0;
            MySqlCommand[] arrtcmddb;
            string[] arrspname;
            string[] arrstrbuld;
            try
            {
                if (LstattendantRefills.Count > 0)
                {
                    dictionputassvar.Add("bgnt_AttdntRflId", (int)DataTypeId.BigInt);
                    dictionputassvar.Add("int_AttdntRfl_UserID", (int)DataTypeId.Int);
                    dictionputassvar.Add("int_AttdntRfl_RoomID", (int)DataTypeId.Int);
                    dictionputassvar.Add("int_AttdntRfl_BarId", (int)DataTypeId.Int);
                    dictionputassvar.Add("int_AttdntRfl_PhoneId", (int)DataTypeId.Int);

                    arrstrbuld = new string[LstattendantRefills.Count + intCount];
                    arrspname = new string[LstattendantRefills.Count + intCount];
                    arrtcmddb = new MySqlCommand[LstattendantRefills.Count + intCount];

                    foreach (AttendantRefill attendantRefill in LstattendantRefills)
                    {
                        if (attendantRefill.AttdntRfl_UserID > 0 && attendantRefill.AttdntRfl_BarId > 0 && attendantRefill.AttdntRfl_RoomID > 0)
                        {
                            strbuild.Append("1" + helper_repository.colsep + attendantRefill.AttdntRflId + helper_repository.colsep);
                            strbuild.Append("2" + helper_repository.colsep + attendantRefill.AttdntRfl_UserID + helper_repository.colsep);
                            strbuild.Append("3" + helper_repository.colsep + attendantRefill.AttdntRfl_RoomID + helper_repository.colsep);
                            strbuild.Append("4" + helper_repository.colsep + attendantRefill.AttdntRfl_BarId + helper_repository.colsep);
                            strbuild.Append("5" + helper_repository.colsep + attendantRefill.AttdntRfl_PhoneId);
                        }
                        else
                        {
                            cmrt.Comm_ErrorDesc = "-1|Some AttdntRfl_UserID or AttdntRfl_BarId or AttdntRfl_RoomID or AttdntRfl_PrdId values have not passed";
                            return cmrt;
                        }

                        cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                        arrstrbuld[intCount] = strbuild.ToString();
                        arrtcmddb[intCount] = cmddb;
                        arrspname[intCount] = "S5NTP.schedule_attendantrefill_save";/* Requires revisit as this update
                                                                                            dosent seeming to be happenning*/

                        strbuild = new StringBuilder();
                        cmddb = new MySqlCommand();
                        intCount++;
                    }
                    //dst1 = db1.DBTransact(arrspname, arrstrbuld, arrtcmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

                    //if (dst1.Tables.Count > 0)
                    //{
                    //    for (int i = 0; i < dst1.Tables.Count; i++)
                    //    {
                    //        if (dst1.Tables[i].Columns.Count > 1)
                    //        {
                    //            cmrt.Comm_ErrorDesc = cmrt.Comm_ErrorDesc + dst1.Tables[i].Rows[0][0].ToString() + "|" + dst1.Tables[i].Rows[0][1].ToString() + "|";
                    //        }
                    //    }
                    //}
                    //else
                    //    cmrt.Comm_ErrorDesc = "-1|Failed";
                }
                else
                {
                    cmrt.Comm_ErrorDesc = "-1|No Attendant Refills Selected";
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- SaveScheduleAttendantRefill", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- SaveScheduleAttendantRefill" };
            }
            return cmrt;
        }
        /// <summary>
        /// RD - 10/18/2023 - Insert Attendant Refill for schedule refill in Bulk without passing prd id

        /// CHAI - 04/15/2026 - Changed AttdntRflId from INT to BIGINT

        /// KRTK - 11/26/2025 - Passing refill ID

        /// </summary>
        /// <param name="LstattendantRefills"></param>
        /// <returns>[Comretvalues] -  Gets successful or fail message when updated or inserted</returns>
        public Comretvalues SaveScheduleAttendantRefill(List<AttendantRefill> LstattendantRefills, ref List<MySqlCommand> Lsttcmddb,
            ref List<string> Lstspname, ref List<string> Lststrbuld, int refillID)
        {
            Comretvalues cmrt = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1;
            S5NTPDBMngt db1 = new(_appDflts);

            try
            {
                if (LstattendantRefills.Count > 0)
                {
                    dictionputassvar.Add("bgnt_AttdntRflId", (int)DataTypeId.BigInt);
                    dictionputassvar.Add("int_AttdntRfl_UserID", (int)DataTypeId.Int);
                    dictionputassvar.Add("int_AttdntRfl_RoomID", (int)DataTypeId.Int);
                    dictionputassvar.Add("int_AttdntRfl_BarId", (int)DataTypeId.Int);
                    dictionputassvar.Add("int_AttdntRfl_PhoneId", (int)DataTypeId.Int);
                    dictionputassvar.Add("int_RefillID", (int)DataTypeId.Int);

                    foreach (AttendantRefill attendantRefill in LstattendantRefills)
                    {
                        strbuild.Append("1" + helper_repository.colsep + attendantRefill.AttdntRflId + helper_repository.colsep);
                        strbuild.Append("2" + helper_repository.colsep + attendantRefill.AttdntRfl_UserID + helper_repository.colsep);
                        strbuild.Append("3" + helper_repository.colsep + attendantRefill.AttdntRfl_RoomID + helper_repository.colsep);
                        strbuild.Append("4" + helper_repository.colsep + attendantRefill.AttdntRfl_BarId + helper_repository.colsep);
                        strbuild.Append("5" + helper_repository.colsep + attendantRefill.AttdntRfl_PhoneId + helper_repository.colsep);
                        strbuild.Append("6" + helper_repository.colsep + refillID);

                        cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                        Lststrbuld.Add(strbuild.ToString());
                        Lsttcmddb.Add(cmddb);
                        Lstspname.Add("S5NTP.AttendantRefill_Ins");
                        strbuild = new StringBuilder();
                        cmddb = new MySqlCommand();
                    }
                }
                else
                {
                    cmrt.Comm_ErrorDesc = "-1|No Attendant Refills Selected";
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- SaveScheduleAttendantRefill", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- SaveScheduleAttendantRefill" };
            }
            return cmrt;
        }

        /// <summary>
        /// SMR - Insert location report events for all bar which generated full bar as refill even if bar status is ready
        /// </summary>
        /// <param name="LstLocLst"></param>
        /// <returns></returns>
        public Comretvalues SvLocRprtDataFrFulBrRfld(List<FullBarRflLocEvnt> LstLocLst)
        {
            Comretvalues cmrt = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1;
            S5NTPDBMngt db1 = new(_appDflts);
            int intCount = 0;
            MySqlCommand[] arrtcmddb;
            string[] arrspname;
            string[] arrstrbuld;
            try
            {
                if (LstLocLst.Count > 0)
                {
                    dictionputassvar.Add("int_FBRLE_BarID", (int)DataTypeId.Int);
                    dictionputassvar.Add("var_FBRLE_BarAddress", (int)DataTypeId.VarChar);
                    dictionputassvar.Add("int_FBRLE_ShelfNUm", (int)DataTypeId.Int);
                    dictionputassvar.Add("var_FBRLE_LocData", (int)DataTypeId.VarChar);

                    arrstrbuld = new string[LstLocLst.Count];
                    arrspname = new string[LstLocLst.Count];
                    arrtcmddb = new MySqlCommand[LstLocLst.Count];

                    foreach (FullBarRflLocEvnt locEvnt in LstLocLst)
                    {
                        strbuild.Append("1" + helper_repository.colsep + locEvnt.FBRLE_BarID + helper_repository.colsep);
                        strbuild.Append("2" + helper_repository.colsep + locEvnt.FBRLE_BarAddress + helper_repository.colsep);
                        strbuild.Append("3" + helper_repository.colsep + locEvnt.FBRLE_ShelfNUm + helper_repository.colsep);
                        strbuild.Append("4" + helper_repository.colsep + locEvnt.FBRLE_LocData);

                        cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                        arrstrbuld[intCount] = strbuild.ToString();
                        arrtcmddb[intCount] = cmddb;
                        arrspname[intCount] = "S5NTP.FullBarRflLocEvnt_Ins";

                        strbuild = new StringBuilder();
                        cmddb = new MySqlCommand();
                        intCount++;
                    }
                    dst1 = db1.DBTransact(arrspname, arrstrbuld, arrtcmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

                    if (dst1.Tables.Count > 0)
                    {
                        for (int i = 0; i < dst1.Tables.Count; i++)
                        {
                            if (dst1.Tables[i].Columns.Count > 1)
                            {
                                cmrt.Comm_ErrorDesc = cmrt.Comm_ErrorDesc + dst1.Tables[i].Rows[0][0].ToString() + "|" + dst1.Tables[i].Rows[0][1].ToString() + "|";
                            }
                        }
                    }
                    else
                        cmrt.Comm_ErrorDesc = "-1|Failed";
                }
                else
                {
                    cmrt.Comm_ErrorDesc = "-1|Insert failed";
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- SvLocRprtDataFrFulBrRfld", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- SvLocRprtDataFrFulBrRfld" };
            }
            return cmrt;
        }


    }
}