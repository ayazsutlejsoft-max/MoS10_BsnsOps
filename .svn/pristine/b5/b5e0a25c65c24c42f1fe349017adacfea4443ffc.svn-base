using MySql.Data.MySqlClient;
using NTPS5.BsnsOps.Model;
using NTPS5.BsnsOps.Model.Events;
using S5NTP.DBManagement;
using S5NTP.ErrorPublisher;
using S5NTP.MySQLCmdPrms;
using S5NTP.ResourcesBsnsOps;
using System.Data;
using System.Text;

namespace NTPS5.BsnsOps.BarEventsOps
{
    public class ZigbeeBarOps : MySQLCmdRet
    {
        private ApplicationDefaults _appDflts;
        public ZigbeeBarOps(ApplicationDefaults applicationDefaults)
        {
            _appDflts = applicationDefaults;
        }

        /// <summary>
        /// Retrieves the Zigbee configuration for a specific bar using its BarId. It communicates with the database by calling a stored procedure (S5NTP.GetZigbeeConfig) and processes the results to populate a ZigbeeConfig object.
        /// </summary>
        /// <param name="pBarId"> The unique identifier for the bar whose configuration is being fetched. </param>
        /// <returns>ZigbeeConfig: Returns a ZigbeeConfig object containing the configuration details or an error message if the retrieval fails.</returns>
        /// <exception cref="Exception">If an exception occurs (e.g., a database connection issue or query execution problem), the exception is caught in the catch block. The exception details are logged using S5NTPErrorPublisher, and the ErrorDesc is set to "-1 | Internal Server Error - GetZigbeeBarConfig".</exception>
        public ZigbeeConfig GetZigbeeBarConfig(string pBarId)
        {
            ZigbeeConfig rBar = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            try
            {
                dictionputassvar.Add("var_BarId", (int)DataTypeId.Int);

                strbuild.Append("1" + helper_repository.colsep + pBarId);


                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.GetZigbeeConfig", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

                if (dst1.Tables.Count > 0)
                {
                    if (dst1.Tables[0].Rows.Count > 0)
                    {
                        if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                        {
                            rBar = new ZigbeeConfig
                            {
                                ZC_BarId = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["ZC_BarId"]) ? Convert.ToString(dst1.Tables[0].Rows[0]["ZC_BarId"]) : "",
                                ZC_DstRm = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["ZC_DstRm"]) ? Convert.ToString(dst1.Tables[0].Rows[0]["ZC_DstRm"]) : "",
                                ZC_DstAddr = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["ZC_DstAddr"]) ? Convert.ToString(dst1.Tables[0].Rows[0]["ZC_DstAddr"]) : "",
                                ErrorDesc = "0|Success"
                            };
                        }
                        else
                        {
                            rBar = new ZigbeeConfig { ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() };
                        }
                    }
                    else
                    {
                        rBar = new ZigbeeConfig { ErrorDesc = "-1|Failed" };

                    }
                }
                else
                {
                    rBar = new ZigbeeConfig { ErrorDesc = "-1|Failed" };
                }

            }
            catch (Exception execp)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(execp, "Internal Server Error - GetZigbeeBarConfig", this.GetType().Name);
                rBar = new ZigbeeConfig { ErrorDesc = "-1 | Internal Server Error - GetZigbeeBarConfig" };
            }

            return rBar;

        }
    }
}
