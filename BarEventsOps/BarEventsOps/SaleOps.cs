using MySql.Data.MySqlClient;
using NTPS5.BsnsOps.Model;
using NTPS5.BsnsOps.Model.Events;
using S5NTP.DBManagement;
using S5NTP.ErrorPublisher;
using S5NTP.MySQLCmdPrms;
using S5NTP.ResourcesBsnsOps;
using System.Data;
using System.Text;
using System.Threading.Channels;

namespace NTPS5.BsnsOps.BarEventsOps
{
    public class SaleOps : MySQLCmdRet
    {
        private ApplicationDefaults _appDflts;
        public SaleOps(ApplicationDefaults applicationDefaults)
        {
            _appDflts = applicationDefaults;
        }

        /// <summary>
        /// SMR -- 12/12/2022 -- Save sale info  
        /// RD --- 08/02/2023 -- Update sale info on sending sales to pms
        /// KRTK - 03/13/2024 - [MS-305] - Made changes to get McsChk for inserted sale
        /// CHAI - 04/15/2026 - Changed SaleId from INT to BIGINT
        /// </summary>
        /// <param name="mn">BarMenu</param>
        /// <returns>
        /// ComretValues - Success(ID) fail(-1/-3)
        /// </returns>
        public Comretvalues SaveSaleDetails(Sale mn)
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
                dictionputassvar.Add("bgnt_SaleId", (int)DataTypeId.BigInt);
                if (mn.Sale_UpdtType == "New")
                {
                    dictionputassvar.Add("int_Sale_BarId", (int)DataTypeId.Int);
                    dictionputassvar.Add("int_Sale_RoomId", (int)DataTypeId.Int);
                    dictionputassvar.Add("int_Sale_PrdId", (int)DataTypeId.Int);
                    dictionputassvar.Add("int_Sale_ProductCategoryID", (int)DataTypeId.Int);
                    dictionputassvar.Add("int_Sale_SalesCategoryID", (int)DataTypeId.Int);
                    dictionputassvar.Add("int_Sale_TransactnId", (int)DataTypeId.Int);
                    dictionputassvar.Add("int_Sale_Prd_ItemNo", (int)DataTypeId.Int);
                    dictionputassvar.Add("int_Sale_Prd_ProductId", (int)DataTypeId.Int);
                    dictionputassvar.Add("var_Sale_SaleType", (int)DataTypeId.VarChar);
                    dictionputassvar.Add("dec_Sale_HtlCst", (int)DataTypeId.Decimal);
                    dictionputassvar.Add("dec_Sale_CstmrSlsPrc", (int)DataTypeId.Decimal);
                    dictionputassvar.Add("dec_Sale_HpyHrPrc", (int)DataTypeId.Decimal);
                    dictionputassvar.Add("int_Sale_QtySold", (int)DataTypeId.Int);
                    dictionputassvar.Add("dec_Sale_SrvcChrgTax", (int)DataTypeId.Decimal);
                    dictionputassvar.Add("dec_Sale_SrvcChrgPrctg", (int)DataTypeId.Decimal);
                    dictionputassvar.Add("dec_Sale_TaxPercentage_Prcntg", (int)DataTypeId.Decimal);
                    dictionputassvar.Add("dec_Sale_ExtendedPrice", (int)DataTypeId.Decimal);
                    dictionputassvar.Add("dec_Sale_LineTotal", (int)DataTypeId.Decimal);
                    dictionputassvar.Add("int_Sale_McsCheck", (int)DataTypeId.Int);
                    dictionputassvar.Add("ty_Sale_UsedHHPrice", (int)DataTypeId.TinyInt);
                    dictionputassvar.Add("var_Sale_Status", (int)DataTypeId.VarChar);
                    dictionputassvar.Add("var_Sale_User", (int)DataTypeId.VarChar);
                    dictionputassvar.Add("dt_Sale_SaleTimeStamp", (int)DataTypeId.DateTime);
                    dictionputassvar.Add("dt_Sale_PstPmsDt", (int)DataTypeId.DateTime);
                    dictionputassvar.Add("dt_Sale_VoidDt", (int)DataTypeId.DateTime);
                    dictionputassvar.Add("dt_Sale_StsChngdDt", (int)DataTypeId.DateTime);
                    dictionputassvar.Add("var_Sale_ChkSts", (int)DataTypeId.VarChar);
                    dictionputassvar.Add("var_Sale_RmAccNum", (int)DataTypeId.VarChar);
                    dictionputassvar.Add("int_BarModelID", (int)DataTypeId.Int);
                    dictionputassvar.Add("int_PosX", (int)DataTypeId.Int);
                    dictionputassvar.Add("int_PosY", (int)DataTypeId.Int);
                    dictionputassvar.Add("var_ShelfName", (int)DataTypeId.VarChar);
                    dictionputassvar.Add("ty_Sale_OcclusionByte", (int)DataTypeId.TinyInt);
                    //dictionputassvar.Add("ty_SaleInsVal", (int)DataTypeId.TinyInt);

                    strbuild.Append("1" + helper_repository.colsep + mn.SaleId + helper_repository.colsep);
                    strbuild.Append("2" + helper_repository.colsep + mn.Sale_BarId + helper_repository.colsep);
                    strbuild.Append("3" + helper_repository.colsep + mn.Sale_RoomId + helper_repository.colsep);
                    strbuild.Append("4" + helper_repository.colsep + mn.Sale_PrdId + helper_repository.colsep);
                    strbuild.Append("5" + helper_repository.colsep + (mn.Sale_ProductCategoryID) + helper_repository.colsep);
                    //strbuild.Append("5" + helper_repository.colsep + (mn.Sale_ProductCategoryID > 0 ? mn.Sale_ProductCategoryID : null) + helper_repository.colsep);
                    strbuild.Append("6" + helper_repository.colsep + mn.Sale_SalesCategoryID + helper_repository.colsep);
                    strbuild.Append("7" + helper_repository.colsep + mn.Sale_TransactnId + helper_repository.colsep);
                    strbuild.Append("8" + helper_repository.colsep + mn.Sale_Prd_ItemNo + helper_repository.colsep);
                    strbuild.Append("9" + helper_repository.colsep + mn.Sale_Prd_ProductId + helper_repository.colsep);
                    strbuild.Append("10" + helper_repository.colsep + mn.Sale_SaleType + helper_repository.colsep);
                    strbuild.Append("11" + helper_repository.colsep + mn.Sale_HtlCst + helper_repository.colsep);
                    strbuild.Append("12" + helper_repository.colsep + mn.Sale_CstmrSlsPrc + helper_repository.colsep);
                    strbuild.Append("13" + helper_repository.colsep + mn.Sale_HpyHrPrc + helper_repository.colsep);
                    strbuild.Append("14" + helper_repository.colsep + mn.Sale_QtySold + helper_repository.colsep);
                    strbuild.Append("15" + helper_repository.colsep + mn.SlsCtgryTx_SrcvChrgTax + helper_repository.colsep);
                    strbuild.Append("16" + helper_repository.colsep + mn.SlsCtgryTx_SrcvChrgPrcng + helper_repository.colsep);
                    strbuild.Append("17" + helper_repository.colsep + mn.TaxPercentage_Prcntg + helper_repository.colsep);
                    strbuild.Append("18" + helper_repository.colsep + mn.Sale_ExtendedPrice + helper_repository.colsep);
                    strbuild.Append("19" + helper_repository.colsep + mn.Sale_LineTotal + helper_repository.colsep);
                    strbuild.Append("20" + helper_repository.colsep + mn.Sale_McsCheck + helper_repository.colsep);
                    strbuild.Append("21" + helper_repository.colsep + mn.Sale_UsedHHPrice + helper_repository.colsep);
                    strbuild.Append("22" + helper_repository.colsep + mn.Sale_Status + helper_repository.colsep);
                    strbuild.Append("23" + helper_repository.colsep + mn.Sale_User + helper_repository.colsep);
                    strbuild.Append("24" + helper_repository.colsep + mn.Sale_SaleTimeStamp + helper_repository.colsep); 
                    
                    //New Properties
                    strbuild.Append("25" + helper_repository.colsep + mn.Sale_PstPmsDt + helper_repository.colsep);
                    strbuild.Append("26" + helper_repository.colsep + mn.Sale_VoidDt + helper_repository.colsep);
                    strbuild.Append("27" + helper_repository.colsep + mn.Sale_StsChngdDt + helper_repository.colsep);
                    strbuild.Append("28" + helper_repository.colsep + mn.Sale_ChkSts + helper_repository.colsep);
                    //strbuild.Append("29" + helper_repository.colsep + 0 + helper_repository.colsep);
                    strbuild.Append("29" + helper_repository.colsep + mn.Sale_RmAccNum + helper_repository.colsep); 
                    strbuild.Append("30" + helper_repository.colsep + mn.BarModelID + helper_repository.colsep); 
                    strbuild.Append("31" + helper_repository.colsep + mn.BarLoc_PositionX + helper_repository.colsep); 
                    strbuild.Append("32" + helper_repository.colsep + mn.BarLoc_PositionY + helper_repository.colsep ); 
                    strbuild.Append("33" + helper_repository.colsep + mn.BarLoc_ShelfName + helper_repository.colsep); 
                    strbuild.Append("34" + helper_repository.colsep + mn.Sale_OcclusionByte );
                    
                  
                    //strbuild.Append("35" + helper_repository.colsep + 0);

                    cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());
                    //cmddb.Parameters["@ty_SaleInsVal"].Value = "@SaleInsVal";

