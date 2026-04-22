using BarModelBsnsOps;
using MySql.Data.MySqlClient;
using Newtonsoft.Json;
using NTPS5.BsnsOps.BarEventsOps;
using NTPS5.BsnsOps.Model;
using NTPS5.BsnsOps.Model.Events;
using S5NTP.BarCommandBsnsOps;
using S5NTP.DBManagement;
using S5NTP.ErrorPublisher;
using S5NTP.MySQLCmdPrms;
using S5NTP.ResourcesBsnsOps;
using System.Data;
using System.Text;
using UserBsnsOps;

namespace MenuBsnsOps
{
    public class MenuOps : MySQLCmdRet
    {
        private ApplicationDefaults _appDflts;
        public MenuOps(ApplicationDefaults applicationDefaults)
        {
            _appDflts = applicationDefaults;
        }


        /// <summary>
        /// SMR - 25/02/2022 - Save Set Up Taxes for Tax Rate Module
        /// </summary>
        /// <param name="LstTxPng">List[TaxPercentage]<param>
        /// <returns>
        /// Comretvalues - Flag(Succes/Fail) 
        /// </returns>
        public Comretvalues SaveSetUpTaxes(List<TaxPercentage> LstTxPng)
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
                dictionputassvar.Add("int_TaxPercentageId", (int)DataTypeId.Int);
                dictionputassvar.Add("int_TaxId", (int)DataTypeId.Int);
                dictionputassvar.Add("var_Tax_Name", (int)DataTypeId.VarChar);
                dictionputassvar.Add("dec_TaxPercentage_Prcntg", (int)DataTypeId.Decimal);

                List<string> strlistholder = new List<string>();

                arrstrbuld = new string[LstTxPng.Count];
                arrspname = new string[LstTxPng.Count];
                arrtcmddb = new MySqlCommand[LstTxPng.Count];
                foreach (TaxPercentage tp in LstTxPng)
                {
                    strbuild.Append("1" + helper_repository.colsep + tp.TaxPercentageId + helper_repository.colsep);
                    strbuild.Append("2" + helper_repository.colsep + tp.TaxId + helper_repository.colsep);
                    strbuild.Append("3" + helper_repository.colsep + tp.Tax_Name + helper_repository.colsep);
                    strbuild.Append("4" + helper_repository.colsep + tp.TaxPercentage_Prcntg);

                    cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                    arrstrbuld[intCount] = strbuild.ToString();
                    arrtcmddb[intCount] = cmddb;
                    arrspname[intCount] = "S5NTP.TaxPercentage_Save";

                    strbuild = new StringBuilder();
                    cmddb = null;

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
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - SaveSetUpTaxes", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + " - SaveSetUpTaxes" };
            }
            return cmrt;
        }

        /// <summary>
        /// SMR - 25/02/2022 - Get All SetUp Taxes
        /// </summary>
        /// <returns>
        /// List[TaxPercentage] - All tax value in list collection
        /// </returns>
        public List<TaxPercentage> GetSetUpTaxes()
        {
            List<TaxPercentage> LstTxPng = new();
             MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            try
            {
                dst1 = db1.DBTransact("S5NTP.Get_TaxPercentage", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        LstTxPng = GetAllSetUpTaxValues(dst1.Tables[0]);
                    }
                    else
                    {
                        LstTxPng = new List<TaxPercentage>
                                        { new TaxPercentage
                                            {
                                                ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + " | " + dst1.Tables[0].Rows[0][1].ToString()
                                            }
                                        };
                    }
                }
                else
                {
                    LstTxPng = new List<TaxPercentage>
                                   {
                                        new TaxPercentage { ErrorDesc = "-1 | No data found" }
                                    };
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - GetSetUpTaxes", this.GetType().Name);
                LstTxPng = new List<TaxPercentage>
                                   {
                                        new TaxPercentage { ErrorDesc = helper_repository.strinternalerror + " - GetSetUpTaxes" }
                                    };
            }
            return LstTxPng;
        }

        /// <summary>
        /// Extract taxes and % values and build the list object
        /// </summary>
        /// <param name="dataTable"></param>
        /// <returns>
        /// List[TaxPercentage] -- Taxes collection
        /// </returns>
        private List<TaxPercentage> GetAllSetUpTaxValues(DataTable dt)
        {
            List<TaxPercentage> LstUsrPrvgls = new();
            LstUsrPrvgls = (from rw in dt.AsEnumerable()
                            select new TaxPercentage()
                            {
                                TaxPercentageId = helper_repository.CheckForDBNull(rw["TaxPercentageId"]) ? Convert.ToInt32(rw["TaxPercentageId"]) : 0,
                                TaxId = helper_repository.CheckForDBNull(rw["TaxPercentage_TaxId"]) ? Convert.ToInt32(rw["TaxPercentage_TaxId"]) : 0,
                                Tax_Name = helper_repository.CheckForDBNull(rw["Tax_Name"]) ? Convert.ToString(rw["Tax_Name"]) : "'",
                                TaxPercentage_Prcntg = helper_repository.CheckForDBNull(rw["TaxPercentage_Prcntg"]) ? Convert.ToDecimal(rw["TaxPercentage_Prcntg"]) : 0,
                                ErrorDesc = "0 | Success"
                            }).ToList();
            return LstUsrPrvgls;
        }

        /// <summary>
        /// Delete salescategory tax choices
        /// </summary>
        /// <param name="SlsTxId">int</param>
        /// <returns>
        /// Comretvalues - Flag (success/fail)
        /// </returns>
        private Comretvalues DeleteSalesCategoryTaxChoiceDtls(int SlsTxId)
        {
            Comretvalues cmrt = new();
             MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);

