using MySql.Data.MySqlClient;
using NTPS5.BsnsOps.Model;
using S5NTP.DBManagement;
using S5NTP.ErrorPublisher;
//using Newtonsoft.Json.Linq;
using S5NTP.MySQLCmdPrms;
using System.Data;
using System.Text;
using S5NTP.ResourcesBsnsOps;

namespace ReportsBsnsOps
{
    public class PmsReportsOps : MySQLCmdRet
    {
        private ApplicationDefaults _appDflts;
        public PmsReportsOps(ApplicationDefaults applicationDefaults)
        {
            _appDflts = applicationDefaults;
        }

        /// <summary>
        /// KRTK - 13/06/2023 - Gets Pms status screen stats
        /// </summary>
        /// <returns>
        /// PmsStatusScreen object
        /// </returns>
        public PmsStatusScreen GtPmsScrnStsRprt()
        {
            PmsStatusScreen pss = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            try
            {

                dst1 = db1.DBTransact("S5NTP.GetPmsStatusScreen", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        pss = GtPmsScrnStsRprtDt(dst1);
                    }
                    else
                    {
                        pss = new PmsStatusScreen { ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() };
                    }
                }
                else
                {
                    pss = new PmsStatusScreen { ErrorDesc = "-1|Failed" };
                }
            }
            catch (Exception execp)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(execp, "Internal Server Error - GtPmsScrnStsRprt", this.GetType().Name);
                pss = new PmsStatusScreen { ErrorDesc = "-1 | Internal Server Error - GtPmsScrnStsRprt" };
            }

            return pss;
        }

        /// <summary>
        /// KRTK - 13/06/2023 - Creates PmsStatusScreen object from DataSet
        /// KRTK - 11/24/2023 - 1.1 - Added CrntTrnsfrNum
        /// KRTK - 12/07/2023 - 1.2 - Picking CrntTrnsfrNum from DB
        /// </summary>
        /// <returns>
        /// PmsStatusScreen object
        /// </returns>
        private PmsStatusScreen GtPmsScrnStsRprtDt(DataSet dst1)
        {
            PmsStatusScreen pps = new();
            if (dst1.Tables[0].Rows[0][0].ToString() == "0")
            {
                pps.LastPmsMsg = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["@LstPmsMsg"]) ? Convert.ToDateTime(dst1.Tables[0].Rows[0]["@LstPmsMsg"]) : helper_repository.datetimedefault();
                pps.LastBsMsg = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["@LstBsMsg"]) ? Convert.ToDateTime(dst1.Tables[0].Rows[0]["@LstBsMsg"]) : helper_repository.datetimedefault();
                pps.LastSaleDt = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["@LstSlDt"]) ? Convert.ToDateTime(dst1.Tables[0].Rows[0]["@LstSlDt"]) : helper_repository.datetimedefault();
                pps.LastOcclusionSaleDt = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["@LstOccDt"]) ? Convert.ToDateTime(dst1.Tables[0].Rows[0]["@LstOccDt"]) : helper_repository.datetimedefault();
                pps.LstMcsChk = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["@LstMcsChk"]) ? Convert.ToInt32(dst1.Tables[0].Rows[0]["@LstMcsChk"]) : 0;
                pps.LstOccMcsChk = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["@LstOccMcsChk"]) ? Convert.ToInt32(dst1.Tables[0].Rows[0]["@LstOccMcsChk"]) : 0;
                //pps.NoOfErrors = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["NoOfErrors"]) ? Convert.ToInt32(dst1.Tables[0].Rows[0]["NoOfErrors"]) : 0;
                //pps.CurrentPmsAlarms = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["CurrentPmsAlarms"]) ? Convert.ToInt32(dst1.Tables[0].Rows[0]["CurrentPmsAlarms"]) : 0;
                pps.LtstSaleMckChk = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["@LtstSaleMcsChk"]) ? Convert.ToInt32(dst1.Tables[0].Rows[0]["@LtstSaleMcsChk"]) : 0;
                pps.CrntTrnsfrNum = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["@CrntTrnsfrNum"]) ? Convert.ToInt32(dst1.Tables[0].Rows[0]["@CrntTrnsfrNum"]) : 0;
                pps.ErrorDesc = "0|Success";

            }
            return pps;
        }

        /// <summary>
        /// KRTK - 10/11/2023 - Sets new transfer number for PMS Adapter
        /// </summary>
        /// <returns>
        /// Comretvalues object
        /// </returns>
        public Comretvalues StNewTrnsfrNmbr(PmsStatusScreen pss)
        {
            Comretvalues cmrt = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar1 = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            try
            {
                if ((pss.NewTrnsfrNum <= pss.LtstSaleMckChk && pss.NewTrnsfrNum > 0 && pss.NewTrnsfrNum < pss.CrntTrnsfrNum && pss.CrntTrnsfrNum > pss.LtstSaleMckChk) || (pss.NewTrnsfrNum > pss.CrntTrnsfrNum && pss.CrntTrnsfrNum < pss.LtstSaleMckChk))// && pss.NewTrnsfrNum <= 99999)
                {
                    dictionputassvar1.Add("int_McsChk", (int)DataTypeId.Int);

                    strbuild.Append("1" + helper_repository.colsep + pss.NewTrnsfrNum);

                    cmddb = ReturnSqlCmdwithparams(dictionputassvar1, strbuild.ToString());

                    dst1 = db1.DBTransact("S5NTP.SaleNewTransfer_Updt", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

                    if (dst1.Tables[0].Rows.Count > 0)
                    {
                        cmrt = new Comretvalues { Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() };
                    }
                    else
                    {
                        cmrt = new Comretvalues { Comm_ErrorDesc = "-1|Failed" };
                    }
                }
                else
                    cmrt.Comm_ErrorDesc = "-1|Transfer number doesn't fall within the range";
            }
            catch (Exception execp)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(execp, "Internal Server Error - StNewTrnsfrNmbr", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = "-1|Internal Server Error - StNewTrnsfrNmbr" };
            }

            return cmrt;
        }
    }
}
