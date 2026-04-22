using MySql.Data.MySqlClient;
using NTPS5.BsnsOps.Model;
using NTPS5.BsnsOps.Model.Events;
using NTPS5.Security;
using S5NTP.BarCommandBsnsOps;
using S5NTP.DBManagement;
using S5NTP.ErrorPublisher;
using S5NTP.MySQLCmdPrms;
using S5NTP.ResourcesBsnsOps;
using System.Data;
using System.Management;
using System.IO.Ports;
using System.Net;
using System.Text;
using MySQLCmdRet = S5NTP.MySQLCmdPrms.MySQLCmdRet;

namespace ConfigurationBsnsOps
{
    public class ConfigurationOps : MySQLCmdRet
    {
        private ApplicationDefaults _appDflts;
        private BarCommandOps brcmdOps;
        public ConfigurationOps(ApplicationDefaults applicationDefaults)
        {
            _appDflts = applicationDefaults;
            brcmdOps = new(_appDflts);
        }

        /// <summary>
        /// ADH -- 11/04/2022 - Save Addresses Info 
        /// </summary>
        /// <param name="adr">Addresses</param>
        /// <returns>
        /// Comretvalues -- Flag -- success (id), fail (-1)
        /// </returns>
        public Comretvalues Addresses_Save(Addresses adr)
        {
            Comretvalues cmrt = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
             MySqlCommand cmddb = new();

            try
            {
                //dictionputassvar.Add("intadrid", (int)DataTypeId.Int);
                dictionputassvar.Add("var_adr_htlname", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_adr_prnthdr", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_adr_paprsz", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_adr_addrss", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_adr_tlephn", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_adr_fx", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_adr_mdem", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_adr_cntct", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_adr_email", (int)DataTypeId.VarChar);

                //strbuild.Append("1" + helper_repository.colsep + adr.ADRID + helper_repository.colsep);
                strbuild.Append("1" + helper_repository.colsep + adr.ADR_HtlName + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + adr.ADR_PrntHdr + helper_repository.colsep);
                strbuild.Append("3" + helper_repository.colsep + adr.ADR_PaprSz + helper_repository.colsep);
                strbuild.Append("4" + helper_repository.colsep + adr.ADR_Address + helper_repository.colsep);
                strbuild.Append("5" + helper_repository.colsep + adr.ADR_TlePhn + helper_repository.colsep);
                strbuild.Append("6" + helper_repository.colsep + adr.ADR_Fx + helper_repository.colsep);
                strbuild.Append("7" + helper_repository.colsep + adr.ADR_Mdem + helper_repository.colsep);
                strbuild.Append("8" + helper_repository.colsep + adr.ADR_Cntct + helper_repository.colsep);
                strbuild.Append("9" + helper_repository.colsep + adr.ADR_Email);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.Addresses_Save", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);

                if (dst1.Tables[0].Rows.Count > 0)
                {
                    cmrt = new Comretvalues { Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() };
                    //SMR - 27/04/2023 - On Every Address Save -- Update the cache which contains Hotel Info
                    Task.Factory.StartNew(() =>
                    {
                        brcmdOps.UpdateAllBarInfoAtCache();
                        brcmdOps.ExtApicallForAlrmSrvcUpdt();
                        // KRTK - 01/15/2025 - Added to update global options in refill adapter
                        brcmdOps.ExtApicallForCacheUpdtRfl();
                        Thread.Yield();
                    }, TaskCreationOptions.PreferFairness);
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
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- Addresses_Save", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- Addresses_Save" };
            }
            return cmrt;




        }


        /// <summary>
        /// ADH -- 16/04/2024 -License_Update 
        /// </summary>
        /// <param name="adr">Addresses</param>
        /// <returns>
        /// Comretvalues -- Flag -- success (id), fail (-1)
        /// </returns>
        public Comretvalues License_Update(Addresses adr)
        {
            Comretvalues cmrt = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
             MySqlCommand cmddb = new();

            try
            {
                //dictionputassvar.Add("intadrid", (int)DataTypeId.Int);
                dictionputassvar.Add("var_key", (int)DataTypeId.VarChar);

                //strbuild.Append("1" + helper_repository.colsep + adr.ADRID + helper_repository.colsep);
                strbuild.Append("1" + helper_repository.colsep + adr.ADR_Key);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.Addresses_LS_Updt", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);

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
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- License_Update", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- License_Update" };
            }
            return cmrt;


        }

        /// <summary>
        /// ADH -- 11/04/2022 -- Get Individual Addresses By ID
        /// <param name="adr">Addresses</param>
        /// </summary>
        /// <returns>
        /// Addresses - -- Flag -- success (id), fail (-1)
        /// </returns>
        public Addresses Get_AddressesDtls()
        {

             MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            Stocking stocking = new();
            Addresses adr = new();
            try
            {
                //dictionputassvar.Add("intadrid", (int)DataTypeId.Int);
                //strbuild.Append("1" + helper_repository.colsep + adr.ADRID);

                //cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.GetAddressesDtls", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);

                if (dst1.Tables[0].Rows.Count > 0)
                {

                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        adr = GetAddressesDetails(dst1.Tables[0]);
                    }
                    else
                    {
                        adr.ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString();
                    }
                }
                else
                {
                    adr.ErrorDesc = "-1|Save Failed";
                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - Get_AddressesDtls()", this.GetType().Name);
                adr.ErrorDesc = helper_repository.strinternalerror + " - Get_AddressesDtls() ";
            }
            return adr;
        }

        /// <summary>
        /// Get Addressess Details from dataset
        /// KRTK - 16/01/2023 - Get Address details from datatable
        /// </summary>
        /// <param name="dst1"></param>
        /// <returns></returns>
        private Addresses GetAddressesDetails(DataTable dst1)
        {
            Addresses adr = new();
            if (dst1.Rows[0][0].ToString() == "0")
            {
                adr.ADRID = helper_repository.CheckForDBNull(dst1.Rows[0]["ADRID"]) ? Convert.ToInt32(dst1.Rows[0]["ADRID"]) : 0;
                adr.ADR_HtlName = helper_repository.CheckForDBNull(dst1.Rows[0]["ADR_HtlName"]) ? Convert.ToString(dst1.Rows[0]["ADR_HtlName"]) : "";
                adr.ADR_PrntHdr = helper_repository.CheckForDBNull(dst1.Rows[0]["ADR_PrntHdr"]) ? Convert.ToString(dst1.Rows[0]["ADR_PrntHdr"]) : "";
                adr.ADR_PaprSz = helper_repository.CheckForDBNull(dst1.Rows[0]["ADR_PaprSz"]) ? Convert.ToString(dst1.Rows[0]["ADR_PaprSz"]) : "";
                adr.ADR_Address = helper_repository.CheckForDBNull(dst1.Rows[0]["ADR_Address"]) ? Convert.ToString(dst1.Rows[0]["ADR_Address"]) : "";
                adr.ADR_TlePhn = helper_repository.CheckForDBNull(dst1.Rows[0]["ADR_TlePhn"]) ? Convert.ToString(dst1.Rows[0]["ADR_TlePhn"]) : "";
                adr.ADR_Fx = helper_repository.CheckForDBNull(dst1.Rows[0]["ADR_Fx"]) ? Convert.ToString(dst1.Rows[0]["ADR_Fx"]) : "";
                adr.ADR_Mdem = helper_repository.CheckForDBNull(dst1.Rows[0]["ADR_Mdem"]) ? Convert.ToString(dst1.Rows[0]["ADR_Mdem"]) : "";
                adr.ADR_Cntct = helper_repository.CheckForDBNull(dst1.Rows[0]["ADR_Cntct"]) ? Convert.ToString(dst1.Rows[0]["ADR_Cntct"]) : "";
                adr.ADR_Email = helper_repository.CheckForDBNull(dst1.Rows[0]["ADR_Email"]) ? Convert.ToString(dst1.Rows[0]["ADR_Email"]) : "";
                adr.ErrorDesc = "0|Success";

            }
            return adr;
        }