            try
            {
                dictionputassvar.Add("int_SlsCtgryTxDtls_SlsCtgryTxID", (int)DataTypeId.Int);

                strbuild.Append("1" + helper_repository.colsep + SlsTxId);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.SalesCategoryTaxDlts_Dlt", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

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
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - DeleteSalesCategoryTaxChoiceDtls", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + " - DeleteSalesCategoryTaxChoiceDtls" };
            }
            return cmrt;
        }

        /// <summary>
        /// SMR - 26/02/2022 - Save tax choices for a sales category
        /// </summary>
        /// <param name="LstTxChc">List[SalesCategoryTaxDlts]</param>
        /// <param name="SlsCtgryTxId">int</param>
        /// <returns>
        /// Comretvalues - Flag(Success/Fail)
        /// </returns>
        private Comretvalues SaveSalesCategoryTaxChoices(List<SalesCategoryTaxDlts> LstTxChc, int SlsCtgryTxId)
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
                cmrt = DeleteSalesCategoryTaxChoiceDtls(SlsCtgryTxId);
                if (Convert.ToInt32(cmrt.Comm_ErrorDesc.Split("|")[0]) == 0)
                {
                    dictionputassvar.Add("int_SlsCtgryTxDtlsID", (int)DataTypeId.Int);
                    dictionputassvar.Add("int_SlsCtgryTxDtls_SlsCtgryTxID", (int)DataTypeId.Int);
                    dictionputassvar.Add("int_SlsCtgryTxDtls_TaxPercentageId", (int)DataTypeId.Int);
                    dictionputassvar.Add("dec_SlsCtgryTxDtls_PrcngVal", (int)DataTypeId.Decimal);

                    List<string> strlistholder = new List<string>();

                    arrstrbuld = new string[LstTxChc.Count];
                    arrspname = new string[LstTxChc.Count];
                    arrtcmddb = new MySqlCommand[LstTxChc.Count];

                    foreach (SalesCategoryTaxDlts s in LstTxChc)
                    {
                        strbuild.Append("1" + helper_repository.colsep + s.SlsCtgryTxDtlsID + helper_repository.colsep);
                        strbuild.Append("2" + helper_repository.colsep + SlsCtgryTxId + helper_repository.colsep);
                        strbuild.Append("3" + helper_repository.colsep + s.TaxPercentageId + helper_repository.colsep);
                        strbuild.Append("4" + helper_repository.colsep + s.TaxPercentage_Prcntg);

                        cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                        arrstrbuld[intCount] = strbuild.ToString();
                        arrtcmddb[intCount] = cmddb;
                        arrspname[intCount] = "S5NTP.SalesCategoryTaxesDtls_Save";

                        strbuild = new StringBuilder();
                        cmddb = null;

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

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - SaveSalesCategoryTaxChoices", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + " - SaveSalesCategoryTaxChoices" };
            }
            return cmrt;
        }

        /// <summary>
        /// SMR - 26/02/2022 - save sales category tax details 
        /// SMR - 11/02/2023 - Added new property to hold the choice of % or $ for each sales category
        /// </summary>
        /// <param name="LstSlsTx">List[SalesCategoryTaxes]</param>
        /// <returns>
        /// Comretvalues - Flag(Success - Fail)
        /// </returns>
        public Comretvalues SalesCategoryTax_Save(List<SalesCategoryTaxes> LstSlsTx)
        {
            Comretvalues cmrt = new();
             MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar1 = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            int SlsTxId = 0;
            try
            {
                dictionputassvar1.Add("int_SlsCtgryTxID", (int)DataTypeId.Int);
                dictionputassvar1.Add("int_SlsCtgryTx_SalesCategoryID", (int)DataTypeId.Int);
                dictionputassvar1.Add("ty_SlsCtgryTx_SrvcChrg", (int)DataTypeId.TinyInt);
                dictionputassvar1.Add("dec_SlsCtgryTx_SrcvChrgPrcng", (int)DataTypeId.Decimal);
                dictionputassvar1.Add("var_SlsCtgryTx_TaxChoices", (int)DataTypeId.VarChar);
                dictionputassvar1.Add("ty_SlsCtgryTx_SrvcChrgVal", (int)DataTypeId.TinyInt);


                foreach (SalesCategoryTaxes s in LstSlsTx)
                {
                    strbuild.Append("1" + helper_repository.colsep + s.SlsCtgryTxID + helper_repository.colsep);
                    strbuild.Append("2" + helper_repository.colsep + s.SalesCategoryID + helper_repository.colsep);
                    strbuild.Append("3" + helper_repository.colsep + s.SlsCtgryTx_SrvcChrg + helper_repository.colsep);
                    strbuild.Append("4" + helper_repository.colsep + s.SlsCtgryTx_SrcvChrgPrcng + helper_repository.colsep);
                    strbuild.Append("5" + helper_repository.colsep + s.SlsCtgryTx_TaxChoices + helper_repository.colsep);
                    strbuild.Append("6" + helper_repository.colsep + s.SlsCtgryTx_SrvcChrgVal);

                    cmddb = ReturnSqlCmdwithparams(dictionputassvar1, strbuild.ToString());

                    dst1 = db1.DBTransact("S5NTP.SalesCategoryTaxes_Save", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

                    if (dst1.Tables[0].Rows.Count > 0)
                    {
                        if (Convert.ToInt32(dst1.Tables[0].Rows[0][0].ToString()) > 0)
                        {
                            SlsTxId = Convert.ToInt32(dst1.Tables[0].Rows[0][0].ToString());
                            if (s.TaxChoices.Count > 0)
                            {
                                SaveSalesCategoryTaxChoices(s.TaxChoices, SlsTxId);
                            }
                            cmrt = new Comretvalues { Comm_ErrorDesc = "0|Saved Successfully" };
                        }
                    }
                    else
                    {
                        return new Comretvalues { Comm_ErrorDesc = "-1|Failed" };
                    }

                    strbuild.Clear();
                    cmddb = new();
                    dst1.Clear();
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - SalesCategoryTax_Save", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + " - SalesCategoryTax_Save" };
            }
            return cmrt;
        }

        /// <summary>
        /// SMR - 26/02/2022 -- Calculate Sales Category Tax Percentage 
        /// </summary>
        /// <param name="LstSlsTx">List[SalesCategoryTaxes]</param>
        /// <returns>
        /// List<SalesCategoryTaxes> - same list with calculation
        /// </returns>
        public List<SalesCategoryTaxes> SalesCategoryTaxPrcng_Calc(List<SalesCategoryTaxes> LstSlsTx)
        {
            List<SalesCategoryTaxes> LstSlsTxObj = new();

            try
            {
                foreach (SalesCategoryTaxes s in LstSlsTx)
                {
                    /* if (s.SlsCtgryTx_SrvcChrg == (byte)helper_repository.SalesSrvcChrg.SalesSrvcChrgYes)
                     {
                         if (s.TaxChoices.Count > 0)
                         {
                             s.SlsCtgryTx_SrcvChrgTax = s.TaxChoices.Sum(s => s.TaxPercentage_Prcntg);
                         }
                     }*/
                    s.SlsCtgryTx_SrcvChrgTax = s.TaxChoices.Sum(s => s.TaxPercentage_Prcntg);
                    LstSlsTxObj.Add(s);
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - SalesCategoryTaxPrcng_Calc", this.GetType().Name);
                LstSlsTxObj = new List<SalesCategoryTaxes> { new SalesCategoryTaxes { ErrorDesc = helper_repository.strinternalerror + " - SalesCategoryTaxPrcng_Calc" } };
            }

            return LstSlsTxObj;
        }

        /// <summary>
        /// SMR - 26/02/2022 - get all tax percentages for all sales category
        /// </summary>
        /// <returns>
        /// List[SalesCategoryTaxes] - list of fresh data or existing data 
        /// </returns>
        public List<SalesCategoryTaxes> GetSalesCategoryTaxPercentage()
        {
            List<SalesCategoryTaxes> LstTxPng = new();
             MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            try
            {
                dst1 = db1.DBTransact("S5NTP.Get_SalesCategoryTaxes", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        LstTxPng = GetAllSalesCategoryTaxPercentage(dst1);
                    }
                    else
                    {
                        LstTxPng = new List<SalesCategoryTaxes>
                                        { new SalesCategoryTaxes
                                            {
                                                ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + " | " + dst1.Tables[0].Rows[0][1].ToString()
                                            }
                                        };
                    }
                }
                else
                {
                    LstTxPng = new List<SalesCategoryTaxes>
                                   {
                                        new SalesCategoryTaxes { ErrorDesc = "-1 | No data found" }
                                    };
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - GetSalesCategoryTaxPercentage", this.GetType().Name);
                LstTxPng = new List<SalesCategoryTaxes>
                                   {
                                        new SalesCategoryTaxes { ErrorDesc = helper_repository.strinternalerror + " - GetSalesCategoryTaxPercentage" }
                                    };
            }
            return LstTxPng;
        }

        /// <summary>
        /// SMR - 26/02/2022 - get List[object] of salescategorytax %
        /// SMR - 11/02/2023 - Added new property to hold the choice of % or $ for each sales category
        /// </summary>
        /// <param name="dataTable"></param>
        /// <returns>
        /// List[SalesCategoryTaxes] - extracted from DataTable
        /// </returns>
        private List<SalesCategoryTaxes> GetAllSalesCategoryTaxPercentage(DataSet dst)
        {
            List<SalesCategoryTaxes> LstTxPng = new();
            LstTxPng = (from rw in dst.Tables[0].AsEnumerable()
                        select new SalesCategoryTaxes()
                        {
                            SlsCtgryTxID = helper_repository.CheckForDBNull(rw["SlsCtgryTxID"]) ? Convert.ToInt32(rw["SlsCtgryTxID"]) : 0,
                            SalesCategoryID = helper_repository.CheckForDBNull(rw["SlsCtgryTx_SalesCategoryID"]) ? Convert.ToInt32(rw["SlsCtgryTx_SalesCategoryID"]) : 0,
                            SalesCategory_Name = helper_repository.CheckForDBNull(rw["SalesCategory_Name"]) ? Convert.ToString(rw["SalesCategory_Name"]) : "",
                            SlsCtgryTx_SrvcChrg = helper_repository.CheckForDBNull(rw["SlsCtgryTx_SrvcChrg"]) ? Convert.ToByte(rw["SlsCtgryTx_SrvcChrg"]) : (byte)0,
                            SlsCtgryTx_SrcvChrgPrcng = helper_repository.CheckForDBNull(rw["SlsCtgryTx_SrcvChrgPrcng"]) ? Convert.ToDecimal(rw["SlsCtgryTx_SrcvChrgPrcng"]) : 0,
                            SlsCtgryTx_TaxChoices = helper_repository.CheckForDBNull(rw["SlsCtgryTx_TaxChoices"]) ? Convert.ToString(rw["SlsCtgryTx_TaxChoices"]) : "",
                            SlsCtgryTx_SrvcChrgVal = helper_repository.CheckForDBNull(rw["SlsCtgryTx_SrvcChrgVal"]) ? Convert.ToByte(rw["SlsCtgryTx_SrvcChrgVal"]) : (byte)0,
                            TaxChoices = getTaxListChoices(dst.Tables[1], Convert.ToInt32(rw["SlsCtgryTxID"])),
                            //TaxChoices = (from r in dst.Tables[1].AsEnumerable()
                            //              where r.Field<int>("SlsCtgryTxDtls_SlsCtgryTxID") == Convert.ToInt32(rw["SlsCtgryTxID"])
                            //              select new SalesCategoryTaxDlts()
                            //              {
                            //                  SlsCtgryTxDtlsID = helper_repository.CheckForDBNull(r["SlsCtgryTxDtlsID"]) ? Convert.ToInt32(r["SlsCtgryTxDtlsID"]) : 0,
                            //                  SlsCtgryTxDtls_SlsCtgryTxID = helper_repository.CheckForDBNull(r["SlsCtgryTxDtls_SlsCtgryTxID"]) ? Convert.ToInt32(r["SlsCtgryTxDtls_SlsCtgryTxID"]) : 0,
                            //                  TaxPercentageId = helper_repository.CheckForDBNull(r["TaxPercentageId"]) ? Convert.ToInt32(r["TaxPercentageId"]) : 0,
                            //                  TaxPercentage_Prcntg = helper_repository.CheckForDBNull(r["TaxPercentage_Prcntg"]) ? Convert.ToDecimal(r["TaxPercentage_Prcntg"]) : (decimal)0,
                            //                  TaxId = helper_repository.CheckForDBNull(r["TaxId"]) ? Convert.ToInt32(r["TaxId"]) : 0,
                            //                  Tax_Name = helper_repository.CheckForDBNull(r["Tax_Name"]) ? Convert.ToString(r["Tax_Name"]) : "",
                            //              }).ToList(),
                            ErrorDesc = "0|Success"
                        }).ToList();

            //get the total service charge %
            if (LstTxPng.Count > 0)
                LstTxPng = SalesCategoryTaxPrcng_Calc(LstTxPng);

            return LstTxPng;
        }

        /// <summary>
        /// SMR -- 26/02/2022 -- get the tax choices for each sales category
        /// </summary>
        /// <param name="dataTable"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        private List<SalesCategoryTaxDlts> getTaxListChoices(DataTable dataTable, int SlsCtgryTXId)
        {
            List<SalesCategoryTaxDlts> LstTxChc = new();
            if (SlsCtgryTXId != 0)
            {
                int taxListDataForSls = dataTable.AsEnumerable().Where(g => g.Field<int>("SlsCtgryTxDtls_SlsCtgryTxID") == SlsCtgryTXId).ToList().Count;
                if (taxListDataForSls > 0)
                {
                    LstTxChc = (from rw in dataTable.AsEnumerable()
                                where rw.Field<int>("SlsCtgryTxDtls_SlsCtgryTxID") == SlsCtgryTXId
                                select new SalesCategoryTaxDlts()
                                {
                                    SlsCtgryTxDtlsID = helper_repository.CheckForDBNull(rw["SlsCtgryTxDtlsID"]) ? Convert.ToInt32(rw["SlsCtgryTxDtlsID"]) : 0,
                                    SlsCtgryTxDtls_SlsCtgryTxID = helper_repository.CheckForDBNull(rw["SlsCtgryTxDtls_SlsCtgryTxID"]) ? Convert.ToInt32(rw["SlsCtgryTxDtls_SlsCtgryTxID"]) : 0,
                                    TaxPercentageId = helper_repository.CheckForDBNull(rw["TaxPercentageId"]) ? Convert.ToInt32(rw["TaxPercentageId"]) : 0,
                                    TaxPercentage_Prcntg = helper_repository.CheckForDBNull(rw["TaxPercentage_Prcntg"]) ? Convert.ToDecimal(rw["TaxPercentage_Prcntg"]) : 0,
                                    TaxId = helper_repository.CheckForDBNull(rw["TaxId"]) ? Convert.ToInt32(rw["TaxId"]) : 0,
                                    Tax_Name = helper_repository.CheckForDBNull(rw["Tax_Name"]) ? Convert.ToString(rw["Tax_Name"]) : "",
                                }).ToList();
                }
                else
                {
                    LstTxChc = (from rw in dataTable.AsEnumerable()
                                select new SalesCategoryTaxDlts()
                                {
                                    SlsCtgryTxDtlsID = helper_repository.CheckForDBNull(rw["SlsCtgryTxDtlsID"]) ? Convert.ToInt32(rw["SlsCtgryTxDtlsID"]) : 0,
                                    SlsCtgryTxDtls_SlsCtgryTxID = helper_repository.CheckForDBNull(rw["SlsCtgryTxDtls_SlsCtgryTxID"]) ? Convert.ToInt32(rw["SlsCtgryTxDtls_SlsCtgryTxID"]) : 0,
                                    TaxPercentageId = helper_repository.CheckForDBNull(rw["TaxPercentageId"]) ? Convert.ToInt32(rw["TaxPercentageId"]) : 0,
                                    TaxPercentage_Prcntg = helper_repository.CheckForDBNull(rw["TaxPercentage_Prcntg"]) ? Convert.ToDecimal(rw["TaxPercentage_Prcntg"]) : 0,
                                    TaxId = helper_repository.CheckForDBNull(rw["TaxId"]) ? Convert.ToInt32(rw["TaxId"]) : 0,
                                    Tax_Name = helper_repository.CheckForDBNull(rw["Tax_Name"]) ? Convert.ToString(rw["Tax_Name"]) : "",
                                }).ToList();
                }

            }
            else
            {
                LstTxChc = (from rw in dataTable.AsEnumerable()
                            select new SalesCategoryTaxDlts()
                            {
                                SlsCtgryTxDtlsID = helper_repository.CheckForDBNull(rw["SlsCtgryTxDtlsID"]) ? Convert.ToInt32(rw["SlsCtgryTxDtlsID"]) : 0,
                                SlsCtgryTxDtls_SlsCtgryTxID = helper_repository.CheckForDBNull(rw["SlsCtgryTxDtls_SlsCtgryTxID"]) ? Convert.ToInt32(rw["SlsCtgryTxDtls_SlsCtgryTxID"]) : 0,
                                TaxPercentageId = helper_repository.CheckForDBNull(rw["TaxPercentageId"]) ? Convert.ToInt32(rw["TaxPercentageId"]) : 0,
                                TaxPercentage_Prcntg = helper_repository.CheckForDBNull(rw["TaxPercentage_Prcntg"]) ? Convert.ToDecimal(rw["TaxPercentage_Prcntg"]) : 0,
                                TaxId = helper_repository.CheckForDBNull(rw["TaxId"]) ? Convert.ToInt32(rw["TaxId"]) : 0,
                                Tax_Name = helper_repository.CheckForDBNull(rw["Tax_Name"]) ? Convert.ToString(rw["Tax_Name"]) : "",
                            }).ToList();
            }
            return LstTxChc;
        }

        /// <summary>
        /// SMR - 26/02/2022 - Get the tax values for each sales category
        /// </summary>
        /// <param name="tc"></param>
        /// <returns></returns>
        public TaxCalc SalesCategoryTaxValue_Calc(TaxCalc tc)
        {
            TaxCalc tx = new();
            List<SalesCategoryTaxes> LstSlsTx = new();
            SalesCategoryTaxes SlsTx = new();
            try
            {
                LstSlsTx = GetSalesCategoryTaxPercentage();
                if (LstSlsTx.Count > 0)
                {
                    SlsTx = LstSlsTx.SingleOrDefault(s => s.SalesCategoryID == tc.SalesCategoryID);

                    //Base Price * Service Charge % of respected sales category
                    //SMR - 11/02/2023 - SlsTx.SlsCtgryTx_SrvcChrgVal => 1 - Dollar, 2 - Percentage
                    //SMR - 11/09/2023 - TaxCalc_SrvcBasePrice is 0, calculate the service charge
                    if (tc.TaxCalc_SrvcBasePrice == 0)
                    {
                        if (SlsTx.SlsCtgryTx_SrvcChrgVal == 1)
                        {
                            tc.TaxCalc_SrvcBasePrice = SlsTx.SlsCtgryTx_SrcvChrgPrcng;
                        }
                        else
                        {
                            tc.TaxCalc_SrvcBasePrice = (tc.TaxCalc_BasePrice * SlsTx.SlsCtgryTx_SrcvChrgPrcng) > 0 ? (tc.TaxCalc_BasePrice * SlsTx.SlsCtgryTx_SrcvChrgPrcng) / 100 : 0;
                        }
                    }

                    tx.TaxCalc_SrvcBasePrice = tc.TaxCalc_SrvcBasePrice;
                    //Service Charge * Sales Tax of respected sales category
                    //tx.TaxCalc_SrvChrgTx = getServiceTaxValue(SlsTx, tc, tx);
                    //tx.TaxCalc_SrvChrgTx = getServiceTaxValue(SlsTx, tx);

                    //SMR - 11/09/2023 - As Service charge value needs to be calculated separately, Dont add to base price
                    //sumBsPrcVSrvChg = BasePrcSumSrvChrg(tc.TaxCalc_BasePrice, tx.TaxCalc_SrvChrg);

                    //Tax choices(Service charge price)
                    //(Base Price + Service Charge) * individual tax
                    tx.LstSrvChrgTaxValues = new();
                    tx.LstSrvChrgTaxValues = GetTaxesChoicesValues(tc.TaxCalc_SrvcBasePrice, SlsTx);//SlsTx.TaxChoices);

                    //Tax choices (Tax Field)
                    //(Base Price + Service Charge) * individual tax
                    tx.LstTaxValues = new();
                    tx.LstTaxValues = GetTaxesChoicesValues(tc.TaxCalc_BasePrice, SlsTx);//SlsTx.TaxChoices);


                    //total tax value
                    tx.TaxCalc_Total = tx.LstSrvChrgTaxValues.Last().TaxPercentage_Total + tx.LstTaxValues.Last().TaxPercentage_Total;
                    tx.ErrorDesc = "0|Success";
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - SalesCategoryTaxValue_Calc", this.GetType().Name);
                tx = new TaxCalc { ErrorDesc = helper_repository.strinternalerror + " - SalesCategoryTaxValue_Calc" };
            }
            return tx;
        }

        /// <summary>
        /// Get tax choices values based on each sales category
        /// </summary>
        /// <param name="sumBsPrcVSrvChg">decimal</param>
        /// <param name="taxChoices">List[SalesCategoryTaxDlts]</param>
        /// <returns></returns>
        private List<TaxCalcDtls> GetTaxesChoicesValues(decimal sumBsPrcVSrvChg, SalesCategoryTaxes? SlsTx)  //List<SalesCategoryTaxDlts>? taxChoices)
        {
            List<TaxCalcDtls> LstTxChc = new();
            foreach (SalesCategoryTaxDlts tax in SlsTx.TaxChoices)
            {
                TaxCalcDtls taxCalcDtls = new()
                {
                    TaxPercentageId = tax.TaxPercentageId,
                    // taxCalcDtls.TaxPercentage_Prcntg = (SlsTx.SlsCtgryTx_SrvcChrg > 0) ? tax.TaxPercentage_Prcntg: 0; // GP
                    TaxPercentage_Prcntg = tax.TaxPercentage_Prcntg,
                    Tax_Name = tax.Tax_Name,
                    //(Base Price + Service Charge) * individual tax
                    // taxCalcDtls.TaxCalcDtls_CalcVal = ((sumBsPrcVSrvChg * tax.TaxPercentage_Prcntg) > 0 && (SlsTx.SlsCtgryTx_SrvcChrg > 0)) ? (sumBsPrcVSrvChg * tax.TaxPercentage_Prcntg) / 100 : 0; // GP
                    TaxCalcDtls_CalcVal = ((sumBsPrcVSrvChg * tax.TaxPercentage_Prcntg) > 0) ? (sumBsPrcVSrvChg * tax.TaxPercentage_Prcntg) / 100 : 0
                };

                LstTxChc.Add(taxCalcDtls);
            }
            if (LstTxChc.Count > 0)
            {
                TaxCalcDtls total = new()
                {
                    Tax_Name = "Total",
                    TaxPercentage_Total = LstTxChc.Sum(s => s.TaxCalcDtls_CalcVal) + sumBsPrcVSrvChg
                };
                LstTxChc.Add(total);
            }
            return LstTxChc;
        }

        /// <summary>
        /// Get Service charge tax value
        /// </summary>
        /// <param name="slsTx">SalesCategoryTaxes</param>
        /// <param name="tc">TaxCalc</param>
        /// <returns>
        /// decimal
        /// </returns>
        //private decimal getServiceTaxValue(SalesCategoryTaxes slsTx, TaxCalc unCalc, TaxCalc calctd)
        private decimal getServiceTaxValue(SalesCategoryTaxes slsTx, TaxCalc calctd)
        {
            decimal taxValue = 0;
            string sales_str = "salestax%";
            if (slsTx.TaxChoices.Count > 0)
            {
                //if (slsTx.TaxChoices.FirstOrDefault().TaxPercentageId == unCalc.LstTaxValues.FirstOrDefault().TaxPercentageId)
                //{
                if (slsTx.TaxChoices.Any(s => String.Concat(s.Tax_Name.Where(c => !Char.IsWhiteSpace(c))).ToLower() == sales_str))
                {
                    decimal Taxperce = slsTx.TaxChoices.Where(s => String.Concat(s.Tax_Name.Where(c => !Char.IsWhiteSpace(c))).ToLower() == sales_str).FirstOrDefault().TaxPercentage_Prcntg;
                    taxValue = (Taxperce * calctd.TaxCalc_SrvChrg) > 0 ? (Taxperce * calctd.TaxCalc_SrvChrg) / 100 : 0;
                }
                //}
            }
            return taxValue;
        }

        /// <summary>
        /// Common method to Add Base price and service charges
        /// </summary>
        /// <param name="basePrice"></param>
        /// <param name="srvChrg"></param>
        /// <returns>decimal</returns>
        private decimal BasePrcSumSrvChrg(decimal basePrice, decimal srvChrg)

        {
            return basePrice + srvChrg;
        }

        /// <summary>
        /// SMR - 27/02/2022 - get the tax calcuation values for each sales category
        /// </summary>
        /// <param name="tc"></param>
        /// <returns></returns>
        public TaxCalc GetTaxCalcValuesForSalesCategory(TaxCalc tc)
        {
            TaxCalc taxCalc = new();
             MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            try
            {
                dictionputassvar.Add("int_SalesCatergoryID", (int)DataTypeId.Int);

                strbuild.Append("1" + helper_repository.colsep + tc.SalesCategoryID);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.Get_TaxCalc", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        taxCalc = GetTaxCalcValues(dst1);
                    }
                    else
                    {
                        taxCalc = new TaxCalc { ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() };
                    }
                }
                else
                {
                    taxCalc = new TaxCalc { ErrorDesc = "-1|Failed" };
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - GetSalesCategoryTaxPercentage", this.GetType().Name);
                taxCalc = new TaxCalc { ErrorDesc = helper_repository.strinternalerror + " - GetSalesCategoryTaxPercentage" };
            }
            return taxCalc;
        }

        /// <summary>
        /// tax calc obj from dataset
        /// </summary>
        /// <param name="dst1"></param>
        /// <returns></returns>
        private TaxCalc GetTaxCalcValues(DataSet dst1)
        {
            TaxCalc tc = new();
            TaxCalcDtls txd = new();
            DataTable dt1 = dst1.Tables[0].Copy();
            DataTable dt2 = dst1.Tables[1].Copy();

            tc.TaxCalcId = helper_repository.CheckForDBNull(dt1.Rows[0]["TaxCalcId"]) ? Convert.ToInt32(dt1.Rows[0]["TaxCalcId"]) : 0;
            tc.SalesCategoryID = helper_repository.CheckForDBNull(dt1.Rows[0]["TaxCalc_SalesCategoryID"]) ? Convert.ToInt32(dt1.Rows[0]["TaxCalc_SalesCategoryID"]) : 0;
            tc.SalesCategory_Name = helper_repository.CheckForDBNull(dt1.Rows[0]["SalesCategory_Name"]) ? Convert.ToString(dt1.Rows[0]["SalesCategory_Name"]) : "";
            tc.TaxCalc_BasePrice = helper_repository.CheckForDBNull(dt1.Rows[0]["TaxCalc_BasePrice"]) ? Convert.ToDecimal(dt1.Rows[0]["TaxCalc_BasePrice"]) : 0;
            tc.TaxCalc_SrvChrg = helper_repository.CheckForDBNull(dt1.Rows[0]["TaxCalc_SrvChrg"]) ? Convert.ToDecimal(dt1.Rows[0]["TaxCalc_SrvChrg"]) : 0;
            tc.TaxCalc_SrvChrgTx = helper_repository.CheckForDBNull(dt1.Rows[0]["TaxCalc_SrvChrgTx"]) ? Convert.ToDecimal(dt1.Rows[0]["TaxCalc_SrvChrgTx"]) : 0;

            tc.LstTaxValues = new();
            if (dt2.Rows.Count > 0)
            {
                if (dt2.Rows[0][0].ToString() == "0")
                {
                    for (int i = 0; i < dt2.Rows.Count; i++)
                    {
                        txd = new()
                        {
                            TaxCalcDtlsID = helper_repository.CheckForDBNull(dt2.Rows[i]["TaxCalcDtlsID"]) ? Convert.ToInt32(dt2.Rows[i]["TaxCalcDtlsID"]) : 0,
                            TaxCalcDtls_TaxCalcID = helper_repository.CheckForDBNull(dt2.Rows[i]["TaxCalcDtls_TaxCalcID"]) ? Convert.ToInt32(dt2.Rows[i]["TaxCalcDtls_TaxCalcID"]) : 0,
                            TaxPercentageId = helper_repository.CheckForDBNull(dt2.Rows[i]["TaxCalcDtls_TaxPercentageID"]) ? Convert.ToInt32(dt2.Rows[i]["TaxCalcDtls_TaxPercentageID"]) : 0,
                            TaxPercentage_Prcntg = helper_repository.CheckForDBNull(dt2.Rows[i]["TaxPercentage_Prcntg"]) ? Convert.ToDecimal(dt2.Rows[i]["TaxPercentage_Prcntg"]) : 0,
                            TaxCalcDtls_CalcVal = helper_repository.CheckForDBNull(dt2.Rows[i]["TaxCalcDtls_CalcVal"]) ? Convert.ToDecimal(dt2.Rows[i]["TaxCalcDtls_CalcVal"]) : 0,
                            TaxId = helper_repository.CheckForDBNull(dt2.Rows[i]["TaxId"]) ? Convert.ToInt32(dt2.Rows[i]["TaxId"]) : 0,
                            Tax_Name = helper_repository.CheckForDBNull(dt2.Rows[i]["Tax_Name"]) ? Convert.ToString(dt2.Rows[i]["Tax_Name"]) : "",
                            ErrorDesc = "0|Success"
                        };
                        tc.LstTaxValues.Add(txd);
                    }
                }
            }

            // Sum of Base price +Service Charge + Service Charge Tax + all taxes
            tc.TaxCalc_Total = tc.LstTaxValues.Sum(s => s.TaxCalcDtls_CalcVal) + tc.TaxCalc_BasePrice + tc.TaxCalc_SrvChrg + tc.TaxCalc_SrvChrgTx;

            tc.ErrorDesc = "0|Success";
            return tc;
        }

        /// <summary>
        /// SMR - 26/02/2022 - Delete Taxes values details
        /// </summary>
        /// <param name="txcalcID">int</param>
        /// <returns>
        /// Comretvalues - Success - Pass/Fail
        /// </returns>
        private Comretvalues DeleteTaxValuesDtls(int txcalcID)
        {
            Comretvalues cmrt = new();
             MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);

            try
            {
                dictionputassvar.Add("int_TaxCalcId", (int)DataTypeId.Int);

                strbuild.Append("1" + helper_repository.colsep + txcalcID);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.TaxCalcDtls_Dlt", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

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
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - DeleteSalesCategoryTaxChoiceDtls", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + " - DeleteSalesCategoryTaxChoiceDtls" };
            }
            return cmrt;
        }

        /// <summary>
        /// SMR - 26/02/2022 - Save Tax calc values
        /// </summary>
        /// <param name="tx">TaxCalc</param>
        /// <returns>
        /// Comretvalues - flag - Pass/Fail
        /// </returns>
        public Comretvalues TaxValueForSlsCtgry_Save(TaxCalc tx)
        {
            Comretvalues cmrt = new();
             MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar1 = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            int TxId = 0;
            try
            {
                dictionputassvar1.Add("int_TaxCalcId", (int)DataTypeId.Int);
                dictionputassvar1.Add("int_TaxCalc_SalesCategoryID", (int)DataTypeId.Int);
                dictionputassvar1.Add("dec_TaxCalc_BasePrice", (int)DataTypeId.Decimal);
                dictionputassvar1.Add("dec_TaxCalc_SrvChrg", (int)DataTypeId.Decimal);
                dictionputassvar1.Add("dec_TaxCalc_SrvChrgTx", (int)DataTypeId.Decimal);

                strbuild.Append("1" + helper_repository.colsep + tx.TaxCalcId + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + tx.SalesCategoryID + helper_repository.colsep);
                strbuild.Append("3" + helper_repository.colsep + tx.TaxCalc_BasePrice + helper_repository.colsep);
                strbuild.Append("4" + helper_repository.colsep + tx.TaxCalc_SrvChrg + helper_repository.colsep);
                strbuild.Append("5" + helper_repository.colsep + tx.TaxCalc_SrvChrgTx);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar1, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.TaxCalc_Save", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (Convert.ToInt32(dst1.Tables[0].Rows[0][0].ToString()) > 0)
                    {
                        TxId = Convert.ToInt32(dst1.Tables[0].Rows[0][0].ToString());
                        if (tx.LstTaxValues.Count > 0)
                        {
                            SaveTaxCalcValues(tx.LstTaxValues, TxId);
                        }
                        cmrt = new Comretvalues { Comm_ErrorDesc = "0|Saved Successfully" };
                    }
                }
                else
                {
                    return new Comretvalues { Comm_ErrorDesc = "-1|Failed" };
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - TaxValueForSlsCtgry_Save", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + " - TaxValueForSlsCtgry_Save" };
            }
            return cmrt;
        }

        /// <summary>
        /// Save Tax choice values for each sales catergory
        /// </summary>
        /// <param name="LstTxChc">list[TaxCalcDtls]</param>
        /// <param name="TxId">int</param>
        /// <returns>
        /// Comretvalues - Success - Pass/Fail
        /// </returns>
        private Comretvalues SaveTaxCalcValues(List<TaxCalcDtls> LstTxChc, int TxId)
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
                //Delete the existing first
                cmrt = DeleteTaxValuesDtls(TxId);
                if (Convert.ToInt32(cmrt.Comm_ErrorDesc.Split("|")[0]) == 0)
                {
                    dictionputassvar.Add("int_TaxCalcDtlsID", (int)DataTypeId.Int);
                    dictionputassvar.Add("int_TaxCalcDtls_TaxCalcID", (int)DataTypeId.Int);
                    dictionputassvar.Add("int_TaxCalcDtls_TaxPercentageID", (int)DataTypeId.Int);
                    dictionputassvar.Add("dec_TaxCalcDtls_PrcngVal", (int)DataTypeId.Decimal);
                    dictionputassvar.Add("dec_TaxCalcDtls_CalcVal", (int)DataTypeId.Decimal);

                    List<string> strlistholder = new List<string>();

                    arrstrbuld = new string[LstTxChc.Count];
                    arrspname = new string[LstTxChc.Count];
                    arrtcmddb = new MySqlCommand[LstTxChc.Count];

                    foreach (TaxCalcDtls s in LstTxChc)
                    {
                        strbuild.Append("1" + helper_repository.colsep + s.TaxCalcDtlsID + helper_repository.colsep);
                        strbuild.Append("2" + helper_repository.colsep + TxId + helper_repository.colsep);
                        strbuild.Append("3" + helper_repository.colsep + s.TaxPercentageId + helper_repository.colsep);
                        strbuild.Append("4" + helper_repository.colsep + s.TaxPercentage_Prcntg + helper_repository.colsep);
                        strbuild.Append("5" + helper_repository.colsep + s.TaxCalcDtls_CalcVal);

                        cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                        arrstrbuld[intCount] = strbuild.ToString();
                        arrtcmddb[intCount] = cmddb;
                        arrspname[intCount] = "S5NTP.TaxCalcDtls_Save";

                        strbuild = new StringBuilder();
                        cmddb = null;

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
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - SaveTaxCalcValues", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + " - SaveTaxCalcValues" };
            }
            return cmrt;
        }

        /// <summary>
        /// SMR - 01/03/2022 - Save product info
        /// KRTK - 01/02/2024 - [MS-90] - Added int_Qty_In_Bar param to update Qty in bar for product
        /// </summary>
        /// <param name="prd">Product</param>
        /// <returns>
        /// Comretvalues - flag (pass/fail)
        /// </returns>
        public Comretvalues Product_Save(Product prd)
        {
            Comretvalues cmrt = new();
             MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar1 = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            MenuDetails mnudtlsobj = new();
            Menu mnu = new();
            try
            {
                dictionputassvar1.Add("int_PrdId", (int)DataTypeId.Int);
                dictionputassvar1.Add("int_Prd_ProductCategoryID", (int)DataTypeId.Int);
                dictionputassvar1.Add("int_Prd_SalesCategoryID", (int)DataTypeId.Int);
                dictionputassvar1.Add("var_Prd_Name", (int)DataTypeId.VarChar);
                dictionputassvar1.Add("int_Prd_ItemNo", (int)DataTypeId.Int);
                dictionputassvar1.Add("var_Prd_Size", (int)DataTypeId.VarChar);
                dictionputassvar1.Add("int_Prd_ProductId", (int)DataTypeId.Int);
                dictionputassvar1.Add("var_Prd_Manfctr", (int)DataTypeId.VarChar);
                dictionputassvar1.Add("var_Prd_ExprtnPrd", (int)DataTypeId.VarChar);
                dictionputassvar1.Add("ty_Prd_NxtAvlId", (int)DataTypeId.TinyInt);
                dictionputassvar1.Add("int_Prd_QtyInStck", (int)DataTypeId.Int);
                dictionputassvar1.Add("int_Prd_ReOrdrLvl", (int)DataTypeId.Int);
                dictionputassvar1.Add("dec_Prd_HtlCst", (int)DataTypeId.Decimal);
                dictionputassvar1.Add("dec_Prd_CstmrSlsPrc", (int)DataTypeId.Decimal);
                dictionputassvar1.Add("dec_Prd_HpyHrPrc", (int)DataTypeId.Decimal);
                dictionputassvar1.Add("dt_Prd_ExpryDt", (int)DataTypeId.DateTime);
                dictionputassvar1.Add("ty_Prd_Status", (int)DataTypeId.TinyInt);
                dictionputassvar1.Add("int_Qty_In_Bar", (int)DataTypeId.Int);
                dictionputassvar1.Add("int_Prd_MenuID", (int)DataTypeId.Int);
                dictionputassvar1.Add("int_ArticleCode", (int)DataTypeId.Int);

                strbuild.Append("1" + helper_repository.colsep + prd.PrdId + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + prd.ProductCategoryID + helper_repository.colsep);
                strbuild.Append("3" + helper_repository.colsep + prd.SalesCategoryID + helper_repository.colsep);
                strbuild.Append("4" + helper_repository.colsep + prd.Prd_Name + helper_repository.colsep);
                strbuild.Append("5" + helper_repository.colsep + prd.Prd_ItemNo + helper_repository.colsep);
                strbuild.Append("6" + helper_repository.colsep + prd.Prd_Size + helper_repository.colsep);
                strbuild.Append("7" + helper_repository.colsep + prd.Prd_ProductId + helper_repository.colsep);
                strbuild.Append("8" + helper_repository.colsep + prd.Prd_Manfctr + helper_repository.colsep);
                strbuild.Append("9" + helper_repository.colsep + prd.Prd_ExprtnPrd + helper_repository.colsep);
                strbuild.Append("10" + helper_repository.colsep + prd.Prd_NxtAvlId + helper_repository.colsep);
                strbuild.Append("11" + helper_repository.colsep + prd.Prd_QtyInStck + helper_repository.colsep);
                strbuild.Append("12" + helper_repository.colsep + prd.Prd_ReOrdrLvl + helper_repository.colsep);
                strbuild.Append("13" + helper_repository.colsep + prd.Prd_HtlCst + helper_repository.colsep);
                strbuild.Append("14" + helper_repository.colsep + prd.Prd_CstmrSlsPrc + helper_repository.colsep);
                strbuild.Append("15" + helper_repository.colsep + prd.Prd_HpyHrPrc + helper_repository.colsep);
                strbuild.Append("16" + helper_repository.colsep + (prd.Prd_ExpryDt != null ? prd.Prd_ExpryDt : helper_repository.datetimedefault()) + helper_repository.colsep);
                strbuild.Append("17" + helper_repository.colsep + prd.Prd_Status + helper_repository.colsep);
                strbuild.Append("18" + helper_repository.colsep + prd.Prd_QtyInBr + helper_repository.colsep);
                strbuild.Append("19" + helper_repository.colsep + prd.MenuID + helper_repository.colsep);
                strbuild.Append("20" + helper_repository.colsep + prd.Prd_ArticleCode);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar1, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.Product_Save", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

                //if (dst1.Tables[0].Rows[0][0].ToString()=="-3")
                //{
                //    cmrt = new Comretvalues { Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() };
                //}
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (Convert.ToInt32(dst1.Tables[0].Rows[0][0].ToString()) > 0)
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
                    return new Comretvalues { Comm_ErrorDesc = "-1|Failed" };
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - Product_Save", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + " - Product_Save" };
            }
            return cmrt;
        }

        /// <summary>
        /// SMR - 03/01/2022 - Get the product list (single/all)
        /// </summary>
        /// <param name="pc">Product</param>
        /// <returns>
        /// List[Product] - products info
        /// </returns>
        public List<Product> GetProductInfo(Product pc)
        {
            List<Product> LstPrd = new();
             MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            try
            {
                dictionputassvar.Add("int_PrdId", (int)DataTypeId.Int);

                strbuild.Append("1" + helper_repository.colsep + pc.PrdId);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.Get_Product", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        LstPrd = GetProductInfo(dst1);
                    }
                    else
                    {
                        LstPrd = new List<Product> { new Product { ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() } };
                    }
                }
                else
                {
                    LstPrd = new List<Product> { new Product { ErrorDesc = "-1|Failed" } };
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - GetProductInfo", this.GetType().Name);
                LstPrd = new List<Product> { new Product { ErrorDesc = helper_repository.strinternalerror + " - GetProductInfo" } };
            }
            return LstPrd;
        }

        /// <summary>
        /// Get the product list object out
        /// </summary>
        /// <param name="dst">DataSet</param>
        /// <returns>
        /// List[Product] - products info
        /// </returns>
        private List<Product> GetProductInfo(DataSet dst)
        {
            List<Product> lstPrd = new();
            lstPrd = (from rw in dst.Tables[0].AsEnumerable()
                      select new Product
                      {
                          PrdId = helper_repository.CheckForDBNull(rw["PrdId"]) ? Convert.ToInt32(rw["PrdId"]) : 0,
                          ProductCategoryID = helper_repository.CheckForDBNull(rw["Prd_ProductCategoryID"]) ? Convert.ToInt32(rw["Prd_ProductCategoryID"]) : 0,
                          ProductCategory_Name = helper_repository.CheckForDBNull(rw["ProductCategory_CharID"]) ? Convert.ToString(rw["ProductCategory_CharID"]) : "",
                          SalesCategoryID = helper_repository.CheckForDBNull(rw["Prd_SalesCategoryID"]) ? Convert.ToInt32(rw["Prd_SalesCategoryID"]) : 0,
                          SalesCategory_Name = helper_repository.CheckForDBNull(rw["SalesCategory_CharID"]) ? Convert.ToString(rw["SalesCategory_CharID"]) : "",
                          Prd_Name = helper_repository.CheckForDBNull(rw["Prd_Name"]) ? Convert.ToString(rw["Prd_Name"]) : "",
                          Prd_ItemNo = helper_repository.CheckForDBNull(rw["Prd_ItemNo"]) ? Convert.ToInt32(rw["Prd_ItemNo"]) : 0,
                          Prd_Size = helper_repository.CheckForDBNull(rw["Prd_Size"]) ? Convert.ToString(rw["Prd_Size"]) : "",
                          Prd_ProductId = helper_repository.CheckForDBNull(rw["Prd_ProductId"]) ? Convert.ToInt32(rw["Prd_ProductId"]) : 0,
                          Prd_Manfctr = helper_repository.CheckForDBNull(rw["Prd_Manfctr"]) ? Convert.ToString(rw["Prd_Manfctr"]) : "",
                          Prd_ExprtnPrd = helper_repository.CheckForDBNull(rw["Prd_ExprtnPrd"]) ? Convert.ToString(rw["Prd_ExprtnPrd"]) : "",
                          Prd_NxtAvlId = helper_repository.CheckForDBNull(rw["Prd_NxtAvlId"]) ? Convert.ToByte(rw["Prd_NxtAvlId"]) : (byte)0,
                          Prd_QtyInStck = helper_repository.CheckForDBNull(rw["Prd_QtyInStck"]) ? Convert.ToInt32(rw["Prd_QtyInStck"]) : 0,
                          Prd_ReOrdrLvl = helper_repository.CheckForDBNull(rw["Prd_ReOrdrLvl"]) ? Convert.ToInt32(rw["Prd_ReOrdrLvl"]) : 0,
                          Prd_HtlCst = helper_repository.CheckForDBNull(rw["Prd_HtlCst"]) ? Convert.ToDecimal(rw["Prd_HtlCst"]) : 0,
                          Prd_CstmrSlsPrc = helper_repository.CheckForDBNull(rw["Prd_CstmrSlsPrc"]) ? Convert.ToDecimal(rw["Prd_CstmrSlsPrc"]) : 0,
                          Prd_HpyHrPrc = helper_repository.CheckForDBNull(rw["Prd_HpyHrPrc"]) ? Convert.ToDecimal(rw["Prd_HpyHrPrc"]) : 0,
                          Prd_Status = helper_repository.CheckForDBNull(rw["Prd_Status"]) ? Convert.ToByte(rw["Prd_Status"]) : (byte)0,
                          Prd_ExpryDt = helper_repository.CheckForDBNull(rw["Prd_ExpryDt"]) ? Convert.ToDateTime(rw["Prd_ExpryDt"]) : helper_repository.datetimedefault(),
                          Prd_QtyInBr = helper_repository.CheckForDBNull(rw["Prd_QtyInbars"]) ? Convert.ToInt32(rw["Prd_QtyInbars"]) : 0,
                          MenuID = helper_repository.CheckForDBNull(rw["Prd_MenuID"]) ? Convert.ToInt32(rw["Prd_MenuID"]) : 0,
                          Menu_Name = helper_repository.CheckForDBNull(rw["Menu_Name"]) ? Convert.ToString(rw["Menu_Name"]) : "",
                          Prd_ArticleCode = helper_repository.CheckForDBNull(rw["Prd_ArticleCode"]) ? Convert.ToInt64(rw["Prd_ArticleCode"]) : 0,
                          ErrorDesc = "0|Success"
                      }).ToList();
            return lstPrd;
        }

        /// <summary>
        /// SMR - 03/07/2022 - Get the list of product based on search criteria
        /// </summary>
        /// <param name="pc">ProductSrchCrtria</param>
        /// <returns>
        /// list of product [FltrdProduct]
        /// </returns>
        public List<FltrdProduct> GetFilteredProductBasedOnCriteria(ProductSrchCrtria pc)
        {
            List<FltrdProduct> LstPrd = new();
             MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            try
            {
                dictionputassvar.Add("var_PrdctCtgryIds", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_SlsCtgryIds", (int)DataTypeId.VarChar);

                strbuild.Append("1" + helper_repository.colsep + pc.PrdctCtgryIds + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + pc.SlsCtgryIds);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.GetFltrdProduct", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        LstPrd = GetProducts(dst1);
                    }
                    else
                    {
                        LstPrd = new List<FltrdProduct> { new FltrdProduct { ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() } };
                    }
                }
                else
                {
                    LstPrd = new List<FltrdProduct> { new FltrdProduct { ErrorDesc = "-1|No data found" } };
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GetFilteredProductBasedOnCriteria", this.GetType().Name);
                LstPrd = new List<FltrdProduct> { new FltrdProduct { ErrorDesc = helper_repository.strinternalerror + "-GetFilteredProductBasedOnCriteria" } };
            }
            return LstPrd;
        }

        /// <summary>
        /// Get the list of filtered product based on search criteria from dataset
        /// </summary>
        /// <param name="dst">DataSet</param>
        /// <returns>
        /// List of products [FltrdProduct\]
        /// </returns>
        private List<FltrdProduct> GetProducts(DataSet dst)
        {
            List<FltrdProduct> LstPrd = new();
            LstPrd = (from rw in dst.Tables[0].AsEnumerable()
                      select new FltrdProduct
                      {
                          PrdId = helper_repository.CheckForDBNull(rw["PrdId"]) ? Convert.ToInt32(rw["PrdId"]) : 0,
                          ProductCategoryID = helper_repository.CheckForDBNull(rw["Prd_ProductCategoryID"]) ? Convert.ToInt32(rw["Prd_ProductCategoryID"]) : 0,
                          ProductCategory_Name = helper_repository.CheckForDBNull(rw["ProductCategory_Name"]) ? Convert.ToString(rw["ProductCategory_Name"]) : "",
                          SalesCategoryID = helper_repository.CheckForDBNull(rw["Prd_SalesCategoryID"]) ? Convert.ToInt32(rw["Prd_SalesCategoryID"]) : 0,
                          SalesCategory_Name = helper_repository.CheckForDBNull(rw["SalesCategory_Name"]) ? Convert.ToString(rw["SalesCategory_Name"]) : "",
                          Prd_Name = helper_repository.CheckForDBNull(rw["Prd_Name"]) ? Convert.ToString(rw["Prd_Name"]) : "",
                          Prd_Size = helper_repository.CheckForDBNull(rw["Prd_Size"]) ? Convert.ToString(rw["Prd_Size"]) : "",
                          Prd_CstmrSlsPrc = helper_repository.CheckForDBNull(rw["Prd_CstmrSlsPrc"]) ? Convert.ToDecimal(rw["Prd_CstmrSlsPrc"]) : 0,
                          Prd_MinLvl = helper_repository.CheckForDBNull(rw["Prd_MinLvl"]) ? Convert.ToInt32(rw["Prd_MinLvl"]) : 0,
                          Prd_ParLvl = helper_repository.CheckForDBNull(rw["Prd_ParLvl"]) ? Convert.ToInt32(rw["Prd_ParLvl"]) : 0,
                          ErrorDesc = "0|Success"
                      }).ToList();
            return LstPrd;
        }

        /// <summary>
        /// SMR -- 03/08/2022 -  Save Menu Name 
        /// </summary>
        /// <param name="mn">Menu</param>
        /// <returns>
        /// ComretValues - Success(ID) fail(-1/-3)
        /// </returns>
        public Comretvalues SaveMenuDetails(Menu mn)
        {
            Comretvalues cmrt = new();
             MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            int menuId = 0;
            try
            {
                dictionputassvar.Add("int_MenuId", (int)DataTypeId.Int);
                dictionputassvar.Add("var_MenuName", (int)DataTypeId.VarChar);

                strbuild.Append("1" + helper_repository.colsep + mn.MenuID + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + mn.Menu_Name);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.Menu_Save", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (Convert.ToInt32(dst1.Tables[0].Rows[0][0].ToString()) > 0)
                    {
                        menuId = Convert.ToInt32(dst1.Tables[0].Rows[0][0].ToString());

                        if (mn.LstMenuDtls.Count > 0)
                            SaveProductDtlsForMenu(mn.LstMenuDtls, menuId);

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
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- SaveMenuDetails", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- SaveMenuDetails" };
            }
            return cmrt;
        }

        /// <summary>
        /// SMR - 03/08/2022 - Save Product details with Par level and Min Level for a menu
        /// </summary>
        /// <param name="LstMnDtls">[List<MenuDetails>]</param>
        /// <param name="MenuId">int</param>
        /// <returns>
        /// ComretValues - Success(ID) fail(-1)
        /// /// </returns>
        private Comretvalues SaveProductDtlsForMenu(List<MenuDetails> LstMnDtls, int MenuId)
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
                dictionputassvar.Add("int_MnuDtlsId", (int)DataTypeId.Int);
                dictionputassvar.Add("int_MnuDtls_MenuId", (int)DataTypeId.Int);
                dictionputassvar.Add("int_MnuDtls_PrdId", (int)DataTypeId.Int);
                dictionputassvar.Add("int_MnuDtls_ParLvl", (int)DataTypeId.Int);
                dictionputassvar.Add("int_MnuDtls_MinLvl", (int)DataTypeId.Int);
                dictionputassvar.Add("dec_CstPrc", (int)DataTypeId.Decimal);

                List<string> strlistholder = new List<string>();

                arrstrbuld = new string[LstMnDtls.Count];
                arrspname = new string[LstMnDtls.Count];
                arrtcmddb = new MySqlCommand[LstMnDtls.Count];

                foreach (MenuDetails s in LstMnDtls)
                {
                    strbuild.Append("1" + helper_repository.colsep + s.MnuDtlsId + helper_repository.colsep);
                    strbuild.Append("2" + helper_repository.colsep + MenuId + helper_repository.colsep);
                    strbuild.Append("3" + helper_repository.colsep + s.PrdId + helper_repository.colsep);
                    strbuild.Append("4" + helper_repository.colsep + s.Prd_ParLvl + helper_repository.colsep);
                    strbuild.Append("5" + helper_repository.colsep + s.Prd_MinLvl + helper_repository.colsep);
                    strbuild.Append("6" + helper_repository.colsep + s.Prd_CstmrSlsPrc);

                    cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                    arrstrbuld[intCount] = strbuild.ToString();
                    arrtcmddb[intCount] = cmddb;
                    arrspname[intCount] = "S5NTP.MenuDetails_Save";

                    strbuild = new StringBuilder();
                    cmddb = null;
                    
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
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- SaveProductDtlsForMenu", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- SaveProductDtlsForMenu" };
            }
            return cmrt;
        }

        /// <summary>
        /// SMR - 03/08/2022 - Get All/Individaul Menu info with Associated products
        /// </summary>
        /// <param name="mn">Menu</param>
        /// <returns>
        /// [List<Menu>] - Menu info with Products
        /// </returns>
        public List<Menu> GetProductMenu(Menu mn)
        {
            List<Menu> LstMenu = new();
             MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            try
            {
                dictionputassvar.Add("int_MenuId", (int)DataTypeId.Int);

                strbuild.Append("1" + helper_repository.colsep + mn.MenuID);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.GetProductMenuDtls", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        if (mn.MenuID > 0)
                            LstMenu = GetPrdDetailsForMenu(dst1);
                        else
                            LstMenu = GetMenuList(dst1);
                    }
                    else
                    {
                        LstMenu = new List<Menu> { new Menu { ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() } };
                    }
                }
                else
                {
                    LstMenu = new List<Menu> { new Menu { ErrorDesc = "-1|No data found" } };
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GetProductMenu", this.GetType().Name);
                LstMenu = new List<Menu> { new Menu { ErrorDesc = helper_repository.strinternalerror + "-GetProductMenu" } };
            }
            return LstMenu;
        }

        /// <summary>
        /// Get menu details with associated products
        /// </summary>
        /// <param name="dst1">DataSet</param>
        /// <returns>
        /// [List<Menu>] - Menu info with Products
        /// </returns>
        private List<Menu> GetPrdDetailsForMenu(DataSet dst1)
        {
            List<Menu> LstMenu = new();
            DataTable dt = dst1.Tables[0].AsEnumerable().GroupBy(r => r.Field<int>("MenuID")).Select(g => g.First()).CopyToDataTable();
            LstMenu = (from r in dt.AsEnumerable()
                       select new Menu
                       {
                           MenuID = helper_repository.CheckForDBNull(r["MenuID"]) ? Convert.ToInt32(r["MenuID"]) : 0,
                           Menu_Name = helper_repository.CheckForDBNull(r["Menu_Name"]) ? Convert.ToString(r["Menu_Name"]) : "",
                           LstMenuDtls = (from rw in dst1.Tables[0].AsEnumerable()
                                          where rw.Field<int>("MenuID") == Convert.ToInt32(r["MenuID"])
                                          select new MenuDetails
                                          {
                                              MnuDtlsId = helper_repository.CheckForDBNull(rw["MnuDtlsId"]) ? Convert.ToInt32(rw["MnuDtlsId"]) : 0,
                                              PrdId = helper_repository.CheckForDBNull(rw["MnuDtls_PrdId"]) ? Convert.ToInt32(rw["MnuDtls_PrdId"]) : 0,
                                              Prd_Name = helper_repository.CheckForDBNull(rw["Prd_Name"]) ? Convert.ToString(rw["Prd_Name"]) : "",
                                              Prd_Size = helper_repository.CheckForDBNull(rw["Prd_Size"]) ? Convert.ToString(rw["Prd_Size"]) : "",
                                              Prd_ParLvl = helper_repository.CheckForDBNull(rw["MnuDtls_ParLvl"]) ? Convert.ToInt32(rw["MnuDtls_ParLvl"]) : 0,
                                              Prd_MinLvl = helper_repository.CheckForDBNull(rw["MnuDtls_MinLvl"]) ? Convert.ToInt32(rw["MnuDtls_MinLvl"]) : 0,
                                              Prd_CstmrSlsPrc = helper_repository.CheckForDBNull(rw["MnuDlts_PrdPrc"]) ? Convert.ToDecimal(rw["MnuDlts_PrdPrc"]) : 0,
                                              SalesCategoryID = helper_repository.CheckForDBNull(rw["SalesCategoryID"]) ? Convert.ToInt32(rw["SalesCategoryID"]) : 0,
                                              SalesCategory_Name = helper_repository.CheckForDBNull(rw["SalesCategory_Name"]) ? Convert.ToString(rw["SalesCategory_Name"]) : "",
                                          }).ToList(),
                           ErrorDesc = "0|Success"
                       }).ToList();
            return LstMenu;
        }

        /// <summary>
        /// get all menus list 
        /// </summary>
        /// <param name="dst1">DataSet</param>
        /// <returns>
        /// [List<Menu>] - all menu name with Id
        /// </returns>
        private List<Menu> GetMenuList(DataSet dst1)
        {
            List<Menu> LstMenu = new();
            LstMenu = (from rw in dst1.Tables[0].AsEnumerable()
                       select new Menu
                       {
                           MenuID = helper_repository.CheckForDBNull(rw["MenuID"]) ? Convert.ToInt32(rw["MenuID"]) : 0,
                           Menu_Name = helper_repository.CheckForDBNull(rw["Menu_Name"]) ? Convert.ToString(rw["Menu_Name"]) : "",
                           ErrorDesc = "0|Success"
                       }).ToList();
            return LstMenu;
        }

        /// <summary>
        ///  maps the old menu structure (BarModelMnuDef) to a new one by updating the BarLocationID for each sensor, row, and column. 
        ///  It also updates associated product details and synchronizes the BarLocIds in the MenuDetails list.
        ///  1. Initialize new menu structure and menu details list.
        ///  2. Generate new menu structure using GenerateMenuStructure based on the BarModelID.
        ///  3. Iterate through the old structure
        ///     For each sensor (shlf), row (row), and column (col)
        ///         Get the index of each element.
        ///         Retrieve the old BarLocationID.
        ///         Replace it with the corresponding new BarLocationID from the new structure.
        ///         Update product name and product ID in the new structure
        ///         Update BarLocIds in each MenuDetails item by replacing the old ID with the new one.
        ///  4. Return the updated structure and menu details
        ///  5. Error Handling: If any exception occurs, return (null, null).
        /// </summary>
        /// <param name="mn"></param>
        /// <returns></returns>
        private (BarModelMnuDef, List<MenuDetails>) mapJsonValueToUpdtLocID(BarMenu mn)
        {
            BarModelMnuDef newMenuStrc = new();
            List<MenuDetails> menuList = new();
            try
            {
                //map the JSON of old menu to the new menu to attach the appropriate barlocationid per sensor 
                GenerateMenuStructure gms = new(_appDflts);

                BarModelMnuDef oldStruc = mn.BrMdlMnudef;

                newMenuStrc = gms.GtNwBarmdlsensrstrc(new BarModel { BarModelID = mn.BarModelID });

                foreach (BarModelSensrSturc shlf in oldStruc.LstBrMdlSensStrc)
                {
                    int shlfIdx = oldStruc.LstBrMdlSensStrc.IndexOf(shlf);
                    foreach (BarModelRow row in shlf.LstBrMdlRwStrc)
                    {
                        int rowIdx = shlf.LstBrMdlRwStrc.IndexOf(row);
                        foreach (BarModelColSturc col in row.LstBrMdlColStrc)
                        {
                            int colIdx = row.LstBrMdlColStrc.IndexOf(col);
                            int oldId = col.Descnfg_BarLocId;
                            col.Descnfg_BarLocId = newMenuStrc.LstBrMdlSensStrc[shlfIdx].LstBrMdlRwStrc[rowIdx].LstBrMdlColStrc[colIdx].Descnfg_BarLocId;

                            //SMR - 09/15/2025 - [MS-1055] - Update the product name, product id and Descnfg_Sensor(Extended flag) in the new menu structure
                            newMenuStrc.LstBrMdlSensStrc[shlfIdx].LstBrMdlRwStrc[rowIdx].LstBrMdlColStrc[colIdx].Prd_Name = oldStruc.LstBrMdlSensStrc[shlfIdx].LstBrMdlRwStrc[rowIdx].LstBrMdlColStrc[colIdx].Prd_Name;
                            newMenuStrc.LstBrMdlSensStrc[shlfIdx].LstBrMdlRwStrc[rowIdx].LstBrMdlColStrc[colIdx].PrdId = oldStruc.LstBrMdlSensStrc[shlfIdx].LstBrMdlRwStrc[rowIdx].LstBrMdlColStrc[colIdx].PrdId;
                            newMenuStrc.LstBrMdlSensStrc[shlfIdx].LstBrMdlRwStrc[rowIdx].LstBrMdlColStrc[colIdx].Descnfg_Sensor = oldStruc.LstBrMdlSensStrc[shlfIdx].LstBrMdlRwStrc[rowIdx].LstBrMdlColStrc[colIdx].Descnfg_Sensor;
                            newMenuStrc.LstBrMdlSensStrc[shlfIdx].LstBrMdlRwStrc[rowIdx].LstBrMdlColStrc[colIdx].Descnfg_Colselect = oldStruc.LstBrMdlSensStrc[shlfIdx].LstBrMdlRwStrc[rowIdx].LstBrMdlColStrc[colIdx].Descnfg_Colselect;

                            foreach (MenuDetails mnDtls in mn.LstMenuDtls)
                            {
                                if(mnDtls.BarLocIds.Contains(oldId + "#") || mnDtls.BarLocIds.Contains(oldId.ToString()))
                                {
                                    mnDtls.BarLocIds = mnDtls.BarLocIds.Replace(oldId.ToString(), col.Descnfg_BarLocId.ToString());
                                }
                            }
                        }
                    }
                }
                menuList = mn.LstMenuDtls;
            }
            catch (Exception ex)
            {
                return (null, null);
            }
            return (newMenuStrc, menuList);
        }



        /// <summary>
        /// GP - New method for SaveBarMenuDetails
        /// SMR -- 03/08/2022 -  Save Bar Menu Info
        /// KRTK - 12/26/2023 - MS-43 - Added event generation on successfully inserting a product menu
        /// KRTK - 12/27/2023 - MS-43 - Added event generation on successfully editing a product menu
        /// KRTK - 01/11/2024 - MS-43 - Passing user name as null if user ID is not passed from UI
        /// KRTK - 03/01/2024 - MS-266 - Made changes update menu when it is not attached to any bar
        /// </summary>
        /// <param name="mn"></param>
        /// <returns></returns>
        public Comretvalues SaveBarMenuDetails(BarMenu mn)
        {
            Comretvalues cmrt = new();
             MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            EventOps evntOps = new(_appDflts);
            UserOps userops = new(_appDflts);
            BarModelOps bmo = new(_appDflts);
            int brmenuId = 0;
            try
            {
                if (mn.BarMenuId > 0)
                {
                    dictionputassvar.Add("int_BrMnuID", (int)DataTypeId.Int);
                    dictionputassvar.Add("var_MnuDtlsIds", (int)DataTypeId.VarChar);

                    string MnuDtlsIds = "";
                    if (mn.LstMenuDtls != null)
                        MnuDtlsIds = string.Join(',', mn.LstMenuDtls.Select(w => w.MnuDtlsId).ToList());

                    strbuild.Append("1" + helper_repository.colsep + mn.BarMenuId + helper_repository.colsep);
                    strbuild.Append("2" + helper_repository.colsep + MnuDtlsIds);

                    cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                    dst1 = db1.DBTransact("S5NTP.GetBrMnuLnkdSts", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);
                    if (dst1.Tables[0].Rows.Count > 0)
                        cmrt = new Comretvalues { Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() };
                    else
                        return cmrt = new Comretvalues { Comm_ErrorDesc = "-1|Failed" };
                }

                if(mn.OldBarModelId > 0)
                {
                    var result = mapJsonValueToUpdtLocID(mn);
                    if(result != (null, null))
                    {
                        mn.LstMenuDtls = result.Item2;
                        mn.BrMdlMnudef = result.Item1;
                    }
                    else
                        return cmrt = new Comretvalues { Comm_ErrorDesc = "-1|could not map the sensor values in the new menu structure" };
                }

                // if (mn.BarMenuId == 0 || cmrt.Comm_ErrorDesc.Contains("Success"))
                // {
                dictionputassvar = new();
                strbuild = new();
                cmddb = new();
                dst1 = new();
                cmrt = new();

                string stjson2 = JsonConvert.SerializeObject(mn.BrMdlMnudef);

                dictionputassvar.Add("int_BarMenuId", (int)DataTypeId.Int);
                dictionputassvar.Add("int_BarMenu_BarModelId", (int)DataTypeId.Int);
                dictionputassvar.Add("int_BarMenu_MenuID", (int)DataTypeId.Int);
                dictionputassvar.Add("var_BarMenu_Name", (int)DataTypeId.VarChar);
                dictionputassvar.Add("json_BarMenu_MdMnDf", (int)DataTypeId.Json);

                strbuild.Append("1" + helper_repository.colsep + mn.BarMenuId + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + mn.BarModelID + helper_repository.colsep);
                strbuild.Append("3" + helper_repository.colsep + mn.MenuID + helper_repository.colsep);
                strbuild.Append("4" + helper_repository.colsep + mn.Menu_Name + helper_repository.colsep);
                strbuild.Append("5" + helper_repository.colsep + stjson2);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.BarMenu_Save", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (Convert.ToInt32(dst1.Tables[0].Rows[0][0].ToString()) > 0)
                    {
                        brmenuId = Convert.ToInt32(dst1.Tables[0].Rows[0][0].ToString());

                        if (mn.LstMenuDtls.Count > 0)
                        {
                            SaveProductDtlsForBarMenu(mn.LstMenuDtls, brmenuId);
                            SaveBarMenuLocDtlsForBarLocation(mn.LstMenuDtls, brmenuId, mn.BrMdlMnudef);

                        }
                        cmrt = new Comretvalues { Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() };
                        if (!cmrt.Comm_ErrorDesc.Contains("-1"))
                        {
                            Users user = new();
                            List<Users> LstUsers = new();
                            if (mn.UserID > 0)
                            {
                                user.UserID = mn.UserID;
                                LstUsers = userops.GetUserInformation(user);
                                user = LstUsers.First();
                            }
                            // KRTK - 12/26/2023 - Added barmodel to description as per requirement
                            // KRTK - 01/03/2024 - Changed barmodel to menu name in the Edited product menu description as per requirement
                            // KRTK - 07/28/2025 - Added user ID to event
                            BarModel bm = bmo.GetBarmodel(new BarModel() { BarModelID = mn.BarModelID }).First();
                            Events evnt = new Events
                            {
                                Event_Type = mn.BarMenuId > 0 ? "Edited Product Menu" : "Added Product Menu",
                                Event_RoomID = 0,
                                Event_UserID = user.UserID,
                                Event_RoomNumber = "",
                                Event_UserName = user.User_FirstName,
                                Event_DoorCode = "NONE",
                                Event_SafeCode = "NONE",
                                Event_Desc = mn.BarMenuId > 0 ? "Edited Product Menu " + mn.Menu_Name + " Number of Entries: " + mn.LstMenuDtls.Count : "Added Product Menu " + mn.Menu_Name + " Bar Model " + bm.BarModel_Name + " Number of Entries: " + mn.LstMenuDtls.Count,
                                Event_CreateTime = DateTime.Now
                            };
                            evntOps.Events_Save(evnt);
                        }
                    }
                    else
                    {
                        cmrt = new Comretvalues { Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() };
                    }

                    // KRTK - 12/26/2024 - Added to update existing par level and price of products in the menu in case said menu is assigned to a bar
                    if (cmrt.Comm_ErrorDesc.Contains("Product menu is already associated with a bar"))
                    {
                        // We are fetching existing bar menu details info from the table to be used a reference check
                        BarMenu bmt = GetBarMenuDetails(mn)[0];

                        // We are making sure the data is fetched without any errors and checking if no of products is same in the menu from the UI
                        if (!bmt.ErrorDesc.StartsWith("-1") && bmt.LstMenuDtls.Count == mn.LstMenuDtls.Count)
                        {
                            for (int i = 0; i < bmt.LstMenuDtls.Count; i++)
                            {
                                // In case the product in the menu is altered, we are replacing it with existing product from the table to avoid updating existing product
                                if (bmt.LstMenuDtls[i].PrdId != mn.LstMenuDtls[i].PrdId || bmt.LstMenuDtls[i].Prd_ParLvl != mn.LstMenuDtls[i].Prd_ParLvl)
                                {
                                    mn.LstMenuDtls[i] = bmt.LstMenuDtls[i];
                                }
                                else
                                {
                                    // In case the product min level is greater than or equal to par level or less than 0, we are replacing it with existing min level from table
                                    if (mn.LstMenuDtls[i].Prd_MinLvl >= mn.LstMenuDtls[i].Prd_ParLvl || mn.LstMenuDtls[i].Prd_MinLvl < 0)
                                    {
                                        mn.LstMenuDtls[i].Prd_MinLvl = bmt.LstMenuDtls[i].Prd_MinLvl;
                                    }

                                    // In case the product price is less than 0, we are replacing it with existing price from table
                                    if (mn.LstMenuDtls[i].Prd_CstmrSlsPrc < 0)
                                    {
                                        mn.LstMenuDtls[i].Prd_CstmrSlsPrc = bmt.LstMenuDtls[i].Prd_CstmrSlsPrc;
                                    }
                                }
                            }
                            cmrt = SaveProductDtlsForBarMenu(mn.LstMenuDtls, mn.BarMenuId);
                            
                            // KRTK - 01/03/2025 - Added if block to know if barmenu is actually updated
                            if(cmrt.Comm_ErrorDesc.StartsWith("-1"))
                                cmrt.Comm_ErrorDesc = "-1|Barmenu update failed";
                            else
                                cmrt.Comm_ErrorDesc = "0|Barmenu updated successfully";

                        }
                        else
                            cmrt.Comm_ErrorDesc = "-1|Existing products cannot be updated in the Menu";

                        if (!cmrt.Comm_ErrorDesc.StartsWith("-1"))
                        {
                            Users user = new();
                            List<Users> LstUsers = new();
                            if (mn.UserID > 0)
                            {
                                user.UserID = mn.UserID;
                                LstUsers = userops.GetUserInformation(user);
                                user = LstUsers.First();
                            }

                            Events evnt = new Events
                            {
                                Event_Type = "Edited Product Menu",
                                Event_RoomID = 0,
                                Event_RoomNumber = "",
                                Event_UserName = user.User_FirstName,
                                Event_DoorCode = "NONE",
                                Event_SafeCode = "NONE",
                                Event_Desc = "Edited Product Menu " + mn.Menu_Name + " Number of Entries: " + mn.LstMenuDtls.Count,
                                Event_CreateTime = DateTime.Now
                            };
                            evntOps.Events_Save(evnt);
                        }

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
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- SaveBarMenuDetails", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- SaveBarMenuDetails" };
            }
            return cmrt;
        }




        /// <summary>
        /// SMR -- 07/04/2022 - Delete BarMenu Product details of a selected bar menu id
        /// </summary>
        /// <param name="BarMenuId"></param>
        /// <returns></returns>
        private Comretvalues DeleteBarMenuProductDtls(int BarMenuId)
        {
            Comretvalues cmrt = new();
             MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);

            try
            {
                dictionputassvar.Add("int_BarMenuId", (int)DataTypeId.Int);

                strbuild.Append("1" + helper_repository.colsep + BarMenuId);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.BarMenuDtls_Dlt", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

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
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - DeleteBarMenuProductDtls", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + " - DeleteBarMenuProductDtls" };
            }
            return cmrt;
        }

        /// <summary>
        /// SMR - 03/08/2022 - Save Product details with Sales category, Par level and Min Level for a bar menu 
        /// </summary>
        /// <param name="LstMnDtls">[List<MenuDetails>]</param>
        /// <param name="BarMenuId">int</param>
        /// <returns>
        /// ComretValues - Success(ID) fail(-1)
        /// /// </returns>
        private Comretvalues SaveProductDtlsForBarMenu(List<MenuDetails> LstMnDtls, int BarMenuId)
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
                //if (DeleteBarMenuProductDtls(BarMenuId).Comm_ErrorDesc.Split("|")[0].ToString() == "0")
                //{
                dictionputassvar.Add("int_BrMnuDtlsId", (int)DataTypeId.Int);
                dictionputassvar.Add("int_BrMnuDtls_BarMenuId", (int)DataTypeId.Int);
                dictionputassvar.Add("int_BrMnuDtls_PrdId", (int)DataTypeId.Int);
                dictionputassvar.Add("int_BrMnuDtls_SlsCtgryId", (int)DataTypeId.Int);
                dictionputassvar.Add("dec_BrMnuDtls_PrdPrc", (int)DataTypeId.Decimal);
                dictionputassvar.Add("int_BrMnuDtls_ParLvl", (int)DataTypeId.Int);
                dictionputassvar.Add("int_BrMnuDtls_MinLvl", (int)DataTypeId.Int);

                List<string> strlistholder = new List<string>();

                arrstrbuld = new string[LstMnDtls.Count];
                arrspname = new string[LstMnDtls.Count];
                arrtcmddb = new MySqlCommand[LstMnDtls.Count];

                foreach (MenuDetails s in LstMnDtls)
                {
                    //As before insert or update - deleting all existing recorrds - then no need pass existing MnuDtlsId 
                    strbuild.Append("1" + helper_repository.colsep + s.MnuDtlsId + helper_repository.colsep);
                    strbuild.Append("2" + helper_repository.colsep + BarMenuId + helper_repository.colsep);
                    strbuild.Append("3" + helper_repository.colsep + s.PrdId + helper_repository.colsep);
                    strbuild.Append("4" + helper_repository.colsep + s.SalesCategoryID + helper_repository.colsep);
                    strbuild.Append("5" + helper_repository.colsep + s.Prd_CstmrSlsPrc + helper_repository.colsep);
                    strbuild.Append("6" + helper_repository.colsep + s.Prd_ParLvl + helper_repository.colsep);
                    strbuild.Append("7" + helper_repository.colsep + s.Prd_MinLvl);

                    cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                    arrstrbuld[intCount] = strbuild.ToString();
                    arrtcmddb[intCount] = cmddb;
                    arrspname[intCount] = "S5NTP.BarMenudtls_Save";

                    strbuild = new StringBuilder();
                    cmddb = null;

                    intCount++;
                }
                dst1 = db1.DBTransact(arrspname, arrstrbuld, arrtcmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

                if (dst1.Tables.Count > 0)
                {
                    cmrt.Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString();
                }
                else
                    cmrt.Comm_ErrorDesc = "-1|Save Failed";
                //}
                //else
                //    cmrt.Comm_ErrorDesc = "0|Saved SuccessFully";

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- SaveProductDtlsForBarMenu", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- SaveProductDtlsForBarMenu" };
            }
            return cmrt;
        }

        /// <summary>
        /// SMR - 03/10/2022 - Get All/Individaul bar Menu info with Associated products and barmodel info
        /// </summary>
        /// <param name="mn">BarMenu</param>
        /// <returns>
        /// [List<BarMenu>] - bar Menu info with Products and barmodel info
        /// </returns>
        public List<BarMenu> GetBarMenuDetails(BarMenu mn)
        {
            List<BarMenu> LstMenu = new();
             MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            try
            {
                dictionputassvar.Add("int_BarMenuId", (int)DataTypeId.Int);

                strbuild.Append("1" + helper_repository.colsep + mn.BarMenuId);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.GetBarMenuInfo", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        if (mn.BarMenuId > 0)
                        {

                            LstMenu = GetPrdDetailsForBarMenu(dst1);
                        }
                        else
                            LstMenu = GetBarMenuList(dst1);
                    }
                    else
                    {
                        LstMenu = new List<BarMenu> { new BarMenu { ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() } };
                    }
                }
                else
                {
                    LstMenu = new List<BarMenu> { new BarMenu { ErrorDesc = "-1|No data found" } };
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GetBarMenuDetails", this.GetType().Name);
                LstMenu = new List<BarMenu> { new BarMenu { ErrorDesc = helper_repository.strinternalerror + "-GetBarMenuDetails" } };
            }
            return LstMenu;
        }

        /// <summary>
        /// Get bar menu details with associated products and bar model info
        /// CHAI - 10/17/2025 -   Added a flag that checks for the menuId whether bar is attached or not
        /// </summary>
        /// <param name="dst1">DataSet</param>
        /// <returns>
        /// [List<BarMenu>] - Menu info with Products and bar model info
        /// </returns>
        private List<BarMenu> GetPrdDetailsForBarMenu(DataSet dst1)
        {
            List<BarMenu> LstMenu = new();
            DataTable dt = dst1.Tables[0].AsEnumerable().GroupBy(r => r.Field<int>("BarMenuId")).Select(g => g.First()).CopyToDataTable();
            LstMenu = (from r in dt.AsEnumerable()
                       select new BarMenu
                       {
                           BarMenuId = helper_repository.CheckForDBNull(r["BarMenuId"]) ? Convert.ToInt32(r["BarMenuId"]) : 0,

                           Menu_Name = helper_repository.CheckForDBNull(r["BarMenu_Name"]) ? Convert.ToString(r["BarMenu_Name"]) : "",
                           BrMdlMnudef = helper_repository.CheckForDBNull(r["BarMenu_MdlMnuDef"]) ? (JsonConvert.DeserializeObject<BarModelMnuDef>(r["BarMenu_MdlMnuDef"].ToString())) : new BarModelMnuDef(),
                           MenuID = helper_repository.CheckForDBNull(r["MenuID"]) ? Convert.ToInt32(r["MenuID"]) : 0,
                           BarModelID = helper_repository.CheckForDBNull(r["BarModelID"]) ? Convert.ToInt32(r["BarModelID"]) : 0,
                           // BarModel_Name = helper_repository.CheckForDBNull(r["BarModel_Name"]) ? Convert.ToString(r["BarModel_Name"]) : "", // GP To get barmodel
                           LstMenuDtls = (from rw in dst1.Tables[0].AsEnumerable()
                                          where rw.Field<int>("BarMenuId") == Convert.ToInt32(r["BarMenuId"])
                                          select new MenuDetails
                                          {
                                              MnuDtlsId = helper_repository.CheckForDBNull(rw["BrMnuDtlsId"]) ? Convert.ToInt32(rw["BrMnuDtlsId"]) : 0,
                                              PrdId = helper_repository.CheckForDBNull(rw["MnuDtls_PrdId"]) ? Convert.ToInt32(rw["MnuDtls_PrdId"]) : 0,
                                              Prd_Name = helper_repository.CheckForDBNull(rw["Prd_Name"]) ? Convert.ToString(rw["Prd_Name"]) : "",
                                              Prd_Size = helper_repository.CheckForDBNull(rw["Prd_Size"]) ? Convert.ToString(rw["Prd_Size"]) : "",
                                              Prd_ParLvl = helper_repository.CheckForDBNull(rw["BrMnuDtls_ParLvl"]) ? Convert.ToInt32(rw["BrMnuDtls_ParLvl"]) : 0,
                                              Prd_MinLvl = helper_repository.CheckForDBNull(rw["BrMnuDtls_MinLvl"]) ? Convert.ToInt32(rw["BrMnuDtls_MinLvl"]) : 0,
                                              Prd_CstmrSlsPrc = helper_repository.CheckForDBNull(rw["BrMnuDtls_PrdPrc"]) ? Convert.ToDecimal(rw["BrMnuDtls_PrdPrc"]) : 0,
                                              SalesCategoryID = helper_repository.CheckForDBNull(rw["SalesCategoryID"]) ? Convert.ToInt32(rw["SalesCategoryID"]) : 0,
                                              SalesCategory_Name = helper_repository.CheckForDBNull(rw["SalesCategory_Name"]) ? Convert.ToString(rw["SalesCategory_Name"]) : "",
                                              BarLocIds = helper_repository.CheckForDBNull(rw["BarLocIDs"]) ? Convert.ToString(rw["BarLocIDs"]) : ""
                                          }).ToList(),
                           ISBarAttached = helper_repository.CheckForDBNull(r["IsBarAttached"]) ? Convert.ToInt32(r["IsBarAttached"]) : 0,
                           ErrorDesc = "0|Success"
                       }).ToList();
            return LstMenu;
        }

        /// <summary>
        /// get all bar menus list 
        /// </summary>
        /// <param name="dst1">DataSet</param>
        /// <returns>
        /// [List<BarMenu>] - all bar menu name with Id
        /// </returns>
        private List<BarMenu> GetBarMenuList(DataSet dst1)
        {
            List<BarMenu> LstMenu = new();
            LstMenu = (from rw in dst1.Tables[0].AsEnumerable()
                       select new BarMenu
                       {
                           BarMenuId = helper_repository.CheckForDBNull(rw["BarMenuId"]) ? Convert.ToInt32(rw["BarMenuId"]) : 0,
                           Menu_Name = helper_repository.CheckForDBNull(rw["BarMenu_Name"]) ? Convert.ToString(rw["BarMenu_Name"]) : "",
                           BarModel_Name = helper_repository.CheckForDBNull(rw["BarModel_Name"]) ? Convert.ToString(rw["BarModel_Name"]) : "",
                           ErrorDesc = "0|Success"
                       }).ToList();
            return LstMenu;
        }

        /// <summary>
        /// AP -- 14/03/2022 -- Get Menu Details By Barmodel ID 
        /// </summary>
        /// <returns>
        /// Stocking - Fail/success
        /// </returns>

        public List<BarMenu> Get_MenuByBarModelID(BarMenu brmu)
        {

             MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            List<BarMenu> LstBrmnu = new();




            try
            {

                dictionputassvar.Add("int_BarMenu_BarModelID", (int)DataTypeId.Int);
                strbuild.Append("1" + helper_repository.colsep + brmu.BarModelID);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());


                dst1 = db1.DBTransact("S5NTP.GetMenuByBarModelID", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);

                if (dst1.Tables[0].Rows.Count > 0)
                {

                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        LstBrmnu = GetMenuBarModelDtlsByID(dst1);
                    }
                    else
                    {

                        brmu.ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString();

                    }
                }
                else
                {

                    brmu.ErrorDesc = "-1|Save Failed";

                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - Get_MenuByBarModelID()", this.GetType().Name);
                brmu.ErrorDesc = helper_repository.strinternalerror + " - Get_MenuByBarModelID() ";
                LstBrmnu.Add(brmu);


            }
            return LstBrmnu;


        }

        /// <summary>
        /// Get Bar Menu details for a bar model
        /// </summary>
        /// <param name="dst">DataSet</param>
        /// <returns>List<BarMenu></returns>
        private List<BarMenu> GetMenuBarModelDtlsByID(DataSet dst)
        {

            List<BarMenu> LstMenu = new();
            LstMenu = (from rw in dst.Tables[0].AsEnumerable()
                       select new BarMenu
                       {
                           BarMenuId = helper_repository.CheckForDBNull(rw["BarMenuId"]) ? Convert.ToInt32(rw["BarMenuId"]) : 0,
                           BarModelID = helper_repository.CheckForDBNull(rw["BarMenu_BarModelId"]) ? Convert.ToInt32(rw["BarMenu_BarModelId"]) : 0,
                           MenuID = helper_repository.CheckForDBNull(rw["BarMenu_MenuID"]) ? Convert.ToInt32(rw["BarMenu_MenuID"]) : 0,
                           Menu_Name = helper_repository.CheckForDBNull(rw["BarMenu_Name"]) ? Convert.ToString(rw["BarMenu_Name"]) : "",
                           ErrorDesc = "0|Success"
                       }).ToList();
            return LstMenu;



        }

        /// <summary>
        /// ADH -- 14/08/2022 -  Copy Bar Menu Name based on Old BarMenuID
        /// </summary>
        /// <param name="mn">BarMenu</param>
        /// <returns>
        /// ComretValues - Success(ID) fail(-1/-3)
        /// </returns>
        public Comretvalues CopyBarMenu(BarMenu mn)
        {
            Comretvalues cmrt = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);


            try
            {
                dictionputassvar.Add("int_BarMenuIdOld", (int)DataTypeId.Int);
                dictionputassvar.Add("var_BarMenuName", (int)DataTypeId.VarChar);

                strbuild.Append("1" + helper_repository.colsep + mn.BarMenuId + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + mn.Menu_Name);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.BarMenu_Copy", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (Convert.ToInt32(dst1.Tables[0].Rows[0][0].ToString()) > 0)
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
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- SaveBarMenuName()", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- SaveBarMenuName()" };
            }
            return cmrt;
        }
        /// <summary>
        /// KRTK - 09/01/2023 - Gets all data from barmenulocdtls or a particular record using primary key
        /// </summary>
        /// <param name="bml">BarMenuLocDtls</param>
        /// <returns>
        /// [List<BarMenuLocDtls>] - List of records or a particular record from roomreflrinfo table
        /// </returns>
        public List<BarMenuLocDtls> GetBarMenuLocDtls(BarMenuLocDtls bml)
        {
            List<BarMenuLocDtls> LstBml = new();
             MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            try
            {
                dictionputassvar.Add("int_BrMLocId", (int)DataTypeId.Int);

                strbuild.Append("1" + helper_repository.colsep + bml.BrMLocId);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.GetBarMenuLocDtls", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        LstBml = getBarMenuLocDtlsDt(dst1);
                    }
                    else
                    {
                        LstBml = new List<BarMenuLocDtls> { new BarMenuLocDtls { ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() } };
                    }
                }
                else
                {
                    LstBml = new List<BarMenuLocDtls> { new BarMenuLocDtls { ErrorDesc = "-1|Failed" } };
                }
            }
            catch (Exception execp)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(execp, "Internal Server Error - GetBarMenuLocDtls", this.GetType().Name);
                LstBml = new List<BarMenuLocDtls> { new BarMenuLocDtls { ErrorDesc = "-1 | Internal Server Error - GetBarMenuLocDtls" } };
            }

            return LstBml;
        }

        private List<BarMenuLocDtls> getBarMenuLocDtlsDt(DataSet dst1)
        {
            List<BarMenuLocDtls> LstBml = new();
            DataTable dt = dst1.Tables[0].AsEnumerable().CopyToDataTable();
            LstBml = (from r in dt.AsEnumerable()
                      select new BarMenuLocDtls
                      {
                          BrMLocId = helper_repository.CheckForDBNull(r["BrMLocId"]) ? Convert.ToInt32(r["BrMLocId"]) : 0,

                          BarMenuId = helper_repository.CheckForDBNull(r["BrMLoc_BarMenuId"]) ? Convert.ToInt32(r["BrMLoc_BarMenuId"]) : 0,

                          PrdId = helper_repository.CheckForDBNull(r["BrMLoc_PrdId"]) ? Convert.ToInt32(r["BrMLoc_PrdId"]) : 0,

                          Prd_Name = helper_repository.CheckForDBNull(r["Prd_Name"]) ? Convert.ToString(r["Prd_Name"]) : "",

                          BrMLoc_BarLocId = helper_repository.CheckForDBNull(r["BrMLoc_BarLocId"]) ? Convert.ToInt32(r["BrMLoc_BarLocId"]) : 0,

                          ExpCdId = helper_repository.CheckForDBNull(r["ExpCdId"]) ? Convert.ToInt32(r["ExpCdId"]) : 0,

                          ExpCd_Desc = helper_repository.CheckForDBNull(r["ExpCd_Desc"]) ? Convert.ToString(r["ExpCd_Desc"]) : "",

                          ErrorDesc = "0|Success"

                      }).ToList();
            return LstBml;
        }

        /// <summary>
        /// KRTK - 09/01/2022 - Inserts/updates a record in barmenulocdtls table using primary key. 0 for insertion, ID for updation
        /// </summary>
        /// <param name="bml">BarMenuLocDtls</param>
        /// <returns>
        /// [Comretvalue] - Returns ID in error desc for insertion, 0 for updation, -1 for no matching record to update
        /// </returns>
        public Comretvalues SvBarMenuLocDtls(BarMenuLocDtls bml)
        {
            Comretvalues cmrt = new();
             MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);

            try
            {

                dictionputassvar.Add("int_BrMLocId", (int)DataTypeId.Int);
                dictionputassvar.Add("int_BrMLoc_BarMenuId", (int)DataTypeId.Int);
                dictionputassvar.Add("int_BrMLoc_PrdId", (int)DataTypeId.Int);
                dictionputassvar.Add("int_BrMLoc_BarLocId", (int)DataTypeId.Int);


                strbuild.Append("1" + helper_repository.colsep + bml.BrMLocId + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + bml.BarMenuId + helper_repository.colsep);
                strbuild.Append("3" + helper_repository.colsep + bml.PrdId + helper_repository.colsep);
                strbuild.Append("4" + helper_repository.colsep + bml.BrMLoc_BarLocId);


                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.BarMenuLocDtls_Save", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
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
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "-  SvBarMenuLocDtls", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "-  SvBarMenuLocDtls" };
            }
            return cmrt;
        }

        /// <summary>
        /// KRTK -- 10/01/2023 - Delete records from barmenulocdtls using Bar menu ID
        /// </summary>
        /// <param name="BarMenuId"></param>
        /// <returns>cmrt.Comm_ErrorDesc = 0 for success, -1 for no matching data or failure</returns>
        private Comretvalues DeleteBarMenuLocDtls(int BarMenuId)
        {
            Comretvalues cmrt = new();
             MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);

            try
            {
                dictionputassvar.Add("int_BarMenuId", (int)DataTypeId.Int);

                strbuild.Append("1" + helper_repository.colsep + BarMenuId);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.BarMenuLocDtls_Dlt", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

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
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - DeleteBarMenuLocDtls", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + " - DeleteBarMenuLocDtls" };
            }
            return cmrt;
        }


        /// <summary>
        /// GP - New method for createBarMenuLocDtlsObj to get empty bar id
        /// KRTK -- 10/01/2023 - Creates list of BarMenuLocDtls objects
        /// SMR -- 31/03/2023 - For Extened LocIds 'E' is concatinated in Post data , So if E found along with LocID, pass the ExtndPrd_Flg = 1 else 0
        /// </summary>
        /// <param name="md"></param>
        /// <param name="BarMenuId"></param>
        /// <param name="barModelMnuDef"></param>
        /// <returns></returns>
        private List<BarMenuLocDtls> createBarMenuLocDtlsObj(List<MenuDetails> md, int BarMenuId, BarModelMnuDef barModelMnuDef)
        {
            List<BarMenuLocDtls> bmld = new();

            List<int>? int_present = new();



            foreach (MenuDetails i in md)
            {
                BarMenuLocDtls obj = new();
                List<string>? x = i.BarLocIds.Split(helper_repository.Columnsep).ToList();

                for (int j = 0; j < x.Count; j++)
                {
                    byte extndFlg = x[j].Contains('E') ? (byte)1 : (byte)0;
                    int barLocId = x[j].Contains('E') ? Convert.ToInt32(x[j].Remove(x[j].Length - 1, 1)) : Convert.ToInt32(x[j]);
                    obj = new()
                    {
                        BarMenuId = BarMenuId,
                        PrdId = i.PrdId,
                        BrMLoc_BarLocId = barLocId,
                        ExtndPrd_Flg = extndFlg
                    };
                    bmld.Add(obj);
                    int_present.Add(barLocId);
                }
            }

            foreach (BarModelSensrSturc barModelSensrSturc in barModelMnuDef.LstBrMdlSensStrc)
            {
                foreach (BarModelRow barModelRow in barModelSensrSturc.LstBrMdlRwStrc)
                {
                    foreach (BarModelColSturc barModelColSturc in barModelRow.LstBrMdlColStrc)
                    {

                        if (!int_present.Contains(barModelColSturc.Descnfg_BarLocId))
                        {
                            BarMenuLocDtls obj = new()
                            {
                                BarMenuId = BarMenuId,
                                BrMLoc_BarLocId = barModelColSturc.Descnfg_BarLocId
                            };

                            bmld.Add(obj);
                        }
                    }
                }

            }



            return bmld;
        }



        /// <summary>
        /// GP - New Method for SaveBarMenuLocDtlsForBarLocation
        /// KRTK - 10/01/2023 - Deletes existing records in barmenulocdtls table using Bar menu ID then adds new details
        /// </summary>
        /// <param name="LstMnDtls"></param>
        /// <param name="BarMenuId"></param>
        /// <param name="barModelMnuDef"></param>
        /// <returns></returns>
        private Comretvalues SaveBarMenuLocDtlsForBarLocation(List<MenuDetails> LstMnDtls, int BarMenuId, BarModelMnuDef barModelMnuDef)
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
                //if (DeleteBarMenuLocDtls(BarMenuId).Comm_ErrorDesc.Split("|")[0].ToString() == "0")
                //{

                List<BarMenuLocDtls> LstBmld = createBarMenuLocDtlsObj(LstMnDtls, BarMenuId, barModelMnuDef);

                dictionputassvar.Add("int_BrMLocId", (int)DataTypeId.Int);
                dictionputassvar.Add("int_BrMLoc_BarMenuId", (int)DataTypeId.Int);
                dictionputassvar.Add("int_BrMLoc_PrdId", (int)DataTypeId.Int);
                dictionputassvar.Add("int_BrMLoc_BarLocId", (int)DataTypeId.Int);
                dictionputassvar.Add("ty_BrMLoc_ExtendPrdFlg", (int)DataTypeId.TinyInt);

                List<string> strlistholder = new List<string>();

                arrstrbuld = new string[LstBmld.Count];
                arrspname = new string[LstBmld.Count];
                arrtcmddb = new MySqlCommand[LstBmld.Count];

                foreach (BarMenuLocDtls s in LstBmld)
                {
                    strbuild.Append("1" + helper_repository.colsep + s.BrMLocId + helper_repository.colsep);
                    strbuild.Append("2" + helper_repository.colsep + s.BarMenuId + helper_repository.colsep);
                    strbuild.Append("3" + helper_repository.colsep + s.PrdId + helper_repository.colsep);
                    strbuild.Append("4" + helper_repository.colsep + s.BrMLoc_BarLocId + helper_repository.colsep);
                    strbuild.Append("5" + helper_repository.colsep + s.ExtndPrd_Flg);

                    cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                    arrstrbuld[intCount] = strbuild.ToString();
                    arrtcmddb[intCount] = cmddb;
                    arrspname[intCount] = "S5NTP.BarMenuLocDtls_Save";

                    strbuild = new StringBuilder();
                    cmddb = null;

                    intCount++;
                }
                dst1 = db1.DBTransact(arrspname, arrstrbuld, arrtcmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

                if (dst1.Tables.Count > 0)
                {
                    cmrt.Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString();
                }
                else
                    cmrt.Comm_ErrorDesc = "-1|Save Failed";
                //}
                //else
                //    cmrt.Comm_ErrorDesc = "0|Saved SuccessFully";

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- SaveBarMenuLocDtlsForBarLocation_new", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- SaveBarMenuLocDtlsForBarLocation_new" };
            }
            return cmrt;
        }

        /// <summary>
        /// GP - 05/15/2023 - Updates product quantity and Save Product Reference 
        /// </summary>
        /// <param name="Lst_MenuDetails"></param>
        /// <returns></returns>

        public Comretvalues Sv_ProRefQuantity(List<MenuDetails> Lst_MenuDetails)
        {
            Comretvalues cmrt = new();
             MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            string[] arrstrbuld;
            string[] arrspname;
            int intCount = 0;
            MySqlCommand[] arrtcmddb;
            try
            {
                List<MenuDetails> Lst_MenuDetails_new = Lst_MenuDetails.Where(m => m.AddedQuantity != 0 || m.RemovedQuantity != 0).ToList();
                if (Lst_MenuDetails_new.Count > 0)
                {
                    List<string> strlistholder = new List<string>();

                    arrstrbuld = new string[Lst_MenuDetails_new.Count];
                    arrspname = new string[Lst_MenuDetails_new.Count];
                    arrtcmddb = new MySqlCommand[Lst_MenuDetails_new.Count];


                    dictionputassvar.Add("int_PrdId", (int)DataTypeId.Int);
                    dictionputassvar.Add("int_Prd_QtyInStck", (int)DataTypeId.Int);
                    dictionputassvar.Add("var_Product_Reference", (int)DataTypeId.VarChar);
                    dictionputassvar.Add("int_Product_Adjustment", (int)DataTypeId.Int);

                    foreach (MenuDetails menuDetails in Lst_MenuDetails_new)
                    {
                        int Prd_ParLvl = menuDetails.Prd_ParLvl + menuDetails.AddedQuantity - menuDetails.RemovedQuantity;
                        if (menuDetails.PrdId != 0)
                        {
                            strbuild.Append("1" + helper_repository.colsep + menuDetails.PrdId + helper_repository.colsep);
                            strbuild.Append("2" + helper_repository.colsep + Prd_ParLvl + helper_repository.colsep);
                            strbuild.Append("3" + helper_repository.colsep + menuDetails.Product_Reference + helper_repository.colsep);
                            strbuild.Append("4" + helper_repository.colsep + (Prd_ParLvl - menuDetails.Prd_ParLvl));
                        }
                        else
                        {
                            cmrt.Comm_ErrorDesc = "-1|Some PrdId values have not passed";
                            return cmrt;
                        }

                        cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                        arrstrbuld[intCount] = strbuild.ToString();
                        arrtcmddb[intCount] = cmddb;
                        arrspname[intCount] = "S5NTP.Update_ProRefQuantity";

                        strbuild = new StringBuilder();
                        cmddb = null;

                        intCount++;
                    }
                    dst1 = db1.DBTransact(arrspname, arrstrbuld, arrtcmddb, S5NTPDBMngt.IsnLevel.ReadCommited);

                    if (dst1.Tables.Count > 0)
                    {
                        cmrt.Comm_ErrorDesc = "-1 | Save Failed";
                        for (int i = 0; i < dst1.Tables.Count; i++)
                        {
                            if (Convert.ToInt32(dst1.Tables[i].Rows[0][0]) > 0)
                            {
                                cmrt.Comm_ErrorDesc = dst1.Tables[i].Rows[0][0].ToString() + "|" + dst1.Tables[i].Rows[0][1].ToString();
                            }
                        }
                    }
                    else
                        cmrt.Comm_ErrorDesc = "-1|Save Failed";
                }
                else
                {
                    cmrt.Comm_ErrorDesc = "-1|No Bar Problems";
                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- Sv_ProRefQuantity", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- Sv_ProRefQuantity" };
            }
            return cmrt;
        }


        /// <summary>
        /// GP - 05/15/2023 - Gets Product details and latest Reference
        /// </summary>
        /// <returns></returns>
        public List<MenuDetails> Get_ProRefQuantity()
        {
            List<MenuDetails> LstMenuDetails = new();
             MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            try
            {


                dst1 = db1.DBTransact("S5NTP.Get_ProRef", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        LstMenuDetails = Get_ProRefQuantity(dst1.Tables[0]);
                    }
                    else
                    {
                        LstMenuDetails = new List<MenuDetails> { new MenuDetails { ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() } };
                    }
                }
                else
                {
                    LstMenuDetails = new List<MenuDetails> { new MenuDetails { ErrorDesc = "-1|Failed" } };
                }
            }
            catch (Exception execp)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(execp, "Internal Server Error - Get_ProRefQuantity", this.GetType().Name);
                LstMenuDetails = new List<MenuDetails> { new MenuDetails { ErrorDesc = "-1 | Internal Server Error - Get_ProRefQuantity" } };
            }

            return LstMenuDetails;
        }

        /// <summary>
        /// GP - 05/15/2023 - Gets Product details and latest Reference
        /// </summary>
        /// <param name="dst1"></param>
        /// <returns></returns>
        public List<MenuDetails> Get_ProRefQuantity(DataTable dst1)
        {
            List<MenuDetails> LstMenuDetails = new();

            LstMenuDetails = (from r in dst1.AsEnumerable()
                              select new MenuDetails
                              {
                                  PrdId = helper_repository.CheckForDBNull(r["PrdId"]) ? Convert.ToInt32(r["PrdId"]) : 0,
                                  Prd_Name = helper_repository.CheckForDBNull(r["Prd_Name"]) ? Convert.ToString(r["Prd_Name"]) : "",
                                  Prd_ParLvl = helper_repository.CheckForDBNull(r["Prd_QtyInStck"]) ? Convert.ToInt32(r["Prd_QtyInStck"]) : 0,
                                  Product_Reference = helper_repository.CheckForDBNull(r["Product_Reference"]) ? Convert.ToString(r["Product_Reference"]) : "",
                                  ErrorDesc = "0|Success"

                              }).ToList();

            return LstMenuDetails;
        }




        /// <summary>
        /// GP - 06/07/2023 - Updates Inspect mode in roombarinventorylocation of roomid and list of products.
        /// RD - 10/16/2023 - Optimized the way data is sent to stored proc
        /// KRTK - 02/27/2024 - [MS-265] - Optimized code further
        /// ADH -  05/22/2024 - If the bar is not released for inventory then errordesc was coming as null so now changed that to bar is not released errordesc
        /// KRTK - 07/24/2025 - Added inspect mode start event
        /// KRTK - 08/06/2025 - Passing UserID to pmsCmd object
        /// </summary>
        /// <param name="roomBarInventory_Inspect"></param>
        /// <returns></returns>
        public Comretvalues UpdateInspectMode(RoomBarInventory_Inspect roomBarInventory_Inspect)
        {
            Comretvalues cmrt = new();
             MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            string[] arrstrbuld;
            string[] arrspname;
            int intCount = 0;
            MySqlCommand[] arrtcmddb;
            Comretvalues comretvalues = new();
            string RmBrInv_ProductId_str = "";
            BarCmdWrpr pmsCmd = new();
            BarCommandOps brcmdOps = new(_appDflts);
            EventOps evntOps = new(_appDflts);
            UserOps usrOps = new(_appDflts);
            try
            {
                if (roomBarInventory_Inspect.Lst_RoomId.Count > 0)
                {
                    List<string> strlistholder = new List<string>();

                    arrstrbuld = new string[roomBarInventory_Inspect.Lst_RoomId.Count];
                    arrspname = new string[roomBarInventory_Inspect.Lst_RoomId.Count];
                    arrtcmddb = new MySqlCommand[roomBarInventory_Inspect.Lst_RoomId.Count];

                    dictionputassvar.Add("int_RmBrInv_RoomID", (int)DataTypeId.Int);
                    dictionputassvar.Add("var_RmBrInv_ProductId_str", (int)DataTypeId.VarChar);
                    //dictionputassvar.Add("int_nuofrows", (int)DataTypeId.Int);

                    // KRTK - 02/27/2024 - Below line is unnecessary as we are getting the list from UI already with inspect mode as 2 in all objects
                    //roomBarInventory_Inspect.Lst_productDtls_Inspects = roomBarInventory_Inspect.Lst_productDtls_Inspects.Where(w => w.RmBrInvLc_InspctMde == 2).ToList();

                    if (roomBarInventory_Inspect.Lst_productDtls_Inspects.Count > 0)
                    {
                        /* SMR 11/10/2023
                        * Builds data to send string with col and row seperator 
                            example 
                            Producidchar(201)inspectmodechar(204)
                            32char(201)0char(204)
                            33char(201)1char(204)                                
                        */
                        // KRTK - 02/27/2024 - Below line is unnecessary as we have a variable to represent inspect mode in SP
                        //RmBrInv_ProductId_str = String.Join("Ì", roomBarInventory_Inspect.Lst_productDtls_Inspects.Select(x => $"{x.RmBrInv_ProductId}É{x.RmBrInvLc_InspctMde}"));
                        RmBrInv_ProductId_str = String.Join(",", roomBarInventory_Inspect.Lst_productDtls_Inspects.Select(x => $"{x.RmBrInv_ProductId}"));

                    }


                    foreach (int introomid in roomBarInventory_Inspect.Lst_RoomId)
                    {
                        if (RmBrInv_ProductId_str == "" || RmBrInv_ProductId_str == null) RmBrInv_ProductId_str = "BLANK"; // SMR - Added to avoid error in MYSQL Param generator

                        strbuild.Append("1" + helper_repository.colsep + introomid + helper_repository.colsep);
                        strbuild.Append("2" + helper_repository.colsep + RmBrInv_ProductId_str);
                        //strbuild.Append("3" + helper_repository.colsep + intCount2);

                        cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                        arrstrbuld[intCount] = strbuild.ToString();
                        arrtcmddb[intCount] = cmddb;
                        arrspname[intCount] = "S5NTP.RmBrInvLocInspect_Updt";

                        strbuild = new StringBuilder();
                        cmddb = null;

                        intCount++;
                    }

                    dst1 = db1.DBTransact(arrspname, arrstrbuld, arrtcmddb, S5NTPDBMngt.IsnLevel.ReadCommited);

                    if (dst1.Tables.Count > 0)
                    {
                        for (int i = 0; i < dst1.Tables.Count; i++)
                        {
                            cmrt.Comm_ErrorDesc += helper_repository.Rowsep + dst1.Tables[i].Rows[0][0].ToString() + "|" + dst1.Tables[i].Rows[0][1].ToString();

                        }

                        List<string> lstofError = new List<string>();
                        lstofError = cmrt.Comm_ErrorDesc.Split(helper_repository.Rowsep).ToList();

                        if (lstofError.Count > 0)
                        {
                            if (lstofError.First() == helper_repository.Rowsep || lstofError.First() == "") lstofError.RemoveAt(0);

                            if (lstofError.Count > 0)
                            {
                                // lstofError = lstofError.Select(s => s.Replace(s, s.Substring(0, s.IndexOf('|')))).ToList();
                                List<string> successList = lstofError.Where(x => x.Contains("success")).Select(s => s.Replace(s, s.Substring(0, s.IndexOf('|')))).ToList();

                                List<string> failList = lstofError.Where(x => !x.Contains("success")).Select(s => s.Replace(s, s.Substring(0, s.IndexOf('|')))).ToList();

                                if (successList.Count > 0)
                                {
                                    Task.Run(() =>
                                    {
                                        pmsCmd = new()
                                        {
                                            BCS_CmdSrc = "INSPECT",
                                            BCW_RmIds = String.Join("#C!", successList.ToArray()),
                                            Token = helper_repository.GetRandomAlphaNumeric(9),
                                            BCW_CmdTyp = "SecurityUnlock",
                                            BCS_SubCmdType = "INSPECT",
                                            UserID = roomBarInventory_Inspect.UserID
                                        };

                                        brcmdOps.SendBarCommands(pmsCmd);
                                    });

                                    // KRTK - 07/24/2025 - Added for event generation
                                    string temp = usrOps.GetUserInformation(new Users() { UserID = roomBarInventory_Inspect.UserID }).First().User_FirstName;
                                    Events evnt = new Events
                                    {
                                        Event_Type = "Inspect Mode Start",
                                        Event_RoomID = 0,
                                        Event_RoomNumber = "",
                                        Event_UserID = roomBarInventory_Inspect.UserID,
                                        Event_UserName = $"{temp}",
                                        Event_DoorCode = "NONE",
                                        Event_SafeCode = "NONE",
                                        Event_Desc = $"Inspect mode started",
                                        Event_CreateTime = DateTime.Now
                                    };
                                    evntOps.Events_Save(evnt);

                                }


                                cmrt.Comm_ErrorDesc = "0|Total rooms updated : " + successList.Count + " out of " + lstofError.Count;

                            }

                        }
                    }
                    else
                    {
                        cmrt.Comm_ErrorDesc = "-1|Save Failed";
                    }
                }
                else
                {
                    cmrt.Comm_ErrorDesc = "-1| No Rooms are selected for inspect mode";
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "-  Update_RoomBarInventoryLocation_Inspect", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "-  Update_RoomBarInventoryLocation_Inspect" };
            }
            return cmrt;
        }

        /// <summary>
        /// Kokila - 12/04/2025 -Optimized UpdateInspectMode by passing RoomID and ProductID collections as CSV lists to the stored procedure instead of iterating room-by-room.
        /// This ensures batch processing and improves performance and result handling.
        /// </summary>
        /// <param name="roomBarInventory_Inspect"></param>
        /// <returns></returns>
        public Comretvalues UpdtInspectMode(RoomBarInventory_Inspect roomBarInventory_Inspect)
        {

            Comretvalues cmrt = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            BarCmdWrpr pmsCmd = new();
            BarCommandOps brcmdOps = new(_appDflts);
            EventOps evntOps = new(_appDflts);
            UserOps usrOps = new(_appDflts);

            try
            {
                if (roomBarInventory_Inspect.Lst_RoomId.Count > 0)
                {
                    string roomIdsCsv = string.Join(",", roomBarInventory_Inspect.Lst_RoomId);
                    string productIdsCsv = roomBarInventory_Inspect.Lst_productDtls_Inspects.Count > 0
                        ? string.Join(",", roomBarInventory_Inspect.Lst_productDtls_Inspects.Select(x => x.RmBrInv_ProductId))
                        : "";

                    // dictionputassvar.Add("var_RmBrInv_RoomID", (int)DataTypeId.VarChar);
                    // Kokila - 12/17/2025 - Modified to handle a larger number of RoomId
                    dictionputassvar.Add("var_RmBrInv_RoomID", (int)DataTypeId.LongText);
                    dictionputassvar.Add("var_RmBrInv_ProductId_str", (int)DataTypeId.VarChar);


                    string paramStr = $"1{helper_repository.colsep}{roomIdsCsv}{helper_repository.colsep}2{helper_repository.colsep}{productIdsCsv}";
                    cmddb = ReturnSqlCmdwithparams(dictionputassvar, paramStr);
                    cmddb.CommandText = "S5NTP.RmBrInvLocInspect_Update";

                    dst1 = db1.DBTransact(new string[] { cmddb.CommandText },
                                          new string[] { paramStr }, new MySqlCommand[] { cmddb },
                                          S5NTPDBMngt.IsnLevel.ReadCommited);

                    if (dst1.Tables.Count > 0)
                    {
                       
                   
                        List<string> lstofError = dst1.Tables[0]
                        .AsEnumerable()
                        .Select(r => $"{r["RoomID"]}|{r["ResultMsg"]}")
                        .ToList();
                        // Remove empty first element if exists
                        if (lstofError.Count > 0 && (string.IsNullOrEmpty(lstofError.First()) ||
                            lstofError.First() == helper_repository.Rowsep)) lstofError.RemoveAt(0);

                        // Separate success and failed rooms
                        List<string> successList = lstofError.Where(x => x.Contains("success", StringComparison.OrdinalIgnoreCase))
                                                             .Select(s => s.Split('|')[0])
                                                             .ToList();

                        List<string> failList = lstofError.Where(x => !x.Contains("success", StringComparison.OrdinalIgnoreCase))
                                                          .Select(s => s.Split('|')[0])
                                                          .ToList();


                        if (successList.Count > 0)
                        {
                            Task.Run(() =>
                            {
                                BarCmdWrpr pmsCmd = new()
                                {
                                    BCS_CmdSrc = "INSPECT",
                                    BCW_RmIds = string.Join("#C!", successList),
                                    Token = helper_repository.GetRandomAlphaNumeric(9),
                                    BCW_CmdTyp = "SecurityUnlock",
                                    BCS_SubCmdType = "INSPECT",
                                    UserID = roomBarInventory_Inspect.UserID
                                };
                                brcmdOps.SendBarCommands(pmsCmd);
                            });

                            string temp = usrOps.GetUserInformation(new Users() { UserID = roomBarInventory_Inspect.UserID }).First().User_FirstName;
                            Events evnt = new Events
                            {
                                Event_Type = "Inspect mode Start",
                                Event_RoomID = 0,
                                Event_RoomNumber = "",
                                Event_UserID = roomBarInventory_Inspect.UserID,
                                Event_UserName = $"{temp}",
                                Event_DoorCode = "NONE",
                                Event_SafeCode = "NONE",
                                Event_Desc = $"Inspect mode Started",
                                Event_CreateTime = DateTime.Now
                            };
                            evntOps.Events_Save(evnt);
                        }

                        cmrt.Comm_ErrorDesc = $"0|Total rooms updated : {successList.Count} out of {lstofError.Count}";
                    }
                    else
                    {
                        cmrt.Comm_ErrorDesc = "-1|Save Failed";
                    }
                }
                else
                {
                    cmrt.Comm_ErrorDesc = "-1| No Rooms are selected for inspect mode";
                }
                }
                catch (Exception ex)
                {
                    S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                    DataSet dstDB = new();
                    dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "-  Update_RoomBarInventoryLocation_Inspect", this.GetType().Name);
                    cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "-  Update_RoomBarInventoryLocation_Inspect" };
                }
                return cmrt;
            }



        /// <summary>
        /// SMR - 10/31/2023 - Clear all the inspect mode data
        /// KRTK - 12/31/2024 - Made changes to deal with selected rooms
        /// KRTK - 07/24/2025 - Added inspect mode end event
        /// KRTK - 08/06/2025 - Passing UserID to pmsCmd object
        /// KRTK - 08/08/2025 - Passing Room Id count to db
        /// </summary>
        /// <returns></returns>
        public Comretvalues ClearInspectModeData(RoomBarInventory_Inspect rbii)
        {
            Comretvalues cmrt = new();
             MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            BarCmdWrpr pmsCmd = new();
            BarCommandOps brcmdOps = new(_appDflts);
            UserOps usrOps = new(_appDflts);
            EventOps evntOps = new(_appDflts);
            try
            {
                dictionputassvar.Add("lt_Rooms", (int)DataTypeId.LongText);
                dictionputassvar.Add("int_NoofRooms", (int)DataTypeId.Int);

                strbuild.Append("1" + helper_repository.colsep + string.Join(helper_repository.rowsepdesc, rbii.Lst_RoomId) + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + rbii.Lst_RoomId.Count);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.ClearRmInvInspctMd", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

                if (dst1.Tables[0].Rows.Count > 0)
                {
                    cmrt = new Comretvalues { Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() };

                    if(helper_repository.CheckForDBNull(dst1.Tables[0].Rows[0][2]))
                    {
                        string roomIds = dst1.Tables[0].Rows[0][2].ToString();

                        Task.Run(() =>
                        {
                            pmsCmd = new()
                            {
                                BCS_CmdSrc = "INSPECT",
                                BCW_RmIds = roomIds.Replace(",", "#C!"),
                                Token = helper_repository.GetRandomAlphaNumeric(9),
                                BCW_CmdTyp = "SecurityLock",
                                BCS_SubCmdType = "INSPECT",
                                UserID = rbii.UserID
                            };

                            brcmdOps.SendBarCommands(pmsCmd);
                        });

                        // KRTK - 07/24/2025 - Added for event generation
                        string temp = usrOps.GetUserInformation(new Users() { UserID = rbii.UserID }).First().User_FirstName;
                        Events evnt = new Events
                        {
                            Event_Type = "Inspect Mode End",
                            Event_RoomID = 0,
                            Event_RoomNumber = "",
                            Event_UserID = rbii.UserID,
                            Event_UserName = $"{temp}",
                            Event_DoorCode = "NONE",
                            Event_SafeCode = "NONE",
                            Event_Desc = $"Inspect mode ended",
                            Event_CreateTime = DateTime.Now
                        };
                        evntOps.Events_Save(evnt);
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
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "-  ClearInspectModeData", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "-  ClearInspectModeData" };
            }
            return cmrt;
        }

        /// <summary>
        /// KRTK - 03/25/2024 - Gets product prices for a room
        /// </summary>
        /// <param name="rm">Room</param>
        /// <returns>
        /// List[Product] - products info
        /// </returns>
        public List<Product> GetPrdPrcsForRmMenus(Room rm)
        {
            List<Product> LstPrd = new();
             MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar1 = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            try
            {
                dictionputassvar1.Add("int_RoomID", (int)DataTypeId.Int);
                dictionputassvar1.Add("var_RoomNum", (int)DataTypeId.VarChar);

                strbuild.Append("1" + helper_repository.colsep + rm.RoomId + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + rm.RoomNumber);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar1, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.Get_PrdPrcsFrRmMnus", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        LstPrd = GetPrdPrcsFrRmMnus(dst1);
                    }
                    else
                    {
                        LstPrd = new List<Product> { new Product { ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() } };
                    }
                }
                else
                {
                    LstPrd = new List<Product> { new Product { ErrorDesc = "-1|Failed" } };
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - GetPrdPrcsForRmMenus", this.GetType().Name);
                LstPrd = new List<Product> { new Product { ErrorDesc = helper_repository.strinternalerror + " - GetPrdPrcsForRmMenus" } };
            }
            return LstPrd;
        }

        /// <summary>
        /// KRTK - 03/26/2024 - Gets products list from dataset
        /// Gets products list from dataset
        /// </summary>
        /// <param name="dst">DataSet</param>
        /// <returns>
        /// List[Product] - products info
        /// </returns>
        private List<Product> GetPrdPrcsFrRmMnus(DataSet dst)
        {
            List<Product> lstPrd = new();
            lstPrd = (from rw in dst.Tables[0].AsEnumerable()
                      select new Product
                      {
                          PrdId = helper_repository.CheckForDBNull(rw["BrMnuDtls_PrdId"]) ? Convert.ToInt32(rw["BrMnuDtls_PrdId"]) : 0,
                          Prd_Name = helper_repository.CheckForDBNull(rw["Prd_Name"]) ? Convert.ToString(rw["Prd_Name"]) : "",
                          Prd_CstmrSlsPrc = helper_repository.CheckForDBNull(rw["BrMnuDtls_PrdPrc"]) ? Convert.ToDecimal(rw["BrMnuDtls_PrdPrc"]) : 0,
                          ErrorDesc = "0|Success"
                      }).ToList();
            return lstPrd;
        }

        /// <summary>
        /// ADH -- 04/03/2024 - Delete records from Barmenu based on barmenuid
        /// </summary>
        /// <param name="BarMenuId"></param>
        /// <returns>cmrt.Comm_ErrorDesc = 0 for success, -1 for no matching data or failure</returns>
        public Comretvalues Barmenu_DelDtls(BarMenu brm)
        {
            Comretvalues cmrt = new();
             MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);

            try
            {
                dictionputassvar.Add("int_BarMenuId", (int)DataTypeId.Int);

                strbuild.Append("1" + helper_repository.colsep + brm.BarMenuId);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.BarMenuInfo_Del", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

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
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - Barmenu_DeleteDtls", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + " - Barmenu_DeleteDtls" };
            }
            return cmrt;
        }

        /// <summary>
        /// ADH -- 05/03/2022 -- Get only destocking prd name
        /// </summary>
        /// <returns>
        /// Product object
        /// </returns>
        public Product Get_DestockingPrdName()
        {
            //List<Stocking> Lststckng = new();
             MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            Product prd = new();
            try
            {
                dst1 = db1.DBTransact("S5NTP.GetDestckngPrdNm", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);

                if (dst1.Tables[0].Rows.Count > 0)
                {

                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        prd = GetOlyDestckngPrdNm(dst1);
                    }
                    else
                    {
                        prd.ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString();
                    }
                }
                else
                {
                    prd.ErrorDesc = "-1|Save Failed";
                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - Get_DestockingPrdName()", this.GetType().Name);
                prd.ErrorDesc = helper_repository.strinternalerror + " - Get_DestockingPrdName() ";
            }
            return prd;
        }

        /// <summary>
        /// get stocking details from dataset
        /// </summary>
        /// <param name="dst"></param>
        /// <returns></returns>
        private Product GetOlyDestckngPrdNm(DataSet dst)
        {
            Product prd = new()
            {
                PrdId = helper_repository.CheckForDBNull(dst.Tables[0].Rows[0]["PrdId"]) ? Convert.ToInt32(dst.Tables[0].Rows[0]["PrdId"]) : 0,
                ProductCategoryID = helper_repository.CheckForDBNull(dst.Tables[0].Rows[0]["Prd_ProductCategoryID"]) ? Convert.ToInt32(dst.Tables[0].Rows[0]["Prd_ProductCategoryID"]) : 0,
                ProductCategory_Name = helper_repository.CheckForDBNull(dst.Tables[0].Rows[0]["ProductCategory_CharID"]) ? Convert.ToString(dst.Tables[0].Rows[0]["ProductCategory_CharID"]) : "",
                SalesCategoryID = helper_repository.CheckForDBNull(dst.Tables[0].Rows[0]["Prd_SalesCategoryID"]) ? Convert.ToInt32(dst.Tables[0].Rows[0]["Prd_SalesCategoryID"]) : 0,
                SalesCategory_Name = helper_repository.CheckForDBNull(dst.Tables[0].Rows[0]["SalesCategory_CharID"]) ? Convert.ToString(dst.Tables[0].Rows[0]["SalesCategory_CharID"]) : "",
                Prd_Name = helper_repository.CheckForDBNull(dst.Tables[0].Rows[0]["Prd_Name"]) ? Convert.ToString(dst.Tables[0].Rows[0]["Prd_Name"]) : "",
                Prd_Size = helper_repository.CheckForDBNull(dst.Tables[0].Rows[0]["Prd_Size"]) ? Convert.ToString(dst.Tables[0].Rows[0]["Prd_Size"]) : "",
                Prd_ProductId = helper_repository.CheckForDBNull(dst.Tables[0].Rows[0]["Prd_ProductId"]) ? Convert.ToInt32(dst.Tables[0].Rows[0]["Prd_ProductId"]) : 0,
                Prd_Manfctr = helper_repository.CheckForDBNull(dst.Tables[0].Rows[0]["Prd_Manfctr"]) ? Convert.ToString(dst.Tables[0].Rows[0]["Prd_Manfctr"]) : "",
                Prd_ExprtnPrd = helper_repository.CheckForDBNull(dst.Tables[0].Rows[0]["Prd_ExprtnPrd"]) ? Convert.ToString(dst.Tables[0].Rows[0]["Prd_ExprtnPrd"]) : "",
                Prd_NxtAvlId = helper_repository.CheckForDBNull(dst.Tables[0].Rows[0]["Prd_NxtAvlId"]) ? Convert.ToByte(dst.Tables[0].Rows[0]["Prd_NxtAvlId"]) : (byte)0,
                Prd_QtyInStck = helper_repository.CheckForDBNull(dst.Tables[0].Rows[0]["Prd_QtyInStck"]) ? Convert.ToInt32(dst.Tables[0].Rows[0]["Prd_QtyInStck"]) : 0,
                Prd_ReOrdrLvl = helper_repository.CheckForDBNull(dst.Tables[0].Rows[0]["Prd_ReOrdrLvl"]) ? Convert.ToInt32(dst.Tables[0].Rows[0]["Prd_ReOrdrLvl"]) : 0,
                Prd_HtlCst = helper_repository.CheckForDBNull(dst.Tables[0].Rows[0]["Prd_HtlCst"]) ? Convert.ToDecimal(dst.Tables[0].Rows[0]["Prd_HtlCst"]) : 0,
                Prd_CstmrSlsPrc = helper_repository.CheckForDBNull(dst.Tables[0].Rows[0]["Prd_CstmrSlsPrc"]) ? Convert.ToDecimal(dst.Tables[0].Rows[0]["Prd_CstmrSlsPrc"]) : 0,
                Prd_HpyHrPrc = helper_repository.CheckForDBNull(dst.Tables[0].Rows[0]["Prd_HpyHrPrc"]) ? Convert.ToDecimal(dst.Tables[0].Rows[0]["Prd_HpyHrPrc"]) : 0,
                Prd_Status = helper_repository.CheckForDBNull(dst.Tables[0].Rows[0]["Prd_Status"]) ? Convert.ToByte(dst.Tables[0].Rows[0]["Prd_Status"]) : (byte)0,
                Prd_ExpryDt = helper_repository.CheckForDBNull(dst.Tables[0].Rows[0]["Prd_ExpryDt"]) ? Convert.ToDateTime(dst.Tables[0].Rows[0]["Prd_ExpryDt"]) : helper_repository.datetimedefault(),
                Prd_QtyInBr = helper_repository.CheckForDBNull(dst.Tables[0].Rows[0]["Prd_QtyInbars"]) ? Convert.ToInt32(dst.Tables[0].Rows[0]["Prd_QtyInbars"]) : 0,
                ErrorDesc = "0|Success"
            };
            return prd;
        }

        /// <summary>
        /// ADH -- 07/10/2024 - Delete individual product from associated product template 
        /// </summary>
        /// <param name="mnudtls"></param>
        /// <returns></returns>
        public Comretvalues Prd_Tmp_Prd_Dlt(MenuDetails mnudtls)
        {
            Comretvalues cmrt = new();
             MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);

            try
            {
                dictionputassvar.Add("int_MnuDtlsId", (int)DataTypeId.Int);
                dictionputassvar.Add("int_MnuDtls_PrdId", (int)DataTypeId.Int);

                strbuild.Append("1" + helper_repository.colsep + mnudtls.MnuDtlsId + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + mnudtls.PrdId);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.PrdTmpPrd_Del", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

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
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - Prd_Tmp_Prd_Dlt", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + " - Prd_Tmp_Prd_Dlt" };
            }
            return cmrt;
        }


    }
}
