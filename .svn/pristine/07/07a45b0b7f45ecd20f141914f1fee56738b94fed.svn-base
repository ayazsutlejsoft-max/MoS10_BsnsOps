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
    public class BarCommandOps : MySQLCmdRet
    {
        public ApplicationDefaults _appDflts;
        public BarCommandOps(ApplicationDefaults applicationDefaults)
        {
            _appDflts = applicationDefaults;
        }

        /// <summary>
        /// Sample temp method to save all bar commands/reply from stub/listener into DB
        /// </summary>
        /// <param name="CmdObj">BarCommandStub</param>
        /// <returns>
        /// Comretvalues -- Flag -- success (0), fail (-1)
        /// </returns>
        public Comretvalues SaveAllBarCommands(BarCommandStub CmdObj)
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
                dictionputassvar.Add("ty_BCS_ReadSts", (int)DataTypeId.Int);
                dictionputassvar.Add("var_BCS_Guid", (int)DataTypeId.VarChar); 

                strbuild.Append("1" + helper_repository.colsep + CmdObj.BCS_Requstor + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + CmdObj.BCS_CmdType + helper_repository.colsep);
                strbuild.Append("3" + helper_repository.colsep + CmdObj.BCS_SeqN + helper_repository.colsep);
                strbuild.Append("4" + helper_repository.colsep + CmdObj.BCS_CmdObj + helper_repository.colsep);
                strbuild.Append("5" + helper_repository.colsep + CmdObj.BCS_CmdStr + helper_repository.colsep);
                strbuild.Append("6" + helper_repository.colsep + CmdObj.BCS_Session + helper_repository.colsep);
                strbuild.Append("7" + helper_repository.colsep + CmdObj.BCS_ReadSts + helper_repository.colsep);
                strbuild.Append("8" + helper_repository.colsep + CmdObj.BCS_Guid);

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
        /// RD - 11/07/2022 - Get bar command log data
        /// </summary>
        /// <param name="barcmdstbObj">Room</param>
        /// <returns>
        /// Room - Detailed Room info with PMS, Refill, Bar, Menu
        /// </returns>
        public List<BarCommandStub> GetBarCommlog()
        {
            List<BarCommandStub> lstbarcmdstbObj = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            MySqlCommand cmddb = new();
            try
            {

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
                        lstbarcmdstbObj.Add(new BarCommandStub { ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() });
                    }
                }
                else
                {
                    lstbarcmdstbObj.Add(new BarCommandStub { ErrorDesc = "-1|Failed" } );
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GetBarCommlog", this.GetType().Name);
                lstbarcmdstbObj.Add(new BarCommandStub { ErrorDesc = helper_repository.strinternalerror + "- GetBarCommlog" });
            }
            return lstbarcmdstbObj;
        }


        /// <summary>
        /// Get all Bar command log to be reviewed later and get lastest data
        /// </summary>
        /// <param name="dst1">DataSet</param>
        /// <returns>
        /// Bar Command log - Get Bar command log
        /// </returns>
        private List<BarCommandStub> GetBarCommInfo(DataTable dt)
        {
            //Bar Comm stub
            List<BarCommandStub> lstbrcmdstb = new();
            if (dt.Rows.Count > 0)
            {
                if (dt.Rows[0][0].ToString() == "0")
                {
                    lstbrcmdstb = (from rw in dt.AsEnumerable()
                                   select new BarCommandStub
                                   {
                                       BCSID = Convert.ToInt32(rw["BCSID"]),
                                       BCS_Requstor = helper_repository.CheckForDBNull(rw["BCS_Requstor"]) ? Convert.ToString(rw["BCS_Requstor"]) : "",
                                       BCS_CmdType = helper_repository.CheckForDBNull(rw["BCS_CmdType"]) ? Convert.ToString(rw["BCS_CmdType"]) : "",
                                       BCS_SeqN = helper_repository.CheckForDBNull(rw["BCS_SeqN"]) ? Convert.ToInt32(rw["BCS_SeqN"]) : 0,
                                       BCS_CmdObj = helper_repository.CheckForDBNull(rw["BCS_CmdObj"]) ? Convert.ToString(rw["BCS_CmdObj"]) : "0",
                                       BCS_CmdStr = helper_repository.CheckForDBNull(rw["BCS_CmdStr"]) ? Convert.ToString(rw["BCS_CmdStr"]) : "0",
                                       BCS_Session = helper_repository.CheckForDBNull(rw["BCS_Session"]) ? Convert.ToString(rw["BCS_Session"]) : "0",
                                       BCS_ReadSts = (byte)(helper_repository.CheckForDBNull(rw["BCS_ReadSts"]) ? Convert.ToByte(rw["BCS_ReadSts"]) : 0),
                                       BCS_Guid = helper_repository.CheckForDBNull(rw["BCS_Guid"]) ? Convert.ToString(rw["BCS_Guid"]) : "",
                                       BCS_CrntStmp = helper_repository.CheckForDBNull(rw["BCS_CrntStmp"]) ? Convert.ToDateTime(rw["BCS_CrntStmp"]) : helper_repository.datetimedefault(),
                                       ErrorDesc = "0|Success"
                                   }).ToList();
                }
            }
            return lstbrcmdstb;
        }
    }
}
