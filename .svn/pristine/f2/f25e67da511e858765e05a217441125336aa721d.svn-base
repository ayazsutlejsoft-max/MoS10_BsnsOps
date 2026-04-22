using MySql.Data.MySqlClient;
using NTPS5.BsnsOps.Model;
using NTPS5.BsnsOps.Model.Events;
using S5NTP.DBManagement;
using S5NTP.ErrorPublisher;
using S5NTP.MySQLCmdPrms;
using S5NTP.ResourcesBsnsOps;
using System.Data;
using System.Text;
using BarModelLogicalPlugin = NTPS5.BsnsOps.Model.Events.BarModelLogicalPlugin;

namespace BarModelBsnsOps
{
    public class BarModelBarLogicalOps : MySQLCmdRet
    {
        private ApplicationDefaults _appDflts;
        public BarModelBarLogicalOps(ApplicationDefaults applicationDefaults)
        {
            _appDflts = applicationDefaults;
        }

        /// <summary>
        /// generates and saves bar location data for a given bar model based on the model ID. It calculates sensor locations on shelves and saves the corresponding locations for each sensor within the bar model.
        /// </summary>
        /// <param name="modelId"> The ID of the bar model for which the locations are being generated.</param>
        /// <returns>Comretvalues: Returns a Comretvalues object containing an error description or success message.</returns>
        public Comretvalues GenerateBarLocWhlBarModelSv(int modelId)
        {
            Comretvalues cmrt = new();
            List<BarModelLogicalPlugin> LstBarLgcPlgn = new();
            int depth, width, sensorCount = 0;
            int[] xYpos;
            List<BarLocation> LstBarLoc = new();
            try
            {
                LstBarLgcPlgn = GtBrMdlLglPlgnDt(new BarModelLogicalPlugin { BarModelID = modelId });
                if (LstBarLgcPlgn.Count > 0)
                {
                    if (!LstBarLgcPlgn.First().ErrorDesc.Contains("-1"))
                    {
                        LstBarLgcPlgn = LstBarLgcPlgn.Where(w => w.BarLogPlgn_PluginType == "irShelfPlugin").ToList();
                        if (LstBarLgcPlgn.Count > 0)
                        {
                            foreach (BarModelLogicalPlugin bl in LstBarLgcPlgn)
                            {
                                depth = bl.BarLogPgn_Depth;
                                width = bl.BarLogPgn_Width;

                                sensorCount = depth * width;

                                for (int sensrVal = 1; sensrVal <= sensorCount; sensrVal++)
                                {
                                    xYpos = getSensorXY(sensrVal, bl);
                                    BarLocation barLoc = new BarLocation
                                    {
                                        BarLoc_PositionX = xYpos[0],
                                        BarLoc_PositionY = xYpos[1],
                                        BarLoc_ShelfName = bl.BarLogPlgn_Name,
                                        BarModelID = modelId,
                                        BarLogPlgnId = bl.BarLogPlgnId
                                    };
                                    LstBarLoc.Add(barLoc);
                                }
                            }
                        }

                    }
                }

                if (LstBarLoc.Count > 0)
                {
                    SvBarLocation(LstBarLoc);
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GenerateBarLocWhlBarModelSv", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- GenerateBarLocWhlBarModelSv" };
            }
            return cmrt;
        }

        /// <summary>
        /// saves a list of BarLocation objects to the database. It first deletes any existing bar locations for the given model and then inserts new bar location data into the database.
        /// </summary>
        /// <param name="pLstBrLoc">(List<BarLocation>): A list of BarLocation objects to be saved to the database.</param>
        /// <returns>Comretvalues: A Comretvalues object that contains a status or error message after the operation.</returns>
        public Comretvalues SvBarLocation(List<BarLocation> pLstBrLoc)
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
                if (!DeleteBarLocDtls(pLstBrLoc.First().BarModelID).Comm_ErrorDesc.Contains("-1"))
                {
                    dictionputassvar.Add("int_BarLocId", (int)DataTypeId.Int);
                    dictionputassvar.Add("int_BarLoc_BarModelId", (int)DataTypeId.Int);
                    dictionputassvar.Add("int_BarLoc_BarLogPlgnId", (int)DataTypeId.Int);
                    dictionputassvar.Add("int_BarLoc_PositionX", (int)DataTypeId.Int);
                    dictionputassvar.Add("int_BarLoc_PositionY", (int)DataTypeId.Int);
                    dictionputassvar.Add("var_BarLoc_ShelfName", (int)DataTypeId.VarChar);

                    List<string> strlistholder = new List<string>();

                    arrstrbuld = new string[pLstBrLoc.Count];
                    arrspname = new string[pLstBrLoc.Count];
                    arrtcmddb = new MySqlCommand[pLstBrLoc.Count];

                    foreach (BarLocation brlc in pLstBrLoc)
                    {
                        strbuild.Append("1" + helper_repository.colsep + brlc.BarLocId + helper_repository.colsep);
                        strbuild.Append("2" + helper_repository.colsep + brlc.BarModelID + helper_repository.colsep);
                        strbuild.Append("3" + helper_repository.colsep + brlc.BarLogPlgnId + helper_repository.colsep);
                        strbuild.Append("4" + helper_repository.colsep + brlc.BarLoc_PositionX + helper_repository.colsep);
                        strbuild.Append("5" + helper_repository.colsep + brlc.BarLoc_PositionY + helper_repository.colsep);
                        strbuild.Append("6" + helper_repository.colsep + brlc.BarLoc_ShelfName);

                        cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                        arrstrbuld[intCount] = strbuild.ToString();
                        arrtcmddb[intCount] = cmddb;
                        arrspname[intCount] = "S5NTP.BarLocation_Save";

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
                        cmrt.Comm_ErrorDesc = "-1|Save Failed";
                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "-  SvBarLocation", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "-  SvBarLocation" };
            }
            return cmrt;
        }

        /// <summary>
        /// deletes the bar location details from the database for a given BarModelId.
        /// </summary>
        /// <param name="BarModelId">(int): The ID of the bar model for which the bar location details need to be deleted.</param>
        /// <returns>Comretvalues: A Comretvalues object containing the result of the deletion operation. If the deletion is successful, the result contains a success message. Otherwise, it contains an error message.</returns>
        private Comretvalues DeleteBarLocDtls(int BarModelId)
        {
            Comretvalues cmrt = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);

