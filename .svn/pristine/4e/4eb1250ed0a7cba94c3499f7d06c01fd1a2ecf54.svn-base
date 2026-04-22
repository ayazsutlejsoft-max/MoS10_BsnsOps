using MySql.Data.MySqlClient;
using MySqlX.XDevAPI.Relational;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

//using Newtonsoft.Json.Linq;
using NTPS5.BsnsOps.Model;
using NTPS5.BsnsOps.Model.Events;
using NTPS5.BsnsOps.Model.HHUEvents;
using S5NTP.BarCommandBsnsOps;
using S5NTP.DBManagement;
using S5NTP.ErrorPublisher;
using S5NTP.MySQLCmdPrms;
using S5NTP.ResourcesBsnsOps;
using System.Buffers.Text;
using System.Data;
using System.Text;
//using WebAttendantBsnsOps;

namespace ReportsBsnsOps
{
    public class ReportsOps : MySQLCmdRet
    {
        private ApplicationDefaults _appDflts;
        public ReportsOps(ApplicationDefaults applicationDefaults)
        {
            _appDflts = applicationDefaults;
        }

        /// <summary>
        /// KRTK - 13/02/2023 - Gets room status report
        /// </summary>
        /// <param name="rp">RoomStatusRprtFlt</param>
        /// <returns>
        /// [List<RoomStatusRprt>] - List of records containing room status info
        /// </returns>
        public List<RoomStatusRprt> GtRoomStatusRprt(RoomStatusRprtFlt rp)
        {
            List<RoomStatusRprt> LstRprt = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            try
            {
                dictionputassvar.Add("lt_Rooms", (int)DataTypeId.LongText);
                dictionputassvar.Add("var_RoomStatus", (int)DataTypeId.VarChar);

                strbuild.Append("1" + helper_repository.colsep + rp.RoomIDs + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + rp.RoomSts);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.GetRoomStatusReport", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        LstRprt = getRoomStatusRprtDt(dst1);
                    }
                    else
                    {
                        LstRprt = new List<RoomStatusRprt> { new RoomStatusRprt { ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() } };
                    }
                }
                else
                {
                    LstRprt = new List<RoomStatusRprt> { new RoomStatusRprt { ErrorDesc = "-1|No data found" } };
                }
            }
            catch (Exception execp)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(execp, "Internal Server Error - GtRoomStatusRprt", this.GetType().Name);
                LstRprt = new List<RoomStatusRprt> { new RoomStatusRprt { ErrorDesc = "-1 | Internal Server Error - GtRoomStatusRprt" } };
            }

            return LstRprt;
        }

        // KRTK - 01/15/2025 - [MS-892] -  Made changes as per requirement to pick all records for rooms with mutliple bars
        // KRTK - 03/20/2025 - Added lock intended for Testset and Refill tablet - BarIntndLckTs, BarIntndLckRfl
        // KRTK - 03/20/2025 - Changed BarLockSts enum to PhysicalDoorLockState enum for BarLockSts, BarIntndLck, BarIntndLckTs, BarIntndLckRfl
        private List<RoomStatusRprt> getRoomStatusRprtDt(DataSet dst1)
        {
            List<RoomStatusRprt> LstRprt = new();
            DataTable dt = dst1.Tables[0].AsEnumerable().CopyToDataTable();
            LstRprt = (from r in dt.AsEnumerable()
                       select new RoomStatusRprt
                       {
                           RoomId = helper_repository.CheckForDBNull(r["RoomID"]) ? Convert.ToInt32(r["RoomID"]) : 0,
                           RoomNumber = helper_repository.CheckForDBNull(r["Room_Number"]) ? Convert.ToString(r["Room_Number"]) : "",
                           RoomSts = helper_repository.CheckForDBNull(r["RmPms_Sts"]) ? (Convert.ToByte(r["RmPms_Sts"]) == (byte)1 ? "Occupied" : "Vacant") : "Vacant",
                           BarSecruityLckSts = helper_repository.CheckForDBNull(r["Security_Lock"]) ? ((BarLockSts)Convert.ToByte(r["Security_Lock"])).ToString() : BarLockSts.NONE.ToString(),
                           BarLockSts = helper_repository.CheckForDBNull(r["Lock_Actual"]) ? ((PhysicalDoorLockState)Convert.ToByte(r["Lock_Actual"])).ToString().Replace("_LOCK_STATE", "") : PhysicalDoorLockState.UNKNOWN_LOCK_STATE.ToString().Replace("_LOCK_STATE", ""),
                           BarIntndLck = helper_repository.CheckForDBNull(r["Bar_IntendedLock"]) ? ((PhysicalDoorLockState)Convert.ToByte(r["Bar_IntendedLock"])).ToString().Replace("_LOCK_STATE", "") : PhysicalDoorLockState.UNKNOWN_LOCK_STATE.ToString().Replace("_LOCK_STATE", ""),
                           BarIntndLckTs = helper_repository.CheckForDBNull(r["Bar_IntendedLockTs"]) ? ((PhysicalDoorLockState)Convert.ToByte(r["Bar_IntendedLockTs"])).ToString().Replace("_LOCK_STATE", "") : PhysicalDoorLockState.UNKNOWN_LOCK_STATE.ToString().Replace("_LOCK_STATE", ""),
                           BarIntndLckRfl = helper_repository.CheckForDBNull(r["Bar_IntendedLockRfl"]) ? ((PhysicalDoorLockState)Convert.ToByte(r["Bar_IntendedLockRfl"])).ToString().Replace("_LOCK_STATE", "") : PhysicalDoorLockState.UNKNOWN_LOCK_STATE.ToString().Replace("_LOCK_STATE", ""),
                           RefillSts = helper_repository.CheckForDBNull(r["RflRm_Sts"]) ? (Convert.ToByte(r["RflRm_Sts"]) == (byte)1 ? "Refill Scheduled" : "No Refill") : "No Refill",
                           BarStageState = helper_repository.CheckForDBNull(r["Bar_stageState"]) ? ((Stage)Convert.ToByte(r["Bar_stageState"])).ToString() : Stage.DEFAULT.ToString(),
                           GuestName = helper_repository.CheckForDBNull(r["RmPms_GuestNm"]) ? Convert.ToString(r["RmPms_GuestNm"]) : "",
                           AccNumber = helper_repository.CheckForDBNull(r["RmPms_AccNo"]) ? Convert.ToString(r["RmPms_AccNo"]) : "",
                           CheckInDate = helper_repository.CheckForDBNull(r["RmPms_CheckIn"]) ? Convert.ToDateTime(r["RmPms_CheckIn"]) : helper_repository.datetimedefault(),
                           ExpDeparture = helper_repository.CheckForDBNull(r["RmPms_CheckOut"]) ? Convert.ToDateTime(r["RmPms_CheckOut"]) : helper_repository.datetimedefault(),
                           Barid = helper_repository.CheckForDBNull(r["Barid"]) ? Convert.ToInt32(r["Barid"]) : 0,
                           Bar_barId = helper_repository.CheckForDBNull(r["Bar_barId"]) ? Convert.ToString(r["Bar_barId"]) : "",
                           ErrorDesc = "0|Success"
                       }).ToList();
            return LstRprt;
        }


        /// <summary>
        /// GP - 19/05/2023 - Gets all of sales records adds a new record displaying occlusion
        /// KRTK - 11/29/2023 - Added condition to check whether dataset contains at least 1 table to avoid exception
        /// </summary>
        /// <returns>
        /// [List<Sale>] - Gets List of all of sales records info if data present else single object with ErrorDesc in list
        /// </returns>
        public List<Sale> GetAllSaleDataReport(SalesRprt sl)
        {
            List<Sale> LstSl = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);

            try
            {
                dictionputassvar.Add("lt_Rooms", (int)DataTypeId.LongText);
                dictionputassvar.Add("dt_StartDate", (int)DataTypeId.DateTime);
                dictionputassvar.Add("dt_EndDate", (int)DataTypeId.DateTime);
                dictionputassvar.Add("var_Products", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_ProductCategories", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_Sources", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_SaleTypes", (int)DataTypeId.VarChar);
                dictionputassvar.Add("lt_Checks", (int)DataTypeId.LongText);

                strbuild.Append("1" + helper_repository.colsep + sl.RoomIDs + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + sl.StartDate + helper_repository.colsep);
                strbuild.Append("3" + helper_repository.colsep + sl.EndDate + helper_repository.colsep);
                strbuild.Append("4" + helper_repository.colsep + sl.ProductIDs + helper_repository.colsep);
                strbuild.Append("5" + helper_repository.colsep + sl.ProductCategoryIDs + helper_repository.colsep);
                strbuild.Append("6" + helper_repository.colsep + sl.Sources + helper_repository.colsep);
                strbuild.Append("7" + helper_repository.colsep + sl.SaleTypes + helper_repository.colsep);
                strbuild.Append("8" + helper_repository.colsep + sl.Checks);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.GetSalesReport", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
                if (dst1.Tables.Count > 0 && dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {

                        LstSl = GetAllSaleDataReport(dst1, sl);
                    }
                    else
                    {
                        LstSl = new List<Sale> { new Sale { ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() } };
                    }
                }
                else
                {
                    LstSl = new List<Sale> { new Sale { ErrorDesc = "-1|No data found" } };
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GetAllSaleDataReport", this.GetType().Name);
                LstSl = new List<Sale> { new Sale { ErrorDesc = helper_repository.strinternalerror + "- GetAllSaleDataReport" } };
            }
            return LstSl;
        }
        /// <summary>
        /// GP - 19/05/2023 -  Gets the list of Sales from dataset
        /// KRTK - 12/04/2023 -  Made changes to send occlusion date when check filter is being used
        /// KRTK - 01/05/2024 - MS-62 -  If occlusion is selected along with any other filter only occlusion and other filter realted data should be selected
        /// KRTK - 02/29/2024 - MS-273 - Occlusion records should be picked only if void sale time falls within date range
        /// KRTK - 03/15/2024 - MS-316 - Ignore date range if Checks filter is not empty, because of the previous change if check number filter was not working if checks doesn't fall within date range
        /// SMR - 09/18/2025 - MS-929 Destocked Sale Type Format Differs from Actual Sales Type in Sales Report - Converting from UPPERCASE to Sentence case
        /// CHAI - 11/04/2025 - MS-1208 - a variable named occlusion is been used inorder to hold the value of the sale_OcclusionByte from the sale and  a block of code is been commented above which reason is been summarized .
        ///  CHAI - 04/15/2026 - Changed SaleId from INT to BIGINT
        /// </summary>
        /// <param name="dst1"></param>
        /// <returns>
        /// [List<Sale>] - Gets the list of Sales from dataset
        /// </returns>
        private List<Sale> GetAllSaleDataReport(DataSet dst1, SalesRprt SlsFltr)
        {
            List<Sale> LstSl = new();

            decimal Total_costtohotel = 0;
            decimal Sale_price = 0;
            decimal Tax_Field = 0;
            decimal Service_Charge_Taxes = 0;
            decimal Line_Total = 0;
            


            for (int i = 0; i < dst1.Tables[0].Rows.Count; i++)
            {
                Sale sl = new();
                byte occlusion = 0;
                sl.SaleId = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["SaleId"]) ? Convert.ToInt64(dst1.Tables[0].Rows[i]["SaleId"]) : 0;
                sl.Sale_BarId = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["Sale_BarId"]) ? Convert.ToInt32(dst1.Tables[0].Rows[i]["Sale_BarId"]) : 0;
                sl.Bar_BarId = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["Bar_BarId"]) ? Convert.ToInt32(dst1.Tables[0].Rows[i]["Bar_BarId"]) : 0;
                sl.Sale_RoomId = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["Sale_RoomId"]) ? Convert.ToInt32(dst1.Tables[0].Rows[i]["Sale_RoomId"]) : 0;
                sl.Room_Number = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["Room_Number"]) ? Convert.ToString(dst1.Tables[0].Rows[i]["Room_Number"]) : "";
                sl.Sale_PrdId = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["Sale_PrdId"]) ? Convert.ToInt32(dst1.Tables[0].Rows[i]["Sale_PrdId"]) : 0;
                sl.Product_Name = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["Prd_Name"]) ? Convert.ToString(dst1.Tables[0].Rows[i]["Prd_Name"]) : "";

                //SMR - 09/18/2025 - MS-929 Destocked Sale Type Format Differs from Actual Sales Type in Sales Report - Converting from UPPERCASE to Sentence case
                if (helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["Sale_SaleType"]))
                {
                    sl.Sale_SaleType = Convert.ToString(dst1.Tables[0].Rows[i]["Sale_SaleType"]);
                    if (sl.Sale_SaleType == "DESTOCKED")
                        sl.Sale_SaleType = "Destocked";
                }
                
                //sl.Sale_SaleType = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["Sale_SaleType"]) ? Convert.ToString(dst1.Tables[0].Rows[i]["Sale_SaleType"]) : "";
                sl.Sale_HtlCst = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["Sale_HtlCst"]) ? Convert.ToDecimal(dst1.Tables[0].Rows[i]["Sale_HtlCst"]) : 0;
                sl.Sale_CstmrSlsPrc = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["Sale_CstmrSlsPrc"]) ? Convert.ToDecimal(dst1.Tables[0].Rows[i]["Sale_CstmrSlsPrc"]) : 0;
                sl.SlsCtgryTx_SrcvChrgTax = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["Sale_SrvcChrgTax"]) ? Convert.ToDecimal(dst1.Tables[0].Rows[i]["Sale_SrvcChrgTax"]) : 0;
                sl.SlsCtgryTx_SrcvChrgPrcng = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["Sale_SrvcChrgPrctg"]) ? Convert.ToDecimal(dst1.Tables[0].Rows[i]["Sale_SrvcChrgPrctg"]) : 0;
                sl.Sale_LineTotal = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["Sale_LineTotal"]) ? Convert.ToDecimal(dst1.Tables[0].Rows[i]["Sale_LineTotal"]) : 0;
                sl.Sale_Status = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["Sale_Status"]) ? Convert.ToString(dst1.Tables[0].Rows[i]["Sale_Status"]) : "";
                if (sl.Sale_Status == "posted") sl.Sale_Status = "Posted";
                if (sl.Sale_Status == "pending") sl.Sale_Status = "Pending";

                sl.Sale_SaleTimeStamp = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["Sale_SaleTimeStamp"]) ? Convert.ToDateTime(dst1.Tables[0].Rows[i]["Sale_SaleTimeStamp"]) : helper_repository.datetimedefault();

                occlusion = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["Sale_OcclusionByte"]) ? Convert.ToByte(dst1.Tables[0].Rows[i]["Sale_OcclusionByte"]) : (byte)0;
                sl.Sale_User = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["Sale_User"]) ? Convert.ToString(dst1.Tables[0].Rows[i]["Sale_User"]) : "";
                //sl.Sale_TaxField = sl.Sale_LineTotal - (sl.Sale_CstmrSlsPrc + sl.SlsCtgryTx_SrcvChrgTax + sl.SlsCtgryTx_SrcvChrgPrcng);
                sl.Sale_TaxField = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["Sale_TaxPercentage_Prcntg"]) ? Convert.ToDecimal(dst1.Tables[0].Rows[i]["Sale_TaxPercentage_Prcntg"]) : 0;
                sl.Sale_McsCheck = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["Sale_McsCheck"]) ? Convert.ToInt32(dst1.Tables[0].Rows[i]["Sale_McsCheck"]) : 0;
                
                sl.Sale_UsedHHPrice = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["Sale_UsedHHPrice"]) ? Convert.ToByte(dst1.Tables[0].Rows[i]["Sale_UsedHHPrice"]) : (byte)0;

                sl.Sale_ExtendedPrice = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["Sale_ExtendedPrice"]) ? Convert.ToDecimal(dst1.Tables[0].Rows[i]["Sale_ExtendedPrice"]) : 0;
              
               


                sl.ErrorDesc = "0|Success";
                // KRTK - 02/29/2024 - MS-273 - Added to stop addition of main record in case it is an occluded record falling within date range
                // KRTK - 03/15/2024 - MS-316 - Ignore date range if Checks filter is not empty
                if ((sl.Sale_SaleTimeStamp >= SlsFltr.StartDate && sl.Sale_SaleTimeStamp <= SlsFltr.EndDate) || !string.IsNullOrWhiteSpace(SlsFltr.Checks))
                    LstSl.Add(sl);

                // KRTK - 02/29/2024 - MS-273 - Added to insert occluded record in case it is falling within date range
                DateTime voiddt = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["Sale_VoidDt"]) ? Convert.ToDateTime(dst1.Tables[0].Rows[i]["Sale_VoidDt"]) : helper_repository.datetimedefault();
                // KRTK - 03/15/2024 - MS-316 - Ignore date range if Checks filter is not empty
                if (occlusion!= 0 && ((voiddt >= SlsFltr.StartDate && voiddt <= SlsFltr.EndDate) || !string.IsNullOrWhiteSpace(SlsFltr.Checks)))
                {
                    Sale saleocculsion = new Sale
                    {
                        SaleId = sl.SaleId,
                        Sale_BarId = sl.Sale_BarId,
                        Bar_BarId = sl.Bar_BarId,
                        Sale_RoomId = sl.Sale_RoomId,
                        Room_Number = sl.Room_Number,
                        Sale_PrdId = sl.Sale_PrdId,
                        Product_Name = sl.Product_Name,
                        Sale_SaleType = sl.Sale_SaleType,
                        SlsCtgryTx_SrcvChrgTax = -sl.SlsCtgryTx_SrcvChrgTax,
                        SlsCtgryTx_SrcvChrgPrcng = -sl.SlsCtgryTx_SrcvChrgPrcng,
                        Sale_LineTotal = -sl.Sale_LineTotal,
                        Sale_OcclusionByte = occlusion,
                        Sale_User = sl.Sale_User,
                        Sale_Status = "Returned",
                        Sale_SaleTimeStamp = voiddt,
                        Sale_HtlCst = -sl.Sale_HtlCst,
                        Sale_CstmrSlsPrc = -sl.Sale_CstmrSlsPrc,
                        Sale_TaxField = -sl.Sale_TaxField,
                        Sale_McsCheck = sl.Sale_McsCheck,
                        ErrorDesc = "0|Success"
                    };
                    LstSl.Add(saleocculsion);
                }
                // sl.Sale_OcclusionByte = (byte)0;
            }

            //SMR - 01/11/2024 - commenting the condition for check number, because as per new MB request and S4 checknumber should work with saletype filter
            //KRTK - 12/04/2023 - If check filter is being used, need to send occlusions also, ignoring SaleType filter
            if (!String.IsNullOrEmpty(SlsFltr.SaleTypes) /*&& SlsFltr.Checks == ""*/)
            {
                //SMR - 10/13/2023 - If Only Occlusion is selected in filter - then only send Occlusion data - 
                if (SlsFltr.SaleTypes == "Occlusion")
                {
                    LstSl = LstSl.Where(s => s.Sale_Status == "Returned").ToList();
                }
                //SMR - 10/27/2023 - If all source type selected except Occlusion - then send all sales exclusion excluding Occlusion
                else if (!SlsFltr.SaleTypes.Contains("Occlusion"))
                {
                    LstSl = LstSl.Where(s => s.Sale_Status != "Returned").ToList();
                }

                // <Summary>
                // KRTK - 01/ 05/2024 - MS - 62 - If occlusion is selected along with any other filter only occlusion and other filter realted data should be selected
                // CHAI - 11/04/2025 - MS- 1208 - This particular block of code is been commented as we are displaying all the sales  based on the filter that is been choosen .
                //        If both occlusion and any normal sale filter is been choosen  then that condition in the code block is already been handled correctly and there is no need of an explict condition . Previously based on S4 use case we were displaying only occlusion sales by removing duplicate sale.
                // CHAI - 11/11/2025 - MS-1208  - The previously commented code has been uncommented and modified.When the filter type 'Occlusion' is selected along with any other filter, both occluded sales (irrespective of sale type) and normal sales for the selected filter are displayed.
                // </summary>
                else if (SlsFltr.SaleTypes.Contains("Occlusion"))
                {
                    //LstSl = LstSl.Where(s => s.Sale_OcclusionByte == 1 || (s.Sale_OcclusionByte == 0 && !LstSl.Any(other => other.SaleId == s.SaleId && other.Sale_OcclusionByte == 1))).ToList();
                    // LstSl = LstSl.Where(s => s.Sale_OcclusionByte == 1 || s.Sale_OcclusionByte == 0).ToList();
                    LstSl = LstSl.Where(s => s.Sale_OcclusionByte == 1 ||(s.Sale_OcclusionByte == 0 && SlsFltr.SaleTypes.Contains(s.Sale_SaleType))).ToList();
                }
               
            }
         

            if (LstSl.Count > 0)
            {
                Sale Total_sale = new Sale()
                {
                    Sale_HtlCst = LstSl.Sum(s => s.Sale_HtlCst),
                    Sale_CstmrSlsPrc = LstSl.Sum(s => s.Sale_CstmrSlsPrc),
                    Sale_TaxField = LstSl.Sum(s => s.Sale_TaxField),
                    SlsCtgryTx_SrcvChrgPrcng = LstSl.Sum(s => s.SlsCtgryTx_SrcvChrgPrcng),
                    SlsCtgryTx_SrcvChrgTax = LstSl.Sum(s => s.SlsCtgryTx_SrcvChrgTax),
                    Sale_LineTotal = LstSl.Sum(s => s.Sale_LineTotal)
                };

                LstSl.Add(Total_sale);
                

            }
            //SMR - 08/07/2024 - MS-689
            else
            {
                Sale emptyObj = new Sale()
                {
                    ErrorDesc = "-1|No data found"
                };
                LstSl.Add(emptyObj);
            }
            return LstSl;
        }


        /// <summary>
        /// GP - 11/07/2023 - Saves individual Automatic report details. 
        /// </summary>
        /// <param name="rf"></param>
        /// <returns>[Comretvalues] -  Gets successful or fail message when updated</returns>
        public Comretvalues Auto_Rprts_Save(Auto_Rprts auto_Rprts)
        {
            Comretvalues cmrt = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            BarCommandOps brcmdOps = new(_appDflts);
            try
            {
                dictionputassvar.Add("int_auto_rprtsID", (int)DataTypeId.Int);
                dictionputassvar.Add("int_auto_Rprt_name_id", (int)DataTypeId.Int);
                dictionputassvar.Add("var_Recipient_Emails", (int)DataTypeId.VarChar);
                dictionputassvar.Add("ty_File_Type", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("ty_Frequency", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("dt_auto_rprts_DT", (int)DataTypeId.DateTime);

                strbuild.Append("1" + helper_repository.colsep + auto_Rprts.auto_rprtsID + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + auto_Rprts.auto_Rprt_name_id + helper_repository.colsep);
                strbuild.Append("3" + helper_repository.colsep + auto_Rprts.Recipient_Emails + helper_repository.colsep);
                strbuild.Append("4" + helper_repository.colsep + (auto_Rprts.auto_File_Type != null ? (byte)auto_Rprts.auto_File_Type.GetValueOrDefault() : (byte)File_Type.EXCEL) + helper_repository.colsep);
                strbuild.Append("5" + helper_repository.colsep + (auto_Rprts.auto_Frequency != null ? (byte)auto_Rprts.auto_Frequency.GetValueOrDefault() : (byte)Frequency.Daily) + helper_repository.colsep);
                strbuild.Append("6" + helper_repository.colsep + (String.IsNullOrEmpty(auto_Rprts.auto_rprts_DT.ToString()) ? helper_repository.datetimedefault() : auto_Rprts.auto_rprts_DT));

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.Auto_Rprts_Save", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (Convert.ToInt32(dst1.Tables[0].Rows[0][0].ToString()) > 0)
                    {

                        cmrt = new Comretvalues { Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() };
                        brcmdOps.UpdateAllBarInfoAtCache();
                    }
                    else
                    {
                        cmrt = new Comretvalues { Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() };
                    }
                }
                else
                {
                    cmrt = new Comretvalues { Comm_ErrorDesc = "-1 | Save Failed" };
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GetAttendantRefill", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "-GetAttendantRefill" };
            }
            return cmrt;
        }


        /// <summary>
        /// GP - 11/07/2023 - Gets all of Auto_Rprts when int_auto_rprtsID is 0 else individual report
        /// </summary>
        /// <returns>
        /// [List<Sale>] - Gets List of all of Auto_Rprts info if data present else single object with ErrorDesc in list
        /// </returns>
        public List<Auto_Rprts> Get_Auto_Rprts(Auto_Rprts auto_Rprts)
        {
            List<Auto_Rprts> Lst_Auto_Rprts = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);

            try
            {
                dictionputassvar.Add("int_auto_rprtsID", (int)DataTypeId.Int);

                strbuild.Append("1" + helper_repository.colsep + auto_Rprts.auto_rprtsID);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.Get_Auto_Rprts", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {

                        Lst_Auto_Rprts = Get_Auto_Rprts(dst1);
                    }
                    else
                    {
                        Lst_Auto_Rprts = new List<Auto_Rprts> { new Auto_Rprts
                        {
                            ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString(),
                            Lst_report_name = GetReport_Names(dst1)

                        } };


                    }
                }
                else
                {
                    Lst_Auto_Rprts = new List<Auto_Rprts> { new Auto_Rprts { ErrorDesc = "-1|Data No data found", Lst_report_name = GetReport_Names(dst1) } };
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- Get_Auto_Rprts", this.GetType().Name);
                Lst_Auto_Rprts = new List<Auto_Rprts> { new Auto_Rprts { ErrorDesc = helper_repository.strinternalerror + "- Get_Auto_Rprts" } };
            }
            return Lst_Auto_Rprts;
        }

        /// <summary>
        /// GP - 11/7/2023 - Gets all of Auto_Rprts when int_auto_rprtsID is 0 else individual report from dataset
        /// KRTK - 12/18/2023 - MS-89 - Added LINQ query to update PDFEXCEL to PDF & EXCEL in Auto_Rprts objects
        /// KRTK - 12/18/2023 - Replaced LINQ with a ternary operator condition as it is more efficient
        /// </summary>
        /// <param name="dataSet"></param>
        /// <returns></returns>
        public List<Auto_Rprts> Get_Auto_Rprts(DataSet dataSet)
        {
            List<Auto_Rprts> Lst_Auto_Rprts = new();
            DataTable dt = dataSet.Tables[0].AsEnumerable().CopyToDataTable();
            Lst_Auto_Rprts = (from r in dt.AsEnumerable()
                              select new Auto_Rprts
                              {
                                  auto_rprtsID = helper_repository.CheckForDBNull(r["auto_rprtsID"]) ? Convert.ToInt32(r["auto_rprtsID"]) : 0,
                                  auto_Rprt_name_id = helper_repository.CheckForDBNull(r["auto_Rprt_name_id"]) ? Convert.ToInt32(r["auto_Rprt_name_id"]) : 0,
                                  Rprts_Name = helper_repository.CheckForDBNull(r["Report_Name"]) ? Convert.ToString(r["Report_Name"]) : "",
                                  Recipient_Emails = helper_repository.CheckForDBNull(r["Recipient_Emails"]) ? Convert.ToString(r["Recipient_Emails"]) : "",
                                  auto_File_Type = helper_repository.CheckForDBNull(r["File_Type"])
                                       ?
                                       ((Convert.ToInt32(r["File_Type"]) > 0)
                                           ?
                                               (File_Type)Convert.ToInt32(r["File_Type"])
                                           :
                                           null)
                                       :
                                       null,
                                  File_Type_str = helper_repository.CheckForDBNull(r["File_Type"]) ? ((Convert.ToInt32(r["File_Type"]) > 0)
                                            ?                                // KRTK - 12/18/2023 - Added to replace PDFEXCEL with PDF & EXCEL
                                             Enum.GetName(typeof(File_Type), (Convert.ToInt32(r["File_Type"]))) == "PDFEXCEL" ? "PDF & EXCEL" : Enum.GetName(typeof(File_Type), (Convert.ToInt32(r["File_Type"])))
                                           :
                                             "")
                                           :
                                             "",
                                  auto_Frequency = helper_repository.CheckForDBNull(r["Frequency"])
                                       ?
                                       ((Convert.ToInt32(r["Frequency"]) > 0)
                                           ?
                                               (Frequency)Convert.ToInt32(r["Frequency"])
                                           :
                                           null)
                                       :
                                       null,
                                  Frequency_str = helper_repository.CheckForDBNull(r["Frequency"]) ? ((Convert.ToInt32(r["Frequency"]) > 0)
                                            ?
                                             Enum.GetName(typeof(Frequency), (Convert.ToInt32(r["Frequency"])))
                                           :
                                             "")
                                           :
                                             "",
                                  auto_rprts_DT = helper_repository.CheckForDBNull(r["auto_rprts_DT"]) ? Convert.ToDateTime(r["auto_rprts_DT"]) : helper_repository.datetimedefault(),
                                  Lst_report_name = GetReport_Names(dataSet),
                                  ErrorDesc = "0|Success"
                              }).ToList();
            // KRTK - 12/18/2023 - Added this to update PDFEXCEL to PDF & EXCEL in objects
            //Lst_Auto_Rprts = Lst_Auto_Rprts
            //                .Select(item =>
            //                {
            //                    if (item.File_Type_str == "PDFEXCEL")
            //                    {
            //                        item.File_Type_str = "PDF & EXCEL";
            //                    }
            //                    return item;
            //                })
            //                .ToList();

            return Lst_Auto_Rprts;
        }


        /// <summary>
        /// GP - 11/7/2023 - Gets all of Report_Names when data is 0 else error message.
        /// </summary>
        /// <param name="dataSet"></param>
        /// <returns></returns>
        public List<Report_Name> GetReport_Names(DataSet dataSet)
        {
            List<Report_Name> Lst_Report_Name = new();
            if (dataSet.Tables[1].Rows.Count > 0)
            {
                if (dataSet.Tables[1].Rows[0][0].ToString() == "0")
                {

                    Lst_Report_Name = (from r in dataSet.Tables[1].AsEnumerable()
                                       select new Report_Name
                                       {
                                           ReportID = helper_repository.CheckForDBNull(r["ReportID"]) ? Convert.ToInt32(r["ReportID"]) : 0,
                                           report_nme = helper_repository.CheckForDBNull(r["Report_Name"]) ? Convert.ToString(r["Report_Name"]) : "",
                                           ErrorDesc = "0|Success"
                                       }).ToList();
                }
                else
                {
                    Lst_Report_Name = new List<Report_Name> { new Report_Name { ErrorDesc = dataSet.Tables[1].Rows[0][0].ToString() + "|" + dataSet.Tables[1].Rows[0][1].ToString() } };
                }
            }
            else
            {
                Lst_Report_Name = new List<Report_Name> { new Report_Name { ErrorDesc = "-1 | No data found" } };
            }

            return Lst_Report_Name;

        }

        /// <summary>
        /// KRTK - 11/08/2023 - Gets bar status report
        /// </summary>
        /// <param name="rp">BarStatusRprtFlt</param>
        /// <returns>
        /// [List<BarStatusRprt>] - List of records containing Bar status info
        /// </returns>
        public List<BarStatusRprt> GtBarStatusRprt(BarStatusRprtFlt rp)
        {
            List<BarStatusRprt> LstRprt = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            try
            {
                dictionputassvar.Add("lt_Rooms", (int)DataTypeId.LongText);

                strbuild.Append("1" + helper_repository.colsep + rp.RoomIds);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.GetBarStatusReport", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        LstRprt = getBarStatusRprtDt(dst1);
                    }
                    else
                    {
                        LstRprt = new List<BarStatusRprt> { new BarStatusRprt { ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() } };
                    }
                }
                else
                {
                    LstRprt = new List<BarStatusRprt> { new BarStatusRprt { ErrorDesc = "-1|No data found" } };
                }
            }
            catch (Exception execp)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(execp, "Internal Server Error - BarStatusRprt", this.GetType().Name);
                LstRprt = new List<BarStatusRprt> { new BarStatusRprt { ErrorDesc = "-1 | Internal Server Error - BarStatusRprt" } };
            }

            return LstRprt;
        }

        // Kokila - 12/23/2025 - Added dictionary to group sensor rows by BarId.
        // This reduces processing from Bar × Sensor scans to a single sensor grouping pass.
        private List<BarStatusRprt> getBarStatusRprtDt(DataSet dst1)
        {
            List<BarStatusRprt> LstRprt = new();
            DataTable dt = dst1.Tables[0].AsEnumerable().CopyToDataTable();
            var sensorLookup = BuildSensorLookup(dst1.Tables[1]);
            LstRprt = (from r in dt.AsEnumerable()

                       let barId = r.Table.Columns.Contains("Barid") && r["Barid"] != DBNull.Value? Convert.ToInt32(r["Barid"]): 0
                       select new BarStatusRprt
                       {
                           RoomId = helper_repository.CheckForDBNull(r["RoomID"]) ? Convert.ToInt32(r["RoomID"]) : 0,
                           RoomNumber = helper_repository.CheckForDBNull(r["Room_Number"]) ? Convert.ToString(r["Room_Number"]) : "",
                           Barid = helper_repository.CheckForDBNull(r["Barid"]) ? Convert.ToInt32(r["Barid"]) : 0,
                           Bar_BarId = helper_repository.CheckForDBNull(r["Bar_barId"]) ? Convert.ToString(r["Bar_barId"]) : "",
                           BarModel_Name = helper_repository.CheckForDBNull(r["BarModel_Name"]) ? Convert.ToString(r["BarModel_Name"]) : "",
                           CurrentMenu = helper_repository.CheckForDBNull(r["BarMenu_Name"]) ? Convert.ToString(r["BarMenu_Name"]) : "",
                           NewMenuName = helper_repository.CheckForDBNull(r["DesiredMenu"]) ? Convert.ToString(r["DesiredMenu"]) : "",
                           BarResetState = helper_repository.CheckForDBNull(r["Bar_resetState"]) ? ((ResetProcessingState)Convert.ToByte(r["Bar_resetState"])).ToString() : null,
                           BarStageState = helper_repository.CheckForDBNull(r["Bar_stageState"]) ? ((Stage)Convert.ToByte(r["Bar_stageState"])).ToString() : Stage.DEFAULT.ToString(),
                           BarLockSts = helper_repository.CheckForDBNull(r["Bar_myLockStatus"]) ? ((BarLockSts)Convert.ToByte(r["Bar_myLockStatus"])).ToString() : BarLockSts.NONE.ToString(),
                           BarProblems = getBarProblems(helper_repository.CheckForDBNull(r["Reasons"]) ? Convert.ToString(r["Reasons"]) : ""),
                           //Bar_lastRefilled = helper_repository.CheckForDBNull(r["Bar_lastRefilled"]) ? Convert.ToDateTime(r["Bar_lastRefilled"]) : helper_repository.datetimedefault(),
                           //SensorsRprt = getSensorRprtDt(dst1.Tables[1], helper_repository.CheckForDBNull(r["Barid"]) ? Convert.ToInt32(r["Barid"]) : 0),
                           SensorsRprt = barId != 0 && sensorLookup.TryGetValue(barId, out var rows)? getSensorReportDt(rows): new List<BarSensorStatusRprt>(),
                           ErrorDesc = "0|Success"
                       }).ToList();
            return LstRprt;
        }

        private List<string> getBarProblems(string problems)
        {
            if (problems == "")
                return new List<string>();
            string[] reasons = problems.Split(',');
            List<string> LstProbs = new();
            foreach (string reason in reasons)
            {
                LstProbs.Add(((Problem)int.Parse(reason)).ToString());
            }
            return LstProbs;
        }


        /// <summary>
        /// KRTK - 12/29/2023 - MS-30 - Added NdeFlg
        /// </summary>
        private List<BarSensorStatusRprt> getSensorRprtDt(DataTable dt1, int Barid)
        {
            DateTime dtm = DateTime.MinValue.AddYears(999);
            List<BarSensorStatusRprt> LstRprt = new();
            if (Barid == 0)
                return LstRprt;
            LstRprt = (from r in dt1.AsEnumerable()
                       where r.Field<int>("Barid") == Barid
                       select new BarSensorStatusRprt
                       {
                           Barid = helper_repository.CheckForDBNull(r["Barid"]) ? Convert.ToInt32(r["Barid"]) : 0,
                           Shelf = helper_repository.CheckForDBNull(r["BarLoc_ShelfName"]) ? Convert.ToString(r["BarLoc_ShelfName"]) : "",
                           X_Pos = helper_repository.CheckForDBNull(r["BarLoc_PositionX"]) ? Convert.ToInt32(r["BarLoc_PositionX"]) : -1,
                           Y_Pos = helper_repository.CheckForDBNull(r["BarLoc_PositionY"]) ? Convert.ToInt32(r["BarLoc_PositionY"]) : -1,
                           PrdId = helper_repository.CheckForDBNull(r["PrdId"]) ? Convert.ToInt32(r["PrdId"]) : 0,
                           Prd_Name = helper_repository.CheckForDBNull(r["Prd_Name"]) ? Convert.ToString(r["Prd_Name"]) : "",
                           SensorState = helper_repository.CheckForDBNull(r["RmBrInvLoc_SensorState"]) ? Convert.ToString(r["RmBrInvLoc_SensorState"]) : LocationState.UNDEFINED.ToString(),
                           ExpirationDate = helper_repository.CheckForDBNull(r["RmBrInvLoc_ExptnDt"]) ? Convert.ToDateTime(r["RmBrInvLoc_ExptnDt"]) : helper_repository.datetimedefault(),
                           NdeFlg = ((helper_repository.CheckForDBNull(r["RmBrInvLoc_ExptnDt"]) ? Convert.ToDateTime(r["RmBrInvLoc_ExptnDt"]) : helper_repository.datetimedefault()) == dtm || (helper_repository.CheckForDBNull(r["RmBrInvLoc_ExptnDt"]) ? Convert.ToDateTime(r["RmBrInvLoc_ExptnDt"]) : helper_repository.datetimedefault()) == helper_repository.datetimedefault() || (helper_repository.CheckForDBNull(r["RmBrInvLoc_SensorState"]) ? Convert.ToString(r["RmBrInvLoc_SensorState"]) : LocationState.UNDEFINED.ToString()) == "EXTENDED") ? true : false,
                           Bar_lastRefilled = helper_repository.CheckForDBNull(r["Bar_lastRefilled"]) ? Convert.ToDateTime(r["Bar_lastRefilled"]) : helper_repository.datetimedefault(),
                           ErrorDesc = "0|Success"
                       }).ToList();
            return LstRprt;
        }

        // Kokila - 12/23/2025 - BarId-based lookup of sensor rows to avoid repeated table scans.
        private Dictionary<int, List<DataRow>> BuildSensorLookup(DataTable sensorTable)
        {
            return sensorTable.AsEnumerable()
                              .Where(r => r["Barid"] != DBNull.Value)
                              .GroupBy(r => r.Field<int>("Barid"))
                              .ToDictionary(g => g.Key, g => g.ToList());
        }

        // Kokila - 12/23/2025 -Converts a pre-filtered list of sensor DataRows into BarSensorStatusRprt objects for a single bar.
        private List<BarSensorStatusRprt> getSensorReportDt(List<DataRow> rows)
        {
            DateTime dtm = DateTime.MinValue.AddYears(999);
            List<BarSensorStatusRprt> LstRprt = new();

            foreach (var r in rows)
            {

                LstRprt.Add(new BarSensorStatusRprt
                {
                    Barid = helper_repository.CheckForDBNull(r["Barid"]) ? Convert.ToInt32(r["Barid"]) : 0,
                    Shelf = helper_repository.CheckForDBNull(r["BarLoc_ShelfName"]) ? Convert.ToString(r["BarLoc_ShelfName"]) : "",
                    X_Pos = helper_repository.CheckForDBNull(r["BarLoc_PositionX"]) ? Convert.ToInt32(r["BarLoc_PositionX"]) : -1,
                    Y_Pos = helper_repository.CheckForDBNull(r["BarLoc_PositionY"]) ? Convert.ToInt32(r["BarLoc_PositionY"]) : -1,
                    PrdId = helper_repository.CheckForDBNull(r["PrdId"]) ? Convert.ToInt32(r["PrdId"]) : 0,
                    Prd_Name = helper_repository.CheckForDBNull(r["Prd_Name"]) ? Convert.ToString(r["Prd_Name"]) : "",
                    SensorState = helper_repository.CheckForDBNull(r["RmBrInvLoc_SensorState"]) ? Convert.ToString(r["RmBrInvLoc_SensorState"]) : LocationState.UNDEFINED.ToString(),
                    ExpirationDate = helper_repository.CheckForDBNull(r["RmBrInvLoc_ExptnDt"]) ? Convert.ToDateTime(r["RmBrInvLoc_ExptnDt"]) : helper_repository.datetimedefault(),
                    NdeFlg = ((helper_repository.CheckForDBNull(r["RmBrInvLoc_ExptnDt"]) ? Convert.ToDateTime(r["RmBrInvLoc_ExptnDt"]) : helper_repository.datetimedefault()) == dtm || (helper_repository.CheckForDBNull(r["RmBrInvLoc_ExptnDt"]) ? Convert.ToDateTime(r["RmBrInvLoc_ExptnDt"]) : helper_repository.datetimedefault()) == helper_repository.datetimedefault() || (helper_repository.CheckForDBNull(r["RmBrInvLoc_SensorState"]) ? Convert.ToString(r["RmBrInvLoc_SensorState"]) : LocationState.UNDEFINED.ToString()) == "EXTENDED") ? true : false,
                    Bar_lastRefilled = helper_repository.CheckForDBNull(r["Bar_lastRefilled"]) ? Convert.ToDateTime(r["Bar_lastRefilled"]) : helper_repository.datetimedefault(),
                    ErrorDesc = "0|Success"
                });
            }

            return LstRprt;
        }


        /// <summary>
        /// SMR - 24/08/2023 - Get Sales By Product report data
        /// KRTK - 11/09/2023 - Added filters
        /// </summary>
        /// <returns></returns>
        public List<SalesByPrdRprt> GtSalesByProductRprt(SalesByPrdRprtFlt flt)
        {
            List<SalesByPrdRprt> LstRprt = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            try
            {
                dictionputassvar.Add("lt_Rooms", (int)DataTypeId.LongText);
                dictionputassvar.Add("dt_StartDate", (int)DataTypeId.DateTime);
                dictionputassvar.Add("dt_EndDate", (int)DataTypeId.DateTime);
                dictionputassvar.Add("var_Products", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_SalesCategoryIDs", (int)DataTypeId.VarChar);

                strbuild.Append("1" + helper_repository.colsep + flt.RoomIds + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + flt.StartDate + helper_repository.colsep);
                strbuild.Append("3" + helper_repository.colsep + flt.EndDate + helper_repository.colsep);
                strbuild.Append("4" + helper_repository.colsep + flt.SBPF_ProductIDs + helper_repository.colsep);
                strbuild.Append("5" + helper_repository.colsep + flt.SBPF_SalesCategoryIDs);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());
                dst1 = db1.DBTransact("S5NTP.GetSalesByPrdReport", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        LstRprt = getSalesByProductRprtDt(dst1);
                    }
                    else
                    {
                        LstRprt = new List<SalesByPrdRprt> { new SalesByPrdRprt { ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() } };
                    }
                }
                else
                {
                    LstRprt = new List<SalesByPrdRprt> { new SalesByPrdRprt { ErrorDesc = "-1|No data found" } };
                }
            }
            catch (Exception execp)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(execp, "Internal Server Error - GtSalesByProductRprt", this.GetType().Name);
                LstRprt = new List<SalesByPrdRprt> { new SalesByPrdRprt { ErrorDesc = "-1 | Internal Server Error - GtSalesByProductRprt" } };
            }

            return LstRprt;
        }

        /// <summary>
        /// SMR - 24/08/2023 - Build Sales By Product Report List from DataTable fetched from DB
        /// SMR - 12/05/2023 - changed Formula for Gross margin % under total row => Sum of all Gross margin % / total record count
        /// </summary>
        /// <param name="dst1"></param>
        /// <returns></returns>
        private List<SalesByPrdRprt> getSalesByProductRprtDt(DataSet dst1)
        {
            List<SalesByPrdRprt> lstSlsRpt = new();
            try
            {
                for (int row = 0; row < dst1.Tables[0].Rows.Count; row++)
                {
                    SalesByPrdRprt rptObj = new();
                    rptObj.Prd_Name = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[row]["PrdName"]) ? Convert.ToString(dst1.Tables[0].Rows[row]["PrdName"]) : "";
                    //Quantity  Sold = Numebr of unit sold for each product
                    rptObj.SBP_QtySold = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[row]["QtySld"]) ? Convert.ToInt32(dst1.Tables[0].Rows[row]["QtySld"]) : 0;
                    //Revenue = Selling Price * Quantity Sold 
                    rptObj.SBP_Revenue = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[row]["Revenue"]) ? Convert.ToDecimal(dst1.Tables[0].Rows[row]["Revenue"]) : (decimal)0;
                    //Service Charge = Servie Charge of each product * Quantity Sold of that product 
                    rptObj.SBP_SrvcChrg = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[row]["SrvChrg"]) ? Convert.ToDecimal(dst1.Tables[0].Rows[row]["SrvChrg"]) : (decimal)0;
                    //Gross Product Sales = Revenue + Service Charge
                    rptObj.SBP_GrsPrdSls = rptObj.SBP_Revenue + rptObj.SBP_SrvcChrg;
                    //Total Unit Cost = Unit Cost * Quantity Sold
                    rptObj.SBP_TtlUntCst = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[row]["TtlUnitCst"]) ? Convert.ToDecimal(dst1.Tables[0].Rows[row]["TtlUnitCst"]) : (decimal)0;
                    //Gross Profit  = Gross Product Sales - Total Unit Cost
                    rptObj.SBP_GrsPrft = rptObj.SBP_GrsPrdSls - rptObj.SBP_TtlUntCst;
                    //Gross Margin % = (Gross Profit / Gross Product Sales) * 100
                    if (rptObj.SBP_GrsPrdSls > 0)
                        rptObj.SBP_GrsMrginPrcntg = (rptObj.SBP_GrsPrft / rptObj.SBP_GrsPrdSls) * 100;

                    rptObj.ErrorDesc = "0|Success";

                    lstSlsRpt.Add(rptObj);
                }

                if (lstSlsRpt.Count > 0)
                {
                    SalesByPrdRprt totObj = new();

                    totObj.Prd_Name = "Total";
                    totObj.SBP_QtySold = lstSlsRpt.Sum(s => s.SBP_QtySold);
                    totObj.SBP_Revenue = lstSlsRpt.Sum(s => s.SBP_Revenue);
                    totObj.SBP_SrvcChrg = lstSlsRpt.Sum(s => s.SBP_SrvcChrg);
                    totObj.SBP_GrsPrdSls = lstSlsRpt.Sum(s => s.SBP_GrsPrdSls);
                    totObj.SBP_TtlUntCst = lstSlsRpt.Sum(s => s.SBP_TtlUntCst);
                    totObj.SBP_GrsPrft = lstSlsRpt.Sum(s => s.SBP_GrsPrft);
                    //SMR - Formula => Sum of all Gross margin % / total record count
                    totObj.SBP_GrsMrginPrcntg = lstSlsRpt.Sum(s => s.SBP_GrsMrginPrcntg) / lstSlsRpt.Count;
                    totObj.SBP_PrcntgSlsTtl = lstSlsRpt.Sum(s => s.SBP_PrcntgSlsTtl);

                    foreach (SalesByPrdRprt rpt in lstSlsRpt)
                    {
                        if (totObj.SBP_Revenue > 0)
                        {
                            //% of Sales Total = (Revenue of each product / Total Revenue ) * 100
                            rpt.SBP_PrcntgSlsTtl = (rpt.SBP_Revenue / totObj.SBP_Revenue) * 100;
                            totObj.SBP_PrcntgSlsTtl += rpt.SBP_PrcntgSlsTtl;
                        }
                    }

                    lstSlsRpt.Add(totObj);
                }
            }
            catch (Exception execp)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(execp, "Internal Server Error - getSalesByProductRprtDt", this.GetType().Name);
                lstSlsRpt = new List<SalesByPrdRprt> { new SalesByPrdRprt { ErrorDesc = "-1 | Internal Server Error - getSalesByProductRprtDt" } };
            }
            return lstSlsRpt;
        }

        /// <summary>
        /// SMR - 24/08/2023 - Get Events report data
        /// KRTK - 12/09/2023 - Added filters
        /// </summary>
        /// <returns></returns>
        public List<EventsReport> GtEventsRprt(EventsRprtFlt flt)
        {
            List<EventsReport> LstRprt = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            try
            {
                dictionputassvar.Add("lt_Rooms", (int)DataTypeId.LongText);
                dictionputassvar.Add("dt_StartDate", (int)DataTypeId.DateTime);
                dictionputassvar.Add("dt_EndDate", (int)DataTypeId.DateTime);
                dictionputassvar.Add("var_Events", (int)DataTypeId.VarChar);
                dictionputassvar.Add("lt_Users", (int)DataTypeId.LongText);

                strbuild.Append("1" + helper_repository.colsep + flt.RoomIds + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + flt.StartDate + helper_repository.colsep);
                strbuild.Append("3" + helper_repository.colsep + flt.EndDate + helper_repository.colsep);
                strbuild.Append("4" + helper_repository.colsep + flt.EF_Events + helper_repository.colsep);
                strbuild.Append("5" + helper_repository.colsep + flt.EF_UserNames);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());
                dst1 = db1.DBTransact("S5NTP.GetEventsReport", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        LstRprt = getEventsRprtDt(dst1);
                    }
                    else
                    {
                        LstRprt = new List<EventsReport> { new EventsReport { ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() } };
                    }
                }
                else
                {
                    LstRprt = new List<EventsReport> { new EventsReport { ErrorDesc = "-1|No data found" } };
                }
            }
            catch (Exception execp)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(execp, "Internal Server Error - GtSalesByProductRprt", this.GetType().Name);
                LstRprt = new List<EventsReport> { new EventsReport { ErrorDesc = "-1 | Internal Server Error - GtSalesByProductRprt" } };
            }

            return LstRprt;
        }

        /// <summary>
        /// SMR - 25/08/2023 - fetch list of event report from DB datatable
        /// KRTK - 01/06/2024 - If user name comes as null it should be shown as "UNKNOWN"
        /// KRTK - 05/26/2025 - If user name comes as null or blank showing as "Tech Support" - bug related to confirm refill and other events - needs to be fixed in future
        /// KRTK - 11/11/2025 - MS-1243 - Skipping void events
        /// </summary>
        /// <param name="dst1"></param>
        /// <returns></returns>
        private List<EventsReport> getEventsRprtDt(DataSet dst1)
        {
            List<EventsReport> eventsReports = new List<EventsReport>();
            try
            {
                for (int row = 0; row < dst1.Tables[0].Rows.Count; row++)
                {
                    EventsReport rptObj = new();
                    rptObj.Evnt_Type = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[row]["EventType"]) ? Convert.ToString(dst1.Tables[0].Rows[row]["EventType"]) : "";
                    // KRTK - 11/11/2025 - MS-1143 - Skipping void events as per requirement
                    // KRTK - 12/05/2025 - Skipping only void check messages
                    if (rptObj.Evnt_Type.ToLower().StartsWith("void check"))
                        continue;
                    rptObj.ErrorDesc = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[row]["user"]) ? Convert.ToString(dst1.Tables[0].Rows[row]["user"]) : "Tech Support";
                    rptObj.Evnt_UserName = rptObj.ErrorDesc == "" ? "Tech Support" : rptObj.ErrorDesc;
                    rptObj.Evnt_RoomNumber = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[row]["RoomNumber"]) ? Convert.ToString(dst1.Tables[0].Rows[row]["RoomNumber"]) : "";
                    rptObj.Evnt_Desc = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[row]["Description"]) ? Convert.ToString(dst1.Tables[0].Rows[row]["Description"]) : "";
                    rptObj.Evnt_CrtDtTime = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[row]["CreationDate"]) ? Convert.ToDateTime(dst1.Tables[0].Rows[row]["CreationDate"]) : helper_repository.datetimedefault();
                    rptObj.Evnt_RptTime = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[row]["ReportTime"]) ? Convert.ToDateTime(dst1.Tables[0].Rows[row]["ReportTime"]) : helper_repository.datetimedefault();

                    rptObj.ErrorDesc = "0|Success";

                    eventsReports.Add(rptObj);
                }
            }
            catch (Exception execp)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(execp, "Internal Server Error - getEventsRprtDt", this.GetType().Name);
                eventsReports = new List<EventsReport> { new EventsReport { ErrorDesc = "-1 | Internal Server Error - getEventsRprtDt" } };
            }
            return eventsReports;
        }


        /// <summary>
        /// SMR - 28/08/2023 - get Guest Sales Report
        /// KRTK - 12/09/2023 - Added filters
        /// </summary>
        /// <returns></returns>
        public GuestSalesReport GtGuestSalesRprt(BarStatusRprtFlt flt)
        {
            GuestSalesReport RprtObj = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            try
            {
                dictionputassvar.Add("lt_Rooms", (int)DataTypeId.LongText);

                strbuild.Append("1" + helper_repository.colsep + flt.RoomIds);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());
                dst1 = db1.DBTransact("S5NTP.GetGuestSalesReport", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        RprtObj = getGuestSalesRprtDt(dst1);
                    }
                    else
                    {
                        RprtObj = new GuestSalesReport { ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() };
                    }
                }
                else
                {
                    RprtObj = new GuestSalesReport { ErrorDesc = "-1|No data found" };
                }
            }
            catch (Exception execp)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(execp, "Internal Server Error - GtGuestSalesRprt", this.GetType().Name);
                RprtObj = new GuestSalesReport { ErrorDesc = "-1 | Internal Server Error - GtGuestSalesRprt" };
            }

            return RprtObj;
        }

        /// <summary>
        /// SMR - get main guest sales report object with summary and rowlist object
        /// KRTK - 12/12/2023 - Modified LINQ query to get room list in sorted order
        /// </summary>
        /// <param name="dst1"></param>
        /// <returns></returns>
        private GuestSalesReport getGuestSalesRprtDt(DataSet dst1)
        {
            GuestSalesReport mainObj = new();
            List<GuestSalesSmry> LstRprt = new List<GuestSalesSmry>();
            try
            {
                DataTable dt1 = dst1.Tables[0].AsEnumerable()
                               .GroupBy(r => r.Field<string>("Room_Number"))
                               .OrderBy(g => g.Key)
                               .Select(g => g.FirstOrDefault())
                               .CopyToDataTable();

                LstRprt = (from r in dt1.AsEnumerable()
                           select new GuestSalesSmry
                           {
                               GSS_RoomNum = helper_repository.CheckForDBNull(r["Room_Number"]) ? Convert.ToString(r["Room_Number"]) : "",
                               GSS_CheckedIn = helper_repository.CheckForDBNull(r["RmPms_CheckIn"]) ? Convert.ToDateTime(r["RmPms_CheckIn"]) : helper_repository.datetimedefault(),
                               GSS_LstRflld = helper_repository.CheckForDBNull(r["Bar_lastRefilled"]) ? Convert.ToDateTime(r["Bar_lastRefilled"]) : helper_repository.datetimedefault(),


                               lstgustSalesTblObj = getGuestSalesTableRowDt(dst1.Tables[0], helper_repository.CheckForDBNull(r["Room_Number"]) ? Convert.ToString(r["Room_Number"]) : "")
                           }).ToList();

                if (LstRprt.Count > 0)
                {
                    mainObj.ErrorDesc = "0|Success";
                    mainObj.LstGstSlsObj = new List<GuestSalesSmry>();
                    mainObj.LstGstSlsObj = LstRprt;
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - getGuestSalesRprtDt", this.GetType().Name);
            }
            return mainObj;
        }



        /// <summary>
        /// SMR - 28/08/2023 - fetch List<GuestSalesReport> collection from DB set
        /// KRTK - 31/10/2023 - Added occlusion byte property
        /// KRTK - 11/02/2023 - Setting occlusion byte property to 0 for original object and setting it to 1 to occlusion object
        /// KRTK - 12/06/2023 - Previous change was also altering original object when occlusion object modified, hence added code to copy original object instead of referring to it
        ///                     Also made price and service charge values as negative values for occlusion objects
        /// KRTK - 12/12/2023 - Modified orderby clause for generated list
        /// </summary>
        /// <param name="dst1"></param>
        /// <returns></returns>
        private List<GuestSalesTableRow> getGuestSalesTableRowDt(DataTable datatbl, string roomNum)
        {
            List<GuestSalesTableRow> eventsReports = new List<GuestSalesTableRow>();
            try
            {
                if (roomNum != "")
                {
                    DataTable dt = datatbl.AsEnumerable().Where(w => w.Field<string>("Room_Number") == roomNum).CopyToDataTable();

                    for (int row = 0; row < dt.Rows.Count; row++)
                    {
                        GuestSalesTableRow rptObj = new();
                        rptObj.GSR_SalesNum = helper_repository.CheckForDBNull(dt.Rows[row]["Sale_McsCheck"]) ? Convert.ToInt32(dt.Rows[row]["Sale_McsCheck"]) : 0;

                        rptObj.GSR_SaleTime = helper_repository.CheckForDBNull(dt.Rows[row]["Sale_SaleTimeStamp"]) ? Convert.ToDateTime(dt.Rows[row]["Sale_SaleTimeStamp"]) : helper_repository.datetimedefault();

                        rptObj.GSR_PrdName = helper_repository.CheckForDBNull(dt.Rows[row]["Prd_Name"]) ? Convert.ToString(dt.Rows[row]["Prd_Name"]) : "";

                        rptObj.GSR_Price = helper_repository.CheckForDBNull(dt.Rows[row]["Sale_CstmrSlsPrc"]) ? Convert.ToDecimal(dt.Rows[row]["Sale_CstmrSlsPrc"]) : (decimal)0;

                        rptObj.GSR_SrvChrg = helper_repository.CheckForDBNull(dt.Rows[row]["Sale_SrvcChrgTax"]) ? Convert.ToDecimal(dt.Rows[row]["Sale_SrvcChrgTax"]) : (decimal)0;

                        rptObj.GSR_SlsStatus = helper_repository.CheckForDBNull(dt.Rows[row]["Sale_SaleType"]) ? Convert.ToString(dt.Rows[row]["Sale_SaleType"]) : "";

                        rptObj.GSR_Source = helper_repository.CheckForDBNull(dt.Rows[row]["Sale_User"]) ? Convert.ToString(dt.Rows[row]["Sale_User"]) : "";

                        rptObj.GSR_GstName = helper_repository.CheckForDBNull(dt.Rows[row]["RmPms_GuestNm"]) ? Convert.ToString(dt.Rows[row]["RmPms_GuestNm"]) : "";

                        rptObj.GSR_AccNum = helper_repository.CheckForDBNull(dt.Rows[row]["Sale_RmAccNum"]) ? Convert.ToString(dt.Rows[row]["Sale_RmAccNum"]) : "";

                        rptObj.GSR_ExpctDepture = helper_repository.CheckForDBNull(dt.Rows[row]["RmPms_CheckOut"]) ? Convert.ToDateTime(dt.Rows[row]["RmPms_CheckOut"]) : helper_repository.datetimedefault();

                        rptObj.GSR_OccByte = (byte)0;

                        eventsReports.Add(rptObj);

                        if (helper_repository.CheckForDBNull(dt.Rows[row]["Sale_OcclusionByte"]))
                        {
                            if (Convert.ToInt32(dt.Rows[row]["Sale_OcclusionByte"]) > 0)
                            {
                                string json = Newtonsoft.Json.JsonConvert.SerializeObject(rptObj);
                                GuestSalesTableRow occlusion = Newtonsoft.Json.JsonConvert.DeserializeObject<GuestSalesTableRow>(json);
                                // KRTK - 12/06/2023 - commented as below line was referring to the object so whatever changes we make in this block were reflection in original object also
                                //occlusion = rptObj;

                                occlusion.GSR_OccByte = 1;
                                occlusion.GSR_SaleTime = helper_repository.CheckForDBNull(dt.Rows[row]["Sale_VoidDt"]) ? Convert.ToDateTime(dt.Rows[row]["Sale_VoidDt"]) : helper_repository.datetimedefault();
                                occlusion.GSR_Price *= -1;
                                occlusion.GSR_SrvChrg *= -1;

                                eventsReports.Add(occlusion);
                            }
                        }
                    }
                    eventsReports = eventsReports.OrderBy(o => o.GSR_SalesNum).ThenBy(o => o.GSR_SaleTime).ToList();

                    //Total Object for each room
                    GuestSalesTableRow totalObj = new GuestSalesTableRow();
                    totalObj.GSR_PrdName = "Total";
                    totalObj.GSR_Price = eventsReports.Sum(s => s.GSR_Price);
                    totalObj.GSR_SrvChrg = eventsReports.Sum(s => s.GSR_SrvChrg);
                    eventsReports.Add(totalObj);
                }

            }
            catch (Exception execp)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(execp, "Internal Server Error - getGuestSalesTableRowDt", this.GetType().Name);
            }
            return eventsReports;
        }

        /// <summary>
        /// SMR - 28/08/2023 - get Product By Menu Report
        /// KRTK - 12/09/2023 - Added filters
        /// </summary>
        /// <returns></returns>
        public List<ProdByMenuReport> GtPrdMenuRprt(ProdByMenuReportFlt flt)
        {
            List<ProdByMenuReport> LstRprt = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            try
            {
                dictionputassvar.Add("var_BarMenuIDs", (int)DataTypeId.VarChar);

                strbuild.Append("1" + helper_repository.colsep + flt.PBMF_BarMenuIDs);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.GetProductByMenuReport", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        LstRprt = getPrdMenuRprtDt(dst1);
                    }
                    else
                    {
                        LstRprt = new List<ProdByMenuReport> { new ProdByMenuReport { ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() } };
                    }
                }
                else
                {
                    LstRprt = new List<ProdByMenuReport> { new ProdByMenuReport { ErrorDesc = "-1|No data found" } };
                }
            }
            catch (Exception execp)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(execp, "Internal Server Error - GtPrdMenuRprt", this.GetType().Name);
                LstRprt = new List<ProdByMenuReport> { new ProdByMenuReport { ErrorDesc = "-1 | Internal Server Error - GtPrdMenuRprt" } };
            }

            return LstRprt;
        }

        /// <summary>
        /// SMR - 28/08/2023 - fetch List<ProdByMenuReport> collection from DB set
        /// </summary>
        /// <param name="dst1"></param>
        /// <returns></returns>
        private List<ProdByMenuReport> getPrdMenuRprtDt(DataSet dst1)
        {
            List<ProdByMenuReport> eventsReports = new List<ProdByMenuReport>();
            try
            {
                for (int row = 0; row < dst1.Tables[0].Rows.Count; row++)
                {
                    ProdByMenuReport rptObj = new();
                    rptObj.PBM_MenuNm = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[row]["BarMenu_Name"]) ? Convert.ToString(dst1.Tables[0].Rows[row]["BarMenu_Name"]) : "";

                    rptObj.PBM_PrdNm = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[row]["Prd_Name"]) ? Convert.ToString(dst1.Tables[0].Rows[row]["Prd_Name"]) : "";

                    rptObj.PBM_ProductId = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[row]["Prd_ProductId"]) ? Convert.ToInt32(dst1.Tables[0].Rows[row]["Prd_ProductId"]) : 0;

                    rptObj.PBM_ProdSize = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[row]["Prd_Size"]) ? Convert.ToString(dst1.Tables[0].Rows[row]["Prd_Size"]) : "";

                    rptObj.PBM_SellPrc = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[row]["Prd_CstmrSlsPrc"]) ? Convert.ToDecimal(dst1.Tables[0].Rows[row]["Prd_CstmrSlsPrc"]) : (decimal)0;

                    rptObj.PBM_UnitCst = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[row]["Prd_HtlCst"]) ? Convert.ToDecimal(dst1.Tables[0].Rows[row]["Prd_HtlCst"]) : (decimal)0;

                    rptObj.PBM_BarParLvl = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[row]["BrMnuDtls_ParLvl"]) ? Convert.ToInt32(dst1.Tables[0].Rows[row]["BrMnuDtls_ParLvl"]) : 0;

                    rptObj.ErrorDesc = "0|Success";

                    eventsReports.Add(rptObj);
                }
            }
            catch (Exception execp)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(execp, "Internal Server Error - getPrdMenuRprtDt", this.GetType().Name);
                eventsReports = new List<ProdByMenuReport> { new ProdByMenuReport { ErrorDesc = "-1 | Internal Server Error - getPrdMenuRprtDt" } };
            }
            return eventsReports;
        }

        /// <summary>
        /// SMR - 28/08/2023 - get Attendant Activity Report
        /// KRTK - 12/09/2023 - Added filters
        /// </summary>
        /// <returns></returns>
        public List<AttendantActReport> GtAttdntActRprt(AttendantActReportFlt flt)
        {
            List<AttendantActReport> LstRprt = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            try
            {
                dictionputassvar.Add("dt_StartDate", (int)DataTypeId.DateTime);
                dictionputassvar.Add("dt_EndDate", (int)DataTypeId.DateTime);
                dictionputassvar.Add("lt_Rooms", (int)DataTypeId.LongText);
                dictionputassvar.Add("lt_Users", (int)DataTypeId.LongText);
                dictionputassvar.Add("var_RoomReasons", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_RoomStatus", (int)DataTypeId.VarChar);

                strbuild.Append("1" + helper_repository.colsep + flt.StartDate + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + flt.EndDate + helper_repository.colsep);
                strbuild.Append("3" + helper_repository.colsep + flt.RoomIds + helper_repository.colsep);
                strbuild.Append("4" + helper_repository.colsep + flt.UserIDs + helper_repository.colsep);
                strbuild.Append("5" + helper_repository.colsep + flt.AARF_RoomReasons + helper_repository.colsep);
                strbuild.Append("6" + helper_repository.colsep + flt.RoomSts );
                

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.GetAttendantActReport", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        LstRprt = getAttdntActRprtDt(dst1);
                     
                    }
                    else
                    {
                        LstRprt = new List<AttendantActReport> { new AttendantActReport { ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() } };
                    }
                }
                else
                {
                    LstRprt = new List<AttendantActReport> { new AttendantActReport { ErrorDesc = "-1|No data found" } };
                }
            }
            catch (Exception execp)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(execp, "Internal Server Error - GtAttdntActRprt", this.GetType().Name);
                LstRprt = new List<AttendantActReport> { new AttendantActReport { ErrorDesc = "-1 | Internal Server Error - GtAttdntActRprt" } };
            }

            return LstRprt;
        }

        /// <summary>
        /// SMR - 28/08/2023 - fetch List<AttendantActReport> collection from DB set
        /// CHAI - 15/04/2026 - Added AttdntREnt_RefillId column 
        /// </summary>
        /// <param name="dst1"></param>
        /// <returns></returns>
        private List<AttendantActReport> getAttdntActRprtDt(DataSet dst1)
        {
            List<AttendantActReport> eventsReports = new List<AttendantActReport>();
            try
            {
                for (int row = 0; row < dst1.Tables[0].Rows.Count; row++)
                {
                    AttendantActReport rptObj = new();
                    rptObj.AAR_UserName = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[row]["RefillerName"]) ? Convert.ToString(dst1.Tables[0].Rows[row]["RefillerName"]) : "";

                    rptObj.AAR_RmNum = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[row]["Room_Number"]) ? Convert.ToString(dst1.Tables[0].Rows[row]["Room_Number"]) : "";

                    rptObj.AAR_BarId = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[row]["Bar_barId"]) ? Convert.ToString(dst1.Tables[0].Rows[row]["Bar_barId"]) : "";

                    rptObj.AAR_RflSts = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[row]["AttdntREnt_RoomSts"]) ? Convert.ToString(dst1.Tables[0].Rows[row]["AttdntREnt_RoomSts"]) : "";

                    rptObj.AAR_RflReason = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[row]["AttdntREnt_Reason"]) ? ((Convert.ToInt32(dst1.Tables[0].Rows[row]["AttdntREnt_Reason"]) > 0)
                            ?
                             Enum.GetName(typeof(Reason), (Convert.ToInt32(dst1.Tables[0].Rows[row]["AttdntREnt_Reason"])))
                           :
                             "")
                           :
                             "";

                    rptObj.AAR_RflDate = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[row]["AttdntREnt_EndTimeStamp"]) ? Convert.ToDateTime(dst1.Tables[0].Rows[row]["AttdntREnt_EndTimeStamp"]) : helper_repository.datetimedefault();

                    rptObj.AttdntREnt_RefillId = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[row]["AttdntREnt_RefillId"]) ? Convert.ToInt32(dst1.Tables[0].Rows[row]["AttdntREnt_RefillId"]) : 0;

                    rptObj.ErrorDesc = "0|Success";

                    eventsReports.Add(rptObj);
                }
            }
            catch (Exception execp)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(execp, "Internal Server Error - getAttdntActRprtDt", this.GetType().Name);
                eventsReports = new List<AttendantActReport> { new AttendantActReport { ErrorDesc = "-1 | Internal Server Error - getAttdntActRprtDt" } };
            }
            return eventsReports;
        }

        /// <summary>
        /// SMR - 28/08/2023 - get Refill Activity Report
        /// KRTK - 13/09/2023 - Added filters
        /// </summary>
        /// <returns></returns>
        public List<RefillActReport> GtRefillActRprt(RefillActReportFlt flt)
        {
            List<RefillActReport> LstRprt = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            try
            {

                dictionputassvar.Add("dt_StartDate", (int)DataTypeId.DateTime);
                dictionputassvar.Add("dt_EndDate", (int)DataTypeId.DateTime);

                strbuild.Append("1" + helper_repository.colsep + flt.StartDate + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + flt.EndDate);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());
                dst1 = db1.DBTransact("S5NTP.GetRefillActivittyReport", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        LstRprt = getRefillActRprtDt(dst1);
                    }
                    else
                    {
                        LstRprt = new List<RefillActReport> { new RefillActReport { ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() } };
                    }
                }
                else
                {
                    LstRprt = new List<RefillActReport> { new RefillActReport { ErrorDesc = "-1|No data found" } };
                }
            }
            catch (Exception execp)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(execp, "Internal Server Error - GtRefillActRprt", this.GetType().Name);
                LstRprt = new List<RefillActReport> { new RefillActReport { ErrorDesc = "-1 | Internal Server Error - GtRefillActRprt" } };
            }

            return LstRprt;
        }

        /// <summary>
        /// SMR - 28/08/2023 - fetch List<RefillActReport> collection from DB set
        /// </summary>
        /// <param name="dst1"></param>
        /// <returns></returns>
        private List<RefillActReport> getRefillActRprtDt(DataSet dst1)
        {
            List<RefillActReport> eventsReports = new List<RefillActReport>();
            try
            {
                for (int row = 0; row < dst1.Tables[0].Rows.Count; row++)
                {
                    RefillActReport rptObj = new();
                    rptObj.RAR_UserName = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[row]["RefillerName"]) ? Convert.ToString(dst1.Tables[0].Rows[row]["RefillerName"]) : "";

                    rptObj.RAR_StrtDt = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[row]["Refill_StartDt"]) ? Convert.ToDateTime(dst1.Tables[0].Rows[row]["Refill_StartDt"]) : helper_repository.datetimedefault();

                    rptObj.RAR_EndDt = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[row]["Refill_EndDt"]) ? Convert.ToDateTime(dst1.Tables[0].Rows[row]["Refill_EndDt"]) : helper_repository.datetimedefault();

                    rptObj.RAR_Prpared = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[row]["Prepared"]) ? Convert.ToInt32(dst1.Tables[0].Rows[row]["Prepared"]) : 0;
                    rptObj.RAR_Visited = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[row]["Visited"]) ? Convert.ToInt32(dst1.Tables[0].Rows[row]["Visited"]) : 0;
                    rptObj.RAR_Refilled = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[row]["Refilled"]) ? Convert.ToInt32(dst1.Tables[0].Rows[row]["Refilled"]) : 0;

                    //SMR - 11/02/2023 - this was picked from SP directly which are having flag of DND in roomrefilldata table 
                    // Now as per currect formula provided - changing to (DND: Visited  - Refilled)
                    //rptObj.RAR_Dnd = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[row]["DND"]) ? Convert.ToInt32(dst1.Tables[0].Rows[row]["DND"]) : 0;
                    rptObj.RAR_Dnd = rptObj.RAR_Visited - rptObj.RAR_Refilled;

                    //SMR - 11/02/2023 - this was picked from SP directly which are having flag of NOT_VISITED in roomrefilldata table 
                    // Now as per currect formula provided - changing to (Not refilled:  Prepared - Visited)
                    //rptObj.RAR_NtRflled = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[row]["NotRefilled"]) ? Convert.ToInt32(dst1.Tables[0].Rows[row]["NotRefilled"]) : 0;
                    rptObj.RAR_NtRflled = rptObj.RAR_Prpared - rptObj.RAR_Visited;

                    //SMR - 11/02/2023 - Refill Per day: Same as visited 
                    rptObj.RAR_RflPrDy = rptObj.RAR_Visited;

                    rptObj.RAR_RflEffcny = (rptObj.RAR_Prpared > 0) ? (Math.Round((((decimal)rptObj.RAR_Visited / (decimal)rptObj.RAR_Prpared) * 100), 2)) : (decimal)0;

                    //if(helper_repository.CheckForDBNull(dst1.Tables[0].Rows[row]["RefillTime"]))
                    //{
                    //    if (Convert.ToString(dst1.Tables[0].Rows[row]["RefillTime"]).Contains("-1"))
                    //        rptObj.RAR_RflTime = TimeOnly.MinValue;
                    //    else
                    //        rptObj.RAR_RflTime = (TimeOnly.Parse((dst1.Tables[0].Rows[row]["RefillTime"]).ToString()));
                    //}


                    //if refill is not completed  - time is calculating in -ve -- so check for -ve symbol and display as blank.
                    if (helper_repository.CheckForDBNull(dst1.Tables[0].Rows[row]["RefillTime"]))
                    {
                        if (dst1.Tables[0].Rows[row]["RefillTime"].ToString().Contains("-"))
                            rptObj.RAR_RflTime = "";
                        else
                            if(dst1.Tables[0].Rows[row]["RefillTime"].ToString().Contains("."))
                            {
                                string originalTimeString = dst1.Tables[0].Rows[row]["RefillTime"].ToString();

                                // Remove the decimal point from the original time string
                                string[] parts = originalTimeString.Split(':');

                                // Parse hours, minutes, and seconds
                                int.TryParse(parts[0], out int hours);
                                int.TryParse(parts[1], out int minutes);
                                int.TryParse(parts[2], out int seconds);

                                // Check if the hour part contains a decimal point
                                if (parts[0].Contains('.'))
                                {
                                    // Extract the integer and fractional parts of hours
                                    string[] hourParts = parts[0].Split('.');
                                    int wholeHours = int.Parse(hourParts[0]);
                                    int fractionalHours = int.Parse(hourParts[1]);

                                    // Convert the hour part to the desired value
                                    hours = wholeHours * 24 + fractionalHours;
                                }
                                // Format the new time string as "hh:mm:ss"
                                rptObj.RAR_RflTime = string.Format("{0:00}:{1:00}:{2:00}", hours, minutes, seconds);
                            }
                            else
                            {
                                    rptObj.RAR_RflTime = dst1.Tables[0].Rows[row]["RefillTime"].ToString();
                            }
                            //rptObj.RAR_RflTime = dst1.Tables[0].Rows[row]["RefillTime"].ToString();
                    }

                    //rptObj.RAR_SrvcChrg = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[row]["AttdntREnt_EndTimeStamp"]) ? Convert.ToDecimal(dst1.Tables[0].Rows[row]["AttdntREnt_EndTimeStamp"]) : (decimal)0;

                    rptObj.ErrorDesc = "0|Success";

                    eventsReports.Add(rptObj);
                }

                if (eventsReports.Count > 0)
                {
                    RefillActReport TotalObj = new();
                    TotalObj.RAR_UserName = "Total";
                    TotalObj.RAR_Prpared = eventsReports.Sum(s => s.RAR_Prpared);
                    TotalObj.RAR_Visited = eventsReports.Sum(s => s.RAR_Visited);
                    TotalObj.RAR_Refilled = eventsReports.Sum(s => s.RAR_Refilled);
                    TotalObj.RAR_Dnd = eventsReports.Sum(s => s.RAR_Dnd);
                    TotalObj.RAR_NtRflled = eventsReports.Sum(s => s.RAR_NtRflled);

                    eventsReports.Add(TotalObj);
                }
            }
            catch (Exception execp)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(execp, "Internal Server Error - getRefillActRprtDt", this.GetType().Name);
                eventsReports = new List<RefillActReport> { new RefillActReport { ErrorDesc = "-1 | Internal Server Error - getRefillActRprtDt" } };
            }
            return eventsReports;
        }

        /// <summary>
        /// SMR - 28/08/2023 - get Room Refill Details Report
        /// KRTK - 13/09/2023 - Added filters
        /// </summary>
        /// <returns></returns>
        public List<RmReflDtlsReport> GtRmRflDtlsRprt(RmReflDtlsReportFlt flt)
        {
            List<RmReflDtlsReport> LstRprt = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            try
            {
                dictionputassvar.Add("lt_Users", (int)DataTypeId.LongText);
                dictionputassvar.Add("var_StartDate", (int)DataTypeId.DateTime);
                dictionputassvar.Add("var_EndDate", (int)DataTypeId.DateTime);

                strbuild.Append("1" + helper_repository.colsep + flt.UserIDs + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + ((flt.StartDate is null || flt.StartDate == "") ? helper_repository.datetimedefault().ToString() : flt.StartDate) + helper_repository.colsep);
                strbuild.Append("3" + helper_repository.colsep + ((flt.EndDate is null || flt.StartDate == "") ? helper_repository.datetimedefault().ToString() : flt.EndDate));

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());
                dst1 = db1.DBTransact("S5NTP.GetRmRflDtlsReport", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        LstRprt = getRmRflDtlsDt(dst1);
                    }
                    else
                    {
                        LstRprt = new List<RmReflDtlsReport> { new RmReflDtlsReport { ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() } };
                    }
                }
                else
                {
                    LstRprt = new List<RmReflDtlsReport> { new RmReflDtlsReport { ErrorDesc = "-1|No data found" } };
                }
            }
            catch (Exception execp)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(execp, "Internal Server Error - GtRmRflDtlsRprt", this.GetType().Name);
                LstRprt = new List<RmReflDtlsReport> { new RmReflDtlsReport { ErrorDesc = "-1 | Internal Server Error - GtRmRflDtlsRprt" } };
            }

            return LstRprt;
        }

        /// <summary>
        /// SMR - 28/08/2023 - fetch List<RmReflDtlsReport> collection from DB set
        /// KRTK - 03/10/2023 - Modified code according to new design
        /// </summary>
        /// <param name="dst1"></param>
        /// <returns></returns>
        private List<RmReflDtlsReport> getRmRflDtlsDt(DataSet dst1)
        {
            List<RmReflDtlsReport> eventsReports = new List<RmReflDtlsReport>();

            try
            {


                DataTable dt = dst1.Tables[0].AsEnumerable().GroupBy(r => new { Room_Number = r.Field<string>("Room_Number"), Bar_barId = r.Field<string>("Bar_barId") }).Select(g => g.First()).CopyToDataTable();
                eventsReports = (from r in dt.AsEnumerable()
                                 select new RmReflDtlsReport
                                 {
                                     RRD_UserName = helper_repository.CheckForDBNull(r["RefillerName"]) ? Convert.ToString(r["RefillerName"]) : "",
                                     RRD_RmNum = helper_repository.CheckForDBNull(r["Room_Number"]) ? Convert.ToString(r["Room_Number"]) : "",
                                     RRD_BarId = helper_repository.CheckForDBNull(r["Bar_barId"]) ? Convert.ToString(r["Bar_barId"]) : "",
                                     RRD_BarMenuName = helper_repository.CheckForDBNull(r["BarMenu_Name"]) ? Convert.ToString(r["BarMenu_Name"]) : "",
                                     RRD_PrdInfo = getPrdInfo(dst1, r),
                                     ErrorDesc = "0|Success"
                                 }).ToList();
                //    for (int row = 0; row < dst1.Tables[0].Rows.Count; row++)
                //    {
                //        RmReflDtlsReport rptObj = new();
                //        rptObj.RRD_UserName = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[row]["RefillerName"]) ? Convert.ToString(dst1.Tables[0].Rows[row]["RefillerName"]) : "";

                //        rptObj.RRD_RmNum = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[row]["Room_Number"]) ? Convert.ToString(dst1.Tables[0].Rows[row]["Room_Number"]) : "";

                //        rptObj.RRD_BarId = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[row]["Bar_barId"]) ? Convert.ToString(dst1.Tables[0].Rows[row]["Bar_barId"]) : "";

                //        rptObj.RRD_PrdName = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[row]["Prd_Name"]) ? Convert.ToString(dst1.Tables[0].Rows[row]["Prd_Name"]) : "";

                //        rptObj.RRD_Qty = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[row]["AttdntRfl_Qty"]) ? Convert.ToInt32(dst1.Tables[0].Rows[row]["AttdntRfl_Qty"]) : 0;

                //        rptObj.ErrorDesc = "0|Success";

                //        eventsReports.Add(rptObj);
                //    }
            }
            catch (Exception execp)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(execp, "Internal Server Error - getRmRflDtlsDt", this.GetType().Name);
                eventsReports = new List<RmReflDtlsReport> { new RmReflDtlsReport { ErrorDesc = "-1 | Internal Server Error - getRmRflDtlsDt" } };
            }
            return eventsReports;
        }

        /// <summary>
        /// KRTK - 03/10/2023 - Extracts and returns product information from dataset
        /// </summary>
        /// <param name="dst1">DataSet</param>
        /// <param name="r">DataRow</param>
        /// <returns>List<PrdExpSmryReport></returns>
        private List<PrdExpSmryReport> getPrdInfo(DataSet dst1, DataRow r)
        {
            List<PrdExpSmryReport> rd = (from rw in dst1.Tables[0].AsEnumerable()
                                         where rw.Field<string>("Room_Number") == Convert.ToString(r["Room_Number"]) && rw.Field<string>("Bar_barId") == Convert.ToString(r["Bar_barId"])
                                         select new PrdExpSmryReport
                                         {
                                             PES_PrdName = helper_repository.CheckForDBNull(rw["Prd_Name"]) ? Convert.ToString(rw["Prd_Name"]) : "",
                                             PES_Qty = helper_repository.CheckForDBNull(rw["AttdntRfl_Qty"]) ? Convert.ToInt32(rw["AttdntRfl_Qty"]) : 0,
                                             ErrorDesc = "0|Success"
                                         }).ToList();
            return rd;
        }


        /// <summary>
        /// SMR - 28/08/2023 - get Maintenance Report
        /// KRTK - 17/10/2023 - Modified maintenance report as per new requirement
        /// ADH  - 22/04/2024 - Added misconfigured list as per new change request
        /// </summary>
        /// <returns></returns>
        public MaintenanceReport GtMaintenanceRprt(MaintenanceReportFlt flt)
        {
            MaintenanceReport MntncRprt = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            try
            {
                dictionputassvar.Add("dt_Date", (int)DataTypeId.DateTime);
                dictionputassvar.Add("lt_Rooms", (int)DataTypeId.LongText);
                dictionputassvar.Add("var_DataTypes", (int)DataTypeId.VarChar);

                strbuild.Append("1" + helper_repository.colsep + flt.MF_Date + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + flt.RoomIds + helper_repository.colsep);
                strbuild.Append("3" + helper_repository.colsep + flt.MF_DataTypes);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.GetMaintenanceReport", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        MntncRprt = GetMaintanenceRptWrprObj(dst1, flt.MF_DataTypes);
                    }
                    else
                    {
                        MntncRprt = new MaintenanceReport { ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() };
                    }
                }
                else
                {
                    MntncRprt = new MaintenanceReport { ErrorDesc = "-1|No data found" };
                }
            }
            catch (Exception execp)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(execp, "Internal Server Error - GtMaintenamceRprt", this.GetType().Name);
                MntncRprt = new MaintenanceReport { ErrorDesc = "-1 | Internal Server Error - GtMaintenamceRprt" };
            }

            return MntncRprt;
        }

        /// <summary>
        /// SMR - Get Maintenance report summary object along with table records
        /// KRTK - 17/10/2023 - Modified maintenance report as per new requirement
        /// KRTK - 12/11/2023 - Modified maintenance report to get accurate values for installed bars, active bars and tested bars
        /// </summary>
        /// <param name="dst"></param>
        /// <returns></returns>
        private MaintenanceReport GetMaintanenceRptWrprObj(DataSet dst, string dataTypes)
        {
            MaintenanceReport mainObj = new();
            MisconfiguredBar msconfig = new();
            int untested = 0;
            try
            {
                mainObj.MntncSmryObj = new();

                if (dst.Tables[1].Rows[0][0].ToString() == "0")
                {
                    //SMR -- 11/10/2023 -- extra column added to identify that data is being pulled for current date and summary values need to be calculated based on datatable
                    if (dst.Tables[1].Columns.Count > 7)
                    {
                        mainObj.LstMntncRptRw = getMainTenanceRptDt(dst, dataTypes);
                        mainObj.MntncSmryObj.MRS_InstldCnt = helper_repository.CheckForDBNull(dst.Tables[1].Rows[0]["MR_InstldBrs"]) ? Convert.ToInt32(dst.Tables[1].Rows[0]["MR_InstldBrs"]) : 0;
                        //if (dataTypes != "")
                        //{
                        //    if (dataTypes.Contains("Comms_Fail"))
                        //        mainObj.MntncSmryObj.MRS_CommFailCnt = mainObj.LstMntncRptRw.Count(c => c.MR_Commfail == 1);
                        //    if (dataTypes.Contains("Lock_Check"))
                        //        mainObj.MntncSmryObj.MRS_LckChkCnt = mainObj.LstMntncRptRw.Count(s => s.MR_LockChk == 1);
                        //    if (dataTypes.Contains("Misconfigured"))
                        //        mainObj.MntncSmryObj.MRS_MisCnfgCnt = mainObj.LstMntncRptRw.Count(s => s.MR_Miscnfgd == 1);
                        //}
                        //else
                        //{
                        //    mainObj.MntncSmryObj.MRS_CommFailCnt = mainObj.LstMntncRptRw.Count(c => c.MR_Commfail == 1);
                        //    mainObj.MntncSmryObj.MRS_LckChkCnt = mainObj.LstMntncRptRw.Count(s => s.MR_LockChk == 1);
                        //    mainObj.MntncSmryObj.MRS_MisCnfgCnt = mainObj.LstMntncRptRw.Count(s => s.MR_Miscnfgd == 1);
                        //}
                        mainObj.MntncSmryObj.MRS_CommFailCnt = mainObj.LstMntncRptRw.Count(c => c.MR_Commfail == 1);
                        mainObj.MntncSmryObj.MRS_LckChkCnt = mainObj.LstMntncRptRw.Count(s => s.MR_LockChk == 1);
                        mainObj.MntncSmryObj.MRS_MisCnfgCnt = mainObj.LstMntncRptRw.Count(s => s.MR_Miscnfgd == 1);
                        //mainObj.MntncSmryObj.MRS_SusPndCnt = mainObj.LstMntncRptRw.Count(s => s.MR_Suspnd == 1);
                        //untested = mainObj.LstMntncRptRw.Count(c => c.MR_Untest == 1);
                        mainObj.MntncSmryObj.MRS_SusPndCnt = helper_repository.CheckForDBNull(dst.Tables[1].Rows[0]["SuspendedCount"]) ? Convert.ToInt32(dst.Tables[1].Rows[0]["SuspendedCount"]) : 0;
                        untested = helper_repository.CheckForDBNull(dst.Tables[1].Rows[0]["UntestedCount"]) ? Convert.ToInt32(dst.Tables[1].Rows[0]["UntestedCount"]) : 0;
                    }
                    else
                    {
                        mainObj.MntncSmryObj.MRS_InstldCnt = helper_repository.CheckForDBNull(dst.Tables[1].Rows[0]["MR_InstldBrs"]) ? Convert.ToInt32(dst.Tables[1].Rows[0]["MR_InstldBrs"]) : 0;
                        //if (dataTypes != "")
                        //{
                        //    if (dataTypes.Contains("Comms_Fail"))
                        //        mainObj.MntncSmryObj.MRS_CommFailCnt = helper_repository.CheckForDBNull(dst.Tables[1].Rows[0]["CommFailCount"]) ? Convert.ToInt32(dst.Tables[1].Rows[0]["CommFailCount"]) : 0;
                        //    if (dataTypes.Contains("Lock_Check"))
                        //        mainObj.MntncSmryObj.MRS_LckChkCnt = helper_repository.CheckForDBNull(dst.Tables[1].Rows[0]["LockFaultCount"]) ? Convert.ToInt32(dst.Tables[1].Rows[0]["LockFaultCount"]) : 0;
                        //    if (dataTypes.Contains("Misconfigured"))
                        //        mainObj.MntncSmryObj.MRS_MisCnfgCnt = helper_repository.CheckForDBNull(dst.Tables[1].Rows[0]["MisConfigCount"]) ? Convert.ToInt32(dst.Tables[1].Rows[0]["MisConfigCount"]) : 0;
                        //}
                        //else
                        //{
                        //    mainObj.MntncSmryObj.MRS_CommFailCnt = helper_repository.CheckForDBNull(dst.Tables[1].Rows[0]["CommFailCount"]) ? Convert.ToInt32(dst.Tables[1].Rows[0]["CommFailCount"]) : 0;
                        //    mainObj.MntncSmryObj.MRS_LckChkCnt = helper_repository.CheckForDBNull(dst.Tables[1].Rows[0]["LockFaultCount"]) ? Convert.ToInt32(dst.Tables[1].Rows[0]["LockFaultCount"]) : 0;
                        //    mainObj.MntncSmryObj.MRS_MisCnfgCnt = helper_repository.CheckForDBNull(dst.Tables[1].Rows[0]["MisConfigCount"]) ? Convert.ToInt32(dst.Tables[1].Rows[0]["MisConfigCount"]) : 0;
                        //}
                        mainObj.MntncSmryObj.MRS_CommFailCnt = helper_repository.CheckForDBNull(dst.Tables[1].Rows[0]["CommFailCount"]) ? Convert.ToInt32(dst.Tables[1].Rows[0]["CommFailCount"]) : 0;
                        mainObj.MntncSmryObj.MRS_LckChkCnt = helper_repository.CheckForDBNull(dst.Tables[1].Rows[0]["LockFaultCount"]) ? Convert.ToInt32(dst.Tables[1].Rows[0]["LockFaultCount"]) : 0;
                        mainObj.MntncSmryObj.MRS_MisCnfgCnt = helper_repository.CheckForDBNull(dst.Tables[1].Rows[0]["MisConfigCount"]) ? Convert.ToInt32(dst.Tables[1].Rows[0]["MisConfigCount"]) : 0;
                        //mainObj.Mntn
                        //msconfig = JsonConvert.DeserializeObject<msconfig>(helper_repository.CheckForDBNull(dst.Tables[1].Rows[0]["MscnfgrdSnsrs"]) ? Convert.ToInt32(dst.Tables[1].Rows[0]["MscnfgrdSnsrs"]) : "0";);

                        mainObj.MntncSmryObj.MRS_SusPndCnt = helper_repository.CheckForDBNull(dst.Tables[1].Rows[0]["SuspendedCount"]) ? Convert.ToInt32(dst.Tables[1].Rows[0]["SuspendedCount"]) : 0;
                        untested = helper_repository.CheckForDBNull(dst.Tables[1].Rows[0]["UntestedCount"]) ? Convert.ToInt32(dst.Tables[1].Rows[0]["UntestedCount"]) : 0;
                        mainObj.LstMntncRptRw = getMainTenanceRptDt(dst, dataTypes);
                    }

                    mainObj.MntncSmryObj.MRS_ActCnt = mainObj.MntncSmryObj.MRS_InstldCnt - mainObj.MntncSmryObj.MRS_SusPndCnt;
                    mainObj.MntncSmryObj.MRS_TestdCnt = mainObj.MntncSmryObj.MRS_InstldCnt - untested;
                    // KRTK - 12/11/2023 - Resetting suspend count so that it will be picked from result set
                    mainObj.MntncSmryObj.MRS_SusPndCnt = mainObj.LstMntncRptRw.Count(c => c.MR_Suspnd == 1);
                    mainObj.ErrorDesc = "0|Success";
                }
                else
                {
                    mainObj.ErrorDesc = dst.Tables[1].Rows[0][0] + "|" + dst.Tables[1].Rows[0][1];
                }
            }
            catch (Exception execp)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(execp, "Internal Server Error - GetMaintanenceRptWrprObj", this.GetType().Name);
                mainObj = new MaintenanceReport { ErrorDesc = "-1 | Internal Server Error - GetMaintanenceRptWrprObj" };
            }
            return mainObj;
        }

        /// <summary>
        /// SMR - 28/08/2023 - fetch List<MaintenanceReportRow> collection from DB set
        /// SMR - 09/29/2023 - changed Reason Enum to Problem 
        /// KRTK - 12/11/2023 - Modified maintenance report to get accurate values for summary
        /// KRTK - 12/31/2024 - Added room number
        /// </summary>
        /// <param name="dst1"></param>
        /// <returns></returns>
        private List<MaintenanceReportRow> getMainTenanceRptDt(DataSet dst1, string dataTypes)
        {
            List<MaintenanceReportRow> eventsReports = new List<MaintenanceReportRow>();
            //MisconfiguredBar msconfig = new();
            //List<MisconfiguredBar> LstMscnfig = new();
            // KRTK - 12/03/2025 - Added to pick distinct Bar IDs
            //DataTable dt1 = dst1.Tables[2].AsEnumerable().DistinctBy(r => r.Field<string>("Bar_barID")).CopyToDataTable();
            // KRTK - 12/04/2025 - Since we are unable to pass datatable from dataset directly as a reference, storing ref to dt2 also filtering comm fail and misconfig rows
            //DataTable dt2 = dst1.Tables[2].AsEnumerable().Where(r => r.Field<sbyte>("MRR_CommFail") == 1 || r.Field<sbyte>("MRR_MisCnfgrd") == 1).CopyToDataTable();
            try
            {
                for (int row = 0; row < dst1.Tables[2].Rows.Count; row++)
                {
                    MaintenanceReportRow rptObj = new();
                    //rptObj.MR_BarID = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[row]["Bar_barId"]) ? Convert.ToString(dst1.Tables[0].Rows[row]["Bar_barId"]) : "";

                    //Problem? problem = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[row]["BarPrblm_Reason"])
                    //         ?
                    //         ((Convert.ToInt32(dst1.Tables[0].Rows[row]["BarPrblm_Reason"]) > 0)
                    //             ?
                    //                 (Problem)Convert.ToInt32(dst1.Tables[0].Rows[row]["BarPrblm_Reason"])
                    //             :
                    //             null)
                    //         :
                    //         null;

                    //Stage? stage = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[row]["Bar_stageState"])
                    //         ?
                    //         ((Convert.ToInt32(dst1.Tables[0].Rows[row]["Bar_stageState"]) > 0)
                    //             ?
                    //                 (Stage)Convert.ToInt32(dst1.Tables[0].Rows[row]["Bar_stageState"])
                    //             :
                    //             null)
                    //         :
                    //         null;

                    //BarLockSts? lockSts = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[row]["Bar_myLockStatus"])
                    //         ?
                    //         ((Convert.ToInt32(dst1.Tables[0].Rows[row]["Bar_myLockStatus"]) > 0)
                    //             ?
                    //                 (BarLockSts)Convert.ToInt32(dst1.Tables[0].Rows[row]["Bar_myLockStatus"])
                    //             :
                    //             null)
                    //         :
                    //         null;

                    //rptObj = GetMaintenanceFlags(rptObj, problem, stage, lockSts);
                    rptObj.MR_RoomNum = helper_repository.CheckForDBNull(dst1.Tables[2].Rows[row]["Room_Number"]) ? Convert.ToString(dst1.Tables[2].Rows[row]["Room_Number"]) : "";
                    rptObj.MR_BarID = helper_repository.CheckForDBNull(dst1.Tables[2].Rows[row]["Bar_barId"]) ? Convert.ToString(dst1.Tables[2].Rows[row]["Bar_barId"]) : "";
                    rptObj.MR_Commfail = helper_repository.CheckForDBNull(dst1.Tables[2].Rows[row]["MRR_CommFail"]) ? Convert.ToByte(dst1.Tables[2].Rows[row]["MRR_CommFail"]) : (byte)0;
                    //rptObj.MR_Commfail = (byte)(checkProblemFlag(ref dt2, rptObj.MR_BarID, "MRR_CommFail") ? 1 : 0);
                    rptObj.MR_LockChk = helper_repository.CheckForDBNull(dst1.Tables[2].Rows[row]["MRR_LckFault"]) ? Convert.ToByte(dst1.Tables[2].Rows[row]["MRR_LckFault"]) : (byte)0;
                    rptObj.MR_Miscnfgd = helper_repository.CheckForDBNull(dst1.Tables[2].Rows[row]["MRR_MisCnfgrd"]) ? Convert.ToByte(dst1.Tables[2].Rows[row]["MRR_MisCnfgrd"]) : (byte)0;
                    //rptObj.MR_Miscnfgd = (byte)(checkProblemFlag(ref dt2, rptObj.MR_BarID, "MRR_MisCnfgrd") ? 1 : 0);
                    rptObj.MR_Suspnd = helper_repository.CheckForDBNull(dst1.Tables[2].Rows[row]["MRR_Suspnded"]) ? Convert.ToByte(dst1.Tables[2].Rows[row]["MRR_Suspnded"]) : (byte)0;
                    rptObj.MR_Untest = helper_repository.CheckForDBNull(dst1.Tables[2].Rows[row]["MRR_UnTsted"]) ? Convert.ToByte(dst1.Tables[2].Rows[row]["MRR_UnTsted"]) : (byte)0;
                    rptObj.MR_Tested = (byte)((rptObj.MR_Suspnd == (byte)0 && rptObj.MR_Untest == (byte)0) ? 1 : 0);
                    rptObj.LstMscnfigSensors = GtMisconfiguredSensorsLstDtls(helper_repository.CheckForDBNull(dst1.Tables[2].Rows[row]["MRR_MscnfgrdSnsrs"]) ? Convert.ToString(dst1.Tables[2].Rows[row]["MRR_MscnfgrdSnsrs"]) : "");
                    rptObj.MRR_DoorState = helper_repository.CheckForDBNull(dst1.Tables[2].Rows[row]["MRR_DoorState"]) ? Convert.ToByte(dst1.Tables[2].Rows[row]["MRR_DoorState"]) : (byte)0;
                    rptObj.MRR_DoorState_str = helper_repository.CheckForDBNull(dst1.Tables[2].Rows[row]["MRR_DoorState"]) ? ((PhysicalDoorState)Convert.ToByte(dst1.Tables[2].Rows[row]["MRR_DoorState"])).ToString() : PhysicalDoorState.UNKNOWN_DOOR_STATE.ToString();
                    rptObj.MRR_Temp = helper_repository.CheckForDBNull(dst1.Tables[2].Rows[row]["MRR_Temp"]) ? Convert.ToInt32(dst1.Tables[2].Rows[row]["MRR_Temp"]) : 0;

                    //rptObj.MRR_MscnfgrdSnsrs = helper_repository.CheckForDBNull(dst1.Tables[2].Rows[row]["MRR_MscnfgrdSnsrs"]) ? Convert.ToString(dst1.Tables[2].Rows[row]["MRR_MscnfgrdSnsrs"]) : "";

                    //if(rptObj.MRR_MscnfgrdSnsrs !=null && rptObj.MRR_MscnfgrdSnsrs !="0")
                    //{
                    //    msconfig = JsonConvert.DeserializeObject<MisconfiguredBar>(rptObj.MRR_MscnfgrdSnsrs);
                    //    rptObj.barMenu = JsonConvert.DeserializeObject<NTPS5.BsnsOps.Model.HHUEvents.HHUBarMenu>(msconfig.shelfstr);
                    //}

                    //rptObj.MscnfgrdSnsrs

                    rptObj.ErrorDesc = "0|Success";

                    //if (dataTypes != "")
                    //{
                    //    if (!dataTypes.Contains("Comms_Fail"))
                    //    {
                    //        rptObj.MR_Commfail = 0;
                    //    }
                    //    if (!dataTypes.Contains("Lock_Check"))
                    //    {
                    //        rptObj.MR_LockChk = 0;
                    //    }
                    //    if (!dataTypes.Contains("Misconfigured"))
                    //    {
                    //        rptObj.MR_Miscnfgd = 0;
                    //    }
                    //    if (!dataTypes.Contains("Suspended"))
                    //    {
                    //        rptObj.MR_Suspnd = 0;
                    //    }
                    //    if (!dataTypes.Contains("Untested"))
                    //    {
                    //        rptObj.MR_Untest = 0;
                    //    }
                    //}

                    eventsReports.Add(rptObj);
                }
            }
            catch (Exception execp)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(execp, "Internal Server Error - getRmRflDtlsDt", this.GetType().Name);
                eventsReports = new List<MaintenanceReportRow>() { new() { ErrorDesc = "-1|Internal Server Error - getRmRflDtlsDt" } };
            }
            return eventsReports;
        }

        /// <summary>
        /// KRTK - 12/04/2025 - Check if given Bar ID has 1 in any row for a specified column
        /// </summary>
        /// <param name="dst1"></param>
        /// <param name="BarID"></param>
        /// <param name="column"></param>
        /// <returns></returns>
        private bool checkProblemFlag(ref DataTable dt1, string BarID, string column)
        {
            return dt1.AsEnumerable().Any(w => w.Field<string>("Bar_barID") == BarID && w.Field<sbyte>(column) == 1);
        }


        /// <summary>
        /// SMR - 29/08/2023 - Get Various flags based on different parameters from bar and barproblem table
        /// BarProblem Problem -> COMM_FAILED, MISCONFIGURED
        /// Bar_StageState -> UNTESTED, SUSPENDED, TESTED, RELEASED
        /// SMR - 09/29/2023 - changed Reason Enum to Problem - 
        /// </summary>
        /// <param name="rptObj"></param>
        /// <param name="reason"></param>
        /// <param name="stage"></param>
        /// <param name="lockSts"></param>
        /// <returns></returns>
        private MaintenanceReportRow GetMaintenanceFlags(MaintenanceReportRow rptObj, Problem? prblm, Stage? stage, BarLockSts? lockSts)
        {
            if (prblm != null)
            {
                if (prblm == Problem.COMM_FAILED)
                    rptObj.MR_Commfail = 1;

                if (prblm == Problem.MISCONFIGURED)
                    rptObj.MR_Miscnfgd = 1;
            }

            if (stage != null)
            {
                if (stage == Stage.UNTESTED)
                    rptObj.MR_Untest = 1;

                if (stage == Stage.SUSPENDED)
                    rptObj.MR_Suspnd = 1;

                if (stage == Stage.TESTED)
                    rptObj.MR_Tested = 1;

                if (stage == Stage.RELEASED)
                    rptObj.MR_Actv = 1;
            }
            return rptObj;
        }

        /// <summary>
        /// SMR - 30/08/2023 - run this method to collect daily maintencance report parameters and insert into DailyReport table
        /// </summary>
        /// <returns></returns>
        public Comretvalues DailyMaintanceReportSave()
        {
            Comretvalues cmrt = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            try
            {

                dst1 = db1.DBTransact("S5NTP.DailyReport_Ins", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

                if (dst1.Tables[0].Rows.Count > 0)
                {
                    cmrt = new Comretvalues { Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() };
                }
                else
                {
                    cmrt = new Comretvalues { Comm_ErrorDesc = "-1|Failed" };
                }
            }
            catch (Exception execp)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(execp, "Internal Server Error - DailyMaintanceReportSave", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = "-1 | Internal Server Error - DailyMaintanceReportSave" };
            }

            return cmrt;
        }


        /// <summary>
        /// SMR - 11/09/2023 - get Refill Stock Report
        /// KRTK - 13/09/2023 - Added filters
        /// </summary>
        /// <returns></returns>
        public List<RflStckReport> GtRefillStckRprt(RmReflDtlsReportFlt flt)
        {
            List<RflStckReport> lstRptObj = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            try
            {
                dictionputassvar.Add("lt_Users", (int)DataTypeId.LongText);

                strbuild.Append("1" + helper_repository.colsep + flt.UserIDs);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());
                dst1 = db1.DBTransact("S5NTP.GetRefillStckReport", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        lstRptObj = GetRefillStckRptObj(dst1);
                    }
                    else
                    {
                        lstRptObj = new List<RflStckReport> { new RflStckReport { ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() } };
                    }
                }
                else
                {
                    lstRptObj = new List<RflStckReport> { new RflStckReport { ErrorDesc = "-1|No data found" } };
                }
            }
            catch (Exception execp)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(execp, "Internal Server Error - GtRefillStckRprt", this.GetType().Name);
                lstRptObj = new List<RflStckReport> { new RflStckReport { ErrorDesc = "-1 | Internal Server Error - GtRefillStckRprt" } };
            }

            return lstRptObj;
        }

        /// <summary>
        /// SMR - 11-09-2023 - fetch List<RflStckReport> collection from DB set
        /// </summary>
        /// <param name="dst1"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        private List<RflStckReport> GetRefillStckRptObj(DataSet dst1)
        {
            List<RflStckReport> lstMainObj = new();
            try
            {
                for (int row = 0; row < dst1.Tables[0].Rows.Count; row++)
                {
                    RflStckReport rptObj = new();
                    rptObj.RSR_AttdntName = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[row]["UserName"]) ? Convert.ToString(dst1.Tables[0].Rows[row]["UserName"]) : "";

                    rptObj.RSR_PrdName = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[row]["Prd_Name"]) ? Convert.ToString(dst1.Tables[0].Rows[row]["Prd_Name"]) : "";

                    rptObj.RSR_Qty = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[row]["AttdntRfl_Qty"]) ? Convert.ToInt32(dst1.Tables[0].Rows[row]["AttdntRfl_Qty"]) : 0;

                    rptObj.ErrorDesc = "0|Success";

                    lstMainObj.Add(rptObj);
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - GetRefillStckRptObj", this.GetType().Name);
                lstMainObj = new List<RflStckReport> { new RflStckReport { ErrorDesc = "-1 | Internal Server Error - GetRefillStckRptObj" } };
            }

            return lstMainObj;
        }

        /// <summary>
        /// SMR - 11/09/2023 - get Product Expiration Details Report
        /// KRTK - 13/09/2023 - Added filters
        /// </summary>
        /// <returns></returns>
        public List<PrdExpDtlsReport> GtPrdExpDtlsRprt(BarStatusRprtFlt flt)
        {
            List<PrdExpDtlsReport> lstRptObj = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            try
            {
                dictionputassvar.Add("lt_Rooms", (int)DataTypeId.LongText);

                strbuild.Append("1" + helper_repository.colsep + flt.RoomIds);
                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.GetPrdExpDtlsReport", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        lstRptObj = GetProductExpDetailsRptObj(dst1);
                    }
                    else
                    {
                        lstRptObj = new List<PrdExpDtlsReport> { new PrdExpDtlsReport { ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() } };
                    }
                }
                else
                {
                    lstRptObj = new List<PrdExpDtlsReport> { new PrdExpDtlsReport { ErrorDesc = "-1|No data found" } };
                }
            }
            catch (Exception execp)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(execp, "Internal Server Error - GtPrdExpDtlsRprt", this.GetType().Name);
                lstRptObj = new List<PrdExpDtlsReport> { new PrdExpDtlsReport { ErrorDesc = "-1 | Internal Server Error - GtPrdExpDtlsRprt" } };
            }

            return lstRptObj;
        }

        /// <summary>
        /// SMR - 11-09-2023 - fetch List<PrdExpDtlsReport> collection from DB set
        /// KRTK - 07/24/2025 - [MS-972] Added Bar_BarId as per QA CR
        /// </summary>
        /// <param name="dst1"></param>
        /// <returns></returns>
        private List<PrdExpDtlsReport> GetProductExpDetailsRptObj(DataSet dst1)
        {
            List<PrdExpDtlsReport> lstMainObj = new();
            try
            {
                for (int row = 0; row < dst1.Tables[0].Rows.Count; row++)
                {
                    PrdExpDtlsReport rptObj = new();
                    rptObj.PED_RoomNum = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[row]["Room_Number"]) ? Convert.ToString(dst1.Tables[0].Rows[row]["Room_Number"]) : "";

                    rptObj.PED_PrdName = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[row]["Prd_Name"]) ? Convert.ToString(dst1.Tables[0].Rows[row]["Prd_Name"]) : "";

                    rptObj.PED_ShlfName = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[row]["BarLoc_ShelfName"]) ? Convert.ToString(dst1.Tables[0].Rows[row]["BarLoc_ShelfName"]) : "";
                    rptObj.Bar_BarId = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[row]["Bar_barId"]) ? Convert.ToString(dst1.Tables[0].Rows[row]["Bar_barId"]) : "";

                    rptObj.ErrorDesc = "0|Success";

                    lstMainObj.Add(rptObj);
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - GetProductExpDetailsRptObj", this.GetType().Name);
                lstMainObj = new List<PrdExpDtlsReport> { new PrdExpDtlsReport { ErrorDesc = "-1 | Internal Server Error - GetProductExpDetailsRptObj" } };
            }

            return lstMainObj;
        }

        /// <summary>
        /// SMR - 11/09/2023 - get Product Expiration summary Report
        /// </summary>
        /// <returns></returns>
        public List<PrdExpSmryReport> GtPrdExpSmryRprt()
        {
            List<PrdExpSmryReport> lstRptObj = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            try
            {

                dst1 = db1.DBTransact("S5NTP.GetPrdExpSmryReport", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        lstRptObj = GetProductExpSummaryRptObj(dst1);
                    }
                    else
                    {
                        lstRptObj = new List<PrdExpSmryReport> { new PrdExpSmryReport { ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() } };
                    }
                }
                else
                {
                    lstRptObj = new List<PrdExpSmryReport> { new PrdExpSmryReport { ErrorDesc = "-1|No data found" } };
                }
            }
            catch (Exception execp)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(execp, "Internal Server Error - GtPrdExpSmryRprt", this.GetType().Name);
                lstRptObj = new List<PrdExpSmryReport> { new PrdExpSmryReport { ErrorDesc = "-1 | Internal Server Error - GtPrdExpSmryRprt" } };
            }

            return lstRptObj;
        }

        /// <summary>
        /// SMR - 11-09-2023 - fetch List<PrdExpSmryReport> collection from DB set
        /// </summary>
        /// <param name="dst1"></param>
        /// <returns></returns>
        private List<PrdExpSmryReport> GetProductExpSummaryRptObj(DataSet dst1)
        {
            List<PrdExpSmryReport> lstMainObj = new();
            try
            {
                for (int row = 0; row < dst1.Tables[0].Rows.Count; row++)
                {
                    PrdExpSmryReport rptObj = new();

                    rptObj.PES_PrdName = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[row]["Prd_Name"]) ? Convert.ToString(dst1.Tables[0].Rows[row]["Prd_Name"]) : "";

                    rptObj.PES_Qty = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[row]["QtyReq"]) ? Convert.ToInt32(dst1.Tables[0].Rows[row]["QtyReq"]) : 0;

                    rptObj.ErrorDesc = "0|Success";

                    lstMainObj.Add(rptObj);
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - GetProductExpSummaryRptObj", this.GetType().Name);
                lstMainObj = new List<PrdExpSmryReport> { new PrdExpSmryReport { ErrorDesc = "-1 | Internal Server Error - GetProductExpSummaryRptObj" } };
            }

            return lstMainObj;
        }

        /// <summary>
        /// SMR - 11/09/2023 - get Current Room Inventory Report
        /// KRTK - 13/09/2023 - Added filters
        /// </summary>
        /// <returns></returns>
        public List<CrntRmInvReport> GtCrntRmInvRprt(BarStatusRprtFlt flt)
        {
            List<CrntRmInvReport> lstRptObj = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            try
            {
                dictionputassvar.Add("lt_Rooms", (int)DataTypeId.LongText);

                strbuild.Append("1" + helper_repository.colsep + flt.RoomIds);
                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.GetCrntRmInvReport", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        lstRptObj = GetCrntRoomInventoryRptObj(dst1);
                    }
                    else
                    {
                        lstRptObj = new List<CrntRmInvReport> { new CrntRmInvReport { ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() } };
                    }
                }
                else
                {
                    lstRptObj = new List<CrntRmInvReport> { new CrntRmInvReport { ErrorDesc = "-1|No data found" } };
                }
            }
            catch (Exception execp)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(execp, "Internal Server Error - GtCrntRmInvRprt", this.GetType().Name);
                lstRptObj = new List<CrntRmInvReport> { new CrntRmInvReport { ErrorDesc = "-1 | Internal Server Error - GtCrntRmInvRprt" } };
            }

            return lstRptObj;
        }

        /// <summary>
        /// SMR - 11-09-2023 - fetch List<CrntRmInvReport> collection from DB set
        /// </summary>
        /// <param name="dst1"></param>
        /// <returns></returns>
        private List<CrntRmInvReport> GetCrntRoomInventoryRptObj(DataSet dst1)
        {
            List<CrntRmInvReport> lstMainObj = new();
            try
            {
                for (int row = 0; row < dst1.Tables[0].Rows.Count; row++)
                {
                    CrntRmInvReport rptObj = new();

                    rptObj.CRI_PrdName = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[row]["Prd_Name"]) ? Convert.ToString(dst1.Tables[0].Rows[row]["Prd_Name"]) : "";

                    rptObj.CRI_Qty = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[row]["RoomQty"]) ? Convert.ToInt32(dst1.Tables[0].Rows[row]["RoomQty"]) : 0;
                    rptObj.CRI_TtlSaleVal = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[row]["TtlSale"]) ? Convert.ToDecimal(dst1.Tables[0].Rows[row]["TtlSale"]) : (decimal)0;
                    rptObj.CRI_TtlCst = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[row]["TtlCst"]) ? Convert.ToDecimal(dst1.Tables[0].Rows[row]["TtlCst"]) : (decimal)0;

                    rptObj.ErrorDesc = "0|Success";

                    lstMainObj.Add(rptObj);
                }

                if (lstMainObj.Count > 0)
                {
                    CrntRmInvReport ttlObj = new();

                    ttlObj.CRI_PrdName = "Total";
                    ttlObj.CRI_TtlSaleVal = lstMainObj.Sum(s => s.CRI_TtlSaleVal);
                    ttlObj.CRI_TtlCst = lstMainObj.Sum(s => s.CRI_TtlCst);

                    ttlObj.ErrorDesc = "0|Success";

                    lstMainObj.Add(ttlObj);
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - GetCrntRoomInventoryRptObj", this.GetType().Name);
                lstMainObj = new List<CrntRmInvReport> { new CrntRmInvReport { ErrorDesc = "-1 | Internal Server Error - GetCrntRoomInventoryRptObj" } };
            }

            return lstMainObj;
        }

        /// <summary>
        /// SMR - 11/09/2023 - get Current Inventory Report
        /// KRTK - 13/09/2023 - Added filters
        /// </summary>
        /// <returns></returns>
        public List<CrntInvtryReport> GtCrntInvRprt(BarStatusRprtFlt flt)
        {
            List<CrntInvtryReport> lstRptObj = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            try
            {
                dictionputassvar.Add("lt_Rooms", (int)DataTypeId.LongText);

                strbuild.Append("1" + helper_repository.colsep + flt.RoomIds);
                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.GetCrntInvntryReport", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        lstRptObj = GetCurrentInventoryRptObj(dst1);
                    }
                    else
                    {
                        lstRptObj = new List<CrntInvtryReport> { new CrntInvtryReport { ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() } };
                    }
                }
                else
                {
                    lstRptObj = new List<CrntInvtryReport> { new CrntInvtryReport { ErrorDesc = "-1|No data found" } };
                }
            }
            catch (Exception execp)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(execp, "Internal Server Error - GtCrntInvRprt", this.GetType().Name);
                lstRptObj = new List<CrntInvtryReport> { new CrntInvtryReport { ErrorDesc = "-1 | Internal Server Error - GtCrntInvRprt" } };
            }

            return lstRptObj;
        }

        /// <summary>
        /// SMR - 11-09-2023 - fetch List<CrntInvtryReport> collection from DB set
        /// </summary>
        /// <param name="dst1"></param>
        /// <returns></returns>
        private List<CrntInvtryReport> GetCurrentInventoryRptObj(DataSet dst1)
        {
            List<CrntInvtryReport> lstMainObj = new();
            try
            {
                for (int row = 0; row < dst1.Tables[0].Rows.Count; row++)
                {
                    CrntInvtryReport rptObj = new();

                    rptObj.CI_PrdName = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[row]["Prd_Name"]) ? Convert.ToString(dst1.Tables[0].Rows[row]["Prd_Name"]) : "";

                    rptObj.CI_ShlfQty = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[row]["ShlfQty"]) ? Convert.ToInt32(dst1.Tables[0].Rows[row]["ShlfQty"]) : 0;
                    rptObj.CI_RmQty = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[row]["RmQty"]) ? Convert.ToInt32(dst1.Tables[0].Rows[row]["RmQty"]) : 0;
                    rptObj.CI_UntCst = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[row]["Prd_HtlCst"]) ? Convert.ToDecimal(dst1.Tables[0].Rows[row]["Prd_HtlCst"]) : (decimal)0;
                    rptObj.CI_TtlQty = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[row]["TtlQty"]) ? Convert.ToInt32(dst1.Tables[0].Rows[row]["TtlQty"]) : 0;
                    rptObj.CI_TtlCst = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[row]["TtlCst"]) ? Convert.ToDecimal(dst1.Tables[0].Rows[row]["TtlCst"]) : (decimal)0;

                    rptObj.ErrorDesc = "0|Success";

                    lstMainObj.Add(rptObj);
                }

                if (lstMainObj.Count > 0)
                {
                    CrntInvtryReport ttlObj = new();

                    ttlObj.CI_PrdName = "Total";
                    ttlObj.CI_UntCst = lstMainObj.Sum(s => s.CI_UntCst);
                    ttlObj.CI_TtlQty = lstMainObj.Sum(s => s.CI_TtlQty);
                    ttlObj.CI_TtlCst = lstMainObj.Sum(s => s.CI_TtlCst);

                    ttlObj.ErrorDesc = "0|Success";

                    lstMainObj.Add(ttlObj);
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - GetCurrentInventoryRptObj", this.GetType().Name);
                lstMainObj = new List<CrntInvtryReport> { new CrntInvtryReport { ErrorDesc = "-1 | Internal Server Error - GetCurrentInventoryRptObj" } };
            }

            return lstMainObj;
        }

        /// <summary>
        /// SMR - 11/09/2023 - get Inventory Order Report
        /// KRTK - 13/09/2023 - Added filters
        /// </summary>
        /// <returns></returns>
        public List<InventoryOrdreport> GtInventoryOrderRprt(BarStatusRprtFlt flt)
        {
            List<InventoryOrdreport> lstRptObj = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            try
            {
                dictionputassvar.Add("lt_Rooms", (int)DataTypeId.LongText);

                strbuild.Append("1" + helper_repository.colsep + flt.RoomIds);
                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.GetInventryOrdReport", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        lstRptObj = GetInventoryOrderRptObj(dst1);
                    }
                    else
                    {
                        lstRptObj = new List<InventoryOrdreport> { new InventoryOrdreport { ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() } };
                    }
                }
                else
                {
                    lstRptObj = new List<InventoryOrdreport> { new InventoryOrdreport { ErrorDesc = "-1|No data found" } };
                }
            }
            catch (Exception execp)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(execp, "Internal Server Error - GtInventoryOrderRprt", this.GetType().Name);
                lstRptObj = new List<InventoryOrdreport> { new InventoryOrdreport { ErrorDesc = "-1 | Internal Server Error - GtInventoryOrderRprt" } };
            }

            return lstRptObj;
        }

        /// <summary>
        /// SMR - 11-09-2023 - fetch List<InventoryOrdreport> collection from DB set
        /// </summary>
        /// <param name="dst1"></param>
        /// <returns></returns>
        private List<InventoryOrdreport> GetInventoryOrderRptObj(DataSet dst1)
        {
            List<InventoryOrdreport> lstMainObj = new();
            try
            {
                for (int row = 0; row < dst1.Tables[0].Rows.Count; row++)
                {
                    InventoryOrdreport rptObj = new();

                    rptObj.IO_PrdName = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[row]["Prd_Name"]) ? Convert.ToString(dst1.Tables[0].Rows[row]["Prd_Name"]) : "";

                    rptObj.IO_StckQty = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[row]["StockQty"]) ? Convert.ToInt32(dst1.Tables[0].Rows[row]["StockQty"]) : 0;
                    rptObj.IO_BarQty = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[row]["QtyInBar"]) ? Convert.ToInt32(dst1.Tables[0].Rows[row]["QtyInBar"]) : 0;
                    rptObj.IO_ReOrdPt = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[row]["Prd_ReOrdrLvl"]) ? Convert.ToInt32(dst1.Tables[0].Rows[row]["Prd_ReOrdrLvl"]) : 0;
                    rptObj.IO_ParLvl = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[row]["BrMnuDtls_ParLvl"]) ? Convert.ToInt32(dst1.Tables[0].Rows[row]["BrMnuDtls_ParLvl"]) : 0;

                    //Quantity To Order = Par Level - Quantity In Stock; if Quantity To Order< 0, then Quantity To Order = 0
                    int QtyToOrd = rptObj.IO_ParLvl - rptObj.IO_StckQty;
                    rptObj.IO_QtyToOrd = QtyToOrd < 0 ? 0 : QtyToOrd;

                    rptObj.ErrorDesc = "0|Success";

                    lstMainObj.Add(rptObj);
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - GetInventoryOrderRptObj", this.GetType().Name);
                lstMainObj = new List<InventoryOrdreport> { new InventoryOrdreport { ErrorDesc = "-1 | Internal Server Error - GetInventoryOrderRptObj" } };
            }

            return lstMainObj;
        }

        /// <summary>
        /// KRTK - 12/09/2023 - get data for Attendant Activity Report filters
        /// KRTK - 01/05/2024 - MS-29 - Made changes to as per requirement to get room statuses
        /// </summary>
        /// <returns></returns>
        public AttendantActReportFltData GtAttdntActRprtFltData(AttendantActReportFltData flt)
        {
            AttendantActReportFltData fltData = new();
            fltData.AARFD_RoomReasons = new();
            fltData.AARFD_RoomStatuses = new();
            try
            {
                foreach (Reason r in Enum.GetValues(typeof(Reason)))
                {
                    //fltData.AARFD_RoomReasons.Add((int)r + "|" + r.ToString());
                    fltData.AARFD_RoomReasons.Add(new RoomReason() { RR_ID = (int)r, RR_Reason = r.ToString() });
                }
                //foreach (RoomRefillDataStatus r in Enum.GetValues(typeof(RoomRefillDataStatus)))
                //{
                //    fltData.RoomStatuses.Add(r.ToString());
                //}
                fltData.AARFD_RoomStatuses = Enum.GetValues(typeof(RoomRefillDataStatus)).Cast<RoomRefillDataStatus>().Select(sts => new RoomStatus { RS_ID = (int)sts, RS_Sts = sts.ToString() }).ToList();
            }
            catch (Exception execp)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(execp, "Internal Server Error - GtAttdntActRprtFltData", this.GetType().Name);
                fltData = new() { ErrorDesc = "-1 | Internal Server Error - GtAttdntActRprtFltData" };
            }

            return fltData;
        }

        /// <summary>
        /// KRTK - 13/09/2023 - gets Stock Movement report
        /// </summary>
        /// <returns>List<StckMvmntRprt></returns>
        public List<StckMvmntRprt> GtStockMovementRprt(RefillActReportFlt flt)
        {
            List<StckMvmntRprt> lstRptObj = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            try
            {
                dictionputassvar.Add("dt_StartDate", (int)DataTypeId.DateTime);
                dictionputassvar.Add("dt_EndDate", (int)DataTypeId.DateTime);

                strbuild.Append("1" + helper_repository.colsep + flt.StartDate + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + flt.EndDate);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());
                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.GetStockMovementsReport", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        lstRptObj = GtStockMovementRprtObj(dst1);
                    }
                    else
                    {
                        lstRptObj = new List<StckMvmntRprt> { new StckMvmntRprt { ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() } };
                    }
                }
                else
                {
                    lstRptObj = new List<StckMvmntRprt> { new StckMvmntRprt { ErrorDesc = "-1|No data found" } };
                }
            }
            catch (Exception execp)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(execp, "Internal Server Error - GtStockMovementRprt", this.GetType().Name);
                lstRptObj = new List<StckMvmntRprt> { new StckMvmntRprt { ErrorDesc = "-1 | Internal Server Error - GtStockMovementRprt" } };
            }

            return lstRptObj;
        }

        /// <summary>
        /// KRTK - 13-09-2023 - fetch List<StckMvmntRprt> collection from DB set
        /// </summary>
        /// <param name="dst1"></param>
        /// <returns></returns>
        private List<StckMvmntRprt> GtStockMovementRprtObj(DataSet dst1)
        {
            List<StckMvmntRprt> lstMainObj = new();
            try
            {
                for (int row = 0; row < dst1.Tables[0].Rows.Count; row++)
                {
                    StckMvmntRprt rptObj = new();

                    rptObj.PrdId = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[row]["PrdId"]) ? Convert.ToInt32(dst1.Tables[0].Rows[row]["PrdId"]) : 0;
                    rptObj.Prd_Name = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[row]["Prd_Name"]) ? Convert.ToString(dst1.Tables[0].Rows[row]["Prd_Name"]) : "";
                    rptObj.SM_QtyInStck = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[row]["Prd_QtyInStck"]) ? Convert.ToInt32(dst1.Tables[0].Rows[row]["Prd_QtyInStck"]) : 0;
                    rptObj.SM_Reference = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[row]["Product_Reference"]) ? Convert.ToString(dst1.Tables[0].Rows[row]["Product_Reference"]) : "";
                    rptObj.SM_Adjustment = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[row]["ProRef_Adjustment"]) ? Convert.ToInt32(dst1.Tables[0].Rows[row]["ProRef_Adjustment"]) : 0;
                    rptObj.SM_TimeStamp = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[row]["ProRefId_CurrentTimeStamp"]) ? Convert.ToDateTime(dst1.Tables[0].Rows[row]["ProRefId_CurrentTimeStamp"]) : helper_repository.datetimedefault();
                    rptObj.ErrorDesc = "0|Success";
                    lstMainObj.Add(rptObj);
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - GtStockMovementRprtObj", this.GetType().Name);
                lstMainObj = new List<StckMvmntRprt> { new StckMvmntRprt { ErrorDesc = "-1 | Internal Server Error - GtStockMovementRprtObj" } };
            }

            return lstMainObj;
        }

        /// <summary>
        /// KRTK - 10/10/2023 - Gets Sales Analysis Report
        /// </summary>
        /// <returns>SalesAnalysisRprt</returns>
        public SalesAnalysisRprt GtSalesAnalysisRprt(RefillActReportFlt flt)
        {
            SalesAnalysisRprt Rprt = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            try
            {

                dictionputassvar.Add("dt_StartDate", (int)DataTypeId.DateTime);
                dictionputassvar.Add("dt_EndDate", (int)DataTypeId.DateTime);
                dictionputassvar.Add("tySource", (int)DataTypeId.TinyInt);

                strbuild.Append("1" + helper_repository.colsep + flt.StartDate + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + flt.EndDate + helper_repository.colsep);
                strbuild.Append("3" + helper_repository.colsep + flt.Source);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());
                dst1 = db1.DBTransact("S5NTP.GetSalesAnalysisReport", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        Rprt = getSlsAnlyssRprtDt(dst1, flt);
                    }
                    else
                    {
                        Rprt = new SalesAnalysisRprt { ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() };
                    }
                }
                else
                {
                    Rprt = new SalesAnalysisRprt { ErrorDesc = "-1|No data found" };
                }
            }
            catch (Exception execp)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(execp, "Internal Server Error - GtSalesAnalysisRprt", this.GetType().Name);
                Rprt = new SalesAnalysisRprt { ErrorDesc = "-1 | Internal Server Error - GtSalesAnalysisRprt" };
            }

            return Rprt;
        }

        /// <summary>
        /// KRTK - 10/10/2023 - fetch SalesAnalysisRprt from DB set
        /// SMR - 11/22/2023 - 1.1 - modified formulas for totalhours worked, Unlocked bar nights
        /// KRTK - 11/22/2023 - 1.2 - Added 3 new properties to store gross sales revenue values
        /// KRTK - 11/28/2023 - 1.3 - Changed SA_Ttl_Sls_Exxl_Tx to SA_GrsSlsExclTx in formulas
        /// KRTK - 11/29/2023 - 1.4 - Added check for SA_ArtclsSld
        /// KRTK - 07/25/2024 - 1.5 - Removed rounding off as per requirement
        /// KRTK - 07/31/2024 - 1.6 - Updated formulas as per requirement
        /// KRTK - 09/03/2024 - 1.7 - Added earliest MCS check and latest MCS check
        /// KRTK - 12/18/2024 - 1.8 - MS-865 - Added check to handle exception for latest MCS check
        /// KRTK - 10/06/2025 - 1.9 - Capturing older sales data which are occluded within date range
        /// </summary>
        /// <param name="dst1"></param>
        /// <returns>SalesAnalysisRprt</returns>
        private SalesAnalysisRprt getSlsAnlyssRprtDt(DataSet dst1, RefillActReportFlt flt)
        {
            SalesAnalysisRprt MainObj = new();
            try
            {
                MainObj.SA_ArtclsSld = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["SA_ArtclSld"]) ? Convert.ToInt32(dst1.Tables[0].Rows[0]["SA_ArtclSld"]) : 0;

                // KRTK - 11/29/2023 - Below check is added to make sure error desc is set in case if the date range contains current date and there is No data found in real time
                if (MainObj.SA_ArtclsSld == 0 && (flt.EndDate.ToString("dd/MM/yyyy") == DateTime.Now.ToString("dd/MM/yyyy") || flt.StartDate.ToString("dd/MM/yyyy") == DateTime.Now.ToString("dd/MM/yyyy")))
                {
                    MainObj.ErrorDesc = "-1|No data found";
                }
                MainObj.SA_Usdbrnts = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["SA_UsdBrNghts"]) ? Convert.ToInt32(dst1.Tables[0].Rows[0]["SA_UsdBrNghts"]) : 0;
                MainObj.SA_Occbarnts = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["SA_OccBrNghts"]) ? Convert.ToInt32(dst1.Tables[0].Rows[0]["SA_OccBrNghts"]) : 0;
                MainObj.SA_Seclckbbrnts = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["SA_SecrtyLckdBrNghts"]) ? Convert.ToInt32(dst1.Tables[0].Rows[0]["SA_SecrtyLckdBrNghts"]) : 0;
                //MainObj.SA_Unlckbrnts = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["SA_UnlckdBrNghts"]) ? Convert.ToInt32(dst1.Tables[0].Rows[0]["SA_UnlckdBrNghts"]) : 0;

                //SMR - 11/22/2023 - Unlocked bar nights => occupied bars - security bars
                MainObj.SA_Unlckbrnts = MainObj.SA_Occbarnts - MainObj.SA_Seclckbbrnts;

                MainObj.SA_Avgnoactbars = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["SA_AvgActBrs"]) ? Convert.ToDecimal(dst1.Tables[0].Rows[0]["SA_AvgActBrs"]) : 0;
                // KRTK - 04/13/2026 - Added as per CRs mentioned in MS-1447
                MainObj.SA_InstalledRooms = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["SA_InstlldBrs"]) ? Convert.ToInt32(dst1.Tables[0].Rows[0]["SA_InstlldBrs"]) : 0;
                MainObj.SA_Avlbarnts = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["SA_AvlBrNghts"]) ? Convert.ToInt32(dst1.Tables[0].Rows[0]["SA_AvlBrNghts"]) : 0;

                MainObj.SA_Ttl_Sls_Exxl_Tx = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["SA_SaleTotal"]) ? Convert.ToDecimal(dst1.Tables[0].Rows[0]["SA_SaleTotal"]) : 0;
                MainObj.SA_ArtclsperChk = MainObj.SA_Usdbrnts != 0 ? (((decimal)MainObj.SA_ArtclsSld / MainObj.SA_Usdbrnts)) : 0;

                MainObj.SA_UtlzPer = MainObj.SA_Occbarnts != 0 ? (((decimal)MainObj.SA_Usdbrnts / MainObj.SA_Occbarnts) * 100) : 0;
                MainObj.SA_OccpPer = MainObj.SA_Avlbarnts != 0 ? (((decimal)MainObj.SA_Occbarnts / MainObj.SA_Avlbarnts) * 100) : 0;

                MainObj.SA_Refilled = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["SA_Refilled"]) ? Convert.ToInt32(dst1.Tables[0].Rows[0]["SA_Refilled"]) : 0;
                MainObj.SA_DND = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["SA_DND"]) ? Convert.ToInt32(dst1.Tables[0].Rows[0]["SA_DND"]) : 0;
                decimal temp = (decimal)(MainObj.SA_Refilled - MainObj.SA_DND) * 5 / 60;

                //SMR - 11/22/2023 - Get total refiller count -- 1.5 hours for each refiller needs to be added to total hours worked
                int refillerCount = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0]["SA_TtlRefiller"]) ? Convert.ToInt32(dst1.Tables[0].Rows[0]["SA_TtlRefiller"]) : 0;
                MainObj.SA_TtlHrsWrk = temp > 0 ? (temp + (1.5M * (decimal)refillerCount)) : 0M;

                temp = (decimal)Math.Round((flt.EndDate - flt.StartDate).TotalDays, 0);
                temp = temp > 0 ? temp : 1;
                MainObj.SA_AvgnoAttds = (MainObj.SA_TtlHrsWrk / 8) / (temp);

                MainObj.SA_SlsCtrgy = getSlsCtgryAnlyssDt(dst1.Tables[1]);

                if (dst1.Tables.Count > 2)
                {
                    if (dst1.Tables[2].Rows.Count > 0)
                    {
                        MainObj.SC_OccTtlPrdSls = dst1.Tables[2].AsEnumerable().Sum(row => row.Field<decimal>("OccPrdSls"));
                        MainObj.SC_OccTtlSrvChrg = dst1.Tables[2].AsEnumerable().Sum(row => row.Field<decimal>("OccSrcvChrg"));
                        MainObj.SC_OccTtlSrvChrgTx = dst1.Tables[2].AsEnumerable().Sum(row => row.Field<decimal>("OccSrcvChrgTx"));
                        MainObj.SC_OccTtlPrdSlsTx = dst1.Tables[2].AsEnumerable().Sum(row => row.Field<decimal>("OccTx"));
                        MainObj.SC_OccTtlGrssSls = MainObj.SC_OccTtlPrdSls + MainObj.SC_OccTtlSrvChrg + MainObj.SC_OccTtlSrvChrgTx + MainObj.SC_OccTtlPrdSlsTx;
                    }
                }

                // KRTK - 10/06/2025 - Added this block capture occluded sale data of sales before start date
                // This data will be used to calculate all sales incl tax and all sales tax accurately by deducting the amounts obtained
                if (dst1.Tables.Count > 4)
                {
                    if (dst1.Tables[4].Rows.Count > 0)
                    {
                        MainObj.SC_PrevOccTtlPrdSls = dst1.Tables[4].AsEnumerable().Sum(row => row.Field<decimal>("PrevOccPrdSls"));
                        MainObj.SC_PrevOccTtlSrvChrg = dst1.Tables[4].AsEnumerable().Sum(row => row.Field<decimal>("PrevOccSrcvChrg"));
                        MainObj.SC_PrevOccTtlSrvChrgTx = dst1.Tables[4].AsEnumerable().Sum(row => row.Field<decimal>("PrevOccSrcvChrgTx"));
                        MainObj.SC_PrevOccTtlPrdSlsTx = dst1.Tables[4].AsEnumerable().Sum(row => row.Field<decimal>("PrevOccTx"));
                        MainObj.SC_PrevOccTtlGrssSls = MainObj.SC_PrevOccTtlPrdSls + MainObj.SC_PrevOccTtlSrvChrg + MainObj.SC_PrevOccTtlSrvChrgTx + MainObj.SC_PrevOccTtlPrdSlsTx;
                    }
                }

                if (MainObj.SA_SlsCtrgy.Count > 1)
                {
                    // KRTK - 10/06/2025 - Deducting SC_PrevOccTtlGrssSls
                    MainObj.SA_AllSlsInclTx = MainObj.SC_OccTtlGrssSls + MainObj.SA_SlsCtrgy[MainObj.SA_SlsCtrgy.Count - 1].SCA_GrssSls - MainObj.SC_PrevOccTtlGrssSls;

                    // KRTK - 10/06/2025 - Deducting SC_PrevOccTtlSrvChrgTx and SC_PrevOccTtlPrdSlsTx
                    MainObj.SA_AllSlsTx = MainObj.SC_OccTtlSrvChrgTx + MainObj.SC_OccTtlPrdSlsTx + MainObj.SA_SlsCtrgy[MainObj.SA_SlsCtrgy.Count - 1].SCA_SrvChrgTx + MainObj.SA_SlsCtrgy[MainObj.SA_SlsCtrgy.Count - 1].SCA_PrdSlsTx - MainObj.SC_PrevOccTtlSrvChrgTx - MainObj.SC_PrevOccTtlPrdSlsTx;
                }
                else
                {
                    // KRTK - 11/06/2025 - Deducting SC_PrevOccTtlGrssSls
                    MainObj.SA_AllSlsInclTx = MainObj.SC_OccTtlGrssSls - MainObj.SC_PrevOccTtlGrssSls;
                    // KRTK - 11/06/2025 - Deducting SC_PrevOccTtlSrvChrgTx and SC_PrevOccTtlPrdSlsTx
                    MainObj.SA_AllSlsTx = MainObj.SC_OccTtlSrvChrgTx + MainObj.SC_OccTtlPrdSlsTx - MainObj.SC_PrevOccTtlSrvChrgTx - MainObj.SC_PrevOccTtlPrdSlsTx;
                }

                MainObj.SA_AllSlsExclTx = MainObj.SA_AllSlsInclTx - MainObj.SA_AllSlsTx;

                MainObj.SA_Occ_Incl_Tx = MainObj.SC_OccTtlGrssSls;
                MainObj.SA_Occ_Tx = MainObj.SC_OccTtlSrvChrgTx + MainObj.SC_OccTtlPrdSlsTx;
                MainObj.SA_Occ_Excl_Tx = MainObj.SA_Occ_Incl_Tx - MainObj.SA_Occ_Tx;
                //KRTK - 03/07/2024 - commented as it is not needed
                //if (MainObj.SA_SlsCtrgy.Count > 1)
                //{
                //    MainObj.SA_Prod_Sls_Incl_Tx = MainObj.SA_SlsCtrgy[MainObj.SA_SlsCtrgy.Count - 1].SCA_GrssSls;
                //}

                MainObj.SA_GrsSlsInclTx = MainObj.SA_AllSlsInclTx - MainObj.SA_Occ_Incl_Tx;
                MainObj.SA_GrsSlsTx = MainObj.SA_AllSlsTx - MainObj.SA_Occ_Tx;
                MainObj.SA_GrsSlsExclTx = MainObj.SA_AllSlsExclTx - MainObj.SA_Occ_Excl_Tx;

                // KRTK - 11/28/2023 - In below block SA_Ttl_Sls_Exxl_Tx changed to SA_GrsSlsExclTx
                MainObj.SA_PriceperArtcl = MainObj.SA_ArtclsSld != 0 ? ((MainObj.SA_GrsSlsExclTx / MainObj.SA_ArtclsSld)) : 0;
                MainObj.SA_AvgChck = MainObj.SA_Usdbrnts != 0 ? ((MainObj.SA_GrsSlsExclTx / MainObj.SA_Usdbrnts)) : 0;
                MainObj.SA_SlsPerocdBr = MainObj.SA_Occbarnts != 0 ? ((MainObj.SA_GrsSlsExclTx / MainObj.SA_Occbarnts)) : 0;
                MainObj.SA_SlsPerInstBr = MainObj.SA_Avlbarnts != 0 ? ((MainObj.SA_GrsSlsExclTx / MainObj.SA_Avlbarnts)) : 0;
                MainObj.SA_SlsPerUnlckdBr = MainObj.SA_Unlckbrnts != 0 ? ((MainObj.SA_GrsSlsExclTx / MainObj.SA_Unlckbrnts)) : 0;
                // KRTK - 01/22/2024 - Commented as it is same as SA_SlsPerocdBr
                //MainObj.SA_SlsPerocdRm = Math.Round((MainObj.SA_GrsSlsExclTx / MainObj.SA_Occbarnts), 2);

                if (MainObj.SA_SlsCtrgy.Count > 1)
                {
                    MainObj.SA_Prod_Sls_Incl_Tx = MainObj.SA_SlsCtrgy[MainObj.SA_SlsCtrgy.Count - 1].SCA_PrdSls + MainObj.SA_SlsCtrgy[MainObj.SA_SlsCtrgy.Count - 1].SCA_PrdSlsTx;
                    MainObj.SA_Prod_Sls_Tx = MainObj.SA_SlsCtrgy[MainObj.SA_SlsCtrgy.Count - 1].SCA_PrdSlsTx;
                    MainObj.SA_Prod_Sls_Excl_Tx = MainObj.SA_Prod_Sls_Incl_Tx - MainObj.SA_Prod_Sls_Tx;

                    MainObj.SA_Srvc_Chrg_Incl_Tx = MainObj.SA_SlsCtrgy[MainObj.SA_SlsCtrgy.Count - 1].SCA_SrvChrg + MainObj.SA_SlsCtrgy[MainObj.SA_SlsCtrgy.Count - 1].SCA_SrvChrgTx;
                    MainObj.SA_Srvc_Chrg_Tx = MainObj.SA_SlsCtrgy[MainObj.SA_SlsCtrgy.Count - 1].SCA_SrvChrgTx;
                    MainObj.SA_Srvc_Chrg_Excl_Tx = MainObj.SA_Srvc_Chrg_Incl_Tx - MainObj.SA_Srvc_Chrg_Tx;
                }

                MainObj.SA_GrsSlsRvnInclTx = MainObj.SA_Prod_Sls_Incl_Tx + MainObj.SA_Srvc_Chrg_Incl_Tx;
                MainObj.SA_GrsSlsRvnTx = MainObj.SA_Prod_Sls_Tx + MainObj.SA_Srvc_Chrg_Tx;
                MainObj.SA_GrsSlsRvnExclTx = MainObj.SA_Prod_Sls_Excl_Tx + MainObj.SA_Srvc_Chrg_Excl_Tx;

                // KRTK - 09/03/2024 - Added earliest MCS check and latest MCS check for the UI and automated reports
                if (dst1.Tables.Count > 3)
                {
                    if (dst1.Tables[3].Rows.Count > 0 && dst1.Tables[3].Rows[0][0].ToString() == "0")
                    {
                        MainObj.SA_ErlstMcsChk = helper_repository.CheckForDBNull(dst1.Tables[3].Rows[0]["Sale_McsCheck"]) ? Convert.ToInt32(dst1.Tables[3].Rows[0]["Sale_McsCheck"]) : 0;
                        // KRTK - 12/17/2024 - MS-865 - Added check to avoid causing exception
                        if (dst1.Tables[3].Rows.Count > 1)
                            MainObj.SA_LtstMcsChk = helper_repository.CheckForDBNull(dst1.Tables[3].Rows[1]["Sale_McsCheck"]) ? Convert.ToInt32(dst1.Tables[3].Rows[1]["Sale_McsCheck"]) : 0;
                        else
                            MainObj.SA_LtstMcsChk = MainObj.SA_ErlstMcsChk;
                    }
                }

                MainObj.ErrorDesc = "0|Success";
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - getSlsAnlyssRprtDt", this.GetType().Name);
                MainObj = new SalesAnalysisRprt { ErrorDesc = "-1 | Internal Server Error - getSlsAnlyssRprtDt" };
            }

            return MainObj;
        }

        /// <summary>
        /// KRTK - 10/11/2023 - fetch Sales Category Analysis from DB set
        /// KRTK - 11/22/2023 - 1.1 - Rounded off percentages to 2 decimals
        /// KRTK - 11/23/2023 - 1.2 - Rounded off percentages to 0 decimals in Total object
        /// KRTK - 12/04/2023 - 1.3 - Added conditional blocks to check if percentages are going beyond 100, if yes limit to 100
        /// KRTK - 04/18/2024 - 1.4 - Changed conversion datetype from Int64 to decimal for Qty which is to be stored in ttlQtySld because after fixing MS-330, it was throwing exception
        /// </summary>
        /// <param name="dst1"></param>
        /// <returns>List<SalesCategoryAnalysis></returns>
        private List<SalesCategoryAnalysis> getSlsCtgryAnlyssDt(DataTable dt)
        {
            List<SalesCategoryAnalysis> MainObj = new();

            decimal ttlGrsSls = dt.AsEnumerable().Sum(row => row.Field<decimal>("PrdSls") + row.Field<decimal>("SrvcChrg") + row.Field<decimal>("SrcvChrgTx") + row.Field<decimal>("Tx"));
            decimal ttlCst = dt.AsEnumerable().Sum(row => row.Field<decimal>("Cst"));
            long ttlQtySld = (long)dt.AsEnumerable().Sum(row => row.Field<decimal>("Qty"));
            try
            {
                for (int row = 0; row < dt.Rows.Count; row++)
                {
                    SalesCategoryAnalysis rptObj = new();

                    rptObj.SCA_Ctgry = helper_repository.CheckForDBNull(dt.Rows[row]["SalesCategory_Name"]) ? Convert.ToString(dt.Rows[row]["SalesCategory_Name"]) : "";
                    rptObj.SCA_PrdSls = helper_repository.CheckForDBNull(dt.Rows[row]["PrdSls"]) ? Convert.ToDecimal(dt.Rows[row]["PrdSls"]) : 0M;
                    rptObj.SCA_SrvChrg = helper_repository.CheckForDBNull(dt.Rows[row]["SrvcChrg"]) ? Convert.ToDecimal(dt.Rows[row]["SrvcChrg"]) : 0M;
                    rptObj.SCA_SrvChrgTx = helper_repository.CheckForDBNull(dt.Rows[row]["SrcvChrgTx"]) ? Convert.ToDecimal(dt.Rows[row]["SrcvChrgTx"]) : 0M;
                    rptObj.SCA_PrdSlsTx = helper_repository.CheckForDBNull(dt.Rows[row]["Tx"]) ? Convert.ToDecimal(dt.Rows[row]["Tx"]) : 0M;
                    rptObj.SCA_GrssSls = rptObj.SCA_PrdSls + rptObj.SCA_SrvChrg + rptObj.SCA_SrvChrgTx + rptObj.SCA_PrdSlsTx;
                    rptObj.SCA_Cst = helper_repository.CheckForDBNull(dt.Rows[row]["Cst"]) ? Convert.ToDecimal(dt.Rows[row]["Cst"]) : 0M;
                    rptObj.SCA_QtySld = helper_repository.CheckForDBNull(dt.Rows[row]["Qty"]) ? Convert.ToInt32(dt.Rows[row]["Qty"]) : 0;
                    rptObj.SCA_TtlSlsPrcnt = ttlGrsSls != 0 ? (rptObj.SCA_GrssSls * 100 / ttlGrsSls) : 0;
                    rptObj.SCA_CstPrcnt = ttlCst != 0 ? (rptObj.SCA_Cst * 100 / ttlCst) : 0;
                    rptObj.SCA_QtySldPrcnt = ttlQtySld != 0 ? ((decimal)rptObj.SCA_QtySld * 100 / ttlQtySld) : 0;
                    rptObj.ErrorDesc = "0|Success";
                    MainObj.Add(rptObj);
                }
                if (MainObj.Count > 0)
                {
                    if (MainObj[0].SCA_QtySld > 0)
                    {
                        SalesCategoryAnalysis rptObj = new();

                        rptObj.SCA_Ctgry = "Total";
                        foreach (SalesCategoryAnalysis obj in MainObj)
                        {
                            rptObj.SCA_PrdSls += obj.SCA_PrdSls;
                            rptObj.SCA_SrvChrg += obj.SCA_SrvChrg;
                            rptObj.SCA_SrvChrgTx += obj.SCA_SrvChrgTx;
                            rptObj.SCA_PrdSlsTx += obj.SCA_PrdSlsTx;
                            rptObj.SCA_GrssSls += obj.SCA_GrssSls;
                            rptObj.SCA_Cst += obj.SCA_Cst;
                            rptObj.SCA_QtySld += obj.SCA_QtySld;
                            rptObj.SCA_TtlSlsPrcnt += obj.SCA_TtlSlsPrcnt;
                            rptObj.SCA_CstPrcnt += obj.SCA_CstPrcnt;
                            rptObj.SCA_QtySldPrcnt += obj.SCA_QtySldPrcnt;
                        }
                        rptObj.SCA_TtlSlsPrcnt = Math.Round(rptObj.SCA_TtlSlsPrcnt, 0);
                        rptObj.SCA_CstPrcnt = Math.Round(rptObj.SCA_CstPrcnt, 0);
                        rptObj.SCA_QtySldPrcnt = Math.Round(rptObj.SCA_QtySldPrcnt, 0);

                        if (rptObj.SCA_TtlSlsPrcnt > 100)
                            rptObj.SCA_TtlSlsPrcnt = 100.00M;
                        if (rptObj.SCA_CstPrcnt > 100)
                            rptObj.SCA_CstPrcnt = 100.00M;
                        if (rptObj.SCA_QtySldPrcnt > 100)
                            rptObj.SCA_QtySldPrcnt = 100.00M;
                        rptObj.ErrorDesc = "0|Success";
                        MainObj.Add(rptObj);
                    }
                }
                else
                {
                    SalesCategoryAnalysis rptObj = new() { ErrorDesc = "-1|No data found" };
                    MainObj.Add(rptObj);
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - getSlsCtgryAnlyssDt", this.GetType().Name);
                MainObj = new List<SalesCategoryAnalysis> { new SalesCategoryAnalysis { ErrorDesc = "-1 | Internal Server Error - getSlsCtgryAnlyssDt" } };
            }

            return MainObj;
        }

        /// <summary>
        /// ADH - 04/24/2024 - To Get Misconfigued irself sensor indexes
        /// </summary>
        /// <param name="Miscnfgobj"></param>
        /// <returns></returns>
        private List<MisconfiguredBar> GtMisconfiguredSensorsLstDtls(string? Miscnfgobj)
        {
            List<MisconfiguredBar> LstMsconObj = new();
            List<MisconfiguredBar> LstFlrdobj = new();
            //MisconfiguredBar mscnfg;
            //List<HHUBarMenu> Lsthhbrmrnu = new();
            //List<MenuLocation> LstMnu = new();
            //NTPS5.BsnsOps.Model.HHUEvents.HHUBarMenu barmenu = new();

            if (Miscnfgobj != null && Miscnfgobj != "0")
            {
                LstMsconObj = JsonConvert.DeserializeObject<List<MisconfiguredBar>>(Miscnfgobj);
                LstFlrdobj = LstMsconObj.GroupBy(x => new { x.shelfName, x.shelfstr }).
                    Select(g => g.First()).ToList();

            }
           return LstFlrdobj;
        }

        // <summary>
        /// ADH - 04/24/2024  - Gets all Active refill status details
        /// CHAI - 04/15/2026 - Changed RefillId from INT to BIGINT
        /// </summary>
        /// <param name="sl"></param>
        /// <returns>
        /// [List<RefillStatusRprt>] - Gets List of Refill status details
        /// </returns>
        public List<RefillStatusRprt> GetRefillStatusReport(RefillStatusRprt rf)
        {
            List<RefillStatusRprt> LstRfl = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            try
            {
                dictionputassvar.Add("bgnt_RefillId", (int)DataTypeId.BigInt);

                strbuild.Append("1" + helper_repository.colsep + rf.RefillId);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.GetRefillStatusReport", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {

                        LstRfl = GtRfllStusData(dst1);
                    }
                    else
                    {
                        LstRfl = new List<RefillStatusRprt> { new RefillStatusRprt { ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() } };
                    }
                }
                else
                {
                    LstRfl = new List<RefillStatusRprt> { new RefillStatusRprt { RefillId = rf.RefillId, ErrorDesc = "-1|No data found" } };
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GetRefillStatusReport", this.GetType().Name);
                LstRfl = new List<RefillStatusRprt> { new RefillStatusRprt { ErrorDesc = helper_repository.strinternalerror + "-GetRefillStatusReport" } };
            }
            return LstRfl;
        }
        /// <summary>
        /// ADH - 04/24/2024 - Gets the list of refill from dataset 
        /// CHAI - 04/15/2026 - Changed RefillId from INT to BIGINT
        /// </summary>
        /// <param name="dst1"></param>
        /// <returns>[List<Refill>] - Get A LstRfl of all Refill info from dataset</returns>
        private List<RefillStatusRprt> GtRfllStusData(DataSet dst1)
        {
            List<RefillStatusRprt> LstRfl = new();
            //DataSet dst;
            //WebAttendantOps wrops = new(_appDflts);
            RefillStatusRprt rfllsprobj= new();
            DataTable dt = dst1.Tables[0].AsEnumerable().GroupBy(r => r.Field<int>("RefillId")).Select(g => g.First()).CopyToDataTable();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                RefillStatusRprt rfllstrprt = new();
                rfllstrprt.RefillId = helper_repository.CheckForDBNull(dt.Rows[i]["RefillId"]) ? Convert.ToInt64(dt.Rows[i]["RefillId"]) : 0;
                rfllstrprt.Refill_RefillerId = helper_repository.CheckForDBNull(dt.Rows[i]["Refill_RefillerId"]) ? Convert.ToInt32(dt.Rows[i]["Refill_RefillerId"]) : 0;
                rfllstrprt.Refill_RefillerName = helper_repository.CheckForDBNull(dt.Rows[i]["User_FirstName"]) ? Convert.ToString(dt.Rows[i]["User_FirstName"]) + " - " + Convert.ToDateTime(dt.Rows[i]["Refill_StartDt"]).ToString("MM/dd/y h:mm tt"): "";
                rfllstrprt.Refill_StartDt = helper_repository.CheckForDBNull(dt.Rows[i]["Refill_StartDt"]) ? Convert.ToDateTime(dt.Rows[i]["Refill_StartDt"]) : helper_repository.datetimedefault();
                rfllstrprt.Refill_EndDt = helper_repository.CheckForDBNull(dt.Rows[i]["Refill_EndDt"]) ? Convert.ToDateTime(dt.Rows[i]["Refill_EndDt"]) : helper_repository.datetimedefault();
                rfllstrprt.Refill_IsActive = helper_repository.CheckForDBNull(dt.Rows[i]["Refill_IsActive"]) ? Convert.ToByte(dt.Rows[i]["Refill_IsActive"]) : (byte)0;
                rfllstrprt.Refill_Elapsed = $"{Math.Floor((DateTime.Now - (helper_repository.CheckForDBNull(dt.Rows[i]["Refill_StartDt"]) ? Convert.ToDateTime(dt.Rows[i]["Refill_StartDt"]) : helper_repository.datetimedefault())).TotalHours)} Hours {(DateTime.Now - (helper_repository.CheckForDBNull(dt.Rows[i]["Refill_StartDt"]) ? Convert.ToDateTime(dt.Rows[i]["Refill_StartDt"]) : helper_repository.datetimedefault())).Minutes} Mins";
                rfllstrprt.Roominfo = getRmRflIf(dst1, rfllstrprt.RefillId);
                rfllstrprt.Refill_Scheduled = rfllstrprt.Roominfo.Count();
                rfllstrprt.Refill_Refilled = rfllstrprt.Roominfo.Where(s => s.RflRm_Refilled == 1).Count();

                rfllsprobj.Refill_Scheduled += rfllstrprt.Refill_Scheduled;
                rfllsprobj.Refill_Refilled += rfllstrprt.Refill_Refilled;
                LstRfl.Add(rfllstrprt);


            }
            rfllsprobj.Refill_RefillerName = "Total";
            LstRfl.Add(rfllsprobj);




            //DataTable dt = dst1.Tables[0].AsEnumerable().GroupBy(r => r.Field<int>("RefillId")).Select(g => g.First()).CopyToDataTable();
            //LstRfl = (from r in dt.AsEnumerable()
            //          select new RefillStatusRprt
            //          {
            //              RefillId = helper_repository.CheckForDBNull(r["RefillId"]) ? Convert.ToInt32(r["RefillId"]) : 0,
            //              Refill_RefillerId = helper_repository.CheckForDBNull(r["Refill_RefillerId"]) ? Convert.ToInt32(r["Refill_RefillerId"]) : 0,
            //              Refill_RefillerName = helper_repository.CheckForDBNull(r["User_FirstName"]) ? Convert.ToString(r["User_FirstName"] + " - " + Convert.ToDateTime(r["Refill_StartDt"]).ToString("MM/dd/y h:mm tt")) : "",
            //              Refill_StartDt = helper_repository.CheckForDBNull(r["Refill_StartDt"]) ? Convert.ToDateTime(r["Refill_StartDt"]) : helper_repository.datetimedefault(),
            //              Refill_IsActive = helper_repository.CheckForDBNull(r["Refill_IsActive"]) ? Convert.ToByte(r["Refill_IsActive"]) : (byte)0,
            //              Refill_Elapsed = $"{Math.Floor((DateTime.Now - (helper_repository.CheckForDBNull(r["Refill_StartDt"]) ? Convert.ToDateTime(r["Refill_StartDt"]) : helper_repository.datetimedefault())).TotalHours)} Hours {(DateTime.Now - (helper_repository.CheckForDBNull(r["Refill_StartDt"]) ? Convert.ToDateTime(r["Refill_StartDt"]) : helper_repository.datetimedefault())).Minutes} Mins",
            //               //Refill_TotalRefilled = dt.Rows.Count()
            //Roominfo = getRmRflIf(dst1, r),
            //              ErrorDesc = "0|Success"
            //          }).ToList();
            //for(RefillStatusRprt obj in )
            //dst = wrops.GetRflDataForWeb();
            // if (dst.Tables.Count > 0)
            // {
            //     if (dst.Tables[0].Rows[0][0].ToString() == "0")
            //     {
            //         rfllstrprt = new();
            //         rfllstrprt.Refill_TotalRefilled = helper_repository.CheckForDBNull(dst.Tables[0].Rows[0][1]) ? Convert.ToInt32(dst.Tables[0].Rows[0][1]) : 0;
            //         rfllstrprt.Refill_Scheduled = helper_repository.CheckForDBNull(dst.Tables[0].Rows[0][2]) ? Convert.ToInt32(dst.Tables[0].Rows[0][2]) : 0;
            //         LstRfl.Add(rfllstrprt);
            //     }
            // }




                return LstRfl;
        }
        /// <summary>
        /// ADH - 04/24/2024 - Gets the List of Rooms for a refillid from dataset 
        /// ADH - 06/24/2024-  Added new property AttdntREnt_EndTimeStamp per room
        /// CHAI - 04/15/2026 - Changed RefillId and RflRmID from INT to BIGINT
        /// </summary>
        /// <param name="dst1"></param>
        /// <param name="r"></param>
        /// <returns>[List<Refillroom>] - Get A list of refillrooms info for a refillid from dataset</returns>
        private List<Refillroom> getRmRflIf(DataSet dst1, long refillId)
        {

            List<Refillroom> rd = (from rw in dst1.Tables[0].AsEnumerable()
                                   where rw.Field<int>("RefillId") == Convert.ToInt64(refillId)
                                   select new Refillroom
                                   {
                                       RflRm_RoomID = helper_repository.CheckForDBNull(rw["RoomID"]) ? Convert.ToInt32(rw["RoomID"]) : 0,
                                       Room_Number = helper_repository.CheckForDBNull(rw["Room_Number"]) ? Convert.ToString(rw["Room_Number"]) : "",
                                       AttdntREnt_RoomSts = helper_repository.CheckForDBNull(rw["Room_Number"]) ? Convert.ToString(rw["AttdntREnt_RoomSts"]) : "",
                                       AttdntREnt_Reason = helper_repository.CheckForDBNull(rw["AttdntREnt_Reason"]) ? Convert.ToByte(rw["AttdntREnt_Reason"]) : (byte)2,
                                       Bar_refillReason_str
                                        = helper_repository.CheckForDBNull(rw["AttdntREnt_Reason"]) ? ((Convert.ToInt32(rw["AttdntREnt_Reason"]) > 0)
                                                               ?
                                            Enum.GetName(typeof(Reason), (Convert.ToInt32(rw["AttdntREnt_Reason"])))
                                           :
                                                "")
                                            : Reason.NO_REASON.ToString(),
                                       Barid = helper_repository.CheckForDBNull(rw["Barid"]) ? Convert.ToInt32(rw["Barid"]) : 0,
                                       Bar_barId = helper_repository.CheckForDBNull(rw["Bar_barId"]) ? Convert.ToString(rw["Bar_barId"]) : "",
                                       RflRm_Refilled = helper_repository.CheckForDBNull(rw["RmRfld"]) ? Convert.ToInt32(rw["RmRfld"]) : 0,
                                       RRfDt_Id = helper_repository.CheckForDBNull(rw["RRfDt_Id"]) ? Convert.ToInt64(rw["RRfDt_Id"]) : 0,
                                       RRfDt_Status = helper_repository.CheckForDBNull(rw["RRfDt_Status"]) ? Convert.ToByte(rw["RRfDt_Status"]) : (byte)2,
                                       RRfDt_Reason = helper_repository.CheckForDBNull(rw["RRfDt_Reason"]) ? Convert.ToByte(rw["RRfDt_Reason"]) : (byte)2,
                                       RRfDt_IsConfirmed = helper_repository.CheckForDBNull(rw["RRfDt_IsConfirmed"]) ? Convert.ToByte(rw["RRfDt_IsConfirmed"]) : (byte)2,
                                       AttdntREnt_EndTimeStamp = helper_repository.CheckForDBNull(rw["AttdntREnt_EndTimeStamp"]) ? Convert.ToDateTime(rw["AttdntREnt_EndTimeStamp"]) : helper_repository.datetimedefault(),
                                       RRfDt_LastSale = helper_repository.CheckForDBNull(rw["RRfDt_LastSale"]) ? Convert.ToInt32(rw["RRfDt_LastSale"]) : 0
                                   }).ToList();
            return rd;
        }

        /// <summary>
        /// ADH - 04/24/2024 - Gets the List of Rooms New Tech Report Details
        /// </summary>
        /// <param name="nwtchrprt"></param>
        /// <returns>[List<NwTchReport>] - Get A List of New Tech Report Details </returns>
        //public List<NwTchReport> GtNewTechRprt(NwTchReport nwtchrprt)
        //{
        //    List<NwTchReport> LstNwTchRprtObj = new();
        //    MySqlCommand cmddb = new();
        //    Dictionary<string, int> dictionputassvar = new();
        //    StringBuilder strbuild = new();
        //    DataSet dst1 = new();
        //    S5NTPDBMngt db1 = new(_appDflts);
        //    try
        //    {
        //        dictionputassvar.Add("lt_Rooms", (int)DataTypeId.LongText);

        //        strbuild.Append("1" + helper_repository.colsep + nwtchrprt.NwTch_RoomIDs);

        //        cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());
        //        dst1 = db1.DBTransact("S5NTP.GetNwTchReport", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

        //        if (dst1.Tables[0].Rows.Count > 0)
        //        {
        //            if (dst1.Tables[0].Rows[0][0].ToString() == "0")
        //            {
        //                LstNwTchRprtObj = GtNwTchReportDtls(dst1);
        //            }
        //            else
        //            {
        //                LstNwTchRprtObj = new List<NwTchReport> { new NwTchReport { ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() } };

        //            }
        //        }
        //        else
        //        {
        //            LstNwTchRprtObj = LstNwTchRprtObj = new List<NwTchReport> { new NwTchReport { ErrorDesc = "-1|No data found" } };
        //        }
        //    }
        //    catch (Exception execp)
        //    {
        //        S5NTPErrorPublisher ErrorPublish = new(_appDflts);
        //        DataSet dstDB = new();
        //        dstDB = ErrorPublish.ErrorPublish(execp, "Internal Server Error - GtNewTechRprt", this.GetType().Name);
        //        LstNwTchRprtObj = new List<NwTchReport> { new NwTchReport { ErrorDesc = "-1 | Internal Server Error - GtNewTechRprt" } };
        //    }

        //    return LstNwTchRprtObj;
        //}


        /// <summary>
        /// CHAI - 10/15/2025 - Gets the List of Rooms and New Tech Report Details
        public List<NwTchReport> GtNewTechRprt(NwTchReport nwtchrprt)
        {
            List<NwTchReport> LstNwTchRprtObj = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            try
            {
                dictionputassvar.Add("lt_Rooms", (int)DataTypeId.LongText);

                strbuild.Append("1" + helper_repository.colsep + nwtchrprt.NwTch_RoomIDs);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());
                dst1 = db1.DBTransact("S5NTP.GetNewTechReport", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        LstNwTchRprtObj = GtNwTchReportDtls(dst1);
                    }
                    else
                    {
                        LstNwTchRprtObj = new List<NwTchReport> { new NwTchReport { ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() } };

                    }
                }
                else
                {
                    LstNwTchRprtObj = LstNwTchRprtObj = new List<NwTchReport> { new NwTchReport { ErrorDesc = "-1|No data found" } };
                }
            }
            catch (Exception execp)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(execp, "Internal Server Error - GtNewTechRprt", this.GetType().Name);
                LstNwTchRprtObj = new List<NwTchReport> { new NwTchReport { ErrorDesc = "-1 | Internal Server Error - GtNewTechRprt" } };
            }

            return LstNwTchRprtObj;
        }

        /// <summary>
        /// ADH - 04/24/2024 - Gets the List of Rooms New Tech Report Details
        /// KRTK - 01/27/2025 - Added BarIP
        /// KRTK - 02/19/2025 - Picking MAC from barphypluginzigbee table
        /// KRTK - 03/10/2025 - Picking BarPhyZig_IpAddr for Zigbee networks
        /// KRTK - 03/13/2025 - Added BarVer_SysVer, BarVer_PC503Ver
        /// KRTK - 03/24/2025 - Fixed issue with BarIP not being picked for Zigbee 
        /// </summary>
        /// <param name="dst1"></param>
        /// <returns>[List<NwTchReport>] - Get A List of New Tech Report Details </returns>
        //private List<NwTchReport> GtNwTchReportDtls(DataSet dst1)
        //{
        //    List<NwTchReport> LstNwTchRprtObj = new();
        //    try
        //    {
        //        for (int row = 0; row < dst1.Tables[0].Rows.Count; row++)
        //        {
        //            NwTchReport rptObj = new();
        //            rptObj.NwTch_RoomID = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[row]["roombar_RoomId"]) ? Convert.ToInt32(dst1.Tables[0].Rows[row]["roombar_RoomId"]) : 0;
        //            rptObj.NWTch_Room_Number = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[row]["Room_Number"]) ? Convert.ToString(dst1.Tables[0].Rows[row]["Room_Number"]) : "";
        //            rptObj.NwTch_Bar_barId = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[row]["Bar_barId"]) ? Convert.ToString(dst1.Tables[0].Rows[row]["Bar_barId"]) : "";
        //            rptObj.NWTch_RmBar_Sts_str = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[row]["RmBar_Sts"]) ? ((Stage)Convert.ToByte(dst1.Tables[0].Rows[row]["RmBar_Sts"])).ToString() : Stage.DEFAULT.ToString();
        //            rptObj.NwTch_BarPhyWip_MacAddr = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[row]["BarPhyWip_MacAddr"]) ? Convert.ToString(dst1.Tables[0].Rows[row]["BarPhyWip_MacAddr"]) : "";
        //            rptObj.NwTch_BarPhyXp_MacAddr = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[row]["BarPhyXp_MacAddr"]) ? Convert.ToString(dst1.Tables[0].Rows[row]["BarPhyXp_MacAddr"]) : "";
        //            rptObj.NwTch_BarPhyZig_MacAddr = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[row]["BarPhyZig_MacAddr"]) ? Convert.ToString(dst1.Tables[0].Rows[row]["BarPhyZig_MacAddr"]) : "";
        //            rptObj.NWTch_BarPhyBle_BleAddr = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[row]["BarPhyBle_BleAddr"]) ? Convert.ToString(dst1.Tables[0].Rows[row]["BarPhyBle_BleAddr"]) : "";
        //            rptObj.NWTch_BarIp = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[row]["Bar_ipAddress"]) ? Convert.ToString(dst1.Tables[0].Rows[row]["Bar_ipAddress"]) : "";
        //            rptObj.NWTch_ZigbeeIp = rptObj.NWTch_BarIp;
        //            rptObj.NWTch_BarIp = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[row]["BarPhyZig_IpAddr"]) ? Convert.ToString(dst1.Tables[0].Rows[row]["BarPhyZig_IpAddr"]) : rptObj.NWTch_BarIp;
        //            rptObj.BarVer_SysVer = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[row]["BarVer_SysVer"]) ? Convert.ToString(dst1.Tables[0].Rows[row]["BarVer_SysVer"]) : "0.0.0";
        //            rptObj.BarVer_PC503Ver = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[row]["BarVer_PC503Ver"]) ? Convert.ToString(dst1.Tables[0].Rows[row]["BarVer_PC503Ver"]) : "0.0";
        //            rptObj.ErrorDesc = "0|Success";

        //            LstNwTchRprtObj.Add(rptObj);
        //        }
        //    }
        //    catch (Exception execp)
        //    {
        //        S5NTPErrorPublisher ErrorPublish = new(_appDflts);
        //        DataSet dstDB = new();
        //        dstDB = ErrorPublish.ErrorPublish(execp, "Internal Server Error - GtNwTchReportDtls", this.GetType().Name);
        //        LstNwTchRprtObj = new List<NwTchReport> { new NwTchReport { ErrorDesc = "-1 | Internal Server Error - GtNwTchReportDtls" } };
        //    }
        //    return LstNwTchRprtObj;
        //}




        /// <summary>
        /// CHAI - 10/15/2025 - Gets the List of Rooms and New Tech Report Details from dataset
        /// </summary>
        /// <returns>[List<NewTechReport>] - Gets the List of Rooms and New Tech Report Details from dataset</returns>
        private List<NwTchReport> GtNwTchReportDtls(DataSet dst1)
        {
            List<NwTchReport> LstNwTchRprtObj = new();
            try
            {
                if (dst1 != null && dst1.Tables.Count > 0)
                {
                    //DataRow row = dst1.Tables[0].Rows[0];
                    DataTable dt = dst1.Tables[0].AsEnumerable().GroupBy(r => r.Field<Int32>("Barid")).Select(g => g.First()).CopyToDataTable();
                    for (int row = 0; row < dt.Rows.Count; row++)
                    {

                        NwTchReport rptObj = new();
                        rptObj.NwTch_RoomID = helper_repository.CheckForDBNull(dt.Rows[row]["roombar_RoomId"]) ? Convert.ToInt32(dt.Rows[row]["roombar_RoomId"]) : 0;
                        rptObj.NwTch_Room_Number = helper_repository.CheckForDBNull(dt.Rows[row]["Room_Number"]) ? Convert.ToString(dt.Rows[row]["Room_Number"]) : "";
                        rptObj.NwTch_Bar_barId = helper_repository.CheckForDBNull(dt.Rows[row]["Bar_barId"]) ? Convert.ToString(dt.Rows[row]["Bar_barId"]) : "";
                        rptObj.NwTch_RmBar_Sts_str = helper_repository.CheckForDBNull(dt.Rows[row]["RmBar_Sts"]) ? ((Stage)Convert.ToByte(dt.Rows[row]["RmBar_Sts"])).ToString() : Stage.DEFAULT.ToString();
                        rptObj.NwTch_BarPhyWip_MacAddr = helper_repository.CheckForDBNull(dt.Rows[row]["BarPhyWip_MacAddr"]) ? Convert.ToString(dt.Rows[row]["BarPhyWip_MacAddr"]) : "";
                        rptObj.NwTch_BarPhyXp_MacAddr = helper_repository.CheckForDBNull(dt.Rows[row]["BarPhyXp_MacAddr"]) ? Convert.ToString(dt.Rows[row]["BarPhyXp_MacAddr"]) : "";
                        rptObj.NwTch_BarPhyZig_MacAddr = helper_repository.CheckForDBNull(dt.Rows[row]["BarPhyZig_MacAddr"]) ? Convert.ToString(dt.Rows[row]["BarPhyZig_MacAddr"]) : "";
                        rptObj.NwTch_BarPhyBle_BleAddr = helper_repository.CheckForDBNull(dt.Rows[row]["BarPhyBle_BleAddr"]) ? Convert.ToString(dt.Rows[row]["BarPhyBle_BleAddr"]) : "";
                        rptObj.NwTch_BarIp = helper_repository.CheckForDBNull(dt.Rows[row]["Bar_ipAddress"]) ? Convert.ToString(dt.Rows[row]["Bar_ipAddress"]) : "";
                        rptObj.NwTch_ZigbeeIp = helper_repository.CheckForDBNull(dt.Rows[row]["EdgeRouterIP"]) ? Convert.ToString(dt.Rows[row]["EdgeRouterIP"]) : "";
                        rptObj.NwTch_BarVer_SysVer = helper_repository.CheckForDBNull(dt.Rows[row]["BarVer_SysVer"]) ? Convert.ToString(dt.Rows[row]["BarVer_SysVer"]) : "0.0.0";
                        rptObj.NwTch_BarVer_PC503Ver = helper_repository.CheckForDBNull(dt.Rows[row]["BarVer_PC503Ver"]) ? Convert.ToString(dt.Rows[row]["BarVer_PC503Ver"]) : "0.0";
                        rptObj.NwTch_Bar_model = helper_repository.CheckForDBNull(dt.Rows[row]["Bar_model"]) ? Convert.ToString(dt.Rows[row]["Bar_model"]) : "";
                        rptObj.NwTch_RmPms_Sts = helper_repository.CheckForDBNull(dt.Rows[row]["RmPms_Sts"]) ? Convert.ToByte(dt.Rows[row]["RmPms_Sts"]) : (byte)2;
                        rptObj.NwTch_BarPhyDr_LockState = helper_repository.CheckForDBNull(dt.Rows[row]["BarPhyDr_LockState"]) ? Convert.ToByte(dt.Rows[row]["BarPhyDr_LockState"]) : (byte)2;
                        rptObj.NwTch_BarPhyZig_PrtnrNakCnt = helper_repository.CheckForDBNull(dt.Rows[row]["BarPhyZig_PrtnrNakCnt"]) ? Convert.ToInt32(dt.Rows[row]["BarPhyZig_PrtnrNakCnt"]) : 0;
                        rptObj.NwTch_BarPhyZig_PrtnrRbtCnt = helper_repository.CheckForDBNull(dt.Rows[row]["BarPhyZig_PrtnrRbtCnt"]) ? Convert.ToInt32(dt.Rows[row]["BarPhyZig_PrtnrRbtCnt"]) : 0;
                        rptObj.NwTch_BarPhyZig_LinkState = helper_repository.CheckForDBNull(dt.Rows[row]["BarPhyZig_LinkState"]) ? Convert.ToString(dt.Rows[row]["BarPhyZig_LinkState"]) : "Up";
                        rptObj.NwTch_Comm_fail = helper_repository.CheckForDBNull(dt.Rows[row]["Comm_fail"]) ? Convert.ToString(dt.Rows[row]["Comm_fail"]) : "Online";
                        rptObj.NwTch_Misconfig = helper_repository.CheckForDBNull(dt.Rows[row]["Misconfig"]) ? Convert.ToString(dt.Rows[row]["Misconfig"]) : "No";
                        rptObj.NwTch_Online_Prct = helper_repository.CheckForDBNull(dt.Rows[row]["Online_Prct"]) ? Convert.ToDecimal(dt.Rows[row]["Online_Prct"]) : 0;
                        List<BarStatusLookup> temp = GtBarStatusLookupInfo(ref dst1, rptObj.NwTch_Bar_barId);

                        foreach(BarStatusLookup bsts in temp)
                        {
                            MapToBarStatus(ref rptObj, bsts);
                        }

                        rptObj.ErrorDesc = "0|Success";
                        LstNwTchRprtObj.Add(rptObj);
                    }
                }
                else
                {
                    LstNwTchRprtObj.Add(new NwTchReport { ErrorDesc = "-1|No Data Found" });
                }
            }
            catch (Exception execp)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = ErrorPublish.ErrorPublish(execp, "Internal Server Error - GtNwTchReportDtls", this.GetType().Name);
                LstNwTchRprtObj = new List<NwTchReport> { new NwTchReport { ErrorDesc = "-1 | Internal Server Error - GtNwTchReportDtls" } };
            }
            return LstNwTchRprtObj;
        }

        /// <summary>
        /// CHAI - 10/15/2025 - This retrives multiple status records with respect to a particular barid 
        /// CHAI - 10/16/2025 - Changes the chronogical order of case statements to barstatuslkup (BSLKID)
        /// </summary>
        /// <param name="dst1"></param>
        /// <param name="Bar_BarId"></param>
        /// <returns></returns>
        private List<BarStatusLookup> GtBarStatusLookupInfo(ref DataSet dst1, string Bar_BarId)
        {

            List<BarStatusLookup> rd = (from rw in dst1.Tables[0].AsEnumerable()
                                        where rw.Field<string>("Bar_barId") == Bar_BarId
                                        select new BarStatusLookup
                                        {
                                            BS_BSLKID = helper_repository.CheckForDBNull(rw["BS_BSLKID"]) ? Convert.ToInt32(rw["BS_BSLKID"]) : 0,
                                            BSLK_Prpty = helper_repository.CheckForDBNull(rw["BSLK_Prpty"]) ? Convert.ToString(rw["BSLK_Prpty"]) : "",
                                            BS_Value = helper_repository.CheckForDBNull(rw["BS_Value"]) ? Convert.ToInt64(rw["BS_Value"]) : 0,
                                            BSLK_Units = helper_repository.CheckForDBNull(rw["BSLK_Unts"]) ? Convert.ToString(rw["BSLK_Unts"]) : ""

                                        }).ToList();

            if (rd.Count == 1 && rd[0].BSLK_Prpty == "")
                return new List<BarStatusLookup>();

            return rd;
        }

        /// <summary>
        /// CHAI - 10/15/2025 - Here all the listed properties are been mapped to barstatuslookup
        /// CHAI - 11/14/2025 - converting BLSK_ID having units as bytes to kb , seconds to days and bits/sec to Mbps. BSLK_Units are not been passed in the API 
        /// </summary>
        /// <param name="ntr"></param>
        /// <param name="bts"></param>
        private void MapToBarStatus(ref NwTchReport ntr, BarStatusLookup bts)
        {
            if (ntr.NwTch_Bar_Status is null)
            {
                ntr.NwTch_Bar_Status = new();

            }
            string GetFormattedValue(BarStatusLookup item)
            {
                // Converting if its in bytes
                if (item.BSLK_Units.Equals("Bytes", StringComparison.OrdinalIgnoreCase))
                {
                    // Convert BS_Value to string 
                    string valueStr = item.BS_Value.ToString();
                    if (double.TryParse(valueStr, out double bytes))
                    {
                        double kbValue = bytes / 1000;                                  // 1KB = 1000 bytes
                        return $"{Math.Round(kbValue, 2)}";                            // rounding of to two decimal points
                    }
                    else
                        return valueStr;
                }

                //Converting if its in seconds
                else if (item.BSLK_Units.Equals("seconds", StringComparison.OrdinalIgnoreCase))
                {
                    string valueStr = item.BS_Value.ToString();
                    if (double.TryParse(valueStr, out double seconds))
                    {
                        double days = seconds / 86400;                                                   // 1 day = 86400 seconds
                        int roundedDays = (int)Math.Round(days, MidpointRounding.AwayFromZero);          // rounding off the decimal values

                        return roundedDays.ToString();
                    }
                    else
                    {
                        return valueStr;
                    }

                }

                //converting if its in bits/sec
                else if (item.BSLK_Units.Equals("bits/sec", StringComparison.OrdinalIgnoreCase))
                {
                    // Convert BS_Value to string 
                    string valueStr = item.BS_Value.ToString();
                    if (double.TryParse(valueStr, out double bits))
                    {
                        double Mbps = bits / 1000000;                          // 1 Mbps= 1000000 bits/second
                        return $"{Math.Round(Mbps, 2)}";                      // rounding of to two decimal points
                    }
                    else
                        return valueStr;
                }

                return item.BS_Value.ToString();
            }

            switch (bts.BS_BSLKID)
            {
                case 1:
                    ntr.NwTch_Bar_Status.WiFiRSSILevel = GetFormattedValue(bts);
                    break;
                case 2:
                    ntr.NwTch_Bar_Status.WiFiNoiseLevel = GetFormattedValue(bts);
                    break;
                case 3:
                    ntr.NwTch_Bar_Status.WiFiBitRate = GetFormattedValue(bts);
                    break;
                case 4:
                    ntr.NwTch_Bar_Status.WiFiChannelFrequency = GetFormattedValue(bts);
                    break;
                case 5:
                    ntr.NwTch_Bar_Status.WiFiLinkStatus = GetFormattedValue(bts);
                    break;
                case 6:
                    ntr.NwTch_Bar_Status.EthernetLinkState = GetFormattedValue(bts);
                    break;
                case 16:
                    ntr.NwTch_Bar_Status.GipRxByteCount = GetFormattedValue(bts);
                    break;
                case 17:
                    ntr.NwTch_Bar_Status.GipTxByteCount = GetFormattedValue(bts);
                    break;
                case 18:
                    ntr.NwTch_Bar_Status.GipRxMsgCount = GetFormattedValue(bts);
                    break;
                case 19:
                    ntr.NwTch_Bar_Status.GipTxMsgCount = GetFormattedValue(bts);
                    break;
                case 20:
                    ntr.NwTch_Bar_Status.GipRxBccFailureCnt = GetFormattedValue(bts);
                    break;
                case 21:
                    ntr.NwTch_Bar_Status.GipRxTimeoutCount = GetFormattedValue(bts);
                    break;
                case 22:
                    ntr.NwTch_Bar_Status.GipRxStubCount = GetFormattedValue(bts);
                    break;
                case 23:
                    ntr.NwTch_Bar_Status.GipXferTimeoutCnt = GetFormattedValue(bts);
                    break;
                case 24:
                    ntr.NwTch_Bar_Status.GipXferRetryCount = GetFormattedValue(bts);
                    break;
                case 25:
                    ntr.NwTch_Bar_Status.GipXferRetryFailCnt = GetFormattedValue(bts);
                    break;
                case 26:
                    ntr.NwTch_Bar_Status.TotalEventCount = GetFormattedValue(bts);
                    break;
                case 27:
                    ntr.NwTch_Bar_Status.LostEventCount = GetFormattedValue(bts);
                    break;
                case 28:
                    ntr.NwTch_Bar_Status.CurrentEventCount = GetFormattedValue(bts);
                    break;
                case 32:
                    ntr.NwTch_Bar_Status.CpuUpTime = GetFormattedValue(bts);
                    break;
                case 33:
                    ntr.NwTch_Bar_Status.CpuLoad = GetFormattedValue(bts);
                    break;
                case 34:
                    ntr.NwTch_Bar_Status.CpuDieTemperature = GetFormattedValue(bts);
                    break;
                case 35:
                    ntr.NwTch_Bar_Status.RamTotal = GetFormattedValue(bts);
                    break;
                case 36:
                    ntr.NwTch_Bar_Status.RamUsed = GetFormattedValue(bts);
                    break;
                case 37:
                    ntr.NwTch_Bar_Status.FrSpcOnRtPrttn = GetFormattedValue(bts);
                    break;
                case 38:
                    ntr.NwTch_Bar_Status.FrSpcOnMdaCnfPrttn = GetFormattedValue(bts);
                    break;
                case 39:
                    ntr.NwTch_Bar_Status.FrSpcOnMdaDtPrttn = GetFormattedValue(bts);
                    break;
                case 48:
                    ntr.NwTch_Bar_Status.ColdBootCount = GetFormattedValue(bts);
                    break;
                case 49:
                    ntr.NwTch_Bar_Status.WarmBootCount = GetFormattedValue(bts);
                    break;
                case 50:
                    ntr.NwTch_Bar_Status.WatchdogBiteCnt = GetFormattedValue(bts);
                    break;
                

            }

        }
    }
}