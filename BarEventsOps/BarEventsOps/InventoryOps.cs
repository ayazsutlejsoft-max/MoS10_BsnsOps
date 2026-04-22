using MenuBsnsOps;
using MySql.Data.MySqlClient;
using Newtonsoft.Json;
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
    public class InventoryOps : MySQLCmdRet
    {
        private ApplicationDefaults _appDflts;
        public InventoryOps(ApplicationDefaults applicationDefaults)
        {
            _appDflts = applicationDefaults;
        }

        /// <summary>
        /// KRTK - 13/01/2023 - Added BarMenuId property to the list
        /// </summary>
        /// <param name="pBarId">string</param>
        /// <returns>
        /// [List<RoomBarInventoryLocation>] - List of records or a particular record from roombarinventorylocation table
        /// </returns>
        public List<RoomBarInventoryLocation> GetRoomBarInventoryLocByBarId(string pBarId)
        {
            List<RoomBarInventoryLocation> rLstInvLoc = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            try
            {
                dictionputassvar.Add("var_barid", (int)DataTypeId.VarChar);

                strbuild.Append("1" + helper_repository.colsep + pBarId);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.Get_RoomBarInventoryLocByBarID", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {

                        rLstInvLoc = getRoomBarInvLocFromDst(dst1);
                    }
                    else
                    {
                        rLstInvLoc = new List<RoomBarInventoryLocation> { new RoomBarInventoryLocation { ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() } };
                    }
                }
                else
                {
                    rLstInvLoc = new List<RoomBarInventoryLocation> { new RoomBarInventoryLocation { ErrorDesc = "-1|No data found" } };
                }
            }
            catch (Exception execp)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = ErrorPublish.ErrorPublish(execp, "Internal Server Error - GetRoomBarInventoryLocByBarId", this.GetType().Name);
                rLstInvLoc = new List<RoomBarInventoryLocation> { new RoomBarInventoryLocation { ErrorDesc = helper_repository.strinternalerror + " - GetRoomBarInventoryLocByBarId" } };
            }
            return rLstInvLoc;
        }


        //CHAI - 04/15/2026 - Changed RmBrInvLocId from INT to BIGINT
        private List<RoomBarInventoryLocation> getRoomBarInvLocFromDst(DataSet pDst)
        {
            List<RoomBarInventoryLocation> rLstInvLoc = new();
            MenuOps menuOps = new(_appDflts);
            for(int i = 0; i < pDst.Tables[0].Rows.Count; i++)
            {
                RoomBarInventoryLocation rmLoc = new RoomBarInventoryLocation();
                rmLoc.RmBrInvLcId = helper_repository.CheckForDBNull(pDst.Tables[0].Rows[i]["RmBrInvLocId"]) ? Convert.ToInt64(pDst.Tables[0].Rows[i]["RmBrInvLocId"]) : 0;
                rmLoc.RmBrInvLc_BarID = helper_repository.CheckForDBNull(pDst.Tables[0].Rows[i]["RmBrInvLoc_BarId"]) ? Convert.ToInt32(pDst.Tables[0].Rows[i]["RmBrInvLoc_BarId"]) : 0;
                rmLoc.Bar_barId = helper_repository.CheckForDBNull(pDst.Tables[0].Rows[i]["Bar_barId"]) ? Convert.ToString(pDst.Tables[0].Rows[i]["Bar_barId"]) : "";
                rmLoc.RmBrInvLc_ExpLstRfld = helper_repository.CheckForDBNull(pDst.Tables[0].Rows[i]["RmBrInvLoc_ExptnLstRfld"]) ? Convert.ToDateTime(pDst.Tables[0].Rows[i]["RmBrInvLoc_ExptnLstRfld"]) : helper_repository.datetimedefault();
                rmLoc.RmBrInvLc_ExpDt = helper_repository.CheckForDBNull(pDst.Tables[0].Rows[i]["RmBrInvLoc_ExptnDt"]) ? Convert.ToDateTime(pDst.Tables[0].Rows[i]["RmBrInvLoc_ExptnDt"]) : helper_repository.datetimedefault();
                rmLoc.BarMenuId = helper_repository.CheckForDBNull(pDst.Tables[0].Rows[i]["RmBrInvLoc_BarMenuId"]) ? Convert.ToInt32(pDst.Tables[0].Rows[i]["RmBrInvLoc_BarMenuId"]) : 0;
                rmLoc.RmBrInvLc_BrMnuLocId = helper_repository.CheckForDBNull(pDst.Tables[0].Rows[i]["RmBrInvLoc_BrMnuLocId"]) ? Convert.ToInt32(pDst.Tables[0].Rows[i]["RmBrInvLoc_BrMnuLocId"]) : 0;
                rmLoc.RmBrInvId = helper_repository.CheckForDBNull(pDst.Tables[0].Rows[i]["RmBrInvLoc_RmBrInvId"]) ? Convert.ToInt32(pDst.Tables[0].Rows[i]["RmBrInvLoc_RmBrInvId"]) : 0;
                rmLoc.RmBrInvLc_InspctMde = helper_repository.CheckForDBNull(pDst.Tables[0].Rows[i]["RmBrInvLoc_InspctMode"]) ? Convert.ToByte(pDst.Tables[0].Rows[i]["RmBrInvLoc_InspctMode"]) : (byte)0;

                if (helper_repository.CheckForDBNull(pDst.Tables[0].Rows[i]["RmBrInv_ProductId"]))
                {
                    int prdId = Convert.ToInt32(pDst.Tables[0].Rows[i]["RmBrInv_ProductId"]);
                    rmLoc.RmBrInvLc_ProdInfo = menuOps.GetProductInfo(new Product { PrdId= prdId })[0];
                }

                if (helper_repository.CheckForDBNull(pDst.Tables[0].Rows[i]["BarLocId"]))
                {
                    int barLocId = Convert.ToInt32(pDst.Tables[0].Rows[i]["BarLocId"]);
                    rmLoc.RmBrInvLc_BarLocInfo = new BarLocation {
                        BarLocId = barLocId,
                        BarLoc_PositionX = Convert.ToInt32(pDst.Tables[0].Rows[i]["BarLoc_PositionX"]),
                        BarLoc_PositionY = Convert.ToInt32(pDst.Tables[0].Rows[i]["BarLoc_PositionY"]),
                        BarLoc_ShelfName = Convert.ToString(pDst.Tables[0].Rows[i]["BarLoc_ShelfName"])
                    };
                }

                if (helper_repository.CheckForDBNull(pDst.Tables[0].Rows[i]["RmBrInvLoc_SensorState"]))
                {
                    string locState = Convert.ToString(pDst.Tables[0].Rows[i]["RmBrInvLoc_SensorState"]);
                    rmLoc.RmBrInvLc_RmLocSte = (LocationState)Enum.Parse(typeof(LocationState), locState, true); 
                }
                
                rmLoc.ErrorDesc = "0|Success";
                rLstInvLoc.Add(rmLoc);
            }

            return rLstInvLoc;
        }

        /// <summary>
        /// SMR - 10/14/2023 - Get RoomBarInventoryLocation for barlocation of shelfname, posX, posY of a bar
        /// CHAI - 04/15/2026 - Changed RmBrInvLocId from INT to BIGINT
        /// </summary>
        /// <param name="rmBrInvLoc"></param>
        /// <returns></returns>
        public RoomBarInventoryLocation GetRoomBarInventoryLocForSensorLoc(RoomBarInventoryLocation rmBrInvLoc)
        {
            List<RoomBarInventoryLocation> rLstInvLoc = new();
            RoomBarInventoryLocation rmLoc = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet pDst = new();
            S5NTPDBMngt db1 = new(_appDflts);
            MenuOps menuOps = new(_appDflts);
            try
            {
                dictionputassvar.Add("var_ShelfName", (int)DataTypeId.VarChar);
                dictionputassvar.Add("int_PosX", (int)DataTypeId.Int);
                dictionputassvar.Add("int_PoxY", (int)DataTypeId.Int);
                dictionputassvar.Add("int_BarId", (int)DataTypeId.Int);

                strbuild.Append("1" + helper_repository.colsep + rmBrInvLoc.RmBrInvLc_BarLocInfo.BarLoc_ShelfName + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + rmBrInvLoc.RmBrInvLc_BarLocInfo.BarLoc_PositionX + helper_repository.colsep);
                strbuild.Append("3" + helper_repository.colsep + rmBrInvLoc.RmBrInvLc_BarLocInfo.BarLoc_PositionY + helper_repository.colsep);
                strbuild.Append("4" + helper_repository.colsep + rmBrInvLoc.RmBrInvLc_BarID);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                pDst = db1.DBTransact("S5NTP.Get_RmBrInvLocFrBrLoc", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
                if (pDst.Tables[0].Rows.Count > 0)
                {
                    if (pDst.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        rmLoc = new RoomBarInventoryLocation();
                        rmLoc.RmBrInvLcId = helper_repository.CheckForDBNull(pDst.Tables[0].Rows[0]["RmBrInvLocId"]) ? Convert.ToInt64(pDst.Tables[0].Rows[0]["RmBrInvLocId"]) : 0;
                        rmLoc.RmBrInvLc_BarID = helper_repository.CheckForDBNull(pDst.Tables[0].Rows[0]["RmBrInvLoc_BarId"]) ? Convert.ToInt32(pDst.Tables[0].Rows[0]["RmBrInvLoc_BarId"]) : 0;
                        rmLoc.Bar_barId = helper_repository.CheckForDBNull(pDst.Tables[0].Rows[0]["Bar_barId"]) ? Convert.ToString(pDst.Tables[0].Rows[0]["Bar_barId"]) : "";
                        rmLoc.RmBrInvLc_ExpLstRfld = helper_repository.CheckForDBNull(pDst.Tables[0].Rows[0]["RmBrInvLoc_ExptnLstRfld"]) ? Convert.ToDateTime(pDst.Tables[0].Rows[0]["RmBrInvLoc_ExptnLstRfld"]) : helper_repository.datetimedefault();
                        rmLoc.RmBrInvLc_ExpDt = helper_repository.CheckForDBNull(pDst.Tables[0].Rows[0]["RmBrInvLoc_ExptnDt"]) ? Convert.ToDateTime(pDst.Tables[0].Rows[0]["RmBrInvLoc_ExptnDt"]) : helper_repository.datetimedefault();
                        rmLoc.BarMenuId = helper_repository.CheckForDBNull(pDst.Tables[0].Rows[0]["RmBrInvLoc_BarMenuId"]) ? Convert.ToInt32(pDst.Tables[0].Rows[0]["RmBrInvLoc_BarMenuId"]) : 0;
                        rmLoc.RmBrInvLc_BrMnuLocId = helper_repository.CheckForDBNull(pDst.Tables[0].Rows[0]["RmBrInvLoc_BrMnuLocId"]) ? Convert.ToInt32(pDst.Tables[0].Rows[0]["RmBrInvLoc_BrMnuLocId"]) : 0;
                        rmLoc.RmBrInvId = helper_repository.CheckForDBNull(pDst.Tables[0].Rows[0]["RmBrInvLoc_RmBrInvId"]) ? Convert.ToInt32(pDst.Tables[0].Rows[0]["RmBrInvLoc_RmBrInvId"]) : 0;
                        rmLoc.RmBrInvLc_InspctMde = helper_repository.CheckForDBNull(pDst.Tables[0].Rows[0]["RmBrInvLoc_InspctMode"]) ? Convert.ToByte(pDst.Tables[0].Rows[0]["RmBrInvLoc_InspctMode"]) : (byte)0;

                        if (helper_repository.CheckForDBNull(pDst.Tables[0].Rows[0]["RmBrInv_ProductId"]))
                        {
                            int prdId = Convert.ToInt32(pDst.Tables[0].Rows[0]["RmBrInv_ProductId"]);
                            rmLoc.RmBrInvLc_ProdInfo = menuOps.GetProductInfo(new Product { PrdId = prdId })[0];
                        }

                        if (helper_repository.CheckForDBNull(pDst.Tables[0].Rows[0]["BarLocId"]))
                        {
                            int barLocId = Convert.ToInt32(pDst.Tables[0].Rows[0]["BarLocId"]);
                            rmLoc.RmBrInvLc_BarLocInfo = new BarLocation
                            {
                                BarLocId = barLocId,
                                BarLoc_PositionX = Convert.ToInt32(pDst.Tables[0].Rows[0]["BarLoc_PositionX"]),
                                BarLoc_PositionY = Convert.ToInt32(pDst.Tables[0].Rows[0]["BarLoc_PositionY"]),
                                BarLoc_ShelfName = Convert.ToString(pDst.Tables[0].Rows[0]["BarLoc_ShelfName"])
                            };
                        }

                        if (helper_repository.CheckForDBNull(pDst.Tables[0].Rows[0]["RmBrInvLoc_SensorState"]))
                        {
                            string locState = Convert.ToString(pDst.Tables[0].Rows[0]["RmBrInvLoc_SensorState"]);
                            rmLoc.RmBrInvLc_RmLocSte = (LocationState)Enum.Parse(typeof(LocationState), locState, true);
                        }

                        rmLoc.ErrorDesc = "0|Success";
                    }
                    else
                    {
                        rmLoc = new RoomBarInventoryLocation { ErrorDesc ="-1|No Data"} ;
                    }
                }
                else
                {
                    rmLoc = new RoomBarInventoryLocation { ErrorDesc = "-1|No Data" };
                }
            }
            catch (Exception execp)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = ErrorPublish.ErrorPublish(execp, "Internal Server Error - GetRoomBarInventoryLocForSensorLoc", this.GetType().Name);
                rmLoc = new RoomBarInventoryLocation {  ErrorDesc = helper_repository.strinternalerror + " - GetRoomBarInventoryLocForSensorLoc" } ;
            }
            return rmLoc;
        }

        /// <summary>
        /// KRTK - 05/01/2023 - Gets all data from roombarinventory or a particular record using primary key
        /// KRTK - 13/01/2023 - Added BarMenuId property to the list
        /// CHAI - 04/15/2026 - Changed RmBrInvId from INT to BIGINT
        /// </summary>
        /// <param name="rbi">RoomBarInventory</param>
        /// <returns>
        /// [List<RoomBarInventory>] - List of records or a particular record from roombarinventory table
        /// </returns>
        public List<RoomBarInventory> GtRmBarInvData(RoomBarInventory rbi)
        {
            List<RoomBarInventory> LstRBInv = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            try
            {
                dictionputassvar.Add("bgnt_RmBrInvId", (int)DataTypeId.BigInt);
                dictionputassvar.Add("int_RmBrInv_Barid", (int)DataTypeId.Int);

                strbuild.Append("1" + helper_repository.colsep + rbi.RmBrInvId + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + rbi.RmBrInv_BarId);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.GetRoomBarInventoryData", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        LstRBInv = getRoomBarInventoryDt(dst1);
                    }
                    else
                    {
                        LstRBInv = new List<RoomBarInventory> { new RoomBarInventory { ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() } };
                    }
                }
                else
                {
                    LstRBInv = new List<RoomBarInventory> { new RoomBarInventory { ErrorDesc = "-1|Failed" } };
                }
            }
            catch (Exception execp)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(execp, "Internal Server Error - GtRmBarInvData", this.GetType().Name);
                LstRBInv = new List<RoomBarInventory> { new RoomBarInventory { ErrorDesc = "-1 | Internal Server Error - GtRmBarInvData" } };
            }

            return LstRBInv;
        }

        private List<RoomBarInventory> getRoomBarInventoryDt(DataSet dst1)
        {
            List<RoomBarInventory> LstRBInv = new();
            DataTable dt = dst1.Tables[0].AsEnumerable().CopyToDataTable();
            LstRBInv = (from r in dt.AsEnumerable()
                        select new RoomBarInventory
                        {
                            RmBrInvId = helper_repository.CheckForDBNull(r["RmBrInvId"]) ? Convert.ToInt64(r["RmBrInvId"]) : 0,
                            RmBrInv_RoomID = helper_repository.CheckForDBNull(r["RmBrInv_RoomID"]) ? Convert.ToInt32(r["RmBrInv_RoomID"]) : 0,
                            RmBrInv_BarId = helper_repository.CheckForDBNull(r["RmBrInv_BarId"]) ? Convert.ToInt32(r["RmBrInv_BarId"]) : 0,
                            RmBrInv_ProductId = helper_repository.CheckForDBNull(r["RmBrInv_ProductId"]) ? Convert.ToInt32(r["RmBrInv_ProductId"]) : 0,
                            RmBrInv_QtyInBar = helper_repository.CheckForDBNull(r["RmBrInv_QtyInBar"]) ? Convert.ToInt32(r["RmBrInv_QtyInBar"]) : 0,
                            BarMenuId = helper_repository.CheckForDBNull(r["RmBrInv_BarMenuId"]) ? Convert.ToInt32(r["RmBrInv_BarMenuId"]) : 0,
                            ErrorDesc = "0|Success"
                        }).ToList();
            return LstRBInv;
        }

        /// <summary>
        /// KRTK - 05/01/2022 - Inserts/updates a record in roombarinventory table using primary key. 0 for insertion, ID for updation
        /// CHAI - 04/15/2026 - Changed RmBrInvId from INT to BIGINT
        /// </summary>
        /// <param name="rbi">RoomBarInventory</param>
        /// <returns>
        /// [Comretvalue] - Returns ID in error desc for insertion, 0 for updation, -1 for no matching record to update
        /// </returns>
        public Comretvalues SvRoomBarInventory(RoomBarInventory rbi)
        {
            Comretvalues cmrt = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);

            try
            {

                dictionputassvar.Add("bgnt_RmBrInvId", (int)DataTypeId.BigInt);
                dictionputassvar.Add("int_RmBrInv_RoomID", (int)DataTypeId.Int);
                dictionputassvar.Add("int_RmBrInv_BarId", (int)DataTypeId.Int);
                dictionputassvar.Add("int_RmBrInv_ProductId", (int)DataTypeId.Int);
                dictionputassvar.Add("int_RmBrInv_QtyInBar", (int)DataTypeId.Int);
                dictionputassvar.Add("int_RmBrInv_BarMenuId", (int)DataTypeId.Int);

                strbuild.Append("1" + helper_repository.colsep + rbi.RmBrInvId + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + rbi.RmBrInv_RoomID + helper_repository.colsep);
                strbuild.Append("3" + helper_repository.colsep + rbi.RmBrInv_BarId + helper_repository.colsep);
                strbuild.Append("4" + helper_repository.colsep + rbi.RmBrInv_ProductId + helper_repository.colsep);
                strbuild.Append("5" + helper_repository.colsep + rbi.RmBrInv_QtyInBar + helper_repository.colsep);
                strbuild.Append("6" + helper_repository.colsep + rbi.BarMenuId);


                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.RoomBarInventory_Save", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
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
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "-  SvRoomBarInventory", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "-  SvRoomBarInventory" };
            }
            return cmrt;
        }

        /// <summary>
        /// KRTK - 05/01/2022 - Inserts/updates a record in roombarinventorylocation table using primary key. 0 for insertion, ID for updation
        /// </summary>
        /// <param name="rbi">RoomBarInventoryLocation</param>
        /// <returns>
        /// [Comretvalue] - Returns ID in error desc for insertion, 0 for updation, -1 for no matching record to update
        /// </returns>
        public RoomBarInventoryLocation SvRoomBarInventoryLocation(RoomBarInventoryLocation rbi, string barId)
        {
            RoomBarInventoryLocation cmrt = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);

            try
            {
                helper_repository.WriteToFile(DateTime.Now + " Object values before update : " + JsonConvert.SerializeObject(rbi) + " for bar " + barId, _appDflts.RMBRINVLOGPATH, "100");


                dictionputassvar.Add("bgnt_RmBrInvLocId", (int)DataTypeId.BigInt);
                dictionputassvar.Add("int_RmBrInvLoc_BrMnuLocId", (int)DataTypeId.Int);
                dictionputassvar.Add("var_RmBrInvLoc_SensorState", (int)DataTypeId.VarChar);
                dictionputassvar.Add("int_RmBrInvLoc_BarId", (int)DataTypeId.Int);
                dictionputassvar.Add("dt_RmBrInvLoc_ExptnLstRfld", (int)DataTypeId.DateTime);
                dictionputassvar.Add("dt_RmBrInvLoc_ExptnDt", (int)DataTypeId.DateTime);
                dictionputassvar.Add("ty_RmBrInvLoc_InspctMode", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("int_RmBrInvLoc_BarMenuId", (int)DataTypeId.Int);
                dictionputassvar.Add("int_RmBrInvLoc_RmBrInvId", (int)DataTypeId.Int);

                strbuild.Append("1" + helper_repository.colsep + rbi.RmBrInvLcId + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + rbi.RmBrInvLc_BrMnuLocId + helper_repository.colsep);
                strbuild.Append("3" + helper_repository.colsep + (rbi.RmBrInvLc_RmLocSte != null ? rbi.RmBrInvLc_RmLocSte.ToString() : LocationState.READY.ToString()) + helper_repository.colsep);
                //strbuild.Append("3" + helper_repository.colsep + rbi.RmBrInvLc_SensorState + helper_repository.colsep);
                strbuild.Append("4" + helper_repository.colsep + rbi.RmBrInvLc_BarID + helper_repository.colsep);
                strbuild.Append("5" + helper_repository.colsep + rbi.RmBrInvLc_ExpLstRfld + helper_repository.colsep);
                strbuild.Append("6" + helper_repository.colsep + rbi.RmBrInvLc_ExpDt + helper_repository.colsep);
                strbuild.Append("7" + helper_repository.colsep + rbi.RmBrInvLc_InspctMde + helper_repository.colsep);
                strbuild.Append("8" + helper_repository.colsep + rbi.BarMenuId + helper_repository.colsep);
                strbuild.Append("9" + helper_repository.colsep + rbi.RmBrInvId);


                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.RoomBarInventoryLocation_Save", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    LocationState? locSte = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0][3]) ? (LocationState)Enum.Parse(typeof(LocationState), dst1.Tables[0].Rows[0][3].ToString(), true) : null;

                    cmrt = new RoomBarInventoryLocation
                    {
                        ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString(),
                        RmBrInvLcId = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0][2]) ? Convert.ToInt32(dst1.Tables[0].Rows[0][2]) : 0,
                        RmBrInvLc_RmLocSte = locSte
                    };

                    helper_repository.WriteToFile(DateTime.Now + "Updated sensor state is  : " + (locSte != null ? locSte.ToString() : "No sensor state") + " for bar " + barId, _appDflts.RMBRINVLOGPATH, "100");
                }
                else
                {
                    cmrt = new RoomBarInventoryLocation { ErrorDesc = "-1|Failed" };
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "-  SvRoomBarInventoryLocation", this.GetType().Name);
                cmrt = new RoomBarInventoryLocation { ErrorDesc = helper_repository.strinternalerror + "-  SvRoomBarInventoryLocation" };
            }
            return cmrt;
        }

        /// <summary>
        /// SMR   -- 12/11/2023 -- Update only sensor state once refill is done
        /// </summary>
        /// <param name="rbi"></param>
        /// <param name="pLocSnsrSte"></param>
        /// <returns></returns>
        public RoomBarInventoryLocation SvRoomBarSnsrStePstRfl(RoomBarInventoryLocation rbi, LocationState pLocSnsrSte, string barId)
        {
            RoomBarInventoryLocation cmrt = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);

            try
            {
                helper_repository.WriteToFile(DateTime.Now + " Object values before update : " + JsonConvert.SerializeObject(rbi) + " for bar " + barId, _appDflts.RMBRINVLOGPATH, "100");

                helper_repository.WriteToFile(DateTime.Now + " Sensor state to be updated is  : " + pLocSnsrSte.ToString() + " for bar " + barId, _appDflts.RMBRINVLOGPATH, "100");

                dictionputassvar.Add("bgnt_RmBrInvLocId", (int)DataTypeId.BigInt);
                dictionputassvar.Add("var_RmBrInvLoc_SensorState", (int)DataTypeId.VarChar);

                strbuild.Append("1" + helper_repository.colsep + rbi.RmBrInvLcId + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + pLocSnsrSte.ToString());


                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.RmBrSnsrStePstRfl_Updt", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    LocationState? locSte = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0][3]) ? (LocationState)Enum.Parse(typeof(LocationState), dst1.Tables[0].Rows[0][3].ToString(), true) : null;

                    cmrt = new RoomBarInventoryLocation { ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString(),
                        RmBrInvLcId = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0][2]) ? Convert.ToInt32(dst1.Tables[0].Rows[0][2]) : 0 ,
                        RmBrInvLc_RmLocSte = locSte
                    };

                    helper_repository.WriteToFile(DateTime.Now + " Updated sensor state is  : " + (locSte != null ? locSte.ToString() : "No sensor state") + " for bar " + barId, _appDflts.RMBRINVLOGPATH, "100");
                }
                else
                {
                    cmrt = new RoomBarInventoryLocation { ErrorDesc = "-1|Failed" };
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "-  SvRoomBarInventoryLocation", this.GetType().Name);
                cmrt = new RoomBarInventoryLocation { ErrorDesc = helper_repository.strinternalerror + "-  SvRoomBarInventoryLocation" };
            }
            return cmrt;
        }

        /// <summary>
        /// GP - Insert bar location to room bar inventory table from barmenulocdtls with bar_barid 
        /// </summary>
        /// <param name="Bar"></param>
        /// <returns></returns>
        public Comretvalues InsertRoomBarInventorylocation(Bar bar, string cmdType)
        {
            Comretvalues cmrt = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            int brmenuId = 0;
            try
            {

                dictionputassvar.Add("var_Bar_BarID", (int)DataTypeId.VarChar);

                strbuild.Append("1" + helper_repository.colsep + bar.Bar_barId);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                if(cmdType == "Reset" || cmdType == "Release")
                    dst1 = db1.DBTransact("S5NTP.RoomInventoryLocState_Updt", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
                else
                    dst1 = db1.DBTransact("S5NTP.RoomInventory_Ins", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (Convert.ToInt32(dst1.Tables[0].Rows[0][0].ToString()) > -1)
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
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- InsertRoomBarInventorylocation", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- InsertRoomBarInventorylocation" };
            }
            return cmrt;
        }

        /// <summary>
        /// SMR - 10/05/2023 - get sensor state for a product based on barid, shelfname, X & Y position
        /// </summary>
        /// <param name="rbl"></param>
        /// <returns></returns>
        public RoomBarInventoryLocation GetPrdLocSnsrSteForPrd(RoomBarInventoryLocation rbl)
        {
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            try
            {
                dictionputassvar.Add("int_Barid", (int)DataTypeId.Int);
                dictionputassvar.Add("var_ShlfName", (int)DataTypeId.VarChar);
                dictionputassvar.Add("int_PosX", (int)DataTypeId.Int);
                dictionputassvar.Add("int_PosY", (int)DataTypeId.Int);


                strbuild.Append("1" + helper_repository.colsep + rbl.RmBrInvLc_BarID + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + rbl.RmBrInvLc_BarLocInfo.BarLoc_ShelfName + helper_repository.colsep);
                strbuild.Append("3" + helper_repository.colsep + rbl.RmBrInvLc_BarLocInfo.BarLoc_PositionX + helper_repository.colsep);
                strbuild.Append("4" + helper_repository.colsep + rbl.RmBrInvLc_BarLocInfo.BarLoc_PositionY);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.GetLocSnsrSteForPrd", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (Convert.ToInt32(dst1.Tables[0].Rows[0][0].ToString()) == 0)
                    {
                        string locState = Convert.ToString(dst1.Tables[0].Rows[0]["SensorState"]);
                        rbl.RmBrInvLc_RmLocSte = (LocationState)Enum.Parse(typeof(LocationState), locState, true);
                        rbl.ErrorDesc = "0";
                    }
                    else
                    {
                        rbl.ErrorDesc = "-1";
                    }
                }
                else
                {
                    rbl.ErrorDesc = "-1";
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GetPrdLocSnsrSteForPrd", this.GetType().Name);
                rbl.ErrorDesc = "-1";
            }

            return rbl;
        }

        /// <summary>
        /// KRTK - 05/22/2025 - Gets list of released bars without inventory data
        /// KRTK - 09/12/2025 - Made changes to pick bar related information
        /// </summary>
        /// <returns>
        ///     List<Bar> - List of bar object
        /// </returns>
        public List<Bar> GetReleasedBarsWithoutInv()
        {
            //List<string> inv = new();
            List<Bar> bars = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            try
            {
                dst1 = db1.DBTransact("S5NTP.GetBarsWithoutInvData", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
                //if (dst1.Tables.Count > 0 && dst1.Tables[0].Rows.Count > 0)
                //{
                //    foreach (DataRow i in dst1.Tables[0].Rows)
                //        if (helper_repository.CheckForDBNull(i["Bar_barId"]))
                //            inv.Add(i["Bar_barId"].ToString());
                //}
                if(dst1.Tables.Count > 0)
                {
                    foreach(DataTable dt in dst1.Tables)
                    {
                        if(dt.Rows.Count > 0)
                            bars.AddRange(GetReleasedBarsWithoutInv(dt));

                    }
                    // KRTK - 09/16/2025 - Picking distinct objects by Barid as sometimes both data tables can have the same bar
                    bars = bars.DistinctBy(b => b.Barid).ToList();
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + " - GetReleasedBarsWithoutInv", this.GetType().Name);
            }
            return bars;
        }


        /// <summary>
        /// KRTK - 09/12/2025 - Converts datatable into List<Bar>
        /// </summary>
        /// <returns>
        ///     List<Bar> - List of bar objects
        /// </returns>
        private List<Bar> GetReleasedBarsWithoutInv(DataTable dt)
        {
            List<Bar> LstBar = new();
            LstBar = (from r in dt.AsEnumerable()
                      select new Bar
                      {
                          Barid = helper_repository.CheckForDBNull(r["Barid"]) ? Convert.ToInt32(r["Barid"]) : 0,
                          Bar_barId = helper_repository.CheckForDBNull(r["Bar_barId"]) ? Convert.ToString(r["Bar_barId"]) : "",
                          Bar_resetState = helper_repository.CheckForDBNull(r["Bar_resetState"])
                               ?
                               ((Convert.ToInt32(r["Bar_resetState"]) > 0)
                                   ?
                                       (ResetProcessingState)Convert.ToInt32(r["Bar_resetState"])
                                   :
                                   null)
                               :
                               null,
                          Bar_stageState = helper_repository.CheckForDBNull(r["Bar_stageState"])
                               ?
                               ((Convert.ToInt32(r["Bar_stageState"]) > 0)
                                   ?
                                       (Stage)Convert.ToInt32(r["Bar_stageState"])
                                   :
                                   null)
                               :
                               null,
                          Bar_status = helper_repository.CheckForDBNull(r["Bar_status"])
                               ?
                               ((Convert.ToInt32(r["Bar_status"]) > 0)
                                   ?
                                       (BarStatus)Convert.ToInt32(r["Bar_status"])
                                   :
                                   null)
                               :
                               null,
                          Bar_refilledBy = helper_repository.CheckForDBNull(r["Bar_refilledBy"]) ? Convert.ToInt32(r["Bar_refilledBy"]) : 0,
                          Bar_lastRefilled = helper_repository.CheckForDBNull(r["Bar_lastRefilled"]) ? Convert.ToDateTime(r["Bar_lastRefilled"]) : helper_repository.datetimedefault(),
                          Bar_parentRoom = helper_repository.CheckForDBNull(r["RoomID"]) ? new() { RoomId = Convert.ToInt32(r["RoomID"]), RoomNumber = helper_repository.CheckForDBNull(r["Room_Number"]) ? Convert.ToString(r["Room_Number"]) : "", } : new() { RoomId = 0, RoomNumber = "" },
                          ErrorDesc = "0|Success"
                      }).ToList();
            return LstBar;
        }
    }
}
