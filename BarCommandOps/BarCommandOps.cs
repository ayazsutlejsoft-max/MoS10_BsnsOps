using MySql.Data.MySqlClient;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using NTPS5.BsnsOps.Model;
using NTPS5.BsnsOps.Model.Events;
using S5NTP.DBManagement;
using S5NTP.ErrorPublisher;
using S5NTP.MySQLCmdPrms;
using S5NTP.ResourcesBsnsOps;
using System.Data;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;

namespace S5NTP.BarCommandBsnsOps
{
    public class BarCommandOps : MySQLCmdRet
    {
        public ApplicationDefaults _appDflts;
        internal int gipN { get; set; }
        internal int pluginaddrs { get; set; }
        private int intseqno;
        private Thread th;
       

        Queue<BarCmdStbWrprSrvc> myOutGoingBarCommMsg = new Queue<BarCmdStbWrprSrvc>();

        public BarCommandOps(ApplicationDefaults applicationDefaults)
        {
            _appDflts = new();
            _appDflts = applicationDefaults;
        }

        /// <summary>
        /// SMR - 07/15/2022 -- save all bar commands/reply from stub/listener into DB
        /// </summary>
        /// <param name="CmdObj">BarCommandInProcess_SS</param>
        /// <returns>
        /// Comretvalues -- Flag -- success (0), fail (-1)
        /// </returns>
        public Comretvalues SaveAllBarCommands(BarCommandInProcess_SS CmdObj)
        {
            Comretvalues cmrt = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            MySqlCommand cmddb = new();
            try
            {
                dictionputassvar.Add("var_BCS_Requstor", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_BCS_CmdType", (int)DataTypeId.VarChar);
                dictionputassvar.Add("int_BCS_SeqN", (int)DataTypeId.Int);
                dictionputassvar.Add("var_BCS_CmdObj", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_BCS_CmdStr", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_BCS_Session", (int)DataTypeId.VarChar);
                dictionputassvar.Add("ty_BCS_ReadSts", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("ty_BCS_CmdSts", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("int_BCS_BarID", (int)DataTypeId.Int);
                dictionputassvar.Add("var_BCS_IPAddrs", (int)DataTypeId.VarChar);
                dictionputassvar.Add("int_RmID", (int)DataTypeId.Int);


                strbuild.Append("1" + helper_repository.colsep + CmdObj.BCS_Requstor + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + CmdObj.BCS_CmdType + helper_repository.colsep);
                strbuild.Append("3" + helper_repository.colsep + CmdObj.BCS_SeqN + helper_repository.colsep);
                strbuild.Append("4" + helper_repository.colsep + CmdObj.BCS_CmdObj + helper_repository.colsep);
                strbuild.Append("5" + helper_repository.colsep + CmdObj.BCS_CmdStr + helper_repository.colsep);
                strbuild.Append("6" + helper_repository.colsep + CmdObj.BCS_Session + helper_repository.colsep);
                strbuild.Append("7" + helper_repository.colsep + CmdObj.BCS_ReadSts + helper_repository.colsep);
                strbuild.Append("8" + helper_repository.colsep + CmdObj.BCS_CmdSts + helper_repository.colsep);
                strbuild.Append("9" + helper_repository.colsep + CmdObj.BCS_BarID + helper_repository.colsep);
                strbuild.Append("10" + helper_repository.colsep + CmdObj.BCS_IPAddrs + helper_repository.colsep);
                strbuild.Append("11" + helper_repository.colsep + Convert.ToInt32(CmdObj.BCS_RoomId));

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.BarCommandStub_Save", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);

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
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- SaveAllBarCommands", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- SaveAllBarCommands" };
            }
            return cmrt;
        }

        /// <summary>
        /// SMR - 07/15/2022 -- Update command status in BarCommandInProcess_SS table
        /// CHAI - 04/15/2026 -- Changed BCSID from INT to BIGINT
        /// </summary>
        /// <param name="CmdObj"></param>
        /// <returns></returns>
        public Comretvalues UpdateCommandStatusAfterSend(BarCommandInProcess_SS CmdObj)
        {
            Comretvalues cmrt = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            MySqlCommand cmddb = new();
            try
            {
                dictionputassvar.Add("bgnt_BcsID", (int)DataTypeId.BigInt);
                dictionputassvar.Add("ty_CmdSts", (int)DataTypeId.Int);

                strbuild.Append("1" + helper_repository.colsep + CmdObj.BCSID + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + CmdObj.BCS_CmdSts);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.BarCommandSts_Updt", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);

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
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- UpdateCommandStatusAfterSend", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- UpdateCommandStatusAfterSend" };
            }
            return cmrt;
        }


        /// <summary>
        /// RD - 11/07/2022 - Get bar command log data
        /// </summary>
        /// <param name="barcmdstbObj">Room</param>
        /// <returns>
        /// Room - Detailed Room info with PMS, Refill, Bar, Menu
        /// </returns>
        public List<BarCommandInProcess_SS> GetBarCommlog()
        {
            List<BarCommandInProcess_SS> lstbarcmdstbObj = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            MySqlCommand cmddb = new();
            try
            {
                //dictionputassvar.Add("var_SessionToken", (int)DataTypeId.VarChar);

                //strbuild.Append("1" + helper_repository.colsep + brCmdStb.BCS_Session);

                //cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.Get_barcommandstub", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        lstbarcmdstbObj = GetBarCommInfo(dst1.Tables[0]);
                    }
                    else
                    {
                        lstbarcmdstbObj.Add(new BarCommandInProcess_SS { ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() });
                    }
                }
                else
                {
                    lstbarcmdstbObj.Add(new BarCommandInProcess_SS { ErrorDesc = "-1|No Data" });
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GetBarCommlog", this.GetType().Name);
                lstbarcmdstbObj.Add(new BarCommandInProcess_SS { ErrorDesc = helper_repository.strinternalerror + "- GetBarCommlog" });
            }
            return lstbarcmdstbObj;
        }

