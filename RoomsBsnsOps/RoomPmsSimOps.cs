using MySql.Data.MySqlClient;
using NTPS5.BsnsOps.Model;
using S5NTP.DBManagement;   
using S5NTP.ErrorPublisher;
using S5NTP.MySQLCmdPrms;
using S5NTP.ResourcesBsnsOps;
using System.Data;
using System.Text;


namespace S5NTP.RoomsBsnsOps
{
    public class RoomPmsSimOps : MySQLCmdRet
    {
        public ApplicationDefaults _appDflts = new();
        public RoomPmsSimOps(ApplicationDefaults applicationDefaults)
        {
            _appDflts = applicationDefaults;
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
                if (RmObj.PmsInfo.RmPmsId == 0)
                {
                    dictionputassvar.Add("int_RoomId", (int)DataTypeId.Int);
                    dictionputassvar.Add("int_RmPmsId", (int)DataTypeId.Int);
                    dictionputassvar.Add("int_RmPms_PmsId", (int)DataTypeId.Int);
                    dictionputassvar.Add("var_RmPms_GuestNm", (int)DataTypeId.VarChar);
                    dictionputassvar.Add("int_RmPms_NoOfGuest", (int)DataTypeId.Int);
                    dictionputassvar.Add("var_RmPms_AccNo", (int)DataTypeId.VarChar);
                    dictionputassvar.Add("var_RmPms_CheckIn", (int)DataTypeId.VarChar);
                    dictionputassvar.Add("var_RmPms_CheckOut", (int)DataTypeId.VarChar);
                    dictionputassvar.Add("ty_RmPms_Sts", (int)DataTypeId.TinyInt);
                    dictionputassvar.Add("var_roomnumber", (int)DataTypeId.VarChar);

                    strbuild.Append("1" + helper_repository.colsep + RmObj.RoomId + helper_repository.colsep);
                    strbuild.Append("2" + helper_repository.colsep + RmObj.PmsInfo.RmPmsId + helper_repository.colsep);
                    strbuild.Append("3" + helper_repository.colsep + RmObj.PmsInfo.RmPms_PmsId + helper_repository.colsep);
                    strbuild.Append("4" + helper_repository.colsep + RmObj.PmsInfo.RmPms_GuestNm + helper_repository.colsep);
                    strbuild.Append("5" + helper_repository.colsep + RmObj.PmsInfo.RmPms_NoOfGuest + helper_repository.colsep);
                    strbuild.Append("6" + helper_repository.colsep + RmObj.PmsInfo.RmPms_AccNo + helper_repository.colsep);
                    strbuild.Append("7" + helper_repository.colsep + RmObj.PmsInfo.RmPms_CheckIn.ToString("yyyy-MM-dd HH:mm:ss") + helper_repository.colsep);
                    strbuild.Append("8" + helper_repository.colsep + RmObj.PmsInfo.RmPms_CheckOut.ToString("yyyy-MM-dd HH:mm:ss") + helper_repository.colsep);
                    strbuild.Append("9" + helper_repository.colsep + RmObj.PmsInfo.RmPms_Sts + helper_repository.colsep);
                    strbuild.Append("10" + helper_repository.colsep + RmObj.RoomNumber);
                }
                else
                {
                    dictionputassvar.Add("int_RmPmsId", (int)DataTypeId.Int);
                    dictionputassvar.Add("smlint_chckoutstat", (int)DataTypeId.SmallInt);

                    strbuild.Append("1" + helper_repository.colsep + RmObj.PmsInfo.RmPmsId + helper_repository.colsep);
                    strbuild.Append("2" + helper_repository.colsep + RmObj.PmsInfo.RmPms_Sts );
                }

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                if (RmObj.PmsInfo.RmPmsId == 0)
                    dst1 = db1.DBTransact("PMS.RmPmsSimInfo_Ins", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);
                else
                    dst1 = db1.DBTransact("PMS.RmPmsSimInfo_Updt", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);
                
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
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- SaveRoomPmsInfo", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- SaveRoomPmsInfo" };
            }
            return cmrt;
        }
        /// <summary>
        /// SMR -- 18/10/2022 - update room sent info to PMS db
        /// /// </summary>
        /// <param name="RmObj">Room</param>
        /// <returns>
        /// Comretvalues -- Flag -- success (id), fail (-1)
        /// </returns>
        public Comretvalues UpdateRmSntinfo(Room RmObj)
        {
            Comretvalues cmrt = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            MySqlCommand cmddb = new();
            try
            {
                
                dictionputassvar.Add("int_RmPmsId", (int)DataTypeId.Int);
                strbuild.Append("1" + helper_repository.colsep + RmObj.PmsInfo.RmPmsId);
                
                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("PMS.RmPmsSimInfo_UpdtStStat", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);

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
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- SaveRoomPmsInfo", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- SaveRoomPmsInfo" };
            }
            return cmrt;
        }


        /// <summary>
        /// 
        /// </summary>
        /// <returns>
        /// 
        /// </returns>
        public List<RoomPmsInfo> GetAllPmsOccRmInf(int intgtall)
        {
            List<RoomPmsInfo> LstRm = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            try
            {
                dictionputassvar.Add("smallint_rmgtall", (int)DataTypeId.SmallInt);

                strbuild.Append("1" + helper_repository.colsep + intgtall);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("PMS.GetAllOccPmsRoomInfo", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
                
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        LstRm = GetAllPmsRmInf(dst1.Tables[0]);
                    }
                    else
                    {
                        LstRm = new List<RoomPmsInfo>
                                        { new RoomPmsInfo
                                            {
                                                ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + " | " + dst1.Tables[0].Rows[0][1].ToString()
                                            }
                                        };
                    }
                }
                else
                {
                    LstRm = new List<RoomPmsInfo>
                                   {
                                        new RoomPmsInfo { ErrorDesc = "-1 | No data found" }
                                    };
                }
            }
            catch (Exception x)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new DataSet();
                dstDB = ErrorPublish.ErrorPublish(x, helper_repository.strinternalerror + "- GetAllModulesGrantedForRole", this.GetType().Name);
                LstRm = new List<RoomPmsInfo>
                                {
                                    new RoomPmsInfo { ErrorDesc = helper_repository.strinternalerror +  "- GetAllModulesGrantedForRole" }
                                };
            }
            return LstRm;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dt">DataTable</param>
        /// <returns>List<RoomComModel></returns>
        private List<RoomPmsInfo> GetAllPmsRmInf(DataTable dt)
        {
            List<RoomPmsInfo> listRms = new();
            listRms = (from rw in dt.AsEnumerable()
                       select new RoomPmsInfo
                       {
                           RoomId = helper_repository.CheckForDBNull(rw["RmPms_RoomID"]) ? Convert.ToInt32(rw["RmPms_RoomID"]) : 0,
                           RoomNumber = helper_repository.CheckForDBNull(rw["RmPms_Room_Number"]) ? Convert.ToString(rw["RmPms_Room_Number"]) : "",
                           RmPms_Sts =  helper_repository.CheckForDBNull(rw["RmPms_Sts"]) ? Convert.ToByte(rw["RmPms_Sts"]) : (byte)0,
                           RmPms_GuestNm = helper_repository.CheckForDBNull(rw["RmPms_GuestNm"]) ? Convert.ToString(rw["RmPms_GuestNm"]) : "",
                           RmPms_NoOfGuest = helper_repository.CheckForDBNull(rw["RmPms_NoOfGuest"]) ? Convert.ToInt32(rw["RmPms_NoOfGuest"]) : 0,
                           RmPmsFld_CheckIn = helper_repository.CheckForDBNull(rw["RmPms_CheckIn"]) ? Convert.ToString(rw["RmPms_CheckIn"]) : "",
                           RmPmsFld_CheckOut = helper_repository.CheckForDBNull(rw["RmPms_CheckOut"]) ? Convert.ToString(rw["RmPms_CheckOut"]) : "",
                           RmPmsId = helper_repository.CheckForDBNull(rw["RmPmsId"]) ? Convert.ToInt32(rw["RmPmsId"]) : 0,
                           RmPms_AccNo = helper_repository.CheckForDBNull(rw["RmPms_AccNo"]) ? Convert.ToString(rw["RmPms_AccNo"]) : "",
                           RmPms_PmsId = helper_repository.CheckForDBNull(rw["RmPmsId"]) ? Convert.ToInt32(rw["RmPmsId"]) : 0,
                           RmPms_Sendinfo = helper_repository.CheckForDBNull(rw["RmPms_Sendinfo"]) ? Convert.ToInt32(rw["RmPms_Sendinfo"]) : 0,
                           RmPms_ChkinCout = helper_repository.CheckForDBNull(rw["RmPms_ChkinCout"]) ? Convert.ToInt32(rw["RmPms_ChkinCout"]) : 0,
                           ErrorDesc = "0|Success"
                       }).ToList();
            return listRms;
        }
    }

    public class RoomPMS : MySQLCmdRet
    {
        public ApplicationDefaults _appDflts = new();
        public RoomPMS(ApplicationDefaults applicationDefaults)
        {
            _appDflts = applicationDefaults;
        }

        /// <summary>
        /// RD - 27/10/2022 - Save PMS LOG
        /// </summary>
        /// <param name="PMSLog">
        public Comretvalues SavePMSLog(PMSLog objPmslog)
        {
            Comretvalues cmrt = new();
            DataSet dst1 = new();
            Dictionary<string, int> dictionputassvar = new();
            S5NTPDBMngt db1 = new(_appDflts);
            MySqlCommand cmddb = new();
            StringBuilder strbuild = new();
            try
            {

                dictionputassvar.Add("var_PmsLog_Bytes", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_PmsLog_Data", (int)DataTypeId.VarChar);
                dictionputassvar.Add("ty_PmsLog_SentBy", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("ty_PmsLog_CmdTyp", (int)DataTypeId.TinyInt);


                strbuild.Append("1" + helper_repository.colsep + objPmslog.PMSLOG_Bytes + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + objPmslog.PMSLOG_Data + helper_repository.colsep);
                strbuild.Append("3" + helper_repository.colsep + objPmslog.PMSLOG_SentBy + helper_repository.colsep);
                strbuild.Append("4" + helper_repository.colsep + objPmslog.PMSLOG_CmdTyp);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.PMSLog_Save", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);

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
        public List<PMSLog> GetPMSLog(int PMSLogID)
        {
            PMSLog pmslogObj = new();
            List<PMSLog> lstpmslog = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            MySqlCommand cmddb = new();
            try
            {
                //dictionputassvar.Add("int_RoomId", (int)DataTypeId.Int);

                //strbuild.Append("1" + helper_repository.colsep + RoomId);

                //cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.GetPMSLog", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        lstpmslog = GetAllPMSLOGInfo(dst1.Tables[0]);
                       
                    }
                    else
                    {
                        lstpmslog.Add(new PMSLog { ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() });
                        lstpmslog.Add(pmslogObj);
                    }
                }
                else
                {
                    lstpmslog.Add(new PMSLog { ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() });
                    lstpmslog.Add(pmslogObj);
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GetBarInfoForRoom", this.GetType().Name);
                lstpmslog.Add(new PMSLog { ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() });
                lstpmslog.Add(pmslogObj);
            }
            return lstpmslog;
        }

        // CHAI - 04/15/2026 - Changed PMSLOGID from INT to BIGINT
        private List<PMSLog> GetAllPMSLOGInfo(DataTable dt)
        {

            List<PMSLog> listpmslog = (from rw in dt.AsEnumerable()
                       select new PMSLog
                       {
                           PMSLOGID = helper_repository.CheckForDBNull(rw["PMSLOGID"]) ? Convert.ToInt64(rw["PMSLOGID"]) : 0,
                           PMSLOG_Bytes = helper_repository.CheckForDBNull(rw["PMSLOG_Bytes"]) ? Convert.ToString(rw["PMSLOG_Bytes"]) : "",
                           PMSLOG_Data =   helper_repository.CheckForDBNull(rw["PMSLOG_Data"]) ? Convert.ToString(rw["PMSLOG_Data"]) : "",
                           PMSLOG_CmdTyp = helper_repository.CheckForDBNull(rw["PMSLOG_CmdTyp"]) ? Convert.ToInt32(rw["PMSLOG_CmdTyp"]) : 0,
                           PMSLOG_SentBy  = helper_repository.CheckForDBNull(rw["PMSLOG_SentBy"]) ? Convert.ToInt32(rw["PMSLOG_SentBy"]) : 0,
                           PMSLOG_TimeStmp= helper_repository.CheckForDBNull(rw["PMSLOG_TimeStmp"]) ? Convert.ToDateTime(rw["PMSLOG_TimeStmp"]) : helper_repository.datetimedefault(),
                           ErrorDesc = "0|Success"
                       }).ToList();
            return listpmslog;
        }

        /// <summary>
        /// RD - 14/03/2023 - Get Room ID for a particular Room No.
        /// </summary>
        /// <param name="GetRoomID">
        public RoomPmsInfo GetRoomIDByRoomNo(string strroomno)
        {
            PMSLog pmslogObj = new();
            RoomPmsInfo Rmompmsinfo = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            MySqlCommand cmddb = new();
            DataSet dstDB = new();
            S5NTPErrorPublisher ErrorPublish = new(_appDflts);
            try
            {
                dictionputassvar.Add("var_RoomNo", (int)DataTypeId.VarChar);

                strbuild.Append("1" + helper_repository.colsep + strroomno );

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.GetRoomIDByRoomNo", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        Rmompmsinfo.RoomId = int.Parse(dst1.Tables[0].Rows[0][1].ToString());
                    }
                    else
                    {
                        Rmompmsinfo.RoomId = 0;
                        Rmompmsinfo.ErrorDesc = dst1.Tables[0].Rows[0][1].ToString();
                    }
                }
                else
                {
                    Rmompmsinfo.RoomId = 0;
                    Rmompmsinfo.ErrorDesc = "strinternalerror";
                    /*Log the error*/
                }
            }
            catch (Exception ex)
            {
               
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GetRoomID", this.GetType().Name);
            }
            return Rmompmsinfo;
        }

        /// <summary>
        /// RD - 05/08/2023 - Get Room PMS Status for a particular Room No.
        /// </summary>
        /// <param name="GetRoomPMSStatus">
        public RoomPmsInfo GetRoomPMSStatus(string strroomno)
        {
            PMSLog pmslogObj = new();
            RoomPmsInfo Rmompmsinfo = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            MySqlCommand cmddb = new();
            DataSet dstDB = new();
            S5NTPErrorPublisher ErrorPublish = new(_appDflts);
            try
            {
                dictionputassvar.Add("var_RoomNo", (int)DataTypeId.VarChar);

                strbuild.Append("1" + helper_repository.colsep + strroomno);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.GetRoomStatusByRoomNo", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {

                        Rmompmsinfo.RmPms_Sts = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0][1].ToString()) ? Convert.ToByte(dst1.Tables[0].Rows[0][1].ToString()) : (byte)0;
                    }
                    else
                    {
                        Rmompmsinfo.RoomId = 0;
                        Rmompmsinfo.ErrorDesc = dst1.Tables[0].Rows[0][1].ToString();
                    }
                }
                else
                {
                    Rmompmsinfo.RoomId = 0;
                    Rmompmsinfo.ErrorDesc = "strinternalerror";
                    /*Log the error*/
                }
            }
            catch (Exception ex)
            {

                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GetRoomID", this.GetType().Name);
            }
            return Rmompmsinfo;
        }


    }
    
}