                    dst1 = db1.DBTransact("S5NTP.Sale_Save", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
                }
                else if (mn.Sale_UpdtType == "CheckSts")
                {
                    dictionputassvar.Add("var_CheckSts", (int)DataTypeId.VarChar);

                    strbuild.Append("1" + helper_repository.colsep + mn.SaleId + helper_repository.colsep);
                    strbuild.Append("2" + helper_repository.colsep + mn.Sale_ChkSts);
                    cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());
                    dst1 = db1.DBTransact("S5NTP.SaleCheckSts_Update", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
                }
                else if(mn.Sale_UpdtType == "SaleSts")
                {
                    dictionputassvar.Add("var_SaleSts", (int)DataTypeId.VarChar);
                    dictionputassvar.Add("ty_OcclusnByte", (int)DataTypeId.TinyInt);

                    strbuild.Append("1" + helper_repository.colsep + mn.SaleId + helper_repository.colsep);
                    strbuild.Append("2" + helper_repository.colsep + mn.Sale_Status + helper_repository.colsep);
                    strbuild.Append("3" + helper_repository.colsep + mn.Sale_OcclusionByte);
                    cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());
                    dst1 = db1.DBTransact("S5NTP.SaleStatus_Update", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
                }
                else                    
                {
                    dictionputassvar.Add("tyint_pmssts", (int)DataTypeId.TinyInt);

                    strbuild.Append("1" + helper_repository.colsep + mn.SaleId + helper_repository.colsep);
                    strbuild.Append("2" + helper_repository.colsep + mn.Sale_PmsStatus);
                    cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());
                    dst1 = db1.DBTransact("S5NTP.SalePMSSts_Update", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
                }
                
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (Convert.ToInt32(dst1.Tables[0].Rows[0][0].ToString()) > 0)
                    {
                        // KRTK - 03/13/2024 - [MS-305] - Made changes to get McsChk for inserted sale
                        if (mn.Sale_UpdtType == "New")
                            cmrt = new Comretvalues { Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() + "|" + dst1.Tables[0].Rows[0][2].ToString() };
                        else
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
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- SaveSaleDetails", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- SaveSaleDetails" };
            }
            return cmrt;
        }

        /// <summary>
        /// SMR - 19/12/2022 - Gets all of sales records
        /// Can be used to get a single record by ID later if needed
        /// CHAI - 04/15/2026 - Changed SaleId from INT to BIGINT
        /// </summary>
        /// <param name="sl"></param>
        /// <returns>
        /// List<Sale> -- List of all sale records
        /// </returns>
        public List<Sale> GetSaleData(Sale sl)
        {
            List<Sale> LstSl = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);

            try
            {
                dictionputassvar.Add("bgnt_SaleId", (int)DataTypeId.BigInt);

                strbuild.Append("1" + helper_repository.colsep + sl.SaleId);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.Get_SaleForPms", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {

                        LstSl = GetSaleDt(dst1);
                    }
                    else
                    {
                        LstSl = new List<Sale> { new Sale { ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() } };
                    }
                }
                else
                {
                    LstSl = new List<Sale> { new Sale { SaleId = sl.SaleId, ErrorDesc = "-1|No data found" } };
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GetSaleData", this.GetType().Name);
                LstSl = new List<Sale> { new Sale { ErrorDesc = helper_repository.strinternalerror + "- GetSaleData" } };
            }
            return LstSl;
        }


        //CHAI - 04/15/2026 - Changed SaleId from INT to BIGINT
        private List<Sale> GetSaleDt(DataSet dst1)
        {
            List<Sale> LstSl = new();


            for (int i = 0; i < dst1.Tables[0].Rows.Count; i++)
            {
                Sale sl = new();
                sl.SaleId = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["SaleId"]) ? Convert.ToInt64(dst1.Tables[0].Rows[i]["SaleId"]) : 0;
                sl.Sale_BarId = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["Sale_BarId"]) ? Convert.ToInt32(dst1.Tables[0].Rows[i]["Sale_BarId"]) : 0;
                sl.Bar_BarId = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["Bar_BarId"]) ? Convert.ToInt32(dst1.Tables[0].Rows[i]["Bar_BarId"]) : 0;
                sl.Sale_RoomId = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["Sale_RoomId"]) ? Convert.ToInt32(dst1.Tables[0].Rows[i]["Sale_RoomId"]) : 0;
                sl.Room_Number = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["Room_Number"]) ? Convert.ToString(dst1.Tables[0].Rows[i]["Room_Number"]) : "";
                sl.Sale_PrdId = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["Sale_PrdId"]) ? Convert.ToInt32(dst1.Tables[0].Rows[i]["Sale_PrdId"]) : 0;
                sl.Product_Name = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["Prd_Name"]) ? Convert.ToString(dst1.Tables[0].Rows[i]["Prd_Name"]) : "";
                sl.Sale_ProductCategoryID = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["Sale_ProductCategoryID"]) ? Convert.ToInt32(dst1.Tables[0].Rows[i]["Sale_ProductCategoryID"]) : 0;
                sl.ProductCategory_Name = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["ProductCategory_Name"]) ? Convert.ToString(dst1.Tables[0].Rows[i]["ProductCategory_Name"]) : "";
                sl.Sale_SalesCategoryID = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["Sale_SalesCategoryID"]) ? Convert.ToInt32(dst1.Tables[0].Rows[i]["Sale_SalesCategoryID"]) : 0;
                sl.SalesCategory_Name = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["SalesCategory_Name"]) ? Convert.ToString(dst1.Tables[0].Rows[i]["SalesCategory_Name"]) : "";
                sl.Sale_TransactnId = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["Sale_TransactnId"]) ? Convert.ToInt32(dst1.Tables[0].Rows[i]["Sale_TransactnId"]) : 0;
                sl.Sale_Prd_ItemNo = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["Sale_Prd_ItemNo"]) ? Convert.ToInt32(dst1.Tables[0].Rows[i]["Sale_Prd_ItemNo"]) : 0;
                sl.Sale_Prd_ProductId = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["Sale_Prd_ProductId"]) ? Convert.ToInt32(dst1.Tables[0].Rows[i]["Sale_Prd_ProductId"]) : 0;
                sl.Sale_SaleType = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["Sale_SaleType"]) ? Convert.ToString(dst1.Tables[0].Rows[i]["Sale_SaleType"]) : "";
                sl.Sale_HtlCst = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["Sale_HtlCst"]) ? Convert.ToDecimal(dst1.Tables[0].Rows[i]["Sale_HtlCst"]) : 0;
                sl.Sale_CstmrSlsPrc = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["Sale_CstmrSlsPrc"]) ? Convert.ToDecimal(dst1.Tables[0].Rows[i]["Sale_CstmrSlsPrc"]) : 0;
                sl.Sale_HpyHrPrc = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["Sale_HpyHrPrc"]) ? Convert.ToDecimal(dst1.Tables[0].Rows[i]["Sale_HpyHrPrc"]) : 0;
                sl.Sale_QtySold = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["Sale_QtySold"]) ? Convert.ToInt32(dst1.Tables[0].Rows[i]["Sale_QtySold"]) : 0;
                sl.SlsCtgryTx_SrcvChrgTax = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["Sale_SrvcChrgTax"]) ? Convert.ToDecimal(dst1.Tables[0].Rows[i]["Sale_SrvcChrgTax"]) : 0;
                sl.SlsCtgryTx_SrcvChrgPrcng = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["Sale_SrvcChrgPrctg"]) ? Convert.ToDecimal(dst1.Tables[0].Rows[i]["Sale_SrvcChrgPrctg"]) : 0;
                sl.Sale_ExtendedPrice = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["Sale_ExtendedPrice"]) ? Convert.ToDecimal(dst1.Tables[0].Rows[i]["Sale_ExtendedPrice"]) : 0;
                sl.Sale_LineTotal = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["Sale_LineTotal"]) ? Convert.ToDecimal(dst1.Tables[0].Rows[i]["Sale_LineTotal"]) : 0;
                sl.Sale_McsCheck = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["Sale_McsCheck"]) ? Convert.ToInt32(dst1.Tables[0].Rows[i]["Sale_McsCheck"]) : 0;
                sl.Sale_UsedHHPrice = (byte)(helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["Sale_UsedHHPrice"]) ? Convert.ToByte(dst1.Tables[0].Rows[i]["Sale_UsedHHPrice"]) : 0);
                sl.Sale_Status = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["Sale_Status"]) ? Convert.ToString(dst1.Tables[0].Rows[i]["Sale_Status"]) : "";
                // KRTK - 08/07/2024 - Commented as not required
                //sl.Sale_RmAccNum = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["Acc_Num"]) ? Convert.ToString(dst1.Tables[0].Rows[i]["Acc_Num"]) : "";
                sl.Sale_SaleTimeStamp = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["Sale_SaleTimeStamp"]) ? Convert.ToDateTime(dst1.Tables[0].Rows[i]["Sale_SaleTimeStamp"]) : helper_repository.datetimedefault();

                //New Properties
                sl.Sale_PstPmsDt = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["Sale_PstPmsDt"]) ? Convert.ToDateTime(dst1.Tables[0].Rows[i]["Sale_PstPmsDt"]) : helper_repository.datetimedefault();
                sl.Sale_VoidDt = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["Sale_VoidDt"]) ? Convert.ToDateTime(dst1.Tables[0].Rows[i]["Sale_VoidDt"]) : helper_repository.datetimedefault();
                sl.Sale_StsChngdDt = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["Sale_StsChngdDt"]) ? Convert.ToDateTime(dst1.Tables[0].Rows[i]["Sale_StsChngdDt"]) : helper_repository.datetimedefault();
                sl.Sale_ChkSts = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["Sale_ChkSts"])
                                 ?
                                 Convert.ToString(dst1.Tables[0].Rows[i]["Sale_ChkSts"])
                                 :
                                 null;
                sl.Sale_RmAccNum = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["Sale_RmAccNum"]) ? Convert.ToString(dst1.Tables[0].Rows[i]["Sale_RmAccNum"]) : "";

                //SMR - 05/08/2023
                sl.BarLocId = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["Sale_BarLocId"]) ? Convert.ToInt32(dst1.Tables[0].Rows[i]["Sale_BarLocId"]) : 0;
                sl.Sale_OcclusionByte = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["Sale_OcclusionByte"]) ? Convert.ToByte(dst1.Tables[0].Rows[i]["Sale_OcclusionByte"]) : (byte)0;
                sl.SaleCategory_TransactionCode = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["SalesCateogry_Transaction_code"]) ? Convert.ToInt64(dst1.Tables[0].Rows[i]["Transaction_code"]) : 0;
                sl.Prd_ArticleCode = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["Prd_ArticleCode"]) ? Convert.ToInt64(dst1.Tables[0].Rows[i]["Prd_Article_code"]) : 0;
               



                sl.ErrorDesc = "0|Success";

                LstSl.Add(sl);
            }
            // DataTable dt = dst1.Tables[0].AsEnumerable().CopyToDataTable();
            //LstSl = (from r in dt.AsEnumerable()
            //          select new Sale
            //          {
            //              SaleId = helper_repository.CheckForDBNull(r["SaleId"]) ? Convert.ToInt32(r["SaleId"]) : 0,
            //              Sale_BarId = helper_repository.CheckForDBNull(r["Sale_BarId"]) ? Convert.ToInt32(r["Sale_BarId"]) : 0,
            //              Bar_BarId = helper_repository.CheckForDBNull(r["Bar_BarId"]) ? Convert.ToInt32(r["Bar_BarId"]) : 0,
            //              Sale_RoomId = helper_repository.CheckForDBNull(r["Sale_RoomId"]) ? Convert.ToInt32(r["Sale_RoomId"]) : 0,
            //              Room_Number = helper_repository.CheckForDBNull(r["Room_Number"]) ? Convert.ToString(r["Room_Number"]) : "",
            //              Sale_PrdId = helper_repository.CheckForDBNull(r["Sale_PrdId"]) ? Convert.ToInt32(r["Sale_PrdId"]) : 0,
            //              Product_Name = helper_repository.CheckForDBNull(r["Prd_Name"]) ? Convert.ToString(r["Prd_Name"]) : "",
            //              Sale_ProductCategoryID = helper_repository.CheckForDBNull(r["Sale_ProductCategoryID"]) ? Convert.ToInt32(r["Sale_ProductCategoryID"]) : 0,
            //              ProductCategory_Name = helper_repository.CheckForDBNull(r["ProductCategory_Name"]) ? Convert.ToString(r["ProductCategory_Name"]) : "",
            //              Sale_SalesCategoryID = helper_repository.CheckForDBNull(r["Sale_SalesCategoryID"]) ? Convert.ToInt32(r["Sale_SalesCategoryID"]) : 0,
            //              SalesCategory_Name = helper_repository.CheckForDBNull(r["SalesCategory_Name"]) ? Convert.ToString(r["SalesCategory_Name"]) : "",
            //              Sale_TransactnId = helper_repository.CheckForDBNull(r["Sale_TransactnId"]) ? Convert.ToInt32(r["Sale_TransactnId"]) : 0,
            //              Sale_Prd_ItemNo = helper_repository.CheckForDBNull(r["Sale_Prd_ItemNo"]) ? Convert.ToInt32(r["Sale_Prd_ItemNo"]) : 0,
            //              Sale_Prd_ProductId = helper_repository.CheckForDBNull(r["Sale_Prd_ProductId"]) ? Convert.ToInt32(r["Sale_Prd_ProductId"]) : 0,
            //              Sale_SaleType = helper_repository.CheckForDBNull(r["Sale_SaleType"]) ? Convert.ToString(r["Sale_SaleType"]) : "",
            //              Sale_HtlCst = helper_repository.CheckForDBNull(r["Sale_HtlCst"]) ? Convert.ToDecimal(r["Sale_HtlCst"]) : 0,
            //              Sale_CstmrSlsPrc = helper_repository.CheckForDBNull(r["Sale_CstmrSlsPrc"]) ? Convert.ToDecimal(r["Sale_CstmrSlsPrc"]) : 0,
            //              Sale_HpyHrPrc = helper_repository.CheckForDBNull(r["Sale_HpyHrPrc"]) ? Convert.ToDecimal(r["Sale_HpyHrPrc"]) : 0,
            //              Sale_QtySold = helper_repository.CheckForDBNull(r["Sale_QtySold"]) ? Convert.ToInt32(r["Sale_QtySold"]) : 0,
            //              SlsCtgryTx_SrcvChrgTax = helper_repository.CheckForDBNull(r["Sale_SrvcChrgTax"]) ? Convert.ToDecimal(r["Sale_SrvcChrgTax"]) : 0,
            //              SlsCtgryTx_SrcvChrgPrcng = helper_repository.CheckForDBNull(r["Sale_SrvcChrgPrctg"]) ? Convert.ToDecimal(r["Sale_SrvcChrgPrctg"]) : 0,
            //              Sale_ExtendedPrice = helper_repository.CheckForDBNull(r["Sale_ExtendedPrice"]) ? Convert.ToDecimal(r["Sale_ExtendedPrice"]) : 0,
            //              Sale_LineTotal = helper_repository.CheckForDBNull(r["Sale_LineTotal"]) ? Convert.ToDecimal(r["Sale_LineTotal"]) : 0,
            //              Sale_McsCheck = helper_repository.CheckForDBNull(r["Sale_McsCheck"]) ? Convert.ToInt32(r["Sale_McsCheck"]) : 0,
            //              Sale_UsedHHPrice = (byte)(helper_repository.CheckForDBNull(r["Sale_UsedHHPrice"]) ? Convert.ToByte(r["Sale_UsedHHPrice"]) : 0),
            //              Sale_Status = helper_repository.CheckForDBNull(r["Sale_Status"]) ? Convert.ToString(r["Sale_Status"]) : "",
            //              Sale_SaleTimeStamp = helper_repository.CheckForDBNull(r["Sale_SaleTimeStamp"]) ? Convert.ToDateTime(r["Sale_SaleTimeStamp"]) : helper_repository.datetimedefault(),
            //              ErrorDesc = "0|Success"
            //          }).ToList();
            return LstSl;
        }

        /// <summary>
        /// SMR - 05/08/2023 - Get Sale info based on (Position XY, ShelfName and barmodeliD) or barlocid
        /// </summary>
        /// <param name="sle"></param>
        /// <returns></returns>
        public List<Sale> GetSaleFromXY(Sale sle)
        {
            List<Sale> LstSl = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);

            try
            {
                dictionputassvar.Add("int_PosX", (int)DataTypeId.Int);
                dictionputassvar.Add("int_PosY", (int)DataTypeId.Int);
                dictionputassvar.Add("var_ShelfName", (int)DataTypeId.VarChar);
                dictionputassvar.Add("int_BarModelID", (int)DataTypeId.Int);
                dictionputassvar.Add("int_BarLocID", (int)DataTypeId.Int);
                dictionputassvar.Add("int_BarID", (int)DataTypeId.Int);

                strbuild.Append("1" + helper_repository.colsep + sle.BarLoc_PositionX + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + sle.BarLoc_PositionY + helper_repository.colsep);
                strbuild.Append("3" + helper_repository.colsep + sle.BarLoc_ShelfName + helper_repository.colsep);
                strbuild.Append("4" + helper_repository.colsep + sle.BarModelID + helper_repository.colsep);
                strbuild.Append("5" + helper_repository.colsep + sle.BarLocId + helper_repository.colsep);
                strbuild.Append("6" + helper_repository.colsep + sle.Bar_BarId);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.Get_SaleFromXY", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {

                        LstSl = GetSaleDt(dst1);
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
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GetSaleFromXY", this.GetType().Name);
                LstSl = new List<Sale> { new Sale { ErrorDesc = helper_repository.strinternalerror + "- GetSaleFromXY" } };
            }
            return LstSl;
        }

        /// <summary>
        /// SMR - 05/11/2023 - Get Sale info based on dynamic search criteria
        /// </summary>
        /// <param name="sle"></param>
        /// <returns></returns>
        public List<Sale> GetSaleFromSearchCrtria(string srchCrtria)
        {
            List<Sale> LstSl = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);

            try
            {
                dictionputassvar.Add("var_whereclause", (int)DataTypeId.VarChar);

                strbuild.Append("1" + helper_repository.colsep + srchCrtria);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.Get_SaleFromSrchVal", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {

                        LstSl = GetSaleDt(dst1);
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
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GetSaleFromSearchCrtria", this.GetType().Name);
                LstSl = new List<Sale> { new Sale { ErrorDesc = helper_repository.strinternalerror + "- GetSaleFromSearchCrtria" } };
            }
            return LstSl;
        }


        //CHAI - 04/15/2026 - Changed SaleId from INT to BIGINT
        public Comretvalues UpdataSalePmsStatus(Sale sl)
        {
            Comretvalues cmrt = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);

            try
            {
                dictionputassvar.Add("bgnt_SaleId", (int)DataTypeId.BigInt);

                strbuild.Append("1" + helper_repository.colsep + sl.SaleId);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.Update_SalePmsStatus", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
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
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- UpdataSalePmsStatus", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- UpdataSalePmsStatus" };
            }
            return cmrt;
        }

        /// <summary>
        /// KRTK - 04/01/2023 - Gets all records or a matching from mcscheck
        /// </summary>
        /// <param name="mchk"></param>
        /// <returns>
        /// List<McsCheck> -- List of all mcscheck records
        /// </returns>
        public List<McsCheck> GetMcsCheckData(McsCheck mchk)
        {
            List<McsCheck> LstMcs = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);

            try
            {
                dictionputassvar.Add("int_McsChkID", (int)DataTypeId.Int);

                strbuild.Append("1" + helper_repository.colsep + mchk.McsChkID);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.GetMcsCheck", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {

                        LstMcs = GetMcsDt(dst1);
                    }
                    else
                    {
                        LstMcs = new List<McsCheck> { new McsCheck { ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() } };
                    }
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GetMcsCheckData", this.GetType().Name);
                LstMcs = new List<McsCheck> { new McsCheck { ErrorDesc = helper_repository.strinternalerror + "- GetMcsCheckData" } };
            }
            return LstMcs;
        }

        private List<McsCheck> GetMcsDt(DataSet dst1)
        {
            List<McsCheck> LstMcs = new();
            DataTable dt = dst1.Tables[0].AsEnumerable().CopyToDataTable();
            LstMcs = (from r in dt.AsEnumerable()
                     select new McsCheck
                     {
                         McsChkID = helper_repository.CheckForDBNull(r["McsChkID"]) ? Convert.ToInt32(r["McsChkID"]) : 0,
                         McsChk_UserID = helper_repository.CheckForDBNull(r["McsChk_UserID"]) ? Convert.ToInt32(r["McsChk_UserID"]) : 0,
                         McsChk_RoomID = helper_repository.CheckForDBNull(r["McsChk_RoomID"]) ? Convert.ToInt32(r["McsChk_RoomID"]) : 0,
                         McsChk_TransacID = helper_repository.CheckForDBNull(r["McsChk_TransacID"]) ? Convert.ToInt64(r["McsChk_TransacID"]) : 0,
                         McsChk_RoomNum = helper_repository.CheckForDBNull(r["McsChk_RoomNum"]) ? Convert.ToString(r["McsChk_RoomNum"]) : "",
                         McsChk_AccontNum = helper_repository.CheckForDBNull(r["McsChk_AccontNum"]) ? Convert.ToString(r["McsChk_AccontNum"]) : "",
                         McsChk_DateOfSale = helper_repository.CheckForDBNull(r["McsChk_DateOfSale"]) ? Convert.ToDateTime(r["McsChk_DateOfSale"]) : helper_repository.datetimedefault(),
                         McsChk_SubTotal = helper_repository.CheckForDBNull(r["McsChk_SubTotal"]) ? Convert.ToDecimal(r["McsChk_SubTotal"]) : 0,
                         McsChk_SrvcChrgTax = helper_repository.CheckForDBNull(r["McsChk_SrvcChrgTax"]) ? Convert.ToDecimal(r["McsChk_SrvcChrgTax"]) : 0,
                         McsChk_SrvcChrgPrctg = helper_repository.CheckForDBNull(r["McsChk_SrvcChrgPrctg"]) ? Convert.ToDecimal(r["McsChk_SrvcChrgPrctg"]) : 0,
                         McsChk_TaxPercentage_Prcntg = helper_repository.CheckForDBNull(r["McsChk_TaxPercentage_Prcntg"]) ? Convert.ToDecimal(r["McsChk_TaxPercentage_Prcntg"]) : 0,
                         McsChk_ChkSrvChrgTx = helper_repository.CheckForDBNull(r["McsChk_ChkSrvChrgTx"]) ? Convert.ToDecimal(r["McsChk_ChkSrvChrgTx"]) : 0,
                         McsChk_GrandTotal = helper_repository.CheckForDBNull(r["McsChk_GrandTotal"]) ? Convert.ToDecimal(r["McsChk_GrandTotal"]) : 0,
                         McsChk_DatePostedPms = helper_repository.CheckForDBNull(r["McsChk_DatePostedPms"]) ? Convert.ToDateTime(r["McsChk_DatePostedPms"]) : helper_repository.datetimedefault(),
                         McsChk_DateVoided = helper_repository.CheckForDBNull(r["McsChk_DateVoided"]) ? Convert.ToDateTime(r["McsChk_DateVoided"]) : helper_repository.datetimedefault(),
                         McsChk_DateStsChngd = helper_repository.CheckForDBNull(r["McsChk_DateStsChngd"]) ? Convert.ToDateTime(r["McsChk_DateStsChngd"]) : helper_repository.datetimedefault(),
                         McsChk_ChckStatus = helper_repository.CheckForDBNull(r["McsChk_ChckStatus"]) ? Convert.ToByte(r["McsChk_ChckStatus"]) : (byte)0
                     }).ToList();
            return LstMcs;
        }

        /// <summary>
        /// KRTK - 04/01/2022 - Inserts/updates a record in mcscheck table using primary key. 0 for insertion, ID for updation
        /// </summary>
        /// <param name="mchk">McsCheck</param>
        /// <returns>
        /// [Comretvalue] - Returns ID in error desc for insertion, 0 for updation, -1 for no matching record to update
        /// </returns>
        public Comretvalues SvMcsCheck(McsCheck mchk)
        {
            Comretvalues cmrt = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);

            try
            {
                dictionputassvar.Add("int_McsChkID", (int)DataTypeId.Int);
                dictionputassvar.Add("int_McsChk_UserID", (int)DataTypeId.Int);
                dictionputassvar.Add("int_McsChk_RoomID", (int)DataTypeId.Int);
                dictionputassvar.Add("bg_McsChk_TransacID", (int)DataTypeId.BigInt);
                dictionputassvar.Add("var_McsChk_RoomNum", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_McsChk_AccontNum", (int)DataTypeId.VarChar);
                dictionputassvar.Add("dt_McsChk_DateOfSale", (int)DataTypeId.DateTime);
                dictionputassvar.Add("dec_McsChk_SubTotal", (int)DataTypeId.Decimal);
                dictionputassvar.Add("dec_McsChk_SrvcChrgTax", (int)DataTypeId.Decimal);
                dictionputassvar.Add("dec_McsChk_SrvcChrgPrctg", (int)DataTypeId.Decimal);
                dictionputassvar.Add("dec_McsChk_TaxPercentage_Prcntg", (int)DataTypeId.Decimal);
                dictionputassvar.Add("dec_McsChk_ChkSrvChrgTx", (int)DataTypeId.Decimal);
                dictionputassvar.Add("dec_McsChk_GrandTotal", (int)DataTypeId.Decimal);
                dictionputassvar.Add("dt_McsChk_DatePostedPms", (int)DataTypeId.DateTime);
                dictionputassvar.Add("dt_McsChk_DateVoided", (int)DataTypeId.DateTime);
                dictionputassvar.Add("dt_McsChk_DateStsChngd", (int)DataTypeId.DateTime);
                dictionputassvar.Add("ty_McsChk_ChckStatus", (int)DataTypeId.TinyInt);

                strbuild.Append("1" + helper_repository.colsep + mchk.McsChkID + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + mchk.McsChk_UserID + helper_repository.colsep);
                strbuild.Append("3" + helper_repository.colsep + mchk.McsChk_RoomID + helper_repository.colsep);
                strbuild.Append("4" + helper_repository.colsep + mchk.McsChk_TransacID + helper_repository.colsep);
                strbuild.Append("5" + helper_repository.colsep + mchk.McsChk_RoomNum + helper_repository.colsep);
                strbuild.Append("6" + helper_repository.colsep + mchk.McsChk_AccontNum + helper_repository.colsep);
                strbuild.Append("7" + helper_repository.colsep + mchk.McsChk_DateOfSale + helper_repository.colsep);
                strbuild.Append("8" + helper_repository.colsep + mchk.McsChk_SubTotal + helper_repository.colsep);
                strbuild.Append("9" + helper_repository.colsep + mchk.McsChk_SrvcChrgTax + helper_repository.colsep);
                strbuild.Append("10" + helper_repository.colsep + mchk.McsChk_SrvcChrgPrctg + helper_repository.colsep);
                strbuild.Append("11" + helper_repository.colsep + mchk.McsChk_TaxPercentage_Prcntg + helper_repository.colsep);
                strbuild.Append("12" + helper_repository.colsep + mchk.McsChk_ChkSrvChrgTx + helper_repository.colsep);
                strbuild.Append("13" + helper_repository.colsep + mchk.McsChk_GrandTotal + helper_repository.colsep);
                strbuild.Append("14" + helper_repository.colsep + mchk.McsChk_DatePostedPms + helper_repository.colsep);
                strbuild.Append("15" + helper_repository.colsep + mchk.McsChk_DateVoided + helper_repository.colsep);
                strbuild.Append("16" + helper_repository.colsep + mchk.McsChk_DateStsChngd + helper_repository.colsep);
                strbuild.Append("17" + helper_repository.colsep + mchk.McsChk_ChckStatus);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.McsCheck_Save", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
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
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- SvMcsCheck", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- SvMcsCheck" };
            }
            return cmrt;
        }

        /// <summary>
        /// KRTK - 05/01/2023 - Gets all data from events table
        /// Can be used to get a single record by ID later if needed
        /// </summary>
        /// <param name="et">Events</param>
        /// <returns>
        /// [List<Events>] - List of records or a particular record from events table
        /// </returns>
        public List<Events> GtEvntsData(Events et)
        {
            List<Events> LstEvnts = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            try
            {
                dictionputassvar.Add("bgnt_EventId", (int)DataTypeId.BigInt);

                strbuild.Append("1" + helper_repository.colsep + 0);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.GetEventsData", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        LstEvnts = getEventsDt(dst1);
                    }
                    else
                    {
                        LstEvnts = new List<Events> { new Events { ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() } };
                    }
                }
                else
                {
                    LstEvnts = new List<Events> { new Events { ErrorDesc = "-1|Failed" } };
                }
            }
            catch (Exception execp)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(execp, "Internal Server Error - GtEvntsData", this.GetType().Name);
                LstEvnts = new List<Events> { new Events { ErrorDesc = "-1 | Internal Server Error - GtEvntsData" } };
            }

            return LstEvnts;
        }


        //CHAI - 04/15/2026 - Changed EventId from INT to BIGINT
        private List<Events> getEventsDt(DataSet dst1)
        {
            List<Events> LstEvnts = new();
            DataTable dt = dst1.Tables[0].AsEnumerable().CopyToDataTable();
            LstEvnts = (from r in dt.AsEnumerable()
                        select new Events
                        {
                            EventId = helper_repository.CheckForDBNull(r["EventId"]) ? Convert.ToInt64(r["EventId"]) : 0,
                            Event_RoomID = helper_repository.CheckForDBNull(r["Event_RoomID"]) ? Convert.ToInt32(r["Event_RoomID"]) : 0,
                            Event_UserID = helper_repository.CheckForDBNull(r["Event_UserID"]) ? Convert.ToInt32(r["Event_UserID"]) : 0,
                            Event_RoomNumber = helper_repository.CheckForDBNull(r["Event_RoomNumber"]) ? Convert.ToString(r["Event_RoomNumber"]) : "",
                            Event_UserName = helper_repository.CheckForDBNull(r["Event_UserName"]) ? Convert.ToString(r["Event_UserName"]) : "",
                            Event_Type = helper_repository.CheckForDBNull(r["Event_Type"]) ? Convert.ToString(r["Event_Type"]) : "",
                            Event_DoorCode = helper_repository.CheckForDBNull(r["Event_DoorCode"]) ? Convert.ToString(r["Event_DoorCode"]) : "",
                            Event_SafeCode = helper_repository.CheckForDBNull(r["Event_SafeCode"]) ? Convert.ToString(r["Event_SafeCode"]) : "",
                            Event_Desc = helper_repository.CheckForDBNull(r["Event_Desc"]) ? Convert.ToString(r["Event_Desc"]) : "",
                            Event_CreateTime = helper_repository.CheckForDBNull(r["Event_CreateTime"]) ? Convert.ToDateTime(r["Event_CreateTime"]) : helper_repository.datetimedefault(),
                            ErrorDesc = "0|Success"
                        }).ToList();
            return LstEvnts;
        }

        /// <summary>
        /// SMR - 28/02/2023 - get the latest sale info
        /// </summary>
        /// <returns></returns>
        public Sale GetLatestSaleData()
        {
            Sale saleObj = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);

            try
            {
                dst1 = db1.DBTransact("S5NTP.Get_SaleLatestData", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        saleObj = new Sale { 
                                    SaleId = Convert.ToInt32(dst1.Tables[0].Rows[0]["CheckCounter"]),
                                    ErrorDesc ="0|Success"
                                };
                    }
                    else
                    {
                        saleObj = new Sale { ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() } ;
                    }
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GetLatestSaleData", this.GetType().Name);
                saleObj = new Sale { ErrorDesc = helper_repository.strinternalerror + "- GetLatestSaleData" } ;
            }
            return saleObj;
        }

        /// <summary>
        /// KRTK - 27/10/2023 - Gets failed sales in last 12 hours
        /// </summary>
        /// <returns>List<Sale></Sale></returns>
        public List<Sale> GetFailedSales(Sale sl)
        {
            List<Sale> LstSl = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);

            try
            {

                dst1 = db1.DBTransact("S5NTP.Get_FailedSalesForAlarm", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {

                        LstSl = GetFailedSaleDt(dst1);
                    }
                    else
                    {
                        LstSl = new List<Sale> { new Sale { ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() } };
                    }
                }
                else
                {
                    LstSl = new List<Sale> { new Sale { SaleId = sl.SaleId, ErrorDesc = "-1|No data found" } };
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GetFailedSales", this.GetType().Name);
                LstSl = new List<Sale> { new Sale { ErrorDesc = helper_repository.strinternalerror + "- GetFailedSales" } };
            }
            return LstSl;
        }

        /// <summary>
        /// KRTK - 27/10/2023 - Extracts sales from dataset
        ///  CHAI - 04/15/2026 - Changed SaleId from INT to BIGINT
        /// </summary>
        /// <returns>List<Sale></Sale></returns>
        private List<Sale> GetFailedSaleDt(DataSet dst1)
        {
            List<Sale> LstSl = new();


            for (int i = 0; i < dst1.Tables[0].Rows.Count; i++)
            {
                Sale sl = new();
                sl.SaleId = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["SaleId"]) ? Convert.ToInt64(dst1.Tables[0].Rows[i]["SaleId"]) : 0;
                sl.Sale_McsCheck = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["Sale_McsCheck"]) ? Convert.ToInt32(dst1.Tables[0].Rows[i]["Sale_McsCheck"]) : 0;
                sl.Product_Name = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["Prd_Name"]) ? Convert.ToString(dst1.Tables[0].Rows[i]["Prd_Name"]) : "";
                sl.Room_Number = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["Room_Number"]) ? Convert.ToString(dst1.Tables[0].Rows[i]["Room_Number"]) : "";
                sl.Bar_BarId = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["Bar_barId"]) ? Convert.ToInt32(dst1.Tables[0].Rows[i]["Bar_barId"]) : 0;
                sl.Sale_SaleTimeStamp = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["Sale_SaleTimeStamp"]) ? Convert.ToDateTime(dst1.Tables[0].Rows[i]["Sale_SaleTimeStamp"]) : helper_repository.datetimedefault();
                sl.Sale_Status = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["Sale_Status"]) ? Convert.ToString(dst1.Tables[0].Rows[i]["Sale_Status"]) : "";
                sl.Sale_PmsStatus = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["Sale_PmsStatus"]) ? Convert.ToInt32(dst1.Tables[0].Rows[i]["Sale_PmsStatus"]) : 0;
                LstSl.Add(sl);
            }
            return LstSl;
        }

        /// <summary>
        /// KRTK - 02/03/2024 - Gets new transfer number for PMS Adapter
        /// </summary>
        /// <returns>
        /// Comretvalues object
        /// </returns>
        public Comretvalues GetNewStartUpSale(int McsChk)
        {
            Comretvalues cmrt = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar1 = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            try
            {
                dictionputassvar1.Add("int_McsChk", (int)DataTypeId.Int);

                strbuild.Append("1" + helper_repository.colsep + McsChk);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar1, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.GetNewStartUpSale", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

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
                dstDB = ErrorPublish.ErrorPublish(execp, "Internal Server Error - GetNewStartUpSale", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = "-1|Internal Server Error - GetNewStartUpSale" };
            }

            return cmrt;
        }
    }
}