        /// <summary>
        /// Get all Bar command log to be reviewed later and get lastest data
        /// CHAI - 04/15/2026 - Changed BCSID from INT to BIGINT
        /// </summary>
        /// <param name="dst1">DataSet</param>
        /// <returns>
        /// Bar Command log - Get Bar command log
        /// </returns>
        private List<BarCommandInProcess_SS> GetBarCommInfo(DataTable dt)
        {
            //Bar Comm stub
            List<BarCommandInProcess_SS> lstbrcmdstb = new();
            if (dt.Rows.Count > 0)
            {
                if (dt.Rows[0][0].ToString() == "0")
                {
                    lstbrcmdstb = (from rw in dt.AsEnumerable()
                                   select new BarCommandInProcess_SS
                                   {
                                       BCSID = Convert.ToInt64(rw["BCSID"]),
                                       BCS_RoomId = helper_repository.CheckForDBNull(rw["BCS_RmNmbr"]) ? Convert.ToString(rw["BCS_RmNmbr"]) : "",
                                       BCS_IPAddrs = helper_repository.CheckForDBNull(rw["BCS_IPAddrs"]) ? (Convert.ToString(rw["BCS_IPAddrs"]).Contains("ffff") ? Convert.ToString(rw["BCS_IPAddrs"]).Split(":")[3] : Convert.ToString(rw["BCS_IPAddrs"])) : "",
                                       BCS_Requstor = helper_repository.CheckForDBNull(rw["BCS_Requstor"]) ? Convert.ToString(rw["BCS_Requstor"]) : "",
                                       BCS_CmdType = helper_repository.CheckForDBNull(rw["BCS_CmdType"]) ? Convert.ToString(rw["BCS_CmdType"]) : "",
                                       BCS_SeqN = helper_repository.CheckForDBNull(rw["BCS_SeqN"]) ? Convert.ToInt32(rw["BCS_SeqN"]) : 0,
                                       BCS_CmdObj = helper_repository.CheckForDBNull(rw["BCS_CmdObj"]) ? Convert.ToString(rw["BCS_CmdObj"]) : "0",
                                       BCS_CmdStr = helper_repository.CheckForDBNull(rw["BCS_CmdStr"]) ? Convert.ToString(rw["BCS_CmdStr"]) : "0",
                                       BCS_Session = helper_repository.CheckForDBNull(rw["BCS_Session"]) ? Convert.ToString(rw["BCS_Session"]) : "0",
                                       BCS_ReadSts = helper_repository.CheckForDBNull(rw["BCS_ReadSts"]) ? Convert.ToByte(rw["BCS_ReadSts"]) : (byte)0,
                                       BCS_CmdSts = helper_repository.CheckForDBNull(rw["BCS_CmdSts"]) ? Convert.ToByte(rw["BCS_CmdSts"]) : (byte)0,
                                       BCS_BarID = helper_repository.CheckForDBNull(rw["BCS_BarID"]) ? Convert.ToInt32(rw["BCS_BarID"]) : 0,
                                       BCS_CrntStmp = helper_repository.CheckForDBNull(rw["BCS_CrntStmp"]) ? Convert.ToDateTime(rw["BCS_CrntStmp"]) : helper_repository.datetimedefault(),
                                       ErrorDesc = "0|Success"
                                   }).ToList();
                }
            }
            return lstbrcmdstb;
        }

        /* SMR - 06/09/2022 - Not in Use any longer */
        /// <summary>
        /// SMR - 08/12/2022 --Get Unsend Commmands for the bars 
        /// </summary>
        /// <returns></returns>
        public List<BarCommandInProcess_SS> GetUnSendCommlog()
        {
            List<BarCommandInProcess_SS> lstbarcmdstbObj = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            MySqlCommand cmddb = new();
            try
            {
                //dictionputassvar.Add("var_SessionToken", (int)DataTypeId.VarChar);

                //strbuild.Append("1" + helper_repository.colsep + brCmdStb.BCS_Session);

                //cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.Get_UnSendCommands", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        lstbarcmdstbObj = GetUnsendCommInfo(dst1.Tables[0]);
                    }
                    else
                    {
                        lstbarcmdstbObj.Add(new BarCommandInProcess_SS { ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() });
                    }
                }
                else
                {
                    lstbarcmdstbObj.Add(new BarCommandInProcess_SS { ErrorDesc = "-1|Failed" });
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GetUnSendCommlog", this.GetType().Name);
                lstbarcmdstbObj.Add(new BarCommandInProcess_SS { ErrorDesc = helper_repository.strinternalerror + "- GetUnSendCommlog" });
            }
            return lstbarcmdstbObj;
        }

        /* SMR - 06/09/2022 - Not in Use any longer */
        /// <summary>
        /// get command object and IP addresses of all unsend commands
        /// </summary>
        /// <param name="dt"></param>
        /// <returns></returns>
        private List<BarCommandInProcess_SS> GetUnsendCommInfo(DataTable dt)
        {
            //Bar Comm stub
            List<BarCommandInProcess_SS> lstbrcmdstb = new();
            if (dt.Rows.Count > 0)
            {
                if (dt.Rows[0][0].ToString() == "0")
                {
                    lstbrcmdstb = (from rw in dt.AsEnumerable()
                                   select new BarCommandInProcess_SS
                                   {
                                       BCSID = Convert.ToInt64(rw["BCSID"]),
                                       BCS_CmdStr = helper_repository.CheckForDBNull(rw["BCS_CmdStr"]) ? Convert.ToString(rw["BCS_CmdStr"]) : "",
                                       BCS_IPAddrs = helper_repository.CheckForDBNull(rw["BCS_IPAddrs"]) ? Convert.ToString(rw["BCS_IPAddrs"]) : "",
                                       ErrorDesc = "0|Success"
                                   }).ToList();
                }
            }
            return lstbrcmdstb;
        }

        /// <summary>
        /// SMR - 07/15/2022 --save bar status during registration so that register process wont repeat multiple times
        /// </summary>
        /// <param name="CmdObj"></param>
        /// <returns>
        /// Comretvalues -- Flag -- success (0), fail (-1)
        /// </returns>
        //public Comretvalues SaveBarStatusDuringReg(BarSts CmdObj, RmBarModelInfo rmbarinfo)
        //{
        //    Comretvalues cmrt, cmrt2 = new();
        //    Dictionary<string, int> dictionputassvar = new();
        //    StringBuilder strbuild = new();
        //    DataSet dst1 = new();
        //    S5NTPDBMngt db1 = new(_appDflts);
        //    MySqlCommand cmddb = new();
        //    RoomsBsnsOps.RoomsOps objrmbsops = new(_appDflts);
        //    try
        //    {
        //        dictionputassvar.Add("int_BarId", (int)DataTypeId.Int);
        //        dictionputassvar.Add("ty_BrSts", (int)DataTypeId.TinyInt);

        //        strbuild.Append("1" + helper_repository.colsep + CmdObj.BS_BarID + helper_repository.colsep);
        //        strbuild.Append("2" + helper_repository.colsep + CmdObj.BS_Sts);

        //        cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

        //        dst1 = db1.DBTransact("S5NTP.BarStatus_Save", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);


        //        if (dst1.Tables[0].Rows.Count > 0)
        //        {
        //            cmrt = new Comretvalues { Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() };
        //            cmrt2 = objrmbsops.UpdateRoomBarInfo(rmbarinfo, 0);
        //            cmrt.Comm_ErrorDesc = cmrt.Comm_ErrorDesc + " UpdateRoomBarInfo - Return Msg" + cmrt2.Comm_ErrorDesc;

        //        }
        //        else
        //        {
        //            cmrt = new Comretvalues { Comm_ErrorDesc = "-1|Save Failed" };
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        S5NTPErrorPublisher ErrorPublish = new(_appDflts);
        //        DataSet dstDB = new();
        //        dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- SaveBarStatusDuringReg", this.GetType().Name);
        //        cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- SaveBarStatusDuringReg" };
        //    }
        //    return cmrt;
        //}

