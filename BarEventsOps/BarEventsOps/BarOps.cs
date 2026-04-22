using BarModelBsnsOps;
//using Mos10App.Models.entities;
using MySql.Data.MySqlClient;
using Newtonsoft.Json;
using NTPS5.BsnsOps.Model;
using NTPS5.BsnsOps.Model.Events;
using S5NTP.DBManagement;
using S5NTP.ErrorPublisher;
using S5NTP.MySQLCmdPrms;
using S5NTP.ResourcesBsnsOps;
using S5NTP.RoomsBsnsOps;
using System.Data;
using System.Text;
using System.Text.RegularExpressions;

namespace NTPS5.BsnsOps.BarEventsOps
{
    public class BarOps : MySQLCmdRet
    {
        private ApplicationDefaults _appDflts;
        public BarOps(ApplicationDefaults applicationDefaults)
        {
            _appDflts = applicationDefaults;
        }

        /// <summary>
        /// SMR - 07/12/2022 - Get Entire bar info based on barid
        /// currently it returns only single record in the list -
        /// later can reuse the same code to return whole bunch of record
        /// SMR - 05/09/2025 - Using the DBTransact for SP call because it is not necessary to have a rollback feature
        /// </summary>
        /// <param name="pBar"></param>
        /// <returns>
        /// List<Bar> -- currently contains only single record - 
        /// </returns>
        public List<Bar> GetBarDtlsByBarId(Bar pBar)
        {
            List<Bar> LstBar = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            try
            {
                dictionputassvar.Add("varBar_BarId", (int)DataTypeId.VarChar);

                strbuild.Append("1" + helper_repository.colsep + pBar.Bar_barId);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.Get_BarInfoByBarId", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        //LstBar = GetBarDetailsByBarID(dst1.Tables[0]);
                        LstBar = GetBarDetailsByBarID_new(dst1);
                    }
                    else
                    {
                        LstBar = new List<Bar> { new Bar { ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() } };
                    }
                }
                else
                {
                    LstBar = new List<Bar> { new Bar { ErrorDesc = "-1|Failed" } };
                }
            }
            catch (Exception execp)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(execp, "Internal Server Error - GetBarDtlsByBarId", this.GetType().Name);
                LstBar = new List<Bar> { new Bar { ErrorDesc = "-1 | Internal Server Error - GetBarDtlsByBarId" } };
            }

            return LstBar;
        }

        /// <summary>
        /// 
        /// SMR - 07/12/2022 - Get Entire bar info based on barid
        /// currently it returns only single record in the list -
        /// later can reuse the same code to return whole bunch of record
        /// GP - 02/05/2023 - New Method for GetBarDetailsByBarID, gets parent room and problem_reason 
        /// KRTK - 05/26/2025 - Picking Bar_lastScheduledRefiller value from db 
        /// </summary>
        /// <param name="pDataset"></param>
        /// <returns>[List<Bar>] - Get A rLstBar of Bars info from dataset</returns>
        private List<Bar> GetBarDetailsByBarID_new(DataSet pDataset)
        {
            List<Bar> rLstBar = new();
            Bar bar = new();
            int count = 0;
            Room_new room = new();
            DataSet orgDst = pDataset.Copy();
            DataSet roomDst = orgDst;
            RoomsOps rmOps = new(_appDflts);
            try
            {
                DataTable barTableCopy = pDataset.Tables[0].Copy();
                if (pDataset.Tables[0].Rows.Count > 0)
                {
                    DataTable dt = pDataset.Tables[0].AsEnumerable()
                                    .GroupBy(r => new { Barid = r["Barid"] })
                                    .Select(g => g.OrderBy(r => r["Barid"]).First())
                                     .CopyToDataTable();


                    foreach (DataRow rw in dt.Rows)
                    {
                        if (pDataset.Tables.Count > 1)
                        {
                            if (pDataset.Tables[1].Rows.Count > 0 && pDataset.Tables[1].Rows[0][0].ToString() == "0")
                            {
                                roomDst.Tables.Remove(orgDst.Tables[0]);
                                room = new();
                                room = rmOps.GetRoomDetailedInfo_new(roomDst);
                                //room = new Room();
                                //if (pDataset.Tables[1].Rows.Count > 0 && pDataset.Tables[1].Rows[0][0].ToString() == "0")
                                //{
                                //    room.RoomId = helper_repository.CheckForDBNull(pDataset.Tables[1].Rows[0]["RoomID"]) ? Convert.ToInt32(pDataset.Tables[1].Rows[0]["RoomID"]) : 0;
                                //    room.RoomNumber = helper_repository.CheckForDBNull(pDataset.Tables[1].Rows[0]["Room_Number"]) ? Convert.ToString(pDataset.Tables[1].Rows[0]["Room_Number"]) : "";
                                //    room.RmNoofBar = helper_repository.CheckForDBNull(pDataset.Tables[1].Rows[0]["Room_NoOfBar"]) ? Convert.ToInt32(pDataset.Tables[1].Rows[0]["Room_NoOfBar"]) : 0;
                                //}

                                ////PMS Info
                                //if (pDataset.Tables[2].Rows.Count > 0)
                                //{
                                //    if (pDataset.Tables[2].Rows[0][0].ToString() == "0")
                                //    {
                                //        room.PmsInfo = new RoomPmsInfo
                                //        {
                                //            RmPmsId = helper_repository.CheckForDBNull(pDataset.Tables[2].Rows[0]["RmPmsId"]) ? Convert.ToInt32(pDataset.Tables[2].Rows[0]["RmPmsId"]) : 0,
                                //            RoomId = helper_repository.CheckForDBNull(pDataset.Tables[2].Rows[0]["RmPms_RoomID"]) ? Convert.ToInt32(pDataset.Tables[2].Rows[0]["RmPms_RoomID"]) : 0,
                                //            RmPms_PmsId = helper_repository.CheckForDBNull(pDataset.Tables[2].Rows[0]["RmPms_PmsId"]) ? Convert.ToInt32(pDataset.Tables[2].Rows[0]["RmPms_PmsId"]) : 0,
                                //            RmPms_GuestNm = helper_repository.CheckForDBNull(pDataset.Tables[2].Rows[0]["RmPms_GuestNm"]) ? Convert.ToString(pDataset.Tables[2].Rows[0]["RmPms_GuestNm"]) : "",
                                //            RmPms_NoOfGuest = helper_repository.CheckForDBNull(pDataset.Tables[2].Rows[0]["RmPms_NoOfGuest"]) ? Convert.ToInt32(pDataset.Tables[2].Rows[0]["RmPms_NoOfGuest"]) : 0,
                                //            RmPms_AccNo = helper_repository.CheckForDBNull(pDataset.Tables[2].Rows[0]["RmPms_AccNo"]) ? Convert.ToString(pDataset.Tables[2].Rows[0]["RmPms_AccNo"]) : "",
                                //            RmPms_CheckIn = helper_repository.CheckForDBNull(pDataset.Tables[2].Rows[0]["RmPms_CheckIn"]) ? Convert.ToDateTime(pDataset.Tables[2].Rows[0]["RmPms_CheckIn"]) : helper_repository.datetimedefault(),
                                //            RmPms_CheckOut = helper_repository.CheckForDBNull(pDataset.Tables[2].Rows[0]["RmPms_CheckOut"]) ? Convert.ToDateTime(pDataset.Tables[2].Rows[0]["RmPms_CheckOut"]) : helper_repository.datetimedefault(),
                                //            RmPms_Sts = helper_repository.CheckForDBNull(pDataset.Tables[2].Rows[0]["RmPms_Sts"]) ? Convert.ToByte(pDataset.Tables[2].Rows[0]["RmPms_Sts"]) : (byte)19
                                //        };
                                //    }
                                //}

                                //if(room.PmsInfo!= null)
                                //    room.RoomSts = room.PmsInfo.RmPms_Sts;
                                //else
                                //    room.RoomSts = 0;

                                ////Refiller Info
                                //if (pDataset.Tables[3].Rows.Count > 0)
                                //{
                                //    if (pDataset.Tables[3].Rows[0][0].ToString() == "0")
                                //    {
                                //        room.RflrInfo = new RoomRflrInfo
                                //        {
                                //            RmRflrId = helper_repository.CheckForDBNull(pDataset.Tables[3].Rows[0]["RmRflrId"]) ? Convert.ToInt32(pDataset.Tables[3].Rows[0]["RmRflrId"]) : 0,
                                //            RoomId = helper_repository.CheckForDBNull(pDataset.Tables[3].Rows[0]["RmRflr_RoomID"]) ? Convert.ToInt32(pDataset.Tables[3].Rows[0]["RmRflr_RoomID"]) : 0,
                                //            RmRflr_UserId = helper_repository.CheckForDBNull(pDataset.Tables[3].Rows[0]["RmRflr_UserID"]) ? Convert.ToInt32(pDataset.Tables[3].Rows[0]["RmRflr_UserID"]) : 0,
                                //            RmRflDateTm = helper_repository.CheckForDBNull(pDataset.Tables[3].Rows[0]["RmRflr_RefillTm"]) ? Convert.ToDateTime(pDataset.Tables[3].Rows[0]["RmRflr_RefillTm"]) : helper_repository.datetimedefault(),
                                //            RmRfilSts = helper_repository.CheckForDBNull(pDataset.Tables[3].Rows[0]["RmRflr_Sts"]) ? Convert.ToByte(pDataset.Tables[3].Rows[0]["RmRflr_Sts"]) : (byte)0,
                                //            RmEflrNm = helper_repository.CheckForDBNull(pDataset.Tables[3].Rows[0]["refillername"]) ? Convert.ToString(pDataset.Tables[3].Rows[0]["refillername"]) : ""
                                //        };
                                //    }
                                //}

                                //RoomsOps roomsOps = new(_appDflts);
                                ////bar info
                                //room.LstBarModelInfo = roomsOps.getRoomBarInfo(pDataset.Tables[4]);
                                ////menu info
                                //room.LstMenuInfo = roomsOps.getRoomMenuInfo(pDataset.Tables[5]);

                                room.ErrorDesc = "0|Success";
                            }
                        }

                        bar = new Bar
                        {
                            Bar_parentRoom = room,
                            Barid = helper_repository.CheckForDBNull(rw["Barid"]) ? Convert.ToInt32(rw["Barid"]) : 0,
                            Bar_barId = helper_repository.CheckForDBNull(rw["Bar_barId"]) ? Convert.ToString(rw["Bar_barId"]) : "",
                            Bar_ipAddress = helper_repository.CheckForDBNull(rw["Bar_ipAddress"]) ? Convert.ToString(rw["Bar_ipAddress"]) : "",
                            BarModel_Name = helper_repository.CheckForDBNull(rw["Bar_model"]) ? Convert.ToString(rw["Bar_model"]) : "",
                            Bar_lastResetTime = helper_repository.CheckForDBNull(rw["Bar_lastResetTime"]) ? Convert.ToDateTime(rw["Bar_lastResetTime"]) : helper_repository.datetimedefault(),
                            Bar_resetState = helper_repository.CheckForDBNull(rw["Bar_resetState"])
                             ?
                             ((Convert.ToInt32(rw["Bar_resetState"]) > 0)
                                 ?
                                     (ResetProcessingState)Convert.ToInt32(rw["Bar_resetState"])
                                 :
                                 null)
                             :
                             null,
                            Bar_stageState = helper_repository.CheckForDBNull(rw["Bar_stageState"])
                             ?
                             ((Convert.ToInt32(rw["Bar_stageState"]) > 0)
                                 ?
                                     (Stage)Convert.ToInt32(rw["Bar_stageState"])
                                 :
                                 null)
                             :
                             null,
                            Bar_myLastProcessedEventId = helper_repository.CheckForDBNull(rw["Bar_myLastProcessedEventId"]) ? Convert.ToInt32(rw["Bar_myLastProcessedEventId"]) : 0,
                            Bar_myLstSalePrcsdEvntId = helper_repository.CheckForDBNull(rw["Bar_myLstSalePrcsdEvntId"]) ? Convert.ToInt32(rw["Bar_myLstSalePrcsdEvntId"]) : 0,
                            Bar_myLastExternalEventTimeStamp = helper_repository.CheckForDBNull(rw["Bar_myLastExternalEventTimeStamp"]) ? long.Parse(rw["Bar_myLastExternalEventTimeStamp"].ToString()) : 0,
                            Bar_myIsInHhuRefillMode = helper_repository.CheckForDBNull(rw["Bar_myIsInHhuRefillMode"])
                             ?
                             ((Convert.ToInt32(rw["Bar_myIsInHhuRefillMode"]) == 1)
                                 ?
                                     true
                                 :
                                 false)
                             :
                             false,
                            Bar_status = helper_repository.CheckForDBNull(rw["Bar_status"])
                             ?
                             ((Convert.ToInt32(rw["Bar_status"]) > 0)
                                 ?
                                     (BarStatus)Convert.ToInt32(rw["Bar_status"])
                                 :
                                 null)
                             :
                             null,
                            Bar_myEventBaseTimeTicks = helper_repository.CheckForDBNull(rw["Bar_myEventBaseTimeTicks"]) ? Convert.ToInt32(rw["Bar_myEventBaseTimeTicks"]) : 0,
                            Bar_myEventBaseTimeMillis = helper_repository.CheckForDBNull(rw["Bar_myEventBaseTimeMillis"]) ? long.Parse(rw["Bar_myEventBaseTimeMillis"].ToString()) : 0,
                            Bar_myIsEthernetCapable = helper_repository.CheckForDBNull(rw["Bar_myIsEthernetCapable"])
                             ?
                             ((Convert.ToInt32(rw["Bar_myIsEthernetCapable"]) == 1)
                                 ?
                                     true
                                 :
                                 false)
                             :
                             false,
                            Bar_myLockStatus = helper_repository.CheckForDBNull(rw["Bar_myLockStatus"])
                             ?
                             ((Convert.ToInt32(rw["Bar_myLockStatus"]) > 0)
                                 ?
                                     (BarLockSts)Convert.ToInt32(rw["Bar_myLockStatus"])
                                 :
                                 null)
                             :
                             null,
                            Bar_currentRefillType = helper_repository.CheckForDBNull(rw["Bar_currentRefillType"])
                             ?
                             ((Convert.ToInt32(rw["Bar_currentRefillType"]) > 0)
                                 ?
                                     (BarRefillType)Convert.ToInt32(rw["Bar_currentRefillType"])
                                 :
                                 null)
                             :
                             null,
                            Bar_numRefilled = helper_repository.CheckForDBNull(rw["Bar_numRefilled"]) ? Convert.ToInt32(rw["Bar_numRefilled"]) : 0,
                            Bar_numLeftEmpty = helper_repository.CheckForDBNull(rw["Bar_numLeftEmpty"]) ? Convert.ToInt32(rw["Bar_numLeftEmpty"]) : 0,
                            Bar_unscheduledRefillID = helper_repository.CheckForDBNull(rw["Bar_unscheduledRefillID"]) ? Convert.ToInt32(rw["Bar_unscheduledRefillID"]) : 0,
                            Bar_refillStatus = helper_repository.CheckForDBNull(rw["Bar_refillStatus"]) ? Convert.ToInt32(rw["Bar_refillStatus"]) : 0,
                            Bar_refillReason = helper_repository.CheckForDBNull(rw["Bar_refillReason"])
                             ?
                             ((Convert.ToInt32(rw["Bar_refillReason"]) > 0)
                                 ?
                                     (Reason)Convert.ToInt32(rw["Bar_refillReason"])
                                 :
                                 null)
                             :
                             null,
                            Bar_refilledBy = helper_repository.CheckForDBNull(rw["Bar_refilledBy"]) ? Convert.ToInt32(rw["Bar_refilledBy"]) : 0,
                            Bar_lastRefilled = helper_repository.CheckForDBNull(rw["Bar_lastRefilled"]) ? Convert.ToDateTime(rw["Bar_lastRefilled"]) : helper_repository.datetimedefault(),
                            Bar_barType = helper_repository.CheckForDBNull(rw["Bar_barType"]) ? Convert.ToString(rw["Bar_barType"]) : "",
                            /*Bar_problems = new List<BarProblems>{ new BarProblems() { BarPrblm_Reason = helper_repository.CheckForDBNull(rw["BarPrblm_Reason"])
                                 ?
                                 ((Convert.ToInt32(rw["BarPrblm_Reason"]) > 0)
                                     ? 
                                         (Problem)Convert.ToInt32(rw["BarPrblm_Reason"])
                                     :
                                     null)
                                 :
                                 null }},
                            Bar_problems_str = new List<string>{ helper_repository.CheckForDBNull(rw["BarPrblm_Reason"]) ? ((Convert.ToInt32(rw["BarPrblm_Reason"]) > 0)
                                  ?
                                   Enum.GetName(typeof(Problem), (Convert.ToInt32(rw["BarPrblm_Reason"])))
                                 :
                                   "")
                                 :
                                   ""   },*/
                            Bar_problems = GetBarProblems(pDataset.Tables[0], helper_repository.CheckForDBNull(rw["Barid"]) ? Convert.ToInt32(rw["Barid"]) : 0),
                            Bar_RmMenu_MenuId = helper_repository.CheckForDBNull(rw["Bar_RmMenu_MenuId"]) ? Convert.ToInt32(rw["Bar_RmMenu_MenuId"]) : 0,
                            Bar_RmMenu_Sts = helper_repository.CheckForDBNull(rw["Bar_RmMenu_Sts"]) ? Convert.ToInt32(rw["Bar_RmMenu_Sts"]) : 0,
                            Bar_RmMenu_PrfmMenuChng = helper_repository.CheckForDBNull(rw["Bar_RmMenu_PrfmMenuChng"]) ? Convert.ToByte(rw["Bar_RmMenu_PrfmMenuChng"]) : (byte)0,
                            Bar_DesiredMenuID = helper_repository.CheckForDBNull(rw["Bar_DesiredMenuID"]) ? Convert.ToInt32(rw["Bar_DesiredMenuID"]) : 0,
                            Bar_RmBar_BarModelID = helper_repository.CheckForDBNull(rw["Bar_RmBar_BarModelID"]) ? Convert.ToInt32(rw["Bar_RmBar_BarModelID"]) : 0,
                            Bar_DeviceID = helper_repository.CheckForDBNull(rw["Bar_DeviceID"]) ? Convert.ToByte(rw["Bar_DeviceID"]) : 0,
                            Bar_lastScheduledRefiller = helper_repository.CheckForDBNull(rw["Bar_lastScheduledRefiller"]) ? Convert.ToString(rw["Bar_lastScheduledRefiller"]) : "",
                            Bar_isInInspectMode = helper_repository.CheckForDBNull(rw["inspectMode"]) ? Convert.ToByte(rw["inspectMode"]) : (byte)0,
                            ErrorDesc = "0|Success"
                        };
                        count++;
                        rLstBar.Add(bar);

                    }
                }
                /* rLstBar = (from rw in pDataTbl.AsEnumerable()
                        select new Bar
                        {
                            Barid = helper_repository.CheckForDBNull(rw["Barid"]) ? Convert.ToInt32(rw["Barid"]) : 0,
                            Bar_barId = helper_repository.CheckForDBNull(rw["Bar_barId"]) ? Convert.ToString(rw["Bar_barId"]) : "",
                            Bar_ipAddress = helper_repository.CheckForDBNull(rw["Bar_ipAddress"]) ? Convert.ToString(rw["Bar_ipAddress"]) : "",
                            BarModel_Name = helper_repository.CheckForDBNull(rw["Bar_model"]) ? Convert.ToString(rw["Bar_model"]) : "",
                            Bar_lastResetTime = helper_repository.CheckForDBNull(rw["Bar_lastResetTime"]) ? Convert.ToDateTime(rw["Bar_lastResetTime"]) : helper_repository.datetimedefault(),
                            Bar_resetState = helper_repository.CheckForDBNull(rw["Bar_resetState"])
                              ?
                              ((Convert.ToInt32(rw["Bar_resetState"]) > 0)
                                  ?
                                      (ResetProcessingState)Convert.ToInt32(rw["Bar_resetState"])
                                  :
                                  null)
                              :
                              null,
                            Bar_stageState = helper_repository.CheckForDBNull(rw["Bar_stageState"])
                              ?
                              ((Convert.ToInt32(rw["Bar_stageState"]) > 0)
                                  ?
                                      (Stage)Convert.ToInt32(rw["Bar_stageState"])
                                  :
                                  null)
                              :
                              null,
                            Bar_myLastProcessedEventId = helper_repository.CheckForDBNull(rw["Bar_myLastProcessedEventId"]) ? Convert.ToInt32(rw["Bar_myLastProcessedEventId"]) : 0,
                            Bar_myLastExternalEventTimeStamp = helper_repository.CheckForDBNull(rw["Bar_myLastExternalEventTimeStamp"]) ? long.Parse(rw["Bar_myLastExternalEventTimeStamp"].ToString()) : 0,
                            Bar_myIsInHhuRefillMode = helper_repository.CheckForDBNull(rw["Bar_myIsInHhuRefillMode"])
                              ?
                              ((Convert.ToInt32(rw["Bar_myIsInHhuRefillMode"]) == 1)
                                  ?
                                      true
                                  :
                                  false)
                              :
                              false,
                            Bar_status = helper_repository.CheckForDBNull(rw["Bar_status"])
                              ?
                              ((Convert.ToInt32(rw["Bar_status"]) > 0)
                                  ?
                                      (BarStatus)Convert.ToInt32(rw["Bar_status"])
                                  :
                                  null)
                              :
                              null,
                            Bar_myEventBaseTimeTicks = helper_repository.CheckForDBNull(rw["Bar_myEventBaseTimeTicks"]) ? Convert.ToInt32(rw["Bar_myEventBaseTimeTicks"]) : 0,
                            Bar_myEventBaseTimeMillis = helper_repository.CheckForDBNull(rw["Bar_myEventBaseTimeMillis"]) ? long.Parse(rw["Bar_myEventBaseTimeMillis"].ToString()) : 0,
                            Bar_myIsEthernetCapable = helper_repository.CheckForDBNull(rw["Bar_myIsEthernetCapable"])
                              ?
                              ((Convert.ToInt32(rw["Bar_myIsEthernetCapable"]) == 1)
                                  ?
                                      true
                                  :
                                  false)
                              :
                              false,
                            Bar_myLockStatus = helper_repository.CheckForDBNull(rw["Bar_myLockStatus"])
                              ?
                              ((Convert.ToInt32(rw["Bar_myLockStatus"]) > 0)
                                  ?
                                      (BarLockSts)Convert.ToInt32(rw["Bar_myLockStatus"])
                                  :
                                  null)
                              :
                              null,
                            Bar_currentRefillType = helper_repository.CheckForDBNull(rw["Bar_currentRefillType"])
                              ?
                              ((Convert.ToInt32(rw["Bar_currentRefillType"]) > 0)
                                  ?
                                      (BarRefillType)Convert.ToInt32(rw["Bar_currentRefillType"])
                                  :
                                  null)
                              :
                              null,
                            Bar_numRefilled = helper_repository.CheckForDBNull(rw["Bar_numRefilled"]) ? Convert.ToInt32(rw["Bar_numRefilled"]) : 0,
                            Bar_numLeftEmpty = helper_repository.CheckForDBNull(rw["Bar_numLeftEmpty"]) ? Convert.ToInt32(rw["Bar_numLeftEmpty"]) : 0,
                            Bar_unscheduledRefillID = helper_repository.CheckForDBNull(rw["Bar_unscheduledRefillID"]) ? Convert.ToInt32(rw["Bar_unscheduledRefillID"]) : 0,
                            Bar_refillStatus = helper_repository.CheckForDBNull(rw["Bar_refillStatus"]) ? Convert.ToString(rw["Bar_refillStatus"]) : "",
                            Bar_refillReason = helper_repository.CheckForDBNull(rw["Bar_refillReason"])
                              ?
                              ((Convert.ToInt32(rw["Bar_refillReason"]) > 0)
                                  ?
                                      (Reason)Convert.ToInt32(rw["Bar_refillReason"])
                                  :
                                  null)
                              :
                              null,
                            Bar_refilledBy = helper_repository.CheckForDBNull(rw["Bar_refilledBy"]) ? Convert.ToInt32(rw["Bar_refilledBy"]) : 0,
                            Bar_lastRefilled = helper_repository.CheckForDBNull(rw["Bar_lastRefilled"]) ? Convert.ToDateTime(rw["Bar_lastRefilled"]) : helper_repository.datetimedefault(),
                            Bar_barType = helper_repository.CheckForDBNull(rw["Bar_barType"]) ? Convert.ToString(rw["Bar_barType"]) : "",
                        }).ToList();*/
            }
            catch (Exception execp)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(execp, "Internal Server Error -  GetBarDetailsByBarID", this.GetType().Name);
                rLstBar = new List<Bar> { new Bar { ErrorDesc = "-1 | Internal Server Error -  GetBarDetailsByBarID" } };
            }
            return rLstBar;
        }

        /// <summary>
        /// KRTK - 12/04/2023 - Gets all bars info based on the bar stage state except for suspended state, for suspended state it fetches all not suspended bars info
        /// SMR - 05/09/2025 - Using the DBTransact for SP call because it is not necessary to have a rollback feature
        /// </summary>
        /// <param name="br"></param>
        /// <returns>
        /// List<Bar>
        /// </returns>
        public List<Bar> GetAllBarInfoForBarStageState(Bar br)
        {
            List<Bar> LstBar = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            try
            {
                dictionputassvar.Add("tyBarStageState", (int)DataTypeId.TinyInt);

                strbuild.Append("1" + helper_repository.colsep + (br.Bar_stageState != null ? (byte)br.Bar_stageState.GetValueOrDefault() : (byte)Stage.DEFAULT));

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.GetAllBarInfo_FrStg", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        LstBar = GetBarDetailsForStg(dst1.Tables[0]);
                    }
                    else
                    {
                        LstBar = new List<Bar> { new Bar { ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() } };
                    }
                }
                else
                {
                    LstBar = new List<Bar> { new Bar { ErrorDesc = "-1|Failed" } };
                }
            }
            catch (Exception execp)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(execp, "Internal Server Error - GetAllBarInfoForBarStageState", this.GetType().Name);
                LstBar = new List<Bar> { new Bar { ErrorDesc = "-1 | Internal Server Error - GetAllBarInfoForBarStageState" } };
            }

            return LstBar;
        }

        /* private List<Bar> GetBarDetailsByBarID(DataTable pDataTbl)
         {
             List<Bar> rLstBar = new();
             RoomsOps rmOps = new(_appDflts);
             try
             {
                 rLstBar = (from rw in pDataTbl.AsEnumerable()
                            select new Bar
                            {
                                Barid = helper_repository.CheckForDBNull(rw["Barid"]) ? Convert.ToInt32(rw["Barid"]) : 0,
                                Bar_barId = helper_repository.CheckForDBNull(rw["Bar_barId"]) ? Convert.ToString(rw["Bar_barId"]) : "",
                                Bar_ipAddress = helper_repository.CheckForDBNull(rw["Bar_ipAddress"]) ? Convert.ToString(rw["Bar_ipAddress"]) : "",
                                BarModel_Name = helper_repository.CheckForDBNull(rw["Bar_model"]) ? Convert.ToString(rw["Bar_model"]) : "",
                                Bar_lastResetTime = helper_repository.CheckForDBNull(rw["Bar_lastResetTime"]) ? Convert.ToDateTime(rw["Bar_lastResetTime"]) : helper_repository.datetimedefault(),
                                Bar_resetState = helper_repository.CheckForDBNull(rw["Bar_resetState"])
                                  ?
                                  ((Convert.ToInt32(rw["Bar_resetState"]) > 0)
                                      ?
                                          (ResetProcessingState)Convert.ToInt32(rw["Bar_resetState"])
                                      :
                                      null)
                                  :
                                  null,
                                Bar_stageState = helper_repository.CheckForDBNull(rw["Bar_stageState"])
                                  ?
                                  ((Convert.ToInt32(rw["Bar_stageState"]) > 0)
                                      ?
                                          (Stage)Convert.ToInt32(rw["Bar_stageState"])
                                      :
                                      null)
                                  :
                                  null,
                                Bar_myLastProcessedEventId = helper_repository.CheckForDBNull(rw["Bar_myLastProcessedEventId"]) ? Convert.ToInt32(rw["Bar_myLastProcessedEventId"]) : 0,
                                Bar_myLastExternalEventTimeStamp = helper_repository.CheckForDBNull(rw["Bar_myLastExternalEventTimeStamp"]) ? long.Parse(rw["Bar_myLastExternalEventTimeStamp"].ToString()) : 0,
                                Bar_myIsInHhuRefillMode = helper_repository.CheckForDBNull(rw["Bar_myIsInHhuRefillMode"])
                                  ?
                                  ((Convert.ToInt32(rw["Bar_myIsInHhuRefillMode"]) == 1)
                                      ?
                                          true
                                      :
                                      false)
                                  :
                                  false,
                                Bar_status = helper_repository.CheckForDBNull(rw["Bar_status"])
                                  ?
                                  ((Convert.ToInt32(rw["Bar_status"]) > 0)
                                      ?
                                          (BarStatus)Convert.ToInt32(rw["Bar_status"])
                                      :
                                      null)
                                  :
                                  null,
                                Bar_myEventBaseTimeTicks = helper_repository.CheckForDBNull(rw["Bar_myEventBaseTimeTicks"]) ? Convert.ToInt32(rw["Bar_myEventBaseTimeTicks"]) : 0,
                                Bar_myEventBaseTimeMillis = helper_repository.CheckForDBNull(rw["Bar_myEventBaseTimeMillis"]) ? long.Parse(rw["Bar_myEventBaseTimeMillis"].ToString()) : 0,
                                Bar_myIsEthernetCapable = helper_repository.CheckForDBNull(rw["Bar_myIsEthernetCapable"])
                                  ?
                                  ((Convert.ToInt32(rw["Bar_myIsEthernetCapable"]) == 1)
                                      ?
                                          true
                                      :
                                      false)
                                  :
                                  false,
                                Bar_myLockStatus = helper_repository.CheckForDBNull(rw["Bar_myLockStatus"])
                                  ?
                                  ((Convert.ToInt32(rw["Bar_myLockStatus"]) > 0)
                                      ?
                                          (BarLockSts)Convert.ToInt32(rw["Bar_myLockStatus"])
                                      :
                                      null)
                                  :
                                  null,
                                Bar_currentRefillType = helper_repository.CheckForDBNull(rw["Bar_currentRefillType"])
                                  ?
                                  ((Convert.ToInt32(rw["Bar_currentRefillType"]) > 0)
                                      ?
                                          (BarRefillType)Convert.ToInt32(rw["Bar_currentRefillType"])
                                      :
                                      null)
                                  :
                                  null,
                                Bar_numRefilled = helper_repository.CheckForDBNull(rw["Bar_numRefilled"]) ? Convert.ToInt32(rw["Bar_numRefilled"]) : 0,
                                Bar_numLeftEmpty = helper_repository.CheckForDBNull(rw["Bar_numLeftEmpty"]) ? Convert.ToInt32(rw["Bar_numLeftEmpty"]) : 0,
                                Bar_unscheduledRefillID = helper_repository.CheckForDBNull(rw["Bar_unscheduledRefillID"]) ? Convert.ToInt32(rw["Bar_unscheduledRefillID"]) : 0,
                                Bar_refillStatus = helper_repository.CheckForDBNull(rw["Bar_refillStatus"]) ? Convert.ToInt32(rw["Bar_refillStatus"]) : 0,
                                Bar_refillReason = helper_repository.CheckForDBNull(rw["Bar_refillReason"])
                                  ?
                                  ((Convert.ToInt32(rw["Bar_refillReason"]) > 0)
                                      ?
                                          (Reason)Convert.ToInt32(rw["Bar_refillReason"])
                                      :
                                      null)
                                  :
                                  null,
                                Bar_refilledBy = helper_repository.CheckForDBNull(rw["Bar_refilledBy"]) ? Convert.ToInt32(rw["Bar_refilledBy"]) : 0,
                                Bar_lastRefilled = helper_repository.CheckForDBNull(rw["Bar_lastRefilled"]) ? Convert.ToDateTime(rw["Bar_lastRefilled"]) : helper_repository.datetimedefault(),
                                Bar_barType = helper_repository.CheckForDBNull(rw["Bar_barType"]) ? Convert.ToString(rw["Bar_barType"]) : "",
                                Bar_parentRoom = rmOps.GetIndividualRoomDtls_new(new Room_new { RoomId = rmOps.GetAllRoomInfo_new().Single(s => s.RC_RmBarId ==( helper_repository.CheckForDBNull(rw["Bar_barId"]) ? Convert.ToString(rw["Bar_barId"]) : "")).RoomId}),
                                ErrorDesc = "0|Success"
                            }).ToList();
             }
             catch (Exception execp)
             {
                 S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                 DataSet dstDB = new();
                 dstDB = ErrorPublish.ErrorPublish(execp, "Internal Server Error -  GetBarDetailsByBarID", this.GetType().Name);
                 rLstBar = new List<Bar> { new Bar { ErrorDesc = "-1 | Internal Server Error -  GetBarDetailsByBarID" } };
             }
             return rLstBar;
         }*/

        /// <summary>
        /// GP - 04/27/2023 - Gets List of Bar info  from datatable
        /// </summary>
        /// <param name="pDataTbl"></param>
        /// <returns>[List<Bar>] - Gets List of Bar info from datatable</returns>
        private List<Bar> GetBarDetailsForStg(DataTable pDataTbl)
        {
            List<Bar> rLstBar = new();

            try
            {
                DataTable dt = pDataTbl.AsEnumerable()
                                    .GroupBy(r => new { Barid = r["Barid"] })
                                    .Select(g => g.OrderBy(r => r["Barid"]).First())
                                     .CopyToDataTable();



                rLstBar = (from rw in dt.AsEnumerable()
                           select new Bar
                           {
                               Barid = helper_repository.CheckForDBNull(rw["Barid"]) ? Convert.ToInt32(rw["Barid"]) : 0,
                               Bar_barId = helper_repository.CheckForDBNull(rw["Bar_barId"]) ? Convert.ToString(rw["Bar_barId"]) : "",
                               Bar_ipAddress = helper_repository.CheckForDBNull(rw["Bar_ipAddress"]) ? Convert.ToString(rw["Bar_ipAddress"]) : "",
                               BarModel_Name = helper_repository.CheckForDBNull(rw["Bar_model"]) ? Convert.ToString(rw["Bar_model"]) : "",
                               Bar_lastResetTime = helper_repository.CheckForDBNull(rw["Bar_lastResetTime"]) ? Convert.ToDateTime(rw["Bar_lastResetTime"]) : helper_repository.datetimedefault(),
                               Bar_resetState = helper_repository.CheckForDBNull(rw["Bar_resetState"])
                                 ?
                                 ((Convert.ToInt32(rw["Bar_resetState"]) > 0)
                                     ?
                                         (ResetProcessingState)Convert.ToInt32(rw["Bar_resetState"])
                                     :
                                     null)
                                 :
                                 null,
                               Bar_stageState = helper_repository.CheckForDBNull(rw["Bar_stageState"])
                                 ?
                                 ((Convert.ToInt32(rw["Bar_stageState"]) > 0)
                                     ?
                                         (Stage)Convert.ToInt32(rw["Bar_stageState"])
                                     :
                                     null)
                                 :
                                 null,
                               Bar_myLastProcessedEventId = helper_repository.CheckForDBNull(rw["Bar_myLastProcessedEventId"]) ? Convert.ToInt32(rw["Bar_myLastProcessedEventId"]) : 0,
                               Bar_myLstSalePrcsdEvntId = helper_repository.CheckForDBNull(rw["Bar_myLstSalePrcsdEvntId"]) ? Convert.ToInt32(rw["Bar_myLstSalePrcsdEvntId"]) : 0,
                               Bar_myLastExternalEventTimeStamp = helper_repository.CheckForDBNull(rw["Bar_myLastExternalEventTimeStamp"]) ? long.Parse(rw["Bar_myLastExternalEventTimeStamp"].ToString()) : 0,
                               Bar_myIsInHhuRefillMode = helper_repository.CheckForDBNull(rw["Bar_myIsInHhuRefillMode"])
                                 ?
                                 ((Convert.ToInt32(rw["Bar_myIsInHhuRefillMode"]) == 1)
                                     ?
                                         true
                                     :
                                     false)
                                 :
                                 false,
                               Bar_status = helper_repository.CheckForDBNull(rw["Bar_status"])
                                 ?
                                 ((Convert.ToInt32(rw["Bar_status"]) > 0)
                                     ?
                                         (BarStatus)Convert.ToInt32(rw["Bar_status"])
                                     :
                                     null)
                                 :
                                 null,
                               Bar_myEventBaseTimeTicks = helper_repository.CheckForDBNull(rw["Bar_myEventBaseTimeTicks"]) ? Convert.ToInt32(rw["Bar_myEventBaseTimeTicks"]) : 0,
                               Bar_myEventBaseTimeMillis = helper_repository.CheckForDBNull(rw["Bar_myEventBaseTimeMillis"]) ? long.Parse(rw["Bar_myEventBaseTimeMillis"].ToString()) : 0,
                               Bar_myIsEthernetCapable = helper_repository.CheckForDBNull(rw["Bar_myIsEthernetCapable"])
                                 ?
                                 ((Convert.ToInt32(rw["Bar_myIsEthernetCapable"]) == 1)
                                     ?
                                         true
                                     :
                                     false)
                                 :
                                 false,
                               Bar_myLockStatus = helper_repository.CheckForDBNull(rw["Bar_myLockStatus"])
                                 ?
                                 ((Convert.ToInt32(rw["Bar_myLockStatus"]) > 0)
                                     ?
                                         (BarLockSts)Convert.ToInt32(rw["Bar_myLockStatus"])
                                     :
                                     null)
                                 :
                                 null,
                               Bar_currentRefillType = helper_repository.CheckForDBNull(rw["Bar_currentRefillType"])
                                 ?
                                 ((Convert.ToInt32(rw["Bar_currentRefillType"]) > 0)
                                     ?
                                         (BarRefillType)Convert.ToInt32(rw["Bar_currentRefillType"])
                                     :
                                     null)
                                 :
                                 null,
                               Bar_numRefilled = helper_repository.CheckForDBNull(rw["Bar_numRefilled"]) ? Convert.ToInt32(rw["Bar_numRefilled"]) : 0,
                               Bar_numLeftEmpty = helper_repository.CheckForDBNull(rw["Bar_numLeftEmpty"]) ? Convert.ToInt32(rw["Bar_numLeftEmpty"]) : 0,
                               Bar_unscheduledRefillID = helper_repository.CheckForDBNull(rw["Bar_unscheduledRefillID"]) ? Convert.ToInt32(rw["Bar_unscheduledRefillID"]) : 0,
                               Bar_refillStatus = helper_repository.CheckForDBNull(rw["Bar_refillStatus"]) ? Convert.ToInt32(rw["Bar_refillStatus"]) : 0,
                               Bar_refillReason = helper_repository.CheckForDBNull(rw["Bar_refillReason"])
                                 ?
                                 ((Convert.ToInt32(rw["Bar_refillReason"]) > 0)
                                     ?
                                         (Reason)Convert.ToInt32(rw["Bar_refillReason"])
                                     :
                                     null)
                                 :
                                 null,
                               Bar_refilledBy = helper_repository.CheckForDBNull(rw["Bar_refilledBy"]) ? Convert.ToInt32(rw["Bar_refilledBy"]) : 0,
                               Bar_lastRefilled = helper_repository.CheckForDBNull(rw["Bar_lastRefilled"]) ? Convert.ToDateTime(rw["Bar_lastRefilled"]) : helper_repository.datetimedefault(),
                               Bar_barType = helper_repository.CheckForDBNull(rw["Bar_barType"]) ? Convert.ToString(rw["Bar_barType"]) : "",
                               Bar_RmBar_BarModelID = helper_repository.CheckForDBNull(rw["Bar_RmBar_BarModelID"]) ? Convert.ToInt32(rw["Bar_RmBar_BarModelID"]) : 0,
                               Bar_RmMenu_MenuId = helper_repository.CheckForDBNull(rw["Bar_RmMenu_MenuId"]) ? Convert.ToInt32(rw["Bar_RmMenu_MenuId"]) : 0,
                               Bar_DeviceID = helper_repository.CheckForDBNull(rw["Bar_DeviceID"]) ? Convert.ToInt32(rw["Bar_DeviceID"]) : 0,
                               Bar_RmMenu_Sts = helper_repository.CheckForDBNull(rw["Bar_RmMenu_Sts"]) ? Convert.ToByte(rw["Bar_RmMenu_Sts"]) : (byte)0,
                               Bar_RmMenu_PrfmMenuChng = helper_repository.CheckForDBNull(rw["Bar_RmMenu_PrfmMenuChng"]) ? Convert.ToByte(rw["Bar_RmMenu_PrfmMenuChng"]) : (byte)0,
                               Bar_DesiredMenuID = helper_repository.CheckForDBNull(rw["Bar_DesiredMenuID"]) ? Convert.ToInt32(rw["Bar_DesiredMenuID"]) : 0,

                               //SMR - 12/19/2025 - MS-1273 Incorrect Lock Behavior for Bars During Manual Checkout from Inspect Mode
                               Bar_isInInspectMode = (helper_repository.CheckForDBNull(rw["inspectMode"]) ? (byte)1 : (byte)0),

                               /*Bar_problems = new List<BarProblems>{ new BarProblems() { BarPrblm_Reason = helper_repository.CheckForDBNull(rw["BarPrblm_Reason"])
                                 ?
                                 ((Convert.ToInt32(rw["BarPrblm_Reason"]) > 0)
                                     ?
                                         (Problem)Convert.ToInt32(rw["BarPrblm_Reason"])
                                     :
                                     null)
                                 :
                                 null }},
                               Bar_problems_str = new List<string>{ helper_repository.CheckForDBNull(rw["BarPrblm_Reason"]) ? ((Convert.ToInt32(rw["BarPrblm_Reason"]) > 0)
                                  ?
                                   Enum.GetName(typeof(Problem), (Convert.ToInt32(rw["BarPrblm_Reason"])))
                                 :
                                   "")
                                 :
                                   ""   },*/
                               Bar_problems = GetBarProblems(pDataTbl, helper_repository.CheckForDBNull(rw["Barid"]) ? Convert.ToInt32(rw["Barid"]) : 0),



                               Bar_parentRoom = GetParentRoomInfo(rw),
                               ErrorDesc = "0|Success"
                           }).ToList();
            }
            catch (Exception execp)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(execp, "Internal Server Error -  GetBarDetailsForStg", this.GetType().Name);
                rLstBar = new List<Bar> { new Bar { ErrorDesc = "-1 | Internal Server Error -  GetBarDetailsForStg" } };
            }
            return rLstBar;
        }

        /// <summary>
        /// GP - 04/27/2023 - Get Parent room info for each row
        /// SMR -   07/29/2024 - Get RmPms_NoPost flag
        /// </summary>
        /// <param name="rw"></param>
        /// <returns>[Room_new] - Gets Room info from datarow</returns>
        private Room_new GetParentRoomInfo(DataRow rw)
        {
            Room_new r = new();
            if (helper_repository.CheckForDBNull(rw["RoomID"]))
            {
                r.RoomId = helper_repository.CheckForDBNull(rw["RoomID"]) ? Convert.ToInt32(rw["RoomID"]) : 0;
                r.RoomNumber = helper_repository.CheckForDBNull(rw["Room_Number"]) ? Convert.ToString(rw["Room_Number"]) : "";
                r.RmNoofBar = helper_repository.CheckForDBNull(rw["Room_NoOfBar"]) ? Convert.ToInt32(rw["Room_NoOfBar"]) : 0;
                //r.RoomSetID = helper_repository.CheckForDBNull(rw["RoomSetID"]) ? Convert.ToInt32(rw["RoomSetID"]) : 0;
                //r.RoomSet_Name = helper_repository.CheckForDBNull(rw["RoomSet_Name"]) ? Convert.ToString(rw["RoomSet_Name"]) : "";
                if (helper_repository.CheckForDBNull(rw["RmPmsId"]))
                {
                    r.PmsInfo = new RoomPmsInfo
                    {
                        RmPmsId = helper_repository.CheckForDBNull(rw["RmPmsId"]) ? Convert.ToInt32(rw["RmPmsId"]) : 0,
                        RmPms_PmsId = helper_repository.CheckForDBNull(rw["RmPms_PmsId"]) ? Convert.ToInt32(rw["RmPms_PmsId"]) : 0,
                        RmPms_GuestNm = helper_repository.CheckForDBNull(rw["RmPms_GuestNm"]) ? Convert.ToString(rw["RmPms_GuestNm"]) : "",
                        RmPms_NoOfGuest = helper_repository.CheckForDBNull(rw["RmPms_NoOfGuest"]) ? Convert.ToInt32(rw["RmPms_NoOfGuest"]) : 0,
                        RmPms_AccNo = helper_repository.CheckForDBNull(rw["RmPms_AccNo"]) ? Convert.ToString(rw["RmPms_AccNo"]) : "",
                        RmPms_CheckIn = helper_repository.CheckForDBNull(rw["RmPms_CheckIn"]) ? Convert.ToDateTime(rw["RmPms_CheckIn"]) : helper_repository.datetimedefault(),
                        RmPms_CheckOut = helper_repository.CheckForDBNull(rw["RmPms_CheckOut"]) ? Convert.ToDateTime(rw["RmPms_CheckOut"]) : helper_repository.datetimedefault(),
                        RmPms_Sts = helper_repository.CheckForDBNull(rw["RmPms_Sts"]) ? Convert.ToByte(rw["RmPms_Sts"]) : (byte)19,
                        RmPms_NoPost = helper_repository.CheckForDBNull(rw["RmPms_NoPost"]) ? Convert.ToByte(rw["RmPms_NoPost"]) : (byte)0,
                        ErrorDesc = "0 | Success"
                    };
                    r.RoomSts = r.PmsInfo.RmPms_Sts;
                }
                else
                {
                    r.PmsInfo = null;
                }
                r.ErrorDesc = " 0 | Success";
            }
            else
            {
                r = null;
            }
            return r;
        }

        /// <summary>
        /// SMR  - 05/01/2023 - save bar info
        /// SMR - 12/14/2023 - MS-85 - changed default reset state from Waiting_for_reset to Not_Processing_reset
        /// </summary>
        /// <param name="pBar"></param>
        /// <returns>[Comretvalues] -  Gets successful or fail message when updated or inserted</returns>
        public Comretvalues SaveBarInfo(Bar pBar)
        {
            Comretvalues cmrt = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            try
            {
                dictionputassvar.Add("int_Barid", (int)DataTypeId.Int);
                dictionputassvar.Add("var_Bar_barId", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_Bar_ipAddress", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_Bar_model", (int)DataTypeId.VarChar);
                dictionputassvar.Add("dt_Bar_lastResetTime", (int)DataTypeId.DateTime);
                dictionputassvar.Add("ty_Bar_resetState", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("ty_Bar_stageState", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("int_Bar_myLastProcessedEventId", (int)DataTypeId.Int);
                dictionputassvar.Add("bg_Bar_myLastExternalEventTimeStamp", (int)DataTypeId.BigInt);
                dictionputassvar.Add("ty_Bar_myIsInHhuRefillMode", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("ty_Bar_status", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("bg_Bar_myEventBaseTimeTicks", (int)DataTypeId.BigInt);
                dictionputassvar.Add("bg_Bar_myEventBaseTimeMillis", (int)DataTypeId.BigInt);
                dictionputassvar.Add("ty_Bar_myIsEthernetCapable", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("ty_Bar_myLockStatus", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("ty_Bar_currentRefillType", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("int_Bar_numRefilled", (int)DataTypeId.Int);
                dictionputassvar.Add("int_Bar_numLeftEmpty", (int)DataTypeId.Int);
                dictionputassvar.Add("int_Bar_unscheduledRefillID", (int)DataTypeId.Int);
                dictionputassvar.Add("ty_Bar_refillStatus", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("ty_Bar_refillReason", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("int_Bar_refilledBy", (int)DataTypeId.Int);
                dictionputassvar.Add("dt_Bar_lastRefilled", (int)DataTypeId.DateTime);
                dictionputassvar.Add("var_Bar_barType", (int)DataTypeId.VarChar);
                dictionputassvar.Add("int_LstSalePrcsId", (int)DataTypeId.Int);

                strbuild.Append("1" + helper_repository.colsep + pBar.Barid + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + pBar.Bar_barId + helper_repository.colsep);
                strbuild.Append("3" + helper_repository.colsep + pBar.Bar_ipAddress + helper_repository.colsep);
                strbuild.Append("4" + helper_repository.colsep + pBar.BarModel_Name + helper_repository.colsep);
                strbuild.Append("5" + helper_repository.colsep + (String.IsNullOrEmpty(pBar.Bar_lastResetTime.ToString()) ? helper_repository.datetimedefault() : pBar.Bar_lastResetTime) + helper_repository.colsep);
                strbuild.Append("6" + helper_repository.colsep + (pBar.Bar_resetState != null ? (byte)pBar.Bar_resetState.GetValueOrDefault() : (byte)ResetProcessingState.NOT_PROCESSING_RESET) + helper_repository.colsep);
                //strbuild.Append("6" + helper_repository.colsep + 0 + helper_repository.colsep);
                strbuild.Append("7" + helper_repository.colsep + (pBar.Bar_stageState != null ? (byte)pBar.Bar_stageState.GetValueOrDefault() : (byte)Stage.UNTESTED) + helper_repository.colsep);
                //strbuild.Append("7" + helper_repository.colsep + 0 + helper_repository.colsep);
                strbuild.Append("8" + helper_repository.colsep + pBar.Bar_myLastProcessedEventId + helper_repository.colsep);
                strbuild.Append("9" + helper_repository.colsep + pBar.Bar_myLastExternalEventTimeStamp + helper_repository.colsep);
                strbuild.Append("10" + helper_repository.colsep + (pBar.Bar_myIsInHhuRefillMode ? (byte)1 : (byte)2) + helper_repository.colsep);

                strbuild.Append("11" + helper_repository.colsep + (pBar.Bar_status != null ? (byte)pBar.Bar_status.GetValueOrDefault() : (byte)BarStatus.NONE) + helper_repository.colsep);

                strbuild.Append("12" + helper_repository.colsep + (long)pBar.Bar_myEventBaseTimeTicks + helper_repository.colsep);
                strbuild.Append("13" + helper_repository.colsep + pBar.Bar_myEventBaseTimeMillis + helper_repository.colsep);
                strbuild.Append("14" + helper_repository.colsep + (pBar.Bar_myIsEthernetCapable ? (byte)1 : (byte)2) + helper_repository.colsep);

                strbuild.Append("15" + helper_repository.colsep + (pBar.Bar_myLockStatus != null ? (byte)pBar.Bar_myLockStatus.GetValueOrDefault() : (byte)BarLockSts.UNLOCKED) + helper_repository.colsep);

                strbuild.Append("16" + helper_repository.colsep + (pBar.Bar_currentRefillType != null ? (byte)pBar.Bar_currentRefillType.GetValueOrDefault() : (byte)BarRefillType.NONE) + helper_repository.colsep);
                //strbuild.Append("16" + helper_repository.colsep + 0 + helper_repository.colsep);
                strbuild.Append("17" + helper_repository.colsep + pBar.Bar_numRefilled + helper_repository.colsep);
                strbuild.Append("18" + helper_repository.colsep + pBar.Bar_numLeftEmpty + helper_repository.colsep);
                strbuild.Append("19" + helper_repository.colsep + pBar.Bar_unscheduledRefillID + helper_repository.colsep);
                strbuild.Append("20" + helper_repository.colsep + /* Convert.ToInt32(pBar.Bar_refillStatus) */ (byte)0 + helper_repository.colsep);
                strbuild.Append("21" + helper_repository.colsep + (pBar.Bar_refillReason != null ? (byte)pBar.Bar_refillReason.GetValueOrDefault() : (byte)Reason.BAR_NOT_RELEASED) + helper_repository.colsep);
                //strbuild.Append("21" + helper_repository.colsep + 0 + helper_repository.colsep);
                strbuild.Append("22" + helper_repository.colsep + pBar.Bar_refilledBy + helper_repository.colsep);
                strbuild.Append("23" + helper_repository.colsep + (String.IsNullOrEmpty(pBar.Bar_lastRefilled.ToString()) ? helper_repository.datetimedefault() : pBar.Bar_lastRefilled) + helper_repository.colsep);
                strbuild.Append("24" + helper_repository.colsep + pBar.Bar_barType + helper_repository.colsep);
                strbuild.Append("25" + helper_repository.colsep + pBar.Bar_myLstSalePrcsdEvntId);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.Bar_Save", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() != "0")
                    {
                        //S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                        //DataSet dstDB = new();
                        //dstDB = ErrorPublish.ErrorPublish(new Exception(), "[ Bar_Save ] :  Bar Update is Triggered :" + pBar.Bar_stageState.ToString() + " and Bar ID is: " + pBar.Bar_barId, this.GetType().Name);
                        /*To stop updating the same talbe twice -- call another SP which does the update*/
                        //Comretvalues cmrt2 = UpdateBarEmptyIpAddress(pBar);

                        cmrt = new Comretvalues { Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() };


                    }
                    else
                    {
                        cmrt = new Comretvalues { Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() };
                    }
                }
                else
                {
                    cmrt = new Comretvalues { Comm_ErrorDesc = "-1|Failed" };
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - SaveBarInfo", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = "-1 | Internal Server Error - SaveBarInfo" };
            }
            return cmrt;
        }

        /// <summary>
        /// RD  - 08/04/2024 - Update Bar Empty Address
        /// </summary>
        /// <param name="pBar"></param>
        /// <returns></returns>
        public Comretvalues UpdateBarEmptyIpAddress(Bar pBar)
        {
            Comretvalues cmrt = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            try
            {
                dictionputassvar.Add("int_Barid", (int)DataTypeId.Int);


                strbuild.Append("1" + helper_repository.colsep + pBar.Barid + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + pBar.Bar_ipAddress);


                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.Bar_UpdtEmpIPAddrs", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() != "0")
                    {
                        cmrt = new Comretvalues { Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() };

                    }
                    else
                    {
                        cmrt = new Comretvalues { Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() };
                    }
                }
                else
                {
                    cmrt = new Comretvalues { Comm_ErrorDesc = "-1|Failed" };
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - SaveBarInfo", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = "-1 | Internal Server Error - SaveBarInfo" };
            }
            return cmrt;
        }

        /// <summary>
        /// SMR  - 11/06/2023 - Update Bar Release Info
        /// </summary>
        /// <param name="pBar"></param>
        /// <returns></returns>
        public Comretvalues UpdateBarReleaseInfo(Bar pBar)
        {
            Comretvalues cmrt = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);

            // Helper: treat null or MinValue as "default"
            static bool IsDefault(DateTime? dt) => !dt.HasValue || dt.Value == DateTime.MinValue;
            try
            {
                dictionputassvar.Add("int_Barid", (int)DataTypeId.Int);
                dictionputassvar.Add("ty_Bar_stageState", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("int_Bar_myLastProcessedEventId", (int)DataTypeId.Int);
                dictionputassvar.Add("bg_Bar_myLastExternalEventTimeStamp", (int)DataTypeId.BigInt);
                dictionputassvar.Add("ty_Bar_status", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("ty_Bar_refillReason", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("dt_lastRefilled", (int)DataTypeId.DateTime);

                strbuild.Append("1" + helper_repository.colsep + pBar.Barid + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + (pBar.Bar_stageState != null ? (byte)pBar.Bar_stageState.GetValueOrDefault() : (byte)Stage.UNTESTED) + helper_repository.colsep);
                strbuild.Append("3" + helper_repository.colsep + pBar.Bar_myLastProcessedEventId + helper_repository.colsep);
                strbuild.Append("4" + helper_repository.colsep + pBar.Bar_myLastExternalEventTimeStamp + helper_repository.colsep);
                strbuild.Append("5" + helper_repository.colsep + (pBar.Bar_status != null ? (byte)pBar.Bar_status.GetValueOrDefault() : (byte)BarStatus.NONE) + helper_repository.colsep);
                strbuild.Append("6" + helper_repository.colsep + (pBar.Bar_refillReason != null ? (byte)pBar.Bar_refillReason.GetValueOrDefault() : (byte)Reason.BAR_NOT_RELEASED) + helper_repository.colsep);

                var value = IsDefault(pBar.Bar_lastRefilled)
                    ? helper_repository.datetimedefault()
                    : pBar.Bar_lastRefilled;  // will be a DateTime?

                strbuild.Append("7" + helper_repository.colsep + value);


                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.Bar_UpdateRelease", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() != "0")
                    {
                        cmrt = new Comretvalues { Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() };

                        //S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                        //DataSet dstDB = new();
                        //dstDB = ErrorPublish.ErrorPublish(new Exception(), "[ Bar_UpdateRelease ] :  Bar Update is Triggered :" + pBar.Bar_stageState.ToString() + " and Bar ID is: " + pBar.Bar_barId, this.GetType().Name);

                        if (pBar.Bar_problems != null && pBar.Bar_problems.Count > 0)
                        {
                            foreach (BarProblems barProblems in pBar.Bar_problems)
                            {
                                barProblems.BarPrblm_BarId = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0][0]) ? Convert.ToInt32(dst1.Tables[0].Rows[0][0]) : 0;
                                barProblems.BarPrblm_Bar_Barid = pBar.Bar_barId;
                            }
                            cmrt.Comm_ErrorDesc = cmrt.Comm_ErrorDesc + " | " + SvBarProblems(pBar.Bar_problems).Comm_ErrorDesc;
                        }
                    }
                    else
                    {
                        cmrt = new Comretvalues { Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() };
                    }
                }
                else
                {
                    cmrt = new Comretvalues { Comm_ErrorDesc = "-1|Failed" };
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - SaveBarInfo", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = "-1 | Internal Server Error - SaveBarInfo" };
            }
            return cmrt;
        }

        /// <summary>
        /// SMR  - 18/08/2023 - Update Desired Menu ID for Bar after menu_change event
        /// </summary>
        /// <param name="pBar"></param>
        /// <returns></returns>
        public Comretvalues UpdateDesiredMenuChange(Bar pBar)
        {
            Comretvalues cmrt = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            try
            {
                dictionputassvar.Add("int_Barid", (int)DataTypeId.Int);
                dictionputassvar.Add("int_NewMenuId", (int)DataTypeId.Int);
                dictionputassvar.Add("ty_PrfrmMenuChng", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("ty_RflReason", (int)DataTypeId.TinyInt);

                strbuild.Append("1" + helper_repository.colsep + pBar.Barid + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + pBar.Bar_RmMenu_MenuId + helper_repository.colsep);
                strbuild.Append("3" + helper_repository.colsep + pBar.Bar_RmMenu_PrfmMenuChng + helper_repository.colsep);
                strbuild.Append("4" + helper_repository.colsep + (pBar.Bar_refillReason != null ? (byte)pBar.Bar_refillReason.GetValueOrDefault() : (byte)Reason.BAR_NOT_RELEASED));


                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.Bar_MenuChangeUpdt", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() != "0")
                    {
                        cmrt = new Comretvalues { Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() };

                        //S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                        //DataSet dstDB = new();
                        //dstDB = ErrorPublish.ErrorPublish(new Exception(), "[ Bar_UpdateRelease ] :  Bar Update is Triggered :" + pBar.Bar_stageState.ToString() + " and Bar ID is: " + pBar.Bar_barId, this.GetType().Name);

                        if (pBar.Bar_problems != null && pBar.Bar_problems.Count > 0)
                        {
                            foreach (BarProblems barProblems in pBar.Bar_problems)
                            {
                                barProblems.BarPrblm_BarId = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0][0]) ? Convert.ToInt32(dst1.Tables[0].Rows[0][0]) : 0;
                                barProblems.BarPrblm_Bar_Barid = pBar.Bar_barId;
                            }
                            cmrt.Comm_ErrorDesc = cmrt.Comm_ErrorDesc + " | " + SvBarProblems(pBar.Bar_problems).Comm_ErrorDesc;
                        }
                    }
                    else
                    {
                        cmrt = new Comretvalues { Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() };
                    }
                }
                else
                {
                    cmrt = new Comretvalues { Comm_ErrorDesc = "-1|Failed" };
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - UpdateDesiredMenuChange", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = "-1 | Internal Server Error - UpdateDesiredMenuChange" };
            }
            return cmrt;
        }

        /// <summary>
        /// SMR - 06/01/2023
        /// Fetch the barmodel logical plugin info
        /// 1. get the bar info from bar table based on bar id
        /// 2. fetch the bar model structure from barmodel table based model file name assigned to that bar 
        /// 3. extract all plugin info from barmodel structure JSON and convert to List<BarModelLogicalPlugin>
        /// </summary>
        /// <param name="pBarId"></param>
        /// <returns>
        /// List<BarModelLogicalPlugin>
        /// </returns>
        /*public List<BarModelLogicalPlugin> GetAllLogicalPluginInfoFrBarId(string pBarId)
        {
            List<BarModelLogicalPlugin> rLstLogPlgn = new();
            BarModelOps brMdlOps = new(_appDflts);
            List<BarModel> ListBarMdls = new();
            BarModel rBrMdlObj = new();
            Bar rBarObj = new();
            try
            {
                rBarObj = GetBarDtlsByBarId(new Bar { Bar_barId = pBarId })[0];//get bar info from bar table
                //if bar id and bar model is present only then fetch other info
                if (!String.IsNullOrEmpty(rBarObj.Bar_barId) && !String.IsNullOrEmpty(rBarObj.BarModel_Name))
                {
                    ListBarMdls = brMdlOps.GetBarmodel(new BarModel { BarModelID = 0 });
                    if (ListBarMdls.Count > 0)
                    {
                        //Get the bar model info for the selected bar id
                        rBrMdlObj = (ListBarMdls.Where(w => w.BarModel_Name == rBarObj.BarModel_Name).ToList().Count > 0) ? ListBarMdls.Single(w => w.BarModel_Name == rBarObj.BarModel_Name) : null;

                        if (rBrMdlObj != null)
                        {
                            rLstLogPlgn = brMdlOps.GtBrMdlLglPlgnDt(new BarModelLogicalPlugin { BarModelID = rBrMdlObj.BarModelID });
                            //rLstLogPlgn = brMdlOps.GetAllLogicalPluginInfoFromBarMdlStrc(rBrMdlObj.BarModel_Model, rBrMdlObj.BarModelID);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - GetAllLogicalPluginInfoFromJSON", this.GetType().Name);
                rLstLogPlgn = new List<BarModelLogicalPlugin> { new BarModelLogicalPlugin { ErrorDesc = "Internal Server Error - GetAllLogicalPluginInfoFromJSON" } };
            }
            return rLstLogPlgn;
        }*/
        /// <summary>
        /// GP - 07/06/2023 - Gets List of logical plugin based on bar_barid 
        /// SMR - 05/09/2025 - Using the DBTransact for SP call because it is not necessary to have a rollback feature
        /// </summary>
        /// <param name="pBarId"></param>
        /// <returns>
        /// List<BarModelLogicalPlugin>
        /// </returns>
        public List<BarModelLogicalPlugin> GetAllLogicalPluginInfoFrBarId(string pBarId)
        {
            List<BarModelLogicalPlugin> LstBmlp = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            BarModelOps barModelOps = new(_appDflts);

            try
            {

                dictionputassvar.Add("var_Bar_BarId", (int)DataTypeId.VarChar);

                strbuild.Append("1" + helper_repository.colsep + pBarId);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.GetAllLogicalPluginInfoFrBarId", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        LstBmlp = barModelOps.getBarLogicalPlgnDt(dst1);
                        //LstBmlp = getBarLogicalPlgnDt(dst1);
                    }
                    else
                    {
                        LstBmlp = new List<BarModelLogicalPlugin> { new BarModelLogicalPlugin { ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() } };
                    }
                }
                else
                {
                    LstBmlp = new List<BarModelLogicalPlugin> { new BarModelLogicalPlugin { ErrorDesc = "-1|Failed" } };
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - GetAllLogicalPluginInfoFrBarId", this.GetType().Name);
                LstBmlp = new List<BarModelLogicalPlugin> { new BarModelLogicalPlugin { ErrorDesc = "Internal Server Error - GetAllLogicalPluginInfoFrBarId" } };
            }
            return LstBmlp;
        }

        /*
        public List<BarModelLogicalPlugin> getBarLogicalPlgnDt(DataSet dst1)
        {
            List<BarModelLogicalPlugin> LstBmlp = new();
            DataTable dt = dst1.Tables[0].AsEnumerable().CopyToDataTable();

            BarModelLogicalPlugin barModelLogicalPlugin = new();
            if (dst1.Tables[1].Rows.Count > 0)
            {
                if (dst1.Tables[1].Rows[0][0].ToString() == "0")
                {
                    DataRow r = dst1.Tables[1].Rows[0];

                    barModelLogicalPlugin = new()
                    {
                        BarLogPlgnId = helper_repository.CheckForDBNull(r["BarLogPlgnId"]) ? Convert.ToInt32(r["BarLogPlgnId"]) : 0,
                        BarLogPlgn_PluginType = helper_repository.CheckForDBNull(r["BarLogPlgn_PluginType"]) ? Convert.ToString(r["BarLogPlgn_PluginType"]) : "",
                        BarLogPlgn_UnitIndex = helper_repository.CheckForDBNull(r["BarLogPlgn_UnitIndex"]) ? Convert.ToInt32(r["BarLogPlgn_UnitIndex"]) : 0,
                        BarLogPlgn_Name = helper_repository.CheckForDBNull(r["BarLogPlgn_Name"]) ? Convert.ToString(r["BarLogPlgn_Name"]) : "",
                        BarLogPlgn_GipN = helper_repository.CheckForDBNull(r["BarLogPlgn_GipN"]) ? Convert.ToInt32(r["BarLogPlgn_GipN"]) : 0,
                        BarLogPlgn_GipAddr = helper_repository.CheckForDBNull(r["BarLogPlgn_GipAddr"]) ? Convert.ToInt32(r["BarLogPlgn_GipAddr"]) : 0,
                        BarLogPgn_Depth = helper_repository.CheckForDBNull(r["BarLogPgn_Depth"]) ? Convert.ToInt32(r["BarLogPgn_Depth"]) : 0,
                        BarLogPgn_Width = helper_repository.CheckForDBNull(r["BarLogPgn_Width"]) ? Convert.ToInt32(r["BarLogPgn_Width"]) : 0,
                        BarModel_Name = helper_repository.CheckForDBNull(r["BarModel_Name"]) ? Convert.ToString(r["BarModel_Name"]) : "",
                        BarModelID = helper_repository.CheckForDBNull(r["BarLogPlgn_BarModelId"]) ? Convert.ToInt32(r["BarLogPlgn_BarModelId"]) : 0,
                        BarLogPgn_LastUptd = helper_repository.CheckForDBNull(r["BarLogPgn_LastUptd"]) ? Convert.ToDateTime(r["BarLogPgn_LastUptd"]) : helper_repository.datetimedefault(),
                        BarLogPlgn_DescnfgID = helper_repository.CheckForDBNull(r["BarLogPlgn_DescnfgID"]) ? Convert.ToInt32(r["BarLogPlgn_DescnfgID"]) : 0,
                        ErrorDesc = "0|Success"
                    };
                    
                }
            }

            LstBmlp = (from r in dt.AsEnumerable()
                       select new BarModelLogicalPlugin
                       {
                           BarLogPlgnId = helper_repository.CheckForDBNull(r["BarLogPlgnId"]) ? Convert.ToInt32(r["BarLogPlgnId"]) : 0,
                           BarLogPlgn_PluginType = helper_repository.CheckForDBNull(r["BarLogPlgn_PluginType"]) ? Convert.ToString(r["BarLogPlgn_PluginType"]) : "",
                           BarLogPlgn_UnitIndex = helper_repository.CheckForDBNull(r["BarLogPlgn_UnitIndex"]) ? Convert.ToInt32(r["BarLogPlgn_UnitIndex"]) : 0,
                           BarLogPlgn_Name = helper_repository.CheckForDBNull(r["BarLogPlgn_Name"]) ? Convert.ToString(r["BarLogPlgn_Name"]) : "",
                           BarLogPlgn_GipN = helper_repository.CheckForDBNull(r["BarLogPlgn_GipN"]) ? Convert.ToInt32(r["BarLogPlgn_GipN"]) : 0,
                           BarLogPlgn_GipAddr = helper_repository.CheckForDBNull(r["BarLogPlgn_GipAddr"]) ? Convert.ToInt32(r["BarLogPlgn_GipAddr"]) : 0,
                           BarLogPgn_Depth = helper_repository.CheckForDBNull(r["BarLogPgn_Depth"]) ? Convert.ToInt32(r["BarLogPgn_Depth"]) : 0,
                           BarLogPgn_Width = helper_repository.CheckForDBNull(r["BarLogPgn_Width"]) ? Convert.ToInt32(r["BarLogPgn_Width"]) : 0,
                           BarModel_Name = helper_repository.CheckForDBNull(r["BarModel_Name"]) ? Convert.ToString(r["BarModel_Name"]) : "",
                           BarModelID = helper_repository.CheckForDBNull(r["BarLogPlgn_BarModelId"]) ? Convert.ToInt32(r["BarLogPlgn_BarModelId"]) : 0,
                           BarLogPgn_LastUptd = helper_repository.CheckForDBNull(r["BarLogPgn_LastUptd"]) ? Convert.ToDateTime(r["BarLogPgn_LastUptd"]) : helper_repository.datetimedefault(),
                           BarLogPlgn_DescnfgID = helper_repository.CheckForDBNull(r["BarLogPlgn_DescnfgID"]) ? Convert.ToInt32(r["BarLogPlgn_DescnfgID"]) : 0,
                           BarMdl_ChildObj = barModelLogicalPlugin,
                           ErrorDesc = "0|Success"
                       }).ToList();
            return LstBmlp;
        }
        */

        /// <summary>
        /// retrieves logical plugin information associated with a given BarId from a database. It interacts with a MySQL database using a stored procedure, processes the results, and returns a BarModelLogicalPlugin object. The method also handles errors by logging them and returning an appropriate error description if something goes wrong during the process.
        /// </summary>
        /// <param name="pBarId"></param>
        /// <returns></returns>
        public BarModelLogicalPlugin GetLogicalPluginInfoofWiorXFrBarId(string pBarId)
        {
            BarModelLogicalPlugin Bmlp = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            BarModelOps barModelOps = new(_appDflts);

            try
            {

                dictionputassvar.Add("var_Bar_BarId", (int)DataTypeId.VarChar);

                strbuild.Append("1" + helper_repository.colsep + pBarId);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.GetWiXportLogicalPluginInfoFrBarId", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        Bmlp = barModelOps.getBarLogicalPlgnDt(dst1)[0];

                    }
                    else
                    {
                        Bmlp = new BarModelLogicalPlugin { ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() };
                    }
                }
                else
                {
                    Bmlp = new BarModelLogicalPlugin { ErrorDesc = "-1|Failed" };
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - GetLogicalPluginInfoofWiorXFrBarId", this.GetType().Name);
                Bmlp = new BarModelLogicalPlugin { ErrorDesc = "Internal Server Error - GetLogicalPluginInfoofWiorXFrBarId" };
            }
            return Bmlp;
        }

        //GP
        /*private BarModelLogicalPlugin getBarLogicalPlgnDtWiX(DataSet dst1)
        {
            BarModelLogicalPlugin barModelLogicalPlugin = new();
            DataTable dt = dst1.Tables[0].AsEnumerable().CopyToDataTable();

            
                    DataRow r = dt.Rows[0];

                    barModelLogicalPlugin = new BarModelLogicalPlugin()
                    {
                        BarLogPlgnId = helper_repository.CheckForDBNull(r["BarLogPlgnId"]) ? Convert.ToInt32(r["BarLogPlgnId"]) : 0,
                        BarLogPlgn_PluginType = helper_repository.CheckForDBNull(r["BarLogPlgn_PluginType"]) ? Convert.ToString(r["BarLogPlgn_PluginType"]) : "",
                        BarLogPlgn_UnitIndex = helper_repository.CheckForDBNull(r["BarLogPlgn_UnitIndex"]) ? Convert.ToInt32(r["BarLogPlgn_UnitIndex"]) : 0,
                        BarLogPlgn_Name = helper_repository.CheckForDBNull(r["BarLogPlgn_Name"]) ? Convert.ToString(r["BarLogPlgn_Name"]) : "",
                        BarLogPlgn_GipN = helper_repository.CheckForDBNull(r["BarLogPlgn_GipN"]) ? Convert.ToInt32(r["BarLogPlgn_GipN"]) : 0,
                        BarLogPlgn_GipAddr = helper_repository.CheckForDBNull(r["BarLogPlgn_GipAddr"]) ? Convert.ToInt32(r["BarLogPlgn_GipAddr"]) : 0,
                        BarLogPgn_Depth = helper_repository.CheckForDBNull(r["BarLogPgn_Depth"]) ? Convert.ToInt32(r["BarLogPgn_Depth"]) : 0,
                        BarLogPgn_Width = helper_repository.CheckForDBNull(r["BarLogPgn_Width"]) ? Convert.ToInt32(r["BarLogPgn_Width"]) : 0,
                        BarModel_Name = helper_repository.CheckForDBNull(r["BarModel_Name"]) ? Convert.ToString(r["BarModel_Name"]) : "",
                        BarModelID = helper_repository.CheckForDBNull(r["BarLogPlgn_BarModelId"]) ? Convert.ToInt32(r["BarLogPlgn_BarModelId"]) : 0,
                        BarLogPgn_LastUptd = helper_repository.CheckForDBNull(r["BarLogPgn_LastUptd"]) ? Convert.ToDateTime(r["BarLogPgn_LastUptd"]) : helper_repository.datetimedefault(),
                        BarLogPlgn_DescnfgID = helper_repository.CheckForDBNull(r["BarLogPlgn_DescnfgID"]) ? Convert.ToInt32(r["BarLogPlgn_DescnfgID"]) : 0,
                        ErrorDesc = "0|Success"
                    };

                
            

            
            return barModelLogicalPlugin;
        }
        */


        /// <summary>
        /// SMR - 06/01/2023
        /// Fetch the barmodel logical plugin info
        /// 1. get the bar info from bar table based on bar id
        /// 2. fetch the bar model structure from barmodel table based model file name assigned to that bar 
        /// 3. extract all plugin info from barmodel structure JSON and convert to List<BarModelLogicalPlugin>
        /// GP - 07/06/2023 - Gets each logical plugin based on bar_barid, BarLogPlgn_GipN and BarLogPlgn_GipAddr
        /// SMR - 05/09/2025 - Using the DBTransact for SP call because it is not necessary to have a rollback feature
        /// </summary>
        /// <param name="pBarId"></param>
        /// <param name="int_BarLogPlgn_GipN"></param>
        /// <param name="int_BarLogPlgn_GipAddr"></param>
        /// <returns> BarModelLogicalPlugin </returns>
        public BarModelLogicalPlugin GetLogicalPluginInfoFrBarId(string pBarId, int int_BarLogPlgn_GipN, int int_BarLogPlgn_GipAddr)
        {
            BarModelLogicalPlugin barModelLogicalPlugin = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);

            try
            {

                dictionputassvar.Add("var_Bar_BarId", (int)DataTypeId.VarChar);
                dictionputassvar.Add("int_BarLogPlgn_GipN", (int)DataTypeId.Int);
                dictionputassvar.Add("int_BarLogPlgn_GipAddr", (int)DataTypeId.Int);

                strbuild.Append("1" + helper_repository.colsep + pBarId + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + int_BarLogPlgn_GipN + helper_repository.colsep);
                strbuild.Append("3" + helper_repository.colsep + int_BarLogPlgn_GipAddr);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.GetLogicalPluginInfoFrBarId", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        DataRow r = dst1.Tables[0].Rows[0];
                        barModelLogicalPlugin = new()
                        {
                            BarLogPlgnId = helper_repository.CheckForDBNull(r["BarLogPlgnId"]) ? Convert.ToInt32(r["BarLogPlgnId"]) : 0,
                            BarLogPlgn_PluginType = helper_repository.CheckForDBNull(r["BarLogPlgn_PluginType"]) ? Convert.ToString(r["BarLogPlgn_PluginType"]) : "",
                            BarLogPlgn_UnitIndex = helper_repository.CheckForDBNull(r["BarLogPlgn_UnitIndex"]) ? Convert.ToInt32(r["BarLogPlgn_UnitIndex"]) : 0,
                            BarLogPlgn_Name = helper_repository.CheckForDBNull(r["BarLogPlgn_Name"]) ? Convert.ToString(r["BarLogPlgn_Name"]) : "",
                            BarLogPlgn_GipN = helper_repository.CheckForDBNull(r["BarLogPlgn_GipN"]) ? Convert.ToInt32(r["BarLogPlgn_GipN"]) : 0,
                            BarLogPlgn_GipAddr = helper_repository.CheckForDBNull(r["BarLogPlgn_GipAddr"]) ? Convert.ToInt32(r["BarLogPlgn_GipAddr"]) : 0,
                            BarLogPgn_Depth = helper_repository.CheckForDBNull(r["BarLogPgn_Depth"]) ? Convert.ToInt32(r["BarLogPgn_Depth"]) : 0,
                            BarLogPgn_Width = helper_repository.CheckForDBNull(r["BarLogPgn_Width"]) ? Convert.ToInt32(r["BarLogPgn_Width"]) : 0,
                            BarModel_Name = helper_repository.CheckForDBNull(r["BarModel_Name"]) ? Convert.ToString(r["BarModel_Name"]) : "",
                            BarModelID = helper_repository.CheckForDBNull(r["BarLogPlgn_BarModelId"]) ? Convert.ToInt32(r["BarLogPlgn_BarModelId"]) : 0,
                            BarLogPgn_LastUptd = helper_repository.CheckForDBNull(r["BarLogPgn_LastUptd"]) ? Convert.ToDateTime(r["BarLogPgn_LastUptd"]) : helper_repository.datetimedefault(),
                            BarLogPlgn_DescnfgID = helper_repository.CheckForDBNull(r["BarLogPlgn_DescnfgID"]) ? Convert.ToInt32(r["BarLogPlgn_DescnfgID"]) : 0,
                            ErrorDesc = "0|Success"
                        };
                    }
                    else
                    {
                        barModelLogicalPlugin = new BarModelLogicalPlugin { ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() };
                    }
                }
                else
                {
                    barModelLogicalPlugin = new BarModelLogicalPlugin { ErrorDesc = "-1|Failed" };
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - GetLogicalPluginInfoFrBarId", this.GetType().Name);
                barModelLogicalPlugin = new BarModelLogicalPlugin { ErrorDesc = "Internal Server Error - GetLogicalPluginInfoFrBarId" };
            }
            return barModelLogicalPlugin;
        }

        public List<BarModelLogicalPlugin> GetAllLogicalPluginInfoFromJSON_Old(string pBarId)
        {
            List<BarModelLogicalPlugin> rLstLogPlgn = new();
            string barmodeljson = "{\"Lstessntlconfg\": [{\"EsscnfgID\": 0, \"EssplgnDesc\": null, \"Esscnfg_Desc\": \"DirectCommPlugin\", \"Esscnfg_EssplgnID\": 1, \"Esscnfg_BarModelID\": 0, \"Lstessplgndtlsdtls\": [{\"EssplgnDesc\": \"hostCommTimeout\", \"EssplgnDtlsID\": 0, \"EssplgnDtls_Val\": \"200\", \"EssplgnDtls_EsscnfgID\": 1, \"EssplgnDtls_BarModelID\": 0}, {\"EssplgnDesc\": \"directConnectTime\", \"EssplgnDtlsID\": 0, \"EssplgnDtls_Val\": \"30\", \"EssplgnDtls_EsscnfgID\": 2, \"EssplgnDtls_BarModelID\": 0}]}, {\"EsscnfgID\": 0, \"EssplgnDesc\": null, \"Esscnfg_Desc\": null, \"Esscnfg_EssplgnID\": 0, \"Esscnfg_BarModelID\": 0, \"Lstessplgndtlsdtls\": null}, {\"EsscnfgID\": 0, \"EssplgnDesc\": null, \"Esscnfg_Desc\": null, \"Esscnfg_EssplgnID\": 0, \"Esscnfg_BarModelID\": 0, \"Lstessplgndtlsdtls\": null}, {\"EsscnfgID\": 0, \"EssplgnDesc\": null, \"Esscnfg_Desc\": null, \"Esscnfg_EssplgnID\": 0, \"Esscnfg_BarModelID\": 0, \"Lstessplgndtlsdtls\": null}, {\"EsscnfgID\": 0, \"EssplgnDesc\": null, \"Esscnfg_Desc\": null, \"Esscnfg_EssplgnID\": 0, \"Esscnfg_BarModelID\": 0, \"Lstessplgndtlsdtls\": null}, {\"EsscnfgID\": 0, \"EssplgnDesc\": null, \"Esscnfg_Desc\": null, \"Esscnfg_EssplgnID\": 0, \"Esscnfg_BarModelID\": 0, \"Lstessplgndtlsdtls\": null}, {\"EsscnfgID\": 0, \"EssplgnDesc\": null, \"Esscnfg_Desc\": null, \"Esscnfg_EssplgnID\": 0, \"Esscnfg_BarModelID\": 0, \"Lstessplgndtlsdtls\": null}], \"Lstirshelfplug\": [{\"Lstirshlfplgndtls\": [{\"IrShlfDtlID\": 0, \"IrShlfDtl_Val\": \"Cold cube top\", \"IrShlfPlgnCnfg_Desc\": \"name\", \"IrShlfDtl_IrShlfPlgnID\": 1, \"IrShlfDtl_IrShlfPlgnCnfgID\": 0}, {\"IrShlfDtlID\": 0, \"IrShlfDtl_Val\": \"2\", \"IrShlfPlgnCnfg_Desc\": \"depth\", \"IrShlfDtl_IrShlfPlgnID\": 2, \"IrShlfDtl_IrShlfPlgnCnfgID\": 0}, {\"IrShlfDtlID\": 0, \"IrShlfDtl_Val\": \"4\", \"IrShlfPlgnCnfg_Desc\": \"width\", \"IrShlfDtl_IrShlfPlgnID\": 3, \"IrShlfDtl_IrShlfPlgnCnfgID\": 0}, {\"IrShlfDtlID\": 0, \"IrShlfDtl_Val\": \"1.778\", \"IrShlfPlgnCnfg_Desc\": \"gainAmp1Low\", \"IrShlfDtl_IrShlfPlgnID\": 4, \"IrShlfDtl_IrShlfPlgnCnfgID\": 0}, {\"IrShlfDtlID\": 0, \"IrShlfDtl_Val\": \"2.000\", \"IrShlfPlgnCnfg_Desc\": \"gainAmp1High\", \"IrShlfDtl_IrShlfPlgnID\": 5, \"IrShlfDtl_IrShlfPlgnCnfgID\": 0}, {\"IrShlfDtlID\": 0, \"IrShlfDtl_Val\": \"1.778\", \"IrShlfPlgnCnfg_Desc\": \"gainAmp2Low\", \"IrShlfDtl_IrShlfPlgnID\": 6, \"IrShlfDtl_IrShlfPlgnCnfgID\": 0}, {\"IrShlfDtlID\": 0, \"IrShlfDtl_Val\": \"2.286\", \"IrShlfPlgnCnfg_Desc\": \"gainAmp2High\", \"IrShlfDtl_IrShlfPlgnID\": 7, \"IrShlfDtl_IrShlfPlgnCnfgID\": 0}, {\"IrShlfDtlID\": 0, \"IrShlfDtl_Val\": \"2\", \"IrShlfPlgnCnfg_Desc\": \"gipNumber\", \"IrShlfDtl_IrShlfPlgnID\": 8, \"IrShlfDtl_IrShlfPlgnCnfgID\": 0}, {\"IrShlfDtlID\": 0, \"IrShlfDtl_Val\": \"2\", \"IrShlfPlgnCnfg_Desc\": \"gipAddress\", \"IrShlfDtl_IrShlfPlgnID\": 9, \"IrShlfDtl_IrShlfPlgnCnfgID\": 0}], \"IrShlfPlgn_Orderno\": 1}, {\"Lstirshlfplgndtls\": [{\"IrShlfDtlID\": 0, \"IrShlfDtl_Val\": \"Cold cube bottom\", \"IrShlfPlgnCnfg_Desc\": \"name\", \"IrShlfDtl_IrShlfPlgnID\": 1, \"IrShlfDtl_IrShlfPlgnCnfgID\": 0}, {\"IrShlfDtlID\": 0, \"IrShlfDtl_Val\": \"2\", \"IrShlfPlgnCnfg_Desc\": \"depth\", \"IrShlfDtl_IrShlfPlgnID\": 2, \"IrShlfDtl_IrShlfPlgnCnfgID\": 0}, {\"IrShlfDtlID\": 0, \"IrShlfDtl_Val\": \"4\", \"IrShlfPlgnCnfg_Desc\": \"width\", \"IrShlfDtl_IrShlfPlgnID\": 3, \"IrShlfDtl_IrShlfPlgnCnfgID\": 0}, {\"IrShlfDtlID\": 0, \"IrShlfDtl_Val\": \"1.778\", \"IrShlfPlgnCnfg_Desc\": \"gainAmp1Low\", \"IrShlfDtl_IrShlfPlgnID\": 4, \"IrShlfDtl_IrShlfPlgnCnfgID\": 0}, {\"IrShlfDtlID\": 0, \"IrShlfDtl_Val\": \"2.000\", \"IrShlfPlgnCnfg_Desc\": \"gainAmp1High\", \"IrShlfDtl_IrShlfPlgnID\": 5, \"IrShlfDtl_IrShlfPlgnCnfgID\": 0}, {\"IrShlfDtlID\": 0, \"IrShlfDtl_Val\": \"1.778\", \"IrShlfPlgnCnfg_Desc\": \"gainAmp2High\", \"IrShlfDtl_IrShlfPlgnID\": 7, \"IrShlfDtl_IrShlfPlgnCnfgID\": 0}, {\"IrShlfDtlID\": 0, \"IrShlfDtl_Val\": \"2\", \"IrShlfPlgnCnfg_Desc\": \"gipNumber\", \"IrShlfDtl_IrShlfPlgnID\": 8, \"IrShlfDtl_IrShlfPlgnCnfgID\": 0}, {\"IrShlfDtlID\": 0, \"IrShlfDtl_Val\": \"1\", \"IrShlfPlgnCnfg_Desc\": \"gipAddress\", \"IrShlfDtl_IrShlfPlgnID\": 9, \"IrShlfDtl_IrShlfPlgnCnfgID\": 0}, {\"IrShlfDtlID\": 0, \"IrShlfDtl_Val\": \"2.286\", \"IrShlfPlgnCnfg_Desc\": \"gainAmp2Low\", \"IrShlfDtl_IrShlfPlgnID\": 6, \"IrShlfDtl_IrShlfPlgnCnfgID\": 0}], \"IrShlfPlgn_Orderno\": 2}, {\"Lstirshlfplgndtls\": [{\"IrShlfDtlID\": 0, \"IrShlfDtl_Val\": \"Door top\", \"IrShlfPlgnCnfg_Desc\": \"name\", \"IrShlfDtl_IrShlfPlgnID\": 1, \"IrShlfDtl_IrShlfPlgnCnfgID\": 0}, {\"IrShlfDtlID\": 0, \"IrShlfDtl_Val\": \"1\", \"IrShlfPlgnCnfg_Desc\": \"depth\", \"IrShlfDtl_IrShlfPlgnID\": 2, \"IrShlfDtl_IrShlfPlgnCnfgID\": 0}, {\"IrShlfDtlID\": 0, \"IrShlfDtl_Val\": \"6\", \"IrShlfPlgnCnfg_Desc\": \"width\", \"IrShlfDtl_IrShlfPlgnID\": 3, \"IrShlfDtl_IrShlfPlgnCnfgID\": 0}, {\"IrShlfDtlID\": 0, \"IrShlfDtl_Val\": \"1.600\", \"IrShlfPlgnCnfg_Desc\": \"gainAmp1Low\", \"IrShlfDtl_IrShlfPlgnID\": 4, \"IrShlfDtl_IrShlfPlgnCnfgID\": 0}, {\"IrShlfDtlID\": 0, \"IrShlfDtl_Val\": \"2.000\", \"IrShlfPlgnCnfg_Desc\": \"gainAmp1High\", \"IrShlfDtl_IrShlfPlgnID\": 5, \"IrShlfDtl_IrShlfPlgnCnfgID\": 0}, {\"IrShlfDtlID\": 0, \"IrShlfDtl_Val\": \"1.600\", \"IrShlfPlgnCnfg_Desc\": \"gainAmp2Low\", \"IrShlfDtl_IrShlfPlgnID\": 6, \"IrShlfDtl_IrShlfPlgnCnfgID\": 0}, {\"IrShlfDtlID\": 0, \"IrShlfDtl_Val\": \"2.000\", \"IrShlfPlgnCnfg_Desc\": \"gainAmp2High\", \"IrShlfDtl_IrShlfPlgnID\": 7, \"IrShlfDtl_IrShlfPlgnCnfgID\": 0}, {\"IrShlfDtlID\": 0, \"IrShlfDtl_Val\": \"3\", \"IrShlfPlgnCnfg_Desc\": \"gipNumber\", \"IrShlfDtl_IrShlfPlgnID\": 8, \"IrShlfDtl_IrShlfPlgnCnfgID\": 0}, {\"IrShlfDtlID\": 0, \"IrShlfDtl_Val\": \"2\", \"IrShlfPlgnCnfg_Desc\": \"gipAddress\", \"IrShlfDtl_IrShlfPlgnID\": 9, \"IrShlfDtl_IrShlfPlgnCnfgID\": 0}, {\"IrShlfDtlID\": 0, \"IrShlfDtl_Val\": \"%0000000000100001\", \"IrShlfPlgnCnfg_Desc\": \"sensitivity\", \"IrShlfDtl_IrShlfPlgnID\": 10, \"IrShlfDtl_IrShlfPlgnCnfgID\": 0}], \"IrShlfPlgn_Orderno\": 3}, {\"Lstirshlfplgndtls\": [{\"IrShlfDtlID\": 0, \"IrShlfDtl_Val\": \"Door bottom(low)\", \"IrShlfPlgnCnfg_Desc\": \"name\", \"IrShlfDtl_IrShlfPlgnID\": 1, \"IrShlfDtl_IrShlfPlgnCnfgID\": 0}, {\"IrShlfDtlID\": 0, \"IrShlfDtl_Val\": \"1\", \"IrShlfPlgnCnfg_Desc\": \"depth\", \"IrShlfDtl_IrShlfPlgnID\": 2, \"IrShlfDtl_IrShlfPlgnCnfgID\": 0}, {\"IrShlfDtlID\": 0, \"IrShlfDtl_Val\": \"4\", \"IrShlfPlgnCnfg_Desc\": \"width\", \"IrShlfDtl_IrShlfPlgnID\": 3, \"IrShlfDtl_IrShlfPlgnCnfgID\": 0}, {\"IrShlfDtlID\": 0, \"IrShlfDtl_Val\": \"1.455\", \"IrShlfPlgnCnfg_Desc\": \"gainAmp1Low\", \"IrShlfDtl_IrShlfPlgnID\": 4, \"IrShlfDtl_IrShlfPlgnCnfgID\": 0}, {\"IrShlfDtlID\": 0, \"IrShlfDtl_Val\": \"1.778\", \"IrShlfPlgnCnfg_Desc\": \"gainAmp1High\", \"IrShlfDtl_IrShlfPlgnID\": 5, \"IrShlfDtl_IrShlfPlgnCnfgID\": 0}, {\"IrShlfDtlID\": 0, \"IrShlfDtl_Val\": \"1.600\", \"IrShlfPlgnCnfg_Desc\": \"gainAmp2Low\", \"IrShlfDtl_IrShlfPlgnID\": 6, \"IrShlfDtl_IrShlfPlgnCnfgID\": 0}, {\"IrShlfDtlID\": 0, \"IrShlfDtl_Val\": \"1.778\", \"IrShlfPlgnCnfg_Desc\": \"gainAmp2High\", \"IrShlfDtl_IrShlfPlgnID\": 7, \"IrShlfDtl_IrShlfPlgnCnfgID\": 0}, {\"IrShlfDtlID\": 0, \"IrShlfDtl_Val\": \"3\", \"IrShlfPlgnCnfg_Desc\": \"gipNumber\", \"IrShlfDtl_IrShlfPlgnID\": 8, \"IrShlfDtl_IrShlfPlgnCnfgID\": 0}, {\"IrShlfDtlID\": 0, \"IrShlfDtl_Val\": \"1\", \"IrShlfPlgnCnfg_Desc\": \"gipAddress\", \"IrShlfDtl_IrShlfPlgnID\": 9, \"IrShlfDtl_IrShlfPlgnCnfgID\": 0}], \"IrShlfPlgn_Orderno\": 4}], \"LstDesclogconfg\": [{\"DesLgCnfgID\": 0, \"DesLgCnfg_NameVal\": \"1\", \"LstDesclogconfgdtls\": [{\"Descnfg_Desc\": \"DirectComm\", \"DesLgCnfgDtlID\": 0, \"DesLgCnfgDtl_DescnfgID\": 1, \"DesLgCnfgDtl_DesLgCnfgID\": 0}], \"DesLgCnfg_BarModelID\": 0}, {\"DesLgCnfgID\": 0, \"DesLgCnfg_NameVal\": \"2\", \"LstDesclogconfgdtls\": [{\"Descnfg_Desc\": \"Datastore\", \"DesLgCnfgDtlID\": 0, \"DesLgCnfgDtl_DescnfgID\": 2, \"DesLgCnfgDtl_DesLgCnfgID\": 0}], \"DesLgCnfg_BarModelID\": 0}, {\"DesLgCnfgID\": 0, \"DesLgCnfg_NameVal\": \"3\", \"LstDesclogconfgdtls\": [{\"Descnfg_Desc\": \"Config\", \"DesLgCnfgDtlID\": 0, \"DesLgCnfgDtl_DescnfgID\": 3, \"DesLgCnfgDtl_DesLgCnfgID\": 0}], \"DesLgCnfg_BarModelID\": 0}, {\"DesLgCnfgID\": 0, \"DesLgCnfg_NameVal\": \"4\", \"LstDesclogconfgdtls\": [{\"Descnfg_Desc\": \"Global\", \"DesLgCnfgDtlID\": 0, \"DesLgCnfgDtl_DescnfgID\": 4, \"DesLgCnfgDtl_DesLgCnfgID\": 0}], \"DesLgCnfg_BarModelID\": 0}, {\"DesLgCnfgID\": 0, \"DesLgCnfg_NameVal\": \"5\", \"LstDesclogconfgdtls\": [{\"Descnfg_Desc\": \"Power\", \"DesLgCnfgDtlID\": 0, \"DesLgCnfgDtl_DescnfgID\": 5, \"DesLgCnfgDtl_DesLgCnfgID\": 0}], \"DesLgCnfg_BarModelID\": 0}, {\"DesLgCnfgID\": 0, \"DesLgCnfg_NameVal\": \"6\", \"LstDesclogconfgdtls\": [{\"Descnfg_Desc\": \"Refill\", \"DesLgCnfgDtlID\": 0, \"DesLgCnfgDtl_DescnfgID\": 6, \"DesLgCnfgDtl_DesLgCnfgID\": 0}], \"DesLgCnfg_BarModelID\": 0}, {\"DesLgCnfgID\": 0, \"DesLgCnfg_NameVal\": \"7\", \"LstDesclogconfgdtls\": [{\"Descnfg_Desc\": \"Safe\", \"DesLgCnfgDtlID\": 0, \"DesLgCnfgDtl_DescnfgID\": 7, \"DesLgCnfgDtl_DesLgCnfgID\": 0}], \"DesLgCnfg_BarModelID\": 0}, {\"DesLgCnfgID\": 0, \"DesLgCnfg_NameVal\": \"8\", \"LstDesclogconfgdtls\": [{\"Descnfg_Desc\": \"WiPortComm\", \"DesLgCnfgDtlID\": 0, \"DesLgCnfgDtl_DescnfgID\": 21, \"DesLgCnfgDtl_DesLgCnfgID\": 0}], \"DesLgCnfg_BarModelID\": 0}, {\"DesLgCnfgID\": 0, \"DesLgCnfg_NameVal\": \"9\", \"LstDesclogconfgdtls\": [{\"Descnfg_Desc\": \"BluetoothComm\", \"DesLgCnfgDtlID\": 0, \"DesLgCnfgDtl_DescnfgID\": 13, \"DesLgCnfgDtl_DesLgCnfgID\": 0}], \"DesLgCnfg_BarModelID\": 0}, {\"DesLgCnfgID\": 0, \"DesLgCnfg_NameVal\": \"10\", \"LstDesclogconfgdtls\": [{\"Descnfg_Desc\": \"Door(coldcube,withlock)\", \"DesLgCnfgDtlID\": 0, \"DesLgCnfgDtl_DescnfgID\": 14, \"DesLgCnfgDtl_DesLgCnfgID\": 0}], \"DesLgCnfg_BarModelID\": 0}, {\"DesLgCnfgID\": 0, \"DesLgCnfg_NameVal\": \"11\", \"LstDesclogconfgdtls\": [{\"Descnfg_Desc\": \" IrShelf(2x4) [Cold Cube Top]\", \"DesLgCnfgDtlID\": 0, \"DesLgCnfgDtl_DescnfgID\": 9, \"DesLgCnfgDtl_DesLgCnfgID\": 0}], \"DesLgCnfg_BarModelID\": 0}, {\"DesLgCnfgID\": 0, \"DesLgCnfg_NameVal\": \"12\", \"LstDesclogconfgdtls\": [{\"Descnfg_Desc\": \"IrShelf(2x4) [Cold Cube Bottom]\", \"DesLgCnfgDtlID\": 0, \"DesLgCnfgDtl_DescnfgID\": 8, \"DesLgCnfgDtl_DesLgCnfgID\": 0}], \"DesLgCnfg_BarModelID\": 0}, {\"DesLgCnfgID\": 0, \"DesLgCnfg_NameVal\": \"13\", \"LstDesclogconfgdtls\": [{\"Descnfg_Desc\": \"IrShelf(1x6) [Door top]\", \"DesLgCnfgDtlID\": 0, \"DesLgCnfgDtl_DescnfgID\": 38, \"DesLgCnfgDtl_DesLgCnfgID\": 0}], \"DesLgCnfg_BarModelID\": 0}, {\"DesLgCnfgID\": 0, \"DesLgCnfg_NameVal\": \"14\", \"LstDesclogconfgdtls\": [{\"Descnfg_Desc\": \"IrShelf(1x4) [Door Bottom]\", \"DesLgCnfgDtlID\": 0, \"DesLgCnfgDtl_DescnfgID\": 10, \"DesLgCnfgDtl_DesLgCnfgID\": 0}], \"DesLgCnfg_BarModelID\": 0}], \"LstDescphyconfg\": [{\"DesPhyCnfgID\": 0, \"DesPhyCnfg_NameVal\": \"1\", \"LstDescphyconfgdtls\": [{\"Descnfg_Desc\": \"DirectComm\", \"DesPhyCnfgDtlID\": 0, \"DesPhyCnfgDtl_DescnfgID\": 1, \"DesPhyCnfgDtl_DesPhyCnfgID\": 0}, {\"Descnfg_Desc\": \"Datastore\", \"DesPhyCnfgDtlID\": 0, \"DesPhyCnfgDtl_DescnfgID\": 2, \"DesPhyCnfgDtl_DesPhyCnfgID\": 0}, {\"Descnfg_Desc\": \"Config\", \"DesPhyCnfgDtlID\": 0, \"DesPhyCnfgDtl_DescnfgID\": 3, \"DesPhyCnfgDtl_DesPhyCnfgID\": 0}, {\"Descnfg_Desc\": \"Global\", \"DesPhyCnfgDtlID\": 0, \"DesPhyCnfgDtl_DescnfgID\": 4, \"DesPhyCnfgDtl_DesPhyCnfgID\": 0}, {\"Descnfg_Desc\": \"Power\", \"DesPhyCnfgDtlID\": 0, \"DesPhyCnfgDtl_DescnfgID\": 5, \"DesPhyCnfgDtl_DesPhyCnfgID\": 0}, {\"Descnfg_Desc\": \"Refill\", \"DesPhyCnfgDtlID\": 0, \"DesPhyCnfgDtl_DescnfgID\": 6, \"DesPhyCnfgDtl_DesPhyCnfgID\": 0}, {\"Descnfg_Desc\": \"Safe\", \"DesPhyCnfgDtlID\": 0, \"DesPhyCnfgDtl_DescnfgID\": 7, \"DesPhyCnfgDtl_DesPhyCnfgID\": 0}], \"DesPhyCnfg_BarModelID\": 0}, {\"DesPhyCnfgID\": 0, \"DesPhyCnfg_NameVal\": \"2\", \"LstDescphyconfgdtls\": [{\"Descnfg_Desc\": \"IrShelf(2x4) [Cold Cube Bottom]\", \"DesPhyCnfgDtlID\": 0, \"DesPhyCnfgDtl_DescnfgID\": 8, \"DesPhyCnfgDtl_DesPhyCnfgID\": 0}, {\"Descnfg_Desc\": \" IrShelf(2x4) [Cold Cube Top]\", \"DesPhyCnfgDtlID\": 0, \"DesPhyCnfgDtl_DescnfgID\": 9, \"DesPhyCnfgDtl_DesPhyCnfgID\": 0}], \"DesPhyCnfg_BarModelID\": 0}, {\"DesPhyCnfgID\": 0, \"DesPhyCnfg_NameVal\": \"3\", \"LstDescphyconfgdtls\": [{\"Descnfg_Desc\": \"IrShelf(1x4) [Door Bottom]\", \"DesPhyCnfgDtlID\": 0, \"DesPhyCnfgDtl_DescnfgID\": 10, \"DesPhyCnfgDtl_DesPhyCnfgID\": 0}, {\"Descnfg_Desc\": \"IrShelf(1x6) [Door top]\", \"DesPhyCnfgDtlID\": 0, \"DesPhyCnfgDtl_DescnfgID\": 38, \"DesPhyCnfgDtl_DesPhyCnfgID\": 0}], \"DesPhyCnfg_BarModelID\": 0}, {\"DesPhyCnfgID\": 0, \"DesPhyCnfg_NameVal\": \"6\", \"LstDescphyconfgdtls\": [{\"Descnfg_Desc\": \"WiPortComm\", \"DesPhyCnfgDtlID\": 0, \"DesPhyCnfgDtl_DescnfgID\": 21, \"DesPhyCnfgDtl_DesPhyCnfgID\": 0}], \"DesPhyCnfg_BarModelID\": 0}, {\"DesPhyCnfgID\": 0, \"DesPhyCnfg_NameVal\": \"7\", \"LstDescphyconfgdtls\": [{\"Descnfg_Desc\": \"BluetoothComm\", \"DesPhyCnfgDtlID\": 0, \"DesPhyCnfgDtl_DescnfgID\": 13, \"DesPhyCnfgDtl_DesPhyCnfgID\": 0}, {\"Descnfg_Desc\": \"Door(coldcube,withlock)\", \"DesPhyCnfgDtlID\": 0, \"DesPhyCnfgDtl_DescnfgID\": 14, \"DesPhyCnfgDtl_DesPhyCnfgID\": 0}], \"DesPhyCnfg_BarModelID\": 0}], \"Lstdoorplgndtls\": [{\"DoorplgnID\": 1, \"Doorplgn_Desc\": \"name\", \"DoorplgnDtlsID\": 0, \"DoorplgnDtls_Val\": \"Cold cube door\", \"DoorplgnDtls_BarModelID\": 0}, {\"DoorplgnID\": 2, \"Doorplgn_Desc\": \"lockType\", \"DoorplgnDtlsID\": 0, \"DoorplgnDtls_Val\": \"RCServo\", \"DoorplgnDtls_BarModelID\": 0}, {\"DoorplgnID\": 3, \"Doorplgn_Desc\": \"doorCloseDelay\", \"DoorplgnDtlsID\": 0, \"DoorplgnDtls_Val\": \"10\", \"DoorplgnDtls_BarModelID\": 0}, {\"DoorplgnID\": 4, \"Doorplgn_Desc\": \"maxLockingTime\", \"DoorplgnDtlsID\": 0, \"DoorplgnDtls_Val\": \"20\", \"DoorplgnDtls_BarModelID\": 0}, {\"DoorplgnID\": 5, \"Doorplgn_Desc\": \"maxUnlockingTime\", \"DoorplgnDtlsID\": 0, \"DoorplgnDtls_Val\": \"30\", \"DoorplgnDtls_BarModelID\": 0}, {\"DoorplgnID\": 6, \"Doorplgn_Desc\": \"lockOnCommFailTime\", \"DoorplgnDtlsID\": 0, \"DoorplgnDtls_Val\": \"10\", \"DoorplgnDtls_BarModelID\": 0}, {\"DoorplgnID\": 7, \"Doorplgn_Desc\": \"lockOnMainsFailTime\", \"DoorplgnDtlsID\": 0, \"DoorplgnDtls_Val\": \"20\", \"DoorplgnDtls_BarModelID\": 0}, {\"DoorplgnID\": 8, \"Doorplgn_Desc\": \"interiorLightLevel\", \"DoorplgnDtlsID\": 0, \"DoorplgnDtls_Val\": \"1\", \"DoorplgnDtls_BarModelID\": 0}, {\"DoorplgnID\": 9, \"Doorplgn_Desc\": \"exteriorLightLevel\", \"DoorplgnDtlsID\": 0, \"DoorplgnDtls_Val\": \"1\", \"DoorplgnDtls_BarModelID\": 0}, {\"DoorplgnID\": 10, \"Doorplgn_Desc\": \"extraLockingTime\", \"DoorplgnDtlsID\": 0, \"DoorplgnDtls_Val\": \"1\", \"DoorplgnDtls_BarModelID\": 0}, {\"DoorplgnID\": 11, \"Doorplgn_Desc\": \"extraUnlockingTime\", \"DoorplgnDtlsID\": 0, \"DoorplgnDtls_Val\": \"1\", \"DoorplgnDtls_BarModelID\": 0}, {\"DoorplgnID\": 12, \"Doorplgn_Desc\": \"unlockOnOpen\", \"DoorplgnDtlsID\": 0, \"DoorplgnDtls_Val\": \"1\", \"DoorplgnDtls_BarModelID\": 0}, {\"DoorplgnID\": 13, \"Doorplgn_Desc\": \"gipNumber\", \"DoorplgnDtlsID\": 0, \"DoorplgnDtls_Val\": \"7\", \"DoorplgnDtls_BarModelID\": 0}, {\"DoorplgnID\": 14, \"Doorplgn_Desc\": \"gipAddress\", \"DoorplgnDtlsID\": 0, \"DoorplgnDtls_Val\": \"2\", \"DoorplgnDtls_BarModelID\": 0}], \"Lstbltthcommplgn\": [{\"BltCmplgnID\": 0, \"BltCmplgn_Val\": \"200\", \"OptinlplgnDesc\": \"hostCommTimeout\", \"BltCmplgn_BarModelID\": 0, \"BltCmplgn_OptinlplgnID\": 1}, {\"BltCmplgnID\": 0, \"BltCmplgn_Val\": \"7\", \"OptinlplgnDesc\": \"gipNumber\", \"BltCmplgn_BarModelID\": 0, \"BltCmplgn_OptinlplgnID\": 3}, {\"BltCmplgnID\": 0, \"BltCmplgn_Val\": \"1\", \"OptinlplgnDesc\": \"gipAddress\", \"BltCmplgn_BarModelID\": 0, \"BltCmplgn_OptinlplgnID\": 4}], \"Lstxportcommplgn\": [{\"XprtCmPlgnID\": 0, \"OptinlplgnDesc\": \"hostCommTimeout\", \"XprtCmPlgn_Val\": \"20\", \"XprtCmPlgn_BarModelID\": 0, \"XprtCmPlgn_OptinlplgnID\": 1}, {\"XprtCmPlgnID\": 0, \"OptinlplgnDesc\": \"hostCommFailTime\", \"XprtCmPlgn_Val\": \"20\", \"XprtCmPlgn_BarModelID\": 0, \"XprtCmPlgn_OptinlplgnID\": 2}, {\"XprtCmPlgnID\": 0, \"OptinlplgnDesc\": \"gipNumber\", \"XprtCmPlgn_Val\": \"6\", \"XprtCmPlgn_BarModelID\": 0, \"XprtCmPlgn_OptinlplgnID\": 3}, {\"XprtCmPlgnID\": 0, \"OptinlplgnDesc\": \"gipAddress\", \"XprtCmPlgn_Val\": \"1\", \"XprtCmPlgn_BarModelID\": 0, \"XprtCmPlgn_OptinlplgnID\": 4}]}";

            string barType = "";
            int unitIndexCount = 1;

            try
            {
                BarModelStruc barModelObj = JsonConvert.DeserializeObject<BarModelStruc>(barmodeljson);
                if (barModelObj.LstDescphyconfg.Count > 0)
                {
                    foreach (DescriptnPhyConfg estn in barModelObj.LstDescphyconfg)
                    {
                        if (estn.DesPhyCnfg_NameVal == "1")
                        {
                            foreach (Descprtnphyconfgdtls phy in estn.LstDescphyconfgdtls)
                            {
                                rLstLogPlgn.Add(new BarModelLogicalPlugin
                                {
                                    BarLogPlgn_UnitIndex = unitIndexCount++,
                                    BarLogPlgn_PluginType = phy.Descnfg_Desc,
                                    BarLogPlgn_Name = phy.Descnfg_Desc,
                                    BarLogPlgn_GipN = Convert.ToInt32(estn.DesPhyCnfg_NameVal),
                                    BarLogPlgn_GipAddr = (estn.LstDescphyconfgdtls.IndexOf(phy) + 1)
                                });
                            }
                        }
                    }
                }

                //check bar has wiprt or xport
                if (barModelObj.LstDesclogconfg.Count > 0)
                {
                    foreach (DescriptnLogConfg des in barModelObj.LstDesclogconfg)
                    {
                        Descprtnlogconfgdtls cnfgDtls1 = des.LstDesclogconfgdtls[0];
                        if (cnfgDtls1 != null)
                        {
                            if (cnfgDtls1.DesLgCnfgDtl_DescnfgID == 12 || cnfgDtls1.DesLgCnfgDtl_DescnfgID == 21)
                                barType = cnfgDtls1.Descnfg_Desc;
                        }
                    }
                }

                //get Wifi / Xport plugin
                if (barModelObj.Lstxportcommplgn.Count > 0)
                {
                    BarModelLogicalPlugin log = new();
                    log.BarLogPlgn_PluginType = barType.Contains("Wi") ? "wiportCommPlugin" : "xportCommPlugin";
                    log.BarLogPlgn_Name = barType;
                    log.BarLogPlgn_UnitIndex = unitIndexCount++;
                    foreach (xportcommplgn ir in barModelObj.Lstxportcommplgn)
                    {
                        if (ir.OptinlplgnDesc == "gipNumber")
                        {
                            log.BarLogPlgn_GipN = Convert.ToInt32(ir.XprtCmPlgn_Val);
                        }
                        else if (ir.OptinlplgnDesc == "gipAddress")
                        {
                            log.BarLogPlgn_GipAddr = Convert.ToInt32(ir.XprtCmPlgn_Val);
                        }
                        if (log.BarLogPlgn_GipN != null && log.BarLogPlgn_GipAddr != null)
                            rLstLogPlgn.Add(log);
                    }
                }

                //Get Bluetooth Plugin
                if (barModelObj.Lstbltthcommplgn.Count > 0)
                {
                    BarModelLogicalPlugin log = new();
                    log.BarLogPlgn_PluginType = "bluetoothCommPlugin";
                    log.BarLogPlgn_Name = "bluetooth";
                    log.BarLogPlgn_UnitIndex = unitIndexCount++;
                    foreach (bltthcommplgn ir in barModelObj.Lstbltthcommplgn)
                    {
                        if (ir.OptinlplgnDesc == "gipNumber")
                        {
                            log.BarLogPlgn_GipN = Convert.ToInt32(ir.BltCmplgn_Val);
                        }
                        else if (ir.OptinlplgnDesc == "gipAddress")
                        {
                            log.BarLogPlgn_GipAddr = Convert.ToInt32(ir.BltCmplgn_Val);
                        }
                        if (log.BarLogPlgn_GipN != null && log.BarLogPlgn_GipAddr != null)
                            rLstLogPlgn.Add(log);
                    }
                }

                //Get Door Plugin
                if (barModelObj.Lstdoorplgndtls.Count > 0)
                {
                    BarModelLogicalPlugin log = new();
                    log.BarLogPlgn_PluginType = "doorPlugin";
                    log.BarLogPlgn_UnitIndex = unitIndexCount++;
                    foreach (doorplugindtls ir in barModelObj.Lstdoorplgndtls)
                    {
                        if (ir.Doorplgn_Desc == "name")
                        {
                            log.BarLogPlgn_Name = ir.DoorplgnDtls_Val;
                        }
                        else if (ir.Doorplgn_Desc == "gipNumber")
                        {
                            log.BarLogPlgn_GipN = Convert.ToInt32(ir.DoorplgnDtls_Val);
                        }
                        else if (ir.Doorplgn_Desc == "gipAddress")
                        {
                            log.BarLogPlgn_GipAddr = Convert.ToInt32(ir.DoorplgnDtls_Val);
                        }
                        if (log.BarLogPlgn_GipN != null && log.BarLogPlgn_GipAddr != null)
                            rLstLogPlgn.Add(log);
                    }
                }

                //Get IR Shelf Plugin info
                if (barModelObj.Lstirshelfplug.Count > 0)
                {
                    foreach (irshelfplugn estn in barModelObj.Lstirshelfplug)
                    {
                        if (estn.Lstirshlfplgndtls.Count > 0)
                        {
                            BarModelLogicalPlugin log = new();
                            log.BarLogPlgn_PluginType = "irShelfPlugin";
                            log.BarLogPlgn_UnitIndex = unitIndexCount++;
                            foreach (irshelfplugndtls ir in estn.Lstirshlfplgndtls)
                            {
                                if (ir.IrShlfPlgnCnfg_Desc == "name")
                                {
                                    log.BarLogPlgn_Name = ir.IrShlfDtl_Val;
                                }
                                if (ir.IrShlfPlgnCnfg_Desc == "gipNumber")
                                {
                                    log.BarLogPlgn_GipN = Convert.ToInt32(ir.IrShlfDtl_Val);
                                }
                                if (ir.IrShlfPlgnCnfg_Desc == "gipAddress")
                                {
                                    log.BarLogPlgn_GipAddr = Convert.ToInt32(ir.IrShlfDtl_Val);
                                }
                                if (ir.IrShlfPlgnCnfg_Desc == "depth")
                                {
                                    log.BarLogPgn_Depth = Convert.ToInt32(ir.IrShlfDtl_Val);
                                }
                                if (ir.IrShlfPlgnCnfg_Desc == "width")
                                {
                                    log.BarLogPgn_Width = Convert.ToInt32(ir.IrShlfDtl_Val);
                                }
                            }
                            rLstLogPlgn.Add(log);
                        }
                    }
                }

                if (rLstLogPlgn.Count > 0)
                {
                    rLstLogPlgn.First().ErrorDesc = "0|Success";
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - GetAllLogicalPluginInfoFromJSON", this.GetType().Name);
                rLstLogPlgn = new List<BarModelLogicalPlugin> { new BarModelLogicalPlugin { ErrorDesc = "-1 | Internal Server Error - GetAllLogicalPluginInfoFromJSON" } };
            }
            return rLstLogPlgn;
        }



        /// <summary>
        /// KRTK - 21/12/2022 - Gets all barphy plugin data
        /// </summary>
        /// <param name="pBarId"></param>
        /// <returns>
        /// List<BarPhysicalPlugin> -- List of all barphy plugin data
        /// </returns>
        public List<BarPhysicalPlugin> GetBarPhysicalPluginDtls(string pBarId)
        {
            List<BarPhysicalPlugin> LstBar = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            try
            {
                dictionputassvar.Add("varBarPhy_BarId", (int)DataTypeId.VarChar);

                strbuild.Append("1" + helper_repository.colsep + pBarId);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.GetBarPhysicalPluginInfo", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        LstBar = getBarPhyPluginFrmDst(dst1);
                    }
                    else
                    {
                        LstBar = new List<BarPhysicalPlugin> { new BarPhysicalPlugin { ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() } };
                    }
                }
                else
                {
                    LstBar = new List<BarPhysicalPlugin> { new BarPhysicalPlugin { ErrorDesc = "-1|Failed" } };
                }
            }
            catch (Exception execp)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(execp, "Internal Server Error - GetBarPhysicalPluginDtls", this.GetType().Name);
                LstBar = new List<BarPhysicalPlugin> { new BarPhysicalPlugin { ErrorDesc = "-1 | Internal Server Error - GetBarPhysicalPluginDtls" } };
            }

            return LstBar;
        }

        /// <summary>
        /// Processes a <see cref="DataSet"/> containing information about Bar Physical Plugins
        /// and converts the data into a list of <see cref="BarPhysicalPlugin"/> objects. Each
        /// <see cref="BarPhysicalPlugin"/> is populated with data from the corresponding rows in 
        /// the DataSet, and if applicable, additional child objects are created based on the plugin type.
        /// </summary>
        /// <returns>
        /// A list of <see cref="BarPhysicalPlugin"/> objects that are populated with data from the 
        /// provided <see cref="DataSet"/>. Each <see cref="BarPhysicalPlugin"/> represents a physical 
        /// bar plugin, and may include child objects depending on the plugin type.
        /// </returns>
        /// <exception cref="Exception">
        /// Throws an exception if there is an error while processing the <see cref="DataSet"/> or 
        /// generating the <see cref="BarPhysicalPlugin"/> objects.
        /// </exception>
        private List<BarPhysicalPlugin> getBarPhyPluginFrmDst(DataSet pDst)
        {
            List<BarPhysicalPlugin> rLstBrPhyPlg = new();
            try
            {
                //BarPhysicalPlugin
                for (int i = 0; i < pDst.Tables[0].Rows.Count; i++)
                {
                    BarPhysicalPlugin aBrPhyPlg = new();
                    aBrPhyPlg.BarPhy_Id = helper_repository.CheckForDBNull(pDst.Tables[0].Rows[i]["BarPhy_Id"]) ? Convert.ToInt32(pDst.Tables[0].Rows[i]["BarPhy_Id"]) : 0;
                    aBrPhyPlg.Bar_barId = helper_repository.CheckForDBNull(pDst.Tables[0].Rows[i]["Bar_barId"]) ? Convert.ToString(pDst.Tables[0].Rows[i]["Bar_barId"]) : "";
                    aBrPhyPlg.BarModelID = helper_repository.CheckForDBNull(pDst.Tables[0].Rows[i]["BarPhy_BarModelId"]) ? Convert.ToInt32(pDst.Tables[0].Rows[i]["BarPhy_BarModelId"]) : 0;
                    aBrPhyPlg.BarModel_Name = helper_repository.CheckForDBNull(pDst.Tables[0].Rows[i]["BarModel_Name"]) ? Convert.ToString(pDst.Tables[0].Rows[i]["BarModel_Name"]) : "";
                    aBrPhyPlg.BarPhy_PluginType = helper_repository.CheckForDBNull(pDst.Tables[0].Rows[i]["BarPhy_PluginType"]) ? Convert.ToString(pDst.Tables[0].Rows[i]["BarPhy_PluginType"]) : "";
                    aBrPhyPlg.BarPhy_Name = helper_repository.CheckForDBNull(pDst.Tables[0].Rows[i]["BarPhy_Name"]) ? Convert.ToString(pDst.Tables[0].Rows[i]["BarPhy_Name"]) : "";
                    aBrPhyPlg.GipNumber = helper_repository.CheckForDBNull(pDst.Tables[0].Rows[i]["BarPhy_GipN"]) ? Convert.ToInt32(pDst.Tables[0].Rows[i]["BarPhy_GipN"]) : 0;
                    aBrPhyPlg.GipAddress = helper_repository.CheckForDBNull(pDst.Tables[0].Rows[i]["BarPhy_GipAddr"]) ? Convert.ToInt32(pDst.Tables[0].Rows[i]["BarPhy_GipAddr"]) : 0;
                    aBrPhyPlg.BarPhy_Version = helper_repository.CheckForDBNull(pDst.Tables[0].Rows[i]["BarPhy_Version"]) ? Convert.ToInt32(pDst.Tables[0].Rows[i]["BarPhy_Version"]) : 0;
                    aBrPhyPlg.BarPhy_LastUpdtd = helper_repository.CheckForDBNull(pDst.Tables[0].Rows[i]["BarPhy_LastUpdtd"]) ? Convert.ToDateTime(pDst.Tables[0].Rows[i]["BarPhy_LastUpdtd"]) : helper_repository.datetimedefault();


                    //BarPhyPluginIrShelf
                    if (aBrPhyPlg.BarPhy_PluginType == "irShelfPlugin")
                    {
                        if (pDst.Tables[1].Rows.Count > 0)
                        {
                            int BarPhyIDCheck = pDst.Tables[1].Select("BarPhyIR_BarPhyID=" + aBrPhyPlg.BarPhy_Id).Count();
                            if (BarPhyIDCheck > 0 && pDst.Tables[1].Rows[0][0].ToString() == "0")
                            {
                                aBrPhyPlg.BarPhy_ChildObj = getBarPhyIrShelvesFrmDt(pDst.Tables[1], aBrPhyPlg.BarPhy_Id);
                            }
                            else
                            {
                                //var LstBarPhyIrShelf = new List<BarPhyPluginIrShelf> { new BarPhyPluginIrShelf { ErrorDesc = pDst.Tables[1].Rows[0][0].ToString() + "|" + pDst.Tables[1].Rows[0][1].ToString() } };
                                aBrPhyPlg.BarPhy_ChildObj = null;
                            }
                        }
                    }

                    //BarPhyPluginBluetooth
                    if (aBrPhyPlg.BarPhy_PluginType == "bluetoothCommPlugin")
                    {
                        if (pDst.Tables[2].Rows.Count > 0)
                        {
                            if (pDst.Tables[2].Rows[0][0].ToString() == "0")
                            {
                                aBrPhyPlg.BarPhy_ChildObj = getBarPhyBluetoothFrmDt(pDst.Tables[2], aBrPhyPlg.BarPhy_Id);
                            }
                            else
                            {
                                // var LstBarPhyBluetooth = new List<BarPhyPluginBluetooth> { new BarPhyPluginBluetooth { ErrorDesc = pDst.Tables[2].Rows[0][0].ToString() + "|" + pDst.Tables[2].Rows[0][1].ToString() } };
                                aBrPhyPlg.BarPhy_ChildObj = null;
                            }
                        }
                    }

                    //BarPhyPluginConfig
                    if (aBrPhyPlg.BarPhy_PluginType == "configPlugin")
                    {
                        if (pDst.Tables[4].Rows.Count > 0)
                        {
                            if (pDst.Tables[4].Rows[0][0].ToString() == "0")
                            {
                                aBrPhyPlg.BarPhy_ChildObj = getBarPhyConfigFrmDt(pDst.Tables[4], aBrPhyPlg.BarPhy_Id);
                            }
                            else
                            {
                                //var LstBarPhyConfig = new List<BarPhyPluginConfig> { new BarPhyPluginConfig { ErrorDesc = pDst.Tables[4].Rows[0][0].ToString() + "|" + pDst.Tables[4].Rows[0][1].ToString() } };
                                aBrPhyPlg.BarPhy_ChildObj = null;
                            }
                        }
                    }

                    //BarPhyPluginDatastore
                    if (aBrPhyPlg.BarPhy_PluginType == "dataStorePlugin")
                    {
                        if (pDst.Tables[5].Rows.Count > 0)
                        {
                            if (pDst.Tables[5].Rows[0][0].ToString() == "0")
                            {
                                aBrPhyPlg.BarPhy_ChildObj = getBarPhyDatastoreFrmDt(pDst.Tables[5], aBrPhyPlg.BarPhy_Id);
                            }
                            else
                            {
                                // var LstBarPhyDatastore = new List<BarPhyPluginDatastore> { new BarPhyPluginDatastore { ErrorDesc = pDst.Tables[5].Rows[0][0].ToString() + "|" + pDst.Tables[5].Rows[0][1].ToString() } };
                                aBrPhyPlg.BarPhy_ChildObj = null;
                            }
                        }
                    }

                    //BarPhyPluginDirectcomm
                    if (aBrPhyPlg.BarPhy_PluginType == "directCommPlugin")
                    {
                        if (pDst.Tables[6].Rows.Count > 0)
                        {
                            if (pDst.Tables[6].Rows[0][0].ToString() == "0")
                            {
                                aBrPhyPlg.BarPhy_ChildObj = getBarPhyDirectcommFrmDt(pDst.Tables[6], aBrPhyPlg.BarPhy_Id);
                            }
                            else
                            {
                                //var LstBarPhyDirectcomm = new List<BarPhyPluginDirectcomm> { new BarPhyPluginDirectcomm { ErrorDesc = pDst.Tables[6].Rows[0][0].ToString() + "|" + pDst.Tables[6].Rows[0][1].ToString() } };
                                aBrPhyPlg.BarPhy_ChildObj = null;
                            }
                        }
                    }

                    //BarPhyPluginDoor
                    if (aBrPhyPlg.BarPhy_PluginType == "doorPlugin")
                    {
                        if (pDst.Tables[7].Rows.Count > 0)
                        {
                            if (pDst.Tables[7].Rows[0][0].ToString() == "0")
                            {
                                aBrPhyPlg.BarPhy_ChildObj = getBarPhyDoorFrmDt(pDst.Tables[7], aBrPhyPlg.BarPhy_Id);
                            }
                        }
                        else
                        {
                            // var LstBarPhyDoor = new List<BarPhyPluginDoor> { new BarPhyPluginDoor { ErrorDesc = pDst.Tables[7].Rows[0][0].ToString() + "|" + pDst.Tables[7].Rows[0][1].ToString() } };
                            aBrPhyPlg.BarPhy_ChildObj = null;
                        }
                    }

                    //BarPhyPluginGlobal
                    if (aBrPhyPlg.BarPhy_PluginType == "globalPlugin")
                    {
                        if (pDst.Tables[8].Rows.Count > 0)
                        {
                            if (pDst.Tables[8].Rows[0][0].ToString() == "0")
                            {
                                aBrPhyPlg.BarPhy_ChildObj = getBarPhyGlobalFrmDt(pDst.Tables[8], aBrPhyPlg.BarPhy_Id);
                            }
                            else
                            {
                                // var LstBarPhyGlobal = new List<BarPhyPluginGlobal> { new BarPhyPluginGlobal { ErrorDesc = pDst.Tables[8].Rows[0][0].ToString() + "|" + pDst.Tables[8].Rows[0][1].ToString() } };
                                aBrPhyPlg.BarPhy_ChildObj = null;
                            }
                        }
                    }

                    //BarPhyPluginPower
                    if (aBrPhyPlg.BarPhy_PluginType == "powerPlugin")
                    {
                        if (pDst.Tables[10].Rows.Count > 0)
                        {
                            if (pDst.Tables[10].Rows[0][0].ToString() == "0")
                            {
                                aBrPhyPlg.BarPhy_ChildObj = getBarPhyPowerFrmDt(pDst.Tables[10], aBrPhyPlg.BarPhy_Id);
                            }
                            else
                            {
                                // var LstBarPhyPower = new List<BarPhyPluginPower> { new BarPhyPluginPower { ErrorDesc = pDst.Tables[10].Rows[0][0].ToString() + "|" + pDst.Tables[10].Rows[0][1].ToString() } };
                                aBrPhyPlg.BarPhy_ChildObj = null;
                            }
                        }
                    }

                    //BarPhyPluginRefill
                    if (aBrPhyPlg.BarPhy_PluginType == "refillPlugin")
                    {
                        if (pDst.Tables[11].Rows.Count > 0)
                        {
                            if (pDst.Tables[11].Rows[0][0].ToString() == "0")
                            {
                                aBrPhyPlg.BarPhy_ChildObj = getBarPhyRefillFrmDt(pDst.Tables[11], aBrPhyPlg.BarPhy_Id);
                            }
                            else
                            {
                                //var LstBarPhyRefill = new List<BarPhyPluginRefill> { new BarPhyPluginRefill { ErrorDesc = pDst.Tables[11].Rows[0][0].ToString() + "|" + pDst.Tables[11].Rows[0][1].ToString() } };
                                aBrPhyPlg.BarPhy_ChildObj = null;
                            }
                        }
                    }

                    //BarPhyPluginSafe
                    if (aBrPhyPlg.BarPhy_PluginType == "safePlugin")
                    {
                        if (pDst.Tables[12].Rows.Count > 0)
                        {
                            if (pDst.Tables[12].Rows[0][0].ToString() == "0")
                            {
                                aBrPhyPlg.BarPhy_ChildObj = getBarPhySafeFrmDt(pDst.Tables[12], aBrPhyPlg.BarPhy_Id);
                            }
                            else
                            {
                                //var LstBarPhySafe = new List<BarPhyPluginSafe> { new BarPhyPluginSafe { ErrorDesc = pDst.Tables[12].Rows[0][0].ToString() + "|" + pDst.Tables[12].Rows[0][1].ToString() } };
                                aBrPhyPlg.BarPhy_ChildObj = null;
                            }
                        }
                    }

                    //BarPhyPluginWiPort
                    if (aBrPhyPlg.BarPhy_PluginType == "wiportCommPlugin")
                    {
                        if (pDst.Tables[14].Rows.Count > 0)
                        {
                            if (pDst.Tables[14].Rows[0][0].ToString() == "0")
                            {
                                aBrPhyPlg.BarPhy_ChildObj = getBarPhyWiPortFrmDt(pDst.Tables[14], aBrPhyPlg.BarPhy_Id);
                            }
                            else
                            {
                                // var LstBarPhyWiPort = new List<BarPhyPluginWiPort> { new BarPhyPluginWiPort { ErrorDesc = pDst.Tables[14].Rows[0][0].ToString() + "|" + pDst.Tables[14].Rows[0][1].ToString() } };
                                aBrPhyPlg.BarPhy_ChildObj = null;
                            }
                        }
                    }

                    //BarPhyPluginXPort
                    if (aBrPhyPlg.BarPhy_PluginType == "xportCommPlugin")
                    {
                        if (pDst.Tables[15].Rows.Count > 0)
                        {
                            if (pDst.Tables[15].Rows[0][0].ToString() == "0")
                            {
                                aBrPhyPlg.BarPhy_ChildObj = getBarPhyXportFrmDt(pDst.Tables[15], aBrPhyPlg.BarPhy_Id);
                            }
                            else
                            {
                                // var LstBarPhyWiPort = new List<BarPhyPluginXport> { new BarPhyPluginXport { ErrorDesc = pDst.Tables[15].Rows[0][0].ToString() + "|" + pDst.Tables[15].Rows[0][1].ToString() } };
                                aBrPhyPlg.BarPhy_ChildObj = null;
                            }
                        }
                    }

                    //BarPhyPluginZigbee
                    if (aBrPhyPlg.BarPhy_PluginType == "zigbeeCommPlugin")
                    {
                        if (pDst.Tables[16].Rows.Count > 0)
                        {
                            if (pDst.Tables[16].Rows[0][0].ToString() == "0")
                            {
                                aBrPhyPlg.BarPhy_ChildObj = getBarPhyZigbeeFrmDt(pDst.Tables[16], aBrPhyPlg.BarPhy_Id);
                            }
                            else
                            {
                                // var LstBarPhyWiPort = new List<BarPhyPluginXport> { new BarPhyPluginXport { ErrorDesc = pDst.Tables[15].Rows[0][0].ToString() + "|" + pDst.Tables[15].Rows[0][1].ToString() } };
                                aBrPhyPlg.BarPhy_ChildObj = null;
                            }
                        }
                    }
                    aBrPhyPlg.ErrorDesc = "0|Success";
                    rLstBrPhyPlg.Add(aBrPhyPlg);
                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - getBarPhyPluginFrmDst", this.GetType().Name);
            }

            return rLstBrPhyPlg;
        }

        /// <summary>
        /// Retrieves a list of <see cref="BarPhyPluginIrShelf"/> objects from the given DataTable based on a provided BarPhysicalPlugin ID.
        /// The method filters the DataTable rows by matching the BarPhysicalPlugin ID and then maps the data into a list of <see cref="BarPhyPluginIrShelf"/> objects.
        /// </summary>
        /// <param name="dt1">The DataTable containing the raw data for the BarPhyIrShelf plugin. This DataTable must contain the necessary columns for mapping.</param>
        /// <param name="pBarPhyID">The ID of the BarPhysicalPlugin to filter the rows by.</param>
        /// <returns>
        /// A list of <see cref="BarPhyPluginIrShelf"/> objects representing the filtered rows from the DataTable.
        /// If no rows match the provided BarPhysicalPlugin ID, the method returns null.
        /// </returns>
        /// <exception cref="Exception">If an error occurs while processing the DataTable or mapping the data.</exception>
        private List<BarPhyPluginIrShelf>? getBarPhyIrShelvesFrmDt(DataTable dt1, int pBarPhyID)
        {
            List<BarPhyPluginIrShelf> rirShlvsLst = new();
            try
            {
                if (dt1.AsEnumerable().Any(w => w.Field<int>("BarPhyIR_BarPhyID") == pBarPhyID))
                {
                    //Group the irShelf details by BarPhyID from parent table
                    DataTable pDt = dt1.AsEnumerable().Where(w => w.Field<int>("BarPhyIR_BarPhyID") == pBarPhyID).CopyToDataTable();
                    for (int j = 0; j < pDt.Rows.Count; j++)
                    {
                        BarPhyPluginIrShelf aIrShlf = new BarPhyPluginIrShelf();
                        aIrShlf.BarPhyIR_Id = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhyIR_Id"]) ? Convert.ToInt32(pDt.Rows[j]["BarPhyIR_Id"]) : 0;
                        aIrShlf.BarPhy_Id = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhyIR_BarPhyID"]) ? Convert.ToInt32(pDt.Rows[j]["BarPhyIR_BarPhyID"]) : 0;
                        aIrShlf.Bar_barId = helper_repository.CheckForDBNull(pDt.Rows[j]["Bar_barId"]) ? Convert.ToString(pDt.Rows[j]["Bar_barId"]) : "";
                        aIrShlf.BarPhyIR_Depth = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhyIR_Depth"]) ? Convert.ToInt32(pDt.Rows[j]["BarPhyIR_Depth"]) : 0;
                        aIrShlf.BarPhyIR_Width = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhyIR_Width"]) ? Convert.ToInt32(pDt.Rows[j]["BarPhyIR_Width"]) : 0;
                        aIrShlf.BarPhyIR_nSensors = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhyIR_nSensors"]) ? Convert.ToInt32(pDt.Rows[j]["BarPhyIR_nSensors"]) : 0;
                        aIrShlf.GipNumber = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhy_GipN"]) ? Convert.ToInt32(pDt.Rows[j]["BarPhy_GipN"]) : 0;
                        aIrShlf.GipAddress = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhy_GipAddr"]) ? Convert.ToInt32(pDt.Rows[j]["BarPhy_GipAddr"]) : 0;
                        aIrShlf.BarPhyIR_RefillSts = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhyIR_RefillSts"]) ? Convert.ToByte(pDt.Rows[j]["BarPhyIR_RefillSts"]) : (byte)0;
                        aIrShlf.BarPhyIR_PndingInactv = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhyIR_PndingInactv"]) ? Convert.ToInt32(pDt.Rows[j]["BarPhyIR_PndingInactv"]) : 0;
                        aIrShlf.BarPhyIR_InactvDflt = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhyIR_InactvDflt"]) ? Convert.ToInt32(pDt.Rows[j]["BarPhyIR_InactvDflt"]) : 0;
                        aIrShlf.BarPhyIR_ShlfSnsrState = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhyIR_ShlfSnsrState"]) ? Convert.ToInt32(pDt.Rows[j]["BarPhyIR_ShlfSnsrState"]) : 0;
                        aIrShlf.BarPhyIR_ShlfSnsrOccSts = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhyIR_ShlfSnsrOccSts"]) ? Convert.ToByte(pDt.Rows[j]["BarPhyIR_ShlfSnsrOccSts"]) : (byte)0;
                        aIrShlf.BarPhyIR_ShlfSnsrVndCnt = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhyIR_ShlfSnsrVndCnt"]) ? Convert.ToInt32(pDt.Rows[j]["BarPhyIR_ShlfSnsrVndCnt"]) : 0;
                        aIrShlf.BarPhyIR_ShlfSnsrLastUpdtd = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhyIR_ShlfSnsrLastUpdtd"]) ? Convert.ToDateTime(pDt.Rows[j]["BarPhyIR_ShlfSnsrLastUpdtd"]) : helper_repository.datetimedefault();

                        rirShlvsLst.Add(aIrShlf);
                    }
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - getBarPhyIrShelvesFrmDt", this.GetType().Name);
            }
            return rirShlvsLst;
        }

        /// <summary>
        /// Retrieves a list of <see cref="BarPhyPluginBluetooth"/> objects from the given DataTable based on a provided BarPhysicalPlugin ID.
        /// This method filters the DataTable rows by matching the BarPhysicalPlugin ID and maps the data into a list of <see cref="BarPhyPluginBluetooth"/> objects.
        /// </summary>
        /// <param name="dt1">The DataTable containing the raw data for the BarPhy Bluetooth plugin. The DataTable must contain the necessary columns for mapping.</param>
        /// <param name="pBarPhyID">The ID of the BarPhysicalPlugin to filter the rows by.</param>
        /// <returns>
        /// A list of <see cref="BarPhyPluginBluetooth"/> objects representing the filtered rows from the DataTable.
        /// If no rows match the provided BarPhysicalPlugin ID, the method returns null.
        /// </returns>
        /// <exception cref="Exception">If an error occurs while processing the DataTable or mapping the data.</exception>
        private List<BarPhyPluginBluetooth>? getBarPhyBluetoothFrmDt(DataTable dt1, int pBarPhyID)
        {
            List<BarPhyPluginBluetooth> rbluetoothLst = new();

            try
            {
                if (dt1.AsEnumerable().Any(w => w.Field<int>("BarPhyBle_BarPhyID") == pBarPhyID))
                {
                    //Group the bluetooth details by BarPhyID from parent table
                    DataTable pDt = dt1.AsEnumerable().Where(w => w.Field<int>("BarPhyBle_BarPhyID") == pBarPhyID).CopyToDataTable();

                    for (int j = 0; j < pDt.Rows.Count; j++)
                    {
                        BarPhyPluginBluetooth aBluetooth = new BarPhyPluginBluetooth();
                        aBluetooth.BarPhyBle_Id = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhyBle_Id"]) ? Convert.ToInt32(pDt.Rows[j]["BarPhyBle_Id"]) : 0;
                        aBluetooth.BarPhy_Id = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhyBle_BarPhyID"]) ? Convert.ToInt32(pDt.Rows[j]["BarPhyBle_BarPhyID"]) : 0;
                        aBluetooth.BarPhyBle_Mode = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhyBle_Mode"]) ? Convert.ToString(pDt.Rows[j]["BarPhyBle_Mode"]) : "";
                        aBluetooth.BarPhyBle_BleAddr = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhyBle_BleAddr"]) ? Convert.ToString(pDt.Rows[j]["BarPhyBle_BleAddr"]) : "";
                        aBluetooth.BarPhyBlr_KcSerialVer = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhyBlr_KcSerialVer"]) ? Convert.ToString(pDt.Rows[j]["BarPhyBlr_KcSerialVer"]) : "";
                        aBluetooth.Bar_barId = helper_repository.CheckForDBNull(pDt.Rows[j]["Bar_barId"]) ? Convert.ToString(pDt.Rows[j]["Bar_barId"]) : "";
                        aBluetooth.GipNumber = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhy_GipN"]) ? Convert.ToInt32(pDt.Rows[j]["BarPhy_GipN"]) : 0;
                        aBluetooth.GipAddress = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhy_GipAddr"]) ? Convert.ToInt32(pDt.Rows[j]["BarPhy_GipAddr"]) : 0;

                        rbluetoothLst.Add(aBluetooth);
                    }
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - getBarPhyBluetoothFrmDt", this.GetType().Name);
            }
            return rbluetoothLst;
        }

        /// <summary>
        /// Retrieves a list of <see cref="BarPhyPluginConfig"/> objects from the given DataTable based on a provided BarPhysicalPlugin ID.
        /// This method filters the DataTable rows by matching the BarPhysicalPlugin ID and maps the data into a list of <see cref="BarPhyPluginConfig"/> objects.
        /// </summary>
        /// <param name="dt1">The DataTable containing the raw data for the BarPhy Plugin Config. The DataTable must contain the necessary columns for mapping.</param>
        /// <param name="pBarPhyID">The ID of the BarPhysicalPlugin to filter the rows by.</param>
        /// <returns>
        /// A list of <see cref="BarPhyPluginConfig"/> objects representing the filtered rows from the DataTable.
        /// If no rows match the provided BarPhysicalPlugin ID, the method returns null.
        /// </returns>
        /// <exception cref="Exception">If an error occurs while processing the DataTable or mapping the data.</exception>
        private List<BarPhyPluginConfig>? getBarPhyConfigFrmDt(DataTable dt1, int pBarPhyID)
        {
            List<BarPhyPluginConfig> rconfigLst = new();
            try
            {
                if (dt1.AsEnumerable().Any(w => w.Field<int>("BarPhyCnfg_BarPhyID") == pBarPhyID))
                {
                    //Group the config details by BarPhyID from parent table
                    DataTable pDt = dt1.AsEnumerable().Where(w => w.Field<int>("BarPhyCnfg_BarPhyID") == pBarPhyID).CopyToDataTable();
                    for (int j = 0; j < pDt.Rows.Count; j++)
                    {
                        BarPhyPluginConfig aConfig = new BarPhyPluginConfig();

                        aConfig.BarPhyCnfg_Id = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhyCnfg_ID"]) ? Convert.ToInt32(pDt.Rows[j]["BarPhyCnfg_ID"]) : 0;
                        aConfig.BarPhy_Id = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhyCnfg_BarPhyID"]) ? Convert.ToInt32(pDt.Rows[j]["BarPhyCnfg_BarPhyID"]) : 0;
                        aConfig.BarPhyCnfg_CnfgSts = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhyCnfg_CnfgSts"]) ? Convert.ToByte(pDt.Rows[j]["BarPhyCnfg_CnfgSts"]) : (byte)0;
                        aConfig.BarPhyCnfg_IsMisCnfgd = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhyCnfg_IsMisCnfgd"]) ? Convert.ToByte(pDt.Rows[j]["BarPhyCnfg_IsMisCnfgd"]) : (byte)0;
                        aConfig.Bar_barId = helper_repository.CheckForDBNull(pDt.Rows[j]["Bar_barId"]) ? Convert.ToString(pDt.Rows[j]["Bar_barId"]) : "";
                        aConfig.GipNumber = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhy_GipN"]) ? Convert.ToInt32(pDt.Rows[j]["BarPhy_GipN"]) : 0;
                        aConfig.GipAddress = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhy_GipAddr"]) ? Convert.ToInt32(pDt.Rows[j]["BarPhy_GipAddr"]) : 0;

                        rconfigLst.Add(aConfig);
                    }
                }
                else
                {
                    return null;
                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - getBarPhyConfigFrmDt", this.GetType().Name);
            }
            return rconfigLst;
        }

        /// <summary>
        /// Retrieves a list of <see cref="BarPhyPluginDatastore"/> objects from the given DataTable based on a provided BarPhysicalPlugin ID.
        /// This method filters the DataTable rows by matching the BarPhysicalPlugin ID and maps the data into a list of <see cref="BarPhyPluginDatastore"/> objects.
        /// </summary>
        /// <param name="dt1">The DataTable containing the raw data for the BarPhy Plugin Datastore. The DataTable must contain the necessary columns for mapping.</param>
        /// <param name="pBarPhyID">The ID of the BarPhysicalPlugin to filter the rows by.</param>
        /// <returns>
        /// A list of <see cref="BarPhyPluginDatastore"/> objects representing the filtered rows from the DataTable.
        /// If no rows match the provided BarPhysicalPlugin ID, the method returns null.
        /// </returns>
        /// <exception cref="Exception">If an error occurs while processing the DataTable or mapping the data.</exception>
        private List<BarPhyPluginDatastore>? getBarPhyDatastoreFrmDt(DataTable dt1, int pBarPhyID)
        {
            List<BarPhyPluginDatastore> rdatastoreLst = new();
            try
            {
                if (dt1.AsEnumerable().Any(w => w.Field<int>("BarPhyDs_BarPhyID") == pBarPhyID))
                {
                    //Group the config details by BarPhyID from parent table
                    DataTable pDt = dt1.AsEnumerable().Where(w => w.Field<int>("BarPhyDs_BarPhyID") == pBarPhyID).CopyToDataTable();

                    for (int j = 0; j < pDt.Rows.Count; j++)
                    {
                        BarPhyPluginDatastore aDatastore = new BarPhyPluginDatastore();

                        aDatastore.BarPhyDs_Id = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhyDs_Id"]) ? Convert.ToInt32(pDt.Rows[j]["BarPhyDs_Id"]) : 0;
                        aDatastore.BarPhy_Id = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhyDs_BarPhyID"]) ? Convert.ToInt32(pDt.Rows[j]["BarPhyDs_BarPhyID"]) : 0;
                        aDatastore.BarPhyDs_MxEvntSpce = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhyDs_MxEvntSpce"]) ? Convert.ToInt32(pDt.Rows[j]["BarPhyDs_MxEvntSpce"]) : 0;
                        aDatastore.BarPhyDs_RstFlg = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhyDs_RstFlg"]) ? Convert.ToByte(pDt.Rows[j]["BarPhyDs_RstFlg"]) : (byte)0;
                        aDatastore.BarPhyDs_nEvnts = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhyDs_nEvnts"]) ? Convert.ToInt32(pDt.Rows[j]["BarPhyDs_nEvnts"]) : 0;
                        aDatastore.BarPhyDs_FrstEvntId = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhyDs_FrstEvntId"]) ? Convert.ToInt32(pDt.Rows[j]["BarPhyDs_FrstEvntId"]) : 0;
                        aDatastore.BarPhyDs_NxtEvntId = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhyDs_NxtEvntId"]) ? Convert.ToInt32(pDt.Rows[j]["BarPhyDs_NxtEvntId"]) : 0;
                        aDatastore.BarPhyDs_HeadOffst = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhyDs_HeadOffst"]) ? Convert.ToInt32(pDt.Rows[j]["BarPhyDs_HeadOffst"]) : 0;
                        aDatastore.BarPhyDs_TailOffst = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhyDs_TailOffst"]) ? Convert.ToInt32(pDt.Rows[j]["BarPhyDs_TailOffst"]) : 0;
                        aDatastore.BarPhyDs_CrntOffst = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhyDs_CrntOffst"]) ? Convert.ToInt32(pDt.Rows[j]["BarPhyDs_CrntOffst"]) : 0;
                        aDatastore.BarPhyDs_nRcrds = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhyDs_nRcrds"]) ? Convert.ToInt32(pDt.Rows[j]["BarPhyDs_nRcrds"]) : 0;
                        aDatastore.BarPhyDs_NxtRcrdOffst = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhyDs_NxtRcrdOffst"]) ? Convert.ToInt32(pDt.Rows[j]["BarPhyDs_NxtRcrdOffst"]) : 0;
                        aDatastore.BarPhyDs_RcrdFreeSpce = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhyDs_RcrdFreeSpce"]) ? Convert.ToInt64(pDt.Rows[j]["BarPhyDs_RcrdFreeSpce"]) : 0;
                        aDatastore.BarPhyDs_DataSz = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhyDs_DataSz"]) ? Convert.ToInt32(pDt.Rows[j]["BarPhyDs_DataSz"]) : 0;
                        aDatastore.BarPhyDs_MxEvntId = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhyDs_MxEvntId"]) ? Convert.ToInt64(pDt.Rows[j]["BarPhyDs_MxEvntId"]) : 0;
                        aDatastore.Bar_barId = helper_repository.CheckForDBNull(pDt.Rows[j]["Bar_barId"]) ? Convert.ToString(pDt.Rows[j]["Bar_barId"]) : "";
                        aDatastore.GipNumber = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhy_GipN"]) ? Convert.ToInt32(pDt.Rows[j]["BarPhy_GipN"]) : 0;
                        aDatastore.GipAddress = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhy_GipAddr"]) ? Convert.ToInt32(pDt.Rows[j]["BarPhy_GipAddr"]) : 0;

                        rdatastoreLst.Add(aDatastore);
                    }
                }
                else
                {
                    return null;
                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - getBarPhyDatastoreFrmDt", this.GetType().Name);
            }
            return rdatastoreLst;
        }

        /// <summary>
        /// Retrieves a list of <see cref="BarPhyPluginDirectcomm"/> objects from the given DataTable based on a provided BarPhysicalPlugin ID.
        /// This method filters the DataTable rows by matching the BarPhysicalPlugin ID and maps the data into a list of <see cref="BarPhyPluginDirectcomm"/> objects.
        /// </summary>
        /// <param name="dt1">The DataTable containing the raw data for the BarPhy Plugin Direct Communication. The DataTable must contain the necessary columns for mapping.</param>
        /// <param name="pBarPhyID">The ID of the BarPhysicalPlugin to filter the rows by.</param>
        /// <returns>
        /// A list of <see cref="BarPhyPluginDirectcomm"/> objects representing the filtered rows from the DataTable.
        /// If no rows match the provided BarPhysicalPlugin ID, the method returns null.
        /// </returns>
        /// <exception cref="Exception">If an error occurs while processing the DataTable or mapping the data.</exception>
        private List<BarPhyPluginDirectcomm>? getBarPhyDirectcommFrmDt(DataTable dt1, int pBarPhyID)
        {
            List<BarPhyPluginDirectcomm> rdirectcommLst = new();
            try
            {
                if (dt1.AsEnumerable().Any(w => w.Field<int>("BarPhyDc_BarPhyID") == pBarPhyID))
                {
                    //Group the config details by BarPhyID from parent table
                    DataTable pDt = dt1.AsEnumerable().Where(w => w.Field<int>("BarPhyDc_BarPhyID") == pBarPhyID).CopyToDataTable();
                    for (int j = 0; j < pDt.Rows.Count; j++)
                    {
                        BarPhyPluginDirectcomm aDirectcomm = new BarPhyPluginDirectcomm();

                        aDirectcomm.BarPhyDc_Id = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhyDc_Id"]) ? Convert.ToInt32(pDt.Rows[j]["BarPhyDc_Id"]) : 0;
                        aDirectcomm.BarPhy_Id = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhyDc_BarPhyID"]) ? Convert.ToInt32(pDt.Rows[j]["BarPhyDc_BarPhyID"]) : 0;
                        aDirectcomm.BarPhyDc_MsgCount = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhyDc_MsgCount"]) ? Convert.ToInt32(pDt.Rows[j]["BarPhyDc_MsgCount"]) : 0;
                        aDirectcomm.BarPhyDc_CRCCount = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhyDc_CRCCount"]) ? Convert.ToInt32(pDt.Rows[j]["BarPhyDc_CRCCount"]) : 0;
                        aDirectcomm.BarPhyDc_GipTimeoutCount = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhyDc_GipTimeoutCount"]) ? Convert.ToInt32(pDt.Rows[j]["BarPhyDc_GipTimeoutCount"]) : 0;

                        aDirectcomm.Bar_barId = helper_repository.CheckForDBNull(pDt.Rows[j]["Bar_barId"]) ? Convert.ToString(pDt.Rows[j]["Bar_barId"]) : "";
                        aDirectcomm.GipNumber = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhy_GipN"]) ? Convert.ToInt32(pDt.Rows[j]["BarPhy_GipN"]) : 0;
                        aDirectcomm.GipAddress = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhy_GipAddr"]) ? Convert.ToInt32(pDt.Rows[j]["BarPhy_GipAddr"]) : 0;

                        rdirectcommLst.Add(aDirectcomm);
                    }
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - getBarPhyDirectcommFrmDt", this.GetType().Name);
            }
            return rdirectcommLst;
        }

        /// <summary>
        /// Retrieves a list of <see cref="BarPhyPluginDoor"/> objects from the given DataTable based on the provided BarPhysicalPlugin ID.
        /// This method filters the rows in the DataTable by matching the BarPhyID and maps the data into a list of <see cref="BarPhyPluginDoor"/> objects.
        /// KRTK - 03/12/2025 -  Added BarPhyDr_Requestor
        /// </summary>
        /// <param name="dt1">The DataTable containing the raw data for the BarPhy Plugin Door. The DataTable must contain the necessary columns for mapping.</param>
        /// <param name="pBarPhyID">The ID of the BarPhysicalPlugin to filter the rows by.</param>
        /// <returns>
        /// A list of <see cref="BarPhyPluginDoor"/> objects representing the filtered rows from the DataTable.
        /// If no rows match the provided BarPhysicalPlugin ID, the method returns null.
        /// </returns>
        /// <exception cref="Exception">If an error occurs while processing the DataTable or mapping the data.</exception>
        private List<BarPhyPluginDoor>? getBarPhyDoorFrmDt(DataTable dt1, int pBarPhyID)
        {
            List<BarPhyPluginDoor> rdoorLst = new();
            try
            {
                if (dt1.AsEnumerable().Any(w => w.Field<int>("BarPhyDr_BarPhyID") == pBarPhyID))
                {
                    //Group the config details by BarPhyID from parent table
                    DataTable pDt = dt1.AsEnumerable().Where(w => w.Field<int>("BarPhyDr_BarPhyID") == pBarPhyID).CopyToDataTable();
                    if (pDt.Rows.Count > 0)
                    {
                        for (int j = 0; j < pDt.Rows.Count; j++)
                        {
                            BarPhyPluginDoor aDoor = new BarPhyPluginDoor();

                            aDoor.BarPhyDr_Id = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhyDr_Id"]) ? Convert.ToInt32(pDt.Rows[j]["BarPhyDr_Id"]) : 0;
                            aDoor.BarPhy_Id = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhyDr_BarPhyID"]) ? Convert.ToInt32(pDt.Rows[j]["BarPhyDr_BarPhyID"]) : 0;
                            aDoor.BarPhyDr_DoorState = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhyDr_DoorState"]) ? Convert.ToByte(pDt.Rows[j]["BarPhyDr_DoorState"]) : (byte)0;
                            aDoor.BarPhyDr_LockState = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhyDr_LockState"]) ? Convert.ToByte(pDt.Rows[j]["BarPhyDr_LockState"]) : (byte)0;
                            aDoor.BarPhyDr_IntrLghLvl = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhyDr_IntrLghLvl"]) ? Convert.ToInt32(pDt.Rows[j]["BarPhyDr_IntrLghLvl"]) : 0;
                            aDoor.BarPhyDr_ExtrLghtLvl = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhyDr_ExtrLghtLvl"]) ? Convert.ToInt32(pDt.Rows[j]["BarPhyDr_ExtrLghtLvl"]) : 0;
                            aDoor.BarPhyDr_HasLck = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhyDr_HasLck"]) ? Convert.ToByte(pDt.Rows[j]["BarPhyDr_HasLck"]) : (byte)0;
                            aDoor.BarPhyDr_HasLght = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhyDr_HasLght"]) ? Convert.ToByte(pDt.Rows[j]["BarPhyDr_HasLght"]) : (byte)0;
                            aDoor.BarPhyDr_LckTyp = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhyDr_LckTyp"]) ? Convert.ToString(pDt.Rows[j]["BarPhyDr_LckTyp"]) : "";
                            aDoor.BarPhyDr_Temp = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhyDr_Temp"]) ? Convert.ToInt32(pDt.Rows[j]["BarPhyDr_Temp"]) : 0;
                            aDoor.BarPhyDr_IntndLckState = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhyDr_IntndLckState"]) ? Convert.ToByte(pDt.Rows[j]["BarPhyDr_IntndLckState"]) : (byte)0;
                            aDoor.BarPhyDr_Requestor = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhyDr_Requestor"]) ? Convert.ToInt32(pDt.Rows[j]["BarPhyDr_Requestor"]) : 0;

                            aDoor.BarPhyDr_Idx = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhyDr_Idx"]) ? Convert.ToInt32(pDt.Rows[j]["BarPhyDr_Idx"]) : 0;

                            aDoor.Bar_barId = helper_repository.CheckForDBNull(pDt.Rows[j]["Bar_barId"]) ? Convert.ToString(pDt.Rows[j]["Bar_barId"]) : "";
                            aDoor.GipNumber = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhy_GipN"]) ? Convert.ToInt32(pDt.Rows[j]["BarPhy_GipN"]) : 0;
                            aDoor.GipAddress = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhy_GipAddr"]) ? Convert.ToInt32(pDt.Rows[j]["BarPhy_GipAddr"]) : 0;

                            rdoorLst.Add(aDoor);
                        }
                    }
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - getBarPhyDoorFrmDt", this.GetType().Name);
            }
            return rdoorLst;
        }

        /// <summary>
        /// Retrieves a list of <see cref="BarPhyPluginGlobal"/> objects from the given DataTable based on the provided BarPhysicalPlugin ID.
        /// This method filters the rows in the DataTable by matching the BarPhyID and maps the data into a list of <see cref="BarPhyPluginGlobal"/> objects.
        /// </summary>
        /// <param name="dt1">The DataTable containing the raw data for the BarPhy Plugin Global configuration. The DataTable must contain the necessary columns for mapping.</param>
        /// <param name="pBarPhyID">The ID of the BarPhysicalPlugin to filter the rows by.</param>
        /// <returns>
        /// A list of <see cref="BarPhyPluginGlobal"/> objects representing the filtered rows from the DataTable.
        /// If no rows match the provided BarPhysicalPlugin ID, the method returns null.
        /// </returns>
        /// <exception cref="Exception">If an error occurs while processing the DataTable or mapping the data.</exception>
        private List<BarPhyPluginGlobal>? getBarPhyGlobalFrmDt(DataTable dt1, int pBarPhyID)
        {
            List<BarPhyPluginGlobal> rglobalLst = new();
            try
            {
                if (dt1.AsEnumerable().Any(w => w.Field<int>("BarPhyGbl_BarPhyID") == pBarPhyID))
                {
                    //Group the config details by BarPhyID from parent table
                    DataTable pDt = dt1.AsEnumerable().Where(w => w.Field<int>("BarPhyGbl_BarPhyID") == pBarPhyID).CopyToDataTable();
                    for (int j = 0; j < pDt.Rows.Count; j++)
                    {
                        BarPhyPluginGlobal aGlobal = new BarPhyPluginGlobal();

                        aGlobal.BarPhyGbl_Id = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhyGbl_Id"]) ? Convert.ToInt32(pDt.Rows[j]["BarPhyGbl_Id"]) : 0;
                        aGlobal.BarPhy_Id = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhyGbl_BarPhyID"]) ? Convert.ToInt32(pDt.Rows[j]["BarPhyGbl_BarPhyID"]) : 0;
                        aGlobal.BarPhyGbl_IsCommUp = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhyGbl_IsCommUp"]) ? Convert.ToByte(pDt.Rows[j]["BarPhyGbl_IsCommUp"]) : (byte)0;

                        aGlobal.Bar_barId = helper_repository.CheckForDBNull(pDt.Rows[j]["Bar_barId"]) ? Convert.ToString(pDt.Rows[j]["Bar_barId"]) : "";
                        aGlobal.GipNumber = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhy_GipN"]) ? Convert.ToInt32(pDt.Rows[j]["BarPhy_GipN"]) : 0;
                        aGlobal.GipAddress = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhy_GipAddr"]) ? Convert.ToInt32(pDt.Rows[j]["BarPhy_GipAddr"]) : 0;

                        rglobalLst.Add(aGlobal);
                    }
                }
                else
                {
                    return null;
                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - getBarPhyGlobalFrmDt", this.GetType().Name);
            }
            return rglobalLst;
        }

        /// <summary>
        /// Retrieves a list of <see cref="BarPhyPluginPower"/> objects from the given DataTable based on the provided BarPhysicalPlugin ID.
        /// This method filters the rows in the DataTable by matching the BarPhyID and maps the data into a list of <see cref="BarPhyPluginPower"/> objects.
        /// </summary>
        /// <param name="dt1">The DataTable containing the raw data for the BarPhy Plugin Power configuration. The DataTable must contain the necessary columns for mapping.</param>
        /// <param name="pBarPhyID">The ID of the BarPhysicalPlugin to filter the rows by.</param>
        /// <returns>
        /// A list of <see cref="BarPhyPluginPower"/> objects representing the filtered rows from the DataTable.
        /// If no rows match the provided BarPhysicalPlugin ID, the method returns null.
        /// </returns>
        /// <exception cref="Exception">If an error occurs while processing the DataTable or mapping the data.</exception>
        private List<BarPhyPluginPower>? getBarPhyPowerFrmDt(DataTable dt1, int pBarPhyID)
        {
            List<BarPhyPluginPower> rpowerLst = new();
            try
            {
                if (dt1.AsEnumerable().Any(w => w.Field<int>("BarPhyPwr_BarPhyID") == pBarPhyID))
                {
                    //Group the config details by BarPhyID from parent table
                    DataTable pDt = dt1.AsEnumerable().Where(w => w.Field<int>("BarPhyPwr_BarPhyID") == pBarPhyID).CopyToDataTable();
                    for (int j = 0; j < pDt.Rows.Count; j++)
                    {
                        BarPhyPluginPower aPower = new BarPhyPluginPower();

                        aPower.BarPhyPwr_ID = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhyPwr_ID"]) ? Convert.ToInt32(pDt.Rows[j]["BarPhyPwr_ID"]) : 0;
                        aPower.BarPhy_Id = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhyPwr_BarPhyID"]) ? Convert.ToInt32(pDt.Rows[j]["BarPhyPwr_BarPhyID"]) : 0;
                        aPower.BarPhyPwr_MainCnctd = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhyPwr_MainCnctd"]) ? Convert.ToByte(pDt.Rows[j]["BarPhyPwr_MainCnctd"]) : (byte)0;
                        aPower.BarPhyPwr_BtryOK = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhyPwr_BtryOK"]) ? Convert.ToByte(pDt.Rows[j]["BarPhyPwr_BtryOK"]) : (byte)0;
                        aPower.BarPhyPwr_BtryLvl = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhyPwr_BarPhyID"]) ? Convert.ToInt32(pDt.Rows[j]["BarPhyPwr_BarPhyID"]) : 0;

                        aPower.Bar_barId = helper_repository.CheckForDBNull(pDt.Rows[j]["Bar_barId"]) ? Convert.ToString(pDt.Rows[j]["Bar_barId"]) : "";
                        aPower.GipNumber = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhy_GipN"]) ? Convert.ToInt32(pDt.Rows[j]["BarPhy_GipN"]) : 0;
                        aPower.GipAddress = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhy_GipAddr"]) ? Convert.ToInt32(pDt.Rows[j]["BarPhy_GipAddr"]) : 0;

                        rpowerLst.Add(aPower);
                    }
                }
                else
                {
                    return null;
                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - getBarPhyPowerFrmDt", this.GetType().Name);
            }
            return rpowerLst;
        }

        /// <summary>
        /// Retrieves a list of <see cref="BarPhyPluginRefill"/> objects from the given DataTable based on the provided BarPhysicalPlugin ID.
        /// This method filters the rows in the DataTable by matching the BarPhyID and maps the data into a list of <see cref="BarPhyPluginRefill"/> objects.
        /// </summary>
        /// <param name="dt1">The DataTable containing the raw data for the BarPhy Plugin Refill configuration. The DataTable must contain the necessary columns for mapping.</param>
        /// <param name="pBarPhyID">The ID of the BarPhysicalPlugin to filter the rows by.</param>
        /// <returns>
        /// A list of <see cref="BarPhyPluginRefill"/> objects representing the filtered rows from the DataTable.
        /// If no rows match the provided BarPhysicalPlugin ID, the method returns null.
        /// </returns>
        /// <exception cref="Exception">If an error occurs while processing the DataTable or mapping the data.</exception>
        private List<BarPhyPluginRefill>? getBarPhyRefillFrmDt(DataTable dt1, int pBarPhyID)
        {
            List<BarPhyPluginRefill> rrefillLst = new();
            try
            {
                if (dt1.AsEnumerable().Any(w => w.Field<int>("BarPhyRfl_BarPhyID") == pBarPhyID))
                {
                    //Group the config details by BarPhyID from parent table
                    DataTable pDt = dt1.AsEnumerable().Where(w => w.Field<int>("BarPhyRfl_BarPhyID") == pBarPhyID).CopyToDataTable();

                    for (int j = 0; j < pDt.Rows.Count; j++)
                    {
                        BarPhyPluginRefill aRefill = new BarPhyPluginRefill();

                        aRefill.BarPhyRfl_ID = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhyRfl_ID"]) ? Convert.ToInt32(pDt.Rows[j]["BarPhyRfl_ID"]) : 0;
                        aRefill.BarPhy_Id = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhyRfl_BarPhyID"]) ? Convert.ToInt32(pDt.Rows[j]["BarPhyRfl_BarPhyID"]) : 0;
                        aRefill.BarPhyRfl_RflState = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhyRfl_RflState"]) ? Convert.ToByte(pDt.Rows[j]["BarPhyRfl_RflState"]) : (byte)0;
                        aRefill.BarPhyRfl_RflLckState = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhyRfl_RflLckState"]) ? Convert.ToByte(pDt.Rows[j]["BarPhyRfl_RflLckState"]) : (byte)0;
                        aRefill.BarPhyRfl_RflLedIsOn = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhyRfl_RflLedIsOn"]) ? Convert.ToByte(pDt.Rows[j]["BarPhyRfl_RflLedIsOn"]) : (byte)0;
                        aRefill.Bar_barId = helper_repository.CheckForDBNull(pDt.Rows[j]["Bar_barId"]) ? Convert.ToString(pDt.Rows[j]["Bar_barId"]) : "";
                        aRefill.GipNumber = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhy_GipN"]) ? Convert.ToInt32(pDt.Rows[j]["BarPhy_GipN"]) : 0;
                        aRefill.GipAddress = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhy_GipAddr"]) ? Convert.ToInt32(pDt.Rows[j]["BarPhy_GipAddr"]) : 0;

                        rrefillLst.Add(aRefill);
                    }
                }
                else
                {
                    return null;
                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - getBarPhyRefillFrmDt", this.GetType().Name);
            }
            return rrefillLst;
        }

        /// <summary>
        /// Retrieves a list of <see cref="BarPhyPluginSafe"/> objects from the given DataTable based on the provided BarPhysicalPlugin ID.
        /// This method filters the rows in the DataTable by matching the BarPhyID and maps the data into a list of <see cref="BarPhyPluginSafe"/> objects.
        /// </summary>
        /// <param name="dt1">The DataTable containing the raw data for the BarPhy Plugin Safe configuration. The DataTable must contain the necessary columns for mapping.</param>
        /// <param name="pBarPhyID">The ID of the BarPhysicalPlugin to filter the rows by.</param>
        /// <returns>
        /// A list of <see cref="BarPhyPluginSafe"/> objects representing the filtered rows from the DataTable.
        /// If no rows match the provided BarPhysicalPlugin ID, the method returns null.
        /// </returns>
        /// <exception cref="Exception">If an error occurs while processing the DataTable or mapping the data.</exception>
        private List<BarPhyPluginSafe>? getBarPhySafeFrmDt(DataTable dt1, int pBarPhyID)
        {
            List<BarPhyPluginSafe> rsafeLst = new();
            try
            {

                if (dt1.AsEnumerable().Any(w => w.Field<int>("BarPhySf_BarPhyID") == pBarPhyID))
                {
                    //Group the config details by BarPhyID from parent table
                    DataTable pDt = dt1.AsEnumerable().Where(w => w.Field<int>("BarPhySf_BarPhyID") == pBarPhyID).CopyToDataTable();

                    for (int j = 0; j < pDt.Rows.Count; j++)
                    {
                        BarPhyPluginSafe aSafe = new BarPhyPluginSafe();

                        aSafe.BarPhySf_ID = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhySf_ID"]) ? Convert.ToInt32(pDt.Rows[j]["BarPhySf_ID"]) : 0;
                        aSafe.BarPhy_Id = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhySf_BarPhyID"]) ? Convert.ToInt32(pDt.Rows[j]["BarPhySf_BarPhyID"]) : 0;
                        aSafe.BarPhySf_Cnctd = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhySf_Cnctd"]) ? Convert.ToByte(pDt.Rows[j]["BarPhySf_Cnctd"]) : (byte)0;
                        aSafe.BarPhySf_Lckd = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhySf_Lckd"]) ? Convert.ToByte(pDt.Rows[j]["BarPhySf_Lckd"]) : (byte)0;
                        aSafe.Bar_barId = helper_repository.CheckForDBNull(pDt.Rows[j]["Bar_barId"]) ? Convert.ToString(pDt.Rows[j]["Bar_barId"]) : "";
                        aSafe.GipNumber = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhy_GipN"]) ? Convert.ToInt32(pDt.Rows[j]["BarPhy_GipN"]) : 0;
                        aSafe.GipAddress = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhy_GipAddr"]) ? Convert.ToInt32(pDt.Rows[j]["BarPhy_GipAddr"]) : 0;

                        rsafeLst.Add(aSafe);
                    }
                }
                else
                {
                    return null;
                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - getBarPhySafeFrmDt", this.GetType().Name);
            }
            return rsafeLst;
        }

        /// <summary>
        /// Retrieves a list of <see cref="BarPhyPluginWiPort"/> objects from the given DataTable based on the provided BarPhysicalPlugin ID.
        /// This method filters the rows in the DataTable by matching the BarPhyID and maps the data into a list of <see cref="BarPhyPluginWiPort"/> objects.
        /// </summary>
        /// <param name="dt1">The DataTable containing the raw data for the BarPhy Plugin WiPort configuration. The DataTable must contain the necessary columns for mapping.</param>
        /// <param name="pBarPhyID">The ID of the BarPhysicalPlugin to filter the rows by.</param>
        /// <returns>
        /// A list of <see cref="BarPhyPluginWiPort"/> objects representing the filtered rows from the DataTable.
        /// If no rows match the provided BarPhysicalPlugin ID, the method returns null.
        /// </returns>
        /// <exception cref="Exception">If an error occurs while processing the DataTable or mapping the data.</exception>
        private List<BarPhyPluginWiPort>? getBarPhyWiPortFrmDt(DataTable dt1, int pBarPhyID)
        {
            List<BarPhyPluginWiPort> rwiportLst = new();
            try
            {
                if (dt1.AsEnumerable().Any(w => w.Field<int>("BarPhyWip_BarPhyID") == pBarPhyID))
                {
                    //Group the config details by BarPhyID from parent table
                    DataTable pDt = dt1.AsEnumerable().Where(w => w.Field<int>("BarPhyWip_BarPhyID") == pBarPhyID).CopyToDataTable();
                    for (int j = 0; j < pDt.Rows.Count; j++)
                    {
                        BarPhyPluginWiPort aWiport = new BarPhyPluginWiPort();

                        aWiport.BarPhyWip_Id = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhyWip_ID"]) ? Convert.ToInt32(pDt.Rows[j]["BarPhyWip_ID"]) : 0;
                        aWiport.BarPhy_Id = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhyWip_BarPhyID"]) ? Convert.ToInt32(pDt.Rows[j]["BarPhyWip_BarPhyID"]) : 0;

                        aWiport.BarPhyWip_Mode = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhyWip_Mode"]) ? Convert.ToString(pDt.Rows[j]["BarPhyWip_Mode"]) : "";
                        aWiport.BarPhyWip_IpAddr = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhyWip_IpAddr"]) ? Convert.ToString(pDt.Rows[j]["BarPhyWip_IpAddr"]) : "";
                        aWiport.BarPhyWip_SwVerson = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhyWip_SwVerson"]) ? Convert.ToInt32(pDt.Rows[j]["BarPhyWip_SwVerson"]) : 0;
                        aWiport.BarPhyWip_FileNm = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhyWip_FileNm"]) ? Convert.ToString(pDt.Rows[j]["BarPhyWip_FileNm"]) : "";
                        aWiport.BarPhyWip_FaultRsn = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhyWip_FaultRsn"]) ? Convert.ToByte(pDt.Rows[j]["BarPhyWip_FaultRsn"]) : (byte)0;
                        aWiport.BarPhyWip_ParamsValid = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhyWip_ParamsValid"]) ? Convert.ToByte(pDt.Rows[j]["BarPhyWip_ParamsValid"]) : (byte)0;
                        aWiport.BarPhyWip_MacAddr = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhyWip_MacAddr"]) ? Convert.ToString(pDt.Rows[j]["BarPhyWip_MacAddr"]) : "";

                        aWiport.Bar_barId = helper_repository.CheckForDBNull(pDt.Rows[j]["Bar_barId"]) ? Convert.ToString(pDt.Rows[j]["Bar_barId"]) : "";
                        aWiport.GipNumber = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhy_GipN"]) ? Convert.ToInt32(pDt.Rows[j]["BarPhy_GipN"]) : 0;
                        aWiport.GipAddress = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhy_GipAddr"]) ? Convert.ToInt32(pDt.Rows[j]["BarPhy_GipAddr"]) : 0;

                        rwiportLst.Add(aWiport);
                    }
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - getBarPhyWiPortFrmDt", this.GetType().Name);
            }
            return rwiportLst;
        }

        /// <summary>
        /// Retrieves a list of <see cref="BarPhyPluginXport"/> objects from the provided DataTable based on the provided BarPhysicalPlugin ID (BarPhyID).
        /// This method filters the rows in the DataTable by the BarPhyID and maps the data into a list of <see cref="BarPhyPluginXport"/> objects.
        /// </summary>
        /// <param name="dt1">The DataTable containing the raw data for the BarPhy Plugin Xport configuration. The DataTable must contain the necessary columns for mapping.</param>
        /// <param name="pBarPhyID">The BarPhysicalPlugin ID (BarPhyID) used to filter the rows in the DataTable.</param>
        /// <returns>
        /// A list of <see cref="BarPhyPluginXport"/> objects representing the filtered rows from the DataTable.
        /// If no rows match the provided BarPhyID, the method returns null.
        /// </returns>
        /// <exception cref="Exception">Thrown if an error occurs while processing the DataTable or mapping the data.</exception>
        private List<BarPhyPluginXport>? getBarPhyXportFrmDt(DataTable dt1, int pBarPhyID)
        {
            List<BarPhyPluginXport> rXportLst = new();

            try
            {
                if (dt1.AsEnumerable().Any(w => w.Field<int>("BarPhyXp_BarPhyID") == pBarPhyID))
                {
                    //Group the config details by BarPhyID from parent table
                    DataTable pDt = dt1.AsEnumerable().Where(w => w.Field<int>("BarPhyXp_BarPhyID") == pBarPhyID).CopyToDataTable();

                    for (int j = 0; j < pDt.Rows.Count; j++)
                    {
                        BarPhyPluginXport xport = new BarPhyPluginXport();

                        xport.BarPhyXp_Id = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhyXp_Id"]) ? Convert.ToInt32(pDt.Rows[j]["BarPhyXp_Id"]) : 0;
                        xport.BarPhy_Id = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhyXp_BarPhyID"]) ? Convert.ToInt32(pDt.Rows[j]["BarPhyXp_BarPhyID"]) : 0;
                        xport.BarPhyXp_Mode = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhyXp_Mode"]) ? Convert.ToString(pDt.Rows[j]["BarPhyXp_Mode"]) : "";
                        xport.BarPhyXp_IpAddr = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhyXp_IpAddr"]) ? Convert.ToString(pDt.Rows[j]["BarPhyXp_IpAddr"]) : "";
                        xport.BarPhyXp_SwVerson = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhyXp_SwVerson"]) ? Convert.ToInt32(pDt.Rows[j]["BarPhyXp_SwVerson"]) : 0;
                        xport.BarPhyXp_FileNm = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhyXp_FileNm"]) ? Convert.ToString(pDt.Rows[j]["BarPhyXp_FileNm"]) : "";
                        xport.BarPhyXp_FaultRsn = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhyXp_FaultRsn"]) ? Convert.ToByte(pDt.Rows[j]["BarPhyXp_FaultRsn"]) : (byte)0;
                        xport.BarPhyXp_ParamsValid = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhyXp_ParamsValid"]) ? Convert.ToByte(pDt.Rows[j]["BarPhyXp_ParamsValid"]) : (byte)0;
                        xport.BarPhyXp_MacAddr = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhyXp_MacAddr"]) ? Convert.ToString(pDt.Rows[j]["BarPhyXp_MacAddr"]) : "";

                        xport.Bar_barId = helper_repository.CheckForDBNull(pDt.Rows[j]["Bar_barId"]) ? Convert.ToString(pDt.Rows[j]["Bar_barId"]) : "";
                        xport.GipNumber = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhy_GipN"]) ? Convert.ToInt32(pDt.Rows[j]["BarPhy_GipN"]) : 0;
                        xport.GipAddress = helper_repository.CheckForDBNull(pDt.Rows[j]["BarPhy_GipAddr"]) ? Convert.ToInt32(pDt.Rows[j]["BarPhy_GipAddr"]) : 0;

                        rXportLst.Add(xport);
                    }
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - getBarPhyXportFrmDt", this.GetType().Name);
            }
            return rXportLst;
        }

        /// <summary>
        /// Retrieves a <see cref="BarPhyPluginZigbee"/> object from the provided DataTable based on the provided BarPhysicalPlugin ID (BarPhyID).
        /// This method filters the rows in the DataTable by the BarPhyID and maps the data into a <see cref="BarPhyPluginZigbee"/> object.
        /// </summary>
        /// <param name="dt1">The DataTable containing the raw data for the BarPhy Plugin Zigbee configuration. The DataTable must contain the necessary columns for mapping.</param>
        /// <param name="pBarPhyID">The BarPhysicalPlugin ID (BarPhyID) used to filter the rows in the DataTable.</param>
        /// <returns>
        /// A <see cref="BarPhyPluginZigbee"/> object representing the filtered row from the DataTable. If no rows match the provided BarPhyID, the method returns null.
        /// </returns>
        /// <exception cref="Exception">Thrown if an error occurs while processing the DataTable or mapping the data.</exception>
        private BarPhyPluginZigbee? getBarPhyZigbeeFrmDt(DataTable dt1, int pBarPhyID)
        {
            BarPhyPluginZigbee rZigbeeObj = new();

            try
            {
                if (dt1.AsEnumerable().Any(w => w.Field<int>("BarPhyZig_BarPhyID") == pBarPhyID))
                {
                    //Group the config details by BarPhyID from parent table
                    DataTable pDt = dt1.AsEnumerable().Where(w => w.Field<int>("BarPhyZig_BarPhyID") == pBarPhyID).CopyToDataTable();

                    rZigbeeObj.BarPhyZig_Id = helper_repository.CheckForDBNull(pDt.Rows[0]["BarPhyZig_Id"]) ? Convert.ToInt32(pDt.Rows[0]["BarPhyZig_Id"]) : 0;
                    rZigbeeObj.BarPhy_Id = helper_repository.CheckForDBNull(pDt.Rows[0]["BarPhyZig_BarPhyID"]) ? Convert.ToInt32(pDt.Rows[0]["BarPhyZig_BarPhyID"]) : 0;
                    rZigbeeObj.BarPhyZig_LinkState = helper_repository.CheckForDBNull(pDt.Rows[0]["BarPhyZig_LinkState"]) ? Convert.ToByte(pDt.Rows[0]["BarPhyZig_LinkState"]) : (byte)0;
                    rZigbeeObj.BarPhyZig_PrtnrNakCnt = helper_repository.CheckForDBNull(pDt.Rows[0]["BarPhyZig_PrtnrNakCnt"]) ? Convert.ToInt32(pDt.Rows[0]["BarPhyZig_PrtnrNakCnt"]) : 0;
                    rZigbeeObj.BarPhyZig_PrtnrRbtCnt = helper_repository.CheckForDBNull(pDt.Rows[0]["BarPhyZig_PrtnrRbtCnt"]) ? Convert.ToInt32(pDt.Rows[0]["BarPhyZig_PrtnrRbtCnt"]) : 0;
                    rZigbeeObj.BarPhyZig_IpAddr = helper_repository.CheckForDBNull(pDt.Rows[0]["BarPhyZig_IpAddr"]) ? Convert.ToString(pDt.Rows[0]["BarPhyZig_IpAddr"]) : "";
                    rZigbeeObj.BarPhyZig_MacAddr = helper_repository.CheckForDBNull(pDt.Rows[0]["BarPhyZig_MacAddr"]) ? Convert.ToString(pDt.Rows[0]["BarPhyZig_MacAddr"]) : "";

                    rZigbeeObj.Bar_barId = helper_repository.CheckForDBNull(pDt.Rows[0]["Bar_barId"]) ? Convert.ToString(pDt.Rows[0]["Bar_barId"]) : "";
                    rZigbeeObj.GipNumber = helper_repository.CheckForDBNull(pDt.Rows[0]["BarPhy_GipN"]) ? Convert.ToInt32(pDt.Rows[0]["BarPhy_GipN"]) : 0;
                    rZigbeeObj.GipAddress = helper_repository.CheckForDBNull(pDt.Rows[0]["BarPhy_GipAddr"]) ? Convert.ToInt32(pDt.Rows[0]["BarPhy_GipAddr"]) : 0;
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - getBarPhyZigbeeFrmDt", this.GetType().Name);
            }
            return rZigbeeObj;
        }


        /// <summary>
        /// KRTK - 03/01/2023 - Inserts/updates a record in barphyplugin table using primary key. 0 for insertion, ID for updation
        /// </summary>
        /// <param name="bl">BarPhysicalPlugin</param>
        /// <returns>
        /// [Comretvalue] - Returns ID in error desc for insertion, 0 for updation, -1 for no matching record to update
        /// </returns>
        public Comretvalues SvBrPhyPlgn(BarPhysicalPlugin bl)
        {
            Comretvalues cmrt = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);

            try
            {

                dictionputassvar.Add("int_BarPhy_Id", (int)DataTypeId.Int);
                dictionputassvar.Add("int_BarPhy_BarId", (int)DataTypeId.Int);
                dictionputassvar.Add("int_BarPhy_BarModelId", (int)DataTypeId.Int);
                dictionputassvar.Add("var_BarPhy_PluginType", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_BarPhy_Name", (int)DataTypeId.VarChar);
                dictionputassvar.Add("int_BarPhy_GipN", (int)DataTypeId.Int);
                dictionputassvar.Add("int_BarPhy_GipAddr", (int)DataTypeId.Int);
                dictionputassvar.Add("int_BarPhy_Version", (int)DataTypeId.Int);
                dictionputassvar.Add("dt_BarPhy_LastUpdtd", (int)DataTypeId.DateTime);

                strbuild.Append("1" + helper_repository.colsep + bl.BarPhy_Id + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + bl.BarPhy_BarId + helper_repository.colsep);
                strbuild.Append("3" + helper_repository.colsep + bl.BarModelID + helper_repository.colsep);
                strbuild.Append("4" + helper_repository.colsep + bl.BarPhy_PluginType + helper_repository.colsep);
                strbuild.Append("5" + helper_repository.colsep + bl.BarPhy_Name + helper_repository.colsep);
                strbuild.Append("6" + helper_repository.colsep + bl.GipNumber + helper_repository.colsep);
                strbuild.Append("7" + helper_repository.colsep + bl.GipAddress + helper_repository.colsep);
                strbuild.Append("8" + helper_repository.colsep + bl.BarPhy_Version + helper_repository.colsep);
                strbuild.Append("9" + helper_repository.colsep + bl.BarPhy_LastUpdtd);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.BarPhyPlugin_Save", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    cmrt = new Comretvalues { Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() };
                }
                else
                {
                    cmrt = new Comretvalues { Comm_ErrorDesc = "-1|Failed" };
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- SvBrPhyPlgn", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- SvBrPhyPlgn" };
            }
            return cmrt;
        }

        /// <summary>
        /// KRTK - 02/01/2023 - Inserts/updates a record in barphypluginbluetooth table using primary key. 0 for insertion, ID for updation
        /// </summary>
        /// <param name="bl">BarPhyPluginBluetooth</param>
        /// <returns>
        /// [Comretvalue] - Returns ID in error desc for insertion, 0 for updation, -1 for no matching record to update
        /// </returns>
        public Comretvalues SvBrPhyPlgnBl(BarPhyPluginBluetooth bl)
        {
            Comretvalues cmrt = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);

            try
            {
                dictionputassvar.Add("int_BarPhyBle_Id", (int)DataTypeId.Int);
                dictionputassvar.Add("int_BarPhyBle_BarPhyID", (int)DataTypeId.Int);
                dictionputassvar.Add("var_BarPhyBle_Mode", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_BarPhyBle_BleAddr", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_BarPhyBlr_KcSerialVer", (int)DataTypeId.VarChar);

                strbuild.Append("1" + helper_repository.colsep + bl.BarPhyBle_Id + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + bl.BarPhy_Id + helper_repository.colsep);
                strbuild.Append("3" + helper_repository.colsep + bl.BarPhyBle_Mode + helper_repository.colsep);
                strbuild.Append("4" + helper_repository.colsep + bl.BarPhyBle_BleAddr + helper_repository.colsep);
                strbuild.Append("5" + helper_repository.colsep + bl.BarPhyBlr_KcSerialVer);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.BarPhyPluginBluetooth_Save", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    cmrt = new Comretvalues { Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() };
                }
                else
                {
                    cmrt = new Comretvalues { Comm_ErrorDesc = "-1|Failed" };
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- SvBrPhyPlgnBl", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- SvBrPhyPlgnBl" };
            }
            return cmrt;
        }

        /// <summary>
        /// KRTK - 02/01/2023 - Inserts/updates a record in barphypluginconfig table using primary key. 0 for insertion, ID for updation
        /// </summary>
        /// <param name="bl">BarPhyPluginConfig</param>
        /// <returns>
        /// [Comretvalue] - Returns ID in error desc for insertion, 0 for updation, -1 for no matching record to update
        /// </returns>
        public Comretvalues SvBrPhyPlgnCfg(BarPhyPluginConfig bl)
        {
            Comretvalues cmrt = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);

            try
            {
                dictionputassvar.Add("int_BarPhyCnfg_Id", (int)DataTypeId.Int);
                dictionputassvar.Add("int_BarPhyCnfg_BarPhyID", (int)DataTypeId.Int);
                dictionputassvar.Add("ty_BarPhyCnfg_CnfgSts", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("ty_BarPhyCnfg_IsMisCnfgd", (int)DataTypeId.TinyInt);

                strbuild.Append("1" + helper_repository.colsep + bl.BarPhyCnfg_Id + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + bl.BarPhy_Id + helper_repository.colsep);
                strbuild.Append("3" + helper_repository.colsep + bl.BarPhyCnfg_CnfgSts + helper_repository.colsep);
                strbuild.Append("4" + helper_repository.colsep + bl.BarPhyCnfg_IsMisCnfgd);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.BarPhyPluginConfig_Save", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    cmrt = new Comretvalues { Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() };
                }
                else
                {
                    cmrt = new Comretvalues { Comm_ErrorDesc = "-1|Failed" };
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- SvBrPhyPlgnCfg", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- SvBrPhyPlgnCfg" };
            }
            return cmrt;
        }

        /// <summary>
        /// KRTK - 02/01/2023 - Inserts/updates a record in barphyplugindatastore table using primary key. 0 for insertion, ID for updation
        /// </summary>
        /// <param name="bl">BarPhyPluginDatastore</param>
        /// <returns>
        /// [Comretvalue] - Returns ID in error desc for insertion, 0 for updation, -1 for no matching record to update
        /// </returns>
        public Comretvalues SvBrPhyPlgnDs(BarPhyPluginDatastore bl)
        {
            Comretvalues cmrt = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);

            try
            {
                dictionputassvar.Add("int_BarPhyDs_Id", (int)DataTypeId.Int);
                dictionputassvar.Add("int_BarPhyDs_BarPhyID", (int)DataTypeId.Int);
                dictionputassvar.Add("int_BarPhyDs_MxEvntSpce", (int)DataTypeId.Int);
                dictionputassvar.Add("ty_BarPhyDs_RstFlg", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("int_BarPhyDs_nEvnts", (int)DataTypeId.Int);
                dictionputassvar.Add("int_BarPhyDs_FrstEvntId", (int)DataTypeId.Int);
                dictionputassvar.Add("int_BarPhyDs_NxtEvntId", (int)DataTypeId.Int);
                dictionputassvar.Add("int_BarPhyDs_HeadOffst", (int)DataTypeId.Int);
                dictionputassvar.Add("int_BarPhyDs_TailOffst", (int)DataTypeId.Int);
                dictionputassvar.Add("int_BarPhyDs_CrntOffst", (int)DataTypeId.Int);
                dictionputassvar.Add("int_BarPhyDs_nRcrds", (int)DataTypeId.Int);
                dictionputassvar.Add("int_BarPhyDs_NxtRcrdOffst", (int)DataTypeId.Int);
                dictionputassvar.Add("bg_BarPhyDs_RcrdFreeSpce", (int)DataTypeId.BigInt);
                dictionputassvar.Add("int_BarPhyDs_DataSz", (int)DataTypeId.Int);
                dictionputassvar.Add("bg_BarPhyDs_MxEvntId", (int)DataTypeId.BigInt);

                strbuild.Append("1" + helper_repository.colsep + bl.BarPhyDs_Id + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + bl.BarPhy_Id + helper_repository.colsep);
                strbuild.Append("3" + helper_repository.colsep + bl.BarPhyDs_MxEvntSpce + helper_repository.colsep);
                strbuild.Append("4" + helper_repository.colsep + bl.BarPhyDs_RstFlg + helper_repository.colsep);
                strbuild.Append("5" + helper_repository.colsep + bl.BarPhyDs_nEvnts + helper_repository.colsep);
                strbuild.Append("6" + helper_repository.colsep + bl.BarPhyDs_FrstEvntId + helper_repository.colsep);
                strbuild.Append("7" + helper_repository.colsep + bl.BarPhyDs_NxtEvntId + helper_repository.colsep);
                strbuild.Append("8" + helper_repository.colsep + bl.BarPhyDs_HeadOffst + helper_repository.colsep);
                strbuild.Append("9" + helper_repository.colsep + bl.BarPhyDs_TailOffst + helper_repository.colsep);
                strbuild.Append("10" + helper_repository.colsep + bl.BarPhyDs_CrntOffst + helper_repository.colsep);
                strbuild.Append("11" + helper_repository.colsep + bl.BarPhyDs_nRcrds + helper_repository.colsep);
                strbuild.Append("12" + helper_repository.colsep + bl.BarPhyDs_NxtRcrdOffst + helper_repository.colsep);
                strbuild.Append("13" + helper_repository.colsep + bl.BarPhyDs_RcrdFreeSpce + helper_repository.colsep);
                strbuild.Append("14" + helper_repository.colsep + bl.BarPhyDs_DataSz + helper_repository.colsep);
                strbuild.Append("15" + helper_repository.colsep + bl.BarPhyDs_MxEvntId);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.BarPhyPluginDatastore_Save", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    cmrt = new Comretvalues { Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() };
                }
                else
                {
                    cmrt = new Comretvalues { Comm_ErrorDesc = "-1|Failed" };
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- SvBrPhyPlgnDs", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- SvBrPhyPlgnDs" };
            }
            return cmrt;
        }

        /// <summary>
        /// KRTK - 03/01/2023 - Inserts/updates a record in barphyplugindirectcomm table using primary key. 0 for insertion, ID for updation
        /// </summary>
        /// <param name="bl">BarPhyPluginDirectcomm</param>
        /// <returns>
        /// [Comretvalue] - Returns ID in error desc for insertion, 0 for updation, -1 for no matching record to update
        /// </returns>
        public Comretvalues SvBrPhyPlgnDc(BarPhyPluginDirectcomm bl)
        {
            Comretvalues cmrt = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);

            try
            {
                dictionputassvar.Add("int_BarPhyDc_Id", (int)DataTypeId.Int);
                dictionputassvar.Add("int_BarPhyDc_BarPhyID", (int)DataTypeId.Int);
                dictionputassvar.Add("int_BarPhyDc_MsgCount", (int)DataTypeId.Int);
                dictionputassvar.Add("int_BarPhyDc_CRCCount", (int)DataTypeId.Int);
                dictionputassvar.Add("int_BarPhyDc_GipTimeoutCount", (int)DataTypeId.Int);

                strbuild.Append("1" + helper_repository.colsep + bl.BarPhyDc_Id + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + bl.BarPhy_Id + helper_repository.colsep);
                strbuild.Append("3" + helper_repository.colsep + bl.BarPhyDc_MsgCount + helper_repository.colsep);
                strbuild.Append("4" + helper_repository.colsep + bl.BarPhyDc_CRCCount + helper_repository.colsep);
                strbuild.Append("5" + helper_repository.colsep + bl.BarPhyDc_GipTimeoutCount);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.BarPhyPluginDirectcomm_Save", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    cmrt = new Comretvalues { Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() };
                }
                else
                {
                    cmrt = new Comretvalues { Comm_ErrorDesc = "-1|Failed" };
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- SvBrPhyPlgnDc", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- SvBrPhyPlgnDc" };
            }
            return cmrt;
        }

        /// <summary>
        /// KRTK - 11/01/2023 - Inserts/updates a records in barphyplugindoor table using primary key. 0 for insertion, ID for updation
        /// KRTK - 03/12/2025 - Added BarPhyDr_Requestor
        /// </summary>
        /// <param name="dr">List of BarPhyPluginDoor</param>
        /// <returns>
        /// [Comretvalue] - Returns ID in error desc for insertion, 0 for updation, -1 for no matching record to update
        /// </returns>
        public Comretvalues SvBrPhyPlgnDr(List<BarPhyPluginDoor> dr)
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
                // if (!DeleteBarPhyPluginDoor(dr.First().BarPhy_Id).Comm_ErrorDesc.Contains("-1"))
                // {
                dictionputassvar.Add("int_BarPhyDr_Id", (int)DataTypeId.Int);
                dictionputassvar.Add("int_BarPhyDr_BarPhyID", (int)DataTypeId.Int);
                dictionputassvar.Add("ty_BarPhyDr_DoorState", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("ty_BarPhyDr_LockState", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("int_BarPhyDr_IntrLghLvl", (int)DataTypeId.Int);
                dictionputassvar.Add("int_BarPhyDr_ExtrLghtLvl", (int)DataTypeId.Int);
                dictionputassvar.Add("ty_BarPhyDr_HasLck", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("ty_BarPhyDr_HasLght", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("var_BarPhyDr_LckTyp", (int)DataTypeId.VarChar);
                dictionputassvar.Add("int_BarPhyDr_Temp", (int)DataTypeId.Int);
                dictionputassvar.Add("ty_BarPhyDr_IntndLckState", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("int_BarPhyDr_Requestor", (int)DataTypeId.Int);
                dictionputassvar.Add("int_BarPhyDr_Idx", (int)DataTypeId.Int);

                arrstrbuld = new string[dr.Count];
                arrspname = new string[dr.Count];
                arrtcmddb = new MySqlCommand[dr.Count];

                foreach (var i in dr)
                {

                    strbuild.Append("1" + helper_repository.colsep + i.BarPhyDr_Id + helper_repository.colsep);
                    strbuild.Append("2" + helper_repository.colsep + i.BarPhy_Id + helper_repository.colsep);
                    strbuild.Append("3" + helper_repository.colsep + i.BarPhyDr_DoorState + helper_repository.colsep);
                    strbuild.Append("4" + helper_repository.colsep + i.BarPhyDr_LockState + helper_repository.colsep);
                    strbuild.Append("5" + helper_repository.colsep + i.BarPhyDr_IntrLghLvl + helper_repository.colsep);
                    strbuild.Append("6" + helper_repository.colsep + i.BarPhyDr_ExtrLghtLvl + helper_repository.colsep);
                    strbuild.Append("7" + helper_repository.colsep + i.BarPhyDr_HasLck + helper_repository.colsep);
                    strbuild.Append("8" + helper_repository.colsep + i.BarPhyDr_HasLght + helper_repository.colsep);
                    strbuild.Append("9" + helper_repository.colsep + i.BarPhyDr_LckTyp + helper_repository.colsep);
                    strbuild.Append("10" + helper_repository.colsep + i.BarPhyDr_Temp + helper_repository.colsep);
                    strbuild.Append("11" + helper_repository.colsep + i.BarPhyDr_IntndLckState + helper_repository.colsep);
                    strbuild.Append("12" + helper_repository.colsep + i.BarPhyDr_Requestor + helper_repository.colsep);
                    strbuild.Append("13" + helper_repository.colsep + i.BarPhyDr_Idx);

                    cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                    arrstrbuld[intCount] = strbuild.ToString();
                    arrtcmddb[intCount] = cmddb;
                    arrspname[intCount] = "S5NTP.BarPhyPluginDoor_Save";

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
                //}
                //else
                //{
                //    cmrt.Comm_ErrorDesc = "-1|Save Failed";
                //}

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- SvBrPhyPlgnDr", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- SvBrPhyPlgnDr" };
            }
            return cmrt;
        }

        /// <summary>
        /// SMR - 05/15/2024 - separate save for Intended Lock State
        /// KRTK - 03/12/2025 - Added BarPhyDr_Requestor
        /// </summary>
        /// <param name="dr"></param>
        /// <returns></returns>
        public Comretvalues SvDrIntndSte(List<BarPhyPluginDoor> dr)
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
                //if (!DeleteBarPhyPluginDoor(dr.First().BarPhy_Id).Comm_ErrorDesc.Contains("-1"))
                //{
                dictionputassvar.Add("int_BarPhyId", (int)DataTypeId.Int);
                dictionputassvar.Add("ty_IntndLckSte", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("int_BarPhyDr_BarPhyID", (int)DataTypeId.TinyInt);

                arrstrbuld = new string[dr.Count];
                arrspname = new string[dr.Count];
                arrtcmddb = new MySqlCommand[dr.Count];

                foreach (var i in dr)
                {
                    strbuild.Append("1" + helper_repository.colsep + i.BarPhyDr_Id + helper_repository.colsep);
                    strbuild.Append("2" + helper_repository.colsep + i.BarPhyDr_IntndLckState + helper_repository.colsep);
                    strbuild.Append("3" + helper_repository.colsep + i.BarPhy_Id);

                    cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                    arrstrbuld[intCount] = strbuild.ToString();
                    arrtcmddb[intCount] = cmddb;
                    arrspname[intCount] = "S5NTP.DrIntdSte_Updt";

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
                //}
                //else
                //{
                //    cmrt.Comm_ErrorDesc = "-1|Save Failed";
                //}

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- SvDrIntndSte", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- SvDrIntndSte" };
            }
            return cmrt;
        }

        /// <summary>
        /// SMR - 05/15/2024 - separate save for Actual Lock State
        /// KRTK - 03/19/2025 - Changed BarPhyDr_IntndLckState to BarPhyDr_LockState as it was causing mismatches in db
        /// </summary>
        /// <param name="dr"></param>
        /// <returns></returns>
        public Comretvalues SvDrActualLckSte(List<BarPhyPluginDoor> dr)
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
                //if (!DeleteBarPhyPluginDoor(dr.First().BarPhy_Id).Comm_ErrorDesc.Contains("-1"))
                //{
                dictionputassvar.Add("int_BarPhyId", (int)DataTypeId.Int);
                dictionputassvar.Add("ty_ActualLckSte", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("int_BarPhyDr_BarPhyID", (int)DataTypeId.TinyInt);

                arrstrbuld = new string[dr.Count];
                arrspname = new string[dr.Count];
                arrtcmddb = new MySqlCommand[dr.Count];

                foreach (var i in dr)
                {
                    strbuild.Append("1" + helper_repository.colsep + i.BarPhyDr_Id + helper_repository.colsep);
                    strbuild.Append("2" + helper_repository.colsep + i.BarPhyDr_LockState + helper_repository.colsep);
                    strbuild.Append("3" + helper_repository.colsep + i.BarPhy_Id);

                    cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                    arrstrbuld[intCount] = strbuild.ToString();
                    arrtcmddb[intCount] = cmddb;
                    arrspname[intCount] = "S5NTP.DrActLckSte_Updt";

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
                //}
                //else
                //{
                //    cmrt.Comm_ErrorDesc = "-1|Save Failed";
                //}

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- SvDrActualLckSte", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- SvDrActualLckSte" };
            }
            return cmrt;
        }

        /// <summary>
        /// KRTK - 02/01/2024 - Inserts/updates a record in barphyplugindoor table using primary key. 0 for insertion, ID for updation
        /// KRTK - 03/12/2025 - Added BarPhyDr_Requestor
        /// </summary>
        /// <param name="dr">BarPhyPluginDoor</param>
        /// <returns>
        /// [Comretvalue] - Returns ID in error desc for insertion, 0 for updation, -1 for no matching record to update
        /// </returns>
        public Comretvalues SvBrPhyPlgnDr(BarPhyPluginDoor dr)
        {
            Comretvalues cmrt = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);

            try
            {

                dictionputassvar.Add("int_BarPhyDr_Id", (int)DataTypeId.Int);
                dictionputassvar.Add("int_BarPhyDr_BarPhyID", (int)DataTypeId.Int);
                dictionputassvar.Add("ty_BarPhyDr_DoorState", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("ty_BarPhyDr_LockState", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("int_BarPhyDr_IntrLghLvl", (int)DataTypeId.Int);
                dictionputassvar.Add("int_BarPhyDr_ExtrLghtLvl", (int)DataTypeId.Int);
                dictionputassvar.Add("ty_BarPhyDr_HasLck", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("ty_BarPhyDr_HasLght", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("var_BarPhyDr_LckTyp", (int)DataTypeId.VarChar);
                dictionputassvar.Add("int_BarPhyDr_Temp", (int)DataTypeId.Int);
                dictionputassvar.Add("ty_BarPhyDr_IntndLckState", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("int_BarPhyDr_Requestor", (int)DataTypeId.Int);
                dictionputassvar.Add("int_BarPhyDr_Idx", (int)DataTypeId.Int);

                strbuild.Append("1" + helper_repository.colsep + dr.BarPhyDr_Id + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + dr.BarPhy_Id + helper_repository.colsep);
                strbuild.Append("3" + helper_repository.colsep + dr.BarPhyDr_DoorState + helper_repository.colsep);
                strbuild.Append("4" + helper_repository.colsep + dr.BarPhyDr_LockState + helper_repository.colsep);
                strbuild.Append("5" + helper_repository.colsep + dr.BarPhyDr_IntrLghLvl + helper_repository.colsep);
                strbuild.Append("6" + helper_repository.colsep + dr.BarPhyDr_ExtrLghtLvl + helper_repository.colsep);
                strbuild.Append("7" + helper_repository.colsep + dr.BarPhyDr_HasLck + helper_repository.colsep);
                strbuild.Append("8" + helper_repository.colsep + dr.BarPhyDr_HasLght + helper_repository.colsep);
                strbuild.Append("9" + helper_repository.colsep + dr.BarPhyDr_LckTyp + helper_repository.colsep);
                strbuild.Append("10" + helper_repository.colsep + dr.BarPhyDr_Temp + helper_repository.colsep);
                strbuild.Append("11" + helper_repository.colsep + dr.BarPhyDr_IntndLckState + helper_repository.colsep);
                strbuild.Append("12" + helper_repository.colsep + dr.BarPhyDr_Requestor + helper_repository.colsep);
                strbuild.Append("13" + helper_repository.colsep + dr.BarPhyDr_Idx);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());
                dst1 = db1.DBTransact("S5NTP.BarPhyPluginDoor_Save", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

                if (dst1.Tables.Count > 0)
                {
                    cmrt.Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString();
                }
                else
                    cmrt.Comm_ErrorDesc = "-1|Failed";

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- SvBrPhyPlgnDr", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- SvBrPhyPlgnDr" };
            }
            return cmrt;
        }

        /// <summary>
        /// KRTK - 03/01/2023 - Inserts/updates a record in barphypluginglobal table using primary key. 0 for insertion, ID for updation
        /// </summary>
        /// <param name="bl">BarPhyPluginGlobal</param>
        /// <returns>
        /// [Comretvalue] - Returns ID in error desc for insertion, 0 for updation, -1 for no matching record to update
        /// </returns>
        public Comretvalues SvBrPhyPlgnGbl(BarPhyPluginGlobal bl)
        {
            Comretvalues cmrt = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);

            try
            {
                dictionputassvar.Add("int_BarPhyGbl_Id", (int)DataTypeId.Int);
                dictionputassvar.Add("int_BarPhyGbl_BarPhyID", (int)DataTypeId.Int);
                dictionputassvar.Add("ty_BarPhyGbl_IsCommUp", (int)DataTypeId.TinyInt);

                strbuild.Append("1" + helper_repository.colsep + bl.BarPhyGbl_Id + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + bl.BarPhy_Id + helper_repository.colsep);
                strbuild.Append("3" + helper_repository.colsep + bl.BarPhyGbl_IsCommUp);


                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.BarPhyPluginGlobal_Save", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    cmrt = new Comretvalues { Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() };
                }
                else
                {
                    cmrt = new Comretvalues { Comm_ErrorDesc = "-1|Failed" };
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- SvBrPhyPlgnGbl", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- SvBrPhyPlgnGbl" };
            }
            return cmrt;
        }

        /// <summary>
        /// KRTK - 03/01/2023 - Inserts/updates a record in barphypluginpower table using primary key. 0 for insertion, ID for updation
        /// </summary>
        /// <param name="bl">BarPhyPluginPower</param>
        /// <returns>
        /// [Comretvalue] - Returns ID in error desc for insertion, 0 for updation, -1 for no matching record to update
        /// </returns>
        public Comretvalues SvBrPhyPlgnPwr(BarPhyPluginPower bl)
        {
            Comretvalues cmrt = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);

            try
            {
                dictionputassvar.Add("int_BarPhyPwr_ID", (int)DataTypeId.Int);
                dictionputassvar.Add("int_BarPhyPwr_BarPhyID", (int)DataTypeId.Int);
                dictionputassvar.Add("ty_BarPhyPwr_MainCnctd", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("ty_BarPhyPwr_BtryOK", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("int_BarPhyPwr_BtryLvl", (int)DataTypeId.Int);

                strbuild.Append("1" + helper_repository.colsep + bl.BarPhyPwr_ID + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + bl.BarPhy_Id + helper_repository.colsep);
                strbuild.Append("3" + helper_repository.colsep + bl.BarPhyPwr_MainCnctd + helper_repository.colsep);
                strbuild.Append("4" + helper_repository.colsep + bl.BarPhyPwr_BtryOK + helper_repository.colsep);
                strbuild.Append("5" + helper_repository.colsep + bl.BarPhyPwr_BtryLvl);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.BarPhyPluginPower_Save", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    cmrt = new Comretvalues { Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() };
                }
                else
                {
                    cmrt = new Comretvalues { Comm_ErrorDesc = "-1|Failed" };
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- SvBrPhyPlgnPwr", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- SvBrPhyPlgnPwr" };
            }
            return cmrt;
        }

        /// <summary>
        /// KRTK - 03/01/2023 - Inserts/updates a record in barphypluginrefill table using primary key. 0 for insertion, ID for updation
        /// </summary>
        /// <param name="bl">BarPhyPluginRefill</param>
        /// <returns>
        /// [Comretvalue] - Returns ID in error desc for insertion, 0 for updation, -1 for no matching record to update
        /// </returns>
        public Comretvalues SvBrPhyPlgnRfl(BarPhyPluginRefill bl)
        {
            Comretvalues cmrt = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);

            try
            {
                dictionputassvar.Add("int_BarPhyRfl_ID", (int)DataTypeId.Int);
                dictionputassvar.Add("int_BarPhyRfl_BarPhyID", (int)DataTypeId.Int);
                dictionputassvar.Add("ty_BarPhyRfl_RflState", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("ty_BarPhyRfl_RflLckState", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("ty_BarPhyRfl_RflLedIsOn", (int)DataTypeId.TinyInt);

                strbuild.Append("1" + helper_repository.colsep + bl.BarPhyRfl_ID + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + bl.BarPhy_Id + helper_repository.colsep);
                strbuild.Append("3" + helper_repository.colsep + bl.BarPhyRfl_RflState + helper_repository.colsep);
                strbuild.Append("4" + helper_repository.colsep + bl.BarPhyRfl_RflLckState + helper_repository.colsep);
                strbuild.Append("5" + helper_repository.colsep + bl.BarPhyRfl_RflLedIsOn);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.BarPhyPluginRefill_Save", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    cmrt = new Comretvalues { Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() };
                }
                else
                {
                    cmrt = new Comretvalues { Comm_ErrorDesc = "-1|Failed" };
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- SvBrPhyPlgnRfl", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- SvBrPhyPlgnRfl" };
            }
            return cmrt;
        }

        /// <summary>
        /// KRTK - 03/01/2023 - Inserts/updates a record in barphypluginsafe table using primary key. 0 for insertion, ID for updation
        /// </summary>
        /// <param name="bl">BarPhyPluginSafe</param>
        /// <returns>
        /// [Comretvalue] - Returns ID in error desc for insertion, 0 for updation, -1 for no matching record to update
        /// </returns>
        public Comretvalues SvBrPhyPlgnSf(BarPhyPluginSafe bl)
        {
            Comretvalues cmrt = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);

            try
            {
                dictionputassvar.Add("int_BarPhySf_ID", (int)DataTypeId.Int);
                dictionputassvar.Add("int_BarPhySf_BarPhyID", (int)DataTypeId.Int);
                dictionputassvar.Add("ty_BarPhySf_Cnctd", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("ty_BarPhySf_Lckd", (int)DataTypeId.TinyInt);

                strbuild.Append("1" + helper_repository.colsep + bl.BarPhySf_ID + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + bl.BarPhy_Id + helper_repository.colsep);
                strbuild.Append("3" + helper_repository.colsep + bl.BarPhySf_Cnctd + helper_repository.colsep);
                strbuild.Append("4" + helper_repository.colsep + bl.BarPhySf_Lckd);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.BarPhyPluginSafe_Save", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    cmrt = new Comretvalues { Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() };
                }
                else
                {
                    cmrt = new Comretvalues { Comm_ErrorDesc = "-1|Failed" };
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- SvBrPhyPlgnSf", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- SvBrPhyPlgnSf" };
            }
            return cmrt;
        }

        /// <summary>
        /// KRTK - 03/01/2023 - Inserts/updates a record in barphypluginwiport table using primary key. 0 for insertion, ID for updation
        /// </summary>
        /// <param name="bl">BarPhyPluginWiPort</param>
        /// <returns>
        /// [Comretvalue] - Returns ID in error desc for insertion, 0 for updation, -1 for no matching record to update
        /// </returns>
        public Comretvalues SvBrPhyPlgnWp(BarPhyPluginWiPort bl)
        {
            Comretvalues cmrt = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);

            try
            {
                dictionputassvar.Add("int_BarPhyWip_Id", (int)DataTypeId.Int);
                dictionputassvar.Add("int_BarPhyWip_BarPhyID", (int)DataTypeId.Int);
                dictionputassvar.Add("var_BarPhyWip_Mode", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_BarPhyWip_IpAddr", (int)DataTypeId.VarChar);
                dictionputassvar.Add("int_BarPhyWip_SwVerson", (int)DataTypeId.Int);
                dictionputassvar.Add("var_BarPhyWip_FileNm", (int)DataTypeId.VarChar);
                dictionputassvar.Add("ty_BarPhyWip_FaultRsn", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("ty_BarPhyWip_ParamsValid", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("var_BarPhyWip_MacAddr", (int)DataTypeId.VarChar);

                strbuild.Append("1" + helper_repository.colsep + bl.BarPhyWip_Id + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + bl.BarPhy_Id + helper_repository.colsep);
                strbuild.Append("3" + helper_repository.colsep + bl.BarPhyWip_Mode + helper_repository.colsep);
                strbuild.Append("4" + helper_repository.colsep + bl.BarPhyWip_IpAddr + helper_repository.colsep);
                strbuild.Append("5" + helper_repository.colsep + bl.BarPhyWip_SwVerson + helper_repository.colsep);
                strbuild.Append("6" + helper_repository.colsep + bl.BarPhyWip_FileNm + helper_repository.colsep);
                strbuild.Append("7" + helper_repository.colsep + bl.BarPhyWip_FaultRsn + helper_repository.colsep);
                strbuild.Append("8" + helper_repository.colsep + bl.BarPhyWip_ParamsValid + helper_repository.colsep);
                strbuild.Append("9" + helper_repository.colsep + bl.BarPhyWip_MacAddr);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.BarPhyPluginWiPort_Save", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    cmrt = new Comretvalues { Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() };
                }
                else
                {
                    cmrt = new Comretvalues { Comm_ErrorDesc = "-1|Failed" };
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- SvBrPhyPlgnWp", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- SvBrPhyPlgnWp" };
            }
            return cmrt;
        }

        /// <summary>
        /// SMR - 07/18/2024 - Inserts/updates a record in BarPhyPluginZigbee table using primary key. 0 for insertion, ID for updation
        /// KRTK - 02/17/2025 - Added IP address and MAC address
        /// </summary>
        /// <param name="bl">BarPhyPluginWiPort</param>
        /// <returns>
        /// [Comretvalue] - Returns ID in error desc for insertion, 0 for updation, -1 for no matching record to update
        /// </returns>
        public Comretvalues SvBrPhyPlgnZig(BarPhyPluginZigbee bl)
        {
            Comretvalues cmrt = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);

            try
            {
                dictionputassvar.Add("int_BarPhyZig_Id", (int)DataTypeId.Int);
                dictionputassvar.Add("int_BarPhyZig_BarPhyID", (int)DataTypeId.Int);
                dictionputassvar.Add("var_BarPhyZig_Mode", (int)DataTypeId.VarChar);
                dictionputassvar.Add("int_BarPhyZig_PrtnrNakCnt", (int)DataTypeId.VarChar);
                dictionputassvar.Add("int_BarPhyZig_PrtnrRbtCnt", (int)DataTypeId.Int);
                dictionputassvar.Add("ty_BarPhyZig_LinkState", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_BarPhyZig_IpAddr", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_BarPhyZig_MacAddr", (int)DataTypeId.VarChar);

                strbuild.Append("1" + helper_repository.colsep + bl.BarPhyZig_Id + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + bl.BarPhy_Id + helper_repository.colsep);
                strbuild.Append("3" + helper_repository.colsep + bl.BarPhyZig_Mode + helper_repository.colsep);
                strbuild.Append("4" + helper_repository.colsep + bl.BarPhyZig_PrtnrNakCnt + helper_repository.colsep);
                strbuild.Append("5" + helper_repository.colsep + bl.BarPhyZig_PrtnrRbtCnt + helper_repository.colsep);
                strbuild.Append("6" + helper_repository.colsep + bl.BarPhyZig_LinkState + helper_repository.colsep);
                strbuild.Append("7" + helper_repository.colsep + bl.BarPhyZig_IpAddr + helper_repository.colsep);
                strbuild.Append("8" + helper_repository.colsep + bl.BarPhyZig_MacAddr);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.BarPhyPluginZigbee_Save", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    cmrt = new Comretvalues { Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() };
                }
                else
                {
                    cmrt = new Comretvalues { Comm_ErrorDesc = "-1|Failed" };
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- SvBrPhyPlgnZig", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- SvBrPhyPlgnZig" };
            }
            return cmrt;
        }

        /// <summary>
        /// KRTK - 03/01/2023 - Inserts/updates a records in barphypluginirshelf table using primary key. 0 for insertion, ID for updation
        /// </summary>
        /// <param name="irs">List of BarPhyPluginIrShelf</param>
        /// <returns>
        /// [Comretvalue] - Returns ID in error desc for insertion, 0 for updation, -1 for no matching record to update
        /// </returns>
        public Comretvalues SvBrPhyPlgnIRs(List<BarPhyPluginIrShelf> irs)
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
                if (!DeleteBarPhyPluginIrShelf(irs.First().BarPhy_Id).Comm_ErrorDesc.Contains("-1"))
                {
                    dictionputassvar.Add("int_BarPhyIR_Id", (int)DataTypeId.Int);
                    dictionputassvar.Add("int_BarPhyIR_BarPhyID", (int)DataTypeId.Int);
                    dictionputassvar.Add("int_BarPhyIR_Depth", (int)DataTypeId.Int);
                    dictionputassvar.Add("int_BarPhyIR_Width", (int)DataTypeId.Int);
                    dictionputassvar.Add("int_BarPhyIR_nSensors", (int)DataTypeId.Int);
                    dictionputassvar.Add("ty_BarPhyIR_RefillSts", (int)DataTypeId.TinyInt);
                    dictionputassvar.Add("int_BarPhyIR_PndingInactv", (int)DataTypeId.Int);
                    dictionputassvar.Add("int_BarPhyIR_InactvDflt", (int)DataTypeId.Int);
                    dictionputassvar.Add("int_BarPhyIR_ShlfSnsrState", (int)DataTypeId.Int);
                    dictionputassvar.Add("ty_BarPhyIR_ShlfSnsrOccSts", (int)DataTypeId.TinyInt);
                    dictionputassvar.Add("int_BarPhyIR_ShlfSnsrVndCnt", (int)DataTypeId.Int);
                    dictionputassvar.Add("dt_BarPhyIR_ShlfSnsrLastUpdtd", (int)DataTypeId.DateTime);
                    dictionputassvar.Add("int_BarPhyIR_ShlfSnsrIdx", (int)DataTypeId.Int);

                    arrstrbuld = new string[irs.Count];
                    arrspname = new string[irs.Count];
                    arrtcmddb = new MySqlCommand[irs.Count];

                    foreach (var i in irs)
                    {
                        strbuild.Append("1" + helper_repository.colsep + i.BarPhyIR_Id + helper_repository.colsep);
                        strbuild.Append("2" + helper_repository.colsep + i.BarPhy_Id + helper_repository.colsep);
                        strbuild.Append("3" + helper_repository.colsep + i.BarPhyIR_Depth + helper_repository.colsep);
                        strbuild.Append("4" + helper_repository.colsep + i.BarPhyIR_Width + helper_repository.colsep);
                        strbuild.Append("5" + helper_repository.colsep + i.BarPhyIR_nSensors + helper_repository.colsep);
                        strbuild.Append("6" + helper_repository.colsep + i.BarPhyIR_RefillSts + helper_repository.colsep);
                        strbuild.Append("7" + helper_repository.colsep + i.BarPhyIR_PndingInactv + helper_repository.colsep);
                        strbuild.Append("8" + helper_repository.colsep + i.BarPhyIR_InactvDflt + helper_repository.colsep);
                        strbuild.Append("9" + helper_repository.colsep + i.BarPhyIR_ShlfSnsrState + helper_repository.colsep);
                        strbuild.Append("10" + helper_repository.colsep + i.BarPhyIR_ShlfSnsrOccSts + helper_repository.colsep);
                        strbuild.Append("11" + helper_repository.colsep + i.BarPhyIR_ShlfSnsrVndCnt + helper_repository.colsep);
                        strbuild.Append("12" + helper_repository.colsep + i.BarPhyIR_ShlfSnsrLastUpdtd + helper_repository.colsep);
                        strbuild.Append("13" + helper_repository.colsep + i.BarPhyIR_ShlfSnsrIdx);

                        cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                        arrstrbuld[intCount] = strbuild.ToString();
                        arrtcmddb[intCount] = cmddb;
                        arrspname[intCount] = "S5NTP.BarPhyPluginIrShelf_Save";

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
                    cmrt.Comm_ErrorDesc = "-1|Save Failed";
                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- SvBrPhyPlgnIRs", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- SvBrPhyPlgnIRs" };
            }
            return cmrt;
        }

        /// <summary>
        /// SMR - 28/04/2023 - Save Single IR shelf Record
        /// </summary>
        /// <param name="i"></param>
        /// <returns></returns>
        public Comretvalues SvBrPhyPlgnSingleIR(BarPhyPluginIrShelf i)
        {
            Comretvalues cmrt = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);

            try
            {
                dictionputassvar.Add("int_BarPhyIR_Id", (int)DataTypeId.Int);
                dictionputassvar.Add("int_BarPhyIR_BarPhyID", (int)DataTypeId.Int);
                dictionputassvar.Add("int_BarPhyIR_Depth", (int)DataTypeId.Int);
                dictionputassvar.Add("int_BarPhyIR_Width", (int)DataTypeId.Int);
                dictionputassvar.Add("int_BarPhyIR_nSensors", (int)DataTypeId.Int);
                dictionputassvar.Add("ty_BarPhyIR_RefillSts", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("int_BarPhyIR_PndingInactv", (int)DataTypeId.Int);
                dictionputassvar.Add("int_BarPhyIR_InactvDflt", (int)DataTypeId.Int);
                dictionputassvar.Add("int_BarPhyIR_ShlfSnsrState", (int)DataTypeId.Int);
                dictionputassvar.Add("ty_BarPhyIR_ShlfSnsrOccSts", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("int_BarPhyIR_ShlfSnsrVndCnt", (int)DataTypeId.Int);
                dictionputassvar.Add("dt_BarPhyIR_ShlfSnsrLastUpdtd", (int)DataTypeId.DateTime);
                dictionputassvar.Add("int_BarPhyIR_ShlfSnsrIdx", (int)DataTypeId.Int);

                strbuild.Append("1" + helper_repository.colsep + i.BarPhyIR_Id + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + i.BarPhy_Id + helper_repository.colsep);
                strbuild.Append("3" + helper_repository.colsep + i.BarPhyIR_Depth + helper_repository.colsep);
                strbuild.Append("4" + helper_repository.colsep + i.BarPhyIR_Width + helper_repository.colsep);
                strbuild.Append("5" + helper_repository.colsep + i.BarPhyIR_nSensors + helper_repository.colsep);
                strbuild.Append("6" + helper_repository.colsep + i.BarPhyIR_RefillSts + helper_repository.colsep);
                strbuild.Append("7" + helper_repository.colsep + i.BarPhyIR_PndingInactv + helper_repository.colsep);
                strbuild.Append("8" + helper_repository.colsep + i.BarPhyIR_InactvDflt + helper_repository.colsep);
                strbuild.Append("9" + helper_repository.colsep + i.BarPhyIR_ShlfSnsrState + helper_repository.colsep);
                strbuild.Append("10" + helper_repository.colsep + i.BarPhyIR_ShlfSnsrOccSts + helper_repository.colsep);
                strbuild.Append("11" + helper_repository.colsep + i.BarPhyIR_ShlfSnsrVndCnt + helper_repository.colsep);
                strbuild.Append("12" + helper_repository.colsep + i.BarPhyIR_ShlfSnsrLastUpdtd + helper_repository.colsep);
                strbuild.Append("13" + helper_repository.colsep + i.BarPhyIR_ShlfSnsrIdx);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.BarPhyPluginIrShelf_Save", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    cmrt = new Comretvalues { Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() };
                }
                else
                {
                    cmrt = new Comretvalues { Comm_ErrorDesc = "-1|Failed" };
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- SvBrPhyPlgnSingleIR", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- SvBrPhyPlgnSingleIR" };
            }
            return cmrt;
        }

        /// <summary>
        /// KRTK - 11/01/2023 - Inserts/updates a record in barphypluginxport table using primary key. 0 for insertion, ID for updation
        /// </summary>
        /// <param name="xp">List of BarPhyPluginXport</param>
        /// <returns>
        /// [Comretvalue] - Returns ID in error desc for insertion, 0 for updation, -1 for no matching record to update
        /// </returns>
        public Comretvalues SvBrPhyPlgnXport(BarPhyPluginXport xp)
        {
            Comretvalues cmrt = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);

            try
            {
                dictionputassvar.Add("int_BarPhyXp_Id", (int)DataTypeId.Int);
                dictionputassvar.Add("int_BarPhyXp_BarPhyID", (int)DataTypeId.Int);
                dictionputassvar.Add("var_BarPhyXp_Mode", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_BarPhyXp_IpAddr", (int)DataTypeId.VarChar);
                dictionputassvar.Add("int_BarPhyXp_SwVerson", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_BarPhyXp_FileNm", (int)DataTypeId.VarChar);
                dictionputassvar.Add("ty_BarPhyXp_FaultRsn", (int)DataTypeId.VarChar);
                dictionputassvar.Add("ty_BarPhyXp_ParamsValid", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_BarPhyXp_MacAddr", (int)DataTypeId.VarChar);

                strbuild.Append("1" + helper_repository.colsep + xp.BarPhyXp_Id + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + xp.BarPhy_Id + helper_repository.colsep);
                strbuild.Append("3" + helper_repository.colsep + xp.BarPhyXp_Mode + helper_repository.colsep);
                strbuild.Append("4" + helper_repository.colsep + xp.BarPhyXp_IpAddr + helper_repository.colsep);
                strbuild.Append("5" + helper_repository.colsep + xp.BarPhyXp_SwVerson + helper_repository.colsep);
                strbuild.Append("6" + helper_repository.colsep + xp.BarPhyXp_FileNm + helper_repository.colsep);
                strbuild.Append("7" + helper_repository.colsep + xp.BarPhyXp_FaultRsn + helper_repository.colsep);
                strbuild.Append("8" + helper_repository.colsep + xp.BarPhyXp_ParamsValid + helper_repository.colsep);
                strbuild.Append("9" + helper_repository.colsep + xp.BarPhyXp_MacAddr);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.BarPhyPluginXport_Save", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    cmrt = new Comretvalues { Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() };
                }
                else
                {
                    cmrt = new Comretvalues { Comm_ErrorDesc = "-1|Failed" };
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- SvBrPhyPlgnXport", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- SvBrPhyPlgnXport" };
            }
            return cmrt;
        }

        /// <summary>
        /// KRTK - 17/01/2023 - Deletes all records from barphypluginirshelf table using BarPhyID
        /// </summary>
        /// <param name="BarPhyID"></param>
        /// <returns>0 for success, -1 for fail</returns>
        public Comretvalues DeleteBarPhyPluginIrShelf(int BarPhyID)
        {
            Comretvalues cmrt = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);

            try
            {

                dictionputassvar.Add("int_BarPhyIR_BarPhyID", (int)DataTypeId.Int);

                strbuild.Append("1" + helper_repository.colsep + BarPhyID);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.BarPhyPluginIrShelf_Dlt", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    cmrt = new Comretvalues { Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() };
                }
                else
                {
                    cmrt = new Comretvalues { Comm_ErrorDesc = "-1|Failed" };
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- DeleteBarPhyPluginIrShelf", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- DeleteBarPhyPluginIrShelf" };
            }
            return cmrt;
        }

        /// <summary>
        /// KRTK - 17/01/2023 - Deletes all records from barphyplugindoor table using BarPhyID
        /// </summary>
        /// <param name="BarPhyID"></param>
        /// <returns>0 for success, -1 for fail</returns>
        public Comretvalues DeleteBarPhyPluginDoor(int BarPhyID)
        {
            Comretvalues cmrt = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);

            try
            {

                dictionputassvar.Add("int_BarPhyDr_BarPhyID", (int)DataTypeId.Int);

                strbuild.Append("1" + helper_repository.colsep + BarPhyID);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.BarPhyPluginDoor_Dlt", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    cmrt = new Comretvalues { Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() };
                }
                else
                {
                    cmrt = new Comretvalues { Comm_ErrorDesc = "-1|Failed" };
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- DeleteBarPhyPluginDoor", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- DeleteBarPhyPluginDoor" };
            }
            return cmrt;
        }

        /// <summary>
        /// GP - 29/03/2023 - Get All Bar info  based on multiple RoomID inputs in one parameter
        /// </summary>
        /// <param name="var_RoomID">rooms</param>
        /// <returns>
        /// [List<RoomComModel>] - List of records or a particular record from tables like rooms, roombarinfo, bar and roompmsinfo
        /// </returns>
        public List<RoomComModel> Get_AllBarinfo_RmStr(string strroomids)
        {
            List<RoomComModel> LstRoomComModel = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            try
            {
                //Replace #C! [Columnsep] with single seperator (char)201 [colsepdesc]
                strroomids = strroomids.Replace(helper_repository.Columnsep, helper_repository.rowsepdesc.ToString());

                dictionputassvar.Add("var_RoomID", (int)DataTypeId.VarChar);
                dictionputassvar.Add("intnuofrows", (int)DataTypeId.Int);

                strbuild.Append("1" + helper_repository.colsep + strroomids + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + Regex.Matches(strroomids, helper_repository.rowsepdesc.ToString()).Count() + 1); // + 1 because there is no seperator after the last value

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.Get_AllBarinfo_RmStr", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        LstRoomComModel = get_AllBarinfo_RmStr(dst1);
                    }
                    else
                    {
                        LstRoomComModel = new List<RoomComModel> { new RoomComModel { ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() } };
                    }
                }
                else
                {
                    LstRoomComModel = new List<RoomComModel> { new RoomComModel { ErrorDesc = "-1|Failed" } };
                }
            }
            catch (Exception execp)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(execp, "Internal Server Error - Get_AllBarinfo_Rmptrs", this.GetType().Name);
                LstRoomComModel = new List<RoomComModel> { new RoomComModel { ErrorDesc = "-1 | Internal Server Error - Get_AllBarinfo_Rmptrs" } };
            }

            return LstRoomComModel;
        }

        /// <summary>
        /// Retrieves a list of <see cref="RoomComModel"/> objects from the provided DataSet.
        /// This method processes the DataTable within the DataSet, extracts relevant data, and maps it into a list of <see cref="RoomComModel"/> objects.
        /// </summary>
        /// <param name="dst1">The DataSet containing the room and bar information. The first table in the DataSet is expected to contain the necessary columns for mapping.</param>
        /// <returns>
        /// A list of <see cref="RoomComModel"/> objects, each representing a row of data from the DataTable in the provided DataSet.
        /// If no data is available, an empty list will be returned.
        /// </returns>
        /// <exception cref="ArgumentNullException">Thrown if the provided DataSet or its first table is null.</exception>
        /// <exception cref="InvalidCastException">Thrown if there is an error while casting data from the DataTable to the expected types for the properties in <see cref="RoomComModel"/>.</exception>
        private List<RoomComModel> get_AllBarinfo_RmStr(DataSet dst1)
        {
            List<RoomComModel> LstRoomComModel = new();
            DataTable dt = dst1.Tables[0].AsEnumerable().CopyToDataTable();
            LstRoomComModel = (from r in dt.AsEnumerable()
                               select new RoomComModel
                               {
                                   RoomId = helper_repository.CheckForDBNull(r["RoomID"]) ? Convert.ToInt32(r["RoomID"]) : 0,
                                   RoomNumber = helper_repository.CheckForDBNull(r["Room_Number"]) ? Convert.ToString(r["Room_Number"]) : "",
                                   RC_RmBarMOdelId = helper_repository.CheckForDBNull(r["RmBar_BarModelID"]) ? Convert.ToInt32(r["RmBar_BarModelID"]) : 0,
                                   RC_RmBarId = helper_repository.CheckForDBNull(r["Bar_barId"]) ? Convert.ToString(r["Bar_barId"]) : "",
                                   RoomBarModelNm = helper_repository.CheckForDBNull(r["Bar_model"]) ? Convert.ToString(r["Bar_model"]) : "",
                                   RC_LockSts = helper_repository.CheckForDBNull(r["Bar_myLockStatus"]) ? Convert.ToInt32(r["Bar_myLockStatus"]) : 0,
                                   RC_PmsSts = helper_repository.CheckForDBNull(r["RmPms_Sts"]) ? Convert.ToInt32(r["RmPms_Sts"]) : 0,
                                   Bar_ipAddress = helper_repository.CheckForDBNull(r["Bar_ipAddress"]) ? Convert.ToString(r["Bar_ipAddress"]) : "",
                                   Bar_stageState = helper_repository.CheckForDBNull(r["Bar_stageState"])
                                          ?
                                          ((Convert.ToInt32(r["Bar_stageState"]) > 0)
                                              ?
                                                  (Stage)Convert.ToInt32(r["Bar_stageState"])
                                              :
                                              null)
                                          :
                                          null,
                                   ErrorDesc = "0|Success"

                               }).ToList();
            return LstRoomComModel;
        }


        /// <summary>
        /// GP - 04/28/2023 - Method to get list of bars with multiple bar_barid in one string input.
        /// RD - 08/08/2023 - Incorrect way to pass multi input parameter -- should be passing with #R! for rows
        ///                   and #C! for columns -- with row count! This has been rectified.
        /// </summary>
        /// <param name="LstCommandStatus"></param>
        /// <returns></returns>
        public List<Bar> GetListOfBarUsingCommandStatus(List<CommandStatus> LstCommandStatus)
        {
            List<Bar> LstBar = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            string bar_barid_string = "";
            int intcount = 1;
            try
            {

                foreach (CommandStatus commandStatus in LstCommandStatus)
                {
                    if (intcount != LstCommandStatus.Count)
                        bar_barid_string = bar_barid_string + commandStatus.barId + helper_repository.rowsepdesc;
                    else
                        bar_barid_string = bar_barid_string + commandStatus.barId;

                    intcount++;
                }

                dictionputassvar.Add("var_bar_barid", (int)DataTypeId.VarChar);
                dictionputassvar.Add("intnuofrows", (int)DataTypeId.Int);

                strbuild.Append("1" + helper_repository.colsep + bar_barid_string + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + intcount);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.GetListOfBarFrmCmdSts", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        LstBar = GetBarDetailsForStg(dst1.Tables[0]);
                    }
                    else
                    {
                        LstBar = new List<Bar> { new Bar { ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() } };
                    }
                }
                else
                {
                    LstBar = new List<Bar> { new Bar { ErrorDesc = "-1|Failed" } };
                }
            }
            catch (Exception execp)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(execp, "Internal Server Error - GetListOfBarUsingCommandStatus", this.GetType().Name);
                LstBar = new List<Bar> { new Bar { ErrorDesc = "-1 | Internal Server Error - GetListOfBarUsingCommandStatus" } };
            }

            return LstBar;
        }


        /// <summary>
        /// GP - 02/05/2023 - Get BarProblems
        /// SMR - 05/09/2025 - Using the DBTransact for SP call because it is not necessary to have a rollback feature
        /// </summary>
        /// <param name="barProblems"></param>
        /// <returns></returns>
        public List<BarProblems> GetBarProblems(BarProblems barProblems)
        {
            List<BarProblems> LstbarProblems = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            try
            {
                dictionputassvar.Add("var_BarPrblm_Bar_BarId", (int)DataTypeId.VarChar);

                strbuild.Append("1" + helper_repository.colsep + barProblems.BarPrblm_Bar_Barid);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.Get_barproblems", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        LstbarProblems = GetBarProblems_original(dst1.Tables[0]);
                    }
                    else
                    {
                        LstbarProblems = new List<BarProblems> { new BarProblems { ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() } };
                    }
                }
                else
                {
                    LstbarProblems = new List<BarProblems> { new BarProblems { ErrorDesc = "-1|Failed" } };
                }
            }
            catch (Exception execp)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(execp, "Internal Server Error - GetBarProblems", this.GetType().Name);
                LstbarProblems = new List<BarProblems> { new BarProblems { ErrorDesc = "-1 | Internal Server Error - GetBarProblems" } };
            }

            return LstbarProblems;
        }

        /// <summary>
        /// GP - 26/6/2023 - for testing 
        /// </summary>
        /// <param name="dst1"></param>
        /// <returns></returns>
        public List<BarProblems> GetBarProblems_original(DataTable dst1)
        {
            List<BarProblems> LstbarProblems = new();



            LstbarProblems = (from r in dst1.AsEnumerable()
                              select new BarProblems
                              {
                                  BrPrblmId = helper_repository.CheckForDBNull(r["BrPrblmId"]) ? Convert.ToInt32(r["BrPrblmId"]) : 0,
                                  BarPrblm_BarId = helper_repository.CheckForDBNull(r["BarPrblm_BarId"]) ? Convert.ToInt32(r["BarPrblm_BarId"]) : 0,
                                  BarPrblm_Bar_Barid = helper_repository.CheckForDBNull(r["BarPrblm_Bar_Barid"]) ? Convert.ToString(r["BarPrblm_Bar_Barid"]) : "",
                                  BarPrblm_Reason = helper_repository.CheckForDBNull(r["BarPrblm_Reason"])
                                ?
                                ((Convert.ToInt32(r["BarPrblm_Reason"]) > 0)
                                    ?
                                        (Problem)Convert.ToInt32(r["BarPrblm_Reason"])
                                    :
                                    null)
                                :
                                null,
                                  BarPrblm_Reason_string = helper_repository.CheckForDBNull(r["BarPrblm_Reason"]) ? ((Convert.ToInt32(r["BarPrblm_Reason"]) > 0)
                                 ?
                                  Enum.GetName(typeof(Problem), (Convert.ToInt32(r["BarPrblm_Reason"])))
                                :
                                  "")
                                :
                                  "",
                                  BarPrblm_CurrentTimeStamp = helper_repository.CheckForDBNull(r["BarPrblm_CurrentTimeStamp"]) ? Convert.ToDateTime(r["BarPrblm_CurrentTimeStamp"]) : helper_repository.datetimedefault(),
                                  ErrorDesc = "0|Success"

                              }).ToList();


            return LstbarProblems;
        }
        /// <summary>
        /// GP - 26/6/2023 - Gets all bar problems for a Barid
        /// </summary>
        /// <param name="dst1"></param>
        /// <param name="Bar_id"></param>
        /// <returns></returns>
        public List<BarProblems> GetBarProblems(DataTable dst1, int Bar_id)
        {
            List<BarProblems> LstbarProblems = new();
            DataTable dst = dst1.AsEnumerable().Where(myRow => myRow.Field<int>("Barid") == Bar_id).CopyToDataTable();

            if (helper_repository.CheckForDBNull(dst.Rows[0]["BarPrblm_Reason"]))
            {
                LstbarProblems = (from r in dst.AsEnumerable()
                                  select new BarProblems
                                  {
                                      BrPrblmId = helper_repository.CheckForDBNull(r["BrPrblmId"]) ? Convert.ToInt32(r["BrPrblmId"]) : 0,
                                      BarPrblm_BarId = helper_repository.CheckForDBNull(r["Barid"]) ? Convert.ToInt32(r["Barid"]) : 0,
                                      BarPrblm_Bar_Barid = helper_repository.CheckForDBNull(r["Bar_barId"]) ? Convert.ToString(r["Bar_barId"]) : "",
                                      BarPrblm_Reason = helper_repository.CheckForDBNull(r["BarPrblm_Reason"])
                                    ?
                                    ((Convert.ToInt32(r["BarPrblm_Reason"]) > 0)
                                        ?
                                            (Problem)Convert.ToInt32(r["BarPrblm_Reason"])
                                        :
                                        null)
                                    :
                                    null,
                                      BarPrblm_Reason_string = helper_repository.CheckForDBNull(r["BarPrblm_Reason"]) ? ((Convert.ToInt32(r["BarPrblm_Reason"]) > 0)
                                     ?
                                      Enum.GetName(typeof(Problem), (Convert.ToInt32(r["BarPrblm_Reason"])))
                                    :
                                      "")
                                    :
                                      "",
                                      ErrorDesc = "0|Success"

                                  }).ToList();
            }
            else
            {
                LstbarProblems = null;
            }
            return LstbarProblems;
        }

        /// <summary>
        /// GP - 05/02/2023 - Save Bar Problems
        /// </summary>
        /// <param name="barProblems"></param>
        /// <returns></returns>
        public Comretvalues SvBarProblems(List<BarProblems> Lst_barProblems)
        {
            Comretvalues cmrt = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            string[] arrstrbuld;
            string[] arrspname;
            int intCount = 0;
            MySqlCommand[] arrtcmddb;
            try
            {

                if (Lst_barProblems.Count > 0)
                {
                    List<string> strlistholder = new List<string>();

                    arrstrbuld = new string[Lst_barProblems.Count];
                    arrspname = new string[Lst_barProblems.Count];
                    arrtcmddb = new MySqlCommand[Lst_barProblems.Count];

                    dictionputassvar.Add("var_BarPrblm_Bar_BarId", (int)DataTypeId.VarChar);
                    dictionputassvar.Add("int_BarPrblm_BarId", (int)DataTypeId.Int);
                    dictionputassvar.Add("tyint_BarPrblm_Reason", (int)DataTypeId.TinyInt);

                    foreach (BarProblems barProblems in Lst_barProblems)
                    {

                        if (barProblems.BarPrblm_BarId != 0)
                        {
                            strbuild.Append("1" + helper_repository.colsep + barProblems.BarPrblm_Bar_Barid + helper_repository.colsep);
                            strbuild.Append("2" + helper_repository.colsep + barProblems.BarPrblm_BarId + helper_repository.colsep);
                            strbuild.Append("3" + helper_repository.colsep + (barProblems.BarPrblm_Reason != null && Enum.IsDefined(typeof(Problem), barProblems.BarPrblm_Reason) ? (byte)barProblems.BarPrblm_Reason.GetValueOrDefault() : (byte)0));
                        }
                        else
                        {
                            cmrt.Comm_ErrorDesc = "-1|Some BarPrblm_BarId values have not passed";
                            return cmrt;
                        }

                        cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                        arrstrbuld[intCount] = strbuild.ToString();
                        arrtcmddb[intCount] = cmddb;
                        arrspname[intCount] = "S5NTP.barproblems_save";

                        strbuild = new StringBuilder();
                        cmddb = new MySqlCommand();

                        intCount++;
                    }
                    dst1 = db1.DBTransact(arrspname, arrstrbuld, arrtcmddb, S5NTPDBMngt.IsnLevel.ReadCommited);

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
                        cmrt.Comm_ErrorDesc = "-1|Save Failed";
                }
                else
                {
                    cmrt.Comm_ErrorDesc = "-1|No Bar Problems";
                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- SvBarProblems", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- SvBarProblems" };
            }
            return cmrt;
        }

        /// <summary>
        /// GP - 8/6/2023 -	Gets all barport Numbers 
        /// </summary>
        /// <returns></returns>
        public string[] Getbarport()
        {
            string[] Lstbarportstr = null;
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);

            try
            {

                dst1 = db1.DBTransact("S5NTP.Getbarport", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        Lstbarportstr = new string[dst1.Tables[0].Rows.Count];
                        int i = 0;
                        foreach (DataRow r in dst1.Tables[0].AsEnumerable())
                        {
                            string BrPrt_PortNum = helper_repository.CheckForDBNull(r["BrPrt_PortNum"]) ? Convert.ToString(r["BrPrt_PortNum"]) : "";
                            Lstbarportstr[i] = BrPrt_PortNum;
                            i += 1;
                        }

                    }

                }

            }
            catch (Exception execp)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(execp, "Internal Server Error - Getbarport", this.GetType().Name);

            }
            return Lstbarportstr;
        }


        /// <summary>
        /// GP - 26/06/2023 - Gets all Misconfigured bars 
        /// </summary>
        /// <returns></returns>
        public List<BarProblemsAutoReset> GetAllMisConfiguredBars()
        {
            List<BarProblemsAutoReset> Lstbar = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            try
            {


                dst1 = db1.DBTransact("S5NTP.Get_MisConfigbars", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        Lstbar = GetAllMisConfiguredBars(dst1);
                    }
                    else
                    {
                        Lstbar = new List<BarProblemsAutoReset> { new BarProblemsAutoReset { ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() } };
                    }
                }
                else
                {
                    Lstbar = new List<BarProblemsAutoReset> { new BarProblemsAutoReset { ErrorDesc = "-1|Failed" } };
                }
            }
            catch (Exception execp)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(execp, "Internal Server Error - GetAllMisConfiguredBars", this.GetType().Name);
                Lstbar = new List<BarProblemsAutoReset> { new BarProblemsAutoReset { ErrorDesc = "-1 | Internal Server Error - GetAllMisConfiguredBars" } };
            }

            return Lstbar;
        }

        /// <summary>
        /// GP - 26/6/2023 - Gets all misconfigured bars list.
        /// </summary>
        /// <param name="dataSet"></param>
        /// <returns></returns>
        public List<BarProblemsAutoReset> GetAllMisConfiguredBars(DataSet dataSet)
        {
            List<BarProblemsAutoReset> Lstbar = new();

            Lstbar = (from rw in dataSet.Tables[0].AsEnumerable()
                      select new BarProblemsAutoReset
                      {
                          Barid = helper_repository.CheckForDBNull(rw["Barid"]) ? Convert.ToInt32(rw["Barid"]) : 0,
                          Bar_barId = helper_repository.CheckForDBNull(rw["Bar_barId"]) ? Convert.ToString(rw["Bar_barId"]) : "",
                          Bar_ipAddress = helper_repository.CheckForDBNull(rw["Bar_ipAddress"]) ? Convert.ToString(rw["Bar_ipAddress"]) : "",
                          BarPrblm_CurrentTimeStamp = helper_repository.CheckForDBNull(rw["BarPrblm_CurrentTimeStamp"]) ? Convert.ToDateTime(rw["BarPrblm_CurrentTimeStamp"]) : helper_repository.datetimedefault(),
                          ErrorDesc = "0|Success"

                      }).ToList();

            return Lstbar;
        }


        /// <summary>
        /// GP - 30/6/2023 - Delete bar problem based on bar_barid and barproblem
        /// </summary>
        /// <param name="barProblems"></param>
        /// <returns></returns>
        public Comretvalues Del_BarProblems(BarProblems barProblems)
        {
            Comretvalues comretvalues = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            try
            {
                dictionputassvar.Add("var_BarPrblm_Bar_Barid", (int)DataTypeId.VarChar);
                dictionputassvar.Add("ty_BarPrblm_Reason", (int)DataTypeId.TinyInt);

                strbuild.Append("1" + helper_repository.colsep + barProblems.BarPrblm_Bar_Barid + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + (barProblems.BarPrblm_Reason != null && Enum.IsDefined(typeof(Problem), barProblems.BarPrblm_Reason) ? (byte)barProblems.BarPrblm_Reason.GetValueOrDefault() : (byte)0));


                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.Del_barproblem", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        comretvalues = new Comretvalues { Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() };
                    }
                    else
                    {
                        comretvalues = new Comretvalues { Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() };
                    }
                }
                else
                {
                    comretvalues = new Comretvalues { Comm_ErrorDesc = "-1 | Failed" };

                }
            }
            catch (Exception execp)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(execp, "Internal Server Error - Del_BarProblems", this.GetType().Name);
                comretvalues = new Comretvalues { Comm_ErrorDesc = "-1 | Internal Server Error - Del_BarProblems" };
            }

            return comretvalues;

        }

        /// <summary>
        /// SMR - 01/18/2024 - Get All the bar info which are attached to selected barmodel
        /// </summary>
        /// <param name="pBarMdlId"></param>
        /// <returns></returns>
        public List<Bar> GetBardetailsAttachedtoBarMdl(int pBarMdlId)
        {
            List<Bar> lstBars = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            try
            {
                dictionputassvar.Add("int_BarMdlId", (int)DataTypeId.Int);

                strbuild.Append("1" + helper_repository.colsep + pBarMdlId);


                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.Get_BarAtchToBarMdl", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        for (int i = 0; i < dst1.Tables[0].Rows.Count; i++)
                        {
                            Bar br = new Bar
                            {
                                Barid = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["Barid"]) ? Convert.ToInt32(dst1.Tables[0].Rows[i]["Barid"]) : 0,
                                Bar_barId = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["Bar_barId"]) ? Convert.ToString(dst1.Tables[0].Rows[i]["Bar_barId"]) : "",
                                Bar_RmBar_BarModelID = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["Bar_RmBar_BarModelID"]) ? Convert.ToInt32(dst1.Tables[0].Rows[i]["Bar_RmBar_BarModelID"]) : 0,
                                Bar_ipAddress = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["Bar_ipAddress"]) ? Convert.ToString(dst1.Tables[0].Rows[i]["Bar_ipAddress"]) : "",
                                Bar_stageState = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["Bar_stageState"])
                                 ?
                                 ((Convert.ToInt32(dst1.Tables[0].Rows[i]["Bar_stageState"]) > 0)
                                     ?
                                         (Stage)Convert.ToInt32(dst1.Tables[0].Rows[i]["Bar_stageState"])
                                     :
                                     null)
                                 :
                                 null,
                                ErrorDesc = "0|Success"
                            };

                            lstBars.Add(br);
                        }
                    }
                    else
                    {
                        lstBars = new List<Bar> { new Bar { ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() } };
                    }
                }
                else
                {
                    lstBars = new List<Bar> { new Bar { ErrorDesc = "-1 | Failed" } };

                }
            }
            catch (Exception execp)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(execp, "Internal Server Error - GetBardetailsAttachedtoBarMdl", this.GetType().Name);
                lstBars = new List<Bar> { new Bar { ErrorDesc = "-1 | Internal Server Error - GetBardetailsAttachedtoBarMdl" } };
            }

            return lstBars;

        }

        /// <summary>
        /// SMR - 02/01/2024 - Get all IRShelf + Door plugin details for all the released bars
        /// </summary>
        /// <returns></returns>
        public List<BarIrShlfDoorPlugin> GetBarIrShelfDoorPluginDetails()
        {
            List<BarIrShlfDoorPlugin> lstBars = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            try
            {
                dst1 = db1.DBTransact("S5NTP.Get_AllBrIrShlfDoorDtls", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        for (int i = 0; i < dst1.Tables[0].Rows.Count; i++)
                        {
                            BarIrShlfDoorPlugin br = new BarIrShlfDoorPlugin
                            {
                                Barid = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["Barid"]) ? Convert.ToInt32(dst1.Tables[0].Rows[i]["Barid"]) : 0,
                                Bar_BarId = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["Bar_barId"]) ? Convert.ToString(dst1.Tables[0].Rows[i]["Bar_barId"]) : "",
                                Bar_IpAddress = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["Bar_ipAddress"]) ? Convert.ToString(dst1.Tables[0].Rows[i]["Bar_ipAddress"]) : "",
                                Bar_PluginType = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["BarPhy_PluginType"]) ? Convert.ToString(dst1.Tables[0].Rows[i]["BarPhy_PluginType"]) : "",
                                Bar_PluginName = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["BarPhy_Name"]) ? Convert.ToString(dst1.Tables[0].Rows[i]["BarPhy_Name"]) : "",
                                GipNumber = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["BarPhy_GipN"]) ? Convert.ToInt32(dst1.Tables[0].Rows[i]["BarPhy_GipN"]) : 0,
                                GipAddress = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["BarPhy_GipAddr"]) ? Convert.ToInt32(dst1.Tables[0].Rows[i]["BarPhy_GipAddr"]) : 0,
                                ErrorDesc = "0|Success"
                            };

                            lstBars.Add(br);
                        }
                    }
                    else
                    {
                        lstBars = new List<BarIrShlfDoorPlugin> { new BarIrShlfDoorPlugin { ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() } };
                    }
                }
                else
                {
                    lstBars = new List<BarIrShlfDoorPlugin> { new BarIrShlfDoorPlugin { ErrorDesc = "-1 | Failed" } };

                }
            }
            catch (Exception execp)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(execp, "Internal Server Error - GetBarIrShelfDoorPluginDetails", this.GetType().Name);
                lstBars = new List<BarIrShlfDoorPlugin> { new BarIrShlfDoorPlugin { ErrorDesc = "-1 | Internal Server Error - GetBarIrShelfDoorPluginDetails" } };
            }

            return lstBars;

        }

        /// <summary>
        /// RD  - 10/04/2024 - Update Bar Model
        /// </summary>
        /// <param name="pBar"></param>
        /// <returns></returns>
        public Comretvalues UpdateBarModel(Bar pBar)
        {
            Comretvalues cmrt = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            try
            {
                dictionputassvar.Add("int_Barid", (int)DataTypeId.Int);
                dictionputassvar.Add("var_Bar_model", (int)DataTypeId.VarChar);


                strbuild.Append("1" + helper_repository.colsep + pBar.Barid + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + pBar.BarModel_Name);


                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.Bar_ModelUpdt", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() != "0")
                    {
                        cmrt = new Comretvalues { Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() };

                    }
                    else
                    {
                        cmrt = new Comretvalues { Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() };
                    }
                }
                else
                {
                    cmrt = new Comretvalues { Comm_ErrorDesc = "-1|Failed" };
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - UpdateBarModel", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = "-1 | Internal Server Error - UpdateBarModel" };
            }
            return cmrt;
        }

        /// <summary>
        /// RD  - 10/04/2024 - Update Bar Model Type
        /// </summary>
        /// <param name="pBar"></param>
        /// <returns></returns>
        public Comretvalues UpdateBarType(Bar pBar)
        {
            Comretvalues cmrt = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            try
            {
                dictionputassvar.Add("int_Barid", (int)DataTypeId.Int);
                dictionputassvar.Add("ty_Bar_myIsEthernetCapable", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("var_Bar_barType", (int)DataTypeId.VarChar);

                strbuild.Append("1" + helper_repository.colsep + pBar.Barid + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + (pBar.Bar_myIsEthernetCapable ? (byte
                    )1 : (byte)2) + helper_repository.colsep);
                strbuild.Append("3" + helper_repository.colsep + pBar.Bar_barType);


                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.Bar_BarTypeUpdt", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() != "0")
                    {
                        cmrt = new Comretvalues { Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() };

                    }
                    else
                    {
                        cmrt = new Comretvalues { Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() };
                    }
                }
                else
                {
                    cmrt = new Comretvalues { Comm_ErrorDesc = "-1|Failed" };
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - UpdateBarTypeUpdt", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = "-1 | Internal Server Error - UpdateBarTypeUpdt" };
            }
            return cmrt;
        }

        /// <summary>
        /// RD  - 10/04/2024 - Update Bar Lock Status
        /// </summary>
        /// <param name="pBar"></param>
        /// <returns></returns>
        public Comretvalues UpdateBarLockSts(Bar pBar)
        {
            Comretvalues cmrt = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            try
            {
                dictionputassvar.Add("int_Barid", (int)DataTypeId.Int);
                dictionputassvar.Add("ty_Bar_myLockStatus", (int)DataTypeId.TinyInt);

                strbuild.Append("1" + helper_repository.colsep + pBar.Barid + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + (pBar.Bar_myLockStatus != null ? (byte)pBar.Bar_myLockStatus.GetValueOrDefault() : (byte)BarLockSts.UNLOCKED));


                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.Bar_LockstsUpdt", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() != "0")
                    {
                        cmrt = new Comretvalues { Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() };

                    }
                    else
                    {
                        cmrt = new Comretvalues { Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() };
                    }
                }
                else
                {
                    cmrt = new Comretvalues { Comm_ErrorDesc = "-1|Failed" };
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - UpdateBarLockSts", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = "-1 | Internal Server Error - UpdateBarTypeUpdt" };
            }
            return cmrt;
        }

        /// <summary>
        /// RD  - 10/04/2024 - Update Bar Model Type
        /// </summary>
        /// <param name="pBar"></param>
        /// <returns></returns>
        public Comretvalues UpdateBarStgReset(Bar pBar)
        {
            Comretvalues cmrt = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            try
            {
                dictionputassvar.Add("int_Barid", (int)DataTypeId.Int);
                dictionputassvar.Add("ty_Bar_resetState", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("ty_Bar_stageState", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("ty_Bar_status", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("dt_Bar_LastRefilled", (int)DataTypeId.DateTime);
                dictionputassvar.Add("int_Bar_refilledBy", (int)DataTypeId.Int);
                dictionputassvar.Add("ty_Bar_currentRefillType", (int)DataTypeId.TinyInt);

                strbuild.Append("1" + helper_repository.colsep + pBar.Barid + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + (pBar.Bar_resetState != null ? (byte)pBar.Bar_resetState.GetValueOrDefault() : (byte)ResetProcessingState.NOT_PROCESSING_RESET) + helper_repository.colsep);
                strbuild.Append("3" + helper_repository.colsep + (pBar.Bar_stageState != null ? (byte)pBar.Bar_stageState.GetValueOrDefault() : (byte)Stage.UNTESTED) + helper_repository.colsep);
                strbuild.Append("4" + helper_repository.colsep + (pBar.Bar_status != null ? (byte)pBar.Bar_status.GetValueOrDefault() : (byte)BarStatus.NONE) + helper_repository.colsep);
                strbuild.Append("5" + helper_repository.colsep + pBar.Bar_lastRefilled + helper_repository.colsep);
                strbuild.Append("6" + helper_repository.colsep + pBar.Bar_refilledBy + helper_repository.colsep);
                strbuild.Append("7" + helper_repository.colsep + (pBar.Bar_currentRefillType != null ? (byte)pBar.Bar_currentRefillType.GetValueOrDefault() : (byte)BarRefillType.NONE));


                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.Bar_ResetUpdt", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT


                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() != "0")
                    {
                        cmrt = new Comretvalues { Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() };

                    }
                    else
                    {
                        cmrt = new Comretvalues { Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() };
                    }
                }
                else
                {
                    cmrt = new Comretvalues { Comm_ErrorDesc = "-1|Failed" };
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - UpdateBarStgReset", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = "-1 | Internal Server Error - UpdateBarTypeUpdt" };
            }
            return cmrt;
        }

        /// <summary>
        /// SMR - 04/22/24 - Separate Method to get selected bar info during registration process
        /// SMR - 05/09/2025 - Using the DBTransact for SP call because it is not necessary to have a rollback feature
        /// </summary>
        /// <param name="pBarId"></param>
        /// <returns></returns>
        public Bar GetBardetailsDuringReg(string pBarId)
        {
            Bar rBar = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            try
            {
                dictionputassvar.Add("varBarID", (int)DataTypeId.Int);

                strbuild.Append("1" + helper_repository.colsep + pBarId);


                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.Get_BarInfoDrngReg", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

                if (dst1.Tables.Count > 0)
                {
                    if (dst1.Tables[0].Rows.Count > 0)
                    {
                        if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                        {
                            rBar = new Bar
                            {
                                Barid = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["Barid"]) ? Convert.ToInt32(dst1.Tables[0].Rows[0]["Barid"]) : 0,
                                Bar_barId = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["Bar_barId"]) ? Convert.ToString(dst1.Tables[0].Rows[0]["Bar_barId"]) : "",
                                Bar_ipAddress = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["Bar_ipAddress"]) ? Convert.ToString(dst1.Tables[0].Rows[0]["Bar_ipAddress"]) : "",
                                Bar_lastResetTime = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["Bar_lastResetTime"]) ? Convert.ToDateTime(dst1.Tables[0].Rows[0]["Bar_lastResetTime"]) : helper_repository.datetimedefault(),
                                ErrorDesc = "0|Success"
                            };
                        }
                        else
                        {
                            rBar = new Bar { ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() };
                        }
                    }
                    else
                    {
                        rBar = new Bar { ErrorDesc = "-1|Failed" };

                    }
                }
                else
                {
                    rBar = new Bar { ErrorDesc = "-1|Failed" };
                }

            }
            catch (Exception execp)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(execp, "Internal Server Error - GetBardetailsAttachedtoBarMdl", this.GetType().Name);
                rBar = new Bar { ErrorDesc = "-1 | Internal Server Error - GetBardetailsAttachedtoBarMdl" };
            }

            return rBar;

        }

        /// <summary>
        /// KRTK  - 01/30/2025 - Stores internal GIP failure events from bar into the db
        /// </summary>
        /// <param name="igf">InternalGipLinkFailure</param>
        /// <returns>Comretvalues</returns>
        public Comretvalues InternalGIPFailure_Ins(InternalGipLinkFailure igf)
        {
            Comretvalues cmrt = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            try
            {
                dictionputassvar.Add("var_BarID", (int)DataTypeId.VarChar);
                dictionputassvar.Add("int_GipN", (int)DataTypeId.Int);
                dictionputassvar.Add("int_PluginN", (int)DataTypeId.Int);
                dictionputassvar.Add("int_EventTime", (int)DataTypeId.Int);
                dictionputassvar.Add("int_ErrorCode", (int)DataTypeId.Int);
                dictionputassvar.Add("int_Data", (int)DataTypeId.Int);


                strbuild.Append("1" + helper_repository.colsep + igf.IntrnlGF_Bar_BarID + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + igf.IntrnlGF_GipN + helper_repository.colsep);
                strbuild.Append("3" + helper_repository.colsep + igf.IntrnlGF_PluginN + helper_repository.colsep);
                strbuild.Append("4" + helper_repository.colsep + igf.IntrnlGF_EventTime + helper_repository.colsep);
                strbuild.Append("5" + helper_repository.colsep + igf.IntrnlGF_ErrorCode + helper_repository.colsep);
                strbuild.Append("6" + helper_repository.colsep + igf.IntrnlGF_Data);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.InternalGipFailure_Ins", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

                if (dst1.Tables[0].Rows.Count > 0)
                {
                    cmrt = new Comretvalues { Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() };
                }
                else
                {
                    cmrt = new Comretvalues { Comm_ErrorDesc = "-1|Failed" };
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - InternalGIPFailure_Ins", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = "-1 | Internal Server Error - InternalGIPFailure_Ins" };
            }
            return cmrt;
        }

        /// <summary>
        /// KRTK  - 03/13/2025 - Save bar versions to db
        /// </summary>
        /// <param name="bv">BarVersions</param>
        /// <returns>Comretvalues</returns>
        public Comretvalues BarVersions_Save(BarVersions bv)
        {
            Comretvalues cmrt = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            try
            {
                dictionputassvar.Add("var_BarID", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_SysVer", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_PC503Ver", (int)DataTypeId.VarChar);


                strbuild.Append("1" + helper_repository.colsep + bv.Bar_barId + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + bv.BarVer_SysVer + helper_repository.colsep);
                strbuild.Append("3" + helper_repository.colsep + bv.BarVer_PC503Ver);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.BarVersions_Save", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

                if (dst1.Tables[0].Rows.Count > 0)
                {
                    cmrt = new Comretvalues { Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() };
                }
                else
                {
                    cmrt = new Comretvalues { Comm_ErrorDesc = "-1|Failed" };
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - BarVersions_Save", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = "-1 | Internal Server Error - BarVersions_Save" };
            }
            return cmrt;
        }


        /// <summary>
        /// Madhu  - 08/oct/2025 - Gets data from barstatusdata table
        /// </summary>
        /// <param name="bsd"></param>
        /// <returns>List<BarStatusData></returns>
        public List<BarStatusData> GetBarStatusData(BarStatusData bsd)
        {
            List<BarStatusData> lstbrstdtObj = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            MySqlCommand cmddb = new();
            try
            {
                dictionputassvar.Add("intBS_BarID", (int)DataTypeId.Int);

                strbuild.Append("1" + helper_repository.colsep + bsd.BS_BarID);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.GetBarStatusData", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);

                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        lstbrstdtObj = GetBarStatusDataInfo(dst1.Tables[0]);
                    }
                    else
                    {
                        lstbrstdtObj.Add(new BarStatusData { ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() });
                    }
                }
                else
                {
                    lstbrstdtObj.Add(new BarStatusData { ErrorDesc = "-1|No Data" });
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GetBarStatusData", this.GetType().Name);
                lstbrstdtObj.Add(new BarStatusData { ErrorDesc = helper_repository.strinternalerror + "- GetBarStatusData" });
            }
            return lstbrstdtObj;
        }


        /// <summary>
        /// Madhu  - 08/oct/2025 - Bind the data received from barstatusdata table
        /// Madhu - 10/15/2025 - Changed BS_Value = Convert.ToInt32(rw["BS_Value"]) to BS_Value = Convert.ToInt64(rw["BS_Value"])
        /// </summary>
        /// <param name="dt"></param>
        /// <returns>List<BarStatusData></returns>
        private List<BarStatusData> GetBarStatusDataInfo(DataTable dt)
        {
            List<BarStatusData> lstbrstdt = new();
            if (dt.Rows.Count > 0)
            {
                if (dt.Rows[0][0].ToString() == "0")
                {
                    lstbrstdt = (from rw in dt.AsEnumerable()
                                 select new BarStatusData
                                 {
                                     BSID = Convert.ToInt32(rw["BSID"]),
                                     BS_BarID = Convert.ToInt32(rw["BS_BarID"]),
                                     BS_BSLKID = Convert.ToInt32(rw["BS_BSLKID"]),
                                     BSLK_Prpty = helper_repository.CheckForDBNull(rw["BSLK_Prpty"]) ? Convert.ToString(rw["BSLK_Prpty"]) : "",
                                     BS_Value = Convert.ToInt64(rw["BS_Value"]),
                                     BSLK_Unts = helper_repository.CheckForDBNull(rw["BSLK_Unts"]) ? Convert.ToString(rw["BSLK_Unts"]) : "",
                                     ErrorDesc = "0|Success"
                                 }).ToList();
                }
            }
            return lstbrstdt;
        }


        /// <summary>
        /// Madhu  - 08/oct/2025 - Insert/update the data in barstatusdata table
        /// Madhu - 10/15/2025 - Changed the sp param name of intBS_Value to bigintBS_Value and its datatype from Int to BigInt
        /// </summary>
        /// <param name="LstBarStatusData"></param>
        /// <returns>Comretvalues</returns>
        public Comretvalues BarStatusData_Save(List<BarStatusData> LstBarStatusData)
        {
            Comretvalues cmrt = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            string[] arrstrbuld;
            string[] arrspname;
            MySqlCommand[] arrtcmddb;
            int intCount = 0;
            try
            {

                if(LstBarStatusData.Count > 0)
                {
                    dictionputassvar.Add("intBS_BarID", (int)DataTypeId.Int);
                    dictionputassvar.Add("intBS_BSLKID", (int)DataTypeId.Int);
                    dictionputassvar.Add("bigintBS_Value", (int)DataTypeId.BigInt);

                    arrstrbuld = new string[LstBarStatusData.Count];
                    arrspname = new string[LstBarStatusData.Count];
                    arrtcmddb = new MySqlCommand[LstBarStatusData.Count];

                    foreach (BarStatusData barStatusData in LstBarStatusData)
                    {
                        strbuild.Append("1" + helper_repository.colsep + barStatusData.BS_BarID + helper_repository.colsep);
                        strbuild.Append("2" + helper_repository.colsep + barStatusData.BS_BSLKID + helper_repository.colsep);
                        strbuild.Append("3" + helper_repository.colsep + barStatusData.BS_Value);

                        cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                        arrstrbuld[intCount] = strbuild.ToString();
                        arrtcmddb[intCount] = cmddb;
                        arrspname[intCount] = "S5NTP.BarStatusData_Save";

                        strbuild = new StringBuilder();
                        cmddb = new MySqlCommand();
                        intCount++;
                    }

                    dst1 = db1.DBTransact(arrspname, arrstrbuld, arrtcmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

                    if (dst1.Tables.Count > 0)
                    {
                        cmrt = new Comretvalues { Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() };
                    }
                    else
                    {
                        cmrt = new Comretvalues { Comm_ErrorDesc = "-1|Failed" };
                    }
                }
                else
                {
                    cmrt.Comm_ErrorDesc = "-1|No data found";
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - BarStatusData_Save", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = "-1 | Internal Server Error - BarStatusData_Save" };
            }
            return cmrt;
        }


        /// <summary>
        /// CHAI - 12/05/2025 - inserting message to register_message table 
        /// </summary>
        /// <param name="resMsg"></param>
        /// <returns></returns>
        public Comretvalues RegisterMessage_Ins(List<RegisterMessage> Lst_resMsg)
        {
            Comretvalues cmrt = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            string[] arrstrbuld;
            string[] arrspname;
            int intCount = 0;
            MySqlCommand[] arrtcmddb;
            try
            {
                if (Lst_resMsg.Count > 0)
                {
                    List<string> strlistholder = new List<string>();

                    arrstrbuld = new string[Lst_resMsg.Count];
                    arrspname = new string[Lst_resMsg.Count];
                    arrtcmddb = new MySqlCommand[Lst_resMsg.Count];


                    dictionputassvar.Add("varBarID", (int)DataTypeId.VarChar);
                    dictionputassvar.Add("dtRcvdAt", (int)DataTypeId.DateTime);

                    foreach (RegisterMessage resMsg in Lst_resMsg)
                    {

                       
                        strbuild.Append("1" + helper_repository.colsep + resMsg.RM_bar_id + helper_repository.colsep);
                        strbuild.Append("2" + helper_repository.colsep + resMsg.RM_rcvd_at);

                        cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                        arrstrbuld[intCount] = strbuild.ToString();
                        arrtcmddb[intCount] = cmddb;
                        arrspname[intCount] = "S5NTP.RegisterMessage_Ins";

                        strbuild = new StringBuilder();
                        cmddb = new MySqlCommand();

                        intCount++;
                    }
                    dst1 = db1.DBTransact(arrspname, arrstrbuld, arrtcmddb, S5NTPDBMngt.IsnLevel.ReadCommited);

                    if (dst1.Tables.Count > 0)
                    {
                        cmrt.Comm_ErrorDesc = dst1.Tables[^1].Rows[0][0].ToString() + "|" + dst1.Tables[^1].Rows[0][1].ToString();
                    }
                    else
                        cmrt.Comm_ErrorDesc = "-1|Insertion Failed";
                }
                else
                {
                    cmrt.Comm_ErrorDesc = "-1|No Register Message";
                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- RegisterMessage", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- RegisterMessage" };
            }
            return cmrt;
        }


    }
}