            try
            {
                dictionputassvar.Add("int_BarModelId", (int)DataTypeId.Int);

                strbuild.Append("1" + helper_repository.colsep + BarModelId);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.BarLocation_Dlt", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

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
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - DeleteBarLocDtls", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + " - DeleteBarLocDtls" };
            }
            return cmrt;
        }

        /// <summary>
        /// calculates the (X, Y) position of a sensor based on its number and the dimensions (width and depth) of the shelf represented by pIrShlfObj.
        /// </summary>
        /// <param name="pSensorN">(int): The sensor number whose position (X, Y) is to be calculated.</param>
        /// <param name="pIrShlfObj">(BarModelLogicalPlugin): An object that contains the width and depth of the shelf on which the sensor is located.</param>
        /// <returns>int[]: An array of two integers representing the (X, Y) position of the sensor. The array will contain -1, -1 if the input sensor number is invalid or out of bounds.</returns>
        private int[] getSensorXY(int pSensorN, BarModelLogicalPlugin pIrShlfObj)
        {
            int[] result = new int[] { -1, -1 };
            int width = Convert.ToInt32(pIrShlfObj.BarLogPgn_Width);
            int depth = Convert.ToInt32(pIrShlfObj.BarLogPgn_Depth);
            if (pSensorN <= 0 || pSensorN > width * depth)
            {
                return result;
            }
            int x = (pSensorN - 1) / depth;
            int y = depth - (pSensorN - 1) % depth - 1;
            result[0] = x;
            result[1] = y;
            return result;
        }


        public List<BarModelLogicalPlugin> GtBrMdlLglPlgnDt(BarModelLogicalPlugin bl)
        {
            List<BarModelLogicalPlugin> LstBmlp = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            try
            {
                dictionputassvar.Add("int_BarLogPlgnId", (int)DataTypeId.Int);
                dictionputassvar.Add("int_BarModelID", (int)DataTypeId.Int);

                strbuild.Append("1" + helper_repository.colsep + bl.BarLogPlgnId + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + bl.BarModelID);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.GetBarModelLogicalPluginData", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        LstBmlp = getBarLogicalPlgnDt(dst1);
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
            catch (Exception execp)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(execp, "Internal Server Error - GtBrMdlLglPlgnDt", this.GetType().Name);
                LstBmlp = new List<BarModelLogicalPlugin> { new BarModelLogicalPlugin { ErrorDesc = "-1 | Internal Server Error - GtBrMdlLglPlgnDt" } };
            }

            return LstBmlp;
        }

        private List<BarModelLogicalPlugin> getBarLogicalPlgnDt(DataSet dst1)
        {
            List<BarModelLogicalPlugin> LstBmlp = new();
            DataTable dt = dst1.Tables[0].AsEnumerable().CopyToDataTable();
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
                           ErrorDesc = "0|Success"
                       }).ToList();
            return LstBmlp;
        }
        public List<BarModelLogicalPlugin> GetAllLogicalPluginInfoFromBarMdlStrc(BarModelStruc pBrMdlStrc, int pMdlId)
        {
            List<BarModelLogicalPlugin> rLstLogPlgn = new();
            string barType = "";
            int unitIndexCount = 1;
            BarModelStruc barModelObj = pBrMdlStrc;
            try
            {
                if (barModelObj != null)
                {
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
                                        BarLogPlgn_PluginType = GetPluginInfo(phy.Descnfg_Desc),
                                        BarLogPlgn_Name = phy.Descnfg_Desc,
                                        BarLogPlgn_GipN = Convert.ToInt32(estn.DesPhyCnfg_NameVal),
                                        BarLogPlgn_GipAddr = (estn.LstDescphyconfgdtls.IndexOf(phy) + 1),
                                        BarModelID = pMdlId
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
                        log.BarModelID = pMdlId;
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
                            if (log.BarLogPlgn_GipN != 0 && log.BarLogPlgn_GipAddr != 0)
                                rLstLogPlgn.Add(log);
                        }
                    }

                    //Get Bluetooth Plugin
                    if (barModelObj.Lstbltthcommplgn.Count > 0)
                    {
                        BarModelLogicalPlugin log = new();
                        log.BarLogPlgn_PluginType = "bluetoothCommPlugin";
                        log.BarLogPlgn_Name = "BluetoothComm";
                        log.BarLogPlgn_UnitIndex = unitIndexCount++;
                        log.BarModelID = pMdlId;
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
                            if (log.BarLogPlgn_GipN != 0 && log.BarLogPlgn_GipAddr != 0)
                                rLstLogPlgn.Add(log);
                        }
                    }

                    //Get Door Plugin
                    if (barModelObj.Lstdoorplgndtls.Count > 0)
                    {
                        BarModelLogicalPlugin log = new();
                        log.BarLogPlgn_PluginType = "doorPlugin";
                        log.BarLogPlgn_UnitIndex = unitIndexCount++;
                        log.BarModelID = pMdlId;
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
                            if (log.BarLogPlgn_GipN != 0 && log.BarLogPlgn_GipAddr != 0)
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
                                log.BarModelID = pMdlId;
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

        private string GetPluginInfo(string plugiType)
        {
            string pluginNm = string.Empty;
            if (plugiType == "DirectComm")
                pluginNm = "directCommPlugin";
            else if (plugiType == "Datastore")
                pluginNm = "dataStorePlugin";
            else if (plugiType == "Config")
                pluginNm = "configPlugin";
            else if (plugiType == "Global")
                pluginNm = "globalPlugin";
            else if (plugiType == "Power")
                pluginNm = "powerPlugin";
            else if (plugiType == "Refill")
                pluginNm = "refillPlugin";
            else//Safe
                pluginNm = "safePlugin";

            return pluginNm;
        }
        public BarModelLkup GetBarmodelLkup()
        {
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            BarModelLkup brmdllkupobj = new BarModelLkup();

            bool blncalflr = false;
            try
            {

                dst1 = db1.DBTransact("S5NTP.GetBarModelLkup", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        // var user = JsonConvert.DeserializeObject<BarModelStruc>(dst1.Tables[0].Rows[0][3].ToString());
                        brmdllkupobj = GetBarmodellkupdtls(dst1);
                    }
                    else
                        blncalflr = true;
                }
                else
                    blncalflr = true;
                if (blncalflr == true)
                {
                    brmdllkupobj.ErrorDesc = helper_repository.strinternalerror;
                }
            }
            catch (Exception x)
            {
                S5NTP.ErrorPublisher.S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new DataSet();
                dstDB = ErrorPublish.ErrorPublish(x, helper_repository.strinternalerror + " - GetBarmodelLkup", this.GetType().Name);
                brmdllkupobj.ErrorDesc = helper_repository.strinternalerror + " - GetBarmodelLkup()";

            }

            return brmdllkupobj;
        }

        private BarModelLkup GetBarmodellkupdtls(DataSet dst1)
        {
            BarModelLkup brmdllkupobj = new BarModelLkup();
            List<Descriptnconfg> lstDescconfgobj = new List<Descriptnconfg>();
            List<essentlconfg> lstEssentlplgnobj = new List<essentlconfg>();
            List<Optinlplgn> lstOptinlplgnobj = new List<Optinlplgn>();
            List<Doorplgn> lstDoorplgnobj = new List<Doorplgn>();
            List<irshlfplgncnfg> lstirshlfplgnobj = new List<irshlfplgncnfg>();

            try
            {
                lstDescconfgobj = (from rw in dst1.Tables[0].AsEnumerable()
                                   select new Descriptnconfg()
                                   {
                                       DescnfgID = Convert.ToInt32(rw["DescnfgID"]),
                                       Descnfg_Desc = Convert.ToString(rw["Descnfg_Desc"]),
                                       Descnfg_Flag = Convert.ToString(rw["Descnfg_Flag"]),
                                   }).ToList();

                lstEssentlplgnobj = (from rw in dst1.Tables[1].AsEnumerable()
                                     select new essentlconfg()
                                     {
                                         EsscnfgID = Convert.ToInt32(rw["EsscnfgID"]),
                                         Esscnfg_EssplgnID = Convert.ToInt32(rw["EssplgnID"]),
                                         Esscnfg_Desc = Convert.ToString(rw["Esscnfg_Desc"]),
                                         EssplgnDesc = Convert.ToString(rw["EssplgnDesc"]),
                                         /*EssplgnID = Convert.ToInt32(rw["EssplgnID"]), */
                                     }).ToList();

                lstOptinlplgnobj = (from rw in dst1.Tables[2].AsEnumerable()
                                    select new Optinlplgn()
                                    {
                                        OptinlplgnID = Convert.ToInt32(rw["OptinlplgnID"]),
                                        OptinlplgnDesc = Convert.ToString(rw["OptinlplgnDesc"])
                                    }).ToList();


                lstDoorplgnobj = (from rw in dst1.Tables[3].AsEnumerable()
                                  select new Doorplgn()
                                  {
                                      DoorplgnID = Convert.ToInt32(rw["DoorplgnID"]),
                                      Doorplgn_Desc = Convert.ToString(rw["Doorplgn_Desc"]),
                                  }).ToList();

                lstirshlfplgnobj = (from rw in dst1.Tables[4].AsEnumerable()
                                    select new irshlfplgncnfg()
                                    {
                                        IrShelfPlgnConfgID = Convert.ToInt32(rw["IrShlfPlgnCnfgID"]),
                                        IrShelfPlgnConfg_Desc = Convert.ToString(rw["IrShlfPlgnCnfg_Desc"]),
                                    }).ToList();

                brmdllkupobj.LstDescconfg = lstDescconfgobj;
                brmdllkupobj.LstEssentlplgn = lstEssentlplgnobj;
                brmdllkupobj.LstOptinlplgn = lstOptinlplgnobj;
                brmdllkupobj.LstDoorplgn = lstDoorplgnobj;
                brmdllkupobj.Lstirshlfplgn = lstirshlfplgnobj;
            }
            catch (Exception x)
            {
                S5NTP.ErrorPublisher.S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new DataSet();
                dstDB = ErrorPublish.ErrorPublish(x, helper_repository.strinternalerror + " - GetBarmodellkupdtls", this.GetType().Name);
                brmdllkupobj.ErrorDesc = helper_repository.strinternalerror + " - GetBarmodellkupdtls()";

            }

            return brmdllkupobj;
        }
        private object[] BldDscphycnfgdtls(BarModelStruc brmdlstrcpvt)
        {
            var varlstdsphcfg = brmdlstrcpvt.LstDescphyconfg.SelectMany(q => q.LstDescphyconfgdtls).AsParallel<Descprtnphyconfgdtls>();//.All(Descprtnphyconfgdtls);// ..Wherelstdescphycnobj.Where(x => x.LstDescphyconfgdtls.Select(y => y.DesPhyCnfgDtl_DescnfgID == desrtncnfobj.DescnfgID)).ToList();            
            string strDescnfgID = string.Empty;
            object[] objretary = new object[2];
            if (varlstdsphcfg != null)
            {
                foreach (Descprtnphyconfgdtls sngobjdesphycnfdtl in varlstdsphcfg)
                {

                    if (strDescnfgID == string.Empty)
                        strDescnfgID = sngobjdesphycnfdtl.DesPhyCnfgDtl_DescnfgID.ToString() + helper_repository.Rowsep;
                    else
                        strDescnfgID = strDescnfgID + sngobjdesphycnfdtl.DesPhyCnfgDtl_DescnfgID.ToString() + helper_repository.Rowsep; ;
                }
                objretary[0] = strDescnfgID;
                objretary[1] = varlstdsphcfg.Count();
            }
            else
            {
                objretary[0] = "";
                objretary[1] = 0;
            }

            return objretary;
        }
        public Comretvalues SaveBarmodel(BarModel barmdl)
        {
            Comretvalues comret = new Comretvalues();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            BarModelStruc brmdlstrc;
            int intnuofrows = 0;
            string strDescnfgID = string.Empty;
            object[] objSpparam = new object[2];
            try
            {
                string stjson2 = Newtonsoft.Json.JsonConvert.SerializeObject(barmdl.BarModel_Model);

                objSpparam = BldDscphycnfgdtls(Newtonsoft.Json.JsonConvert.DeserializeObject<BarModelStruc>(stjson2));


                dictionputassvar.Add("int_BarModelID", (int)DataTypeId.Int);
                dictionputassvar.Add("var_BarModel_FmlyNm", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_BarModel_Name", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_BarModel_ChlrTyp", (int)DataTypeId.VarChar);
                dictionputassvar.Add("json_BarModel", (int)DataTypeId.Json);
                dictionputassvar.Add("varDescnfgID", (int)DataTypeId.VarChar);
                dictionputassvar.Add("intnuofrows", (int)DataTypeId.Int);

                strbuild.Append("1" + helper_repository.colsep + barmdl.BarModelID + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + barmdl.BarModel_FmlyNm + helper_repository.colsep);
                strbuild.Append("3" + helper_repository.colsep + barmdl.BarModel_Name + helper_repository.colsep);
                strbuild.Append("4" + helper_repository.colsep + barmdl.BarModel_ChlrTyp + helper_repository.colsep);
                strbuild.Append("5" + helper_repository.colsep + stjson2 + helper_repository.colsep);
                strbuild.Append("6" + helper_repository.colsep + objSpparam[0] + helper_repository.colsep);
                strbuild.Append("7" + helper_repository.colsep + objSpparam[1]);



                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.Barmodel_Save", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
                if (dst1.Tables[0].Rows.Count > 0)
                {

                    comret.Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString();
                }
                else
                {
                    comret.Comm_ErrorDesc = helper_repository.strinternalerror;
                }
            }
            catch (Exception x)
            {
                S5NTP.ErrorPublisher.S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new DataSet();
                dstDB = ErrorPublish.ErrorPublish(x, helper_repository.strinternalerror + " - SaveBarmodel", this.GetType().Name);
                comret = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- SaveBarmodel()" };

            }

            return comret;
        }

        public Comretvalues SvBrMdlLgclPlgn(List<BarModelLogicalPlugin> pLstLgclPlgn) // Modified -- Lines commented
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

                //    if (!DeleteBarModelLgclPlugin(pLstLgclPlgn.First().BarModelID).Comm_ErrorDesc.Contains("-1"))
                //    {
                dictionputassvar.Add("int_BarLogPlgnId", (int)DataTypeId.Int);
                dictionputassvar.Add("int_BarLogPlgn_BarModelId", (int)DataTypeId.Int);
                dictionputassvar.Add("var_BarLogPlgn_PluginType", (int)DataTypeId.VarChar);
                dictionputassvar.Add("int_BarLogPlgn_UnitIndex", (int)DataTypeId.Int);
                dictionputassvar.Add("var_BarLogPlgn_Name", (int)DataTypeId.VarChar);
                dictionputassvar.Add("int_BarLogPlgn_GipN", (int)DataTypeId.Int);
                dictionputassvar.Add("int_BarLogPlgn_GipAddr", (int)DataTypeId.Int);
                dictionputassvar.Add("int_BarLogPgn_Depth", (int)DataTypeId.Int);
                dictionputassvar.Add("int_BarLogPgn_Width", (int)DataTypeId.Int);
                dictionputassvar.Add("dt_BarLogPgn_LastUptd", (int)DataTypeId.DateTime);

                List<string> strlistholder = new List<string>();

                arrstrbuld = new string[pLstLgclPlgn.Count];
                arrspname = new string[pLstLgclPlgn.Count];
                arrtcmddb = new MySqlCommand[pLstLgclPlgn.Count];

                foreach (BarModelLogicalPlugin bl in pLstLgclPlgn)
                {
                    strbuild.Append("1" + helper_repository.colsep + bl.BarLogPlgnId + helper_repository.colsep);
                    strbuild.Append("2" + helper_repository.colsep + bl.BarModelID + helper_repository.colsep);
                    strbuild.Append("3" + helper_repository.colsep + bl.BarLogPlgn_PluginType + helper_repository.colsep);
                    strbuild.Append("4" + helper_repository.colsep + bl.BarLogPlgn_UnitIndex + helper_repository.colsep);
                    strbuild.Append("5" + helper_repository.colsep + bl.BarLogPlgn_Name + helper_repository.colsep);
                    strbuild.Append("6" + helper_repository.colsep + bl.BarLogPlgn_GipN + helper_repository.colsep);
                    strbuild.Append("7" + helper_repository.colsep + bl.BarLogPlgn_GipAddr + helper_repository.colsep);
                    strbuild.Append("8" + helper_repository.colsep + bl.BarLogPgn_Depth + helper_repository.colsep);
                    strbuild.Append("9" + helper_repository.colsep + bl.BarLogPgn_Width + helper_repository.colsep);
                    strbuild.Append("10" + helper_repository.colsep + bl.BarLogPgn_LastUptd);

                    cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                    arrstrbuld[intCount] = strbuild.ToString();
                    arrtcmddb[intCount] = cmddb;
                    arrspname[intCount] = "S5NTP.BarModelLogicalPlugin_Save";

                    strbuild = new StringBuilder();
                    cmddb = new MySqlCommand();

                    intCount++;
                }

                dst1 = db1.DBTransact(arrspname, arrstrbuld, arrtcmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

                if (dst1.Tables.Count > 0)
                {
                    cmrt.Comm_ErrorDesc = dst1.Tables[(dst1.Tables.Count) - 1].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString();

                    //save Bar location info once logical info is saved
                    //GenerateBarLocWhlBarModelSv(pLstLgclPlgn.First().BarModelID);
                    //    }
                    //    else
                    //        cmrt.Comm_ErrorDesc = "-1|Save Failed";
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
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- SvBrMdlLgclPlgn", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- SvBrMdlLgclPlgn" };
            }
            return cmrt;
        }



        /* ------------------- New methods ------------------- */




        public Comretvalues GetBarModelLogicalPluginDescInfo(BarModelLogicalPlugin bml)
        {
            Comretvalues cmrt = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            try
            {
                dictionputassvar.Add("var_DispNm", (int)DataTypeId.VarChar);
                dictionputassvar.Add("int_Depth", (int)DataTypeId.Int);
                dictionputassvar.Add("int_Width", (int)DataTypeId.Int);

                strbuild.Append("1" + helper_repository.colsep + bml.BarLogPlgn_Name + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + bml.BarLogPgn_Depth + helper_repository.colsep);
                strbuild.Append("3" + helper_repository.colsep + bml.BarLogPgn_Width);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.GetPlgnDescDtls", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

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
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GetBarModelLogicalPluginDescInfo", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- GetBarModelLogicalPluginDescInfo" };
            }
            return cmrt;
        }


        public Comretvalues SvBrLogPlgnBle(BarModelLogicalPluginBluetooth bl)
        {
            Comretvalues cmrt = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);

            try
            {
                dictionputassvar.Add("int_BarLogPlgnId", (int)DataTypeId.Int);
                dictionputassvar.Add("var_BarLogPlgnBle_HostCommTimeout", (int)DataTypeId.VarChar);

                strbuild.Append("1" + helper_repository.colsep + bl.BarLogPlgnId + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + bl.BarLogPlgnBle_HostCommTimeout);



                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.BarModelLogicalPluginBluetooth_Save", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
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
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- SvBrLogPlgnBle", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- SvBrLogPlgnBle" };
            }
            return cmrt;
        }

        public Comretvalues SvBrLogPlgnDs(BarModelLogicalPluginDatastore ds)
        {
            Comretvalues cmrt = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);

            try
            {
                dictionputassvar.Add("int_BarLogPlgnId", (int)DataTypeId.Int);
                dictionputassvar.Add("var_BarLogPlgnDs_MaxEventSpace", (int)DataTypeId.VarChar);

                strbuild.Append("1" + helper_repository.colsep + ds.BarLogPlgnId + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + ds.BarLogPlgnDs_MaxEventSpace);



                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.BarModelLogicalPluginDatastore_Save", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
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
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- SvBrLogPlgnDs", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- SvBrLogPlgnDs" };
            }
            return cmrt;
        }

        public Comretvalues SvBrLogPlgnDc(BarModelLogicalPluginDirectcomm dc)
        {
            Comretvalues cmrt = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);

            try
            {
                dictionputassvar.Add("int_BarLogPlgnId", (int)DataTypeId.Int);
                dictionputassvar.Add("var_BarLogPlgnDc_HostCommTimeout", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_BarLogPlgnDc_DirectConnectTime", (int)DataTypeId.VarChar);

                strbuild.Append("1" + helper_repository.colsep + dc.BarLogPlgnId + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + dc.BarLogPlgnDc_HostCommTimeout + helper_repository.colsep);
                strbuild.Append("3" + helper_repository.colsep + dc.BarLogPlgnDc_DirectConnectTime);


                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.BarModelLogicalPluginDirectcomm_Save", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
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
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- SvBrLogPlgnDc", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- SvBrLogPlgnDc" };
            }
            return cmrt;
        }

        public Comretvalues SvBrLogPlgnDr(BarModelLogicalPluginDoor dr)
        {
            Comretvalues cmrt = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);

            try
            {
                dictionputassvar.Add("int_BarLogPlgnId", (int)DataTypeId.Int);
                dictionputassvar.Add("var_BarLogPlgnDr_HasLock", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_BarLogPlgnDr_HasLights", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_BarLogPlgnDr_LockType", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_BarLogPlgnDr_DoorCloseDelay", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_BarLogPlgnDr_MaxLockingTime", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_BarLogPlgnDr_MaxUnlockingTime", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_BarLogPlgnDr_ExtraLockingTime", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_BarLogPlgnDr_ExtraUnlockingTime", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_BarLogPlgnDr_LockOnMainsFailTime", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_BarLogPlgnDr_LockOnCommFailTime", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_BarLogPlgnDr_UnlockOnOpen", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_BarLogPlgnDr_InteriorLightLevel", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_BarLogPlgnDr_ExteriorLightLevel", (int)DataTypeId.VarChar);


                strbuild.Append("1" + helper_repository.colsep + dr.BarLogPlgnId + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + dr.BarLogPlgnDr_HasLock + helper_repository.colsep);
                strbuild.Append("3" + helper_repository.colsep + dr.BarLogPlgnDr_HasLights + helper_repository.colsep);
                strbuild.Append("4" + helper_repository.colsep + dr.BarLogPlgnDr_LockType + helper_repository.colsep);
                strbuild.Append("5" + helper_repository.colsep + dr.BarLogPlgnDr_DoorCloseDelay + helper_repository.colsep);
                strbuild.Append("6" + helper_repository.colsep + dr.BarLogPlgnDr_MaxLockingTime + helper_repository.colsep);
                strbuild.Append("7" + helper_repository.colsep + dr.BarLogPlgnDr_MaxUnlockingTime + helper_repository.colsep);
                strbuild.Append("8" + helper_repository.colsep + dr.BarLogPlgnDr_ExtraLockingTime + helper_repository.colsep);
                strbuild.Append("9" + helper_repository.colsep + dr.BarLogPlgnDr_ExtraUnlockingTime + helper_repository.colsep);
                strbuild.Append("10" + helper_repository.colsep + dr.BarLogPlgnDr_LockOnMainsFailTime + helper_repository.colsep);
                strbuild.Append("11" + helper_repository.colsep + dr.BarLogPlgnDr_LockOnCommFailTime + helper_repository.colsep);
                strbuild.Append("12" + helper_repository.colsep + dr.BarLogPlgnDr_UnlockOnOpen + helper_repository.colsep);
                strbuild.Append("13" + helper_repository.colsep + dr.BarLogPlgnDr_InteriorLightLevel + helper_repository.colsep);
                strbuild.Append("14" + helper_repository.colsep + dr.BarLogPlgnDr_ExteriorLightLevel);


                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.BarModelLogicalPluginDoor_Save", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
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
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- SvBrLogPlgnDr", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- SvBrLogPlgnDr" };
            }
            return cmrt;
        }

        public Comretvalues SvBrLogPlgnGbl(BarModelLogicalPluginGlobal gbl)
        {
            Comretvalues cmrt = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);

            try
            {
                dictionputassvar.Add("int_BarLogPlgnId", (int)DataTypeId.Int);
                dictionputassvar.Add("var_BarLogPlgnGbl_BarIdentifier", (int)DataTypeId.VarChar);

                strbuild.Append("1" + helper_repository.colsep + gbl.BarLogPlgnId + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + gbl.BarLogPlgnGbl_BarIdentifier);


                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.BarModelLogicalPluginGlobal_Save", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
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
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- SvBrLogPlgnGbl", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- SvBrLogPlgnGbl" };
            }
            return cmrt;
        }

        public Comretvalues SvBrLogPlgnIRs(List<BarModelLogicalPluginIrShelf> LstIrs)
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
                dictionputassvar.Add("int_BarLogPlgnId", (int)DataTypeId.Int);
                dictionputassvar.Add("var_BarLogPlgnIR_Depth", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_BarLogPlgnIR_Width", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_BarLogPlgnIR_T0", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_BarLogPlgnIR_T1", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_BarLogPlgnIR_PgaPower1", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_BarLogPlgnIR_PgaPower2", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_BarLogPlgnIR_CmpPower", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_BarLogPlgnIR_Sensitivity", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_BarLogPlgnIR_InactiveSensors", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_BarLogPlgnIR_InactiveDefaults", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_BarLogPlgnIR_GainAmp1Low", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_BarLogPlgnIR_GainAmp1High", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_BarLogPlgnIR_GainAmp2Low", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_BarLogPlgnIR_GainAmp2High", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_BarLogPlgnIR_CmpThresholdLow", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_BarLogPlgnIR_CmpThresholdHigh", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_BarLogPlgnIR_DebounceScans", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_BarLogPlgnIR_VendTime", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_BarLogPlgnIR_OccludeTime", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_BarLogPlgnIR_InitialRefillRequired", (int)DataTypeId.VarChar);


                arrstrbuld = new string[LstIrs.Count];
                arrspname = new string[LstIrs.Count];
                arrtcmddb = new MySqlCommand[LstIrs.Count];

                foreach (var i in LstIrs)
                {
                    strbuild.Append("1" + helper_repository.colsep + i.BarLogPlgnId + helper_repository.colsep);
                    strbuild.Append("2" + helper_repository.colsep + i.BarLogPlgnIR_Depth + helper_repository.colsep);
                    strbuild.Append("3" + helper_repository.colsep + i.BarLogPlgnIR_Width + helper_repository.colsep);
                    strbuild.Append("4" + helper_repository.colsep + i.BarLogPlgnIR_T0 + helper_repository.colsep);
                    strbuild.Append("5" + helper_repository.colsep + i.BarLogPlgnIR_T1 + helper_repository.colsep);
                    strbuild.Append("6" + helper_repository.colsep + i.BarLogPlgnIR_PgaPower1 + helper_repository.colsep);
                    strbuild.Append("7" + helper_repository.colsep + i.BarLogPlgnIR_PgaPower2 + helper_repository.colsep);
                    strbuild.Append("8" + helper_repository.colsep + i.BarLogPlgnIR_CmpPower + helper_repository.colsep);
                    strbuild.Append("9" + helper_repository.colsep + i.BarLogPlgnIR_Sensitivity + helper_repository.colsep);
                    strbuild.Append("10" + helper_repository.colsep + i.BarLogPlgnIR_InactiveSensors + helper_repository.colsep);
                    strbuild.Append("11" + helper_repository.colsep + i.BarLogPlgnIR_InactiveDefaults + helper_repository.colsep);
                    strbuild.Append("12" + helper_repository.colsep + i.BarLogPlgnIR_GainAmp1Low + helper_repository.colsep);
                    strbuild.Append("13" + helper_repository.colsep + i.BarLogPlgnIR_GainAmp1High + helper_repository.colsep);
                    strbuild.Append("14" + helper_repository.colsep + i.BarLogPlgnIR_GainAmp2Low + helper_repository.colsep);
                    strbuild.Append("15" + helper_repository.colsep + i.BarLogPlgnIR_GainAmp2High + helper_repository.colsep);
                    strbuild.Append("16" + helper_repository.colsep + i.BarLogPlgnIR_CmpThresholdLow + helper_repository.colsep);
                    strbuild.Append("17" + helper_repository.colsep + i.BarLogPlgnIR_CmpThresholdHigh + helper_repository.colsep);
                    strbuild.Append("18" + helper_repository.colsep + i.BarLogPlgnIR_DebounceScans + helper_repository.colsep);
                    strbuild.Append("19" + helper_repository.colsep + i.BarLogPlgnIR_VendTime + helper_repository.colsep);
                    strbuild.Append("20" + helper_repository.colsep + i.BarLogPlgnIR_OccludeTime + helper_repository.colsep);
                    strbuild.Append("21" + helper_repository.colsep + i.BarLogPlgnIR_InitialRefillRequired);

                    cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                    arrstrbuld[intCount] = strbuild.ToString();
                    arrtcmddb[intCount] = cmddb;
                    arrspname[intCount] = "S5NTP.BarModelLogicalPluginIrShelf_Save";

                    strbuild = new StringBuilder();
                    cmddb = new MySqlCommand();

                    intCount++;
                }

                dst1 = db1.DBTransact(arrspname, arrstrbuld, arrtcmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

                if (dst1.Tables.Count > 0)
                {
                    cmrt.Comm_ErrorDesc = dst1.Tables[(dst1.Tables.Count) - 1].Rows[0][0].ToString() + "|" + dst1.Tables[(dst1.Tables.Count) - 1].Rows[0][1].ToString();
                }
                else
                    cmrt.Comm_ErrorDesc = "-1|Failed";

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- SvBrLogPlgnIRs", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- SvBrLogPlgnIRs" };
            }
            return cmrt;
        }

        public Comretvalues SvBrLogPlgnPwr(BarModelLogicalPluginPower pwr)
        {
            Comretvalues cmrt = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);

            try
            {
                dictionputassvar.Add("int_BarLogPlgnId", (int)DataTypeId.Int);
                dictionputassvar.Add("var_BarLogPlgnPwr_BatteryThreshold", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_BarLogPlgnPwr_ShutdownDelay", (int)DataTypeId.VarChar);

                strbuild.Append("1" + helper_repository.colsep + pwr.BarLogPlgnId + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + pwr.BarLogPlgnPwr_BatteryThreshold + helper_repository.colsep);
                strbuild.Append("3" + helper_repository.colsep + pwr.BarLogPlgnPwr_ShutdownDelay);


                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.BarModelLogicalPluginPower_Save", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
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
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- SvBrLogPlgnPwr", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- SvBrLogPlgnPwr" };
            }
            return cmrt;
        }

        public Comretvalues SvBrLogPlgnWip(BarModelLogicalPluginWiportcomm wip)
        {
            Comretvalues cmrt = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);

            try
            {
                dictionputassvar.Add("int_BarLogPlgnId", (int)DataTypeId.Int);
                dictionputassvar.Add("var_BarLogPlgnWip_HostCommTimeout", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_BarLogPlgnWip_HostCommFailTime", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_BarLogPlgnWip_EventPollTime", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_BarLogPlgnWip_HostIPAddress", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_BarLogPlgnWip_HostPort", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_BarLogPlgnWip_RegisterPeriod", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_BarLogPlgnWip_PluginIPAddress", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_BarLogPlgnWip_HostNBits", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_BarLogPlgnWip_GatewayIPAddress", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_BarLogPlgnWip_SecurityEnables", (int)DataTypeId.VarChar);

                strbuild.Append("1" + helper_repository.colsep + wip.BarLogPlgnId + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + wip.BarLogPlgnWip_HostCommTimeout + helper_repository.colsep);
                strbuild.Append("3" + helper_repository.colsep + wip.BarLogPlgnWip_HostCommFailTime + helper_repository.colsep);
                strbuild.Append("4" + helper_repository.colsep + wip.BarLogPlgnWip_EventPollTime + helper_repository.colsep);
                strbuild.Append("5" + helper_repository.colsep + wip.BarLogPlgnWip_HostIPAddress + helper_repository.colsep);
                strbuild.Append("6" + helper_repository.colsep + wip.BarLogPlgnWip_HostPort + helper_repository.colsep);
                strbuild.Append("7" + helper_repository.colsep + wip.BarLogPlgnWip_RegisterPeriod + helper_repository.colsep);
                strbuild.Append("8" + helper_repository.colsep + wip.BarLogPlgnWip_PluginIPAddress + helper_repository.colsep);
                strbuild.Append("9" + helper_repository.colsep + wip.BarLogPlgnWip_HostNBits + helper_repository.colsep);
                strbuild.Append("10" + helper_repository.colsep + wip.BarLogPlgnWip_GatewayIPAddress + helper_repository.colsep);
                strbuild.Append("11" + helper_repository.colsep + wip.BarLogPlgnWip_SecurityEnables);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.BarModelLogicalPluginWiportcomm_Save", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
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
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- SvBrLogPlgnWip", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- SvBrLogPlgnWip" };
            }
            return cmrt;
        }

        public Comretvalues SvBrLogPlgnZig(BarModelLogicalPluginZigbeecomm Zig)
        {
            Comretvalues cmrt = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);

            try
            {
                dictionputassvar.Add("int_BarLogPlgnId", (int)DataTypeId.Int);
                dictionputassvar.Add("var_BarLogPlgnZig_HostCommTimeout", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_BarLogPlgnZig_HostCommFailTime", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_BarLogPlgnZig_EventPollTime", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_BarLogPlgnZig_HostIPAddress", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_BarLogPlgnZig_HostPort", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_BarLogPlgnZig_RegisterPeriod", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_BarLogPlgnZig_PluginIPAddress", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_BarLogPlgnZig_HostNBits", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_BarLogPlgnZig_GatewayIPAddress", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_BarLogPlgnZig_SecurityEnables", (int)DataTypeId.VarChar);

                strbuild.Append("1" + helper_repository.colsep + Zig.BarLogPlgnId + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + Zig.BarLogPlgnZig_HostCommTimeout + helper_repository.colsep);
                strbuild.Append("3" + helper_repository.colsep + Zig.BarLogPlgnZig_HostCommFailTime + helper_repository.colsep);
                strbuild.Append("4" + helper_repository.colsep + Zig.BarLogPlgnZig_EventPollTime + helper_repository.colsep);
                strbuild.Append("5" + helper_repository.colsep + Zig.BarLogPlgnZig_HostIPAddress + helper_repository.colsep);
                strbuild.Append("6" + helper_repository.colsep + Zig.BarLogPlgnZig_HostPort + helper_repository.colsep);
                strbuild.Append("7" + helper_repository.colsep + Zig.BarLogPlgnZig_RegisterPeriod + helper_repository.colsep);
                strbuild.Append("8" + helper_repository.colsep + Zig.BarLogPlgnZig_PluginIPAddress + helper_repository.colsep);
                strbuild.Append("9" + helper_repository.colsep + Zig.BarLogPlgnZig_HostNBits + helper_repository.colsep);
                strbuild.Append("10" + helper_repository.colsep + Zig.BarLogPlgnZig_GatewayIPAddress + helper_repository.colsep);
                strbuild.Append("11" + helper_repository.colsep + Zig.BarLogPlgnZig_SecurityEnables);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.BarModelLogicalPluginZigbeecomm_Save", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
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
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- SvBrLogPlgnZig", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- SvBrLogPlgnZig" };
            }
            return cmrt;
        }

        public Comretvalues SvBrLogPlgnXp(BarModelLogicalPluginXportcomm xp)
        {
            Comretvalues cmrt = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);

            try
            {
                dictionputassvar.Add("int_BarLogPlgnId", (int)DataTypeId.Int);
                dictionputassvar.Add("var_BarLogPlgnXp_HostCommTimeout", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_BarLogPlgnXp_HostCommFailTime", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_BarLogPlgnXp_EventPollTime", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_BarLogPlgnXp_HostIPAddress", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_BarLogPlgnXp_HostPort", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_BarLogPlgnXp_RegisterPeriod", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_BarLogPlgnXp_PluginIPAddress", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_BarLogPlgnXp_HostNBits", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_BarLogPlgnXp_GatewayIPAddress", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_BarLogPlgnXp_SecurityEnables", (int)DataTypeId.VarChar);

                strbuild.Append("1" + helper_repository.colsep + xp.BarLogPlgnId + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + xp.BarLogPlgnXp_HostCommTimeout + helper_repository.colsep);
                strbuild.Append("3" + helper_repository.colsep + xp.BarLogPlgnXp_HostCommFailTime + helper_repository.colsep);
                strbuild.Append("4" + helper_repository.colsep + xp.BarLogPlgnXp_EventPollTime + helper_repository.colsep);
                strbuild.Append("5" + helper_repository.colsep + xp.BarLogPlgnXp_HostIPAddress + helper_repository.colsep);
                strbuild.Append("6" + helper_repository.colsep + xp.BarLogPlgnXp_HostPort + helper_repository.colsep);
                strbuild.Append("7" + helper_repository.colsep + xp.BarLogPlgnXp_RegisterPeriod + helper_repository.colsep);
                strbuild.Append("8" + helper_repository.colsep + xp.BarLogPlgnXp_PluginIPAddress + helper_repository.colsep);
                strbuild.Append("9" + helper_repository.colsep + xp.BarLogPlgnXp_HostNBits + helper_repository.colsep);
                strbuild.Append("10" + helper_repository.colsep + xp.BarLogPlgnXp_GatewayIPAddress + helper_repository.colsep);
                strbuild.Append("11" + helper_repository.colsep + xp.BarLogPlgnXp_SecurityEnables);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.BarModelLogicalPluginxportcomm_Save", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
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
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- SvBrLogPlgnXp", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- SvBrLogPlgnXp" };
            }
            return cmrt;
        }

        public Comretvalues DltBrLogPlgns(int BarModelID)
        {
            Comretvalues cmrt = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);

            try
            {
                dictionputassvar.Add("int_BarModelID", (int)DataTypeId.Int);

                strbuild.Append("1" + helper_repository.colsep + BarModelID);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.BarModelLogicalPlugins_Dlt", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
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
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- DltBrLogPlgns", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- DltBrLogPlgns" };
            }
            return cmrt;
        }

        /// <summary>
        /// SMR - 11/11/2024
        /// Delete a model file from DB and upon success - delete it from the barmodel import folder as well
        /// </summary>
        /// <param name="BarModelID"></param>
        /// <param name="ModelFileName"></param>
        /// <returns></returns>
        public Comretvalues DltBrLogPlgns(int BarModelID, string ModelFileName)
        {
            Comretvalues cmrt = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);

            try
            {
                dictionputassvar.Add("int_BarModelID", (int)DataTypeId.Int);

                strbuild.Append("1" + helper_repository.colsep + BarModelID);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.BarModelLogicalPlugins_Dlt", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    cmrt = new Comretvalues { Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() };

                    try
                    {
                        //Delete the file from the folder
                        string folderPath = _appDflts.BRMDLXMLSVPATH;

                        string[] filesFound = Directory.GetFiles(folderPath);
                        if (filesFound.Length > 0) {
                            List<string> matchingFiles = filesFound.ToList().Where(fileName => Path.GetFileName(fileName).Split("_")[0].Contains(ModelFileName)).ToList();

                            if (matchingFiles.Count > 0)
                            {
                                foreach (string toBeDlted in matchingFiles)
                                {
                                    File.Delete(toBeDlted);
                                }
                            }
                        }                        
                    }
                    catch (Exception ex)
                    {
                        S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                        DataSet dstDB = new();
                        dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- Delet Model File failed", this.GetType().Name);
                        cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- Delet Model File failed" };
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
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- DltBrLogPlgns", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- DltBrLogPlgns" };
            }
            return cmrt;
        }

        /// <summary>
        /// SMR - 01/18/2024 - get all IR shelf logical plugins based on BarModelId
        /// </summary>
        /// <param name="ifShlfObj"></param>
        /// <returns></returns>
        public List<BarModelLogicalPluginIrShelf> getAllIrShelfLogicalPlugins(BarModelLogicalPluginIrShelf ifShlfObj)
        {
            List<BarModelLogicalPluginIrShelf> LstIrShlf = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            try
            {
                dictionputassvar.Add("int_barModelId", (int)DataTypeId.Int);

                strbuild.Append("1" + helper_repository.colsep + ifShlfObj.BarModelID);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.Get_AllBarMdlLgcPlgIrShlf", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        LstIrShlf = BuildIrShelfListObject(dst1);
                    }
                    else
                    {
                        LstIrShlf = new List<BarModelLogicalPluginIrShelf> { new BarModelLogicalPluginIrShelf { ErrorDesc = "-1 | No data found" } };
                    }
                }
                else
                {
                    LstIrShlf = new List<BarModelLogicalPluginIrShelf> { new BarModelLogicalPluginIrShelf { ErrorDesc = "-1 | No data found" } };
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- getAllIrShelfLogicalPlugins", this.GetType().Name);
                LstIrShlf = new List<BarModelLogicalPluginIrShelf> { new BarModelLogicalPluginIrShelf { ErrorDesc = helper_repository.strinternalerror + "- getAllIrShelfLogicalPlugins" } };
            }

            return LstIrShlf;
        }

        /// <summary>
        /// SMR - 01/18/2024 - build the list object for BarModelLogicalPluginIrShelf from dataset
        /// </summary>
        /// <param name="dst1"></param>
        /// <returns></returns>
        private List<BarModelLogicalPluginIrShelf> BuildIrShelfListObject(DataSet dst1)
        {
            List<BarModelLogicalPluginIrShelf> LstIrShlf = new();
            try
            {
                for (int i = 0; i < dst1.Tables[0].Rows.Count; i++)
                {
                    BarModelLogicalPluginIrShelf sngIrShlfObj = new();
                    sngIrShlfObj.BarModelID = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["BarLogPlgn_BarModelID"]) ? Convert.ToInt32(dst1.Tables[0].Rows[i]["BarLogPlgn_BarModelID"]) : 0;
                    sngIrShlfObj.GipNumber = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["BarLogPlgn_GipN"]) ? Convert.ToInt32(dst1.Tables[0].Rows[i]["BarLogPlgn_GipN"]) : 0;
                    sngIrShlfObj.GipAddress = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["BarLogPlgn_GipAddr"]) ? Convert.ToInt32(dst1.Tables[0].Rows[i]["BarLogPlgn_GipAddr"]) : 0;
                    sngIrShlfObj.BarLogPlgnIRId = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["BarLogPlgnIRId"]) ? Convert.ToInt32(dst1.Tables[0].Rows[i]["BarLogPlgnIRId"]) : 0;
                    sngIrShlfObj.BarLogPlgnId = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["BarLogPlgnIR_BarLogPlgnId"]) ? Convert.ToInt32(dst1.Tables[0].Rows[i]["BarLogPlgnIR_BarLogPlgnId"]) : 0;
                    sngIrShlfObj.BarLogPlgnIR_Depth = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["BarLogPlgnIR_Depth"]) ? Convert.ToString(dst1.Tables[0].Rows[i]["BarLogPlgnIR_Depth"]) : "0";
                    sngIrShlfObj.BarLogPlgnIR_Width = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["BarLogPlgnIR_Width"]) ? Convert.ToString(dst1.Tables[0].Rows[i]["BarLogPlgnIR_Width"]) : "0";
                    sngIrShlfObj.BarLogPlgnIR_T0 = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["BarLogPlgnIR_T0"]) ? Convert.ToString(dst1.Tables[0].Rows[i]["BarLogPlgnIR_T0"]) : "0";
                    sngIrShlfObj.BarLogPlgnIR_T1 = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["BarLogPlgnIR_T1"]) ? Convert.ToString(dst1.Tables[0].Rows[i]["BarLogPlgnIR_T1"]) : "0";
                    sngIrShlfObj.BarLogPlgnIR_PgaPower1 = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["BarLogPlgnIR_PgaPower1"]) ? Convert.ToString(dst1.Tables[0].Rows[i]["BarLogPlgnIR_PgaPower1"]) : "0";
                    sngIrShlfObj.BarLogPlgnIR_PgaPower2 = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["BarLogPlgnIR_PgaPower2"]) ? Convert.ToString(dst1.Tables[0].Rows[i]["BarLogPlgnIR_PgaPower2"]) : "0";
                    sngIrShlfObj.BarLogPlgnIR_CmpPower = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["BarLogPlgnIR_CmpPower"]) ? Convert.ToString(dst1.Tables[0].Rows[i]["BarLogPlgnIR_CmpPower"]) : "0";
                    sngIrShlfObj.BarLogPlgnIR_Sensitivity = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["BarLogPlgnIR_Sensitivity"]) ? Convert.ToString(dst1.Tables[0].Rows[i]["BarLogPlgnIR_Sensitivity"]) : "0";
                    sngIrShlfObj.BarLogPlgnIR_InactiveSensors = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["BarLogPlgnIR_InactiveSensors"]) ? Convert.ToString(dst1.Tables[0].Rows[i]["BarLogPlgnIR_InactiveSensors"]) : "0";
                    sngIrShlfObj.BarLogPlgnIR_InactiveDefaults = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["BarLogPlgnIR_InactiveDefaults"]) ? Convert.ToString(dst1.Tables[0].Rows[i]["BarLogPlgnIR_InactiveDefaults"]) : "0";
                    sngIrShlfObj.BarLogPlgnIR_GainAmp1Low = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["BarLogPlgnIR_GainAmp1Low"]) ? Convert.ToString(dst1.Tables[0].Rows[i]["BarLogPlgnIR_GainAmp1Low"]) : "0";
                    sngIrShlfObj.BarLogPlgnIR_GainAmp1High = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["BarLogPlgnIR_GainAmp1High"]) ? Convert.ToString(dst1.Tables[0].Rows[i]["BarLogPlgnIR_GainAmp1High"]) : "0";
                    sngIrShlfObj.BarLogPlgnIR_GainAmp2Low = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["BarLogPlgnIR_GainAmp2Low"]) ? Convert.ToString(dst1.Tables[0].Rows[i]["BarLogPlgnIR_GainAmp2Low"]) : "0";
                    sngIrShlfObj.BarLogPlgnIR_GainAmp2High = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["BarLogPlgnIR_GainAmp2High"]) ? Convert.ToString(dst1.Tables[0].Rows[i]["BarLogPlgnIR_GainAmp2High"]) : "0";
                    sngIrShlfObj.BarLogPlgnIR_CmpThresholdLow = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["BarLogPlgnIR_CmpThresholdLow"]) ? Convert.ToString(dst1.Tables[0].Rows[i]["BarLogPlgnIR_CmpThresholdLow"]) : "0";
                    sngIrShlfObj.BarLogPlgnIR_CmpThresholdHigh = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["BarLogPlgnIR_CmpThresholdHigh"]) ? Convert.ToString(dst1.Tables[0].Rows[i]["BarLogPlgnIR_CmpThresholdHigh"]) : "0";
                    sngIrShlfObj.BarLogPlgnIR_DebounceScans = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["BarLogPlgnIR_DebounceScans"]) ? Convert.ToString(dst1.Tables[0].Rows[i]["BarLogPlgnIR_DebounceScans"]) : "0";
                    sngIrShlfObj.BarLogPlgnIR_VendTime = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["BarLogPlgnIR_VendTime"]) ? Convert.ToString(dst1.Tables[0].Rows[i]["BarLogPlgnIR_VendTime"]) : "0";
                    sngIrShlfObj.BarLogPlgnIR_OccludeTime = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["BarLogPlgnIR_OccludeTime"]) ? Convert.ToString(dst1.Tables[0].Rows[i]["BarLogPlgnIR_OccludeTime"]) : "0";
                    sngIrShlfObj.BarLogPlgnIR_InitialRefillRequired = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["BarLogPlgnIR_InitialRefillRequired"]) ? Convert.ToString(dst1.Tables[0].Rows[i]["BarLogPlgnIR_InitialRefillRequired"]) : "0";
                    sngIrShlfObj.ErrorDesc = "0|Success";

                    LstIrShlf.Add(sngIrShlfObj);
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- BuildIrShelfListObject", this.GetType().Name);
                LstIrShlf = new List<BarModelLogicalPluginIrShelf> { new BarModelLogicalPluginIrShelf { ErrorDesc = helper_repository.strinternalerror + "- BuildIrShelfListObject" } };
            }

            return LstIrShlf;
        }


        /// <summary>
        /// SMR - 23/05/2024 - Save descriptnconfg - -checks to see if record exists for the following where clause
        /// Descnfg_DispNm,Descnfg_Rows & Descnfg_Cols -- if it does not inserts else updates --
        /// </summary>
        /// <param name="dst1"></param>
        /// <returns></returns>
        public Comretvalues SaveDescriptnconfg(List<Descriptnconfg> lstdescnfg, string strfilename)
        {
            Comretvalues comret = new Comretvalues();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            BarModelStruc brmdlstrc;
            int intnuofrows = 0;
            string strDescnfgID = string.Empty;
            object[] objSpparam = new object[2];
            try
            {


                dictionputassvar.Add("var_DispNm", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_Desc", (int)DataTypeId.VarChar);
                dictionputassvar.Add("int_Descnfg_Rows", (int)DataTypeId.Int);
                dictionputassvar.Add("int_Descnfg_Cols", (int)DataTypeId.Int);
                dictionputassvar.Add("var_Flag", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_Irshelf", (int)DataTypeId.VarChar);


                foreach (Descriptnconfg singdescnfg in lstdescnfg)
                {
                    strbuild.Append("1" + helper_repository.colsep + singdescnfg.Descnfg_DispNm + helper_repository.colsep);
                    strbuild.Append("2" + helper_repository.colsep + singdescnfg.Descnfg_Desc + helper_repository.colsep);
                    strbuild.Append("3" + helper_repository.colsep + singdescnfg.Descnfg_Rows + helper_repository.colsep);
                    strbuild.Append("4" + helper_repository.colsep + singdescnfg.Descnfg_Cols + helper_repository.colsep);
                    strbuild.Append("5" + helper_repository.colsep + "P" + helper_repository.colsep);
                    strbuild.Append("6" + helper_repository.colsep + singdescnfg.ErrorDesc); //var_Irshelf

                    cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                    dst1 = db1.DBTransact("S5NTP.descriptnconfg_Save", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
                    if (dst1.Tables[0].Rows.Count > 0)
                    {

                        comret.Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString();
                        comret.Comm_ErrorDesc = comret.Comm_ErrorDesc + "File Name: " + strfilename + " Data - Descnfg_DispNm : " + singdescnfg.Descnfg_DispNm + "; " + "Descnfg_Desc : " + singdescnfg.Descnfg_Desc + "; " + "Descnfg_Rows : " + singdescnfg.Descnfg_Rows.ToString() + "; " + "Descnfg_Cols : " + singdescnfg.Descnfg_Cols.ToString();
                        helper_repository.WriteToFile(comret.Comm_ErrorDesc, _appDflts.POSTDATAPATH, _appDflts.LOGFILESIZEMB);
                    }
                    else
                    {
                        comret.Comm_ErrorDesc = helper_repository.strinternalerror;
                    }
                    strbuild = new StringBuilder();
                }
            }
            catch (Exception x)
            {
                S5NTP.ErrorPublisher.S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new DataSet();
                dstDB = ErrorPublish.ErrorPublish(x, helper_repository.strinternalerror + " - SaveDescriptnconfg", this.GetType().Name);
                comret = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- SaveDescriptnconfg()" };

            }

            return comret;
        }
    }
}