        /// <summary>
        /// SMR - 07/15/2022 -- get the status(registered/unregistered) for a bar 
        /// </summary>
        /// <param name="CmdObj"></param>
        /// <returns>
        /// bar status object
        /// </returns>
        public BarSts GetRegdBarStatus(BarSts CmdObj)
        {
            BarSts bsts = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            MySqlCommand cmddb = new();
            try
            {
                dictionputassvar.Add("int_BarId", (int)DataTypeId.Int);

                strbuild.Append("1" + helper_repository.colsep + CmdObj.BS_BarID);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.GetBarStatus", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);

                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        bsts = new BarSts
                        {
                            BS_BarID = Convert.ToInt32(dst1.Tables[0].Rows[0]["BS_BarID"]),
                            BS_Sts = Convert.ToByte(dst1.Tables[0].Rows[0]["BS_Sts"]),
                            ErrorDesc = "0"
                        };
                    }
                    else
                    {
                        bsts = new BarSts
                        {
                            ErrorDesc = dst1.Tables[0].Rows[0][0].ToString()
                        };
                    }
                }
                else
                {
                    bsts = new BarSts
                    {
                        ErrorDesc = "-1",
                    };
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GetRegdBarStatus", this.GetType().Name);
                bsts = new BarSts
                {
                    ErrorDesc = helper_repository.strinternalerror + "- GetRegdBarStatus"
                };
            }
            return bsts;
        }

        /// <summary>
        /// SMR - 21/09/2022 - get the bar command calls from controller and transfer the  same to external api service which runs in windows services level
        /// </summary>
        /// <param name="BrCmd"></param>
        /// <returns></returns>
        public List<Comretvalues> SendBarCommands(BarCmdWrpr BrCmd)
        {
            List<Comretvalues> LstCmrt = new();
            try
            {
                BarCmdStbWrprSrvc brcmdObj = new BarCmdStbWrprSrvc { BrcmdStbObj = BrCmd, appDflts = _appDflts };
                ExtApicall(helper_repository.serviceApiUrl, helper_repository.serviceApiName, brcmdObj);
                LstCmrt = new List<Comretvalues> { new Comretvalues { Comm_ErrorDesc = "0|Success" } };
                helper_repository.WriteToFile(DateTime.Now + " Object values of commands sent : " + JsonConvert.SerializeObject(BrCmd), _appDflts.ERPATH, "100");

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - SendBarCommands", this.GetType().Name);
                LstCmrt = new List<Comretvalues>
                                   {
                                        new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + " - SendBarCommands" }
                                    };
                helper_repository.WriteToFile(DateTime.Now + " Object values of commands sent : " + JsonConvert.SerializeObject(BrCmd), _appDflts.ERPATH, "100");
            }
            return LstCmrt;
        }

        /* SMR - 06/09/2022 - Not in Use any longer */
        /// <summary>
        /// Save All Room bar id info before firing any bar commands out
        /// </summary>
        /// <param name="lstBarIds"></param>
        /// <param name="cmdTyp"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        private Comretvalues CommandLogTempInsert(List<RmBarModelInfo> lstBarIds, string cmdTyp, string token)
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
                dictionputassvar.Add("var_CL_CmdTyp", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_CL_Session", (int)DataTypeId.VarChar);
                dictionputassvar.Add("int_CL_BarID", (int)DataTypeId.Int);
                dictionputassvar.Add("ty_CL_CmdSts", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("ty_CL_ReadSts", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("int_CL_SeqN", (int)DataTypeId.Int);
                dictionputassvar.Add("int_RoomID", (int)DataTypeId.Int);

                List<string> strlistholder = new List<string>();

                arrstrbuld = new string[lstBarIds.Count];
                arrspname = new string[lstBarIds.Count];
                arrtcmddb = new MySqlCommand[lstBarIds.Count];

                foreach (RmBarModelInfo barid in lstBarIds)
                {
                    strbuild.Append("1" + helper_repository.colsep + cmdTyp + helper_repository.colsep);
                    strbuild.Append("2" + helper_repository.colsep + token + helper_repository.colsep);
                    strbuild.Append("3" + helper_repository.colsep + barid.RmBar_BarID + helper_repository.colsep);
                    strbuild.Append("4" + helper_repository.colsep + 2 + helper_repository.colsep);
                    strbuild.Append("5" + helper_repository.colsep + 2 + helper_repository.colsep);
                    strbuild.Append("6" + helper_repository.colsep + 6 + helper_repository.colsep);
                    strbuild.Append("7" + helper_repository.colsep + barid.RoomId);

                    cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                    arrstrbuld[intCount] = strbuild.ToString();
                    arrtcmddb[intCount] = cmddb;
                    arrspname[intCount] = "S5NTP.CommandLogTemp_Ins";

                    strbuild = new StringBuilder();
                    cmddb = new MySqlCommand();

                    intCount++;
                }
                dst1 = db1.DBTransact(arrspname, arrstrbuld, arrtcmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

                if (dst1.Tables.Count > 0)
                {
                    if (Convert.ToInt32(dst1.Tables[0].Rows[0][0]) == 0)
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
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - CommandLogTempInsert", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + " - CommandLogTempInsert" };
            }
            return cmrt;
        }

        /* SMR - 06/09/2022 - Not in Use any longer */
        /// <summary>
        /// Update command status for a bar record alongside checking with Room id and token
        /// </summary>
        /// <param name="lstBarInfo"></param>
        /// <param name="cmdTyp"></param>
        /// <param name="token"></param>
        /// <param name="cmdSts"></param>
        /// <returns></returns>
        private Comretvalues CommandLogTempUpdate(List<RmBarModelInfo> lstBarInfo, string cmdTyp, string token, byte cmdSts)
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
                dictionputassvar.Add("int_RoomID", (int)DataTypeId.Int);
                dictionputassvar.Add("var_Token", (int)DataTypeId.VarChar);
                dictionputassvar.Add("int_BarID", (int)DataTypeId.Int);
                dictionputassvar.Add("ty_CmdSts", (int)DataTypeId.TinyInt);

                List<string> strlistholder = new List<string>();

                arrstrbuld = new string[lstBarInfo.Count];
                arrspname = new string[lstBarInfo.Count];
                arrtcmddb = new MySqlCommand[lstBarInfo.Count];

                foreach (RmBarModelInfo barid in lstBarInfo)
                {
                    strbuild.Append("1" + helper_repository.colsep + barid.RoomId + helper_repository.colsep);
                    strbuild.Append("2" + helper_repository.colsep + token + helper_repository.colsep);
                    strbuild.Append("3" + helper_repository.colsep + barid.RmBar_BarID + helper_repository.colsep);
                    strbuild.Append("4" + helper_repository.colsep + cmdSts);

                    cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                    arrstrbuld[intCount] = strbuild.ToString();
                    arrtcmddb[intCount] = cmddb;
                    arrspname[intCount] = "S5NTP.CommandLogTemp_Updt";

                    strbuild = new StringBuilder();
                    cmddb = new MySqlCommand();

                    intCount++;
                }
                dst1 = db1.DBTransact(arrspname, arrstrbuld, arrtcmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

                if (dst1.Tables.Count > 0)
                {
                    if (Convert.ToInt32(dst1.Tables[0].Rows[0][0]) == 0)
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
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - CommandLogTempUpdate", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + " - CommandLogTempUpdate" };
            }
            return cmrt;
        }


        /// <summary>
        ///  SMR - 08/20/2022 -- Get Command Log for Client
        ///  CHAI - 04/15/2026 -- Changed BCSID from INT to BIGINT
        /// </summary>
        /// <param name="barObj"></param>
        /// <returns></returns>
        public List<BarCommandInProcess_SS> getCommandLog(BarCmdWrpr barObj)
        {
            List<BarCommandInProcess_SS> lstbarcmdstbObj = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            MySqlCommand cmddb = new();
            try
            {
                dictionputassvar.Add("var_token", (int)DataTypeId.VarChar);

                strbuild.Append("1" + helper_repository.colsep + barObj.Token);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.GetBarCommandStatus", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        lstbarcmdstbObj = (from rw in dst1.Tables[0].AsEnumerable()
                                           select new BarCommandInProcess_SS
                                           {
                                               BCSID = Convert.ToInt64(rw["BCSID"]),
                                               BCS_CmdType = helper_repository.CheckForDBNull(rw["BCS_CmdType"]) ? Convert.ToString(rw["BCS_CmdType"]) : "",
                                               BCS_Session = helper_repository.CheckForDBNull(rw["BCS_Session"]) ? Convert.ToString(rw["BCS_Session"]) : "0",
                                               BCS_CmdSts = helper_repository.CheckForDBNull(rw["BCS_CmdSts"]) ? Convert.ToByte(rw["BCS_CmdSts"]) : (byte)0,
                                               BCS_BarID = helper_repository.CheckForDBNull(rw["BCS_BarID"]) ? Convert.ToInt32(rw["BCS_BarID"]) : 0,
                                               BCS_RoomId = helper_repository.CheckForDBNull(rw["BCS_RmNmbr"]) ? Convert.ToString(rw["BCS_RmNmbr"]) : "",
                                               ErrorDesc = "0|Success"
                                           }).ToList();
                    }
                    else
                    {
                        lstbarcmdstbObj.Add(new BarCommandInProcess_SS { ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() });
                    }
                }
                else
                {
                    lstbarcmdstbObj.Add(new BarCommandInProcess_SS { ErrorDesc = "-1|Failed" });
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GetBarCommlog", this.GetType().Name);
                lstbarcmdstbObj.Add(new BarCommandInProcess_SS { ErrorDesc = helper_repository.strinternalerror + "- GetBarCommlog" });
            }
            return lstbarcmdstbObj;
        }

        /// <summary>
        /// *Need to move to Resource Library -- */
        /// SMR - 08/20/2022 -- External Api service call to send bar commands
        /// </summary>
        /// <param name="strmainurl"></param>
        /// <param name="strcontlrurl"></param>
        /// <param name="objtobesnt"></param>
        /// <returns></returns>
        public Comretvalues ExtApicall(string strmainurl, string strcontlrurl, BarCmdStbWrprSrvc objtobesnt)
        {
            System.Net.Http.HttpClient client = new System.Net.Http.HttpClient();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            DataSet dst1 = new DataSet();
            //string strngurl = "http://localhost:5000";
            Comretvalues cmret = new();
            var ipparamlist1 = objtobesnt;
            JObject jsonVal = null;
            try
            {
                HttpResponseMessage response = client.PostAsJsonAsync(strmainurl + strcontlrurl, ipparamlist1).Result;
                //if (response.IsSuccessStatusCode)
                //{
                //    string json = response.Content.ReadAsStringAsync().Result.ToString();
                //    jsonVal = JObject.Parse(json) as JObject;
                //    cmret = jsonVal.ToObject<Comretvalues>();
                //    //cmret = bool.Parse(json);
                //    //if (cmret)
                //    //{
                //    //    udpadptr3.WriteToFile(DateTime.Now.ToLocalTime() + ": Command Sent to " + objtobesnt.BCS_IPAddrs, helper_repository.TracePath);
                //    //    objtobesnt.BCS_CmdSts = 1;
                //    //}
                //    //else
                //    //{
                //    //    udpadptr3.WriteToFile( DateTime.Now.ToLocalTime() + ": Command Did not send to " + objtobesnt.BCS_IPAddrs, helper_repository.TracePath);
                //    //    objtobesnt.BCS_CmdSts = 3;
                //    //}
                //    // UpdateCommandStatusAfterSend(objtobesnt);
                //}
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + " -  ExtApicall " + strcontlrurl, this.GetType().Name);
                //cmret.Comm_ErrorDesc= "-1 | ExtApicall | " + strcontlrurl;
            }
            return cmret;
        }

        /// <summary>
        /// SMR - 27/04/2023 -- Update the cache level static objects
        /// </summary>
        /// <returns></returns>
        public Comretvalues UpdateAllBarInfoAtCache()
        {
            Comretvalues LstCmrt = new();
            try
            {
                ExtApicallForCacheUpdt();
                LstCmrt = new Comretvalues { Comm_ErrorDesc = "0|Success" } ;

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - SendBarCommands", this.GetType().Name);
                LstCmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + " - SendBarCommands" };
            }
            return LstCmrt;
        }

        /// <summary>
        /// SMR - 27/04/2023 -- Update the cache level static objects
        /// </summary>
        /// <returns></returns>
        public Comretvalues ExtApicallForCacheUpdt()
        {
            System.Net.Http.HttpClient client = new System.Net.Http.HttpClient();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            DataSet dst1 = new DataSet();
            Comretvalues cmdObj = new();
            JObject jsonVal = null;
            var post = new object();
            try
            {
                HttpResponseMessage response = client.PostAsJsonAsync(helper_repository.serviceApiUrl + "/Home/UpdateAllBarVal", post).Result;
                if (response.IsSuccessStatusCode)
                {
                    string json = response.Content.ReadAsStringAsync().Result.ToString();
                    jsonVal = JObject.Parse(json) as JObject;
                    cmdObj = jsonVal.ToObject<Comretvalues>();
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + " -  ExtApicallForCacheUpdt ", this.GetType().Name);
                //cmret.Comm_ErrorDesc= "-1 | ExtApicall | " + strcontlrurl;
            }
            return cmdObj;
        }

        /// <summary>
        /// SMR - 27/04/2023 - Get Command Status for selected Token request from Api Srvc
        /// </summary>
        /// <param name="CmdObj"></param>
        /// <returns></returns>
        public List<BarCommandInProcess_SS> GetCommandStatus(BarCmdWrpr CmdObj)
        {
            List<BarCommandInProcess_SS> cmdObj = new();
            try
            {
                cmdObj = ExtApicallForCmdSts(helper_repository.serviceApiUrl, "/Home/GtCmdStatus", CmdObj);
            }
            catch(Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - GetCommandStatus", this.GetType().Name);
                cmdObj = new List<BarCommandInProcess_SS> { new BarCommandInProcess_SS { ErrorDesc = helper_repository.strinternalerror + " - GetCommandStatus" } };
            }
            return cmdObj;
        }

        /// <summary>
        /// SMR - 27/04/2023 - Get Command Status for selected Token request from Api Srvc
        /// </summary>
        /// <param name="strmainurl"></param>
        /// <param name="strcontlrurl"></param>
        /// <param name="objtobesnt"></param>
        /// <returns></returns>
        public List<BarCommandInProcess_SS> ExtApicallForCmdSts(string strmainurl, string strcontlrurl, BarCmdWrpr objtobesnt)
        {
            System.Net.Http.HttpClient client = new System.Net.Http.HttpClient();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            DataSet dst1 = new DataSet();
            List<BarCommandInProcess_SS> cmdObj = new();
            var ipparamlist1 = objtobesnt;
            JArray jsonVal = null;
            try
            {
                HttpResponseMessage response = client.PostAsJsonAsync(strmainurl + strcontlrurl, ipparamlist1).Result;
                if (response.IsSuccessStatusCode)
                {
                    string json = response.Content.ReadAsStringAsync().Result.ToString();
                    jsonVal = JArray.Parse(json) as JArray;
                    cmdObj = jsonVal.ToObject<List<BarCommandInProcess_SS>>();
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + " -  ExtApicallForCmdSts " + strcontlrurl, this.GetType().Name);
                //cmret.Comm_ErrorDesc= "-1 | ExtApicall | " + strcontlrurl;
            }
            return cmdObj;
        }

        public Comretvalues ExtApicallForHhuEvnts()
        {
            System.Net.Http.HttpClient client = new System.Net.Http.HttpClient();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            Comretvalues cmrt = new();
            DataSet dst1 = new DataSet();
            var ipparamlist1 = new Object();
            JObject jsonVal = null;
            try
            {
                HttpResponseMessage response = client.PostAsJsonAsync("http://localhost:5140" + "/Home/PrcssHhuEvnts", ipparamlist1).Result;
                //HttpResponseMessage response = client.PostAsJsonAsync(helper_repository.serviceApiUrl + "/Home/PrcssHhuEvnts", ipparamlist1).Result;
                if (response.IsSuccessStatusCode)
                {
                    string json = response.Content.ReadAsStringAsync().Result.ToString();
                    jsonVal = JObject.Parse(json) as JObject;
                    cmrt = jsonVal.ToObject<Comretvalues>();
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + " -  ExtApicallForHhuEvnts " + "/Home/PrcssHhuEvnts", this.GetType().Name);
                cmrt.Comm_ErrorDesc= "-1 | ExtApicallForHhuEvnts | " + "/Home/PrcssHhuEvnts";
            }
            return cmrt;
        }

        /// <summary>
        /// SMR - 09/09/2025 - Push the refill events to the refill adapter
        /// </summary>
        /// <param name="hhuObj"></param>
        /// <returns></returns>
        public Comretvalues ExtApicallForHhuSyncProcess(HHULogger hhuObj)
        {
            System.Net.Http.HttpClient client = new System.Net.Http.HttpClient();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            Comretvalues cmrt = new();
            DataSet dst1 = new DataSet();
            var ipparamlist1 = hhuObj;
            JObject jsonVal = null;
            try
            {
                HttpResponseMessage response = client.PostAsJsonAsync("http://localhost:5140" + "/Home/PrcssHhuRefillEvntsJSON", ipparamlist1).Result;
                //HttpResponseMessage response = client.PostAsJsonAsync(helper_repository.serviceApiUrl + "/Home/PrcssHhuRefillEvnts", ipparamlist1).Result;
                if (response.IsSuccessStatusCode)
                {
                    string json = response.Content.ReadAsStringAsync().Result.ToString();
                    jsonVal = JObject.Parse(json) as JObject;
                    cmrt = jsonVal.ToObject<Comretvalues>();
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + " -  ExtApicallForHhuSyncProcess " + "/Home/PrcssHhuRefillEvntsJSON", this.GetType().Name);
                cmrt.Comm_ErrorDesc = "-1 | ExtApicallForHhuSyncProcess | " + "/Home/PrcssHhuRefillEvntsJSON";
            }
            return cmrt;
        }

        //Process Refill events as soon as user clicks done
        public Comretvalues ExtApicallForHhuRefillEvnts(List<HhuEvents> pRefillEvents)
        {
            System.Net.Http.HttpClient client = new System.Net.Http.HttpClient();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            Comretvalues cmrt = new();
            DataSet dst1 = new DataSet();
            var ipparamlist1 = pRefillEvents;
            JObject jsonVal = null;
            try
            {
                HttpResponseMessage response = client.PostAsJsonAsync("http://localhost:5140" + "/Home/PrcssHhuRefillEvnts", ipparamlist1).Result;
                //HttpResponseMessage response = client.PostAsJsonAsync(helper_repository.serviceApiUrl + "/Home/PrcssHhuRefillEvnts", ipparamlist1).Result;
                if (response.IsSuccessStatusCode)
                {
                    string json = response.Content.ReadAsStringAsync().Result.ToString();
                    jsonVal = JObject.Parse(json) as JObject;
                    cmrt = jsonVal.ToObject<Comretvalues>();
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + " -  ExtApicallForHhuRefillEvnts " + "/Home/PrcssHhuRefillEvnts", this.GetType().Name);
                cmrt.Comm_ErrorDesc = "-1 | ExtApicallForHhuRefillEvnts | " + "/Home/PrcssHhuRefillEvnts";
            }
            return cmrt;
        }

        public Comretvalues ExtApicallForPmsStatusDown()
        {
            System.Net.Http.HttpClient client = new System.Net.Http.HttpClient();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            Comretvalues cmrt = new();
            DataSet dst1 = new DataSet();
            var ipparamlist1 = new Object();
            JObject jsonVal = null;
            try
            {
                HttpResponseMessage response = client.PostAsJsonAsync(helper_repository.pmsserviceApiUrl + "/PMSAdptr/CheckPmsStatus", ipparamlist1).Result;
                if (response.IsSuccessStatusCode)
                {
                    string json = response.Content.ReadAsStringAsync().Result.ToString();
                    jsonVal = JObject.Parse(json) as JObject;
                    cmrt = jsonVal.ToObject<Comretvalues>();
                }
                else if(response.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    cmrt.Comm_ErrorDesc = "-1|PMS Adapter link No data found";
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + " -  ExtApicallForPmsStatusDown " + "/PMSAdptr/CheckPmsStatus", this.GetType().Name);
                cmrt.Comm_ErrorDesc = "-1|PMS Adapter is offline";
            }
            return cmrt;
        }

        public Comretvalues ExtApicallToPmsRestart()
        {
            System.Net.Http.HttpClient client = new System.Net.Http.HttpClient();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            Comretvalues cmrt = new();
            DataSet dst1 = new DataSet();
            var ipparamlist1 = new Object();
            JObject jsonVal = null;
            try
            {
                HttpResponseMessage response = client.PostAsJsonAsync(helper_repository.pmsserviceApiUrl + "/PMSAdptr/PmsRestart", ipparamlist1).Result;
                if (response.IsSuccessStatusCode)
                {
                    string json = response.Content.ReadAsStringAsync().Result.ToString();
                    jsonVal = JObject.Parse(json) as JObject;
                    cmrt = jsonVal.ToObject<Comretvalues>();
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + " -  ExtApicallToPmsRestart " + "/PMSAdptr/PmsRestart", this.GetType().Name);
                cmrt.Comm_ErrorDesc = "-1|PMS Adapter service is unreachable";
            }
            return cmrt;
        }

        /// <summary>
        /// KRTK - 11/28/2023 - 1.1 - changed Comm_ErrorDesc in catch block for cmrt object to make it less confusing for users in Front-End.
        /// </summary>
        public Comretvalues ExtApicallToGetInnerState()
        {
            System.Net.Http.HttpClient client = new System.Net.Http.HttpClient();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            Comretvalues cmrt = new();
            DataSet dst1 = new DataSet();
            var ipparamlist1 = new Object();
            JObject jsonVal = null;
            try
            {
                HttpResponseMessage response = client.PostAsJsonAsync(helper_repository.pmsserviceApiUrl + "/PMSAdptr/CheckInnerState", ipparamlist1).Result;
                if (response.IsSuccessStatusCode)
                {
                    string json = response.Content.ReadAsStringAsync().Result.ToString();
                    jsonVal = JObject.Parse(json) as JObject;
                    cmrt = jsonVal.ToObject<Comretvalues>();
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + " -  ExtApicallToGetInnerState " + "/PMSAdptr/CheckInnerState", this.GetType().Name);
                cmrt.Comm_ErrorDesc = "-1|PMS Adapter service is unreachable";
            }
            return cmrt;
        }

        public Comretvalues ExtApicallToEnableOfflineMode()
        {
            System.Net.Http.HttpClient client = new System.Net.Http.HttpClient();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            Comretvalues cmrt = new();
            DataSet dst1 = new DataSet();
            var ipparamlist1 = new Object();
            JObject jsonVal = null;
            try
            {
                HttpResponseMessage response = client.PostAsJsonAsync(helper_repository.pmsserviceApiUrl + "/PMSAdptr/PmsEnableOfflineMode", ipparamlist1).Result;
                if (response.IsSuccessStatusCode)
                {
                    string json = response.Content.ReadAsStringAsync().Result.ToString();
                    jsonVal = JObject.Parse(json) as JObject;
                    cmrt = jsonVal.ToObject<Comretvalues>();
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    cmrt.Comm_ErrorDesc = "-1|PMS Adapter link No data found";
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + " -  ExtApicallToEnableOfflineMode " + "/PMSAdptr/PmsEnableOfflineMode", this.GetType().Name);
                cmrt.Comm_ErrorDesc = "-1|PMS Adapter service is unreachable";
            }
            return cmrt;
        }

        /// <summary>
        /// KRTK - 11/22/2023 - Gets alarm info for Front-end from BarCmdAPI
        /// </summary>
        /// <returns>List<AlarmReport></returns>
        public List<AlarmReport> ExtApicallForAlarmReports()
        {
            System.Net.Http.HttpClient client = new System.Net.Http.HttpClient();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            DataSet dst1 = new DataSet();
            List<AlarmReport> cmdObj = new();
            JArray jsonVal = null;
            var post = new object();
            try
            {
                //HttpResponseMessage response = client.PostAsJsonAsync(helper_repository.serviceApiUrl + "/Home/GetAlarmReports", post).Result;
                HttpResponseMessage response = client.PostAsJsonAsync("http://localhost:5150" + "/Home/GetAlarmReports", post).Result;
                if (response.IsSuccessStatusCode)
                {
                    string json = response.Content.ReadAsStringAsync().Result.ToString();
                    jsonVal = JArray.Parse(json) as JArray;
                    cmdObj = jsonVal.ToObject<List<AlarmReport>>();
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + " -  ExtApicallForAlarmReports ", this.GetType().Name);
                cmdObj = new() { new() { ErrorDesc = "-1 | ExtApicallForAlarmReports | " + "/Home/GetAlarmReports" } };
            }
            return cmdObj;
        }

        /// <summary>
        /// KRTK - 11/22/2023 - Deletes info of bars from given alarm reports from BarCmdAPI
        /// </summary>
        /// <returns>Comretvalues</returns>
        public Comretvalues ExtApicallToDelAlarmReports(List<AlarmReport> ar)
        {
            System.Net.Http.HttpClient client = new System.Net.Http.HttpClient();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            DataSet dst1 = new DataSet();
            Comretvalues cmrt = new();
            JObject jsonVal = null;
            try
            {
                //HttpResponseMessage response = client.PostAsJsonAsync(helper_repository.serviceApiUrl + "/Home/DelAlarmReports", ar).Result;
                HttpResponseMessage response = client.PostAsJsonAsync("http://localhost:5150" + "/Home/DelAlarmReports", ar).Result;
                if (response.IsSuccessStatusCode)
                {
                    string json = response.Content.ReadAsStringAsync().Result.ToString();
                    jsonVal = JObject.Parse(json) as JObject;
                    cmrt = jsonVal.ToObject<Comretvalues>();
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + " -  ExtApicallToDelAlarmReports ", this.GetType().Name);
                cmrt.Comm_ErrorDesc = "-1 | ExtApicallToDelAlarmReports | " + "/Home/DelAlarmReports";
            }
            return cmrt;
        }

        /// <summary>
        /// SMR - 01/18/2024 - Send external api call to api service to fire SetIrShelfSensitivity for respective bars
        /// </summary>
        /// <param name="ar"></param>
        /// <returns></returns>
        public Comretvalues ExtApicallToSetSensitivitySettings(List<BarModelLogicalPluginIrShelf> lstIRShlf)
        {
            System.Net.Http.HttpClient client = new System.Net.Http.HttpClient();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            DataSet dst1 = new DataSet();
            Comretvalues cmrt = new();
            JObject jsonVal = null;
            try
            {
                HttpResponseMessage response = client.PostAsJsonAsync(helper_repository.serviceApiUrl + "/Home/SvIRShlfSettingFrmBrMdl", lstIRShlf).Result;
                if (response.IsSuccessStatusCode)
                {
                    string json = response.Content.ReadAsStringAsync().Result.ToString();
                    jsonVal = JObject.Parse(json) as JObject;
                    cmrt = jsonVal.ToObject<Comretvalues>();
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + " -  SvIRShlfSettingFrmBrMdl ", this.GetType().Name);
                cmrt.Comm_ErrorDesc =  helper_repository.strinternalerror + "/Home/SvIRShlfSettingFrmBrMdl";
            }
            return cmrt;
        }

        /// <summary>
        /// SMR - 02/01/2024 - Send external api call to api service to fire vendtimeout and Lightlevel changes for respective bars
        /// </summary>
        /// <returns>List<AlarmReport></returns>
        public Comretvalues ExtApicallForLightLvlVendTimeChngs(BarOptions pObj)
        {
            System.Net.Http.HttpClient client = new System.Net.Http.HttpClient();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            DataSet dst1 = new DataSet();
            Comretvalues cmdObj = new();
            JObject jsonVal = null;
            var post = new object();
            try
            {
                HttpResponseMessage response = client.PostAsJsonAsync(helper_repository.serviceApiUrl + "/Home/SvBarOptionsForIrShelfDoor", pObj).Result;
                if (response.IsSuccessStatusCode)
                {
                    string json = response.Content.ReadAsStringAsync().Result.ToString();
                    jsonVal = JObject.Parse(json) as JObject;
                    cmdObj = jsonVal.ToObject<Comretvalues>();
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + " -  ExtApicallForLightLvlVendTimeChngs ", this.GetType().Name);
                cmdObj = new() { Comm_ErrorDesc = "-1 | ExtApicallForLightLvlVendTimeChngs | " + "/Home/SvBarOptionsForIrShelfDoor" } ;
            }
            return cmdObj;
        }

        /// <summary>
        /// KRTK - 09/17/2024 - Gets Backup files from alarm service
        /// </summary>
        /// <returns>List<string></returns>
        public List<string> ExtApicallToGetBackupFiles()
        {
            System.Net.Http.HttpClient client = new System.Net.Http.HttpClient();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            JObject jsonVal = null;
            List<string> bkups = new();
            var post = new object();
            try
            {
                HttpResponseMessage response = client.PostAsJsonAsync("http://localhost:5150" + "/Home/GetBackupFiles", post).Result;
                if (response.IsSuccessStatusCode)
                {
                    string json = response.Content.ReadAsStringAsync().Result.ToString();
                    bkups = JsonConvert.DeserializeObject<List<string>>(json);
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "|/Home/GetBackupFile", this.GetType().Name);
            }
            return bkups;
        }

        /// <summary>
        /// KRTK - 09/17/2024 - Restores a backup file
        /// </summary>
        /// <returns>Comretvalues</returns>
        public Comretvalues ExtApicallToRestoreBackup(Comretvalues cmrt)
        {
            System.Net.Http.HttpClient client = new System.Net.Http.HttpClient();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            // KRTK - 12/30/2024 - Added to wait for 5 minutes in case response is taking a long time
            client.Timeout = TimeSpan.FromMinutes(5);
            JObject jsonVal = null;
            try
            {
                HttpResponseMessage response = client.PostAsJsonAsync("http://localhost:5150" + "/Home/RestoreBackup", cmrt).Result;
                if (response.IsSuccessStatusCode)
                {
                    string json = response.Content.ReadAsStringAsync().Result.ToString();
                    jsonVal = JObject.Parse(json) as JObject;
                    cmrt = jsonVal.ToObject<Comretvalues>();
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + " -  ExtApicallToRestoreBackup", this.GetType().Name);
                cmrt = new() { Comm_ErrorDesc = "-1|ExtApicallToRestoreBackup|" + "/Home/RestoreBackup" };
            }
            return cmrt;
        }

        /// <summary>
        /// KRTK - 09/17/2024 - Deletes a backup file
        /// </summary>
        /// <returns>Comretvalues</returns>
        public Comretvalues ExtApicallToDeleteBackup(Comretvalues cmrt)
        {
            System.Net.Http.HttpClient client = new System.Net.Http.HttpClient();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            JObject jsonVal = null;
            try
            {
                HttpResponseMessage response = client.PostAsJsonAsync("http://localhost:5150" + "/Home/DeleteBackup", cmrt).Result;
                if (response.IsSuccessStatusCode)
                {
                    string json = response.Content.ReadAsStringAsync().Result.ToString();
                    jsonVal = JObject.Parse(json) as JObject;
                    cmrt = jsonVal.ToObject<Comretvalues>();
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + " -  ExtApicallToDeleteBackupp", this.GetType().Name);
                cmrt = new() { Comm_ErrorDesc = "-1|ExtApicallToDeleteBackupp|" + "/Home/DeleteBackup" };
            }
            return cmrt;
        }

        /// <summary>
        /// KRTK - 09/18/2024 -- Update the cache level static objects in alarm service
        /// </summary>
        /// <returns>Comretvalues</returns>
        public Comretvalues ExtApicallForAlrmSrvcUpdt()
        {
            System.Net.Http.HttpClient client = new System.Net.Http.HttpClient();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            DataSet dst1 = new DataSet();
            Comretvalues cmdObj = new();
            JObject jsonVal = null;
            var post = new object();
            try
            {
                HttpResponseMessage response = client.PostAsJsonAsync("http://localhost:5150" + "/Home/UpdateAlarmService", post).Result;
                if (response.IsSuccessStatusCode)
                {
                    string json = response.Content.ReadAsStringAsync().Result.ToString();
                    jsonVal = JObject.Parse(json) as JObject;
                    cmdObj = jsonVal.ToObject<Comretvalues>();
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + " -  ExtApicallForAlrmSrvcUpdt ", this.GetType().Name);
                cmdObj = new() { Comm_ErrorDesc = "-1|ExtApicallForAlrmSrvcUpdt|" + "/Home/UpdateAlarmService" };
            }
            return cmdObj;
        }

        /// <summary>
        /// KRTK - 01/15/2025 - Updates global options in refill adapter
        /// </summary>
        /// <returns></returns>
        public Comretvalues ExtApicallForCacheUpdtRfl()
        {
            System.Net.Http.HttpClient client = new System.Net.Http.HttpClient();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            DataSet dst1 = new DataSet();
            Comretvalues cmdObj = new();
            JObject jsonVal = null;
            var post = new object();
            try
            {
                HttpResponseMessage response = client.PostAsJsonAsync(helper_repository.rfladapterserviceApiUrl + "/Home/UpdateGblOptns", post).Result;
                if (response.IsSuccessStatusCode)
                {
                    string json = response.Content.ReadAsStringAsync().Result.ToString();
                    jsonVal = JObject.Parse(json) as JObject;
                    cmdObj = jsonVal.ToObject<Comretvalues>();
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + " -  ExtApicallForCacheUpdtRfl ", this.GetType().Name);
                //cmret.Comm_ErrorDesc= "-1 | ExtApicall | " + strcontlrurl;
            }
            return cmdObj;
        }

        /// <summary>
        /// KRTK - 01/27/2025 - Sends external api call to BarCmdAPI service to fire Set Wi-Fi Configuration command to all bars
        /// </summary>
        /// <returns>Comretvalues</returns>
        public Comretvalues ExtApicallForSetWiFiConfig(BarOptions pObj)
        {
            System.Net.Http.HttpClient client = new System.Net.Http.HttpClient();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            DataSet dst1 = new DataSet();
            Comretvalues cmdObj = new();
            JObject jsonVal = null;
            var post = new object();
            try
            {
                HttpResponseMessage response = client.PostAsJsonAsync(helper_repository.serviceApiUrl + "/Home/SetWiFiConfigToAllBars", pObj).Result;
                if (response.IsSuccessStatusCode)
                {
                    string json = response.Content.ReadAsStringAsync().Result.ToString();
                    jsonVal = JObject.Parse(json) as JObject;
                    cmdObj = jsonVal.ToObject<Comretvalues>();
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + " -  ExtApicallForSetWiFiConfig ", this.GetType().Name);
                cmdObj = new() { Comm_ErrorDesc = "-1 | ExtApicallForSetWiFiConfig | " + "/Home/SetWiFiConfigToAllBars" };
            }
            return cmdObj;
        }

        /// <summary>
        /// KRTK - 02/11/2025 - Sends external api call to BarCmdAPI service to fire Set Params command to all Zigbee bars
        /// </summary>
        /// <returns>Comretvalues</returns>
        public Comretvalues ExtApicallForSetZigbeeParams(ZigbeeParams pObj)
        {
            System.Net.Http.HttpClient client = new System.Net.Http.HttpClient();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            DataSet dst1 = new DataSet();
            Comretvalues cmdObj = new();
            JObject jsonVal = null;
            var post = new object();
            try
            {
                HttpResponseMessage response = client.PostAsJsonAsync(helper_repository.serviceApiUrl + "/Home/SetZigbeeParamsToAllBars", pObj).Result;
                if (response.IsSuccessStatusCode)
                {
                    string json = response.Content.ReadAsStringAsync().Result.ToString();
                    jsonVal = JObject.Parse(json) as JObject;
                    cmdObj = jsonVal.ToObject<Comretvalues>();
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + " -  ExtApicallForSetZigbeeParams ", this.GetType().Name);
                cmdObj = new() { Comm_ErrorDesc = "-1 | ExtApicallForSetZigbeeParams | " + "/Home/SetZigbeeParamsToAllBars" };
            }
            return cmdObj;
        }

        /// <summary>
        /// KRTK - 03/11/2025 - Sends external api call to BarCmdAPI service to fire Set Server Link command to bars
        /// </summary>
        /// <returns>Comretvalues</returns>
        public Comretvalues ExtApicallForSetServerLink(ServerLink pObj)
        {
            System.Net.Http.HttpClient client = new System.Net.Http.HttpClient();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            DataSet dst1 = new DataSet();
            Comretvalues cmdObj = new();
            JObject jsonVal = null;
            var post = new object();
            try
            {
                HttpResponseMessage response = client.PostAsJsonAsync(helper_repository.serviceApiUrl + "/Home/SetServerLinkToBars", pObj).Result;
                if (response.IsSuccessStatusCode)
                {
                    string json = response.Content.ReadAsStringAsync().Result.ToString();
                    jsonVal = JObject.Parse(json) as JObject;
                    cmdObj = jsonVal.ToObject<Comretvalues>();
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + " -  ExtApicallForSetServerLink ", this.GetType().Name);
                cmdObj = new() { Comm_ErrorDesc = "-1 | ExtApicallForSetServerLink | " + "/Home/SetServerLinkToBars" };
            }
            return cmdObj;
        }


        /// <summary>
        /// Madhu - 08/oct/2025  -- Gets Data from barstatuslkup table
        /// </summary>
        /// <returns>List<BarStatusLkUp></returns>
        public List<BarStatusLkUp> GetBarStatusLp()
        {
            List<BarStatusLkUp> lstbrstlpObj = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            MySqlCommand cmddb = new();
            try
            {
                dst1 = db1.DBTransact("S5NTP.GetBarStatusLkUp", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        lstbrstlpObj = GetBarStatusLpInfo(dst1.Tables[0]);
                    }
                    else
                    {
                        lstbrstlpObj.Add(new BarStatusLkUp { ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() });
                    }
                }
                else
                {
                    lstbrstlpObj.Add(new BarStatusLkUp { ErrorDesc = "-1|No Data" });
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GetBarStatusLp", this.GetType().Name);
                lstbrstlpObj.Add(new BarStatusLkUp { ErrorDesc = helper_repository.strinternalerror + "- GetBarStatusLp" });
            }
            return lstbrstlpObj;
        }


        /// <summary>
        /// Madhu - 08/oct/2025 -- Bind the data received from barstatuslkup table
        /// </summary>
        /// <param name="dt"></param>
        /// <returns>List<BarStatusLkUp></returns>
        private List<BarStatusLkUp> GetBarStatusLpInfo(DataTable dt)
        {
            List<BarStatusLkUp> lstbrstlp = new();
            if (dt.Rows.Count > 0)
            {
                if (dt.Rows[0][0].ToString() == "0")
                {
                    lstbrstlp = (from rw in dt.AsEnumerable()
                                   select new BarStatusLkUp
                                   {
                                       BSLKID = Convert.ToInt32(rw["BSLKID"]),
                                       BSLK_Prpty = helper_repository.CheckForDBNull(rw["BSLK_Prpty"]) ? Convert.ToString(rw["BSLK_Prpty"]) : "",
                                       BSLK_Unts = helper_repository.CheckForDBNull(rw["BSLK_Unts"]) ? Convert.ToString(rw["BSLK_Unts"]) : "",
                                       BSLK_Desc = helper_repository.CheckForDBNull(rw["BSLK_Desc"]) ? Convert.ToString(rw["BSLK_Desc"]) : "",
                                       BSLK_Frmt = helper_repository.CheckForDBNull(rw["BSLK_Frmt"]) ? Convert.ToString(rw["BSLK_Frmt"]) : "",
                                       ErrorDesc = "0|Success"
                                   }).ToList();
                }
            }
            return lstbrstlp;
        }


        /// <summary>
        /// KRTK - 10/16/2025 - Gets no of Get Bar Status commands in outgoing queue
        /// </summary>
        /// <returns>Comretvales</returns>
        public Comretvalues ExtApicallForBarStsPndg()
        {
            System.Net.Http.HttpClient client = new System.Net.Http.HttpClient();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            DataSet dst1 = new DataSet();
            Comretvalues cmrt = new();
            var ipparamlist1 = new object();
            JObject jsonVal = null;
            try
            {
                HttpResponseMessage response = client.PostAsJsonAsync(helper_repository.serviceApiUrl + "/Home/GtBarStsPndg", ipparamlist1).Result;
                if (response.IsSuccessStatusCode)
                {
                    string json = response.Content.ReadAsStringAsync().Result.ToString();
                    jsonVal = JObject.Parse(json) as JObject;
                    cmrt = jsonVal.ToObject<Comretvalues>();
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + " -  ExtApicallForBarStsPndg " + "/Home/GtBarStsPndg", this.GetType().Name);
                //cmrt.Comm_ErrorDesc = helper_repository.strinternalerror;
                // KRTK - 12/11/2025 - Sending 0 if there is an exception
                cmrt.Comm_ErrorDesc = "0";
            }
            return cmrt;
        }
    }
}
