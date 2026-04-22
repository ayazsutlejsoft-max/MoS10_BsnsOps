using BarModelBsnsOps;
using MenuBsnsOps;
using MySql.Data.MySqlClient;
using NTPS5.BsnsOps.BarEventsOps;
using NTPS5.BsnsOps.DelBsnRule;
using NTPS5.BsnsOps.Model;
using NTPS5.BsnsOps.Model.Events;
using S5NTP.BarCommandBsnsOps;
using S5NTP.DBManagement;
using S5NTP.ErrorPublisher;
using S5NTP.MySQLCmdPrms;
using S5NTP.ResourcesBsnsOps;
using System.Data;
using System.Text;
using UserBsnsOps;

namespace S5NTP.RoomsBsnsOps
{
    public partial class RoomsOps : MySQLCmdRet
    {
        public ApplicationDefaults _appDflts = new();
        private BarCommandOps brcmdOps;
        public RoomsOps(ApplicationDefaults applicationDefaults)
        {
            _appDflts = applicationDefaults;
            brcmdOps = new(_appDflts);
        }


        /// <summary>
        /// GP - 4/24/2023 - GetAllRoomInfo methods new - Get All Room Info.
        /// </summary>
        /// <returns>
        /// [List<RoomComModel>] - Get A list of all room if data present else single object with ErrorDesc in list
        /// </returns>
        public List<RoomComModel> GetAllRoomInfo_new()
        {
            List<RoomComModel> LstRm = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            try
            {

                dst1 = db1.DBTransact("S5NTP.GetAllRoomInfo_new", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        LstRm = GetAllRoomInfo_new(dst1.Tables[0]);
                        LstRm = LstRm.OrderBy(room => helper_repository.IsNumeric(room.RoomNumber) ? 0 : 1)  // Sort numeric rooms first
                                .ThenBy(room => helper_repository.IsNumeric(room.RoomNumber)
                                ? room.RoomNumber.PadLeft(10, '0')   // Convert numeric to string and pad with zeros for correct numeric sorting
                                : new string(room.RoomNumber.TakeWhile(char.IsLetter).ToArray()).ToUpper()) // Sort by prefix (if alphanumeric), ignorecase
                                .ThenBy(room => helper_repository.IsNumeric(room.RoomNumber)
                                ? room.RoomNumber.PadLeft(10, '0')   // Pad numeric part for proper sorting
                                : new string(room.RoomNumber.SkipWhile(char.IsLetter).ToArray()).PadLeft(10, '0'))  // Sort by numeric part after the prefix
                                .ToList();
                    }
                    else
                    {
                        LstRm = new List<RoomComModel>
                                        { new RoomComModel
                                            {
                                                ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + " | " + dst1.Tables[0].Rows[0][1].ToString()
                                            }
                                        };
                    }
                }
                else
                {
                    LstRm = new List<RoomComModel>
                                   {
                                        new RoomComModel { ErrorDesc = "-1 | No data found" }
                                    };
                }
            }
            catch (Exception x)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new DataSet();
                dstDB = ErrorPublish.ErrorPublish(x, helper_repository.strinternalerror + "- GetAllRoomInfo_new", this.GetType().Name);
                LstRm = new List<RoomComModel>
                                {
                                    new RoomComModel { ErrorDesc = helper_repository.strinternalerror +  "- GetAllRoomInfo_new" }
                                };
            }
            return LstRm;
        }



        /// <summary>
        /// GP - 4/24/2023 - GetAllRoomInfo_new new method - Get all Rooms for a hotel from datatable
        /// </summary>
        /// <param name="dt"></param>
        /// <returns>
        /// [List<RoomComModel>] - Get all Rooms for a hotel from datatable
        /// </returns>
        private List<RoomComModel> GetAllRoomInfo_new(DataTable dt)
        {
            List<RoomComModel> listRms = new();
            RoomComModel comMdlObj = new();
            int count = 0;
            List<Room_new> lstRmObj = new();



            listRms = (from dr in dt.AsEnumerable()
                       select new RoomComModel
                       {
                           RoomId = helper_repository.CheckForDBNull(dr["RoomID"]) ? Convert.ToInt32(dr["RoomID"]) : 0,
                           RoomNumber = helper_repository.CheckForDBNull(dr["Room_Number"]) ? Convert.ToString(dr["Room_Number"]) : "",
                           RC_NoOfBar = helper_repository.CheckForDBNull(dr["Room_NoOfBar"]) ? Convert.ToInt32(dr["Room_NoOfBar"]) : 0,
                           RC_PmsSts = helper_repository.CheckForDBNull(dr["RmPms_Sts"]) ? Convert.ToByte(dr["RmPms_Sts"]) : (byte)19,
                           RC_GuestNm = helper_repository.CheckForDBNull(dr["RmPms_GuestNm"]) ? Convert.ToString(dr["RmPms_GuestNm"]) : "",
                           RC_NoOfGuest = helper_repository.CheckForDBNull(dr["RmPms_NoOfGuest"]) ? Convert.ToInt32(dr["RmPms_NoOfGuest"]) : 0,
                           RC_CheckIn = helper_repository.CheckForDBNull(dr["RmPms_CheckIn"]) ? Convert.ToDateTime(dr["RmPms_CheckIn"]) : helper_repository.datetimedefault(),
                           RC_CheckOut = helper_repository.CheckForDBNull(dr["RmPms_CheckOut"]) ? Convert.ToDateTime(dr["RmPms_CheckOut"]) : helper_repository.datetimedefault(),
                           //RmBarID = bar.RmBarId,//primary key for room bar info //GP - roombarinfo is removed no primary key
                           RmBarID = helper_repository.CheckForDBNull(dr["Barid"]) ? Convert.ToInt32(dr["Barid"]) : 0,
                           RC_RmBarId = helper_repository.CheckForDBNull(dr["Bar_barId"]) ? Convert.ToString(dr["Bar_barId"]) : "",
                           RC_RmBarMOdelId = helper_repository.CheckForDBNull(dr["Bar_RmBar_BarModelID"]) ? Convert.ToInt32(dr["Bar_RmBar_BarModelID"]) : 0, //bar model ID
                           RoomBarModelNm = helper_repository.CheckForDBNull(dr["Bar_model"]) ? Convert.ToString(dr["Bar_model"]) : "",
                           RC_BarSts = (int)((Stage?)(helper_repository.CheckForDBNull(dr["RmBar_Sts"]) ? Convert.ToByte(dr["RmBar_Sts"]) : 0)),
                           RmBarSts_Str = helper_repository.CheckForDBNull(dr["RmBar_Sts"]) ? ((Convert.ToInt32(dr["RmBar_Sts"]) > 0)
                            ?
                             Enum.GetName(typeof(Stage), (Convert.ToInt32(dr["RmBar_Sts"])))
                           :
                             "")
                           :
                             "",
                           RC_LockSts = (int)((BarLockSts?)(helper_repository.CheckForDBNull(dr["RmBar_LockSts"]) ? Convert.ToByte(dr["RmBar_LockSts"]) : 0)),
                           RmBarLockSts_Str = helper_repository.CheckForDBNull(dr["RmBar_LockSts"]) ? ((Convert.ToInt32(dr["RmBar_LockSts"]) > 0)
                            ?
                             Enum.GetName(typeof(BarLockSts), (Convert.ToInt32(dr["RmBar_LockSts"])))
                           :
                             "")
                           :
                             "",
                           //RmMenuID = rmObj.LstMenuInfo.Count > 0 ? rmObj.LstMenuInfo[count].RmMenuId : 0, //primary key Bar menu id//GP - roommenuinfo is removed no primary key
                           RC_MenuId = helper_repository.CheckForDBNull(dr["Bar_RmMenu_MenuId"]) ? Convert.ToInt32(dr["Bar_RmMenu_MenuId"]) : 0, //Bar menu id
                           RC_MenuNm = helper_repository.CheckForDBNull(dr["barmenuname"]) ? Convert.ToString(dr["barmenuname"]) : "",
                           RC_RefilrName = helper_repository.CheckForDBNull(dr["refillername"]) ? Convert.ToString(dr["refillername"]) : "",
                           RC_RefillTm = helper_repository.CheckForDBNull(dr["RmRflr_RefillTm"]) ? Convert.ToDateTime(dr["RmRflr_RefillTm"]) : helper_repository.datetimedefault(),
                           ErrorDesc = "0|Success"
                       }).ToList();



            listRms.OrderBy(s => s.RoomNumber);
            return listRms;
        }




        /// <summary>
        /// GP - 04/24/2022 - New method InsertBulkRoomInfo - save Room info along with bar and menu list for each room
        /// KRTK - 12/26/2023 - MS-43 - Added event generation on successfully inserting rooms
        /// KRTK - 01/11/2024 - MS-43 - Passing user name as null if user ID is not passed from UI
        /// KRTK - 05/26/2025 - Passing User ID while saving Added room event 
        /// </summary>
        /// <param name="LstRmObj"></param>
        /// <returns>
        /// Comretvalues - Flag - Success(ID) / Fail (-1)
        /// </returns>
        public Comretvalues InsertBulkRoomInfo_new(List<Room_new> LstRmObj)
        {
            Comretvalues cmrt = new();
            Comretvalues cmrt_barmenuinfo = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            UserOps userops = new(_appDflts);
            EventOps evntOps = new(_appDflts);
            MenuOps mno = new(_appDflts);
            string empty = "";
            List<string> roomFails = new();
            List<string> barFails = new();
            List<string> rmSetFails = new();
            DelBsnsRule delops = new(_appDflts);
            try
            {
                if (LstRmObj.Count > 0)
                {
                    dictionputassvar.Add("int_RoomId", (int)DataTypeId.Int);
                    dictionputassvar.Add("int_Room_NoOfBar", (int)DataTypeId.Int);
                    dictionputassvar.Add("var_Room_Number", (int)DataTypeId.VarChar);

                    foreach (Room_new r in LstRmObj)
                    {
                        strbuild.Append("1" + helper_repository.colsep + r.RoomId + helper_repository.colsep);
                        strbuild.Append("2" + helper_repository.colsep + r.RmNoofBar + helper_repository.colsep);
                        strbuild.Append("3" + helper_repository.colsep + r.RoomNumber);

                        cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                        dst1 = db1.DBTransact("S5NTP.Rooms_Save", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);

                        if (dst1.Tables[0].Rows.Count > 0)
                        {
                            if (Convert.ToInt32(dst1.Tables[0].Rows[0][0].ToString()) > 0)
                            {
                                bool fail = false;
                                int RoomId = Convert.ToInt32(dst1.Tables[0].Rows[0][0].ToString().Split("|")[0].Trim());
                                if (r.LstBarInfo.Count == r.RmNoofBar)
                                    //method(bar list, menu list, roomid, roomset id, roomsetname, insert flag)
                                    // cmrt_barmenuinfo = SaveBarAndMenuInfoForEachRoom_new(r.LstBarInfo, RoomId, 0, "", 0);
                                    if (r.LstBarInfo.Count > 0 && r.LstBarInfo[0].UserID == 0)
                                        r.LstBarInfo[0].UserID = r.UserID;
                                cmrt_barmenuinfo = SaveBarAndMenuandRefillerInfoForEachRoom_new(r.LstBarInfo, RoomId, 0, "", 0, out empty, r.RoomNumber, false);
                                string tempBars = "";
                                if (cmrt_barmenuinfo.Comm_ErrorDesc.Contains("Failed to add bars"))
                                {
                                    tempBars = cmrt_barmenuinfo.Comm_ErrorDesc.Split("|")[1].Split("Failed to add bars:")[1].Trim();
                                    barFails.AddRange(tempBars.Split(","));

                                    // KRTK - 08/26/2025 - Added to delete rooms without bars
                                    if (r.LstBarInfo.Count > 0 && tempBars.Split(",").Count() == r.LstBarInfo.Count)
                                    {
                                        delops.DeleteRoom(RoomId, r.UserID);
                                        roomFails.Add(r.RoomNumber);
                                        fail = true;
                                    }
                                }

                                //SMR - 27/04/2023 - Once Room info is inserted with bar id -- Update the cache which contains all the bar info
                                //brcmdOps.UpdateAllBarInfoAtCache();
                                // KRTK - 08/29/2025 - Added check to skip trying to add to room set and generating event
                                if (!fail)
                                {
                                    //Add Room under selected roomset
                                    if (LstRmObj.First().RoomSetID > 0)
                                    {
                                        if (!saveRoomUnderRoomSet(RoomId, LstRmObj.First().RoomSetID, LstRmObj.First().RoomSet_Name).Comm_ErrorDesc.Contains("-1"))
                                        {
                                            cmrt.Comm_ErrorDesc += "Room attached to roomset successfully";
                                        }
                                        else
                                        {
                                            cmrt.Comm_ErrorDesc += "Roomset Insert Failed";
                                            rmSetFails.Add(r.RoomNumber);
                                        }
                                    }
                                    else
                                    {
                                        cmrt.Comm_ErrorDesc += "No Roomset Added to Room";
                                    }

                                    cmrt = new Comretvalues { Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() + "|" + cmrt_barmenuinfo.Comm_ErrorDesc + "|" + cmrt.Comm_ErrorDesc };
                                    if (!(dst1.Tables[0].Rows[0][0].ToString().Contains("-1")))
                                    {
                                        Users user = new();
                                        List<Users> LstUsers = new();
                                        if (LstRmObj.First().UserID > 0)
                                        {
                                            user.UserID = LstRmObj.First().UserID; ;
                                            LstUsers = userops.GetUserInformation(user);
                                            user = LstUsers.First();
                                        }
                                        List<int> barmenuids = new();
                                        List<string> barids = new();

                                        if (!string.IsNullOrEmpty(cmrt_barmenuinfo.Comm_ErrorDesc))
                                        {
                                            if (tempBars != "")
                                            {
                                                barmenuids = r.LstBarInfo.Where(w => !barFails.Contains(w.Bar_barId)).Select(w => w.Bar_RmMenu_MenuId).ToList();
                                                barids = r.LstBarInfo.Where(w => !barFails.Contains(w.Bar_barId) && w.Bar_RmMenu_MenuId > 0).Select(w => w.Bar_barId).ToList();
                                            }
                                            else
                                            {
                                                barmenuids = r.LstBarInfo.Select(w => w.Bar_RmMenu_MenuId).ToList();
                                                barids = r.LstBarInfo.Where(w => w.Bar_RmMenu_MenuId > 0).Select(w => w.Bar_barId).ToList();
                                            }

                                            string menus = string.Join(", ", mno.GetBarMenuDetails(new BarMenu()).Where(w => barmenuids.Contains(w.BarMenuId)).Select(w => w.Menu_Name).ToList());
                                            menus = menus != "" ? menus : "None";
                                            string bars = string.Join(", ", barids);
                                            bars = bars != "" ? bars : "None";
                                            Events evnt = new Events
                                            {
                                                Event_Type = "Added Room",
                                                Event_RoomID = RoomId,
                                                Event_RoomNumber = r.RoomNumber,
                                                Event_UserID = LstRmObj.First().UserID,
                                                Event_UserName = user.User_FirstName,
                                                Event_DoorCode = "NONE",
                                                Event_SafeCode = "NONE",
                                                Event_Desc = $"Added Room with menu(s) = {menus}; Bar(s) = {bars}",
                                                Event_CreateTime = DateTime.Now
                                            };
                                            evntOps.Events_Save(evnt);
                                        }
                                    }
                                }
                            }
                            else
                            {
                                //return new Comretvalues { Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() };                              
                                roomFails.Add(r.RoomNumber);
                            }

                        }
                        else
                        {
                            //return new Comretvalues { Comm_ErrorDesc = "-1|Failed" };
                            roomFails.Add(r.RoomNumber);
                        }

                        strbuild.Clear();
                        cmddb = new();
                        dst1.Clear();
                    }

                    //if(roomFails.Count == 0 && rmSetFails.Count == 0 && barFails.Count == 0)
                    //    cmrt.Comm_ErrorDesc = "0|Inserted successfully";

                    // KRTK - 08/26/2025 - Added to show alerts as per need
                    //if (dst1.Tables[0].Rows.Count > 0)
                    //{
                    //    if (Convert.ToInt32(dst1.Tables[0].Rows[0][0].ToString()) > 0)
                    //    {
                    if (roomFails.Count != LstRmObj.Count && barFails.Count != LstRmObj.Sum(w => w?.LstBarInfo?.Count))
                        cmrt.Comm_ErrorDesc = "0|Inserted successfully";
                    else
                    {
                        cmrt.Comm_ErrorDesc = "-1|";
                        //if (roomFails.Count > 0)
                        //    cmrt.Comm_ErrorDesc += $"Failed to add rooms: {string.Join(", ", roomFails)}";
                        //if (barFails.Count > 0)
                        //    cmrt.Comm_ErrorDesc += (roomFails.Count > 0 ? "\n" : "") + $"Failed to add bars: {string.Join(", ", barFails)}";
                        //if (rmSetFails.Count > 0)
                        //    cmrt.Comm_ErrorDesc += ((roomFails.Count > 0 || barFails.Count > 0) ? "\n" : "") + $"Failed to add rooms to roomset: {string.Join(", ", rmSetFails)}";

                        cmrt.Comm_ErrorDesc += "Duplicate Value can't be inserted";
                        if (barFails.Count > 0 && roomFails.Count > 0)
                            cmrt.Comm_ErrorDesc.Replace("Value", "bars and rooms");
                        else if (barFails.Count > 0)
                            cmrt.Comm_ErrorDesc.Replace("Value", "bars");
                        else if (roomFails.Count > 0)
                            cmrt.Comm_ErrorDesc.Replace("Value", "rooms");

                        if (rmSetFails.Count > 0)
                            cmrt.Comm_ErrorDesc += ((roomFails.Count > 0 || barFails.Count > 0) ? "\n" : "") + "Rooms can't be inserted to roomset";
                    }
                    //    }
                    //    else
                    //    {
                    //        cmrt.Comm_ErrorDesc = "-1|Insert failed";
                    //    }
                    //}
                    //else
                    //{
                    //    cmrt.Comm_ErrorDesc = "-1|Insert failed";
                    //}
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + " - InsertBulkRoomInfo_new", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + " - InsertBulkRoomInfo_new" };
            }
            return cmrt;
        }







        /// <summary>
        /// GP - 04/24/2023 - New method to save bar menu and refiller details - Save Bar and Menu Info for each room ,Attach the room under roomset selection, if InsUpdtFlg - comes as 0 - dont update room set else update   
        /// SMR - 05/09/2023 - if perform immediate change is checked - send IR command for selected room(assuming one room is having one bar) 
        /// TBD - SMR - if one room contains more than 1 bar then send IR for specific bar only -- 
        /// KRTK - 12/26/2023 - MS-43 - Added event generation on successfully editing bars
        /// KRTK - 12/27/2023 - Commented previous change as it is not required as model change is not happening
        /// KRTK - 12/28/2023 - Added user ID to collection for event generation
        /// KRTK - 03/26/2024 - MS-305 - Made changes as per CR
        /// KRTK - 08/06/2025 - Added individual flag to identify between individual and bulk save. It is being used to customize the alert.
        /// </summary>
        /// <param name="lstBarInfo"></param>
        /// <param name="roomId"></param>
        /// <param name="roomSetID"></param>
        /// <param name="roomSetName"></param>
        /// <param name="InsUpdtFlg"></param>
        /// <returns>
        /// [Comretvalues] -  Gets successful or fail message when inserted or updated
        /// </returns>
        public Comretvalues SaveBarAndMenuandRefillerInfoForEachRoom_new(List<Bar>? lstBarInfo, int roomId, int roomSetID, string roomSetName, int InsUpdtFlg, out string RoomIds_For_IR, string roomNumber, bool individual)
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
            int intUpdtSts = 0;
            int intCount = 0;
            RoomIds_For_IR = "";
            UserOps userops = new(_appDflts);
            EventOps evntOps = new(_appDflts);
            List<string> success = new();
            List<string> fail = new();
            List<int> updt = new();
            try
            {
                if (lstBarInfo.Count > 0)
                {
                    //dictionputassvar.Add("int_RmBarID", (int)DataTypeId.Int);
                    dictionputassvar.Add("int_RmBar_RoomID", (int)DataTypeId.Int);
                    dictionputassvar.Add("int_RmBar_BarModelID", (int)DataTypeId.Int);
                    dictionputassvar.Add("var_RmBar_BarID", (int)DataTypeId.VarChar);
                    //dictionputassvar.Add("var_RmBar_BarIP", (int)DataTypeId.VarChar);
                    dictionputassvar.Add("ty_RmBar_Sts", (int)DataTypeId.TinyInt);
                    dictionputassvar.Add("ty_RmBar_LockSts", (int)DataTypeId.TinyInt);
                    //dictionputassvar.Add("int_RmMenuID", (int)DataTypeId.Int);
                    dictionputassvar.Add("int_RmMenu_MenuId", (int)DataTypeId.Int);
                    dictionputassvar.Add("int_RmBar_DeviceID", (int)DataTypeId.Int);
                    dictionputassvar.Add("int_RmRflr_UserID", (int)DataTypeId.Int);
                    dictionputassvar.Add("dt_RmRflr_RefillTm", (int)DataTypeId.DateTime);
                    dictionputassvar.Add("ty_RmRflr_Sts", (int)DataTypeId.TinyInt);
                    dictionputassvar.Add("ty_Bar_RmMenu_PrfmMenuChng", (int)DataTypeId.TinyInt);
                    dictionputassvar.Add("int_UserID", (int)DataTypeId.Int);

                    List<string> strlistholder = new List<string>();

                    arrstrbuld = new string[lstBarInfo.Count];
                    arrspname = new string[lstBarInfo.Count];
                    arrtcmddb = new MySqlCommand[lstBarInfo.Count];
                    int check_menu_bar_info = 1;

                    foreach (Bar b in lstBarInfo)
                    {
                        if (b.Bar_RmBar_BarModelID > 0 && b.Bar_RmMenu_MenuId > 0)
                        {
                            b.Bar_stageState = b.Bar_stageState == null ? Stage.UNTESTED : b.Bar_stageState; // Default insert Stage state
                            b.Bar_myLockStatus = b.Bar_myLockStatus == null ? BarLockSts.UNLOCKED : b.Bar_myLockStatus; // Default insert lock status
                                                                                                                        //strbuild.Append("1" + helper_repository.colsep + b.RmBarId + helper_repository.colsep);
                            strbuild.Append("1" + helper_repository.colsep + roomId + helper_repository.colsep);
                            strbuild.Append("2" + helper_repository.colsep + b.Bar_RmBar_BarModelID + helper_repository.colsep);
                            strbuild.Append("3" + helper_repository.colsep + b.Bar_barId + helper_repository.colsep);
                            //strbuild.Append("4" + helper_repository.colsep + b.Bar_ipAddress + helper_repository.colsep);
                            strbuild.Append("4" + helper_repository.colsep + (int)b.Bar_stageState + helper_repository.colsep);
                            strbuild.Append("5" + helper_repository.colsep + (int)b.Bar_myLockStatus + helper_repository.colsep);
                            //strbuild.Append("8" + helper_repository.colsep + lstMenuInfo[intCount].RmMenuId + helper_repository.colsep);
                            strbuild.Append("6" + helper_repository.colsep + b.Bar_RmMenu_MenuId + helper_repository.colsep);
                            strbuild.Append("7" + helper_repository.colsep + b.Bar_DeviceID + helper_repository.colsep);
                            strbuild.Append("8" + helper_repository.colsep + b.Bar_refilledBy + helper_repository.colsep);
                            strbuild.Append("9" + helper_repository.colsep + (b.Bar_lastRefilled.HasValue ? b.Bar_lastRefilled : helper_repository.datetimedefault()) + helper_repository.colsep);
                            strbuild.Append("10" + helper_repository.colsep + b.Bar_refillStatus + helper_repository.colsep);
                            strbuild.Append("11" + helper_repository.colsep + b.Bar_RmMenu_PrfmMenuChng + helper_repository.colsep);
                            strbuild.Append("12" + helper_repository.colsep + lstBarInfo.First().UserID);

                            cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                            arrstrbuld[intCount] = strbuild.ToString();
                            arrtcmddb[intCount] = cmddb;
                            arrspname[intCount] = "S5NTP.RmBarMenuRefillInfo_Save_new";

                            strbuild = new StringBuilder();
                            cmddb = new MySqlCommand();

                            //generate CommandObj for IR when Perform Immediate Change is checked
                            if (b.Bar_RmMenu_PrfmMenuChng == 1)//checked
                            {
                                if (intCount == 0)
                                {
                                    RoomIds_For_IR += roomId.ToString();
                                }
                                else
                                {
                                    RoomIds_For_IR += "#C!" + roomId;
                                }
                            }
                            intCount++;
                        }
                        else
                        {
                            check_menu_bar_info = 0;
                            break;
                        }
                    }
                    if (check_menu_bar_info == 1)
                    {
                        dst1 = db1.DBTransact(arrspname, arrstrbuld, arrtcmddb, S5NTPDBMngt.IsnLevel.ReadCommited);

                        if (dst1.Tables.Count > 0)
                        {
                            //if (Convert.ToInt32(dst1.Tables[0].Rows[0][0]) > 0)
                            //    cmrt.Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString();
                            //else
                            //    cmrt.Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString();

                            foreach (DataTable dtbl in dst1.Tables)
                            {
                                // KRTK - 09/01/2025 - Added to skip the step to avoid exceptions
                                // The condidtional block was creating exceptions for untested bars during immediate menu change
                                if (dtbl.Rows[0].Table.Columns.Contains("var_RmBar_BarID"))
                                {
                                    if (!dtbl.Rows[0][1].ToString().StartsWith("Event") && !dtbl.Rows[0][1].ToString().StartsWith("Updated"))
                                    {
                                        if (Convert.ToInt32(dtbl.Rows[0][0]) > 0)
                                            success.Add(dtbl.Rows[0][2].ToString());
                                        else
                                            fail.Add(dtbl.Rows[0]["var_RmBar_BarID"].ToString());
                                    }
                                    else if (dtbl.Rows[0][1].ToString().StartsWith("Updated"))
                                    {
                                        updt.Add(Convert.ToInt32(dtbl.Rows[0][0]));
                                    }
                                }
                            }

                            if (fail.Count == 0)
                                cmrt.Comm_ErrorDesc = "0|Saved successfully";
                            else
                            {
                                if (individual)
                                    // KRTK - 09/17/2025 - Previously -1 was not being passed in the error desc, it was causing issues on UI
                                    cmrt.Comm_ErrorDesc = $"-1|The entered Bar ID {fail[0]} is linked with another room. Enter a unique Bar ID.";
                                //cmrt.Comm_ErrorDesc = $"-1|Bar ID {fail[0]} belongs to another room. Please provide a unique Bar ID.";
                                else
                                    cmrt.Comm_ErrorDesc = $"-1|Failed to add bars: {string.Join(",", fail)}";
                            }

                            //SMR - 27/04/2023 - Once Room info is inserted with bar id -- Update the cache which contains all the bar info
                            //brcmdOps.UpdateAllBarInfoAtCache();

                            ////generate CommandObj for IR when Perform Immediate Change is checked
                            //if (RoomIds_For_IR != "")
                            //{
                            //    brcmdOps.SendBarCommands(new BarCmdWrpr { BCW_CmdTyp = "Suspend", BCW_RmIds = RoomIds_For_IR, Token = "avdfdrt43g2" });
                            //    Thread.Sleep(1000);
                            //    brcmdOps.SendBarCommands(new BarCmdWrpr { BCW_CmdTyp = "InitialiseRelease", BCW_RmIds = RoomIds_For_IR, BCW_SkipRfl = 1, Token = "avdfdrt43g2" });
                            //}

                            // KRTK - 12/27/2023 - Commented as it is not required
                            //if (!(cmrt.Comm_ErrorDesc.Contains("-1")) && InsUpdtFlg==1)
                            //{
                            //    Users user = new();
                            //    List<Users> LstUsers = new();
                            //    user.UserID = lstBarInfo.First().UserID;
                            //    LstUsers = userops.GetUserInformation(user);
                            //    user = LstUsers.First();
                            //    string bars = string.Join(", ", lstBarInfo.Where(w => w.Bar_RmMenu_MenuId > 0).Select(w => w.Bar_barId).ToList());
                            //    bars = bars != "" ? bars : "None";
                            //    Events evnt = new Events
                            //    {
                            //        Event_Type = "Edited Bar",
                            //        Event_RoomID = roomId,
                            //        Event_RoomNumber = roomNumber,
                            //        Event_UserName = user.User_FirstName,
                            //        Event_DoorCode = "NONE",
                            //        Event_SafeCode = "NONE",
                            //        Event_Desc = $"Edited Bar(s) {bars}",
                            //        Event_CreateTime = DateTime.Now
                            //    };
                            //    evntOps.Events_Save(evnt);
                            //}
                        }
                        else
                            cmrt.Comm_ErrorDesc = "-1|Save Failed";

                        if (InsUpdtFlg > 0 && roomSetID > 0)
                        {
                            if (!saveRoomUnderRoomSet(roomId, roomSetID, roomSetName).Comm_ErrorDesc.Contains("-1"))
                            {
                                cmrt.Comm_ErrorDesc += "Room attached to roomset successfully";
                            }
                        }
                    }
                    else
                    {
                        cmrt.Comm_ErrorDesc += "-1 | Bar Model or Menu Id are not valid";
                    }
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + " - SaveBarAndMenuandRefillerInfoForEachRoom_new", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + " - SaveBarAndMenuandRefillerInfoForEachRoom_new" };
            }
            return cmrt;
        }


        /// <summary>
        /// Directly attach the rooms under selected roomset
        /// </summary>
        /// <param name="RoomId">int</param>
        /// <param name="RoomSetID">int</param>
        /// <param name="roomSetName">string</param>
        /// <returns>
        /// [Comretvalues] -  Gets successful or fail message when updated or inserted
        /// </returns>
        private Comretvalues saveRoomUnderRoomSet(int RoomId, int RoomSetID, string roomSetName)
        {
            Comretvalues cmrt = new();
            //Add the Room under selected Room set
            if (RoomSetID > 0)
            {
                RoomSet rmsetOps = new();
                rmsetOps.RoomSetID = RoomSetID;
                rmsetOps.RoomSet_Name = roomSetName;
                rmsetOps.LstRmSetRm = new List<RoomSetRm> { new RoomSetRm { RoomId = RoomId } };
                rmsetOps.RoomsetSvflg = 1; //Insert room info under existing roomset

                cmrt = RoomSetdtlsSave(rmsetOps);
            }
            return cmrt;
        }




        /// <summary>
        /// SMR -- 03/04/2022 - save PMS info for each room
        /// GP - 04/24/2023 - new method for SaveRoomPmsInfo - save PMS info for each room
        /// KRTK - 12/28/2023 - MS-43 - Added event generation on check in and check out
        /// KRTK - 02/05/2024 - Added Honors and Group number - to be used in OnQ
        /// KRTK - 08/06/2024 - Added ReqCodes - FIAS CR
        /// KRTK - 08/06/2025 - Passing UserID from RmObj to pmsCmd object
        /// </summary>
        /// <param name="RmObj"></param>
        /// <returns>
        /// [Comretvalues] -  Gets successful or fail message when updated or inserted
        /// </returns>
        public Comretvalues SaveRoomPmsInfo_new(Room_new RmObj)
        {
            Comretvalues cmrt = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            MySqlCommand cmddb = new();
            BarCmdWrpr pmsCmd = new();
            EventOps evntOps = new(_appDflts);
            UserOps userops = new(_appDflts);
            try
            {
                //if vacant is updated - then send command first then update PMS info
                //SMR - this method gets called multiple places -- calling barcommandapi service for checkin/out as soon as room is saved, but internally again PMS info is being called, which is causing an indefinite loop and continous same commands are being sent to bar with overloading the service
                //so added a check point -- send RmPms_Sendinfo = 25 (only from UI) once room is saved, to avoid continous loop
                if (RmObj.PmsInfo.RmPms_Sendinfo == 25)
                {
                    if (RmObj.PmsInfo.RmPms_Sts == 0) //Vacant or Check Out
                    {
                        //Send Check out command to selected Room
                        pmsCmd = new();
                        pmsCmd.BCS_CmdSrc = "ROOM_EDIT";
                        pmsCmd.BCW_RmIds = RmObj.RoomId.ToString();
                        pmsCmd.Token = helper_repository.GetRandomAlphaNumeric(9);
                        pmsCmd.BCW_CmdTyp = "SecurityLock";
                        pmsCmd.BCS_SubCmdType = "CheckOut";
                        pmsCmd.UserID = RmObj.UserID;

                        brcmdOps.SendBarCommands(pmsCmd);
                    }
                }

                dictionputassvar.Add("int_RoomId", (int)DataTypeId.Int);
                dictionputassvar.Add("int_RmPmsId", (int)DataTypeId.Int);
                dictionputassvar.Add("int_RmPms_PmsId", (int)DataTypeId.Int);
                dictionputassvar.Add("var_RmPms_GuestNm", (int)DataTypeId.VarChar);
                dictionputassvar.Add("int_RmPms_NoOfGuest", (int)DataTypeId.Int);
                dictionputassvar.Add("var_RmPms_AccNo", (int)DataTypeId.VarChar);
                dictionputassvar.Add("dt_RmPms_CheckIn", (int)DataTypeId.DateTime);
                dictionputassvar.Add("dt_RmPms_CheckOut", (int)DataTypeId.DateTime);
                dictionputassvar.Add("ty_RmPms_Sts", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("var_roomnumber", (int)DataTypeId.VarChar);
                dictionputassvar.Add("ty_RmPms_guestprf", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("var_RmPms_VipSts", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_RmPms_Honors", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_RmPms_GroupNo", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_RmPms_ReqCodes", (int)DataTypeId.VarChar);
                dictionputassvar.Add("bint_RmPms_GuestId", (int)DataTypeId.BigInt);

                strbuild.Append("1" + helper_repository.colsep + RmObj.RoomId + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + RmObj.PmsInfo.RmPmsId + helper_repository.colsep);
                strbuild.Append("3" + helper_repository.colsep + RmObj.PmsInfo.RmPms_PmsId + helper_repository.colsep);
                strbuild.Append("4" + helper_repository.colsep + RmObj.PmsInfo.RmPms_GuestNm + helper_repository.colsep);
                strbuild.Append("5" + helper_repository.colsep + RmObj.PmsInfo.RmPms_NoOfGuest + helper_repository.colsep);
                strbuild.Append("6" + helper_repository.colsep + RmObj.PmsInfo.RmPms_AccNo + helper_repository.colsep);
                strbuild.Append("7" + helper_repository.colsep + RmObj.PmsInfo.RmPms_CheckIn + helper_repository.colsep);
                strbuild.Append("8" + helper_repository.colsep + RmObj.PmsInfo.RmPms_CheckOut + helper_repository.colsep);
                strbuild.Append("9" + helper_repository.colsep + RmObj.PmsInfo.RmPms_Sts + helper_repository.colsep);
                strbuild.Append("10" + helper_repository.colsep + RmObj.RoomNumber + helper_repository.colsep);
                strbuild.Append("11" + helper_repository.colsep + RmObj.PmsInfo.RmPms_GuestProf + helper_repository.colsep);
                strbuild.Append("12" + helper_repository.colsep + RmObj.PmsInfo.RmPms_VipSts + helper_repository.colsep);
                strbuild.Append("13" + helper_repository.colsep + RmObj.PmsInfo.RmPms_Honors + helper_repository.colsep);
                strbuild.Append("14" + helper_repository.colsep + RmObj.PmsInfo.RmPms_GroupNo + helper_repository.colsep);
                strbuild.Append("15" + helper_repository.colsep + RmObj.PmsInfo.RmPms_ReqCodes + helper_repository.colsep);
                strbuild.Append("16" + helper_repository.colsep + RmObj.PmsInfo.RmPms_GuestId);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.RmPmsInfo_Save", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);

                if (dst1.Tables[0].Rows.Count > 0)
                {
                    cmrt = new Comretvalues { Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() + "|" + dst1.Tables[0].Rows[0][2].ToString() };

                    //SMR - 09/19/2023 - Once PMS info is inserted -- Update the cache which contains all the bar info
                    //brcmdOps.UpdateAllBarInfoAtCache();

                    //SMR - this method gets called multiple places -- calling barcommandapi service for checkin/out as soon as room is saved, but internally again PMS info is being called, which is causing an indefinite loop and continous same commands are being sent to bar with overloading the service
                    //so added a check point -- send RmPms_Sendinfo = 25 (only from UI) once room is saved, to avoid continous loop
                    if (RmObj.PmsInfo.RmPms_Sendinfo == 25)
                    {
                        if (RmObj.PmsInfo.RmPms_Sts == 1) //Occupied or Check In
                        {
                            Task.Delay(1000);

                            //Send Check in command to selected Room
                            pmsCmd = new();
                            pmsCmd.BCS_CmdSrc = "ROOM_EDIT";
                            pmsCmd.BCW_RmIds = RmObj.RoomId.ToString();
                            pmsCmd.Token = helper_repository.GetRandomAlphaNumeric(9);
                            pmsCmd.BCW_CmdTyp = "SecurityUnlock";
                            pmsCmd.BCS_SubCmdType = "CheckIn";
                            pmsCmd.UserID = RmObj.UserID;

                            brcmdOps.SendBarCommands(pmsCmd);
                        }
                    }

                    if (!cmrt.Comm_ErrorDesc.Contains("-1"))
                    {
                        Users user = new();
                        List<Users> LstUsers = new();
                        // KRTK - 01/17/2024 - Added to resolve room number not going issue
                        int roomID = (RmObj.RoomId != null && RmObj.RoomId > 0) ? RmObj.RoomId : RmObj.PmsInfo.RoomId;
                        string roomNum = (RmObj.RoomNumber != null && RmObj.RoomNumber != "") ? RmObj.RoomNumber : RmObj.PmsInfo.RoomNumber;
                        if (RmObj.UserID > 0)
                        {
                            user.UserID = RmObj.UserID;
                            LstUsers = userops.GetUserInformation(user);
                            user = LstUsers.First();
                        }
                        Events evnt = new();
                        if (roomID > 0)
                        {
                            evnt = new Events
                            {
                                Event_Type = "Edited room",
                                Event_RoomID = roomID,
                                Event_RoomNumber = roomNum,
                                Event_UserName = RmObj.UserID > 0 ? user.User_FirstName : "PMS",
                                Event_DoorCode = "NONE",
                                Event_SafeCode = "NONE",
                                Event_Desc = $"Edited room {roomNum}",
                                Event_CreateTime = DateTime.Now
                            };
                            evntOps.Events_Save(evnt);
                        }

                        // KRTK - 03/19/2024 - Added to send room ID to event as it won't come from PMS Adapter
                        roomID = roomID > 0 ? roomID : int.Parse(dst1.Tables[0].Rows[0][2].ToString());
                        if (RmObj.PmsInfo.RmPms_Sts == 1)
                        {
                            evnt = new Events
                            {
                                Event_Type = "Check In",
                                Event_RoomID = roomID,
                                Event_RoomNumber = roomNum,
                                Event_UserName = RmObj.UserID > 0 ? user.User_FirstName : "PMS",
                                Event_DoorCode = "NONE",
                                Event_SafeCode = "NONE",
                                Event_Desc = "Check in message " + roomNum,
                                Event_CreateTime = DateTime.Now
                            };
                            evntOps.Events_Save(evnt);
                        }
                        else if (RmObj.PmsInfo.RmPms_Sts == 0 || RmObj.PmsInfo.RmPms_Sts == 2)
                        {
                            evnt = new Events
                            {
                                Event_Type = "Check Out",
                                Event_RoomID = roomID,
                                Event_RoomNumber = roomNum,
                                Event_UserName = RmObj.UserID > 0 ? user.User_FirstName : "PMS",
                                Event_DoorCode = "NONE",
                                Event_SafeCode = "NONE",
                                Event_Desc = "Check out message " + roomNum,
                                Event_CreateTime = DateTime.Now
                            };
                            evntOps.Events_Save(evnt);
                        }
                    }
                }
                else
                {
                    cmrt = new Comretvalues { Comm_ErrorDesc = "-1|Save Failed" };
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- SaveRoomPmsInfo_new", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- SaveRoomPmsInfo_new" };
            }
            return cmrt;
        }







        /// <summary>
        /// GP - 04/24/2023 - New method for pms save only - Save PMs for each room
        /// </summary>
        /// <param name="RmObj"></param>
        /// <returns>
        /// [Comretvalues] -  Gets successful or fail message when updated or inserted
        /// </returns>
        public Comretvalues EditIndividualRoomInfo_pms_new(Room_new RmObj)
        {
            Comretvalues cmrt = new();
            try
            {
                if (RmObj.RoomId > 0)
                {
                    if (RmObj.PmsInfo != null)
                    {
                        cmrt = SaveRoomPmsInfo_new(RmObj);
                    }
                }
                else
                {
                    cmrt = new Comretvalues { Comm_ErrorDesc = "-1|No Room Selected" };
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- EditIndividualRoomInfo_pms_new", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- EditIndividualRoomInfo_pms_new" };
            }
            return cmrt;
        }



        /// <summary>
        /// GP - 04/24/2023 - New Method for GetIndividualRoomDtls - Get individual room details for roomid - Room, PMS, Bar, Menu, Refill
        /// </summary>
        /// <param name="RmObj"></param>
        /// <returns>
        /// [Room_new] - Get A Room_new info if data present else single object with ErrorDesc in list
        /// </returns>
        public Room_new GetIndividualRoomDtls_new(Room_new RmObj)
        {
            Room_new room = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            MySqlCommand cmddb = new();
            try
            {
                dictionputassvar.Add("int_RoomId", (int)DataTypeId.Int);

                strbuild.Append("1" + helper_repository.colsep + RmObj.RoomId);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.GetRoomById_new", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        room = GetRoomDetailedInfo_new(dst1);
                    }
                    else
                    {
                        room = new Room_new { ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() };
                    }
                }
                else
                {
                    room = new Room_new { ErrorDesc = "-1|Failed" };
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GetIndividualRoomDtls_new", this.GetType().Name);
                room = new Room_new { ErrorDesc = helper_repository.strinternalerror + "- GetIndividualRoomDtls_new" };
            }
            return room;
        }





        /// <summary>
        /// GP - 04/24/2023 - GetRoomDetailedInfo new method - Get individual room details from dataset - Room, PMS, Bar, Menu, Refill
        /// GP - 02/05/2023 - Gets barproblem_reason
        /// </summary>
        /// <param name="dst1"></param>
        /// <returns>[Room_new] - Get A Room_new info from dataset</returns>
        public Room_new GetRoomDetailedInfo_new(DataSet dst1)
        {
            Room_new r = new();
            //Room Info

            if (dst1.Tables[0].Rows[0][0].ToString() == "0")
            {
                r.RoomId = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["RoomID"]) ? Convert.ToInt32(dst1.Tables[0].Rows[0]["RoomID"]) : 0;
                r.RoomNumber = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["Room_Number"]) ? Convert.ToString(dst1.Tables[0].Rows[0]["Room_Number"]) : "";
                r.RmNoofBar = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["Room_NoOfBar"]) ? Convert.ToInt32(dst1.Tables[0].Rows[0]["Room_NoOfBar"]) : 0;
                r.ErrorDesc = " 0 | Success";
            }



            //PMS info
            if (dst1.Tables[1].Rows.Count > 0)
            {
                if (dst1.Tables[1].Rows[0][0].ToString() == "0")
                {
                    r.PmsInfo = new RoomPmsInfo
                    {
                        RmPmsId = helper_repository.CheckForDBNull(dst1.Tables[1].Rows[0]["RmPmsId"]) ? Convert.ToInt32(dst1.Tables[1].Rows[0]["RmPmsId"]) : 0,
                        RoomId = helper_repository.CheckForDBNull(dst1.Tables[1].Rows[0]["RmPms_RoomID"]) ? Convert.ToInt32(dst1.Tables[1].Rows[0]["RmPms_RoomID"]) : 0,
                        RmPms_PmsId = helper_repository.CheckForDBNull(dst1.Tables[1].Rows[0]["RmPms_PmsId"]) ? Convert.ToInt32(dst1.Tables[1].Rows[0]["RmPms_PmsId"]) : 0,
                        RmPms_GuestNm = helper_repository.CheckForDBNull(dst1.Tables[1].Rows[0]["RmPms_GuestNm"]) ? Convert.ToString(dst1.Tables[1].Rows[0]["RmPms_GuestNm"]) : "",
                        RmPms_NoOfGuest = helper_repository.CheckForDBNull(dst1.Tables[1].Rows[0]["RmPms_NoOfGuest"]) ? Convert.ToInt32(dst1.Tables[1].Rows[0]["RmPms_NoOfGuest"]) : 0,
                        RmPms_AccNo = helper_repository.CheckForDBNull(dst1.Tables[1].Rows[0]["RmPms_AccNo"]) ? Convert.ToString(dst1.Tables[1].Rows[0]["RmPms_AccNo"]) : "",
                        RmPms_CheckIn = helper_repository.CheckForDBNull(dst1.Tables[1].Rows[0]["RmPms_CheckIn"]) ? Convert.ToDateTime(dst1.Tables[1].Rows[0]["RmPms_CheckIn"]) : helper_repository.datetimedefault(),
                        RmPms_CheckOut = helper_repository.CheckForDBNull(dst1.Tables[1].Rows[0]["RmPms_CheckOut"]) ? Convert.ToDateTime(dst1.Tables[1].Rows[0]["RmPms_CheckOut"]) : helper_repository.datetimedefault(),
                        RmPms_Sts = helper_repository.CheckForDBNull(dst1.Tables[1].Rows[0]["RmPms_Sts"]) ? Convert.ToByte(dst1.Tables[1].Rows[0]["RmPms_Sts"]) : (byte)19,
                        RmPms_VipSts = helper_repository.CheckForDBNull(dst1.Tables[1].Rows[0]["RmPms_VipSts"]) ? Convert.ToString(dst1.Tables[1].Rows[0]["RmPms_VipSts"]) : "",
                        RmPms_Honors = helper_repository.CheckForDBNull(dst1.Tables[1].Rows[0]["RmPms_Honors"]) ? Convert.ToString(dst1.Tables[1].Rows[0]["RmPms_Honors"]) : "",
                        RmPms_GroupNo = helper_repository.CheckForDBNull(dst1.Tables[1].Rows[0]["RmPms_GroupNo"]) ? Convert.ToString(dst1.Tables[1].Rows[0]["RmPms_GroupNo"]) : "",
                        RmPms_NoPost = helper_repository.CheckForDBNull(dst1.Tables[1].Rows[0]["RmPms_NoPost"]) ? Convert.ToByte(dst1.Tables[1].Rows[0]["RmPms_NoPost"]) : (byte)0,
                        ErrorDesc = "0 | Success"
                    };

                    r.RoomSts = r.PmsInfo.RmPms_Sts;
                }
                else
                {
                    r.PmsInfo = new RoomPmsInfo { ErrorDesc = dst1.Tables[1].Rows[0][0].ToString() + " | " + dst1.Tables[1].Rows[0][1].ToString() };
                }

            }
            else
            {
                r.PmsInfo = new RoomPmsInfo { ErrorDesc = " -1 | Get PMS Failed" };
            }


            //Bar Info
            r.LstBarInfo = new();
            r.LstBarInfo = getBarInfo(dst1.Tables[2]);




            r.ErrorDesc = "0|Success";
            return r;
        }

        /// <summary>
        /// GP - 04/24/2023 - getBarInfo - get list of bar data from datatable.
        /// </summary>
        /// <param name="dt"></param>
        /// <returns>[List<Bar>] - Get A List of Bar info from dataset</returns>

        private List<Bar> getBarInfo(DataTable dt)
        {
            //BarOps barOps = new(_appDflts);
            List<Bar> r = new();
            if (dt.Rows.Count > 0)
            {
                if (dt.Rows[0][0].ToString() == "0")
                {
                    DataTable dst = dt.AsEnumerable()
                                   .GroupBy(r => new { Barid = r["Barid"] })
                                   .Select(g => g.OrderBy(r => r["Barid"]).First())
                                    .CopyToDataTable();

                    r = (from rw in dst.AsEnumerable()
                         select new Bar
                         {
                             Bar_RmMenu_MenuId = helper_repository.CheckForDBNull(rw["Bar_RmMenu_MenuId"]) ? Convert.ToInt32(rw["Bar_RmMenu_MenuId"]) : 0,
                             Bar_RmMenu_Sts = helper_repository.CheckForDBNull(rw["Bar_RmMenu_Sts"]) ? Convert.ToInt32(rw["Bar_RmMenu_Sts"]) : 0,
                             // Bar_RmMenu_PrfmMenuChng = helper_repository.CheckForDBNull(rw["Bar_RmMenu_PrfmMenuChng"]) ? Convert.ToByte(rw["Bar_RmMenu_PrfmMenuChng"]) : (byte)0,
                             Bar_DesiredMenuID = helper_repository.CheckForDBNull(rw["Bar_DesiredMenuID"]) ? Convert.ToInt32(rw["Bar_DesiredMenuID"]) : 0,
                             barmenuname = helper_repository.CheckForDBNull(rw["barmenuname"]) ? Convert.ToString(rw["barmenuname"]) : "",
                             Bar_RmBar_BarModelID = helper_repository.CheckForDBNull(rw["Bar_RmBar_BarModelID"]) ? Convert.ToInt32(rw["Bar_RmBar_BarModelID"]) : 0,
                             Barid = helper_repository.CheckForDBNull(rw["Barid"]) ? Convert.ToInt32(rw["Barid"]) : 0,
                             Bar_barId = helper_repository.CheckForDBNull(rw["Bar_barId"]) ? Convert.ToString(rw["Bar_barId"]) : "",
                             Bar_ipAddress = helper_repository.CheckForDBNull(rw["Bar_ipAddress"]) ? (Convert.ToString(rw["Bar_ipAddress"]).Contains("ffff") ? Convert.ToString(rw["Bar_ipAddress"]).Split(":")[3] : Convert.ToString(rw["Bar_ipAddress"])) : "",
                             Bar_stageState = (Stage?)(helper_repository.CheckForDBNull(rw["RmBar_Sts"]) ? Convert.ToByte(rw["RmBar_Sts"]) : 0),
                             Bar_stageState_str = helper_repository.CheckForDBNull(rw["RmBar_Sts"]) ? ((Convert.ToInt32(rw["RmBar_Sts"]) > 0)
                                  ?
                                   Enum.GetName(typeof(Stage), (Convert.ToInt32(rw["RmBar_Sts"])))
                                 :
                                   "")
                                 :
                                   "",
                             Bar_myLockStatus = (BarLockSts?)(helper_repository.CheckForDBNull(rw["RmBar_LockSts"]) ? Convert.ToByte(rw["RmBar_LockSts"]) : 0),
                             Bar_myLockStatus_str = helper_repository.CheckForDBNull(rw["RmBar_LockSts"]) ? ((Convert.ToInt32(rw["RmBar_LockSts"]) > 0)
                                  ?
                                   Enum.GetName(typeof(BarLockSts), (Convert.ToInt32(rw["RmBar_LockSts"])))
                                 :
                                   "")
                                 :
                                   "",
                             Bar_DeviceID = helper_repository.CheckForDBNull(rw["Bar_DeviceID"]) ? Convert.ToByte(rw["Bar_DeviceID"]) : 0,
                             BarModel_Name = helper_repository.CheckForDBNull(rw["Bar_model"]) ? Convert.ToString(rw["Bar_model"]) : "",
                             Bar_refilledBy = helper_repository.CheckForDBNull(rw["Bar_refilledBy"]) ? Convert.ToInt32(rw["Bar_refilledBy"]) : 0,
                             Bar_refillStatus = helper_repository.CheckForDBNull(rw["Bar_refillStatus"]) ? Convert.ToInt32(rw["Bar_refillStatus"]) : 0,
                             Bar_lastRefilled = helper_repository.CheckForDBNull(rw["Bar_lastRefilled"]) ? Convert.ToDateTime(rw["Bar_lastRefilled"]) : helper_repository.datetimedefault(),
                             /*Bar_problems = helper_repository.CheckForDBNull(rw["BarPrblm_Reason"])
                                 ?
                                 ((Convert.ToInt32(rw["BarPrblm_Reason"]) > 0)
                                     ?
                                         (Problem)Convert.ToInt32(rw["BarPrblm_Reason"])
                                     :
                                     null)
                                 :
                                 null,
                             Bar_problems_str = helper_repository.CheckForDBNull(rw["BarPrblm_Reason"]) ? ((Convert.ToInt32(rw["BarPrblm_Reason"]) > 0)
                                  ?
                                   Enum.GetName(typeof(Problem), (Convert.ToInt32(rw["BarPrblm_Reason"])))
                                 :
                                   "")
                                 :
                                   "",*/
                             // Bar_problems = barOps.GetBarProblems(dt, helper_repository.CheckForDBNull(rw["Barid"]) ? Convert.ToInt32(rw["Barid"]) : 0),
                             ErrorDesc = "0 | Success"
                         }).ToList();
                }

                else
                {
                    r = new List<Bar> { new Bar { ErrorDesc = dt.Rows[0][0].ToString() + " | " + dt.Rows[0][1].ToString() } };
                }
            }
            else
            {
                r = new List<Bar> { new Bar { ErrorDesc = "-1 | Get Bar Failed" } };
            }
            return r;
        }



        /// <summary>
        /// GP - 04/24/2023 - New method for UpdateBulkRoomInfo - Update Bar info, Menu info and room status of multiple rooms
        /// KRTK - 12/26/2023 - MS-43 - Propagated user id to LstRoomInfo for event generation
        /// </summary>
        /// <param name="RmObj"></param>
        /// <returns>
        /// [Comretvalues] -  Gets successful or fail message when updated or inserted
        /// </returns>
        public Comretvalues UpdateBulkRoomInfo_new(RoomBulkInfo RmObj)
        {
            Comretvalues cmrt = new();
            try
            {
                RmObj.LstRoomInfo.First().UserID = RmObj.UserID;
                if (RmObj.RoomUpdtFlg == (int)helper_repository.RoomBulkUpdtFlg.BarModelUpdt)
                {
                    cmrt = UpdateRoomBarModelInfoBulk_new(RmObj.LstRoomInfo, RmObj.BarModelId_Old, RmObj.BarModelId_New, RmObj.BarMenuId_New);
                }
                else if (RmObj.RoomUpdtFlg == (int)helper_repository.RoomBulkUpdtFlg.BarMenuUpdt)
                {
                    cmrt = UpdateRoomBarMenuInfoBulk_new(RmObj.LstRoomInfo, RmObj.BarMenuId_Old, RmObj.BarMenuId_New, RmObj.BarMenuId_Old, RmObj.Bar_RmMenu_PrfmMenuChng);
                }
                else if (RmObj.RoomUpdtFlg == (int)helper_repository.RoomBulkUpdtFlg.RoomStatus)
                {
                    cmrt = UpdateRoomStatusBulk(RmObj.LstRoomInfo, RmObj.RoomSts);
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- UpdateBulkRoomInfo", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- UpdateBulkRoomInfo" };
            }
            return cmrt;
        }


        /// <summary>
        /// Get the filtered Room List based on old bar model id
        /// brMdlChckFlg - if(1) - Check whether all room has same bar model files or not
        /// </summary>
        /// <param name="LstRm">List<RoomComModel></param>
        /// <param name="OldBrMdl">int</param>
        /// <param name="brMdlChckFlg">int</param>
        /// <returns>
        /// List<RoomComModel> - filtered List
        /// </returns>
        private List<RoomComModel> getFltrdRmForBrMdlUpdt(List<RoomComModel> LstRm, int OldBrMdl, int brMdlChckFlg)
        {
            List<RoomComModel> LstFltrdRm = new();
            if (brMdlChckFlg == 1)
            {
                //Check whether all room has same bar model files or not
                bool sameFlg = false;
                int brModelId = Convert.ToInt32(LstRm.First().RC_RmBarMOdelId);
                sameFlg = LstRm.AsEnumerable().All(w => w.RC_RmBarMOdelId == brModelId) ? true : false;
                if (sameFlg)
                    return LstRm;
                else
                    return new List<RoomComModel>();
            }
            else
            {
                LstFltrdRm = LstRm.AsEnumerable().Where(w => w.RC_RmBarMOdelId == OldBrMdl).ToList();
            }
            return LstFltrdRm;
        }

        /// <summary>
        /// Checks whether new menu ID barmodel matches the bar model of the bars
        /// </summary>
        /// <param name="LstRm"></param>
        /// <param name="nwBrMenuId"></param>
        /// <returns>[List<RoomComModel>] - if every bar has same barmodel as of menu barmodel complete list is returned else empty list is returend</returns>
        private List<RoomComModel> getFltrdRmForBrMdlUpdt_menu_new(List<RoomComModel> LstRm, int nwBrMenuId)
        {

            //Check whether all room has same bar model files or not
            //bool sameFlg = false;
            //int brModelId = Convert.ToInt32(LstRm.First().RC_RmBarMOdelId);
            //sameFlg = LstRm.AsEnumerable().All(w => checkBarModelConnectionType_new(w, nwBrMenuId)) ? true : false;
            //if (LstRm.Count > 0)
            //{
            //    sameFlg = checkBarModelConnectionType_new(LstRm, nwBrMenuId);
            //}

            //if (sameFlg)
            //    return LstRm;
            //else
            //    return new List<RoomComModel>();

            //SMR - 04-25-24
            LstRm = checkBarModelConnectionType_new(LstRm, nwBrMenuId);
            return LstRm;

        }



        /// <summary>
        /// GP - 04/24/2023 - New updateRoomBarModelInfoBulk method - Update Bar Model info for bulk rooms
        /// KRTK - 12/26/2023 - MS-43 - Added int_UserId param
        /// </summary>
        /// <param name="LstRm"></param>
        /// <param name="OldBrMdl"></param>
        /// <param name="NewBarModelId"></param>
        /// <param name="NwBrMenuId"></param>
        /// <returns>
        /// [Comretvalues] -  Gets successful or fail message when updated or inserted
        /// </returns>
        private Comretvalues UpdateRoomBarModelInfoBulk_new(List<RoomComModel> LstRm, int OldBrMdl, int NewBarModelId, int NwBrMenuId)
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
            List<RoomComModel> rmFltrdList = new();
            try
            {
                if (LstRm.Count > 0)
                {
                    //filter rooms as per old bar model id - only pick which one matches
                    rmFltrdList = getFltrdRmForBrMdlUpdt(LstRm, OldBrMdl, 2);
                    if (rmFltrdList.Count > 0)
                    {
                        List<string> strlistholder = new List<string>();

                        arrstrbuld = new string[rmFltrdList.Count];
                        arrspname = new string[rmFltrdList.Count];
                        arrtcmddb = new MySqlCommand[rmFltrdList.Count];

                        dictionputassvar.Add("int_RoomId", (int)DataTypeId.Int);
                        dictionputassvar.Add("int_BarModelId", (int)DataTypeId.Int);
                        dictionputassvar.Add("int_BarModelId_Old", (int)DataTypeId.Int);
                        dictionputassvar.Add("int_BarMenuId", (int)DataTypeId.Int);
                        dictionputassvar.Add("int_RmBarId", (int)DataTypeId.Int);
                        dictionputassvar.Add("int_UserId", (int)DataTypeId.Int);


                        foreach (RoomComModel rm in rmFltrdList)
                        {
                            //check room id, old bar model id, new bar model id and bar menu id are not 0
                            if (rm.RoomId != 0)
                            {
                                if (OldBrMdl != 0 && NewBarModelId != 0)
                                {
                                    if (NwBrMenuId != 0)
                                    {
                                        strbuild.Append("1" + helper_repository.colsep + rm.RoomId + helper_repository.colsep);
                                        strbuild.Append("2" + helper_repository.colsep + NewBarModelId + helper_repository.colsep);
                                        strbuild.Append("3" + helper_repository.colsep + OldBrMdl + helper_repository.colsep);
                                        strbuild.Append("4" + helper_repository.colsep + NwBrMenuId + helper_repository.colsep);
                                        strbuild.Append("5" + helper_repository.colsep + rm.RmBarID + helper_repository.colsep);
                                        strbuild.Append("6" + helper_repository.colsep + LstRm.First().UserID);
                                    }
                                    else
                                    {
                                        cmrt.Comm_ErrorDesc = "-1|Desired bar menu id is not selected";
                                        return cmrt;
                                    }
                                }
                                else
                                {
                                    cmrt.Comm_ErrorDesc = "-1|Bar Model id values have not passed";
                                    return cmrt;
                                }
                            }
                            else
                            {
                                cmrt.Comm_ErrorDesc = "-1|Some Room id values have not passed";
                                return cmrt;
                            }

                            cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                            arrstrbuld[intCount] = strbuild.ToString();
                            arrtcmddb[intCount] = cmddb;
                            arrspname[intCount] = "S5NTP.RoomBarInfoBulk_Updt_new";

                            strbuild = new StringBuilder();
                            cmddb = new MySqlCommand();

                            intCount++;
                        }

                        dst1 = db1.DBTransact(arrspname, arrstrbuld, arrtcmddb, S5NTPDBMngt.IsnLevel.ReadCommited);

                        if (dst1.Tables.Count > 0)
                        {
                            cmrt.Comm_ErrorDesc = "-1 | Save Failed";
                            for (int i = 0; i < dst1.Tables.Count; i++)
                            {
                                if (dst1.Tables[i].Rows[0][0].ToString() == "0")
                                {
                                    cmrt.Comm_ErrorDesc = dst1.Tables[i].Rows[0][0].ToString() + "|" + dst1.Tables[i].Rows[0][1].ToString();
                                }
                            }

                        }
                        else
                            cmrt.Comm_ErrorDesc = "-1|Save Failed";
                    }
                    else
                    {
                        cmrt.Comm_ErrorDesc = "-1|Selected Rooms do not associate with Old Bar Model Id";
                    }
                }
                else
                {
                    cmrt.Comm_ErrorDesc = "-1|No Rooms are selected";
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- UpdateRoomBarModelInfoBulk_new", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- UpdateRoomBarModelInfoBulk_new" };
            }
            return cmrt;
        }





        /// <summary>
        /// GP - 04/24/2023 - New Method for UpdateRoomBarMenuInfoBulk - Update Bar Menu info for bulk rooms
        /// SMR - 06/09/2023 - if perform immediate change is checked - send IR command for selected room(assuming one room is having one bar) 
        /// TBD - SMR - if one room contains more than 1 bar then send IR for specific bar only
        /// KRTK - 12/26/2023 - MS-43 - Added int_UserId param
        /// </summary>
        /// <param name="LstRm"></param>
        /// <param name="oldBrMenuId"></param>
        /// <param name="nwBrMenuId"></param>
        /// <param name="pOldBrMdlId"></param>
        /// <returns>
        /// [Comretvalues] -  Gets successful or fail message when updated or inserted
        /// </returns>
        private Comretvalues UpdateRoomBarMenuInfoBulk_new(List<RoomComModel> LstRm, int oldBrMenuId, int nwBrMenuId, int pOldBrMdlId, int Bar_RmMenu_PrfmMenuChng)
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
            List<RoomComModel> rmFltrdList = new();
            string RoomIds_For_IR = "";
            try
            {
                if (LstRm.Count > 0)
                {
                    //check whether all room has same bar model files or not
                    rmFltrdList = getFltrdRmForBrMdlUpdt_menu_new(LstRm, nwBrMenuId);
                    if (rmFltrdList.Count > 0)
                    {
                        //SMR - 27/10/2022
                        //Check if all the selected rooms are having same model file and these bars can be updated with the menu which is associated with similar type model file. 
                        //if (checkBarModelConnectionType(rmFltrdList, nwBrMenuId))
                        //{
                        List<string> strlistholder = new List<string>();

                        arrstrbuld = new string[rmFltrdList.Count];
                        arrspname = new string[rmFltrdList.Count];
                        arrtcmddb = new MySqlCommand[rmFltrdList.Count];

                        dictionputassvar.Add("int_RoomId", (int)DataTypeId.Int);
                        dictionputassvar.Add("int_Barid", (int)DataTypeId.Int);
                        dictionputassvar.Add("int_BarMenuIdOld", (int)DataTypeId.Int);
                        dictionputassvar.Add("int_BarMenuIdNw", (int)DataTypeId.Int);
                        dictionputassvar.Add("tyBar_RmMenu_PrfmMenuChng", (int)DataTypeId.TinyInt);
                        dictionputassvar.Add("int_UserId", (int)DataTypeId.Int);

                        foreach (RoomComModel rm in rmFltrdList)
                        {
                            //check room id, old bar model id, new bar model id and bar menu id are not 0
                            if (rm.RoomId != 0)
                            {


                                if (oldBrMenuId != 0 && nwBrMenuId != 0)

                                {
                                    strbuild.Append("1" + helper_repository.colsep + rm.RoomId + helper_repository.colsep);
                                    strbuild.Append("2" + helper_repository.colsep + rm.RmBarID + helper_repository.colsep);
                                    strbuild.Append("3" + helper_repository.colsep + oldBrMenuId + helper_repository.colsep);
                                    strbuild.Append("4" + helper_repository.colsep + nwBrMenuId + helper_repository.colsep);
                                    strbuild.Append("5" + helper_repository.colsep + (Bar_RmMenu_PrfmMenuChng == 0 ? 1 : Bar_RmMenu_PrfmMenuChng) + helper_repository.colsep);
                                    strbuild.Append("6" + helper_repository.colsep + LstRm.First().UserID);
                                }
                                else
                                {
                                    cmrt.Comm_ErrorDesc = "-1|Bar Model id values have not passed";
                                    return cmrt;
                                }
                            }
                            else
                            {
                                cmrt.Comm_ErrorDesc = "-1|Some Room id values have not passed";
                                return cmrt;
                            }

                            cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                            arrstrbuld[intCount] = strbuild.ToString();
                            arrtcmddb[intCount] = cmddb;
                            arrspname[intCount] = "S5NTP.RoomMenuInfoBulk_Updt_new";

                            strbuild = new StringBuilder();
                            cmddb = new MySqlCommand();

                            intCount++;
                        }
                        //generate CommandObj for IR when Perform Immediate Change is checked
                        if (Bar_RmMenu_PrfmMenuChng != 2)//checked
                        {
                            RoomIds_For_IR = String.Join("#C!", rmFltrdList.Select(s => s.RoomId).ToArray());
                        }

                        dst1 = db1.DBTransact(arrspname, arrstrbuld, arrtcmddb, S5NTPDBMngt.IsnLevel.ReadCommited);

                        if (dst1.Tables.Count > 0)
                        {
                            //cmrt.Comm_ErrorDesc = "-1|Save Failed";
                            for (int i = 0; i < dst1.Tables.Count; i++)
                            {
                                if (dst1.Tables[i].Rows[0][0].ToString() == "0")
                                {
                                    cmrt.Comm_ErrorDesc = dst1.Tables[i].Rows[0][0].ToString() + "|" + dst1.Tables[i].Rows[0][1].ToString();
                                }
                            }
                            //generate CommandObj for IR when Perform Immediate Change is checked
                            //if (RoomIds_For_IR != "")
                            //{
                            //    brcmdOps.SendBarCommands(new BarCmdWrpr { BCW_CmdTyp = "Suspend", BCW_RmIds = RoomIds_For_IR, Token = "avdfdrt43g2" });
                            //    Thread.Sleep(1000);
                            //    brcmdOps.SendBarCommands(new BarCmdWrpr { BCW_CmdTyp = "InitialiseRelease", BCW_RmIds = RoomIds_For_IR, BCW_SkipRfl = 1, Token = "avdfdrt43g2" });
                            //}
                        }
                        else
                            cmrt.Comm_ErrorDesc = "-1|Save Failed";
                        //}
                        /* else
                         {
                             cmrt.Comm_ErrorDesc = "-1|Bar Model type for selected room is not matching";
                         }*/
                    }
                    else
                    {
                        cmrt.Comm_ErrorDesc = "-1|Selected Rooms are assigned to different bar model files or Bar Model type for selected room is not matching";
                    }
                }
                else
                {
                    cmrt.Comm_ErrorDesc = "-1|No Rooms are selected";
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- UpdateRoomBarMenuInfoBulk_new", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- UpdateRoomBarMenuInfoBulk_new" };
            }
            return cmrt;
        }


        /// <summary>
        /// SMR - 27/10/2022 - Suppose if all the selected rooms are having same model file and these bars can be updated with the menu which is associated with similar type model file. (Mean to say IR shelf of trays would be same but connection type would be different for the model file)" 
        /// GP - 20/04/2023 - Suppose if all the selected rooms are having same model file and these bars can be updated with the menu which is associated with similar type model file. (Mean to say IR shelf of trays would be same but connection type would be different for the model file)"  - Same comment as above
        /// SMR - 04/25/2024 - Pick only matching menu / model rooms - Changing the return type of the method to List<RoomComModel>
        /// </summary>
        /// <param name="pLstRm">List<RoomComModel></param>
        /// <returns>sameTypeFlg - flag for same bar model or different </returns>
        private List<RoomComModel> checkBarModelConnectionType_new(List<RoomComModel> pLstRm, int NewMenuID)
        {
            List<RoomComModel> lstFltrdRm = new();
            bool sameTypeFlg = false;
            BarModelStruc stndBrMdlStrc = new();
            BarModelOps barMdlOps = new(_appDflts);
            MenuOps mnuOps = new(_appDflts);
            BarModelOps brMdlOps = new(_appDflts);
            List<BarModel> lstBarMdl = new();
            int i = 0;
            try
            {
                //get bar menu details for new menu id
                List<BarMenu> menuLst = mnuOps.GetBarMenuDetails(new BarMenu { BarMenuId = NewMenuID });

                //similar phy bar config list
                lstBarMdl = brMdlOps.GetBrmdlsmlrstruc(new BarModel { BarModelID = menuLst.First().BarModelID });

                if (lstBarMdl.Count > 0)
                {
                    //sameTypeFlg = pLstRm.AsEnumerable().All(k => lstBarMdl.Any(w => w.BarModelID == k.RC_RmBarMOdelId)) ? true : false;

                    //filter rooms which are having same Model file / Menu
                    lstFltrdRm = pLstRm.Where(k => lstBarMdl.Any(w => w.BarModelID == k.RC_RmBarMOdelId)).ToList();
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- checkBarModelConnectionType_new", this.GetType().Name);
                sameTypeFlg = false;
                lstFltrdRm = new();
            }
            return lstFltrdRm;
        }


        /// <summary>
        /// SMR - 04/01/2022 -- Update Roomstatus (vaccant/occupied) for a set of rooms
        /// KRTK - 12/27/2023 - MS-43 - Added UserID for event generation
        /// </summary>
        /// <param name="LstRm">List<RoomComModel></param>
        /// <param name="Rmsts">int</param>
        /// <returns>
        /// Comretvalues - update flag (-1 - fail, 0 - pass)
        /// </returns>
        private Comretvalues UpdateRoomStatusBulk(List<RoomComModel> LstRm, int Rmsts)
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
            List<RoomComModel> rmFltrdList = new();
            try
            {
                if (LstRm.Count > 0)
                {
                    List<string> strlistholder = new List<string>();

                    arrstrbuld = new string[LstRm.Count];
                    arrspname = new string[LstRm.Count];
                    arrtcmddb = new MySqlCommand[LstRm.Count];

                    dictionputassvar.Add("int_RoomId", (int)DataTypeId.Int);
                    dictionputassvar.Add("int_RmSts", (int)DataTypeId.Int);
                    dictionputassvar.Add("int_UserId", (int)DataTypeId.Int);

                    foreach (RoomComModel rm in LstRm)
                    {
                        //check room id, old bar model id, new bar model id and bar menu id are not 0
                        if (rm.RoomId != 0)
                        {
                            strbuild.Append("1" + helper_repository.colsep + rm.RoomId + helper_repository.colsep);
                            strbuild.Append("2" + helper_repository.colsep + Rmsts + helper_repository.colsep);
                            strbuild.Append("3" + helper_repository.colsep + LstRm.First().UserID);
                        }
                        else
                        {
                            cmrt.Comm_ErrorDesc = "-1|Some Room id values have not passed";
                            return cmrt;
                        }

                        cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                        arrstrbuld[intCount] = strbuild.ToString();
                        arrtcmddb[intCount] = cmddb;
                        arrspname[intCount] = "S5NTP.RoomStatusBulk_Updt";

                        strbuild = new StringBuilder();
                        cmddb = new MySqlCommand();

                        intCount++;
                    }

                    dst1 = db1.DBTransact(arrspname, arrstrbuld, arrtcmddb, S5NTPDBMngt.IsnLevel.ReadCommited);

                    if (dst1.Tables.Count > 0)
                    {
                        cmrt.Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString();
                    }
                    else
                        cmrt.Comm_ErrorDesc = "-1|Save Failed";
                }
                else
                {
                    cmrt.Comm_ErrorDesc = "-1|No Rooms Selected";
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- UpdateRoomStatusBulk", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- UpdateRoomStatusBulk" };
            }
            return cmrt;
        }

        /// <summary>
        /// SMR - 03/17/2022 - Get filtered room list with bar and menu info - for Bulk room edit screen
        /// </summary>
        /// <param name="RmObj">RoomFilter</param>
        /// <returns>
        /// [List<RoomComModel>] - list of rooms
        /// </returns>
        public List<RoomComModel> GetFilteredRoomBasedOnRange(RoomFilter RmObj)
        {
            List<RoomComModel> room = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            MySqlCommand cmddb = new();
            try
            {
                dictionputassvar.Add("var_StrtRnge", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_EndRnge", (int)DataTypeId.VarChar);

                if (RmObj.RmPreFx != null)
                {
                    RmObj.RmRngStrt = RmObj.RmRngStrt != null ? RmObj.RmPreFx + RmObj.RmRngStrt : "";
                    RmObj.RmRngEnd = RmObj.RmRngEnd != null ? RmObj.RmPreFx + RmObj.RmRngEnd : "";
                }

                if (RmObj.RmSuFx != null)
                {
                    RmObj.RmRngStrt = RmObj.RmRngStrt != null ? RmObj.RmRngStrt + RmObj.RmSuFx : "";
                    RmObj.RmRngEnd = RmObj.RmRngEnd != null ? RmObj.RmRngEnd + RmObj.RmSuFx : "";
                }

                strbuild.Append("1" + helper_repository.colsep + RmObj.RmRngStrt + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + RmObj.RmRngEnd);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.Get_FilteredRooms", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        //room = GetAllFilteredRoomInfo(dst1.Tables[0]);
                        room = GetAllRoomInfo_new(dst1.Tables[0]);
                    }
                    else
                    {
                        room = new List<RoomComModel> { new RoomComModel { ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() } };
                    }
                }
                else
                {
                    room = new List<RoomComModel> { new RoomComModel { ErrorDesc = "-1|Failed" } };
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GetFilteredRoomBasedOnRange", this.GetType().Name);
                room = new List<RoomComModel> { new RoomComModel { ErrorDesc = helper_repository.strinternalerror + "- GetFilteredRoomBasedOnRange" } };
            }
            return room;
        }


        /// <summary>
        /// GP - 23/5/2023 -  Gets All Bar menus for LstroomComModels based on barmodelid
        /// </summary>
        /// <param name="LstroomComModels"></param>
        /// <returns>
        /// [List<Menu>] - Get A LstMenu of All Bar menus if data present else single object with ErrorDesc in list
        /// </returns>
        public List<Menu> GetBarmodelMenu(List<RoomComModel> LstroomComModels)
        {
            List<Menu> LstMenu = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            HashSet<int> hash_Barmodels = new();
            HashSet<int> hash_SimilarBarmodels = new();
            BarModelOps bmdops = new(_appDflts);
            List<BarModel> lstbrmdlobj = new List<BarModel>();
            string str_Barmodels = "";

            try
            {

                foreach (RoomComModel roomComModel in LstroomComModels)
                {
                    hash_Barmodels.Add(roomComModel.RC_RmBarMOdelId);
                }
                foreach (int i in hash_Barmodels)
                {
                    BarModel barModel = new() { BarModelID = i };
                    lstbrmdlobj = bmdops.GetBrmdlsmlrstruc(barModel);
                    foreach (BarModel barModel1 in lstbrmdlobj)
                    {
                        hash_SimilarBarmodels.Add(barModel1.BarModelID);
                    }
                }
                if (hash_SimilarBarmodels.Count() > 0)
                {
                    foreach (int j in hash_SimilarBarmodels)
                    {
                        str_Barmodels += j + helper_repository.Columnsep;
                    }

                    dictionputassvar.Add("var_BarModels", (int)DataTypeId.VarChar);

                    strbuild.Append("1" + helper_repository.colsep + str_Barmodels);

                    cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                    dst1 = db1.DBTransact("S5NTP.GetBarmenus_BarModelStr", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

                    if (dst1.Tables[0].Rows.Count > 0)
                    {
                        if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                        {

                            LstMenu = GetBarmodelMenu(dst1);
                        }
                        else
                        {
                            LstMenu = new List<Menu> { new Menu { ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() } };
                        }
                    }
                    else
                    {
                        LstMenu = new List<Menu> { new Menu { ErrorDesc = "-1|Failed" } };
                    }
                }
                else
                {
                    LstMenu = new List<Menu> { new Menu { ErrorDesc = "-1|No Similar bars" } };
                }
            }
            catch (Exception execp)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(execp, "Internal Server Error - GetBarmodelMenu", this.GetType().Name);
                LstMenu = new List<Menu> { new Menu { ErrorDesc = "-1 | Internal Server Error - GetBarmodelMenu" } };
            }

            return LstMenu;
        }

        /// <summary>
        /// GP - 23/5/2023 - Dataset method for GetBarmodelMenu method
        /// </summary>
        /// <param name="dst1"></param>
        /// <returns>
        /// [List<Menu>] - Get A LstMenu of All Bar menus from dataset
        /// </returns>
        private List<Menu> GetBarmodelMenu(DataSet dst1)
        {
            List<Menu> LstMenu = new();

            LstMenu = (from r in dst1.Tables[0].AsEnumerable()
                       select new Menu
                       {
                           MenuID = helper_repository.CheckForDBNull(r["BarMenuId"]) ? Convert.ToInt32(r["BarMenuId"]) : 0,
                           Menu_Name = helper_repository.CheckForDBNull(r["BarMenu_Name"]) ? Convert.ToString(r["BarMenu_Name"]) : "",
                           ErrorDesc = "0|Success"
                       }).ToList();
            return LstMenu;
        }


        /// <summary>
        /// KRTK - 01/04/2023 - Get individual room details by room number - Room, PMS, Bar, Menu, Refill
        /// </summary>
        /// <param name="RmNum">string</param>
        /// <returns>
        /// Room - Detailed Room info with PMS, Refill, Bar, Menu
        /// </returns>
        public Room_new GetIndividualRoomDtlsByRoomNo(string RmNum)
        {
            Room_new room = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            MySqlCommand cmddb = new();
            try
            {
                dictionputassvar.Add("var_RoomNo", (int)DataTypeId.VarChar);

                strbuild.Append("1" + helper_repository.colsep + RmNum);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.GetRoomByNo", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        room = GetRoomDetailedInfo_new(dst1);
                    }
                    else
                    {
                        room = new Room_new { ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() };
                    }
                }
                else
                {
                    room = new Room_new { ErrorDesc = "-1|Failed" };
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GetIndividualRoomDtlsByRoomNo", this.GetType().Name);
                room = new Room_new { ErrorDesc = helper_repository.strinternalerror + "- GetIndividualRoomDtlsByRoomNo" };
            }
            return room;
        }

        /// <summary>
        /// SMR - 05/22/2024 - get check in/out log from barcincoutpms table
        /// CHAI - 04/15/2026 - Changed BarcincoutpmsID from INT to BIGINT
        /// </summary>
        /// <returns></returns>
        public List<barcincoutpms> GetCinCoutInfoFromLogTbl()
        {
            List<barcincoutpms> lstBrCinCout = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            MySqlCommand cmddb = new();
            try
            {
                dst1 = db1.DBTransact("S5NTP.Get_Barcincoutpms", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        for (int i = 0; i < dst1.Tables[0].Rows.Count; i++)
                        {
                            barcincoutpms obj = new barcincoutpms
                            {
                                BarcincoutpmsID = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["BarcincoutpmsID"]) ? Convert.ToInt64(dst1.Tables[0].Rows[i]["BarcincoutpmsID"]) : 0,
                                Barcincoutpms_BarID = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["Barcincoutpms_BarID"]) ? Convert.ToString(dst1.Tables[0].Rows[i]["Barcincoutpms_BarID"]) : "",
                                Barcincoutpms_StatFlg = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["Barcincoutpms_StatFlg"]) ? Convert.ToByte(dst1.Tables[0].Rows[i]["Barcincoutpms_StatFlg"]) : (byte)0,
                                Baripcmdmsg = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["Baripcmdmsg"]) ? Convert.ToString(dst1.Tables[0].Rows[i]["Baripcmdmsg"]) : "",
                                ErrorDesc = "0|Success"
                            };
                            lstBrCinCout.Add(obj);
                        }
                    }
                    else
                    {
                        barcincoutpms obj = new barcincoutpms { ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() };

                        lstBrCinCout.Add(obj);
                    }
                }
                else
                {
                    barcincoutpms obj = new barcincoutpms { ErrorDesc = "-1|Failed" };

                    lstBrCinCout.Add(obj);
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GetCinCoutInfoFromLogTbl", this.GetType().Name);
                barcincoutpms obj = new barcincoutpms { ErrorDesc = helper_repository.strinternalerror + "- GetCinCoutInfoFromLogTbl" };
                lstBrCinCout.Add(obj);
            }
            return lstBrCinCout;
        }

        /// <summary>
        /// SMR - 05/22/2024 - update command send time in barcincoutpms once command is sent out
        /// CHAI - 04/15/2026 - Changed BarcincoutpmsID from INT to BIGINT
        /// </summary>
        /// <param name="cObj"></param>
        /// <returns></returns>
        public Comretvalues UpdtCmdSndTimeForCinCoutLog(barcincoutpms cObj)
        {
            Comretvalues cmrt = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            MySqlCommand cmddb = new();
            try
            {
                dictionputassvar.Add("bgnt_BarcincoutpmsID", (int)DataTypeId.BigInt);

                strbuild.Append("1" + helper_repository.colsep + cObj.BarcincoutpmsID);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.Barcincoutpms_TmUpdt", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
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
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- UpdtCmdSndTimeForCinCoutLog", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- UpdtCmdSndTimeForCinCoutLog" };
            }
            return cmrt;
        }


        /// <summary>
        /// KRTK - 07/15/2024 - Gets MAC address of last bar added to the room
        /// </summary>
        /// <param name="RoomNo">string</param>
        /// <returns>
        /// Comretvalues
        /// </returns>
        public Comretvalues GetBarMACFromRoomNo(string RoomNo)
        {
            Comretvalues cmrt = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar1 = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            try
            {
                dictionputassvar1.Add("var_RoomNo", (int)DataTypeId.VarChar);

                strbuild.Append("1" + helper_repository.colsep + RoomNo);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar1, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.GetBrMACFrmRmNo", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

                if (dst1.Tables[0].Rows.Count > 0)
                {
                    cmrt.Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString();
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
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - GetBarMACFromRoomNo", this.GetType().Name);
                cmrt.Comm_ErrorDesc = helper_repository.strinternalerror + " - GetBarMACFromRoomNo";
            }
            return cmrt;
        }

        /// <summary>
        /// KRTK - 07/29/2024 - Updates the no post status of a room 
        /// </summary>
        /// <param name="strroomno"></param>
        /// <param name="nopost"></param>
        /// <returns>
        /// [Comretvalues] -  Gets successful or fail message when updated
        /// </returns>
        public Comretvalues RmPmsNp_Updt(string strroomno, int nopost)
        {
            Comretvalues cmrt = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            MySqlCommand cmddb = new();
            try
            {
                dictionputassvar.Add("var_RoomNum", (int)DataTypeId.VarChar);
                dictionputassvar.Add("ty_NoPost", (int)DataTypeId.TinyInt);


                strbuild.Append("1" + helper_repository.colsep + strroomno + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + nopost);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.RmPmsNp_Updt", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    cmrt.Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString();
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
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- RmPmsNp_Updt", this.GetType().Name);
                cmrt.Comm_ErrorDesc = helper_repository.strinternalerror + "- RmPmsNp_Updt";
            }
            return cmrt;
        }

        /// <summary>
        /// KRTK - 08/06/2024 - Gets the no post status of a room 
        /// </summary>
        /// <param name="strroomno"></param>
        /// <returns>
        /// int
        /// </returns>
        public int GetRoomNPSts(string strroomno)
        {
            int NpSts = 0;
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            MySqlCommand cmddb = new();
            try
            {
                dictionputassvar.Add("var_RoomNum", (int)DataTypeId.VarChar);


                strbuild.Append("1" + helper_repository.colsep + strroomno);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.GetRmPmsNp", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0] == "0")
                        NpSts = int.Parse(dst1.Tables[0].Rows[0][1].ToString());
                }
            }
            catch (Exception ex)
            {

                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GetRoomNPSts", this.GetType().Name);
            }
            return NpSts;
        }






        #region  RoomOpsOldCodeBase_1605023
        /*
        /// <summary>
        /// SMR - 03/02/2022 - Get All Room Info
        /// </summary>
        /// <returns>
        /// [List<RoomComModel>] - Get A list of all room if data present else single object with ErrorDesc in list
        /// </returns>
        public List<RoomComModel> GetAllRoomInfo()
        {
            List<RoomComModel> LstRm = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            try
            {

                dst1 = db1.DBTransact("S5NTP.GetAllRoomInfo", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        LstRm = GetAllRoomInfo(dst1.Tables[0]);
                    }
                    else
                    {
                        LstRm = new List<RoomComModel>
                                        { new RoomComModel
                                            {
                                                ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + " | " + dst1.Tables[0].Rows[0][1].ToString()
                                            }
                                        };
                    }
                }
                else
                {
                    LstRm = new List<RoomComModel>
                                   {
                                        new RoomComModel { ErrorDesc = "-1 | No data found" }
                                    };
                }
            }
            catch (Exception x)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new DataSet();
                dstDB = ErrorPublish.ErrorPublish(x, helper_repository.strinternalerror + "- GetAllModulesGrantedForRole", this.GetType().Name);
                LstRm = new List<RoomComModel>
                                {
                                    new RoomComModel { ErrorDesc = helper_repository.strinternalerror +  "- GetAllModulesGrantedForRole" }
                                };
            }
            return LstRm;
        }

        /// <summary>
        /// Get all Rooms for a hotel from datatable
        /// </summary>
        /// <param name="dt">DataTable</param>
        /// <returns>List<RoomComModel></returns>
        private List<RoomComModel> GetAllRoomInfo(DataTable dt)
        {
            List<RoomComModel> listRms = new();
            RoomComModel comMdlObj = new();
            int count = 0;
            List<Room> lstRmObj = new();
            foreach (DataRow dr in dt.Rows)
            {
                Room rmObj = new Room { RoomId = Convert.ToInt32(dr["RoomID"]) };
                rmObj = GetIndividualRoomDtls(rmObj);
                if (rmObj.LstBarModelInfo.Count > 0)
                {
                    foreach (RmBarModelInfo bar in rmObj.LstBarModelInfo)
                    {
                        comMdlObj = new RoomComModel
                        {
                            RoomId = rmObj.RoomId,
                            RoomNumber = rmObj.RoomNumber,
                            RC_NoOfBar = rmObj.RmNoofBar,
                            RC_PmsSts = rmObj.PmsInfo != null ? rmObj.PmsInfo.RmPms_Sts : 0,
                            RC_GuestNm = rmObj.PmsInfo != null ? rmObj.PmsInfo.RmPms_GuestNm : "",
                            RC_NoOfGuest = rmObj.PmsInfo != null ? rmObj.PmsInfo.RmPms_NoOfGuest : 0,
                            RC_CheckIn = rmObj.PmsInfo != null ? rmObj.PmsInfo.RmPms_CheckIn : helper_repository.datetimedefault(),
                            RC_CheckOut = rmObj.PmsInfo != null ? rmObj.PmsInfo.RmPms_CheckOut : helper_repository.datetimedefault(),
                            RmBarID = bar.RmBarId,//primary key for room bar info
                            RC_RmBarId = bar.RmBar_BarID, //bar id
                            RC_RmBarMOdelId = bar.BarModelID, //bar model ID
                            RoomBarModelNm = bar.BarModel_Name,
                            RC_BarSts = bar.RmBarSts,
                            RmBarSts_Str = bar.RmBarSts_Str,
                            RC_LockSts = bar.RmBarLockSts,
                            RmBarLockSts_Str = bar.RmBarLockSts_Str,
                            RmMenuID = rmObj.LstMenuInfo.Count > 0 ? rmObj.LstMenuInfo[count].RmMenuId : 0, //primary key Bar menu id
                            RC_MenuId = rmObj.LstMenuInfo.Count > 0 ? rmObj.LstMenuInfo[count].RmMenu_MenuId : 0, //Bar menu id
                            RC_MenuNm = rmObj.LstMenuInfo.Count > 0 ? rmObj.LstMenuInfo[count].RmMenuNm : "",
                            RC_RefilrName = rmObj.RflrInfo != null ? rmObj.RflrInfo.RmEflrNm : "",
                            RC_RefillTm = rmObj.RflrInfo != null ? rmObj.RflrInfo.RmRflDateTm : helper_repository.datetimedefault(),
                            ErrorDesc = "0|Success"
                        };
                        count++;
                        listRms.Add(comMdlObj);
                    }
                }
                else
                {
                    comMdlObj = new RoomComModel
                    {
                        RoomId = rmObj.RoomId,
                        RoomNumber = rmObj.RoomNumber,
                        RC_NoOfBar = rmObj.RmNoofBar,
                        RC_PmsSts = rmObj.PmsInfo != null ? rmObj.PmsInfo.RmPms_Sts : 0,
                        RC_GuestNm = rmObj.PmsInfo != null ? rmObj.PmsInfo.RmPms_GuestNm : "",
                        RC_NoOfGuest = rmObj.PmsInfo != null ? rmObj.PmsInfo.RmPms_NoOfGuest : 0,
                        RC_CheckIn = rmObj.PmsInfo != null ? rmObj.PmsInfo.RmPms_CheckIn : helper_repository.datetimedefault(),
                        RC_CheckOut = rmObj.PmsInfo != null ? rmObj.PmsInfo.RmPms_CheckOut : helper_repository.datetimedefault(),
                        RC_RefilrName = rmObj.RflrInfo != null ? rmObj.RflrInfo.RmEflrNm : "",
                        RC_RefillTm = rmObj.RflrInfo != null ? rmObj.RflrInfo.RmRflDateTm : helper_repository.datetimedefault(),
                        ErrorDesc = "0|Success"
                    };
                    listRms.Add(comMdlObj);
                }
                count = 0;
                // listRms.Add(comMdlObj);
                // lstRmObj.Add(rmObj);
            }
            listRms.OrderBy(s => s.RoomNumber);
            return listRms;
        }

        /// <summary>
        /// Get List Room object from datatable
        /// </summary>
        /// <param name="dt">DataTable</param>
        /// <returns>
        /// [List<RoomComModel>] -- list room object
        /// </returns>
        private List<RoomComModel> GetAllRoomInfo_old(DataTable dt)
        {
            List<RoomComModel> listRms = new();
            listRms = (from rw in dt.AsEnumerable()
                       select new RoomComModel
                       {
                           RoomId = helper_repository.CheckForDBNull(rw["RoomID"]) ? Convert.ToInt32(rw["RoomID"]) : 0,
                           RoomNumber = helper_repository.CheckForDBNull(rw["Room_Number"]) ? Convert.ToString(rw["Room_Number"]) : "",
                           RC_PmsSts = helper_repository.CheckForDBNull(rw["RmPms_Sts"]) ? Convert.ToInt32(rw["RmPms_Sts"]) : 0,
                           RC_GuestNm = helper_repository.CheckForDBNull(rw["RmPms_GuestNm"]) ? Convert.ToString(rw["RmPms_GuestNm"]) : "",
                           RC_NoOfGuest = helper_repository.CheckForDBNull(rw["RmPms_NoOfGuest"]) ? Convert.ToInt32(rw["RmPms_NoOfGuest"]) : 0,
                           RC_CheckIn = helper_repository.CheckForDBNull(rw["RmPms_CheckIn"]) ? Convert.ToDateTime(rw["RmPms_CheckIn"]) : helper_repository.datetimedefault(),
                           RC_CheckOut = helper_repository.CheckForDBNull(rw["RmPms_CheckOut"]) ? Convert.ToDateTime(rw["RmPms_CheckOut"]) : helper_repository.datetimedefault(),
                           RC_RmBarId = helper_repository.CheckForDBNull(rw["RmBar_BarID"]) ? Convert.ToString(rw["RmBar_BarID"]) : "",
                           RC_BarSts = helper_repository.CheckForDBNull(rw["RmBar_Sts"]) ? Convert.ToInt32(rw["RmBar_Sts"]) : 0,
                           RC_LockSts = helper_repository.CheckForDBNull(rw["RmBar_LockSts"]) ? Convert.ToInt32(rw["RmBar_LockSts"]) : 0,
                           RC_MenuNm = helper_repository.CheckForDBNull(rw["Menu_Name"]) ? Convert.ToString(rw["Menu_Name"]) : "",
                           RC_RefilrName = helper_repository.CheckForDBNull(rw["User_FirstName"]) ? Convert.ToString(rw["User_FirstName"]) : "",
                           RC_RefillTm = helper_repository.CheckForDBNull(rw["RmRflr_RefillTm"]) ? Convert.ToDateTime(rw["RmRflr_RefillTm"]) : helper_repository.datetimedefault(),
                           ErrorDesc = "0|Success"
                       }).ToList();
            return listRms;
        }



        /// <summary>
        /// SMR - 03/04/2022 - save Room info along with bar and menu list for each room
        /// </summary>
        /// <param name="LstRmObj">[List<Room>]</param>
        /// <returns>
        /// Comretvalues - Flag - Success(ID) / Fail (-1)
        /// </returns>
        public Comretvalues InsertBulkRoomInfo(List<Room> LstRmObj)
        {
            Comretvalues cmrt = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            try
            {
                if (LstRmObj.Count > 0)
                {
                    dictionputassvar.Add("int_RoomId", (int)DataTypeId.Int);
                    dictionputassvar.Add("int_Room_NoOfBar", (int)DataTypeId.Int);
                    dictionputassvar.Add("var_Room_Number", (int)DataTypeId.VarChar);

                    foreach (Room r in LstRmObj)
                    {
                        strbuild.Append("1" + helper_repository.colsep + r.RoomId + helper_repository.colsep);
                        strbuild.Append("2" + helper_repository.colsep + r.RmNoofBar + helper_repository.colsep);
                        strbuild.Append("3" + helper_repository.colsep + r.RoomNumber);

                        cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                        dst1 = db1.DBTransact("S5NTP.Rooms_Save", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);

                        if (dst1.Tables[0].Rows.Count > 0)
                        {
                            if (Convert.ToInt32(dst1.Tables[0].Rows[0][0].ToString()) > 0)
                            {
                                int RoomId = Convert.ToInt32(dst1.Tables[0].Rows[0][0].ToString().Split("|")[0].Trim());
                                if (r.LstBarModelInfo.Count > 0 && r.LstMenuInfo.Count > 0)
                                    //method(bar list, menu list, roomid, roomset id, roomsetname, insert flag)
                                    SaveBarAndMenuInfoForEachRoom(r.LstBarModelInfo, r.LstMenuInfo, RoomId, 0, "", 0);

                                //Add Room under selected roomset
                                if (LstRmObj.First().RoomSetID > 0)
                                {
                                    if (!saveRoomUnderRoomSet(RoomId, LstRmObj.First().RoomSetID, LstRmObj.First().RoomSet_Name).Comm_ErrorDesc.Contains("-1"))
                                    {
                                        cmrt.Comm_ErrorDesc += "Room attached to roomset successfully";
                                    }
                                }

                                cmrt = new Comretvalues { Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() };
                            }
                            else
                            {
                                return new Comretvalues { Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() };
                            }
                        }
                        else
                        {
                            return new Comretvalues { Comm_ErrorDesc = "-1|Failed" };
                        }

                        strbuild.Clear();
                        cmddb = new();
                        dst1.Clear();
                    }
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + " - InsertBulkRoomInfo", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + " - InsertBulkRoomInfo" };
            }
            return cmrt;
        }

        /// <summary>
        /// SMR - 10/03/2022 - Save Bar and Menu Info for each room 
        /// SMR - 22/03/2022 - Attach the room under roomset selection 
        ///     -            - if InsUpdtFlg - comes as 0 - dont update room set else update        /// 
        /// </summary>
        /// <param name="lstBarModelInfo">[List<RmBarModelInfo>]</param>
        /// <param name="lstMenuInfo">[List<RmMenuInfo>]</param>
        /// <param name="roomId">int</param>
        /// <param name="roomSetID">int</param>
        /// <param name="InsUpdtFlg">int</param>
        /// <param name="roomId">int</param>
        public Comretvalues SaveBarAndMenuInfoForEachRoom(List<RmBarModelInfo>? lstBarModelInfo, List<RmMenuInfo>? lstMenuInfo, int roomId, int roomSetID, string roomSetName, int InsUpdtFlg)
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
            int intUpdtSts = 0;
            int intCount = 0;
            try
            {
                if (lstBarModelInfo.Count == lstMenuInfo.Count)
                {
                    dictionputassvar.Add("int_RmBarID", (int)DataTypeId.Int);
                    dictionputassvar.Add("int_RmBar_RoomID", (int)DataTypeId.Int);
                    dictionputassvar.Add("int_RmBar_BarModelID", (int)DataTypeId.Int);
                    dictionputassvar.Add("var_RmBar_BarID", (int)DataTypeId.VarChar);
                    dictionputassvar.Add("var_RmBar_BarIP", (int)DataTypeId.VarChar);
                    dictionputassvar.Add("ty_RmBar_Sts", (int)DataTypeId.TinyInt);
                    dictionputassvar.Add("ty_RmBar_LockSts", (int)DataTypeId.TinyInt);
                    dictionputassvar.Add("int_RmMenuID", (int)DataTypeId.Int);
                    dictionputassvar.Add("int_RmMenu_MenuId", (int)DataTypeId.Int);
                    dictionputassvar.Add("int_RmBar_DeviceID", (int)DataTypeId.Int);

                    List<string> strlistholder = new List<string>();

                    arrstrbuld = new string[lstBarModelInfo.Count];
                    arrspname = new string[lstBarModelInfo.Count];
                    arrtcmddb = new MySqlCommand[lstBarModelInfo.Count];

                    foreach (RmBarModelInfo b in lstBarModelInfo)
                    {
                        strbuild.Append("1" + helper_repository.colsep + b.RmBarId + helper_repository.colsep);
                        strbuild.Append("2" + helper_repository.colsep + roomId + helper_repository.colsep);
                        strbuild.Append("3" + helper_repository.colsep + b.BarModelID + helper_repository.colsep);
                        strbuild.Append("4" + helper_repository.colsep + b.RmBar_BarID + helper_repository.colsep);
                        strbuild.Append("5" + helper_repository.colsep + b.RmBarIp + helper_repository.colsep);
                        strbuild.Append("6" + helper_repository.colsep + b.RmBarSts + helper_repository.colsep);
                        strbuild.Append("7" + helper_repository.colsep + b.RmBarLockSts + helper_repository.colsep);
                        strbuild.Append("8" + helper_repository.colsep + lstMenuInfo[intCount].RmMenuId + helper_repository.colsep);
                        strbuild.Append("9" + helper_repository.colsep + lstMenuInfo[intCount].RmMenu_MenuId + helper_repository.colsep);
                        strbuild.Append("10" + helper_repository.colsep + b.DeviceID);

                        cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                        arrstrbuld[intCount] = strbuild.ToString();
                        arrtcmddb[intCount] = cmddb;
                        arrspname[intCount] = "S5NTP.RmBarMenuInfo_Save";

                        strbuild = new StringBuilder();
                        cmddb = new MySqlCommand();

                        intCount++;
                    }

                    dst1 = db1.DBTransact(arrspname, arrstrbuld, arrtcmddb, S5NTPDBMngt.IsnLevel.ReadCommited);

                    if (dst1.Tables.Count > 0)
                    {
                        if (Convert.ToInt32(dst1.Tables[0].Rows[0][0]) > 0)
                            cmrt.Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString();
                        else
                            cmrt.Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString();
                    }
                    else
                        cmrt.Comm_ErrorDesc = "-1|Save Failed";

                    if (InsUpdtFlg > 0 && roomSetID > 0)
                    {
                        if (!saveRoomUnderRoomSet(roomId, roomSetID, roomSetName).Comm_ErrorDesc.Contains("-1"))
                        {
                            cmrt.Comm_ErrorDesc += "Room attached to roomset successfully";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + " - SaveBarAndMenuInfoForEachRoom", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + " - SaveBarAndMenuInfoForEachRoom" };
            }
            return cmrt;
        }

        /// <summary>
        /// GP - 04/24/2023 - New method SaveRoomRefillInfo - Save Refill info for each room
        /// </summary>
        /// <param name="RmObj"></param>
        /// <returns></returns>
        private Comretvalues SaveRoomRefillInfo_new(Room_new RmObj)
        {
            Comretvalues cmrt = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            MySqlCommand cmddb = new();
            try
            {
                dictionputassvar.Add("int_RoomId", (int)DataTypeId.Int);
                dictionputassvar.Add("int_RmRflr_UserID", (int)DataTypeId.Int);
                dictionputassvar.Add("dt_RmRflr_RefillTm", (int)DataTypeId.DateTime);
                dictionputassvar.Add("ty_RmRflr_Sts", (int)DataTypeId.TinyInt);


                strbuild.Append("1" + helper_repository.colsep + RmObj.RoomId + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + RmObj.LstBarInfo[0].Bar_refilledBy + helper_repository.colsep);
                strbuild.Append("3" + helper_repository.colsep + RmObj.LstBarInfo[0].Bar_lastRefilled + helper_repository.colsep);
                strbuild.Append("4" + helper_repository.colsep + RmObj.LstBarInfo[0].Bar_refillStatus);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.RmRefillInfo_Save_new", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);

                if (dst1.Tables[0].Rows.Count > 0)
                {
                    cmrt = new Comretvalues { Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() };
                }
                else
                {
                    cmrt = new Comretvalues { Comm_ErrorDesc = "-1|Save Failed" };
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- SaveRoomRefillInfo", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- SaveRoomRefillInfo" };
            }
            return cmrt;
        }

        /// <summary>
        /// SMR - 03/04/2022 - Get individual room details - Room, PMS, Bar, Menu, Refill
        /// </summary>
        /// <param name="RmObj">Room</param>
        /// <returns>
        /// Room - Detailed Room info with PMS, Refill, Bar, Menu
        /// </returns>
        public Room GetIndividualRoomDtls(Room RmObj)
        {
            Room room = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            MySqlCommand cmddb = new();
            try
            {
                dictionputassvar.Add("int_RoomId", (int)DataTypeId.Int);

                strbuild.Append("1" + helper_repository.colsep + RmObj.RoomId);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.GetRoomById", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        room = GetRoomDetailedInfo(dst1);
                    }
                    else
                    {
                        room = new Room { ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() };
                    }
                }
                else
                {
                    room = new Room { ErrorDesc = "-1|Failed" };
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GetIndividualRoomDtls", this.GetType().Name);
                room = new Room { ErrorDesc = helper_repository.strinternalerror + "- GetIndividualRoomDtls" };
            }
            return room;
        }
        /// <summary>
        /// Get Filtered Room List
        /// </summary>
        /// <param name="dt"> DataTable </param>
        /// <returns>
        /// List<RoomComModel>
        /// </returns>
        private List<RoomComModel> GetAllFilteredRoomInfo(DataTable dt)
        {
            List<RoomComModel> listRms = new();

            listRms = GetAllRoomInfo(dt);

            //listRms = (from rw in dt.AsEnumerable()
            //           select new RoomComModel
            //           {
            //               RoomId = helper_repository.CheckForDBNull(rw["RoomID"]) ? Convert.ToInt32(rw["RoomID"]) : 0,
            //               RoomNumber = helper_repository.CheckForDBNull(rw["Room_Number"]) ? Convert.ToString(rw["Room_Number"]) : "",
            //               RC_MenuId = helper_repository.CheckForDBNull(rw["RmMenu_MenuId"]) ? Convert.ToInt32(rw["RmMenu_MenuId"]) : 0,
            //               RC_MenuNm = helper_repository.CheckForDBNull(rw["BarMenu_Name"]) ? Convert.ToString(rw["BarMenu_Name"]) : "",
            //               RC_RmBarMOdelId = helper_repository.CheckForDBNull(rw["RmBar_BarModelID"]) ? Convert.ToInt32(rw["RmBar_BarModelID"]) : 0,
            //               RC_RmBarId = helper_repository.CheckForDBNull(rw["RmBar_BarID"]) ? Convert.ToString(rw["RmBar_BarID"]) : "",
            //               RoomBarModelNm = helper_repository.CheckForDBNull(rw["BarModel_Name"]) ? Convert.ToString(rw["BarModel_Name"]) : "",
            //               RmBarID = helper_repository.CheckForDBNull(rw["RmBarID"]) ? Convert.ToInt32(rw["RmBarID"]) : 0,
            //               RmMenuID = helper_repository.CheckForDBNull(rw["BarMenuId"]) ? Convert.ToInt32(rw["BarMenuId"]) : 0,
            //               ErrorDesc = "0|Success"
            //           }).ToList();
            return listRms;
        }

       

        

        /// <summary>
        /// Get Menu info for individual Rooms 
        /// KRTK - 13/01/2023 - Added Barid, Bar_barId properties
        /// </summary>
        /// <param name="dt">DataTable</param>
        /// <returns>
        /// [List<RmMenuInfo>] - menu list
        /// </returns>
        public List<RmMenuInfo> getRoomMenuInfo(DataTable dt)
        {
            List<RmMenuInfo> r = new();
            if (dt.Rows.Count > 0)
            {
                if (dt.Rows[0][0].ToString() == "0")
                {
                    r = (from rw in dt.AsEnumerable()
                         select new RmMenuInfo
                         {
                             RmMenuId = helper_repository.CheckForDBNull(rw["RmMenuID"]) ? Convert.ToInt32(rw["RmMenuID"]) : 0,
                             RmMenu_MenuId = helper_repository.CheckForDBNull(rw["RmMenu_MenuId"]) ? Convert.ToInt32(rw["RmMenu_MenuId"]) : 0,
                             RoomId = helper_repository.CheckForDBNull(rw["RmMenu_RoomID"]) ? Convert.ToInt32(rw["RmMenu_RoomID"]) : 0,
                             RmMenuSts = helper_repository.CheckForDBNull(rw["RmMenu_Sts"]) ? Convert.ToInt32(rw["RmMenu_Sts"]) : 0,
                             RmPrfmMenuChng = helper_repository.CheckForDBNull(rw["RmMenu_PrfmMenuChng"]) ? Convert.ToByte(rw["RmMenu_PrfmMenuChng"]) : (byte)0,
                             Barid = helper_repository.CheckForDBNull(rw["RmMenu_Bar_Barid"]) ? Convert.ToInt32(rw["RmMenu_Bar_Barid"]) : 0,
                             Bar_barId = helper_repository.CheckForDBNull(rw["RmMenu_BarID"]) ? Convert.ToString(rw["RmMenu_BarID"]) : "",
                             RmMenuNm = helper_repository.CheckForDBNull(rw["barmenuname"]) ? Convert.ToString(rw["barmenuname"]) : "",
                         }).ToList();
                }
            }
            return r;
        }


        /// <summary>
        /// Get Bar info for individual rooms
        /// KRTK - 13/01/2023 - Added Barid property
        /// SMR - 17/01/2023 - Added RmBarSts_Str -- captures the bar status in string format
        /// </summary>
        /// <param name="dt"></param>
        /// <returns>
        /// [List<RmBarModelInfo>] - Bar list
        /// </returns>
        public List<RmBarModelInfo> getRoomBarInfo(DataTable dt)
        {
            List<RmBarModelInfo> r = new();
            if (dt.Rows.Count > 0)
            {
                if (dt.Rows[0][0].ToString() == "0")
                {
                    r = (from rw in dt.AsEnumerable()
                         select new RmBarModelInfo
                         {
                             RmBarId = helper_repository.CheckForDBNull(rw["RmBarID"]) ? Convert.ToInt32(rw["RmBarID"]) : 0,
                             RoomId = helper_repository.CheckForDBNull(rw["RmBar_RoomID"]) ? Convert.ToInt32(rw["RmBar_RoomID"]) : 0,
                             BarModelID = helper_repository.CheckForDBNull(rw["RmBar_BarModelID"]) ? Convert.ToInt32(rw["RmBar_BarModelID"]) : 0,
                             Barid = helper_repository.CheckForDBNull(rw["RmBar_Bar_Barid"]) ? Convert.ToInt32(rw["RmBar_Bar_Barid"]) : 0,
                             RmBar_BarID = helper_repository.CheckForDBNull(rw["RmBar_BarID"]) ? Convert.ToString(rw["RmBar_BarID"]) : "",
                             RmBarIp = helper_repository.CheckForDBNull(rw["RmBar_BarIP"]) ? (Convert.ToString(rw["RmBar_BarIP"]).Contains("ffff") ? Convert.ToString(rw["RmBar_BarIP"]).Split(":")[3] : Convert.ToString(rw["RmBar_BarIP"])) : "",
                             RmBarSts = helper_repository.CheckForDBNull(rw["RmBar_Sts"]) ? Convert.ToByte(rw["RmBar_Sts"]) : 0,
                             RmBarSts_Str = helper_repository.CheckForDBNull(rw["RmBar_Sts"]) ? ((Convert.ToInt32(rw["RmBar_Sts"]) > 0)
                                  ?
                                   Enum.GetName(typeof(Stage), (Convert.ToInt32(rw["RmBar_Sts"])))
                                 :
                                   "")
                                 :
                                   "",
                             RmBarLockSts = helper_repository.CheckForDBNull(rw["RmBar_LockSts"]) ? Convert.ToByte(rw["RmBar_LockSts"]) : 0,
                             RmBarLockSts_Str = helper_repository.CheckForDBNull(rw["RmBar_LockSts"]) ? ((Convert.ToInt32(rw["RmBar_LockSts"]) > 0)
                                  ?
                                   Enum.GetName(typeof(BarLockSts), (Convert.ToInt32(rw["RmBar_LockSts"])))
                                 :
                                   "")
                                 :
                                   "",
                             DeviceID = helper_repository.CheckForDBNull(rw["RmBar_DeviceID"]) ? Convert.ToByte(rw["RmBar_DeviceID"]) : 0,
                             BarModel_Name = helper_repository.CheckForDBNull(rw["BarModel_Name"]) ? Convert.ToString(rw["BarModel_Name"]) : "",
                             ErrorDesc = "Success"
                         }).ToList();
                }
            }
            return r;
        }


        /// <summary>
        /// SMR - 03/16/2022 - Update Bar info, Menu info and room status of multiple rooms
        /// </summary>
        /// <param name="RmObj">RoomBulkInfo</param>
        /// <returns>
        /// [Comretvalues] - Flag - success(0), fail(-1)
        /// </returns>
        public Comretvalues UpdateBulkRoomInfo(RoomBulkInfo RmObj)
        {
            Comretvalues cmrt = new();
            try
            {
                if (RmObj.RoomUpdtFlg == (int)helper_repository.RoomBulkUpdtFlg.BarModelUpdt)
                {
                    cmrt = UpdateRoomBarModelInfoBulk(RmObj.LstRoomInfo, RmObj.BarModelId_Old, RmObj.BarModelId_New, RmObj.BarMenuId_New);
                }
                else if (RmObj.RoomUpdtFlg == (int)helper_repository.RoomBulkUpdtFlg.BarMenuUpdt)
                {
                    cmrt = UpdateRoomBarMenuInfoBulk(RmObj.LstRoomInfo, RmObj.BarMenuId_Old, RmObj.BarMenuId_New, RmObj.BarMenuId_Old);
                }
                else if (RmObj.RoomUpdtFlg == (int)helper_repository.RoomBulkUpdtFlg.RoomStatus)
                {
                    cmrt = UpdateRoomStatusBulk(RmObj.LstRoomInfo, RmObj.RoomSts);
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- UpdateBulkRoomInfo", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- UpdateBulkRoomInfo" };
            }
            return cmrt;
        }

        /// <summary>
        /// SMR - 04/01/2022 - Update Bar Model info for bulk rooms
        /// </summary>
        /// <param name="LstRm">List<RoomComModel></param>
        /// <param name="OldBrMdl">int</param>
        /// <param name="NewBarModelId">int</param>
        /// <param name="NwBrMenuId">int</param>
        /// <returns>
        /// Comretvalues - update flag (-1 - fail, 0 - pass)
        /// </returns>
        private Comretvalues UpdateRoomBarModelInfoBulk(List<RoomComModel> LstRm, int OldBrMdl, int NewBarModelId, int NwBrMenuId)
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
            List<RoomComModel> rmFltrdList = new();
            try
            {
                if (LstRm.Count > 0)
                {
                    //filter rooms as per old bar model id - only pick which one matches
                    rmFltrdList = getFltrdRmForBrMdlUpdt(LstRm, OldBrMdl, 2);
                    if (rmFltrdList.Count > 0)
                    {
                        List<string> strlistholder = new List<string>();

                        arrstrbuld = new string[rmFltrdList.Count];
                        arrspname = new string[rmFltrdList.Count];
                        arrtcmddb = new MySqlCommand[rmFltrdList.Count];

                        dictionputassvar.Add("int_RoomId", (int)DataTypeId.Int);
                        dictionputassvar.Add("int_BarModelId", (int)DataTypeId.Int);
                        dictionputassvar.Add("int_BarModelId_Old", (int)DataTypeId.Int);
                        dictionputassvar.Add("int_BarMenuId", (int)DataTypeId.Int);
                        dictionputassvar.Add("int_RmBarId", (int)DataTypeId.Int);
                        dictionputassvar.Add("int_RmMenuId", (int)DataTypeId.Int);

                        foreach (RoomComModel rm in rmFltrdList)
                        {
                            //check room id, old bar model id, new bar model id and bar menu id are not 0
                            if (rm.RoomId != 0)
                            {
                                if (OldBrMdl != 0 && NewBarModelId != 0)
                                {
                                    if (NwBrMenuId != 0)
                                    {
                                        strbuild.Append("1" + helper_repository.colsep + rm.RoomId + helper_repository.colsep);
                                        strbuild.Append("2" + helper_repository.colsep + NewBarModelId + helper_repository.colsep);
                                        strbuild.Append("3" + helper_repository.colsep + OldBrMdl + helper_repository.colsep);
                                        strbuild.Append("4" + helper_repository.colsep + NwBrMenuId + helper_repository.colsep);
                                        strbuild.Append("5" + helper_repository.colsep + rm.RmBarID + helper_repository.colsep);
                                        strbuild.Append("6" + helper_repository.colsep + rm.RmMenuID);
                                    }
                                    else
                                    {
                                        cmrt.Comm_ErrorDesc = "-1|Desired bar menu id is not selected";
                                        return cmrt;
                                    }
                                }
                                else
                                {
                                    cmrt.Comm_ErrorDesc = "-1|Bar Model id values have not passed";
                                    return cmrt;
                                }
                            }
                            else
                            {
                                cmrt.Comm_ErrorDesc = "-1|Some Room id values have not passed";
                                return cmrt;
                            }

                            cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                            arrstrbuld[intCount] = strbuild.ToString();
                            arrtcmddb[intCount] = cmddb;
                            arrspname[intCount] = "S5NTP.RoomBarInfoBulk_Updt";

                            strbuild = new StringBuilder();
                            cmddb = new MySqlCommand();

                            intCount++;
                        }

                        dst1 = db1.DBTransact(arrspname, arrstrbuld, arrtcmddb, S5NTPDBMngt.IsnLevel.ReadCommited);

                        if (dst1.Tables.Count > 0)
                        {
                            cmrt.Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString();
                        }
                        else
                            cmrt.Comm_ErrorDesc = "-1|Save Failed";
                    }
                    else
                    {
                        cmrt.Comm_ErrorDesc = "-1|Selected Rooms do not associate with Old Bar Model Id";
                    }
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- UpdateRoomBarModelInfoBulk", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- UpdateRoomBarModelInfoBulk" };
            }
            return cmrt;
        }

        /// <summary>
        /// SMR - 04/01/2022 - Update Bar Menu info for bulk rooms
        /// </summary>
        /// <param name="LstRm">List<RoomComModel></param>
        /// <param name="oldBrMenuId">int</param>
        /// <param name="nwBrMenuId">int</param>
        /// <returns>
        /// Comretvalues - update flag (-1 - fail, 0 - pass)
        /// </returns>
        private Comretvalues UpdateRoomBarMenuInfoBulk(List<RoomComModel> LstRm, int oldBrMenuId, int nwBrMenuId, int pOldBrMdlId)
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
            List<RoomComModel> rmFltrdList = new();
            try
            {
                if (LstRm.Count > 0)
                {
                    //check whether all room has same bar model files or not
                    rmFltrdList = getFltrdRmForBrMdlUpdt(LstRm, 0, 1);
                    if (rmFltrdList.Count > 0)
                    {
                        //SMR - 27/10/2022
                        //Check if all the selected rooms are having same model file and these bars can be updated with the menu which is associated with similar type model file. 
                        if (checkBarModelConnectionType(rmFltrdList, nwBrMenuId))
                        {
                            List<string> strlistholder = new List<string>();

                            arrstrbuld = new string[rmFltrdList.Count];
                            arrspname = new string[rmFltrdList.Count];
                            arrtcmddb = new MySqlCommand[rmFltrdList.Count];

                            dictionputassvar.Add("int_RoomId", (int)DataTypeId.Int);
                            dictionputassvar.Add("int_RmMenuId", (int)DataTypeId.Int);
                            dictionputassvar.Add("int_BarMenuIdOld", (int)DataTypeId.Int);
                            dictionputassvar.Add("int_BarMenuIdNw", (int)DataTypeId.Int);

                            foreach (RoomComModel rm in rmFltrdList)
                            {
                                //check room id, old bar model id, new bar model id and bar menu id are not 0
                                if (rm.RoomId != 0)
                                {
                                    if (oldBrMenuId != 0 && nwBrMenuId != 0)
                                    {
                                        strbuild.Append("1" + helper_repository.colsep + rm.RoomId + helper_repository.colsep);
                                        strbuild.Append("2" + helper_repository.colsep + rm.RmMenuID + helper_repository.colsep);
                                        strbuild.Append("3" + helper_repository.colsep + oldBrMenuId + helper_repository.colsep);
                                        strbuild.Append("4" + helper_repository.colsep + nwBrMenuId);
                                    }
                                    else
                                    {
                                        cmrt.Comm_ErrorDesc = "-1|Bar Model id values have not passed";
                                        return cmrt;
                                    }
                                }
                                else
                                {
                                    cmrt.Comm_ErrorDesc = "-1|Some Room id values have not passed";
                                    return cmrt;
                                }

                                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                                arrstrbuld[intCount] = strbuild.ToString();
                                arrtcmddb[intCount] = cmddb;
                                arrspname[intCount] = "S5NTP.RoomMenuInfoBulk_Updt";

                                strbuild = new StringBuilder();
                                cmddb = new MySqlCommand();

                                intCount++;
                            }

                            dst1 = db1.DBTransact(arrspname, arrstrbuld, arrtcmddb, S5NTPDBMngt.IsnLevel.ReadCommited);

                            if (dst1.Tables.Count > 0)
                            {
                                cmrt.Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString();
                            }
                            else
                                cmrt.Comm_ErrorDesc = "-1|Save Failed";
                        }
                        else
                        {
                            cmrt.Comm_ErrorDesc = "-1|Bar Model type for selected room is not matching";
                        }
                    }
                    else
                    {
                        cmrt.Comm_ErrorDesc = "-1|Selected Rooms are assigned to different bar model files";
                    }
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- UpdateRoomBarMenuInfoBulk", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- UpdateRoomBarMenuInfoBulk" };
            }
            return cmrt;
        }

        /// <summary>
        /// SMR - 27/10/2022 - Suppose if all the selected rooms are having same model file and these bars can be updated with the menu which is associated with similar type model file. (Mean to say IR shelf of trays would be same but connection type would be different for the model file)" 
        /// </summary>
        /// <param name="pLstRm">List<RoomComModel></param>
        /// <returns>sameTypeFlg - flag for same bar model or different </returns>
        private bool checkBarModelConnectionType(List<RoomComModel> pLstRm, int NewMenuID)
        {
            bool sameTypeFlg = false;
            BarModelStruc stndBrMdlStrc = new();
            BarModelOps barMdlOps = new(_appDflts);
            MenuOps mnuOps = new(_appDflts);
            BarModelOps brMdlOps = new(_appDflts);
            List<BarModel> lstBarMdl = new();
            int i = 0;
            try
            {
                //get bar menu details for new menu id
                List<BarMenu> menuLst = mnuOps.GetBarMenuDetails(new BarMenu { BarMenuId = NewMenuID });
                //get the bar model struct for associated bar menu - this will be standard bar model struct
                stndBrMdlStrc = barMdlOps.GetBarmodel(new BarModel { BarModelID = menuLst.First().BarModelID }).First().BarModel_Model; // no Need of using this

                foreach (RoomComModel rm in pLstRm)
                {
                    rm.BarModelStruc = barMdlOps.GetBarmodel(new BarModel { BarModelID = rm.RC_RmBarMOdelId }).First().BarModel_Model;
                    //if (i == 0) 
                    //    stndBrMdlStrc = rm.BarModelStruc;

                    //i++;
                }
                //sameTypeFlg = pLstRm.Skip(1).All(s => s.BarModelStruc == stndBrMdlStrc);

                //Logical config count
                int logCnfgCnt = stndBrMdlStrc.LstDesclogconfg.Count;

                //similar phy bar config list
                lstBarMdl = brMdlOps.GetBrmdlsmlrstruc(new BarModel { BarModelID = menuLst.First().BarModelID });

                if (lstBarMdl.Count > 0)
                {
                    foreach (BarModel barModel in lstBarMdl)
                    {
                        //get bar model structure for each bar model id
                        barModel.BarModel_Model = brMdlOps.GetBarmodel(new BarModel { BarModelID = barModel.BarModelID }).First().BarModel_Model;

                        if (barModel.BarModel_Model != null)
                        {
                            //loop in logical count of similar bar structures and only check more the 7 logical count
                            foreach (DescriptnLogConfg dslgcnfg in stndBrMdlStrc.LstDesclogconfg)
                            {
                                if (Convert.ToInt32(dslgcnfg.DesLgCnfg_NameVal) > 7)
                                {
                                    //check all the logical description matches in all similar barmodels
                                    int resCount = barModel.BarModel_Model.LstDesclogconfg.Where(w => w.DesLgCnfg_NameVal == dslgcnfg.DesLgCnfg_NameVal).Single().LstDesclogconfgdtls.Where(w => w.Descnfg_Desc == dslgcnfg.LstDesclogconfgdtls.First().Descnfg_Desc).ToList().Count;
                                    if (resCount == 0)
                                        return sameTypeFlg = false;
                                    else
                                        return sameTypeFlg = true;
                                }
                            }
                        }
                        else
                            return sameTypeFlg = true;
                    }
                }
                else
                {
                    sameTypeFlg = false;
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- checkBarModelConnectionType", this.GetType().Name);
                sameTypeFlg = false;
            }
            return sameTypeFlg;
        }


        public Room GetBarInfoForRoom(int RoomId)
        {
            Room rmObj = new();
            List<RmBarModelInfo> lstbarObj = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            MySqlCommand cmddb = new();
            try
            {
                dictionputassvar.Add("int_RoomId", (int)DataTypeId.Int);

                strbuild.Append("1" + helper_repository.colsep + RoomId);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.GetBarInfoForEachRoom", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        rmObj.LstBarModelInfo = new();
                        lstbarObj = getRoomBarInfo(dst1.Tables[0]);
                        rmObj.LstBarModelInfo = lstbarObj;

                        if (dst1.Tables[1].Rows[0][0].ToString() == "0")
                        {
                            rmObj.PmsInfo = new();
                            rmObj.PmsInfo.RoomId = helper_repository.CheckForDBNull(dst1.Tables[1].Rows[0]["RoomID"]) ? Convert.ToInt32(dst1.Tables[1].Rows[0]["RoomID"]) : 0;
                            rmObj.PmsInfo.RmPms_Sts = helper_repository.CheckForDBNull(dst1.Tables[1].Rows[0]["PMSSts"]) ? Convert.ToByte(dst1.Tables[1].Rows[0]["PMSSts"]) : (byte)19;
                            rmObj.PmsInfo.RmPms_PmsId = (helper_repository.CheckForDBNull(dst1.Tables[1].Rows[0]["RmPms_PmsId"]) ? Convert.ToInt32(dst1.Tables[1].Rows[0]["RmPms_PmsId"]) : 0);
                            rmObj.PmsInfo.RmPms_GuestNm = (helper_repository.CheckForDBNull(dst1.Tables[1].Rows[0]["RmPms_GuestNm"]) ? Convert.ToString(dst1.Tables[1].Rows[0]["RmPms_GuestNm"]) : "");
                            rmObj.PmsInfo.RmPms_NoOfGuest = (helper_repository.CheckForDBNull(dst1.Tables[1].Rows[0]["RmPms_NoOfGuest"]) ? Convert.ToInt32(dst1.Tables[1].Rows[0]["RmPms_NoOfGuest"]) : 0);
                            rmObj.PmsInfo.RmPms_AccNo = (helper_repository.CheckForDBNull(dst1.Tables[1].Rows[0]["RmPms_AccNo"]) ? Convert.ToString(dst1.Tables[1].Rows[0]["RmPms_AccNo"]) : "");
                            rmObj.PmsInfo.RmPms_CheckIn = (helper_repository.CheckForDBNull(dst1.Tables[1].Rows[0]["RmPms_CheckIn"]) ? Convert.ToDateTime(dst1.Tables[1].Rows[0]["RmPms_CheckIn"]) : helper_repository.datetimedefault());
                            rmObj.PmsInfo.RmPms_CheckOut = (helper_repository.CheckForDBNull(dst1.Tables[1].Rows[0]["RmPms_CheckOut"]) ? Convert.ToDateTime(dst1.Tables[1].Rows[0]["RmPms_CheckOut"]) : helper_repository.datetimedefault());
                        }
                    }
                    else
                    {
                        rmObj.LstBarModelInfo = new List<RmBarModelInfo> { new RmBarModelInfo { ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() } };
                    }
                }
                else
                {
                    //lstbarObj.Add(new RmBarModelInfo { ErrorDesc = "-1|Failed" });
                    rmObj.LstBarModelInfo = new List<RmBarModelInfo> { new RmBarModelInfo { ErrorDesc = "-1|Failed" } };
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GetBarInfoForRoom", this.GetType().Name);
                lstbarObj.Add(new RmBarModelInfo { ErrorDesc = helper_repository.strinternalerror + "- GetBarInfoForRoom" });
                rmObj.LstBarModelInfo = new List<RmBarModelInfo> { new RmBarModelInfo { ErrorDesc = helper_repository.strinternalerror + "- GetBarInfoForRoom" } };
            }
            return rmObj;
        }

        /// <summary>
        /// RD - 04/08/2022 - Update RmBarMenuInfo for a room         
        /// </summary>
        /// <param name="RmBarModelInfo">
        public Comretvalues UpdateRoomBarInfo(RmBarModelInfo objBarModelInfo, byte RlsCmdFlg)
        {
            Comretvalues cmrt = new();
            DataSet dst1 = new();
            Dictionary<string, int> dictionputassvar = new();
            S5NTPDBMngt db1 = new(_appDflts);
            MySqlCommand cmddb = new();
            StringBuilder strbuild = new();
            try
            {

                dictionputassvar.Add("var_RmBar_BarID", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_RmBar_BarIP", (int)DataTypeId.VarChar);
                dictionputassvar.Add("ty_RmBar_Sts", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("ty_BarLck_Sts", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("ty_RlsCmd_Flg", (int)DataTypeId.TinyInt);


                strbuild.Append("1" + helper_repository.colsep + objBarModelInfo.RmBar_BarID + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + objBarModelInfo.RmBarIp + helper_repository.colsep);
                strbuild.Append("3" + helper_repository.colsep + objBarModelInfo.RmBarSts + helper_repository.colsep);
                strbuild.Append("4" + helper_repository.colsep + objBarModelInfo.RmBarLockSts + helper_repository.colsep);
                strbuild.Append("5" + helper_repository.colsep + RlsCmdFlg);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.RmBarMenuInfo_StatusUpdt", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);

                if (dst1.Tables.Count > 0)
                {
                    cmrt.Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString();
                }
                else
                    cmrt.Comm_ErrorDesc = "-1|Save Failed";
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + " - SaveBarAndMenuInfoForEachRoom", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + " - SaveBarAndMenuInfoForEachRoom" };
            }
            return cmrt;
        }

        /// <summary>
        /// KRTK - 05/01/2023 - Gets all data from roomreflrinfo or a particular record using primary key
        /// </summary>
        /// <param name="rri">RoomRflrInfo</param>
        /// <returns>
        /// [List<RoomRflrInfo>] - List of records or a particular record from roomreflrinfo table
        /// </returns>
        public List<RoomRflrInfo> GetRoomRflrInfo(RoomRflrInfo rri)
        {
            List<RoomRflrInfo> LstRri = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            try
            {
                dictionputassvar.Add("int_RmRflrId", (int)DataTypeId.Int);

                strbuild.Append("1" + helper_repository.colsep + rri.RmRflrId);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.GetRoomRflrInfo", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        LstRri = getRoomRflrInfoDt(dst1);
                    }
                    else
                    {
                        LstRri = new List<RoomRflrInfo> { new RoomRflrInfo { ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() } };
                    }
                }
                else
                {
                    LstRri = new List<RoomRflrInfo> { new RoomRflrInfo { ErrorDesc = "-1|Failed" } };
                }
            }
            catch (Exception execp)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(execp, "Internal Server Error - GetRoomRflrInfo", this.GetType().Name);
                LstRri = new List<RoomRflrInfo> { new RoomRflrInfo { ErrorDesc = "-1 | Internal Server Error - GetRoomRflrInfo" } };
            }

            return LstRri;
        }

        private List<RoomRflrInfo> getRoomRflrInfoDt(DataSet dst1)
        {
            List<RoomRflrInfo> LstRri = new();
            DataTable dt = dst1.Tables[0].AsEnumerable().CopyToDataTable();
            LstRri = (from r in dt.AsEnumerable()
                      select new RoomRflrInfo
                      {
                          RmRflrId = helper_repository.CheckForDBNull(r["RmRflrId"]) ? Convert.ToInt32(r["RmRflrId"]) : 0,

                          RoomId = helper_repository.CheckForDBNull(r["RmRflr_RoomID"]) ? Convert.ToInt32(r["RmRflr_RoomID"]) : 0,

                          RmRflr_UserId = helper_repository.CheckForDBNull(r["RmRflr_UserID"]) ? Convert.ToInt32(r["RmRflr_UserID"]) : 0,

                          RmEflrNm = helper_repository.CheckForDBNull(r["refillername"]) ? Convert.ToString(r["refillername"]) : "",

                          RmRflDateTm = helper_repository.CheckForDBNull(r["RmRflr_RefillTm"]) ? Convert.ToDateTime(r["RmRflr_RefillTm"]) : helper_repository.datetimedefault(),

                          RmRfilSts = helper_repository.CheckForDBNull(r["RmRfilSts"]) ? Convert.ToInt32(r["RmRfilSts"]) : 0,

                          RmRflr_SaleId = helper_repository.CheckForDBNull(r["RmRflr_SaleId"]) ? Convert.ToInt32(r["RmRflr_SaleId"]) : 0,

                          RmRflr_BarId = helper_repository.CheckForDBNull(r["RmRflr_BarId"]) ? Convert.ToInt32(r["RmRflr_BarId"]) : 0,

                          RmRflr_RoomNum = helper_repository.CheckForDBNull(r["RmRflr_RoomNum"]) ? Convert.ToString(r["RmRflr_RoomNum"]) : "",

                          RmRflr_RefillCount = helper_repository.CheckForDBNull(r["RmRflr_RefillCount"]) ? Convert.ToInt32(r["RmRflr_RefillCount"]) : 0,

                          RmRflr_Reason = helper_repository.CheckForDBNull(r["RmRflr_Reason"]) ? Convert.ToByte(r["RmRflr_Reason"]) : (byte)0,

                          RmRflr_IsConfrmd = helper_repository.CheckForDBNull(r["RmRflr_IsConfrmd"]) ? Convert.ToByte(r["RmRflr_IsConfrmd"]) : (byte)0,

                          ErrorDesc = "0|Success"

                      }).ToList();
            return LstRri;
        }

        /// <summary>
        /// KRTK - 05/01/2022 - Inserts/updates a record in roomreflrinfo table using primary key. 0 for insertion, ID for updation
        /// </summary>
        /// <param name="rri">RoomRflrInfo</param>
        /// <returns>
        /// [Comretvalue] - Returns ID in error desc for insertion, 0 for updation, -1 for no matching record to update
        /// </returns>
        public Comretvalues SvRoomRflrInfo(RoomRflrInfo rri)
        {
            Comretvalues cmrt = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);

            try
            {

                dictionputassvar.Add("int_RmRflrId", (int)DataTypeId.Int);
                dictionputassvar.Add("int_RmRflr_RoomID", (int)DataTypeId.Int);
                dictionputassvar.Add("int_RmRflr_UserID", (int)DataTypeId.Int);
                dictionputassvar.Add("dt_RmRflr_RefillTm", (int)DataTypeId.DateTime);
                dictionputassvar.Add("ty_RmRflr_Sts", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("int_RmRflr_SaleId", (int)DataTypeId.Int);
                dictionputassvar.Add("int_RmRflr_BarId", (int)DataTypeId.Int);
                dictionputassvar.Add("var_RmRflr_RoomNum", (int)DataTypeId.VarChar);
                dictionputassvar.Add("int_RmRflr_RefillCount", (int)DataTypeId.Int);
                dictionputassvar.Add("ty_RmRflr_Reason", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("ty_RmRflr_IsConfrmd", (int)DataTypeId.TinyInt);

                strbuild.Append("1" + helper_repository.colsep + rri.RmRflrId + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + rri.RoomId + helper_repository.colsep);
                strbuild.Append("3" + helper_repository.colsep + rri.RmRflr_UserId + helper_repository.colsep);
                strbuild.Append("4" + helper_repository.colsep + rri.RmRflDateTm + helper_repository.colsep);
                strbuild.Append("5" + helper_repository.colsep + rri.RmRfilSts + helper_repository.colsep);
                strbuild.Append("6" + helper_repository.colsep + rri.RmRflr_SaleId + helper_repository.colsep);
                strbuild.Append("7" + helper_repository.colsep + rri.RmRflr_BarId + helper_repository.colsep);
                strbuild.Append("8" + helper_repository.colsep + rri.RmRflr_RoomNum + helper_repository.colsep);
                strbuild.Append("9" + helper_repository.colsep + rri.RmRflr_RefillCount + helper_repository.colsep);
                strbuild.Append("10" + helper_repository.colsep + rri.RmRflr_Reason + helper_repository.colsep);
                strbuild.Append("11" + helper_repository.colsep + rri.RmRflr_IsConfrmd);


                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.RoomRflrInfo_Save", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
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
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "-  SvRoomRflrInfo", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "-  SvRoomRflrInfo" };
            }
            return cmrt;
        }
                /// <summary>
        /// SMR -- 03/04/2022 - save PMS info for each room
        /// </summary>
        /// <param name="RmObj">Room</param>
        /// <returns>
        /// Comretvalues -- Flag -- success (id), fail (-1)
        /// </returns>
        public Comretvalues SaveRoomPmsInfo(Room RmObj)
        {
            Comretvalues cmrt = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            MySqlCommand cmddb = new();
            try
            {
                dictionputassvar.Add("int_RoomId", (int)DataTypeId.Int);
                dictionputassvar.Add("int_RmPmsId", (int)DataTypeId.Int);
                dictionputassvar.Add("int_RmPms_PmsId", (int)DataTypeId.Int);
                dictionputassvar.Add("var_RmPms_GuestNm", (int)DataTypeId.VarChar);
                dictionputassvar.Add("int_RmPms_NoOfGuest", (int)DataTypeId.Int);
                dictionputassvar.Add("var_RmPms_AccNo", (int)DataTypeId.VarChar);
                dictionputassvar.Add("dt_RmPms_CheckIn", (int)DataTypeId.DateTime);
                dictionputassvar.Add("dt_RmPms_CheckOut", (int)DataTypeId.DateTime);
                dictionputassvar.Add("ty_RmPms_Sts", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("var_roomnumber", (int)DataTypeId.VarChar);
                dictionputassvar.Add("ty_RmPms_guestprf", (int)DataTypeId.TinyInt);

                strbuild.Append("1" + helper_repository.colsep + RmObj.RoomId + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + RmObj.PmsInfo.RmPmsId + helper_repository.colsep);
                strbuild.Append("3" + helper_repository.colsep + RmObj.PmsInfo.RmPms_PmsId + helper_repository.colsep);
                strbuild.Append("4" + helper_repository.colsep + RmObj.PmsInfo.RmPms_GuestNm + helper_repository.colsep);
                strbuild.Append("5" + helper_repository.colsep + RmObj.PmsInfo.RmPms_NoOfGuest + helper_repository.colsep);
                strbuild.Append("6" + helper_repository.colsep + RmObj.PmsInfo.RmPms_AccNo + helper_repository.colsep);
                strbuild.Append("7" + helper_repository.colsep + RmObj.PmsInfo.RmPms_CheckIn + helper_repository.colsep);
                strbuild.Append("8" + helper_repository.colsep + RmObj.PmsInfo.RmPms_CheckOut + helper_repository.colsep);
                strbuild.Append("9" + helper_repository.colsep + RmObj.PmsInfo.RmPms_Sts + helper_repository.colsep);
                strbuild.Append("10" + helper_repository.colsep + RmObj.RoomNumber + helper_repository.colsep);
                strbuild.Append("11" + helper_repository.colsep + RmObj.PmsInfo.RmPms_GuestProf);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.RmPmsInfo_Save", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);

                if (dst1.Tables[0].Rows.Count > 0)
                {
                    cmrt = new Comretvalues { Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() + "|" + dst1.Tables[0].Rows[0][2].ToString() };
                }
                else
                {
                    cmrt = new Comretvalues { Comm_ErrorDesc = "-1|Save Failed" };
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- SaveRoomPmsInfo", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- SaveRoomPmsInfo" };
            }
            return cmrt;
        }

        /// <summary>
        /// SMR - 03/04/2022 - Save Refill info for each room
        /// </summary>
        /// <param name="RmObj">Room</param>
        /// <returns>
        /// Comretvalues -- Flag -- success (0), fail (-1)
        /// </returns>
        private Comretvalues SaveRoomRefillInfo(Room RmObj)
        {
            Comretvalues cmrt = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            MySqlCommand cmddb = new();
            try
            {
                dictionputassvar.Add("int_RoomId", (int)DataTypeId.Int);
                dictionputassvar.Add("int_RmRflr_UserID", (int)DataTypeId.Int);
                dictionputassvar.Add("dt_RmRflr_RefillTm", (int)DataTypeId.DateTime);
                dictionputassvar.Add("ty_RmRflr_Sts", (int)DataTypeId.TinyInt);


                strbuild.Append("1" + helper_repository.colsep + RmObj.RoomId + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + RmObj.RflrInfo.RmRflr_UserId + helper_repository.colsep);
                strbuild.Append("3" + helper_repository.colsep + RmObj.RflrInfo.RmRflDateTm + helper_repository.colsep);
                strbuild.Append("4" + helper_repository.colsep + RmObj.RflrInfo.RmRfilSts);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.RmRefillInfo_Save", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);

                if (dst1.Tables[0].Rows.Count > 0)
                {
                    cmrt = new Comretvalues { Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() };
                }
                else
                {
                    cmrt = new Comretvalues { Comm_ErrorDesc = "-1|Save Failed" };
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- SaveRoomRefillInfo", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- SaveRoomRefillInfo" };
            }
            return cmrt;
        }

        
        /// <summary>
        /// SMR - 03/04/2022 - Save PMs and Refill info for each room
        /// </summary>
        /// <param name="RmObj">Room</param>
        /// <returns>
        /// Comretvalues - Flag -- success (0), fail (-1)
        /// </returns>
        public Comretvalues EditIndividualRoomInfo(Room RmObj)
        {
            Comretvalues cmrt = new();
            try
            {
                if (RmObj.RoomId > 0)
                {
                    if (RmObj.PmsInfo != null)
                    {
                        cmrt = SaveRoomPmsInfo(RmObj);
                    }
                    if (RmObj.RflrInfo != null)
                    {
                        cmrt = SaveRoomRefillInfo(RmObj);
                    }
                }
                else
                {
                    cmrt = new Comretvalues { Comm_ErrorDesc = "-1|No Room Selected" };
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- EditIndividualRoomInfo", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- EditIndividualRoomInfo" };
            }
            return cmrt;
        }

                /// <summary>
        /// SMR - 28/10/2022 - Add bar/menu to multiple rooms at a time
        /// </summary>
        /// <param name="pRmObj"></param>
        /// <returns></returns>
        public Comretvalues SaveBarAndMenuInfoForBulkRm(List<RoomComModel> pRmObj)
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
                dictionputassvar.Add("int_RmBarID", (int)DataTypeId.Int);
                dictionputassvar.Add("int_RmBar_RoomID", (int)DataTypeId.Int);
                dictionputassvar.Add("int_RmBar_BarModelID", (int)DataTypeId.Int);
                dictionputassvar.Add("var_RmBar_BarID", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_RmBar_BarIP", (int)DataTypeId.VarChar);
                dictionputassvar.Add("ty_RmBar_Sts", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("ty_RmBar_LockSts", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("int_RmMenuID", (int)DataTypeId.Int);
                dictionputassvar.Add("int_RmMenu_MenuId", (int)DataTypeId.Int);
                dictionputassvar.Add("int_RmBar_DeviceID", (int)DataTypeId.Int);

                List<string> strlistholder = new List<string>();

                arrstrbuld = new string[pRmObj.Count];
                arrspname = new string[pRmObj.Count];
                arrtcmddb = new MySqlCommand[pRmObj.Count];

                foreach (RoomComModel rmCmmdl in pRmObj)
                {
                    strbuild.Append("1" + helper_repository.colsep + rmCmmdl.RmBarID + helper_repository.colsep);
                    strbuild.Append("2" + helper_repository.colsep + rmCmmdl.RoomId + helper_repository.colsep);
                    strbuild.Append("3" + helper_repository.colsep + rmCmmdl.RC_RmBarMOdelId + helper_repository.colsep);
                    strbuild.Append("4" + helper_repository.colsep + rmCmmdl.RC_RmBarId + helper_repository.colsep);
                    strbuild.Append("5" + helper_repository.colsep + "" + helper_repository.colsep);
                    strbuild.Append("6" + helper_repository.colsep + 0 + helper_repository.colsep);
                    strbuild.Append("7" + helper_repository.colsep + 0 + helper_repository.colsep);
                    strbuild.Append("8" + helper_repository.colsep + rmCmmdl.RmMenuID + helper_repository.colsep);
                    strbuild.Append("9" + helper_repository.colsep + rmCmmdl.RC_MenuId + helper_repository.colsep);
                    strbuild.Append("10" + helper_repository.colsep + rmCmmdl.DeviceID);

                    cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                    arrstrbuld[intCount] = strbuild.ToString();
                    arrtcmddb[intCount] = cmddb;
                    arrspname[intCount] = "S5NTP.RmBarMenuInfo_Save";

                    strbuild = new StringBuilder();
                    cmddb = new MySqlCommand();

                    intCount++;
                }

                dst1 = db1.DBTransact(arrspname, arrstrbuld, arrtcmddb, S5NTPDBMngt.IsnLevel.ReadCommited);

                if (dst1.Tables.Count > 0)
                {
                    if (Convert.ToInt32(dst1.Tables[0].Rows[0][0]) > 0)
                        cmrt.Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString();
                    else
                        cmrt.Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString();
                }
                else
                    cmrt.Comm_ErrorDesc = "-1|Save Failed";


            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + " - SaveBarAndMenuInfoForBulkRm", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + " - SaveBarAndMenuInfoForBulkRm" };
            }
            return cmrt;
        }

        */
        #endregion


    }

}