        /// <summary>
        /// ADH -- 13/04/2022 -- Saves Global Option info
        /// Anl -- 06/09/2022 -- added DualBar option
        /// KRTK - 02/18/2025 - Added GlbOpn_Zigbee
        /// </summary>
        /// <param name="glb">List[GlobalOption]</param>
        /// <returns>
        /// Comretvalues - Saves Global Option info
        /// </returns>
        public Comretvalues GlobalOption_Save(List<GlobalOption> glb)
        {
             MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            Comretvalues cmrt = new();
            string[] arrstrbuld;
            string[] arrspname;
            int intCount = 0;
            MySqlCommand[] arrtcmddb;
            try
            {


                List<string> strlistholder = new List<string>();

                arrstrbuld = new string[glb.Count];
                arrspname = new string[glb.Count];
                arrtcmddb = new MySqlCommand[glb.Count];

                //dictionputassvar.Add("intGlbOpnID", (int)DataTypeId.Int);
                dictionputassvar.Add("int_GlbOpn_DfultGst", (int)DataTypeId.Int);
                dictionputassvar.Add("tyint_GlbOpn_LckOnStndBy", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("tyint_GlbOpn_UseAccessLcks", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("tyint_GlbOpn_AllwnceMsgFrmPms", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("tyint_GlbOpn_PmsPrcIncludeTx", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("tyint_GlbOpn_SndOcclnMsgToPms", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("tyint_GlbOpn_HideTabs", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("tyint_GlbOpn_ShwPopsUps", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("tyint_GlbOpn_SlesPrcIncldTx", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("tyint_GlbOpn_SndTotlSleToPms", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("tyint_GlbOpn_SfeSleChrgBySty", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("tyint_GlbOpn_ScrtyLckOnChkn", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("var_GlbOpn_Curr", (int)DataTypeId.VarChar);
                dictionputassvar.Add("dec_GlbOpn_CurDc", (int)DataTypeId.Decimal);
                dictionputassvar.Add("int_GlbOpn_MxmumTmBtwnRfl", (int)DataTypeId.Int);
                dictionputassvar.Add("tyint_GlbOpn_AutmBrRst", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("int_GlbOpn_AutmBrRstDely", (int)DataTypeId.Int);
                dictionputassvar.Add("tyint_GlbOpn_LckBrsForNght", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("tyint_GlbOpn_IncldeRplcmntInReflLst", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("tyint_GlbOpn_IncldeGstLocInRefLst", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("var_GlbOpn_BrLckPolcy", (int)DataTypeId.VarChar);
                dictionputassvar.Add("tyint_GlbOpn_EnbleStckCntrol", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("tyint_GlbOpn_IncldeMsConfgInReprts", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("tyint_GlbOpn_EnbleAutmtedMntnceReprts", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("tyint_GlbOpn_SndTxToPms", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("tyint_GlbOpn_SndSrvceChrgeToPms", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("int_GlbOpn_HlloCommdIntrvl", (int)DataTypeId.Int);
                dictionputassvar.Add("int_GlbOpn_KpAlveThrdSlep", (int)DataTypeId.Int);
                dictionputassvar.Add("tyint_GlbOpn_ShwPrductExpirtionFtures", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("tyint_GlbOpn_EnbleCndtnalRefls", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("dttm_GlbOpn_SndMnthLyRprts", (int)DataTypeId.DateTime);
                dictionputassvar.Add("var_GlbOpn_ApiKey", (int)DataTypeId.VarChar);
                dictionputassvar.Add("tyint_GlbOpn_TrnOnUdpBrPlling", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("tm_GlbOpn_LckBrAt", (int)DataTypeId.DateTime);
                dictionputassvar.Add("tm_GlbOpn_UnlckBrAt", (int)DataTypeId.DateTime);
                dictionputassvar.Add("tm_GlbOpn_AutmtedMntnceRprtRnTme", (int)DataTypeId.DateTime);
                dictionputassvar.Add("var_GlbOpn_RptDtFormat", (int)DataTypeId.VarChar);
                dictionputassvar.Add("tyint_GlbOpn_EnbleGstLocs", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("tyint_GlbOpn_Cooling", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("dec_GlbOpn_Temp", (int)DataTypeId.Decimal);
                dictionputassvar.Add("dec_GlbOpn_Vrnce", (int)DataTypeId.Decimal);
                dictionputassvar.Add("tm_GlbOpn_LckBrsIntvl", (int)DataTypeId.DateTime);
                dictionputassvar.Add("tyint_GlbOptn_Dualbar", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("tyint_GlbOpn_IncldeTmp", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("tyint_GlbOpn_Network", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("tyint_GlbOpn_ShwInactvUsrs", (int)DataTypeId.TinyInt);




                foreach (GlobalOption Glb in glb)
                {

                    if(Glb.GlbOpn_DfultGstAcc =="")
                    {
                        strbuild.Append("1" + helper_repository.colsep + 0 + helper_repository.colsep);
                    }
                    else
                    {
                        strbuild.Append("1" + helper_repository.colsep + Glb.GlbOpn_DfultGstAcc + helper_repository.colsep);
                    }
                    //strbuild.Append("1" + helper_repository.colsep + Glb.GlbOpnID + helper_repository.colsep);
                    strbuild.Append("2" + helper_repository.colsep + Glb.GlbOpn_LckOnStdBy + helper_repository.colsep);
                    strbuild.Append("3" + helper_repository.colsep + Glb.GlbOpn_UseAccessLcks + helper_repository.colsep);
                    strbuild.Append("4" + helper_repository.colsep + Glb.GlbOpn_AlwnceMsgFrmPms + helper_repository.colsep);
                    strbuild.Append("5" + helper_repository.colsep + Glb.GlbOpn_PmsPrcIncludeTx + helper_repository.colsep);
                    strbuild.Append("6" + helper_repository.colsep + Glb.GlbOpn_SndOcclnMsgToPms + helper_repository.colsep);
                    strbuild.Append("7" + helper_repository.colsep + Glb.GlbOpn_HideTabs + helper_repository.colsep);
                    strbuild.Append("8" + helper_repository.colsep + Glb.GlbOpn_ShwPopUps + helper_repository.colsep);
                    strbuild.Append("9" + helper_repository.colsep + Glb.GlbOpn_SlesPrcIncldTx + helper_repository.colsep);
                    strbuild.Append("10" + helper_repository.colsep + Glb.GlbOpn_SndTotlSleToPms + helper_repository.colsep);
                    strbuild.Append("11" + helper_repository.colsep + Glb.GlbOpn_SfeSleChrgBySty + helper_repository.colsep);
                    strbuild.Append("12" + helper_repository.colsep + Glb.GlbOpn_ScrtyLckOnChkn + helper_repository.colsep);
                    strbuild.Append("13" + helper_repository.colsep + Glb.GlbOpn_Currency + helper_repository.colsep);
                    strbuild.Append("14" + helper_repository.colsep + Glb.GlbOpn_CurreDec + helper_repository.colsep);
                    strbuild.Append("15" + helper_repository.colsep + Glb.GlbOpn_MxmumTmBtwnRfl + helper_repository.colsep);
                    strbuild.Append("16" + helper_repository.colsep + Glb.GlbOpn_AutmBrRst + helper_repository.colsep);
                    strbuild.Append("17" + helper_repository.colsep + Glb.GlbOpn_AutmBrRstDely + helper_repository.colsep);
                    strbuild.Append("18" + helper_repository.colsep + Glb.GlbOpn_LckBrsForNght + helper_repository.colsep);
                    strbuild.Append("19" + helper_repository.colsep + Glb.GlbOpn_IncldeRplcmntInReflLst + helper_repository.colsep);
                    strbuild.Append("20" + helper_repository.colsep + Glb.GlbOpn_IncldeGstLocInRefLst + helper_repository.colsep);
                    strbuild.Append("21" + helper_repository.colsep + Glb.GlbOpn_BrLckPolcy + helper_repository.colsep);
                    strbuild.Append("22" + helper_repository.colsep + Glb.GlbOpn_EnbleStckCntrol + helper_repository.colsep);
                    strbuild.Append("23" + helper_repository.colsep + Glb.GlbOpn_IncldeMsConfgInReprts + helper_repository.colsep);
                    strbuild.Append("24" + helper_repository.colsep + Glb.GlbOpn_EnbleAutmtedMntnceReprts + helper_repository.colsep);
                    strbuild.Append("25" + helper_repository.colsep + Glb.GlbOpn_SndTxToPms + helper_repository.colsep);
                    strbuild.Append("26" + helper_repository.colsep + Glb.GlbOpn_SndSrvceChrgeToPms + helper_repository.colsep);
                    strbuild.Append("27" + helper_repository.colsep + Glb.GlbOpn_HlloCommdIntrvl + helper_repository.colsep);
                    strbuild.Append("28" + helper_repository.colsep + Glb.GlbOpn_KpAlveThrdSlep + helper_repository.colsep);
                    strbuild.Append("29" + helper_repository.colsep + Glb.GlbOpn_ShwPrductExpirtionFtures + helper_repository.colsep);
                    strbuild.Append("30" + helper_repository.colsep + Glb.GlbOpn_EnbleCndtnalRefls + helper_repository.colsep);
                    strbuild.Append("31" + helper_repository.colsep + Glb.GlbOpn_SndMnthLyRprts + helper_repository.colsep);
                    strbuild.Append("32" + helper_repository.colsep + Glb.GlbOpn_ApiKey + helper_repository.colsep);
                    strbuild.Append("33" + helper_repository.colsep + Glb.GlbOpn_TrnOnUdpBrPlling + helper_repository.colsep);
                    strbuild.Append("34" + helper_repository.colsep + Glb.GlbOpn_LckBrAt + helper_repository.colsep);
                    strbuild.Append("35" + helper_repository.colsep + Glb.GlbOpn_UnlckBrAt + helper_repository.colsep);
                    strbuild.Append("36" + helper_repository.colsep + Glb.GlbOpn_AutmtedMntnceRprtRnTme + helper_repository.colsep);
                    strbuild.Append("37" + helper_repository.colsep + Glb.GlbOpn_RptDtFormat + helper_repository.colsep);
                    strbuild.Append("38" + helper_repository.colsep + Glb.GlbOpn_EnbleGstLocs + helper_repository.colsep);
                    strbuild.Append("39" + helper_repository.colsep + Glb.GlbOpn_Cooling + helper_repository.colsep);
                    strbuild.Append("40" + helper_repository.colsep + Glb.GlbOpn_Temp + helper_repository.colsep);
                    strbuild.Append("41" + helper_repository.colsep + Glb.GlbOpn_Vrnce + helper_repository.colsep);
                    strbuild.Append("42" + helper_repository.colsep + Glb.GlbOpn_LckBrsIntvl + helper_repository.colsep);
                    strbuild.Append("43" + helper_repository.colsep + Glb.GlbOptn_DualBar + helper_repository.colsep);
                    strbuild.Append("44" + helper_repository.colsep + Glb.GlbOpn_IncldeTmp + helper_repository.colsep);
                    strbuild.Append("45" + helper_repository.colsep + Glb.GlbOpn_Network + helper_repository.colsep);
                    strbuild.Append("46" + helper_repository.colsep + Glb.GlbOpn_ShwInactvUsrs);

                    cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                    arrstrbuld[intCount] = strbuild.ToString();
                    arrtcmddb[intCount] = cmddb;
                    arrspname[intCount] = "S5NTP.GlobalOption_Save";

                    strbuild = new StringBuilder();
                    cmddb = new MySqlCommand();

                    intCount++;
                }
                dst1 = db1.DBTransact(arrspname, arrstrbuld, arrtcmddb, S5NTPDBMngt.IsnLevel.ReadCommited);

                if (dst1.Tables.Count > 0)
                {
                    cmrt.Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString();

                    //SMR - 27/04/2023 - On Every GlobalOption Save -- Update the cache which contains Hotel Info
                    Task.Factory.StartNew(() =>
                    {
                        brcmdOps.UpdateAllBarInfoAtCache();
                        brcmdOps.ExtApicallForAlrmSrvcUpdt();
                        // KRTK - 01/15/2025 - Added to update global options in refill adapter
                        brcmdOps.ExtApicallForCacheUpdtRfl();
                        Thread.Yield();
                    }, TaskCreationOptions.PreferFairness);
                }
                else
                    cmrt.Comm_ErrorDesc = "-1|Save Failed";

            }

            catch (Exception execp)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(execp, "Internal Server Error - GlobalOption_Save()", this.GetType().Name);
                cmrt.Comm_ErrorDesc = helper_repository.strinternalerror + "- GlobalOption_Save()";
            }
            return cmrt;
        }

        /// <summary>
        /// ADH - 13/04/2022 - Get All Global Options
        /// KRTK - 02/18/2025 - Added GlbOpn_Zigbee
        /// KRTK - 03/12/2025 - Changed GlbOpn_Zigbee to GlbOpn_Network
        /// </summary>
        /// <returns>
        /// List[GlobalOption] - All Global Options in list collection
        /// </returns>
        public List<GlobalOption> GetGlobalOptionsDtls()
        {
            List<GlobalOption> LstGlb = new();
             MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            try
            {
                dst1 = db1.DBTransact("S5NTP.GetGlobalOptionDtls", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        LstGlb = GetAllGlobalOptions(dst1.Tables[0]);
                    }
                    else
                    {
                        LstGlb = new List<GlobalOption>
                                        { new GlobalOption
                                            {
                                                ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + " | " + dst1.Tables[0].Rows[0][1].ToString()
                                            }
                                        };
                    }
                }
                else
                {
                    LstGlb = new List<GlobalOption>
                                   {
                                        new GlobalOption { ErrorDesc = "-1 | No data found" }
                                    };
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - GetGlobalOptionsDtls", this.GetType().Name);
                LstGlb = new List<GlobalOption>
                                   {
                                        new GlobalOption { ErrorDesc = helper_repository.strinternalerror + " - GetGlobalOptionsDtls" }
                                    };
            }
            return LstGlb;
        }

        /// <summary>
        /// ADH - 13/04/2022 - get List[object] of GlobalOptionS
        /// Anl - 06/09/2022 -added Option for DualBar
        /// KRTK - 02/18/2025 - Added GlbOpn_Zigbee
        /// KRTK - 03/12/2025 - Changed GlbOpn_Zigbee to GlbOpn_Network
        /// </summary>
        /// <param name="dataTable"></param>
        /// <returns>
        /// List[GlobalOption] - extracted from DataTable
        /// </returns>

        private List<GlobalOption> GetAllGlobalOptions(DataTable dt)
        {
            List<GlobalOption> LstGlb = new();
            if (dt.Rows[0][0].ToString() == "0")
            {
                LstGlb = (from rw in dt.AsEnumerable()
                          select new GlobalOption()
                          {
                              GlbOpnID = helper_repository.CheckForDBNull(rw["GlbOpnID"]) ? Convert.ToInt32(rw["GlbOpnID"]) : 0,
                              GlbOpn_DfultGstAcc = helper_repository.CheckForDBNull(rw["GlbOpn_DfultGstAcc"]) ?
                               (Convert.ToString(rw["GlbOpn_DfultGstAcc"]) == "0" ? "" : Convert.ToString(rw["GlbOpn_DfultGstAcc"])) : "",
                              GlbOpn_LckBrsIntvl_str = helper_repository.CheckForDBNull(rw["GlbOpn_LckBrsIntvl"]) ? Convert.ToDateTime(rw["GlbOpn_LckBrsIntvl"]).ToString("HH:mm:ss") : "",
                              GlbOpn_LckOnStdBy = Convert.ToByte(rw["GlbOpn_LckOnStdBy"]),
                              GlbOpn_UseAccessLcks = Convert.ToByte(rw["GlbOpn_UseAccessLcks"]),
                              GlbOpn_PmsPrcIncludeTx = Convert.ToByte(rw["GlbOpn_PmsPrcIncludeTx"]),
                              GlbOpn_AlwnceMsgFrmPms = Convert.ToByte(rw["GlbOpn_AlwnceMsgFrmPms"]),
                              GlbOpn_SndOcclnMsgToPms = Convert.ToByte(rw["GlbOpn_AlwnceMsgFrmPms"]),
                              GlbOpn_HideTabs = Convert.ToByte(rw["GlbOpn_HideTabs"]),
                              GlbOpn_ShwPopUps = Convert.ToByte(rw["GlbOpn_ShwPopUps"]),
                              GlbOpn_SlesPrcIncldTx = Convert.ToByte(rw["GlbOpn_SlesPrcIncldTx"]),
                              GlbOpn_SndTotlSleToPms = Convert.ToByte(rw["GlbOpn_SndTotlSleToPms"]),
                              GlbOpn_SfeSleChrgBySty = Convert.ToByte(rw["GlbOpn_SfeSleChrgBySty"]),
                              GlbOpn_ScrtyLckOnChkn = Convert.ToByte(rw["GlbOpn_ScrtyLckOnChkn"]),
                              GlbOpn_Currency = helper_repository.CheckForDBNull(rw["GlbOpn_Currency"]) ? Convert.ToString(rw["GlbOpn_Currency"]) : "",
                              GlbOpn_CurreDec = helper_repository.CheckForDBNull(rw["GlbOpn_CurreDec"]) ? Convert.ToDecimal(rw["GlbOpn_CurreDec"]) : (decimal)0,
                              GlbOpn_MxmumTmBtwnRfl = helper_repository.CheckForDBNull(rw["GlbOpn_MxmumTmBtwnRfl"]) ? Convert.ToInt32(rw["GlbOpn_MxmumTmBtwnRfl"]) : 0,
                              GlbOpn_AutmBrRst = Convert.ToByte(rw["GlbOpn_AutmBrRst"]),
                              GlbOpn_AutmBrRstDely = helper_repository.CheckForDBNull(rw["GlbOpn_AutmBrRstDely"]) ? Convert.ToInt32(rw["GlbOpn_AutmBrRstDely"]) : 0,
                              GlbOpn_LckBrsForNght = Convert.ToByte(rw["GlbOpn_LckBrsForNght"]),
                              GlbOpn_IncldeRplcmntInReflLst = Convert.ToByte(rw["GlbOpn_IncldeRplcmntInReflLst"]),
                              GlbOpn_IncldeGstLocInRefLst = Convert.ToByte(rw["GlbOpn_IncldeGstLocInRefLst"]),
                              GlbOpn_BrLckPolcy = helper_repository.CheckForDBNull(rw["GlbOpn_BrLckPolcy"]) ? Convert.ToString(rw["GlbOpn_BrLckPolcy"]) : "",
                              GlbOpn_EnbleStckCntrol = Convert.ToByte(rw["GlbOpn_EnbleStckCntrol"]),
                              GlbOpn_EnbleGstLocs = Convert.ToByte(rw["GlbOpn_EnbleGstLocs"]),
                              GlbOpn_IncldeMsConfgInReprts = Convert.ToByte(rw["GlbOpn_IncldeMsConfgInReprts"]),
                              GlbOpn_EnbleAutmtedMntnceReprts = Convert.ToByte(rw["GlbOpn_EnbleAutmtedMntnceReprts"]),
                              GlbOpn_SndTxToPms = Convert.ToByte(rw["GlbOpn_SndTxToPms"]),
                              GlbOpn_SndSrvceChrgeToPms = Convert.ToByte(rw["GlbOpn_SndSrvceChrgeToPms"]),
                              GlbOpn_HlloCommdIntrvl = helper_repository.CheckForDBNull(rw["GlbOpn_HlloCommdIntrvl"]) ? Convert.ToInt32(rw["GlbOpn_HlloCommdIntrvl"]) : 0,
                              GlbOpn_KpAlveThrdSlep = helper_repository.CheckForDBNull(rw["GlbOpn_KpAlveThrdSlep"]) ? Convert.ToInt32(rw["GlbOpn_KpAlveThrdSlep"]) : 0,
                              GlbOpn_ShwPrductExpirtionFtures = Convert.ToByte(rw["GlbOpn_ShwPrductExpirtionFtures"]),
                              GlbOpn_EnbleCndtnalRefls = Convert.ToByte(rw["GlbOpn_EnbleCndtnalRefls"]),
                              //GlbOpn_SndMnthLyRprts = helper_repository.CheckForDBNull(rw["GlbOpn_SndMnthLyRprts"]) ? Convert.ToDateTime(rw["GlbOpn_SndMnthLyRprts"]) : helper_repository.datetimedefault(),
                              GlbOpn_SndMnthLyRprts_str = helper_repository.CheckForDBNull(rw["GlbOpn_SndMnthLyRprts"]) ? Convert.ToDateTime(rw["GlbOpn_SndMnthLyRprts"]).ToString("MM/dd/yyyy HH:mm:ss") : "",
                              GlbOpn_ApiKey = helper_repository.CheckForDBNull(rw["GlbOpn_ApiKey"]) ? Convert.ToString(rw["GlbOpn_ApiKey"]) : "",
                              GlbOpn_TrnOnUdpBrPlling = Convert.ToByte(rw["GlbOpn_TrnOnUdpBrPlling"]),
                              GlbOpn_LckBrAt_str = helper_repository.CheckForDBNull(rw["GlbOpn_LckBrAt"]) ? Convert.ToDateTime(rw["GlbOpn_LckBrAt"]).ToString("HH:mm:ss") : "",
                              //GlbOpn_LckBrAt = helper_repository.CheckForDBNull(rw["GlbOpn_SndMnthLyRprts"]) ? Convert.ToDateTime(rw["GlbOpn_LckBrAt"]) : helper_repository.datetimedefault(),
                              //GlbOpn_UnlckBrAt = helper_repository.CheckForDBNull(rw["GlbOpn_LckBrAt"]) ? Convert.ToDateTime(rw["GlbOpn_UnlckBrAt"]) : helper_repository.datetimedefault(),
                              GlbOpn_UnlckBrAt_str = helper_repository.CheckForDBNull(rw["GlbOpn_UnlckBrAt"]) ? Convert.ToDateTime(rw["GlbOpn_UnlckBrAt"]).ToString("HH:mm:ss") : "",
                              //GlbOpn_AutmtedMntnceRprtRnTme = helper_repository.CheckForDBNull(rw["GlbOpn_AutmtedMntnceRprtRnTme"]) ? Convert.ToDateTime(rw["GlbOpn_AutmtedMntnceRprtRnTme"]) : helper_repository.datetimedefault(),
                              GlbOpn_AutmtedMntnceRprtRnTme_str = helper_repository.CheckForDBNull(rw["GlbOpn_AutmtedMntnceRprtRnTme"]) ? Convert.ToDateTime(rw["GlbOpn_AutmtedMntnceRprtRnTme"]).ToString("HH:mm:ss") : "",
                              GlbOpn_RptDtFormat = helper_repository.CheckForDBNull(rw["GlbOpn_RptDtFormat"]) ? Convert.ToString(rw["GlbOpn_RptDtFormat"]) : "",
                              GlbOpn_Cooling = Convert.ToByte(rw["GlbOpn_Cooling"]),
                              GlbOpn_Temp = helper_repository.CheckForDBNull(rw["GlbOpn_Temp"]) ? Convert.ToDecimal(rw["GlbOpn_Temp"]) : (decimal)0,
                              GlbOpn_Vrnce = helper_repository.CheckForDBNull(rw["GlbOpn_Vrnce"]) ? Convert.ToDecimal(rw["GlbOpn_Vrnce"]) : (decimal)0,
                              GlbOptn_DualBar = Convert.ToByte(rw["GlbOptn_DualBar"]),
                              GlbOpn_IncldeTmp = helper_repository.CheckForDBNull(rw["GlbOpn_IncldeTmp"]) ? Convert.ToByte(rw["GlbOpn_IncldeTmp"]) : (byte)0,
                              //GlbOpn_LckBrsIntvl= Convert.ToDateTime(rw["GlbOpn_LckBrsIntvl"]),
                              GlbOpn_ChkType = helper_repository.CheckForDBNull(rw["GlbOpn_ChkType"]) ? Convert.ToString(rw["GlbOpn_ChkType"]) : "Total Check",
                              GlbOpn_Network = helper_repository.CheckForDBNull(rw["GlbOpn_Network"]) ? Convert.ToByte(rw["GlbOpn_Network"]) : (byte)0,
                              GlbOpn_ShwInactvUsrs = helper_repository.CheckForDBNull(rw["GlbOpn_ShwInactvUsrs"]) ? Convert.ToInt32(rw["GlbOpn_ShwInactvUsrs"]) : 0, 
                              ErrorDesc = "0 | Success"
                          }).ToList();
            }
            return LstGlb;

        }

        /// <summary>
        /// ADH -- 15/04/2022 -- Saves Alarm Option info
        /// </summary>
        /// <param name="Lstalm">List[AlarmOptions]</param>
        /// <returns>
        /// Comretvalues - Saves Alarm Option info
        /// </returns>
        public Comretvalues AlarmOptions_Save(List<AlarmOptions> Lstalm)
        {
             MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            Comretvalues cmrt = new();
            string[] arrstrbuld;
            string[] arrspname;
            int intCount = 0;
            MySqlCommand[] arrtcmddb;
            try
            {
                List<string> strlistholder = new List<string>();

                arrstrbuld = new string[Lstalm.Count];
                arrspname = new string[Lstalm.Count];
                arrtcmddb = new MySqlCommand[Lstalm.Count];

                dictionputassvar.Add("intAlrmOptnID", (int)DataTypeId.Int);
                dictionputassvar.Add("intAlrmOptn_AlarmOptnsLkUpsID", (int)DataTypeId.Int);
                dictionputassvar.Add("tyintAlrmOptn_Enbled", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("varAlrmOptn_Thrshld", (int)DataTypeId.VarChar);
                dictionputassvar.Add("tyintAlrmOptn_EmlNtifiEnbled", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("varAlrmOptn_EmlRcptnt", (int)DataTypeId.VarChar);
                dictionputassvar.Add("tyint_Alrm_Priority", (int)DataTypeId.TinyInt);



                foreach (AlarmOptions Alm in Lstalm)
                {

                    strbuild.Append("1" + helper_repository.colsep + Alm.AlrmOptnID + helper_repository.colsep);
                    strbuild.Append("2" + helper_repository.colsep + Alm.AlrmOptn_AlarmOptnsLkUpsID + helper_repository.colsep);
                    strbuild.Append("3" + helper_repository.colsep + Alm.AlrmOptn_Enbled + helper_repository.colsep);
                    strbuild.Append("4" + helper_repository.colsep + Alm.AlrmOptn_Thrshld + helper_repository.colsep);
                    strbuild.Append("5" + helper_repository.colsep + Alm.Alrm_EmlNtifiEnbled + helper_repository.colsep);
                    strbuild.Append("6" + helper_repository.colsep + Alm.Alrm_EmlRcptnt + helper_repository.colsep);
                    strbuild.Append("7" + helper_repository.colsep + Alm.Alrm_Priority);


                    cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                    arrstrbuld[intCount] = strbuild.ToString();
                    arrtcmddb[intCount] = cmddb;
                    arrspname[intCount] = "S5NTP.Alarmoptions_Save";

                    strbuild = new StringBuilder();
                    cmddb = new MySqlCommand();

                    intCount++;
                }
                dst1 = db1.DBTransact(arrspname, arrstrbuld, arrtcmddb, S5NTPDBMngt.IsnLevel.ReadCommited);

                if (dst1.Tables.Count > 0)
                {
                    cmrt.Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString();

                    //SMR - 02/01/2024 - On Every BarOption Save -- Update the cache which contains Hotel Info
                    Task.Factory.StartNew(() =>
                    {
                        brcmdOps.UpdateAllBarInfoAtCache();
                        brcmdOps.ExtApicallForAlrmSrvcUpdt();
                        // KRTK - 01/15/2025 - Added to update global options in refill adapter
                        brcmdOps.ExtApicallForCacheUpdtRfl();
                        Thread.Yield();
                    }, TaskCreationOptions.PreferFairness);
                }
                else
                    cmrt.Comm_ErrorDesc = "-1|Save Failed";

            }

            catch (Exception execp)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(execp, "Internal Server Error - AlarmOptions_Save()", this.GetType().Name);
                cmrt.Comm_ErrorDesc = helper_repository.strinternalerror + "- AlarmOptions_Save()";
            }
            return cmrt;
        }

        /// <summary>
        /// ADH - 15/04/2022 - Get All Alarm Options
        /// </summary>
        /// <returns>
        /// List[AlarmOption] - All Alarm Options in list collection
        /// </returns>
        public List<AlarmOptions> GetAlarmOptionsDtls()
        {
            List<AlarmOptions> Lstalm = new();
             MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            try
            {
                dst1 = db1.DBTransact("S5NTP.GetAlarmOptionsDtls", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        Lstalm = GetAllAlarmOptions(dst1.Tables[0]);
                    }
                    else
                    {
                        Lstalm = new List<AlarmOptions>
                                        { new AlarmOptions
                                            {
                                                ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + " | " + dst1.Tables[0].Rows[0][1].ToString()
                                            }
                                        };
                    }
                }
                else
                {
                    Lstalm = new List<AlarmOptions>
                                   {
                                        new AlarmOptions { ErrorDesc = "-1 | No data found" }
                                    };
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - GetSetUpTaxes", this.GetType().Name);
                Lstalm = new List<AlarmOptions>
                                   {
                                        new AlarmOptions { ErrorDesc = helper_repository.strinternalerror + " - GetSetUpTaxes" }
                                    };
            }
            return Lstalm;
        }

        /// <summary>
        /// ADH - 15/04/2022 - get List[object] of AlarmOptions
        /// </summary>
        /// <param name="dataTable"></param>
        /// <returns>
        /// List[AlarmOptions] - extracted from DataTable
        /// </returns>

        private List<AlarmOptions> GetAllAlarmOptions(DataTable dt)
        {
            List<AlarmOptions> lstAlarms = new();
            lstAlarms = (from rw in dt.AsEnumerable()
                         select new AlarmOptions()
                         {
                             AlrmOptnID = helper_repository.CheckForDBNull(rw["AlrmOptnID"]) ? Convert.ToInt32(rw["AlrmOptnID"]) : 0,
                             AlrmOptn_AlarmOptnsLkUpsID = helper_repository.CheckForDBNull(rw["AlrmOptn_AlarmOptnsLkUpsID"]) ? Convert.ToInt32(rw["AlrmOptn_AlarmOptnsLkUpsID"]) : 0,
                             AlrmOptn_Enbled = Convert.ToByte(rw["AlrmOptn_Enbled"]),
                             AlrmOptn_Thrshld = helper_repository.CheckForDBNull(rw["AlrmOptn_Thrshld"]) ? Convert.ToString(rw["AlrmOptn_Thrshld"]) : "",
                             Alrm_EmlNtifiEnbled = Convert.ToByte(rw["Alrm_EmlNtifiEnbled"]),
                             Alrm_EmlRcptnt = helper_repository.CheckForDBNull(rw["Alrm_EmlRcptnt"]) ? Convert.ToString(rw["Alrm_EmlRcptnt"]) : "",
                             Alrm_Name = helper_repository.CheckForDBNull(rw["AlarmOptnsLkUps_Name"]) ? Convert.ToString(rw["AlarmOptnsLkUps_Name"]) : "",
                             Alrm_Priority = helper_repository.CheckForDBNull(rw["Alrm_Priority"]) ? Convert.ToByte(rw["Alrm_Priority"]) : (byte)0,
                             ErrorDesc = "0|Success"
                         }).ToList();
            return lstAlarms;
        }

        /// <summary>
        /// ADH -- 18/04/2022 -- Saves Bar Option info
        /// Anl -- 06/09/2022 -- Added MinibarTemp and FridgeTemp
        /// </summary>
        /// <param name="Lstbropn">List[BarOptions]</param>
        /// <returns>
        /// Comretvalues - Saves Alarm Option info
        /// </returns>
        public Comretvalues BarOptions_Save(List<BarOptions> Lstbropn)
        {
             MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            Comretvalues cmrt = new();
            string[] arrstrbuld;
            string[] arrspname;
            int intCount = 0;
            MySqlCommand[] arrtcmddb;
            try
            {
                List<string> strlistholder = new List<string>();

                arrstrbuld = new string[Lstbropn.Count];
                arrspname = new string[Lstbropn.Count];
                arrtcmddb = new MySqlCommand[Lstbropn.Count];

                //dictionputassvar.Add("intBarOptnID", (int)DataTypeId.Int);
                dictionputassvar.Add("intBarOptn_VndTmOut", (int)DataTypeId.Int);
                dictionputassvar.Add("intBarOptn_IntriorLghtLvl", (int)DataTypeId.Int);
                dictionputassvar.Add("intBarOptn_ExtriorLghtLvl", (int)DataTypeId.Int);
                dictionputassvar.Add("decBarOptn_MinibarTemp", (int)DataTypeId.Decimal);
                dictionputassvar.Add("decBarOptn_FridgeTemp", (int)DataTypeId.Decimal);


                foreach (BarOptions br in Lstbropn)
                {

                    //strbuild.Append("1" + helper_repository.colsep + br.BarOptnID + helper_repository.colsep);
                    strbuild.Append("1" + helper_repository.colsep + br.BarOptn_VndTmOut + helper_repository.colsep);
                    strbuild.Append("2" + helper_repository.colsep + br.IntrLghtLvl + helper_repository.colsep);
                    strbuild.Append("3" + helper_repository.colsep + br.ExtrLghtLvl + helper_repository.colsep);
                    strbuild.Append("4" + helper_repository.colsep + br.MiniBarTemp + helper_repository.colsep);
                    strbuild.Append("5" + helper_repository.colsep + br.FridgeTemp);


                    cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                    arrstrbuld[intCount] = strbuild.ToString();
                    arrtcmddb[intCount] = cmddb;
                    arrspname[intCount] = "S5NTP.BarOptions_Save";

                    strbuild = new StringBuilder();
                    cmddb = new MySqlCommand();

                    intCount++;
                }
                dst1 = db1.DBTransact(arrspname, arrstrbuld, arrtcmddb, S5NTPDBMngt.IsnLevel.ReadCommited);

                if (dst1.Tables.Count > 0)
                {
                    cmrt.Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString();
                    //SMR - 27/04/2023 - On Every BarOption Save -- Update the cache which contains Hotel Info
                    Task.Factory.StartNew(() =>
                    {
                        brcmdOps.UpdateAllBarInfoAtCache();
                        brcmdOps.ExtApicallForAlrmSrvcUpdt();
                        // KRTK - 01/15/2025 - Added to update global options in refill adapter
                        brcmdOps.ExtApicallForCacheUpdtRfl();
                        Thread.Yield();
                    }, TaskCreationOptions.PreferFairness);
                }
                else
                    cmrt.Comm_ErrorDesc = "-1|Save Failed";

            }

            catch (Exception execp)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(execp, "Internal Server Error - BarOptions_Save()", this.GetType().Name);
                cmrt.Comm_ErrorDesc = helper_repository.strinternalerror + "- BarOptions_Save()";
            }
            return cmrt;
        }

        /// <summary>
        /// ADH - 18/04/2022 - Get All Bar Options
        /// </summary>
        /// <returns>
        /// List[BarOptions] - All Bar Options in list collection
        /// </returns>
        public List<BarOptions> GetBarOptionsDtls()
        {
            List<BarOptions> Lstbropn = new();
             MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            try
            {
                dst1 = db1.DBTransact("S5NTP.GetBarOptionsDtls", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        Lstbropn = GetAllBarOptions(dst1.Tables[0]);
                    }
                    else
                    {
                        Lstbropn = new List<BarOptions>
                                        { new BarOptions
                                            {
                                                ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + " | " + dst1.Tables[0].Rows[0][1].ToString()
                                            }
                                        };
                    }
                }
                else
                {
                    Lstbropn = new List<BarOptions>
                                   {
                                        new BarOptions { ErrorDesc = "-1 | No data found" }
                                    };
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - GetBarOptionsDtls", this.GetType().Name);
                Lstbropn = new List<BarOptions>
                                   {
                                        new BarOptions { ErrorDesc = helper_repository.strinternalerror + " - GetBarOptionsDtls" }
                                    };
            }
            return Lstbropn;
        }

        /// <summary>
        /// ADH - 18/04/2022 - get List[object] of BarOptions
        /// Anl- 06/09/2022 -  added MinibarTemp and Fridge temp in List
        /// </summary>
        /// <param name="dataTable"></param>
        /// <returns>
        /// List[BarOptions] - extracted from DataTable
        /// </returns>

        private List<BarOptions> GetAllBarOptions(DataTable dt)
        {
            List<BarOptions> Lstbropn = new();
            if (dt.Rows[0][0].ToString() == "0")
            {
                Lstbropn = (from rw in dt.AsEnumerable()
                            select new BarOptions()
                            {
                                BarOptnID = helper_repository.CheckForDBNull(rw["BarOptnID"]) ? Convert.ToInt32(rw["BarOptnID"]) : 0,
                                BarOptn_VndTmOut = helper_repository.CheckForDBNull(rw["BarOptn_VndTmOut"]) ? Convert.ToInt32(rw["BarOptn_VndTmOut"]) : 0,
                                IntrLghtLvl = helper_repository.CheckForDBNull(rw["BarOptn_IntrirLghtLvl"]) ? Convert.ToInt32(rw["BarOptn_IntrirLghtLvl"]) : 0,
                                ExtrLghtLvl = helper_repository.CheckForDBNull(rw["BarOptn_ExtrirLghtLvl"]) ? Convert.ToInt32(rw["BarOptn_ExtrirLghtLvl"]) : 0,
                                MiniBarTemp = helper_repository.CheckForDBNull(rw["BarOptn_MiniBarTemp"]) ? Convert.ToDecimal(rw["BarOptn_MiniBarTemp"]) : 0,
                                FridgeTemp = helper_repository.CheckForDBNull(rw["BarOptn_FridgeTemp"]) ? Convert.ToDecimal(rw["BarOptn_FridgeTemp"]) : 0,
                                BarOptn_SSID = helper_repository.CheckForDBNull(rw["BarOptn_SSID"]) ? Convert.ToString(rw["BarOptn_SSID"]) : "",
                                BarOptn_Password = helper_repository.CheckForDBNull(rw["BarOptn_Password"]) ? Convert.ToString(rw["BarOptn_Password"]) : "",
                                ErrorDesc = "0|Success"

                            }).ToList();
            }
            return Lstbropn;
        }

        /// <summary>
        /// ADH -- 18/04/2022 -- Saves Happy Hour Options info
        /// </summary>
        /// <param name="Lstbropn">List[HappyHourOptions]</param>
        /// <returns>
        /// Comretvalues - Saves Happy Hour Options  info
        /// </returns>
        public Comretvalues HappyHourOptions_Save(HappyHourOptionsWrapper hppywrp)
        {
             MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            Comretvalues cmrt = new();
            string[] arrstrbuld;
            string[] arrspname;
            int intCount = 0;
            int happyhouroptionsID = 0;
            MySqlCommand[] arrtcmddb;
            try
            {
                List<string> strlistholder = new List<string>();

                arrstrbuld = new string[hppywrp.LstHppyHurOptn.Count];
                arrspname = new string[hppywrp.LstHppyHurOptn.Count];
                arrtcmddb = new MySqlCommand[hppywrp.LstHppyHurOptn.Count];

                dictionputassvar.Add("intHppyHurOptnID", (int)DataTypeId.Int);
                dictionputassvar.Add("tmHppyHurOptn_StrtTm", (int)DataTypeId.DateTime);
                dictionputassvar.Add("tmHppyHurOptn_EndTm", (int)DataTypeId.DateTime);
                dictionputassvar.Add("tyintHppyHurOptn_Enbled", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("varHppyHurOptn_DyOfTheWk", (int)DataTypeId.VarChar);

                foreach (HappyHourOptions hppy in hppywrp.LstHppyHurOptn)
                {

                    strbuild.Append("1" + helper_repository.colsep + hppy.HppyHurOptnID + helper_repository.colsep);
                    strbuild.Append("2" + helper_repository.colsep + hppy.HppyHurOptn_StrtTm + helper_repository.colsep);
                    strbuild.Append("3" + helper_repository.colsep + hppy.HppyHurOptn_EndTm + helper_repository.colsep);
                    strbuild.Append("4" + helper_repository.colsep + hppy.HppyHurOptn_Enbled + helper_repository.colsep);
                    strbuild.Append("5" + helper_repository.colsep + hppy.HppyHurOptn_DyOfTheWk);

                    cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                    arrstrbuld[intCount] = strbuild.ToString();
                    arrtcmddb[intCount] = cmddb;
                    arrspname[intCount] = "S5NTP.HappyHourOptions_Save";

                    strbuild = new StringBuilder();
                    cmddb = new MySqlCommand();

                    intCount++;
                }


                dst1 = db1.DBTransact(arrspname, arrstrbuld, arrtcmddb, S5NTPDBMngt.IsnLevel.ReadCommited);

                if (dst1.Tables.Count > 0)
                {
                    if (hppywrp.LstHpyHrFltr.Count > 0)
                    {
                        HappyHourFilters_Save(hppywrp.LstHpyHrFltr);
                    }
                    cmrt = new Comretvalues { Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + " | " + dst1.Tables[0].Rows[0][1].ToString() };

                }
                else
                    cmrt.Comm_ErrorDesc = "-1|Save Failed";

                strbuild.Clear();
                cmddb = new();
                dst1.Clear();





            }

            catch (Exception execp)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(execp, "Internal Server Error - HappyHourOptions_Save()", this.GetType().Name);
                cmrt.Comm_ErrorDesc = helper_repository.strinternalerror + "- HappyHourOptions_Save()";
            }
            return cmrt;
        }

        /// <summary>
        /// ADH - 18/04/2022 - Get All Happy Hour Options
        /// </summary>
        /// <returns>
        /// List[HappyHourOptions] - All Happy Hour Options in list collection
        /// </returns>
        public HappyHourOptionsWrapper GetHappyHourOptionsDtls()
        {
            HappyHourOptionsWrapper hppyHWrapper = new();
             MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            try
            {
                dst1 = db1.DBTransact("S5NTP.GetHappyHourOptionsDtls", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        hppyHWrapper = GetAllHappyHourOptionsOptions(dst1);
                    }
                    else
                    {
                        hppyHWrapper.ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + " | " + dst1.Tables[0].Rows[0][1].ToString();
                    }
                }
                else
                {
                    hppyHWrapper.ErrorDesc = "-1 | No data found";

                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - GetHappyHourOptionsDtls", this.GetType().Name);
                hppyHWrapper.ErrorDesc = helper_repository.strinternalerror + " - GetHappyHourOptionsDtls";
            }
            return hppyHWrapper;
        }

        /// <summary>
        /// ADH - 18/04/2022 - get List[object] of HappyHourOptions
        /// </summary>
        /// <param name="dataTable"></param>
        /// <returns>
        /// List[HappyHourOptions] - extracted from DataTable
        /// </returns>

        private HappyHourOptionsWrapper GetAllHappyHourOptionsOptions(DataSet dst)
        {
            HappyHourOptionsWrapper hppyhrOptnWrpper = new();
            hppyhrOptnWrpper.LstHppyHurOptn = new();
            HappyHourOptions happyHourOptions = new();
            for (int i = 0; i < dst.Tables[0].Rows.Count; i++)
            {
                happyHourOptions = new();

                if (dst.Tables[0].Rows[i]["HppyHurOptnID"] != DBNull.Value)
                    happyHourOptions.HppyHurOptnID = Convert.ToInt32(dst.Tables[0].Rows[i]["HppyHurOptnID"]);
                if (dst.Tables[0].Rows[i]["HppyHurOptn_StrtTm"] != DBNull.Value)
                    happyHourOptions.HppyHurOptn_StrtTm_str = Convert.ToDateTime(dst.Tables[0].Rows[i]["HppyHurOptn_StrtTm"]).ToString("HH:mm:ss");
                if (dst.Tables[0].Rows[i]["HppyHurOptn_EndTm"] != DBNull.Value)
                    happyHourOptions.HppyHurOptn_EndTm_str = Convert.ToDateTime(dst.Tables[0].Rows[i]["HppyHurOptn_EndTm"]).ToString("HH:mm:ss");
                if (dst.Tables[0].Rows[i]["HppyHurOptn_Enbled"] != DBNull.Value)
                    happyHourOptions.HppyHurOptn_Enbled = Convert.ToByte(dst.Tables[0].Rows[i]["HppyHurOptn_Enbled"]);
                if (dst.Tables[0].Rows[i]["HppyHurOptn_DyOfTheWk"] != DBNull.Value)
                    happyHourOptions.HppyHurOptn_DyOfTheWk = Convert.ToString(dst.Tables[0].Rows[i]["HppyHurOptn_DyOfTheWk"]);
                hppyhrOptnWrpper.ErrorDesc = "0|Success";

                hppyhrOptnWrpper.LstHppyHurOptn.Add(happyHourOptions);
            }

            if (dst.Tables[1].Rows.Count > 0)
            {
                if (dst.Tables[1].Rows[0][0].ToString() == "0")
                {
                    hppyhrOptnWrpper.LstHpyHrFltr = new();
                    hppyhrOptnWrpper.LstHpyHrFltr = GetAllHappyHourOptionsSales(dst);
                }
            }
            return hppyhrOptnWrpper;
        }

        /// <summary>
        /// ADH - 05/05/2022 - get List[object] of Happy Hour Options Filters
        /// </summary>
        /// <param name="dst1"></param>
        /// <returns>
        /// List[HappyHourOptionsSales] - extracted from DataTable
        /// </returns>
        private List<HappyHourFilters> GetAllHappyHourOptionsSales(DataSet dst1)
        {
            List<HappyHourFilters> LstHpyHrFltr = new();
            for (int i = 0; i < dst1.Tables[1].Rows.Count; i++)
            {
                HappyHourFilters HpyHrFltr = new();
                if (dst1.Tables[1].Rows[i]["HpyHrFltrID"] != DBNull.Value)
                    HpyHrFltr.HpyHrFltrID = Convert.ToInt32(dst1.Tables[1].Rows[i]["HpyHrFltrID"]);
                if (dst1.Tables[1].Rows[i]["HpyHrFltr_SalesCategoryID"] != DBNull.Value)
                    HpyHrFltr.SalesCategoryID = Convert.ToInt32(dst1.Tables[1].Rows[i]["HpyHrFltr_SalesCategoryID"]);
                if (dst1.Tables[1].Rows[i]["SalesCategory_Name"] != DBNull.Value)
                    HpyHrFltr.SalesCategory_Name = Convert.ToString(dst1.Tables[1].Rows[i]["SalesCategory_Name"]);
                if (dst1.Tables[1].Rows[i]["HpyHrFltr_PriceFlag"] != DBNull.Value)
                    HpyHrFltr.HpyHrFltr_PriceFlag = Convert.ToByte(dst1.Tables[1].Rows[i]["HpyHrFltr_PriceFlag"]);
                if (dst1.Tables[1].Rows[i]["HpyHrFltr_PerValue"] != DBNull.Value)
                    HpyHrFltr.HpyHrFltr_PerValue = Convert.ToDecimal(dst1.Tables[1].Rows[i]["HpyHrFltr_PerValue"]);
                LstHpyHrFltr.Add(HpyHrFltr);

            }
            return LstHpyHrFltr;
        }

        /// <summary>
        /// ADH -- 24/04/2022 -- Saves Email Options info
        /// ADH -- 29/04/2022 -- Added Remaining Property Like EmlOptn_MailDisply,EmlOptn_Name,EmlOptn_MailRplyTo,EmlOptn_MailRplyToDply
        /// </summary>
        /// <param name="eml">EmailOptions</param>
        /// <returns>
        /// [Comretvalues] - Saves Email Options info
        /// </returns>
        public Comretvalues EmailOptions_Save(EmailOptions eml)
        {
             MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            Comretvalues cmrt = new();
            try
            {

                dictionputassvar.Add("var_EmlOptn_SmtpHost", (int)DataTypeId.VarChar);
                dictionputassvar.Add("int_EmlOptn_SmtpPort", (int)DataTypeId.Int);
                dictionputassvar.Add("var_EmlOptn_Username", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_EmlOptn_Password", (int)DataTypeId.VarChar);
                dictionputassvar.Add("tyint_TlsEnbled", (int)DataTypeId.TinyInt);
                //dictionputassvar.Add("var_EmlOptn_MailDisply", (int)DataTypeId.VarChar);
                //dictionputassvar.Add("var_EmlOptn_Name", (int)DataTypeId.VarChar);
                //dictionputassvar.Add("var_EmlOptn_MailRplyTo", (int)DataTypeId.VarChar);
                //dictionputassvar.Add("var_EmlOptn_MailRplyToDply", (int)DataTypeId.VarChar);



                strbuild.Append("1" + helper_repository.colsep + eml.EmlOptn_SmtpHost + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + eml.EmlOptn_SmtpPort + helper_repository.colsep);
                strbuild.Append("3" + helper_repository.colsep + eml.EmlOptn_Username + helper_repository.colsep);
                strbuild.Append("4" + helper_repository.colsep + eml.EmlOptn_Password + helper_repository.colsep);
                strbuild.Append("5" + helper_repository.colsep + eml.EmlOptn_TlsEnbled);
                //strbuild.Append("6" + helper_repository.colsep + eml.EmlOptn_MailDisply + helper_repository.colsep);
                //strbuild.Append("7" + helper_repository.colsep + eml.EmlOptn_Name + helper_repository.colsep);
                //strbuild.Append("8" + helper_repository.colsep + eml.EmlOptn_MailRplyTo + helper_repository.colsep);
                //strbuild.Append("9" + helper_repository.colsep + eml.EmlOptn_MailRplyToDply + helper_repository.colsep);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.EmailOptions_Save", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

                if (dst1.Tables.Count > 0)
                {
                    cmrt.Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString();
                    //SMR - 02/01/2024 - On Every BarOption Save -- Update the cache which contains Hotel Info
                    Task.Factory.StartNew(() =>
                    {
                        brcmdOps.UpdateAllBarInfoAtCache();
                        Thread.Yield();
                    }, TaskCreationOptions.PreferFairness);
                }
                else
                    cmrt.Comm_ErrorDesc = "-1|Save Failed";
            }

            catch (Exception execp)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(execp, "Internal Server Error - EmailOptions_Save()", this.GetType().Name);
                cmrt.Comm_ErrorDesc = helper_repository.strinternalerror + "- EmailOptions_Save()";
            }
            return cmrt;
        }

        /// <summary>
        /// ADH -- 02/03/2022 -- Get Single Email Options  Details info
        /// KRTK - 16/01/2023 - Gets Email options from datatable
        /// <param name="eml">EmailOptions</param>
        /// </summary>
        /// <returns>
        /// [EmailOptions] - All Email Options Details
        /// </returns>
        public EmailOptions Get_EmailOptionsDtls()
        {

             MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            EmailOptions eml = new();

            try
            {


                dst1 = db1.DBTransact("S5NTP.GetEmailOptionsDtls", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);

                if (dst1.Tables[0].Rows.Count > 0)
                {

                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        eml = GetAllEmailOptionsDetails(dst1.Tables[0]);
                    }
                    else
                    {
                        eml.ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString();
                    }
                }
                else
                {
                    eml.ErrorDesc = "-1|Save Failed";
                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - Get_EmailOptionsDtls()", this.GetType().Name);
                eml.ErrorDesc = helper_repository.strinternalerror + " - Get_EmailOptionsDtls() ";
            }
            return eml;
        }

        /// <summary>
        /// get email options details from dataset
        /// </summary>
        /// <param name="dst"></param>
        /// <returns></returns>
        private EmailOptions GetAllEmailOptionsDetails(DataTable dst)
        {
            EmailOptions eml = new();
            if (dst.Rows[0][0].ToString() == "0")
            {
                if (dst.Rows[0]["EmlOptnID"] != DBNull.Value)
                    eml.EmlOptnID = Convert.ToInt32(dst.Rows[0]["EmlOptnID"]);
                if (dst.Rows[0]["EmlOptn_SmtpHost"] != DBNull.Value)
                    eml.EmlOptn_SmtpHost = Convert.ToString(dst.Rows[0]["EmlOptn_SmtpHost"]);
                if (dst.Rows[0]["EmlOptn_SmtpPort"] != DBNull.Value)
                    eml.EmlOptn_SmtpPort = Convert.ToInt32(dst.Rows[0]["EmlOptn_SmtpPort"]);
                if (dst.Rows[0]["EmlOptn_Username"] != DBNull.Value)
                    eml.EmlOptn_Username = Convert.ToString(dst.Rows[0]["EmlOptn_Username"]);
                if (dst.Rows[0]["EmlOptn_Password"] != DBNull.Value)
                    eml.EmlOptn_Password = Convert.ToString(dst.Rows[0]["EmlOptn_Password"]);
                eml.EmlOptn_TlsEnbled = Convert.ToByte(dst.Rows[0]["EmlOptn_TlsEnbled"]);
                //if (dst.Tables[0].Rows[0]["EmlOptn_MailDisply"] != DBNull.Value)
                //    eml.EmlOptn_MailDisply = Convert.ToString(dst.Tables[0].Rows[0]["EmlOptn_MailDisply"]);
                //if (dst.Tables[0].Rows[0]["EmlOptn_MailRplyTo"] != DBNull.Value)
                //    eml.EmlOptn_MailRplyTo = Convert.ToString(dst.Tables[0].Rows[0]["EmlOptn_MailRplyTo"]);
                //if (dst.Tables[0].Rows[0]["EmlOptn_Name"] != DBNull.Value)
                //    eml.EmlOptn_Name = Convert.ToString(dst.Tables[0].Rows[0]["EmlOptn_Name"]);
                //if (dst.Tables[0].Rows[0]["EmlOptn_MailRplyToDply"] != DBNull.Value)
                //    eml.EmlOptn_MailRplyToDply = eml.EmlOptn_MailRplyTo = Convert.ToString(dst.Tables[0].Rows[0]["EmlOptn_MailRplyToDply"]);
                eml.ErrorDesc = "0|Success";
            }
            
            return eml;
        }

        /// <summary>
        /// ADH - 26/07/2022 - Get All Alarm Option Names As Lookup
        /// </summary>
        /// <returns>
        /// List[AlarmOptionsLKUPS] - All Alarm Options Names in list collection
        /// </returns>
        public List<AlarmOptionsLKUPS> Get_AlarmOptionsLKUPSDtls()
        {
            List<AlarmOptionsLKUPS> Lstalm = new();
             MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            try
            {
                dst1 = db1.DBTransact("S5NTP.GetAlarmOptionsLkupsDtls", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        Lstalm = GetAllAlarmOptionsLookupDtls(dst1.Tables[0]);
                    }
                    else
                    {
                        Lstalm = new List<AlarmOptionsLKUPS>
                                        { new AlarmOptionsLKUPS
                                            {
                                                ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + " | " + dst1.Tables[0].Rows[0][1].ToString()
                                            }
                                        };
                    }
                }
                else
                {
                    Lstalm = new List<AlarmOptionsLKUPS>
                                   {
                                        new AlarmOptionsLKUPS { ErrorDesc = "-1 | No data found" }
                                    };
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - Get_AlarmOptionsLKUPSDtls", this.GetType().Name);
                Lstalm = new List<AlarmOptionsLKUPS>
                                   {
                                        new AlarmOptionsLKUPS { ErrorDesc = helper_repository.strinternalerror + " - Get_AlarmOptionsLKUPSDtls" }
                                    };
            }
            return Lstalm;
        }

        /// <summary>
        /// ADH - 26/04/2022 - get List[object] of Alarm Option Names As Lookup
        /// </summary>
        /// <param name="dataTable"></param>
        /// <returns>
        /// List[AlarmOptionsLKUPS] - extracted from DataTable
        /// </returns>

        private List<AlarmOptionsLKUPS> GetAllAlarmOptionsLookupDtls(DataTable dt)
        {
            List<AlarmOptionsLKUPS> Lstalm = new();
            Lstalm = (from rw in dt.AsEnumerable()
                      select new AlarmOptionsLKUPS()
                      {
                          AlarmOptnsLkUpsID = helper_repository.CheckForDBNull(rw["AlarmOptnsLkUpsID"]) ? Convert.ToInt32(rw["AlarmOptnsLkUpsID"]) : 0,
                          AlarmOptnsLkUps_Name = helper_repository.CheckForDBNull(rw["AlarmOptnsLkUps_Name"]) ? Convert.ToString(rw["AlarmOptnsLkUps_Name"]) : "",

                          ErrorDesc = "0|Success"

                      }).ToList();
            return Lstalm;
        }

        /// <summary>
        /// ADH -- 04/05/2022 -- Save Happy Hour Option Filters Info
        /// SMR -- 05/06/2022 -- delete previously selected record first then save the new filter selection
        /// </summary>
        /// <param name="LstHpyHrFltr">List[HappyHourFilters]</param>
        /// <returns>
        /// Comretvalues - Success/fail
        /// </returns>
        public Comretvalues HappyHourFilters_Save(List<HappyHourFilters> LstHpyHrFltr)
        {
             MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            Comretvalues cmrt = new();
            string[] arrstrbuld;
            string[] arrspname;
            int intCount = 0;
            MySqlCommand[] arrtcmddb;
            try
            {
                List<string> strlistholder = new List<string>();

                arrstrbuld = new string[LstHpyHrFltr.Count];
                arrspname = new string[LstHpyHrFltr.Count];
                arrtcmddb = new MySqlCommand[LstHpyHrFltr.Count];

                dictionputassvar.Add("intHpyHrFltrID", (int)DataTypeId.Int);
                dictionputassvar.Add("intHpyHrFltr_SalesCategoryID", (int)DataTypeId.Int);
                dictionputassvar.Add("tyintHpyHrFltr_PriceFlag", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("decHpyHrFltr_PerValue", (int)DataTypeId.Decimal);

                if (DeleteHappyHourOptionsFilterData())
                {
                    foreach (HappyHourFilters HpyHrFltr in LstHpyHrFltr)
                    {
                        strbuild.Append("1" + helper_repository.colsep + HpyHrFltr.HpyHrFltrID + helper_repository.colsep);
                        strbuild.Append("2" + helper_repository.colsep + HpyHrFltr.SalesCategoryID + helper_repository.colsep);
                        strbuild.Append("3" + helper_repository.colsep + HpyHrFltr.HpyHrFltr_PriceFlag + helper_repository.colsep);
                        strbuild.Append("4" + helper_repository.colsep + HpyHrFltr.HpyHrFltr_PerValue);

                        cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                        arrstrbuld[intCount] = strbuild.ToString();
                        arrtcmddb[intCount] = cmddb;
                        arrspname[intCount] = "S5NTP.HappyHourFilters_Save";

                        strbuild = new StringBuilder();
                        cmddb = new MySqlCommand();

                        intCount++;
                    }


                    dst1 = db1.DBTransact(arrspname, arrstrbuld, arrtcmddb, S5NTPDBMngt.IsnLevel.ReadCommited);

                    if (dst1.Tables.Count > 0)
                    {
                        cmrt.Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString();

                        //SMR - 27/04/2023 - On Every BarOption Save -- Update the cache which contains Hotel Info
                        Task.Factory.StartNew(() =>
                        {
                            brcmdOps.UpdateAllBarInfoAtCache();
                            brcmdOps.ExtApicallForAlrmSrvcUpdt();
                            // KRTK - 01/15/2025 - Added to update global options in refill adapter
                            brcmdOps.ExtApicallForCacheUpdtRfl();
                            Thread.Yield();
                        }, TaskCreationOptions.PreferFairness);
                    }
                    else
                        cmrt.Comm_ErrorDesc = "-1|Save Failed";
                }
                else
                    cmrt.Comm_ErrorDesc = "-1|Save Failed";
            }

            catch (Exception execp)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(execp, "Internal Server Error - HappyHourFilters_Save()", this.GetType().Name);
                cmrt.Comm_ErrorDesc = helper_repository.strinternalerror + "- HappyHourFilters_Save()";
            }
            return cmrt;
        }

        /// <summary>
        /// SMR - 05/06/2022 - Delete previously saved filter data
        /// </summary>
        /// <returns>
        /// bool - true (success) , false (failed)
        /// </returns>
        public bool DeleteHappyHourOptionsFilterData()
        {
            List<AlarmOptionsLKUPS> Lstalm = new();
             MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            try
            {
                dst1 = db1.DBTransact("S5NTP.HappyHourFilters_Dlt", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - DeleteHappyHourOptionsFilterData", this.GetType().Name);
                return false;
            }
        }


        /// <summary>
        /// ADH -- 06/04/2022 - Save Pms Device Info
        /// KRTK - 11/30/2023 - Added Dev_SalesOutlet property
        /// KRTK - 08/02/2024 - Added Dev_FIASInterface property - OnQ/FIAS
        /// CHAI - 03/26/2026 - Added BaseUrl,ClientId,ClientSecret,AppKey,Scope,EnterpriseId,HotelId,ChainCode,CashierId properties for OHIP
        /// </summary>
        /// <param name="dv">ConfigDevices</param>
        /// <returns>
        /// Comretvalues -- Flag -- success (id), fail (-1)
        /// </returns>
        public Comretvalues PmsDevice_Save(ConfigDevices dv)
        {
            Comretvalues cmrt = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
             MySqlCommand cmddb = new();

            try
            {
                dictionputassvar.Add("varPmsDev_Name", (int)DataTypeId.VarChar);
                dictionputassvar.Add("varPmsDev_Device", (int)DataTypeId.VarChar);
                dictionputassvar.Add("varPmsDev_Protocol", (int)DataTypeId.VarChar);
                dictionputassvar.Add("intPmsDev_CmdFrqncy", (int)DataTypeId.Int);
                dictionputassvar.Add("intPmsDev_RplyFrqncy", (int)DataTypeId.Int);
                dictionputassvar.Add("intPmsDev_DataRate", (int)DataTypeId.Int);
                dictionputassvar.Add("intPmsDev_DataBits", (int)DataTypeId.Int);
                dictionputassvar.Add("intPmsDev_StpBits", (int)DataTypeId.Int);
                dictionputassvar.Add("varPmsDev_Parity", (int)DataTypeId.VarChar);
                dictionputassvar.Add("varPmsDev_FlwCntrl", (int)DataTypeId.VarChar);
                dictionputassvar.Add("intPmsDev_RmNmSz", (int)DataTypeId.Int);
                dictionputassvar.Add("intPmsDev_LnkDwnTm", (int)DataTypeId.Int);
                dictionputassvar.Add("intPmsDev_RstrtTm", (int)DataTypeId.Int);
                dictionputassvar.Add("intPmsDev_UpdteTm", (int)DataTypeId.Int);
                dictionputassvar.Add("intPmsDev_AckWaitTm", (int)DataTypeId.Int);
                dictionputassvar.Add("intPmsDev_NakWaitTm", (int)DataTypeId.Int);
                dictionputassvar.Add("tyintPmsDev_SndSlesDrngUpdte", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("tyintPmsDev_NoRstrtMsgAtUpdte", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("varPmsDev_IpAddress", (int)DataTypeId.VarChar);
                dictionputassvar.Add("varPmsDev_IpPort", (int)DataTypeId.VarChar);
                dictionputassvar.Add("tyPmsDev_Type", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("varPmsDev_M10IPAddress", (int)DataTypeId.VarChar);
                dictionputassvar.Add("varPmsDev_M10LstnrPort", (int)DataTypeId.VarChar);
                dictionputassvar.Add("varPmsDev_Handshake", (int)DataTypeId.VarChar);
                dictionputassvar.Add("intPmsDev_PollFreq", (int)DataTypeId.Int);
                dictionputassvar.Add("decPmsDev_M10Version", (int)DataTypeId.Decimal);
                dictionputassvar.Add("intPmsDev_SalesOutlet", (int)DataTypeId.Int);
                dictionputassvar.Add("tyPmsDev_FIASInterface", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("varPmsDev_BaseUrl", (int)DataTypeId.VarChar);
                dictionputassvar.Add("varPmsDev_ClientId", (int)DataTypeId.VarChar);
                dictionputassvar.Add("varPmsDev_ClientSecret", (int)DataTypeId.VarChar);
                dictionputassvar.Add("varPmsDev_AppKey", (int)DataTypeId.VarChar);
                dictionputassvar.Add("varPmsDev_Scope", (int)DataTypeId.VarChar);
                dictionputassvar.Add("varPmsDev_EnterpriseId", (int)DataTypeId.VarChar);
                dictionputassvar.Add("varPmsDev_HotelId", (int)DataTypeId.VarChar);
                dictionputassvar.Add("varPmsDev_ChainCode", (int)DataTypeId.VarChar);
                dictionputassvar.Add("intPmsDev_CashierId", (int)DataTypeId.Int);





                strbuild.Append("1" + helper_repository.colsep + dv.Dev_Name + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + dv.Dev_Device + helper_repository.colsep);
                strbuild.Append("3" + helper_repository.colsep + dv.Dev_Protocol + helper_repository.colsep);
                strbuild.Append("4" + helper_repository.colsep + dv.Dev_CmdFrqncy + helper_repository.colsep);
                strbuild.Append("5" + helper_repository.colsep + dv.Dev_RplyFrqncy + helper_repository.colsep);
                strbuild.Append("6" + helper_repository.colsep + dv.Dev_DataRate + helper_repository.colsep);
                strbuild.Append("7" + helper_repository.colsep + dv.Dev_DataBits + helper_repository.colsep);
                strbuild.Append("8" + helper_repository.colsep + dv.Dev_StpBits + helper_repository.colsep);
                strbuild.Append("9" + helper_repository.colsep + dv.Dev_Parity + helper_repository.colsep);
                strbuild.Append("10" + helper_repository.colsep + dv.Dev_FlwCntrl + helper_repository.colsep);
                strbuild.Append("11" + helper_repository.colsep + dv.Dev_RmNmSz + helper_repository.colsep);
                strbuild.Append("12" + helper_repository.colsep + dv.Dev_LnkDwnTm + helper_repository.colsep);
                strbuild.Append("13" + helper_repository.colsep + dv.Dev_RstrtTm + helper_repository.colsep);
                strbuild.Append("14" + helper_repository.colsep + dv.Dev_UpdteTm + helper_repository.colsep);
                strbuild.Append("15" + helper_repository.colsep + dv.Dev_AckWaitTm + helper_repository.colsep);
                strbuild.Append("16" + helper_repository.colsep + dv.Dev_NakWaitTm + helper_repository.colsep);
                strbuild.Append("17" + helper_repository.colsep + dv.Dev_SndSlesDrngUpdte + helper_repository.colsep);
                strbuild.Append("18" + helper_repository.colsep + dv.Dev_NoRstrtMsgAtUpdte + helper_repository.colsep);
                strbuild.Append("19" + helper_repository.colsep + dv.Dev_IpAddress + helper_repository.colsep);
                strbuild.Append("20" + helper_repository.colsep + dv.Dev_IpPort + helper_repository.colsep);
                strbuild.Append("21" + helper_repository.colsep + dv.Dev_Type + helper_repository.colsep);
                strbuild.Append("22" + helper_repository.colsep + dv.Dev_M10IPAddress + helper_repository.colsep);
                strbuild.Append("23" + helper_repository.colsep + dv.Dev_M10LstnrPort + helper_repository.colsep);
                strbuild.Append("24" + helper_repository.colsep + dv.Dev_Handshake + helper_repository.colsep);
                strbuild.Append("25" + helper_repository.colsep + dv.Dev_PollFreq + helper_repository.colsep);
                strbuild.Append("26" + helper_repository.colsep + dv.Dev_M10Version + helper_repository.colsep);
                strbuild.Append("27" + helper_repository.colsep + dv.Dev_SalesOutlet + helper_repository.colsep);
                strbuild.Append("28" + helper_repository.colsep + dv.Dev_FIASInterface +helper_repository.colsep);
                strbuild.Append("29" + helper_repository.colsep + dv.Dev_BaseUrl + helper_repository.colsep);
                strbuild.Append("30" + helper_repository.colsep + dv.Dev_ClientId + helper_repository.colsep);
                strbuild.Append("31" + helper_repository.colsep + dv.Dev_ClientSecret + helper_repository.colsep);
                strbuild.Append("32" + helper_repository.colsep + dv.Dev_AppKey + helper_repository.colsep);
                strbuild.Append("33" + helper_repository.colsep + dv.Dev_Scope + helper_repository.colsep);
                strbuild.Append("34" + helper_repository.colsep + dv.Dev_EnterpriseId + helper_repository.colsep);
                strbuild.Append("35" + helper_repository.colsep + dv.Dev_HotelId + helper_repository.colsep);
                strbuild.Append("36" + helper_repository.colsep + dv.Dev_ChainCode + helper_repository.colsep);
                strbuild.Append("37" + helper_repository.colsep + dv.Dev_CashierId);





                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());
               

                dst1 = db1.DBTransact("S5NTP.PmsDevice_Save", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);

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
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- PmsDevice_Save", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- PmsDevice_Save" };
            }
            return cmrt;
        }

        /// <summary>
        /// KRTK - 12/06/2023 - Added Dev_SalesOutlet property
        /// KRTK - 08/02/2024 - Added Dev_FIASInterface property - OnQ/FIAS
        /// </summary>
        public Comretvalues Update_PmsDevice(ConfigDevices dv)
        {
            Comretvalues cmrt = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
             MySqlCommand cmddb = new();

            try
            {
                //dictionputassvar.Add("intPmsDevID", (int)DataTypeId.Int);
                dictionputassvar.Add("varPmsDev_Name", (int)DataTypeId.VarChar);
                dictionputassvar.Add("varPmsDev_Device", (int)DataTypeId.VarChar);
                dictionputassvar.Add("varPmsDev_Protocol", (int)DataTypeId.VarChar);
                dictionputassvar.Add("intPmsDev_CmdFrqncy", (int)DataTypeId.Int);
                dictionputassvar.Add("intPmsDev_RplyFrqncy", (int)DataTypeId.Int);
                dictionputassvar.Add("intPmsDev_DataRate", (int)DataTypeId.Int);
                dictionputassvar.Add("intPmsDev_DataBits", (int)DataTypeId.Int);
                dictionputassvar.Add("intPmsDev_StpBits", (int)DataTypeId.Int);
                dictionputassvar.Add("varPmsDev_Parity", (int)DataTypeId.VarChar);
                dictionputassvar.Add("varPmsDev_FlwCntrl", (int)DataTypeId.VarChar);
                dictionputassvar.Add("intPmsDev_RmNmSz", (int)DataTypeId.Int);
                dictionputassvar.Add("intPmsDev_LnkDwnTm", (int)DataTypeId.Int);
                dictionputassvar.Add("intPmsDev_RstrtTm", (int)DataTypeId.Int);
                dictionputassvar.Add("intPmsDev_UpdteTm", (int)DataTypeId.Int);
                dictionputassvar.Add("intPmsDev_AckWaitTm", (int)DataTypeId.Int);
                dictionputassvar.Add("intPmsDev_NakWaitTm", (int)DataTypeId.Int);
                dictionputassvar.Add("tyintPmsDev_SndSlesDrngUpdte", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("tyintPmsDev_NoRstrtMsgAtUpdte", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("varPmsDev_IpAddress", (int)DataTypeId.VarChar);
                dictionputassvar.Add("varPmsDev_IpPort", (int)DataTypeId.VarChar);
                dictionputassvar.Add("tyPmsDev_Type", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("varPmsDev_M10IPAddress", (int)DataTypeId.VarChar);
                dictionputassvar.Add("varPmsDev_M10LstnrPort", (int)DataTypeId.VarChar);
                dictionputassvar.Add("varPmsDev_Handshake", (int)DataTypeId.VarChar);
                dictionputassvar.Add("intPmsDev_PollFreq", (int)DataTypeId.Int);
                dictionputassvar.Add("decPmsDev_M10Version", (int)DataTypeId.Decimal);
                dictionputassvar.Add("intPmsDev_SalesOutlet", (int)DataTypeId.Int);
                dictionputassvar.Add("tyPmsDev_FIASInterface", (int)DataTypeId.TinyInt);


                //strbuild.Append("1" + helper_repository.colsep + dv.DevID + helper_repository.colsep);
                strbuild.Append("1" + helper_repository.colsep + dv.Dev_Name + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + dv.Dev_Device + helper_repository.colsep);
                strbuild.Append("3" + helper_repository.colsep + dv.Dev_Protocol + helper_repository.colsep);
                strbuild.Append("4" + helper_repository.colsep + dv.Dev_CmdFrqncy + helper_repository.colsep);
                strbuild.Append("5" + helper_repository.colsep + dv.Dev_RplyFrqncy + helper_repository.colsep);
                strbuild.Append("6" + helper_repository.colsep + dv.Dev_DataRate + helper_repository.colsep);
                strbuild.Append("7" + helper_repository.colsep + dv.Dev_DataBits + helper_repository.colsep);
                strbuild.Append("8" + helper_repository.colsep + dv.Dev_StpBits + helper_repository.colsep);
                strbuild.Append("9" + helper_repository.colsep + dv.Dev_Parity + helper_repository.colsep);
                strbuild.Append("10" + helper_repository.colsep + dv.Dev_FlwCntrl + helper_repository.colsep);
                strbuild.Append("11" + helper_repository.colsep + dv.Dev_RmNmSz + helper_repository.colsep);
                strbuild.Append("12" + helper_repository.colsep + dv.Dev_LnkDwnTm + helper_repository.colsep);
                strbuild.Append("13" + helper_repository.colsep + dv.Dev_RstrtTm + helper_repository.colsep);
                strbuild.Append("14" + helper_repository.colsep + dv.Dev_UpdteTm + helper_repository.colsep);
                strbuild.Append("15" + helper_repository.colsep + dv.Dev_AckWaitTm + helper_repository.colsep);
                strbuild.Append("16" + helper_repository.colsep + dv.Dev_NakWaitTm + helper_repository.colsep);
                strbuild.Append("17" + helper_repository.colsep + dv.Dev_SndSlesDrngUpdte + helper_repository.colsep);
                strbuild.Append("18" + helper_repository.colsep + dv.Dev_NoRstrtMsgAtUpdte + helper_repository.colsep);
                strbuild.Append("19" + helper_repository.colsep + dv.Dev_IpAddress + helper_repository.colsep);
                strbuild.Append("20" + helper_repository.colsep + dv.Dev_IpPort + helper_repository.colsep);
                strbuild.Append("21" + helper_repository.colsep + dv.Dev_Type + helper_repository.colsep);
                strbuild.Append("22" + helper_repository.colsep + dv.Dev_M10IPAddress + helper_repository.colsep);
                strbuild.Append("23" + helper_repository.colsep + dv.Dev_M10LstnrPort + helper_repository.colsep);
                strbuild.Append("24" + helper_repository.colsep + dv.Dev_Handshake + helper_repository.colsep);
                strbuild.Append("25" + helper_repository.colsep + dv.Dev_PollFreq + helper_repository.colsep);
                strbuild.Append("26" + helper_repository.colsep + dv.Dev_M10Version + helper_repository.colsep);
                strbuild.Append("27" + helper_repository.colsep + dv.Dev_SalesOutlet + helper_repository.colsep);
                strbuild.Append("28" + helper_repository.colsep + dv.Dev_FIASInterface);



                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.PmsDevice_Updt", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);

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
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- Update_PmsDevice", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- Update_PmsDevice" };
            }
            return cmrt;
        }


        /// <summary>
        /// RD - 28/05/2024 - Added Dev_SalesOutlet property
        /// </summary>
        public Comretvalues Update_PmsStatus(ConfigDevices dv)
        {
            Comretvalues cmrt = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
             MySqlCommand cmddb = new();

            try
            {
                dictionputassvar.Add("varPmsDev_InnerStateName", (int)DataTypeId.VarChar);


                //strbuild.Append("1" + helper_repository.colsep + dv.DevID + helper_repository.colsep);
                strbuild.Append("1" + helper_repository.colsep + dv.Dev_InnerStateName);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.PmsDevice_InnerStatUpdt", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);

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
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- Update_PmsStatus", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- Update_PmsStatus" };
            }
            return cmrt;
        }

          /// <summary>
        /// RD - 28/05/2024 - Added Dev_SalesOutlet property
        /// </summary>
        public ConfigDevices Get_PmsStatus()
        {
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
             MySqlCommand cmddb = new();
            ConfigDevices cnfg = new();
            try
            {

                dst1 = db1.DBTransact("S5NTP.GetPMStatus", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);

                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        cnfg.Dev_InnerStateName = dst1.Tables[0].Rows[0][1].ToString();
                    }
                    else
                        cnfg.ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString();
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- Get_PmsStatus", this.GetType().Name);                
            }
            return cnfg;
        }
        /// <summary>
        /// ADH -- 06/04/2022 - Get Pms Device List Details
        /// </summary>
        /// <returns>
        ///  List[ConfigDevices] -- Flag -- success (id), fail (-1)
        /// </returns>
        public ConfigDevices Get_PmsDeviceDtls()
        {

            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            ConfigDevices dv = new();
            Comretvalues cmrt = new();
            try
            {


                dst1 = db1.DBTransact("S5NTP.GetPmsDeviceDtls", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);


                if (dst1.Tables[0].Rows.Count > 0)
                {

                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        dv = GtPmsDeviceDtls(dst1);


                    }
                    else
                    {

                        cmrt = PmsDevices_Insert();
                        if (cmrt.Comm_ErrorDesc.Contains("0|Success"))
                        {
                            dv = Get_PmsDeviceDtls();

                        }
                        else
                        {
                            dv.ErrorDesc = "-1|No data found";
                        }
                        //dv.ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + " | " + dst1.Tables[0].Rows[0].ToString();
                    }
                }
                else
                {
                    dv.ErrorDesc = "-1 | Failed";

                }


            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - Get_PmsDeviceDtls()", this.GetType().Name);
                dv.ErrorDesc = helper_repository.strinternalerror + " - Get_PmsDeviceDtls() ";

            }
            return dv;
        }



        /// <summary>
        /// Get Pms Device  Details from dataset
        /// KRTK - 11/30/2023 - Added Dev_SalesOutlet property
        /// KRTK - 08/02/2024 - Added Dev_FIASInterface property - OnQ/FIAS
        /// Kokila - 03/11/2026 - Added property related to OHIP
        ///  /// CHAI - 03/26/2026 - Added BaseUrl,ClientId,ClientSecret,AppKey,Scope,EnterpriseId,HotelId,ChainCode,CashierId properties for OHIP

        /// </summary>
        /// <param name="dst1"></param>
        /// <returns></returns>
        private ConfigDevices GtPmsDeviceDtls(DataSet dst1)
        {
            ConfigDevices dv = new();
            if (dst1.Tables[0].Rows[0][0].ToString() == "0")
            {
                dv.DevID = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["PmsDevID"]) ? Convert.ToInt32(dst1.Tables[0].Rows[0]["PmsDevID"]) : 0;
                dv.Dev_Name = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["PmsDev_Name"]) ? Convert.ToString(dst1.Tables[0].Rows[0]["PmsDev_Name"]) : "";
                dv.Dev_Device = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["PmsDev_Device"]) ? Convert.ToString(dst1.Tables[0].Rows[0]["PmsDev_Device"]) : "";
                dv.Dev_Protocol = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["PmsDev_Protocol"]) ? Convert.ToString(dst1.Tables[0].Rows[0]["PmsDev_Protocol"]) : "";
                dv.Dev_FIASInterface = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["PmsDev_FIASInterface"]) ? Convert.ToInt32(dst1.Tables[0].Rows[0]["PmsDev_FIASInterface"]) : 0;
                dv.Dev_CmdFrqncy = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["PmsDev_CmdFrqncy"]) ? Convert.ToInt32(dst1.Tables[0].Rows[0]["PmsDev_CmdFrqncy"]) : 0;
                dv.Dev_RplyFrqncy = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["PmsDev_RplyFrqncy"]) ? Convert.ToInt32(dst1.Tables[0].Rows[0]["PmsDev_RplyFrqncy"]) : 0;
                dv.Dev_DataRate = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["PmsDev_DataRate"]) ? Convert.ToInt32(dst1.Tables[0].Rows[0]["PmsDev_DataRate"]) : 0;
                dv.Dev_DataBits = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["PmsDev_DataBits"]) ? Convert.ToInt32(dst1.Tables[0].Rows[0]["PmsDev_DataBits"]) : 0;
                dv.Dev_StpBits = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["PmsDev_StpBits"]) ? Convert.ToInt32(dst1.Tables[0].Rows[0]["PmsDev_StpBits"]) : 0;
                dv.Dev_Parity = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["PmsDev_Parity"]) ? Convert.ToString(dst1.Tables[0].Rows[0]["PmsDev_Parity"]) : "";
                dv.Dev_FlwCntrl = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["PmsDev_FlwCntrl"]) ? Convert.ToString(dst1.Tables[0].Rows[0]["PmsDev_FlwCntrl"]) : "";
                dv.Dev_RmNmSz = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["PmsDev_RmNmSz"]) ? Convert.ToInt32(dst1.Tables[0].Rows[0]["PmsDev_RmNmSz"]) : 0;
                dv.Dev_LnkDwnTm = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["PmsDev_LnkDwnTm"]) ? Convert.ToInt32(dst1.Tables[0].Rows[0]["PmsDev_LnkDwnTm"]) : 0;
                dv.Dev_RstrtTm = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["PmsDev_RstrtTm"]) ? Convert.ToInt32(dst1.Tables[0].Rows[0]["PmsDev_RstrtTm"]) : 0;
                dv.Dev_UpdteTm = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["PmsDev_UpdteTm"]) ? Convert.ToInt32(dst1.Tables[0].Rows[0]["PmsDev_UpdteTm"]) : 0;
                dv.Dev_AckWaitTm = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["PmsDev_AckWaitTm"]) ? Convert.ToInt32(dst1.Tables[0].Rows[0]["PmsDev_AckWaitTm"]) : 0;
                dv.Dev_NakWaitTm = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["PmsDev_NakWaitTm"]) ? Convert.ToInt32(dst1.Tables[0].Rows[0]["PmsDev_NakWaitTm"]) : 0;
                dv.Dev_SndSlesDrngUpdte = Convert.ToByte(dst1.Tables[0].Rows[0]["PmsDev_SndSlesDrngUpdte"]);
                dv.Dev_NoRstrtMsgAtUpdte = Convert.ToByte(dst1.Tables[0].Rows[0]["PmsDev_NoRstrtMsgAtUpdte"]);
                dv.Dev_IpAddress = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["PmsDev_IpAddress"]) ? Convert.ToString(dst1.Tables[0].Rows[0]["PmsDev_IpAddress"]) : "";
                dv.Dev_IpPort = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["PmsDev_IpPort"]) ? Convert.ToString(dst1.Tables[0].Rows[0]["PmsDev_IpPort"]) : "";
                dv.Dev_Type = Convert.ToByte(dst1.Tables[0].Rows[0]["PmsDev_Type"]);
                dv.Dev_M10IPAddress = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["PmsDev_M10IPAddress"]) ? Convert.ToString(dst1.Tables[0].Rows[0]["PmsDev_M10IpAddress"]) : "";
                dv.Dev_M10LstnrPort = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["PmsDev_M10LstnrPort"]) ? Convert.ToString(dst1.Tables[0].Rows[0]["PmsDev_M10LstnrPort"]) : "";
                dv.Dev_Handshake = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["PmsDev_Handshake"]) ? Convert.ToString(dst1.Tables[0].Rows[0]["PmsDev_Handshake"]) : "";
                dv.Dev_PollFreq = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["PmsDev_PollFreq"]) ? Convert.ToInt32(dst1.Tables[0].Rows[0]["PmsDev_PollFreq"]) : 0;
                dv.Dev_M10Version = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["PmsDev_M10Version"]) ? Convert.ToDecimal(dst1.Tables[0].Rows[0]["PmsDev_M10Version"]) : 0.00M;
                dv.Dev_SalesOutlet = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["PmsDev_SalesOutlet"]) ? Convert.ToInt32(dst1.Tables[0].Rows[0]["PmsDev_SalesOutlet"]) : 0;
                dv.Dev_BaseUrl= helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["PmsDev_BaseUrl"]) ? Convert.ToString(dst1.Tables[0].Rows[0]["PmsDev_BaseUrl"]) : "";
                dv.Dev_ClientId= helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["PmsDev_ClientId"]) ? Convert.ToString(dst1.Tables[0].Rows[0]["PmsDev_ClientId"]) : "";
                dv.Dev_ClientSecret= helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["PmsDev_ClientSecret"]) ? Convert.ToString(dst1.Tables[0].Rows[0]["PmsDev_ClientSecret"]) : "";
                dv.Dev_AppKey= helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["PmsDev_AppKey"]) ? Convert.ToString(dst1.Tables[0].Rows[0]["PmsDev_AppKey"]) : "";
                dv.Dev_Scope= helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["PmsDev_Scope"]) ? Convert.ToString(dst1.Tables[0].Rows[0]["PmsDev_Scope"]) : "";
                dv.Dev_EnterpriseId= helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["PmsDev_EnterpriseId"]) ? Convert.ToString(dst1.Tables[0].Rows[0]["PmsDev_EnterpriseId"]) : "";
                dv.Dev_HotelId= helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["PmsDev_HotelId"]) ? Convert.ToString(dst1.Tables[0].Rows[0]["PmsDev_HotelId"]) : "";
                dv.Dev_ChainCode= helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["PmsDev_ChainCode"]) ? Convert.ToString(dst1.Tables[0].Rows[0]["PmsDev_ChainCode"]) : "";
                dv.Dev_CashierId = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["PmsDev_CashierId"]) ? Convert.ToInt32(dst1.Tables[0].Rows[0]["PmsDev_CashierId"]) : 0;
                

                dv.ErrorDesc = "0|Success";

                //}
            }
            return dv;
        }



        /// <summary>
        /// ADH -- 06/05/2022 - Save Com2 Device Info 
        /// </summary>
        /// <param name="dv">ConfigDevices</param>
        /// <returns>
        /// Comretvalues -- Flag -- success (id), fail (-1)
        /// </returns>
        public Comretvalues Com2Device_Save(ConfigDevices dv)
        {
            Comretvalues cmrt = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
             MySqlCommand cmddb = new();

            try
            {

                dictionputassvar.Add("varComDev_Name", (int)DataTypeId.VarChar);
                dictionputassvar.Add("varComDev_Device", (int)DataTypeId.VarChar);
                dictionputassvar.Add("varComDev_Protocol", (int)DataTypeId.VarChar);
                dictionputassvar.Add("intComDev_CmdFrqncy", (int)DataTypeId.Int);
                dictionputassvar.Add("intComDev_RplyFrqncy", (int)DataTypeId.Int);
                dictionputassvar.Add("intComDev_DataRate", (int)DataTypeId.Int);
                dictionputassvar.Add("intComDev_DataBits", (int)DataTypeId.Int);
                dictionputassvar.Add("intComDev_StpBits", (int)DataTypeId.Int);
                dictionputassvar.Add("varComDev_Parity", (int)DataTypeId.VarChar);
                dictionputassvar.Add("varComDev_FlwCntrl", (int)DataTypeId.VarChar);
                dictionputassvar.Add("intComDev_RmNmSz", (int)DataTypeId.Int);
                dictionputassvar.Add("intComDev_LnkDwnTm", (int)DataTypeId.Int);
                dictionputassvar.Add("intComDev_RstrtTm", (int)DataTypeId.Int);
                dictionputassvar.Add("intComDev_UpdteTm", (int)DataTypeId.Int);
                dictionputassvar.Add("intComDev_AckWaitTm", (int)DataTypeId.Int);
                dictionputassvar.Add("intComDev_NakWaitTm", (int)DataTypeId.Int);
                dictionputassvar.Add("tyintComDev_SndSlesDrngUpdte", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("tyintComDev_NoRstrtMsgAtUpdte", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("varComDev_IpAddress", (int)DataTypeId.VarChar);
                dictionputassvar.Add("varComDev_IpPort", (int)DataTypeId.VarChar);


                strbuild.Append("1" + helper_repository.colsep + dv.Dev_Name + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + dv.Dev_Device + helper_repository.colsep);
                strbuild.Append("3" + helper_repository.colsep + dv.Dev_Protocol + helper_repository.colsep);
                strbuild.Append("4" + helper_repository.colsep + dv.Dev_CmdFrqncy + helper_repository.colsep);
                strbuild.Append("5" + helper_repository.colsep + dv.Dev_RplyFrqncy + helper_repository.colsep);
                strbuild.Append("6" + helper_repository.colsep + dv.Dev_DataRate + helper_repository.colsep);
                strbuild.Append("7" + helper_repository.colsep + dv.Dev_DataBits + helper_repository.colsep);
                strbuild.Append("8" + helper_repository.colsep + dv.Dev_StpBits + helper_repository.colsep);
                strbuild.Append("9" + helper_repository.colsep + dv.Dev_Parity + helper_repository.colsep);
                strbuild.Append("10" + helper_repository.colsep + dv.Dev_FlwCntrl + helper_repository.colsep);
                strbuild.Append("11" + helper_repository.colsep + dv.Dev_RmNmSz + helper_repository.colsep);
                strbuild.Append("12" + helper_repository.colsep + dv.Dev_LnkDwnTm + helper_repository.colsep);
                strbuild.Append("13" + helper_repository.colsep + dv.Dev_RstrtTm + helper_repository.colsep);
                strbuild.Append("14" + helper_repository.colsep + dv.Dev_UpdteTm + helper_repository.colsep);
                strbuild.Append("15" + helper_repository.colsep + dv.Dev_AckWaitTm + helper_repository.colsep);
                strbuild.Append("16" + helper_repository.colsep + dv.Dev_NakWaitTm + helper_repository.colsep);
                strbuild.Append("17" + helper_repository.colsep + dv.Dev_SndSlesDrngUpdte + helper_repository.colsep);
                strbuild.Append("18" + helper_repository.colsep + dv.Dev_NoRstrtMsgAtUpdte + helper_repository.colsep);
                strbuild.Append("19" + helper_repository.colsep + dv.Dev_IpAddress + helper_repository.colsep);
                strbuild.Append("20" + helper_repository.colsep + dv.Dev_IpPort);


                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.Com2Device_Save", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);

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
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- Com2Device_Save", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- Com2Device_Save" };
            }
            return cmrt;
        }

        /// <summary>
        /// ADH -- 06/05/2022 - Get Com2 Device Details
        /// </summary>
        /// <returns>
        ///  ConfigDevices -- Flag -- success (id), fail (-1)
        /// </returns>
        public ConfigDevices Get_Com2DeviceDtls()
        {

             MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            ConfigDevices dv = new();
            try
            {


                dst1 = db1.DBTransact("S5NTP.GetCom2DeviceDtls", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);

                if (dst1.Tables[0].Rows.Count > 0)
                {

                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        dv = GetCom2DeviceDetails(dst1);
                    }
                    else
                    {
                        dv.ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString();
                    }
                }
                else
                {
                    dv.ErrorDesc = "-1|Save Failed";
                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - Get_Com2DeviceDtls()", this.GetType().Name);
                dv.ErrorDesc = helper_repository.strinternalerror + " - Get_Com2DeviceDtls() ";
            }
            return dv;
        }

        /// <summary>
        /// Get Com2 Device  Details from dataset
        /// </summary>
        /// <param name="dst1"></param>
        /// <returns></returns>
        private ConfigDevices GetCom2DeviceDetails(DataSet dst1)
        {
            ConfigDevices dv = new();
            if (dst1.Tables[0].Rows[0][0].ToString() == "0")
            {
                dv.DevID = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["ComDevID"]) ? Convert.ToInt32(dst1.Tables[0].Rows[0]["ComDevID"]) : 0;
                dv.Dev_Name = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["ComDev_Name"]) ? Convert.ToString(dst1.Tables[0].Rows[0]["ComDev_Name"]) : "";
                dv.Dev_Device = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["ComDev_Device"]) ? Convert.ToString(dst1.Tables[0].Rows[0]["ComDev_Device"]) : "";
                dv.Dev_Protocol = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["ComDev_Protocol"]) ? Convert.ToString(dst1.Tables[0].Rows[0]["ComDev_Protocol"]) : "";
                dv.Dev_CmdFrqncy = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["ComDev_CmdFrqncy"]) ? Convert.ToInt32(dst1.Tables[0].Rows[0]["ComDev_CmdFrqncy"]) : 0;
                dv.Dev_RplyFrqncy = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["ComDev_RplyFrqncy"]) ? Convert.ToInt32(dst1.Tables[0].Rows[0]["ComDev_RplyFrqncy"]) : 0;
                dv.Dev_DataRate = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["ComDev_DataRate"]) ? Convert.ToInt32(dst1.Tables[0].Rows[0]["ComDev_DataRate"]) : 0;
                dv.Dev_DataBits = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["ComDev_DataBits"]) ? Convert.ToInt32(dst1.Tables[0].Rows[0]["ComDev_DataBits"]) : 0;
                dv.Dev_StpBits = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["ComDev_StpBits"]) ? Convert.ToInt32(dst1.Tables[0].Rows[0]["ComDev_StpBits"]) : 0;
                dv.Dev_Parity = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["ComDev_Parity"]) ? Convert.ToString(dst1.Tables[0].Rows[0]["ComDev_Parity"]) : "";
                dv.Dev_FlwCntrl = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["ComDev_FlwCntrl"]) ? Convert.ToString(dst1.Tables[0].Rows[0]["ComDev_FlwCntrl"]) : "";

                dv.Dev_RmNmSz = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["ComDev_RmNmSz"]) ? Convert.ToInt32(dst1.Tables[0].Rows[0]["ComDev_RmNmSz"]) : 0;
                dv.Dev_LnkDwnTm = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["ComDev_LnkDwnTm"]) ? Convert.ToInt32(dst1.Tables[0].Rows[0]["ComDev_LnkDwnTm"]) : 0;
                dv.Dev_RstrtTm = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["ComDev_RstrtTm"]) ? Convert.ToInt32(dst1.Tables[0].Rows[0]["ComDev_RstrtTm"]) : 0;
                dv.Dev_UpdteTm = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["ComDev_UpdteTm"]) ? Convert.ToInt32(dst1.Tables[0].Rows[0]["ComDev_UpdteTm"]) : 0;
                dv.Dev_AckWaitTm = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["ComDev_AckWaitTm"]) ? Convert.ToInt32(dst1.Tables[0].Rows[0]["ComDev_AckWaitTm"]) : 0;
                dv.Dev_NakWaitTm = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["ComDev_NakWaitTm"]) ? Convert.ToInt32(dst1.Tables[0].Rows[0]["ComDev_NakWaitTm"]) : 0;
                dv.Dev_SndSlesDrngUpdte = Convert.ToByte(dst1.Tables[0].Rows[0]["ComDev_SndSlesDrngUpdte"]);
                dv.Dev_NoRstrtMsgAtUpdte = Convert.ToByte(dst1.Tables[0].Rows[0]["ComDev_NoRstrtMsgAtUpdte"]);
                dv.Dev_IpAddress = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["ComDev_IpAddress"]) ? Convert.ToString(dst1.Tables[0].Rows[0]["ComDev_IpAddress"]) : "";
                dv.Dev_IpPort = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["ComDev_IpPort"]) ? Convert.ToString(dst1.Tables[0].Rows[0]["ComDev_IpPort"]) : "";


                dv.ErrorDesc = "0|Success";

            }
            return dv;
        }

        /// <summary>
        /// ADH -- 06/05/2022 - Save Com1 Device Info 
        /// </summary>
        /// <param name="dv">ConfigDevices</param>
        /// <returns>
        /// Comretvalues -- Flag -- success (id), fail (-1)
        /// </returns>
        public Comretvalues Com1Device_Save(ConfigDevices dv)
        {
            Comretvalues cmrt = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
             MySqlCommand cmddb = new();

            try
            {

                dictionputassvar.Add("varCom1Dev_Name", (int)DataTypeId.VarChar);
                dictionputassvar.Add("varCom1Dev_Device", (int)DataTypeId.VarChar);
                dictionputassvar.Add("varCom1Dev_Protocol", (int)DataTypeId.VarChar);
                dictionputassvar.Add("intCom1Dev_CmdFrqncy", (int)DataTypeId.Int);
                dictionputassvar.Add("intCom1Dev_RplyFrqncy", (int)DataTypeId.Int);
                dictionputassvar.Add("intCom1Dev_DataRate", (int)DataTypeId.Int);
                dictionputassvar.Add("intCom1Dev_DataBits", (int)DataTypeId.Int);
                dictionputassvar.Add("intCom1Dev_StpBits", (int)DataTypeId.Int);
                dictionputassvar.Add("varCom1Dev_Parity", (int)DataTypeId.VarChar);
                dictionputassvar.Add("varCom1Dev_FlwCntrl", (int)DataTypeId.VarChar);
                dictionputassvar.Add("intCom1Dev_RmNmSz", (int)DataTypeId.Int);
                dictionputassvar.Add("intCom1Dev_LnkDwnTm", (int)DataTypeId.Int);
                dictionputassvar.Add("intCom1Dev_RstrtTm", (int)DataTypeId.Int);
                dictionputassvar.Add("intCom1Dev_UpdteTm", (int)DataTypeId.Int);
                dictionputassvar.Add("intCom1Dev_AckWaitTm", (int)DataTypeId.Int);
                dictionputassvar.Add("intCom1Dev_NakWaitTm", (int)DataTypeId.Int);
                dictionputassvar.Add("tyintCom1Dev_SndSlesDrngUpdte", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("tyintCom1Dev_NoRstrtMsgAtUpdte", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("varCom1Dev_IpAddress", (int)DataTypeId.VarChar);
                dictionputassvar.Add("varCom1Dev_IpPort", (int)DataTypeId.VarChar);


                strbuild.Append("1" + helper_repository.colsep + dv.Dev_Name + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + dv.Dev_Device + helper_repository.colsep);
                strbuild.Append("3" + helper_repository.colsep + dv.Dev_Protocol + helper_repository.colsep);
                strbuild.Append("4" + helper_repository.colsep + dv.Dev_CmdFrqncy + helper_repository.colsep);
                strbuild.Append("5" + helper_repository.colsep + dv.Dev_RplyFrqncy + helper_repository.colsep);
                strbuild.Append("6" + helper_repository.colsep + dv.Dev_DataRate + helper_repository.colsep);
                strbuild.Append("7" + helper_repository.colsep + dv.Dev_DataBits + helper_repository.colsep);
                strbuild.Append("8" + helper_repository.colsep + dv.Dev_StpBits + helper_repository.colsep);
                strbuild.Append("9" + helper_repository.colsep + dv.Dev_Parity + helper_repository.colsep);
                strbuild.Append("10" + helper_repository.colsep + dv.Dev_FlwCntrl + helper_repository.colsep);
                strbuild.Append("11" + helper_repository.colsep + dv.Dev_RmNmSz + helper_repository.colsep);
                strbuild.Append("12" + helper_repository.colsep + dv.Dev_LnkDwnTm + helper_repository.colsep);
                strbuild.Append("13" + helper_repository.colsep + dv.Dev_RstrtTm + helper_repository.colsep);
                strbuild.Append("14" + helper_repository.colsep + dv.Dev_UpdteTm + helper_repository.colsep);
                strbuild.Append("15" + helper_repository.colsep + dv.Dev_AckWaitTm + helper_repository.colsep);
                strbuild.Append("16" + helper_repository.colsep + dv.Dev_NakWaitTm + helper_repository.colsep);
                strbuild.Append("17" + helper_repository.colsep + dv.Dev_SndSlesDrngUpdte + helper_repository.colsep);
                strbuild.Append("18" + helper_repository.colsep + dv.Dev_NoRstrtMsgAtUpdte + helper_repository.colsep);
                strbuild.Append("19" + helper_repository.colsep + dv.Dev_IpAddress + helper_repository.colsep);
                strbuild.Append("20" + helper_repository.colsep + dv.Dev_IpPort);


                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.Com1Device_Save", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);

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
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- Com1Device_Save", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- Com1Device_Save" };
            }
            return cmrt;
        }

        /// <summary>
        /// ADH -- 06/05/2022 - Get Com1 Device Details
        /// </summary>
        /// <returns>
        ///  ConfigDevices -- Flag -- success (id), fail (-1)
        /// </returns>
        public ConfigDevices Get_Com1DeviceDtls()
        {

             MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            ConfigDevices dv = new();
            try
            {


                dst1 = db1.DBTransact("S5NTP.GetCom1DeviceDtls", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);

                if (dst1.Tables[0].Rows.Count > 0)
                {

                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        dv = GetCom1DeviceDetails(dst1);
                    }
                    else
                    {
                        dv.ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString();
                    }
                }
                else
                {
                    dv.ErrorDesc = "-1|Save Failed";
                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - Get_Com1DeviceDtls()", this.GetType().Name);
                dv.ErrorDesc = helper_repository.strinternalerror + " - Get_Com1DeviceDtls() ";
            }
            return dv;
        }

        /// <summary>
        /// Get Com1 Device  Details from dataset
        /// </summary>
        /// <param name="dst1"></param>
        /// <returns></returns>
        private ConfigDevices GetCom1DeviceDetails(DataSet dst1)
        {
            ConfigDevices dv = new();
            if (dst1.Tables[0].Rows[0][0].ToString() == "0")
            {
                dv.DevID = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["Com1DevID"]) ? Convert.ToInt32(dst1.Tables[0].Rows[0]["Com1DevID"]) : 0;
                dv.Dev_Name = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["Com1Dev_Name"]) ? Convert.ToString(dst1.Tables[0].Rows[0]["Com1Dev_Name"]) : "";
                dv.Dev_Device = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["Com1Dev_Device"]) ? Convert.ToString(dst1.Tables[0].Rows[0]["Com1Dev_Device"]) : "";
                dv.Dev_Protocol = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["Com1Dev_Protocol"]) ? Convert.ToString(dst1.Tables[0].Rows[0]["Com1Dev_Protocol"]) : "";
                dv.Dev_CmdFrqncy = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["Com1Dev_CmdFrqncy"]) ? Convert.ToInt32(dst1.Tables[0].Rows[0]["Com1Dev_CmdFrqncy"]) : 0;
                dv.Dev_RplyFrqncy = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["Com1Dev_RplyFrqncy"]) ? Convert.ToInt32(dst1.Tables[0].Rows[0]["Com1Dev_RplyFrqncy"]) : 0;
                dv.Dev_DataRate = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["Com1Dev_DataRate"]) ? Convert.ToInt32(dst1.Tables[0].Rows[0]["Com1Dev_DataRate"]) : 0;
                dv.Dev_DataBits = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["Com1Dev_DataBits"]) ? Convert.ToInt32(dst1.Tables[0].Rows[0]["Com1Dev_DataBits"]) : 0;
                dv.Dev_StpBits = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["Com1Dev_StpBits"]) ? Convert.ToInt32(dst1.Tables[0].Rows[0]["Com1Dev_StpBits"]) : 0;
                dv.Dev_Parity = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["Com1Dev_Parity"]) ? Convert.ToString(dst1.Tables[0].Rows[0]["Com1Dev_Parity"]) : "";
                dv.Dev_FlwCntrl = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["Com1Dev_FlwCntrl"]) ? Convert.ToString(dst1.Tables[0].Rows[0]["Com1Dev_FlwCntrl"]) : "";

                dv.Dev_RmNmSz = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["Com1Dev_RmNmSz"]) ? Convert.ToInt32(dst1.Tables[0].Rows[0]["Com1Dev_RmNmSz"]) : 0;
                dv.Dev_LnkDwnTm = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["Com1Dev_LnkDwnTm"]) ? Convert.ToInt32(dst1.Tables[0].Rows[0]["Com1Dev_LnkDwnTm"]) : 0;
                dv.Dev_RstrtTm = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["Com1Dev_RstrtTm"]) ? Convert.ToInt32(dst1.Tables[0].Rows[0]["Com1Dev_RstrtTm"]) : 0;
                dv.Dev_UpdteTm = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["Com1Dev_UpdteTm"]) ? Convert.ToInt32(dst1.Tables[0].Rows[0]["Com1Dev_UpdteTm"]) : 0;
                dv.Dev_AckWaitTm = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["Com1Dev_AckWaitTm"]) ? Convert.ToInt32(dst1.Tables[0].Rows[0]["Com1Dev_AckWaitTm"]) : 0;
                dv.Dev_NakWaitTm = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["Com1Dev_NakWaitTm"]) ? Convert.ToInt32(dst1.Tables[0].Rows[0]["Com1Dev_NakWaitTm"]) : 0;
                dv.Dev_SndSlesDrngUpdte = Convert.ToByte(dst1.Tables[0].Rows[0]["Com1Dev_SndSlesDrngUpdte"]);
                dv.Dev_NoRstrtMsgAtUpdte = Convert.ToByte(dst1.Tables[0].Rows[0]["Com1Dev_NoRstrtMsgAtUpdte"]);
                dv.Dev_IpAddress = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["Com1Dev_IpAddress"]) ? Convert.ToString(dst1.Tables[0].Rows[0]["Com1Dev_IpAddress"]) : "";
                dv.Dev_IpPort = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["Com1Dev_IpPort"]) ? Convert.ToString(dst1.Tables[0].Rows[0]["Com1Dev_IpPort"]) : "";

                dv.ErrorDesc = "0|Success";

            }
            return dv;
        }
        /// <summary>
        /// KRTK - 16/01/2023 - Gets all info of the Hotel
        /// KRTK - 02/18/2025 - Added GlbOpn_Zigbee
        /// KRTK - 03/12/2025 - Changed GlbOpn_Zigbee to GlbOpn_Network
        /// MR  -  08/20/2025 - Added conditions based on data present in the tables
        /// </summary>
        /// <returns>
        /// [HotelModel] - Returns a HotelModel object containing Hotel information
        /// </returns>
        public HotelModel GetHotelData()
        {
            HotelModel Htl = new();
             MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            try
            {

                dst1 = db1.DBTransact("S5NTP.GetHotelData", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
                if (dst1.Tables.Count >= 4)
                {
                    DataTable adr = dst1.Tables[0];
                    DataTable gblo = dst1.Tables[1];
                    DataTable bro = dst1.Tables[2];
                    DataTable emlo = dst1.Tables[3];
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0" || dst1.Tables[1].Rows[0][0].ToString() == "0" 
                        || dst1.Tables[2].Rows[0][0].ToString() == "0" || dst1.Tables[3].Rows[0][0].ToString() == "0")
                    {
                        Addresses adrobj = new();
                        List<GlobalOption> gblobj = new();
                        List<BarOptions> brobj = new();
                        EmailOptions emlobj = new();

                        if (adr.Rows.Count > 0)
                        {
                            adrobj = GetAddressesDetails(adr);
                        }
                        if (gblo.Rows.Count > 0)
                        {
                            gblobj = GetAllGlobalOptions(gblo);
                        }
                        if (bro.Rows.Count > 0)
                        {
                            brobj = GetAllBarOptions(bro);
                        }
                        if (emlo.Rows.Count > 0)
                        {
                            emlobj = GetAllEmailOptionsDetails(emlo);
                        }

                        if (adrobj.ADRID > 0)
                        {
                            Htl.ADRID = adrobj.ADRID;
                            Htl.ADR_HtlName = adrobj.ADR_HtlName;
                            Htl.ADR_PrntHdr = adrobj.ADR_PrntHdr;
                            Htl.ADR_PaprSz = adrobj.ADR_PaprSz;
                            Htl.ADR_Address = adrobj.ADR_Address;
                            Htl.ADR_TlePhn = adrobj.ADR_TlePhn;
                            Htl.ADR_Fx = adrobj.ADR_Fx;
                            Htl.ADR_Mdem = adrobj.ADR_Mdem;
                            Htl.ADR_Cntct = adrobj.ADR_Cntct;
                            Htl.ADR_Email = adrobj.ADR_Email;
                            Htl.ErrorDesc = adrobj.ErrorDesc;
                        }

                        if (gblobj.Count > 0)
                        {
                            Htl.GlbOpnID = gblobj[0].GlbOpnID;
                            Htl.GlbOpn_DfultGstAcc = gblobj[0].GlbOpn_DfultGstAcc;
                            Htl.GlbOpn_LckBrsIntvl = gblobj[0].GlbOpn_LckBrsIntvl;
                            Htl.GlbOpn_LckBrsIntvl_str = gblobj[0].GlbOpn_LckBrsIntvl_str;
                            Htl.GlbOpn_LckOnStdBy = gblobj[0].GlbOpn_LckOnStdBy;
                            Htl.GlbOpn_UseAccessLcks = gblobj[0].GlbOpn_UseAccessLcks;
                            Htl.GlbOpn_PmsPrcIncludeTx = gblobj[0].GlbOpn_PmsPrcIncludeTx;
                            Htl.GlbOpn_AlwnceMsgFrmPms = gblobj[0].GlbOpn_AlwnceMsgFrmPms;
                            Htl.GlbOpn_SndOcclnMsgToPms = gblobj[0].GlbOpn_SndOcclnMsgToPms;
                            Htl.GlbOpn_HideTabs = gblobj[0].GlbOpn_HideTabs;
                            Htl.GlbOpn_ShwPopUps = gblobj[0].GlbOpn_ShwPopUps;
                            Htl.GlbOpn_SlesPrcIncldTx = gblobj[0].GlbOpn_SlesPrcIncldTx;
                            Htl.GlbOpn_SndTotlSleToPms = gblobj[0].GlbOpn_SndTotlSleToPms;
                            Htl.GlbOpn_SfeSleChrgBySty = gblobj[0].GlbOpn_SfeSleChrgBySty;
                            Htl.GlbOpn_ScrtyLckOnChkn = gblobj[0].GlbOpn_ScrtyLckOnChkn;
                            Htl.GlbOpn_TooMnySlesTm = gblobj[0].GlbOpn_TooMnySlesTm;
                            Htl.GlbOpn_TooMnySlesNm = gblobj[0].GlbOpn_TooMnySlesNm;
                            Htl.GlbOpn_Currency = gblobj[0].GlbOpn_Currency;
                            Htl.GlbOpn_CurreDec = gblobj[0].GlbOpn_CurreDec;
                            Htl.GlbOpn_MxmumTmBtwnRfl = gblobj[0].GlbOpn_MxmumTmBtwnRfl;
                            Htl.GlbOpn_AutmBrRst = gblobj[0].GlbOpn_AutmBrRst;
                            Htl.GlbOpn_AutmBrRstDely = gblobj[0].GlbOpn_AutmBrRstDely;
                            Htl.GlbOpn_LckBrsForNght = gblobj[0].GlbOpn_LckBrsForNght;
                            Htl.GlbOpn_IncldeRplcmntInReflLst = gblobj[0].GlbOpn_IncldeRplcmntInReflLst;
                            Htl.GlbOpn_IncldeGstLocInRefLst = gblobj[0].GlbOpn_IncldeGstLocInRefLst;
                            Htl.GlbOpn_BrLckPolcy = gblobj[0].GlbOpn_BrLckPolcy;
                            Htl.GlbOpn_EnbleStckCntrol = gblobj[0].GlbOpn_EnbleStckCntrol;
                            Htl.GlbOpn_EnbleGstLocs = gblobj[0].GlbOpn_EnbleGstLocs;
                            Htl.GlbOpn_IncldeMsConfgInReprts = gblobj[0].GlbOpn_IncldeMsConfgInReprts;
                            Htl.GlbOpn_EnbleAutmtedMntnceReprts = gblobj[0].GlbOpn_EnbleAutmtedMntnceReprts;
                            Htl.GlbOpn_SndTxToPms = gblobj[0].GlbOpn_SndTxToPms;
                            Htl.GlbOpn_SndSrvceChrgeToPms = gblobj[0].GlbOpn_SndSrvceChrgeToPms;
                            Htl.GlbOpn_HlloCommdIntrvl = gblobj[0].GlbOpn_HlloCommdIntrvl;
                            Htl.GlbOpn_KpAlveThrdSlep = gblobj[0].GlbOpn_KpAlveThrdSlep;
                            Htl.GlbOpn_ShwPrductExpirtionFtures = gblobj[0].GlbOpn_ShwPrductExpirtionFtures;
                            Htl.GlbOpn_EnbleCndtnalRefls = gblobj[0].GlbOpn_EnbleCndtnalRefls;
                            Htl.GlbOpn_SndMnthLyRprts = gblobj[0].GlbOpn_SndMnthLyRprts;
                            Htl.GlbOpn_SndMnthLyRprts_str = gblobj[0].GlbOpn_SndMnthLyRprts_str;
                            Htl.GlbOpn_ApiKey = gblobj[0].GlbOpn_ApiKey;
                            Htl.GlbOpn_TrnOnUdpBrPlling = gblobj[0].GlbOpn_TrnOnUdpBrPlling;
                            Htl.GlbOpn_LckBrAt = gblobj[0].GlbOpn_LckBrAt;
                            Htl.GlbOpn_LckBrAt_str = gblobj[0].GlbOpn_LckBrAt_str;
                            Htl.GlbOpn_UnlckBrAt = gblobj[0].GlbOpn_UnlckBrAt;
                            Htl.GlbOpn_UnlckBrAt_str = gblobj[0].GlbOpn_UnlckBrAt_str;
                            Htl.GlbOpn_AutmtedMntnceRprtRnTme = gblobj[0].GlbOpn_AutmtedMntnceRprtRnTme;
                            Htl.GlbOpn_AutmtedMntnceRprtRnTme_str = gblobj[0].GlbOpn_AutmtedMntnceRprtRnTme_str;
                            Htl.GlbOpn_RptDtFormat = gblobj[0].GlbOpn_RptDtFormat;
                            Htl.GlbOpn_Cooling = gblobj[0].GlbOpn_Cooling;
                            Htl.GlbOpn_Temp = gblobj[0].GlbOpn_Temp;
                            Htl.GlbOpn_Vrnce = gblobj[0].GlbOpn_Vrnce;
                            Htl.GlbOptn_DualBar = gblobj[0].GlbOptn_DualBar;
                            Htl.GlbOpn_GuestMins = gblobj[0].GlbOpn_GuestMins;
                            Htl.GlbOpn_HouseAccDelay = gblobj[0].GlbOpn_HouseAccDelay;
                            Htl.GlbOpn_ChkType = gblobj[0].GlbOpn_ChkType;
                            Htl.GlbOpn_Network = gblobj[0].GlbOpn_Network;
                        }

                        if (brobj.Count > 0)
                        {
                            Htl.BarOptnID = brobj[0].BarOptnID;
                            Htl.BarOptn_VndTmOut = brobj[0].BarOptn_VndTmOut;
                            Htl.IntrLghtLvl = brobj[0].IntrLghtLvl;
                            Htl.ExtrLghtLvl = brobj[0].ExtrLghtLvl;
                        }

                        if (emlobj.EmlOptnID > 0)
                        {
                            Htl.EmlOptnID = emlobj.EmlOptnID;
                            Htl.EmlOptn_SmtpHost = emlobj.EmlOptn_SmtpHost;
                            Htl.EmlOptn_SmtpPort = emlobj.EmlOptn_SmtpPort;
                            Htl.EmlOptn_Username = emlobj.EmlOptn_Username;
                            Htl.EmlOptn_Password = emlobj.EmlOptn_Password;
                            Htl.EmlOptn_TlsEnbled = emlobj.EmlOptn_TlsEnbled;
                            Htl.EmlOptn_MailDisply = emlobj.EmlOptn_MailDisply;
                            Htl.EmlOptn_Name = emlobj.EmlOptn_Name;
                            Htl.EmlOptn_MailRplyTo = emlobj.EmlOptn_MailRplyTo;
                            Htl.EmlOptn_MailRplyToDply = emlobj.EmlOptn_MailRplyToDply;
                        }

                     

                        Htl.Misc_StctChkCntr = 0;
                        Htl.Misc_StctTrnCntr = 0;
                        Htl.Misc_Id = 0;
                        Htl.Misc_PstdTrnCntr = 0;
                        Htl.Misc_PstdTrnTyp2 = "Total Check";
                        Htl.Misc_IsPmsTmDlyEnbld = true;
                        Htl.Misc_IsPmsTmDly = 0;
                        Htl.Misc_IsPmsLdngZroRmMsg = true;
                        Htl.Misc_IsChkOtUpdtEnbld = true;
                        Htl.Misc_ChkOtUpdtDys = 0;
                        Htl.Misc_IsBrPlngEnbld = true;
                        Htl.Misc_BrPlngIntvl = 0;
                        Htl.Misc_MyIsBrEvntPlngEnbld = true;
                        Htl.Misc_BrEvntPlngIntvrl = 0;
                        Htl.Misc_SltctdPrntr = "dummy data";
                        Htl.Misc_RmtoChkTmStmp = helper_repository.datetimedefault();
                        Htl.Misc_TlphnyMnRmDgts = 0;
                        Htl.Misc_TlphnyMxRmDgts = 0;
                        Htl.Misc_TlphnyMnPrdDgts = 0;
                        Htl.Misc_TlphnyMxPrdDgts = 0;
                        Htl.Misc_FlBckpDir = "dummy data";
                        Htl.Misc_MinTemp = 0;
                        Htl.Misc_MaxTemp = 0;
                        Htl.Misc_MyIsEnbldSndVdToPms = true;
                        Htl.Misc_MyIsEnbldRestckInvOnVd = true;
                        Htl.Misc_MyIsEnbldHdPhn = true;
                        Htl.Misc_myAtmdtBrDfltIpAdd = "dummy data";
                        Htl.Misc_SysTyp = "MCS";
                        Htl.Misc_PmsLsOfln = true;
                        Htl.Misc_SttcPmsLsOfln = true;
                        Htl.Misc_PmsDnChksTrshld = 0;
                        Htl.Misc_LstPmsAdptTmstmp = helper_repository.datetimedefault();
                        Htl.Misc_SttcLstPmsAdptTmstmp = helper_repository.datetimedefault();
                        Htl.Misc_MyChrgRstckFee = true;
                        Htl.Misc_MyRstckFee = 0;
                        Htl.Misc_StckPhnValue = "dummy data";
                        Htl.Misc_myReStckngFeePrdCtgry = "dummy data";
                        Htl.Misc_myReStckngFeeSaleCtgry = "dummy data";
                        Htl.Misc_MaxNmBckps = "dummy data";
                        Htl.Misc_MaxAgeBckps = 0;
                        Htl.Misc_VndTmOt = 0;
                        Htl.Misc_LicenseCode = "dummy data";
                        Htl.Misc_OtgngPrcThrdCount = 0;
                        Htl.Misc_IncmngPrcThrdCount = 0;
                        Htl.Misc_WrtDbgLines = true;
                        Htl.Misc_ClrOutsndgCmdInt = 0;
                        Htl.Misc_PshlrShlf = true;
                        Htl.Misc_SndKpAlvPlgns = true;
                        Htl.Misc_GtPlgnAdrsSlp = 0;
                        Htl.Misc_HideRSC = true;
                        Htl.Misc_IncmngMsgNumThrds = 0;
                        Htl.Misc_BckUpStrtTm = "dummy data";

                        Htl.ErrorDesc = "0|Success";
                    }
                    else
                    {
                        Htl.ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString();
                    }
                }
                else
                {
                    Htl.ErrorDesc = "-1|No data found";
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GetHotelData", this.GetType().Name);
                Htl.ErrorDesc = helper_repository.strinternalerror + "- GetHotelData";
            }
            return Htl;
        }


        /// <summary>
        /// ADH -- 22/11/2023 - Save Com Devices Info 
        /// </summary>
        /// <returns>
        /// Comretvalues -- Flag -- success (id), fail (-1)
        /// </returns>
        public Comretvalues PmsDevices_Insert()
        {
            Comretvalues cmrt = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            string[] DeviceNames;
             MySqlCommand cmddb = new();
            ConfigDevices dv = new();
            List<ConfigDevices> LstCfigDv = new();
            string[] arrstrbuld;
            string[] arrspname;
            int intCount = 0;
            MySqlCommand[] arrtcmddb;

            try
            {

                using (ManagementObjectSearcher searcher = new ManagementObjectSearcher("SELECT * FROM Win32_PnPEntity WHERE Caption LIKE '%(COM%' AND Name LIKE '%USB%' AND NOT Caption LIKE '%Bluetooth%'"))
                {
                    ManagementObjectCollection ports = searcher.Get();

                    foreach (ManagementObject port in ports)
                    {
                        string deviceName = port["Name"] as string;
                        string deviceId = port["PNPDeviceID"] as string;

                        // Check if the device is a USB-to-Serial (COM) port
                        if (deviceId.Contains("VID_") && deviceId.Contains("PID_"))
                        {
                            string portName = helper_repository.ExtractPortName(deviceName);
                            using (SerialPort serialPort = new SerialPort(portName))
                            {
                                try
                                {
                                    // Get the COM port number from the device name

                                    // Check if the port name is valid
                                    if (!string.IsNullOrEmpty(portName))
                                    {

                                        //serialPort.PortName = portName;
                                        serialPort.ReadTimeout = 60000;
                                        serialPort.WriteTimeout = 60000;
                                        serialPort.Open();

                                        dv.Dev_Name = serialPort.PortName;
                                        dv.Dev_DataRate = serialPort.BaudRate;
                                        dv.Dev_DataBits = serialPort.DataBits;
                                        dv.Dev_Parity = Enum.GetName(typeof(Parity), serialPort.Parity);
                                        dv.Dev_StpBits = (int)serialPort.StopBits;
                                        dv.Dev_FlwCntrl = Enum.GetName(typeof(Handshake), serialPort.Handshake);


                                        LstCfigDv.Add(dv);
                                    }
                                }
                                catch (Exception ex)
                                {
                                    // Handle exceptions if needed
                                    Console.WriteLine($"Error accessing port: {ex.Message}");
                                }
                                finally
                                {
                                    serialPort.Close();
                                }
                            }
                        }
                    }
                }

                List<string> strlistholder = new List<string>();

                arrstrbuld = new string[LstCfigDv.Count];
                arrspname = new string[LstCfigDv.Count];
                arrtcmddb = new MySqlCommand[LstCfigDv.Count];


                dictionputassvar.Add("varPmsDev_Name", (int)DataTypeId.VarChar);
                dictionputassvar.Add("intPmsDev_DataRate", (int)DataTypeId.Int);
                dictionputassvar.Add("intPmsDev_DataBits", (int)DataTypeId.Int);
                dictionputassvar.Add("intPmsDev_StpBits", (int)DataTypeId.Int);
                dictionputassvar.Add("varPmsDev_Parity", (int)DataTypeId.VarChar);
                dictionputassvar.Add("varPmsDev_FlwCntrl", (int)DataTypeId.VarChar);

                foreach (ConfigDevices cdv in LstCfigDv)
                {

                    strbuild.Append("1" + helper_repository.colsep + cdv.Dev_Name + helper_repository.colsep);
                    strbuild.Append("2" + helper_repository.colsep + cdv.Dev_DataRate + helper_repository.colsep);
                    strbuild.Append("3" + helper_repository.colsep + cdv.Dev_DataBits + helper_repository.colsep);
                    strbuild.Append("4" + helper_repository.colsep + cdv.Dev_StpBits + helper_repository.colsep);
                    strbuild.Append("5" + helper_repository.colsep + cdv.Dev_Parity + helper_repository.colsep);
                    strbuild.Append("6" + helper_repository.colsep + cdv.Dev_FlwCntrl);



                    cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                    arrstrbuld[intCount] = strbuild.ToString();
                    arrtcmddb[intCount] = cmddb;
                    arrspname[intCount] = "S5NTP.PmsDevice_Ins";

                    strbuild = new StringBuilder();
                    cmddb = new MySqlCommand();

                    intCount++;
                }
                dst1 = db1.DBTransact(arrspname, arrstrbuld, arrtcmddb, S5NTPDBMngt.IsnLevel.ReadCommited);

                if (dst1.Tables[0].Rows.Count > 0)
                {
                    cmrt = new Comretvalues { Comm_ErrorDesc = "0|Success" };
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
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- PmsDevices_Insert", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- PmsDevices_Insert" };
            }
            return cmrt;
        }

        /// <summary>
        /// SMR - 05/17/2024 - get license details from Address table
        /// KRTK - 08/20/2025 - Made changes to alerts
        /// KRTK - 08/22/2025 - Made changes to alerts - converted few words to lower case
        /// </summary>
        /// <returns></returns>
        public License Get_LicenseDetails()
        {
            License lncse = new();
            Comretvalues cmrt = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
             MySqlCommand cmddb = new();

            try
            {
                dst1 = db1.DBTransact("S5NTP.Get_LicenseKey", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);

                if (dst1.Tables.Count > 0)
                {
                    if (dst1.Tables[0].Rows.Count > 0)
                    {
                        lncse = new License();
                        lncse.License_Key = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["ADR_Key"]) ? Convert.ToString(dst1.Tables[0].Rows[0]["ADR_Key"]) : "";

                        string decryptedValue = SecurityService.Decrypt(lncse.License_Key);

                        if(!string.IsNullOrEmpty(decryptedValue))
                        {
                            string enteredDt = decryptedValue.Split(new[] { helper_repository.Rowsep }, StringSplitOptions.None)[1];                            
                            lncse.License_Exptn = DateTime.ParseExact(enteredDt, "MMddyyyy", System.Globalization.CultureInfo.InvariantCulture);
                            // KRTK - Adding a day as Exptn data needs to be included
                            if((lncse.License_Exptn.AddDays(1) - DateTime.Now.Date).TotalDays>0)
                            {
                                lncse.License_CustID = decryptedValue.Split(new[] { helper_repository.Rowsep }, StringSplitOptions.None)[0];
                                lncse.ErrorDesc = "0|Success";

                                // KRTK - Added to alert the user about license expiration
                                if ((lncse.License_Exptn.AddDays(1) - DateTime.Now.Date).TotalDays <= 30 && (lncse.License_Exptn.AddDays(1) - DateTime.Now.Date).TotalDays > 0)
                                    lncse.ErrorDesc = $"0|Please contact Minibar technical support group as your license is about to expire in {(lncse.License_Exptn.AddDays(1) - DateTime.Now.Date).Days} days.";
                            }
                            else
                            {

                                lncse.ErrorDesc =  $"-1|Please contact Minibar technical support group as your license expired on {lncse.License_Exptn.ToString("MMM dd, yyyy")}.";
                            }
                        }
                        else
                        {
                            lncse = new License { ErrorDesc = "-1|Please contact Minibar technical support group as there is no valid license." };

                        }
                        
                        
                    }
                    else
                    {
                        lncse = new License { ErrorDesc = "-1|Please contact Minibar technical support group as license can't be verified." };
                    }
                }
                else
                {
                    lncse = new License { ErrorDesc = "-1|Please contact Minibar technical support group as license can't be verified." };
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- Get_LicenseDetails", this.GetType().Name);
                if (ex.Message.Contains("not supported"))
                {
                    lncse = new License { ErrorDesc = "-1|Please contact the Minibar technical support group as the uploaded license contains an invalid date format." };
                }
                else
                {
                    lncse = new License { ErrorDesc = helper_repository.strinternalerror + "- Get_LicenseDetails" };
                }
            }
            return lncse;
        }

        /// <summary>
        /// KRTK - 09/17/2024 - Gets Backup options from database
        /// </summary>
        /// <returns>
        /// [BackupOptions] - Backup options
        /// </returns>
        public BackupOptions Get_BackupOptns()
        {

             MySqlCommand cmddb = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            BackupOptions bkup = new();

            try
            {


                dst1 = db1.DBTransact("S5NTP.GetBackupOptns", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);

                if (dst1.Tables[0].Rows.Count > 0)
                {

                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        bkup = GetBackupOptions(dst1.Tables[0]);
                    }
                    else
                    {
                        bkup.ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString();
                    }
                }
                else
                {
                    bkup.ErrorDesc = "-1|Save Failed";
                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - Get_BackupOptns()", this.GetType().Name);
                bkup.ErrorDesc = helper_repository.strinternalerror + " - Get_BackupOptns() ";
            }
            return bkup;
        }

        /// <summary>
        /// KRTK - 09/17/2024 - Gets backup options details from dataset
        /// </summary>
        /// <param name="dst"></param>
        /// <returns></returns>
        private BackupOptions GetBackupOptions(DataTable dst)
        {
            BackupOptions bkup = new();

            if (dst.Rows[0]["BckupOptnsID"] != DBNull.Value)
                bkup.BckupOptnsID = Convert.ToInt32(dst.Rows[0]["BckupOptnsID"]);
            if (dst.Rows[0]["BckupOptns_Time"] != DBNull.Value)
                bkup.BckupOptns_Time = Convert.ToDateTime(dst.Rows[0]["BckupOptns_Time"]);
            if (dst.Rows[0]["BckupOptns_Days"] != DBNull.Value)
                bkup.BckupOptns_Days = Convert.ToInt32(dst.Rows[0]["BckupOptns_Days"]);

            bkup.ErrorDesc = "0|Success";
            return bkup;
        }

        /// <summary>
        /// KRTK - 09/17/2024 - Saves Backup options 
        /// </summary>
        /// <param name="bo">BackupOptions</param>
        /// <returns>
        /// Comretvalues -- Flag -- success (id), fail (-1)
        /// </returns>
        public Comretvalues BackupOptions_Save(BackupOptions bo)
        {
            Comretvalues cmrt = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
             MySqlCommand cmddb = new();

            try
            {

                dictionputassvar.Add("int_BckupOptns_ID", (int)DataTypeId.Int);
                dictionputassvar.Add("dt_BckupOptns_Time", (int)DataTypeId.DateTime);
                dictionputassvar.Add("int_BckupOptns_Days", (int)DataTypeId.Int);

                strbuild.Append("1" + helper_repository.colsep + bo.BckupOptnsID + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + bo.BckupOptns_Time + helper_repository.colsep);
                strbuild.Append("3" + helper_repository.colsep + bo.BckupOptns_Days);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.BackupOptns_Save", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);

                if (dst1.Tables[0].Rows.Count > 0)
                {
                    cmrt = new Comretvalues { Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() };

                    //SMR - 27/04/2023 - On Every BarOption Save -- Update the cache which contains Hotel Info
                    // KRTK - 09/18/2024 - Added to update alarm service cache automatically
                    Task.Factory.StartNew(() =>
                    {
                        brcmdOps.UpdateAllBarInfoAtCache();
                        brcmdOps.ExtApicallForAlrmSrvcUpdt();
                        // KRTK - 01/15/2025 - Added to update global options in refill adapter
                        brcmdOps.ExtApicallForCacheUpdtRfl();
                        Thread.Yield();
                    }, TaskCreationOptions.PreferFairness);
           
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
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- BackupOptions_Save", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- BackupOptions_Save" };
            }
            return cmrt;
        }

        /// <summary>
        /// KRTK - 01/27/2025 - Added to update Wi-Fi information in baroptions
        /// </summary>
        /// <param name="br">BarOptions</param>
        /// <returns>
        /// Comretvalues
        /// </returns>
        public Comretvalues BarOptionsWiFiCfg_Save(BarOptions br)
        {
            Comretvalues cmrt = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            MySqlCommand cmddb = new();

            try
            {
                if (string.IsNullOrWhiteSpace(br.BarOptn_SSID) || string.IsNullOrWhiteSpace(br.BarOptn_Password) || br.BarOptn_SSID.Length > 32 || br.BarOptn_SSID.Length < 1 || br.BarOptn_Password.Length > 63 || br.BarOptn_Password.Length < 8 || br.BarOptn_Password.Contains(' '))
                {
                    cmrt.Comm_ErrorDesc = "-1|Wi-Fi parameters are not valid";
                    return cmrt;
                }

                dictionputassvar.Add("varSSID", (int)DataTypeId.VarChar);
                dictionputassvar.Add("varPassword", (int)DataTypeId.VarChar);

                strbuild.Append("1" + helper_repository.colsep + br.BarOptn_SSID + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + br.BarOptn_Password);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.BarOptionsWiFiCfg_Save", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);

                if (dst1.Tables[0].Rows.Count > 0)
                    cmrt = new Comretvalues { Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() };
                else
                    cmrt = new Comretvalues { Comm_ErrorDesc = "-1|Save Failed" };
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- BarOptionsWiFiCfg_Save", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- BarOptionsWiFiCfg_Save" };
            }
            return cmrt;
        }

        /// <summary>
        /// KRTK - 02/18/2025 - Added to save Zigbee params
        /// </summary>
        /// <param name="zp">ZigbeeParams</param>
        /// <returns>
        /// Comretvalues
        /// </returns>
        public Comretvalues ZigbeeParams_Save(ZigbeeParams zp)
        {
            Comretvalues cmrt = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            MySqlCommand cmddb = new();

            try
            {
                if (!IPAddress.TryParse(zp.HostIPAddress, out _) || zp.HostCommTimeout < 1 || zp.HostCommTimeout > 200 || zp.HostConnTimeout < 0 || zp.HostConnTimeout > 120 || zp.EventPollTime < 0 || zp.EventPollTime > 60 || zp.RegisterPeriod < 0 || zp.RegisterPeriod > 120)
                {
                    cmrt.Comm_ErrorDesc = "-1|Zigbee parameters are not valid";
                    return cmrt;
                }

                dictionputassvar.Add("int_ZbPrms_ID", (int)DataTypeId.Int);
                dictionputassvar.Add("int_HostCommTimeout", (int)DataTypeId.Int);
                dictionputassvar.Add("int_HostConnTimeout", (int)DataTypeId.Int);
                dictionputassvar.Add("int_EventPollTime", (int)DataTypeId.Int);
                dictionputassvar.Add("var_HostIPAddr", (int)DataTypeId.VarChar);
                dictionputassvar.Add("int_RegPeriod", (int)DataTypeId.Int);

                strbuild.Append("1" + helper_repository.colsep + zp.ZbPrms_ID+ helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + zp.HostCommTimeout + helper_repository.colsep);
                strbuild.Append("3" + helper_repository.colsep + zp.HostConnTimeout + helper_repository.colsep);
                strbuild.Append("4" + helper_repository.colsep + zp.EventPollTime + helper_repository.colsep);
                strbuild.Append("5" + helper_repository.colsep + zp.HostIPAddress + helper_repository.colsep);
                strbuild.Append("6" + helper_repository.colsep + zp.RegisterPeriod);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.Zigbeeparams_Save", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);

                if (dst1.Tables[0].Rows.Count > 0)
                    cmrt = new Comretvalues { Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() };
                else
                    cmrt = new Comretvalues { Comm_ErrorDesc = "-1|Save Failed" };
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- ZigbeeParams_Save", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- ZigbeeParams_Save" };
            }
            return cmrt;
        }

        /// <summary>
        /// KRTK - 02/18/2025 - Added to get Zigbee params from db
        /// </summary>
        /// <param name=""></param>
        /// <returns>
        /// ZigbeeParams
        /// </returns>
        public ZigbeeParams GetZigbeeParams()
        {
            ZigbeeParams zp = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            MySqlCommand cmddb = new();

            try
            {
                dst1 = db1.DBTransact("S5NTP.Get_ZigbeeParams", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);

                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                        zp = GetZigbeeParams(dst1.Tables[0]);
                    else
                        zp.ErrorDesc = dst1.Tables[0].Rows[0][0] + "|" + dst1.Tables[0].Rows[0][1];
                }
                else
                    zp = new() { ErrorDesc = "-1|No Data Found" };
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GetZigbeeParams", this.GetType().Name);
                zp = new() { ErrorDesc = helper_repository.strinternalerror + "- GetZigbeeParams" };
            }
            return zp;
        }

        /// <summary>
        /// gets zigbee params from datatable
        /// </summary>
        /// <param name="dt"></param>
        /// <returns>ZigbeeParams</returns>
        private ZigbeeParams GetZigbeeParams(DataTable dt)
        {
            ZigbeeParams zp = (from r in dt.AsEnumerable()
                     select new ZigbeeParams
                     {
                         ZbPrms_ID = helper_repository.CheckForDBNull(r["ZbPrms_ID"]) ? Convert.ToInt32(r["ZbPrms_ID"]) : 0,
                         HostCommTimeout = helper_repository.CheckForDBNull(r["ZbPrms_HostCommTimeout"]) ? Convert.ToInt32(r["ZbPrms_HostCommTimeout"]) : 0,
                         HostConnTimeout = helper_repository.CheckForDBNull(r["ZbPrms_HostConnTimeout"]) ? Convert.ToInt32(r["ZbPrms_HostConnTimeout"]) : 0,
                         EventPollTime = helper_repository.CheckForDBNull(r["ZbPrms_EventPollTime"]) ? Convert.ToInt32(r["ZbPrms_EventPollTime"]) : 0,
                         HostIPAddress = helper_repository.CheckForDBNull(r["ZbPrms_HostIPAddr"]) ? Convert.ToString(r["ZbPrms_HostIPAddr"]) : "",
                         RegisterPeriod = helper_repository.CheckForDBNull(r["ZbPrms_RegPeriod"]) ? Convert.ToInt32(r["ZbPrms_RegPeriod"]) : 0,
                         ErrorDesc = "0|Success"
                     }).ToList()[0];
            return zp;
        }

        /// <summary>
        /// KRTK - 03/14/2025 - Added to update Server Link info in db
        /// </summary>
        /// <param name="sl">ServerLink</param>
        /// <returns>
        /// Comretvalues
        /// </returns>
        public Comretvalues ServerLink_Save(ServerLink sl)
        {
            Comretvalues cmrt = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            MySqlCommand cmddb = new();

            try
            {
                dictionputassvar.Add("ty_SrvrLnk_ServerLink", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("ty_SrvrLnk_RespTimeout", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("ty_SrvrLnk_MaxRetries", (int)DataTypeId.TinyInt);

                strbuild.Append("1" + helper_repository.colsep + sl.SrvrLnk_ServerLnk + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + sl.SrvrLnk_RespTimeout + helper_repository.colsep);
                strbuild.Append("3" + helper_repository.colsep + sl.SrvrLnk_MaxRetries);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.ServerLink_Save", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);

                if (dst1.Tables[0].Rows.Count > 0)
                    cmrt = new Comretvalues { Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() };
                else
                    cmrt = new Comretvalues { Comm_ErrorDesc = "-1|Save Failed" };
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- ServerLink_Save", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- ServerLink_Save" };
            }
            return cmrt;
        }
        /// <summary>
        /// KRTK - 03/18/2025 - Added to get Server Link info from db
        /// </summary>
        /// <param name=""></param>
        /// <returns>
        /// ServerLink
        /// </returns>
        public ServerLink GetServerLink()
        {
            ServerLink sl = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            MySqlCommand cmddb = new();

            try
            {
                dst1 = db1.DBTransact("S5NTP.GetServerLink", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);

                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                        sl = GetServerLink(dst1.Tables[0]);
                    else
                        sl.ErrorDesc = dst1.Tables[0].Rows[0][0] + "|" + dst1.Tables[0].Rows[0][1];
                }
                else
                    sl = new() { ErrorDesc = "-1|No Data Found" };
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GetServerLink", this.GetType().Name);
                sl = new() { ErrorDesc = helper_repository.strinternalerror + "- GetServerLink" };
            }
            return sl;
        }

        /// <summary>
        /// gets server link info from datatable
        /// </summary>
        /// <param name="dt"></param>
        /// <returns>ServerLink</returns>
        private ServerLink GetServerLink(DataTable dt)
        {
            ServerLink sl = (from r in dt.AsEnumerable()
                               select new ServerLink
                               {
                                   SrvrLnk_ServerLnk = helper_repository.CheckForDBNull(r["SrvrLnk_ServerLink"]) ? Convert.ToByte(r["SrvrLnk_ServerLink"]) : (byte)0,
                                   SrvrLnk_RespTimeout = helper_repository.CheckForDBNull(r["SrvrLnk_RespTimeout"]) ? Convert.ToByte(r["SrvrLnk_RespTimeout"]) : (byte)0,
                                   SrvrLnk_MaxRetries = helper_repository.CheckForDBNull(r["SrvrLnk_MaxRetries"]) ? Convert.ToByte(r["SrvrLnk_MaxRetries"]) : (byte)0,
                                   ErrorDesc = "0|Success"
                               }).ToList()[0];
            return sl;
        }
    }
}
