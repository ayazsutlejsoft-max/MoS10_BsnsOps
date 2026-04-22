using ConfigurationBsnsOps;
using MenuBsnsOps;
using MySql.Data.MySqlClient;
using NTPS5.BsnsOps.BarEventsOps;
using NTPS5.BsnsOps.Model;
using NTPS5.BsnsOps.Model.Events;
using RefillBsnsOps;
using S5NTP.DBManagement;
using S5NTP.ErrorPublisher;
using S5NTP.MySQLCmdPrms;
using S5NTP.ResourcesBsnsOps;
using S5NTP.RoomsBsnsOps;
using System.Data;
using System.Text;
using UserBsnsOps;



namespace WebAttendantBsnsOps
{
    public class WebAttendantOps : MySQLCmdRet
    {
        private ApplicationDefaults _appDflts;

        // KRTK - 02/20/2024 - [MS-188] - Added to set priority value for the based
        private bool priority;
        List<string> priorityLst = new List<string>() { "DND", "GRS", "BNU", "BAR_NOT_USED" };
        public WebAttendantOps(ApplicationDefaults applicationDefaults)
        {
            _appDflts = applicationDefaults;
        }

        /// <summary>
        /// KRTK - 10/04/2023 - Gets data for web attendant screeen
        /// </summary>
        /// <param name="wa">WebAttendant</param>
        /// <returns>
        /// [List<WebAttendant>] - List of web attendant objects
        /// </returns>
        public List<WebAttendant> GetWebAttendantDtls(WebAttendant wa)
        {
            List<WebAttendant> LstWa = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            BarOps bops = new(_appDflts);
            RefillOps rfo = new(_appDflts);
            try
            {
                dictionputassvar.Add("varRmStartRng", (int)DataTypeId.VarChar);
                dictionputassvar.Add("varRmEndRng", (int)DataTypeId.VarChar);
                dictionputassvar.Add("intRflID", (int)DataTypeId.Int);
                dictionputassvar.Add("intRmSetID", (int)DataTypeId.Int);

                strbuild.Append("1" + helper_repository.colsep + wa.RmRngStrt + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + wa.RmRngEnd + helper_repository.colsep);
                strbuild.Append("3" + helper_repository.colsep + wa.RefillId + helper_repository.colsep);
                strbuild.Append("4" + helper_repository.colsep + wa.RoomSetID);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.GetWebAttendant", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {

                        LstWa = GetWebAttendantDt(dst1);
                        LstWa = LstWa.OrderBy(room => helper_repository.IsNumeric(room.Room_Number) ? 0 : 1)  // Sort numeric rooms first
                                .ThenBy(room => helper_repository.IsNumeric(room.Room_Number)
                                ? room.Room_Number.PadLeft(10, '0')   // Convert numeric to string and pad with zeros for correct numeric sorting
                                : new string(room.Room_Number.TakeWhile(char.IsLetter).ToArray()).ToUpper()) // Sort by prefix (if alphanumeric), ignorecase
                                .ThenBy(room => helper_repository.IsNumeric(room.Room_Number)
                                ? room.Room_Number.PadLeft(10, '0')   // Pad numeric part for proper sorting
                                : new string(room.Room_Number.SkipWhile(char.IsLetter).ToArray()).PadLeft(10, '0'))//Sort by numeric part after the prefix
                                .ToList();
                        //SMR - 11/21/2023 - Commented the below loop for now -- Will revisit this later when NOBAR situation comes
                        //foreach(WebAttendant wao in LstWa)
                        //{
                        //    foreach(WebAttendantBar wab in wao.webAttendantBars)
                        //    {
                        //        if (wao.webAttendantBars.Count > 0)
                        //        {
                        //            //SMR - 11/21/2023 - Not sure why "" is checked - need to revisit later(KRTK)
                        //            if (wab.RmBar_BarID == "")
                        //            {
                        //                continue;
                        //            }
                        //            Bar br = new Bar() { Bar_barId = wab.RmBar_BarID };
                        //            List<Bar> LstBr = bops.GetBarDtlsByBarId(br);
                        //            Reason r = rfo.GetRefillReason(LstBr.First());
                        //            wab.Bar_refillReason = (byte)(Reason)(r);
                        //            wab.Bar_refillReason_str = ((Reason)(r)).ToString();
                        //        }
                        //    }
                        //}
                    }
                    else
                    {
                        LstWa = new List<WebAttendant> { new WebAttendant { ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() } };
                    }
                }
                else
                {
                    LstWa = new List<WebAttendant> { new WebAttendant { ErrorDesc = "-1|No data found" } };
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GetWebAttendantDtls", this.GetType().Name);
                LstWa = new List<WebAttendant> { new WebAttendant { ErrorDesc = helper_repository.strinternalerror + "- GetWebAttendantDtls" } };
            }
            return LstWa;
        }

        /// KRTK - 02/20/2024 - [MS-188] - Added priority flag to WebAttendant object
        /// CHAI - 04/15/2026 - Changed RefillId from INT to BIGINT
        private List<WebAttendant> GetWebAttendantDt(DataSet dst1)
        {
            List<WebAttendant> LstWa = new();
            DataTable dt = dst1.Tables[0].AsEnumerable().GroupBy(r => r.Field<string>("Room_Number")).Select(g => g.First()).CopyToDataTable();
            LstWa = (from r in dt.AsEnumerable()
                      select new WebAttendant
                      {
                          RefillId = helper_repository.CheckForDBNull(r["RefillId"]) ? Convert.ToInt64(r["RefillId"]) : 0,
                          RoomId = helper_repository.CheckForDBNull(r["RoomID"]) ? Convert.ToInt32(r["RoomID"]) : 0,
                          Room_Number = helper_repository.CheckForDBNull(r["Room_Number"]) ? Convert.ToString(r["Room_Number"]) : "",
                          RmPms_Sts = helper_repository.CheckForDBNull(r["RmPms_Sts"]) ? Convert.ToByte(r["RmPms_Sts"]) : (byte)0,
                          AttdntREnt_StckngFee = helper_repository.CheckForDBNull(r["AttdntREnt_StckngFee"]) ? Convert.ToByte(r["AttdntREnt_StckngFee"]) : (byte)0,
                          webAttendantBars = getWebAttendantBarInfo(dst1, r),
                          priority = this.priority,
                          ErrorDesc = "0|Success"
                      }).ToList();
            return LstWa;
        }

        private List<WebAttendantBar> getWebAttendantBarInfo(DataSet dst1, DataRow r)
        {
            this.priority = false;
            List<WebAttendantBar> rd = (from rw in dst1.Tables[0].AsEnumerable()
                                   where rw.Field<string>("Room_Number") == Convert.ToString(r["Room_Number"])
                                   select new WebAttendantBar
                                   {
                                       Barid = helper_repository.CheckForDBNull(rw["Barid"]) ? Convert.ToInt32(rw["Barid"]) : 0,
                                       RmBar_BarID = helper_repository.CheckForDBNull(rw["RmBar_BarID"]) ? Convert.ToString(rw["RmBar_BarID"]) : "",
                                       Bar_refillReason = helper_repository.CheckForDBNull(rw["AttdntREnt_Reason"]) ? Convert.ToByte(rw["AttdntREnt_Reason"]) : (byte)2,
                                       Bar_refillReason_str = helper_repository.CheckForDBNull(rw["AttdntREnt_Reason"]) ? ((Convert.ToInt32(rw["AttdntREnt_Reason"]) > 0)
                                                                ?
                                            Enum.GetName(typeof(Reason), (Convert.ToInt32(rw["AttdntREnt_Reason"])))
                                            :
                                                "")
                                            :
                                                Reason.NO_REASON.ToString(),
                                       Bar_refillStatus_str = helper_repository.CheckForDBNull(rw["AttdntREnt_RmSts"]) ? Convert.ToString(rw["AttdntREnt_RmSts"]) : RoomRefillDataStatus.NOT_VISITED.ToString(),
                                       Bar_lastRefilled = helper_repository.CheckForDBNull(rw["Bar_lastRefilled"]) ? Convert.ToDateTime(rw["Bar_lastRefilled"]) : helper_repository.datetimedefault(),
                                       Room_last_refilled_by = helper_repository.CheckForDBNull(rw["Room_last_refilled_by"]) ? Convert.ToString(rw["Room_last_refilled_by"]) : "",
                                       Room_scheduled_to = helper_repository.CheckForDBNull(rw["Room_scheduled_to"]) ? Convert.ToString(rw["Room_scheduled_to"]) : "",
                                   }).ToList();
            rd.ForEach(w=>
            {
                if (this.priorityLst.Contains(w.Bar_refillStatus_str))
                    this.priority = true;
            });
            return rd;
        }


        /// <summary>
        /// KRTK - 10/04/2023 - Gets data for web attendant filters
        /// </summary>
        /// <returns>
        ///     WebAttendantFilter object
        /// </returns>
        public WebAttendantFilter GetWebAttendantFltDtls()
        {
            WebAttendantFilter Waf = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            try
            {


                dst1 = db1.DBTransact("S5NTP.GetWebAttendantFilters", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables.Count > 0)
                    {

                        Waf = GetWebAttendantFltDt(dst1);
                    }
                    else
                    {
                        Waf = new WebAttendantFilter { ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString()};
                    }
                }
                else
                {
                    Waf = new WebAttendantFilter { ErrorDesc = "-1|No data found" };
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + " - GetWebAttendantFltDtls", this.GetType().Name);
                Waf = new WebAttendantFilter { ErrorDesc = helper_repository.strinternalerror + " - GetWebAttendantFltDtls"};
                Waf.elapsed = "0 Hours 0 Mins";
            }
            return Waf;
        }

        /// <summary>
        /// KRTK - 01/16/2024 - MS-138 - Made changes to get refill data for web attendant
        /// </summary>
        /// <returns>
        ///     WebAttendantFilter object
        /// </returns>
        private WebAttendantFilter GetWebAttendantFltDt(DataSet dst1)
        {
            WebAttendantFilter Waf = new();
            if (dst1.Tables[0].Rows[0][0].ToString() == "0")
            {

                Waf.LstRmSet = getRoomSetInfo(dst1);
            }
            else
            {
                Waf.LstRmSet = new List<RoomSet> { new RoomSet { ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() } };
            }

            if (dst1.Tables[1].Rows[0][0].ToString() == "0")
            {

                Waf.LstRfl = getRefillInfo(dst1);
            }
            else
            {
                Waf.LstRfl = new List<Refill> { new Refill { ErrorDesc = dst1.Tables[1].Rows[0][0].ToString() + "|" + dst1.Tables[1].Rows[0][1].ToString() } };
            }

            // KRTK - 01/16/2024 - MS-138 - Added this block to get refill data for web attendant
            DataSet dst = GetRflDataForWeb();
            Waf.elapsed = "0 Hours 0 Mins";
            if (dst.Tables.Count > 0)
            {
                if (dst.Tables[0].Rows[0][0].ToString() == "0")
                {
                    Waf.refilled = Convert.ToInt32(dst.Tables[0].Rows[0][1]);
                    Waf.scheduled = Convert.ToInt32(dst.Tables[0].Rows[0][2]);
                    DateTime dt = helper_repository.CheckForDBNull(dst.Tables[0].Rows[0][3]) ? Convert.ToDateTime(dst.Tables[0].Rows[0][3]) : helper_repository.datetimedefault();
                    if (dt == helper_repository.datetimedefault())
                    {
                        Waf.elapsed = "0 Hours 0 Mins";
                    }
                    else
                    {
                        TimeSpan ts = DateTime.Now - dt;
                        Waf.elapsed = $"{Math.Floor(ts.TotalHours)} Hours {ts.Minutes} Mins";
                    }
                }
            }

            Waf.ErrorDesc = "0|Success";
            return Waf;
        }

        private List<RoomSet> getRoomSetInfo(DataSet dst1)
        {
            List<RoomSet> rs = new();
            rs = (from rw in dst1.Tables[0].AsEnumerable()
                  select new RoomSet
                  {
                      RoomSetID = helper_repository.CheckForDBNull(rw["RoomSetID"]) ? Convert.ToInt32(rw["RoomSetID"]) : 0,
                      RoomSet_Name = helper_repository.CheckForDBNull(rw["RoomSet_Name"]) ? Convert.ToString(rw["RoomSet_Name"]) : "",
                  }).ToList();
            return rs;
        }


        // CHAI - 04/15/2026 - Changed RefillId from INT to BIGINT
        private List<Refill> getRefillInfo(DataSet dst1)
        {
            List<Refill> rf= new();
            rf = (from rw in dst1.Tables[1].AsEnumerable()
                                select new Refill
                                {
                                    RefillId = helper_repository.CheckForDBNull(rw["RefillId"]) ? Convert.ToInt64(rw["RefillId"]) : 0,
                                    Refill_RefillerName = helper_repository.CheckForDBNull(rw["User_FirstName"]) ? Convert.ToString(rw["User_FirstName"] + " - " + Convert.ToDateTime(rw["Refill_CreatedDt"]).ToString("MM/dd/y h:mm tt")) : "",
                                    RoomSetIDs = helper_repository.CheckForDBNull(rw["RoomSetIDs"]) ? Convert.ToString(rw["RoomSetIDs"]) : ""
                                }).ToList();
            return rf;
        }

        /// <summary>
        /// KRTK - 14/06/2023 - Generates and saves an Adhoc sale
        /// SMR -   11/16/2023  - Added a formula changes for tax calculation
        /// KRTK -   12/20/2023  - If empty object received returning cmrt with appropriate errodesc
        /// KRTK -   01/04/2024  - Added happy hour calculation
        /// KRTK -   01/24/2024  - Modified code to generate sale even when no tax options configured or tax calculation failed
        /// KRTK -   02/07/2024  - Made changes to generate a sale even if happy hour options are not present, changed errordesc for product info if it fails to fetch
        /// SMR -  02/15/2024 - Under the Sale Price column, it will show the selling price instead of the happy hour price. But to the line total it will consider the happy hour price and calculations
        /// KRTK - 09/12/2024 - Made changes to deal with individual sale checks
        /// </summary>
        /// <param name="LstAh"></param>
        /// <returns>
        ///     Comretvalues object
        /// </returns>
        public Comretvalues SvAdhocSale(List<AdhocWebAttendant> LstAh)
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
            decimal taxes = 0;
            HappyHourOptionsWrapper hhp = new HappyHourOptionsWrapper();

            if (LstAh.Count == 0)
            {
                cmrt.Comm_ErrorDesc = "-1|No Ad Hoc Sales made";
                return cmrt;
            }

            MenuOps menuOps = new(_appDflts);
            ConfigurationOps cnfgOps = new(_appDflts);
            try
            {
                GlobalOption gbl = cnfgOps.GetGlobalOptionsDtls().First();
                hhp = cnfgOps.GetHappyHourOptionsDtls();
                // KRTK - 03/26/2024 - Added to get product prices from menus assigned to a room
                List<Product> LstPrd = menuOps.GetPrdPrcsForRmMenus(new Room { RoomId = LstAh.First().RoomId });

                if (gbl.GlbOpn_ChkType != null && gbl.GlbOpn_ChkType.Contains("Total"))
                {
                    arrstrbuld = new string[LstAh.Count];
                    arrspname = new string[LstAh.Count];
                    arrtcmddb = new MySqlCommand[LstAh.Count];
                }
                else
                {
                    arrstrbuld = new string[LstAh.Sum(w => w.PrdQty)];
                    arrspname = new string[LstAh.Sum(w => w.PrdQty)];
                    arrtcmddb = new MySqlCommand[LstAh.Sum(w => w.PrdQty)];
                }

                dictionputassvar.Add("int_RoomID", (int)DataTypeId.Int);
                dictionputassvar.Add("var_BarID", (int)DataTypeId.VarChar);
                dictionputassvar.Add("int_PrdID", (int)DataTypeId.Int);
                dictionputassvar.Add("int_PrdQty", (int)DataTypeId.Int);
                dictionputassvar.Add("bgnt_RefillID", (int)DataTypeId.BigInt);
                dictionputassvar.Add("dec_SrvcChrgTax", (int)DataTypeId.Decimal);
                dictionputassvar.Add("dec_SrvcChrgPrctg", (int)DataTypeId.Decimal);
                dictionputassvar.Add("dec_ExtendedPrice", (int)DataTypeId.Decimal);
                dictionputassvar.Add("dec_LineTotal", (int)DataTypeId.Decimal);
                dictionputassvar.Add("ty_UsedHHPrice", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("dec_taxField", (int)DataTypeId.Decimal);
                dictionputassvar.Add("int_UserID", (int)DataTypeId.Int);

                // KRTK - 02/07/2024 - Commented to make sure sale happens even when happy hour options are not available
                //if (hhp.ErrorDesc.Contains("-1"))
                //{
                //    cmrt.Comm_ErrorDesc = hhp.ErrorDesc;
                //    return cmrt;
                //}
                foreach (AdhocWebAttendant aw in LstAh)
                {
                    Product prd = new();
                    prd.PrdId = aw.PrdID;
                    prd = menuOps.GetProductInfo(prd).FirstOrDefault();

                    if (prd.ErrorDesc.Contains("-1"))
                    {
                        cmrt.Comm_ErrorDesc = "-1|Unable to generate sale as product info is missing";
                        return cmrt;
                    }

                    // KRTK - 03/26/2024 - Added to get product price from menus assigned to a room
                    if (LstPrd.First().ErrorDesc.Contains("0") && LstPrd.Where(w => w.PrdId == prd.PrdId).ToList().Count > 0)
                    {
                        prd.Prd_CstmrSlsPrc = LstPrd.Where(w => w.PrdId == prd.PrdId).ToList().FirstOrDefault().Prd_CstmrSlsPrc;
                    }

                    DateTime dt = DateTime.Now;
                    bool isHpyHr = false;

                    // KRTK - 02/07/2024 - Added to make sure happy hour options are present else we will proceed with no happy hour settings
                    if (!hhp.ErrorDesc.Contains("-1"))
                        isHpyHr = helper_repository.isItHappyHour(dt.DayOfWeek, dt, hhp);
                    decimal hpHrPrice = 0;
                    if (isHpyHr)
                    {
                        if (hhp.LstHpyHrFltr == null)
                        {
                            isHpyHr = false;
                        }
                        else
                        {
                            if (hhp.LstHpyHrFltr.First().HpyHrFltr_PriceFlag == 1)
                                hpHrPrice = prd.Prd_HpyHrPrc;
                            else if (hhp.LstHpyHrFltr.First().HpyHrFltr_PriceFlag == 2)
                            {
                                if (prd.SalesCategoryID != 0)
                                {
                                    int index = hhp.LstHpyHrFltr.FindIndex(w => w.SalesCategoryID == prd.SalesCategoryID);
                                    if (index > -1)
                                    {
                                        hpHrPrice = Math.Round(((100 - hhp.LstHpyHrFltr[index].HpyHrFltr_PerValue) / 100) * prd.Prd_CstmrSlsPrc, 2);
                                    }
                                    else
                                        isHpyHr = false;
                                }
                                else
                                    isHpyHr = false;
                            }
                            else
                                isHpyHr = false;
                        }
                    }

                    // KRTK - 09/12/2024 - Moved all logic related to taxes and param generation for stored procedure to this function
                    void calcTaxes(int Qty)
                    {
                        TaxCalc taxCalc = new();

                        // KRTK - 14/06/2023 - Happy hour price should go as BasePrice, as it is not implemented we are picking Prd_CstmrSlsPrc
                        // KRTK - 03/19/2024 - Happy hour price is implemented so if it is happy hour, happy hour price should go for tax calculation
                        taxCalc = menuOps.SalesCategoryTaxValue_Calc(new TaxCalc { SalesCategoryID = prd.SalesCategoryID, TaxCalc_BasePrice = (isHpyHr ? hpHrPrice : prd.Prd_CstmrSlsPrc) * Qty });
                        if (!taxCalc.ErrorDesc.Contains("-1"))
                        {
                            // KRTK - 14/06/2023 - Happy hour price should go for calculations below but it is not implemented
                            //aw.ExtendedPrice = prd.Prd_CstmrSlsPrc * aw.PrdQty;
                            //decimal taxes = taxCalc.LstTaxValues.Sum(s => s.TaxCalcDtls_CalcVal);
                            //aw.SrvcChrgTax = taxCalc.TaxCalc_SrvChrg;
                            //aw.SrvcChrgPrctg = taxCalc.TaxCalc_SrvChrgTx / 100;
                            //aw.LineTotal = aw.ExtendedPrice + taxes + aw.SrvcChrgTax + aw.SrvcChrgPrctg;

                            //SMR - 11/16/2023 - Changed the calculation as per new CR 
                            aw.ExtendedPrice = (isHpyHr ? hpHrPrice : prd.Prd_CstmrSlsPrc) * Qty;
                            taxes = taxCalc.LstTaxValues.Last().TaxPercentage_Total > 0 ? (taxCalc.LstTaxValues.Last().TaxPercentage_Total - aw.ExtendedPrice) : 0; // sum of all the taxes defined - sale price //Tax field
                            aw.SrvcChrgTax = taxCalc.TaxCalc_SrvcBasePrice * (taxCalc.LstSrvChrgTaxValues.Sum(s => s.TaxPercentage_Prcntg) / 100); // sum of all the taxes defined * Service
                            aw.SrvcChrgPrctg = taxCalc.TaxCalc_SrvcBasePrice; //Service Base Price  // Service Charge
                            aw.LineTotal = aw.ExtendedPrice + taxes + aw.SrvcChrgTax + aw.SrvcChrgPrctg;
                        }
                        else
                        {
                            //cmrt.Comm_ErrorDesc = taxCalc.ErrorDesc;
                            //return cmrt;
                            aw.ExtendedPrice = (isHpyHr ? hpHrPrice : prd.Prd_CstmrSlsPrc) * Qty;
                            aw.SrvcChrgTax = 0;
                            aw.SrvcChrgPrctg = 0;
                            aw.LineTotal = aw.ExtendedPrice;
                        }

                        aw.UsedHHPrice = isHpyHr ? (byte)1 : (byte)2;

                        strbuild.Append("1" + helper_repository.colsep + aw.RoomId + helper_repository.colsep);
                        strbuild.Append("2" + helper_repository.colsep + aw.Bar_barId + helper_repository.colsep);
                        strbuild.Append("3" + helper_repository.colsep + aw.PrdID + helper_repository.colsep);
                        strbuild.Append("4" + helper_repository.colsep + Qty + helper_repository.colsep);
                        strbuild.Append("5" + helper_repository.colsep + aw.RefillId + helper_repository.colsep);
                        strbuild.Append("6" + helper_repository.colsep + aw.SrvcChrgTax + helper_repository.colsep);
                        strbuild.Append("7" + helper_repository.colsep + aw.SrvcChrgPrctg + helper_repository.colsep);
                        //strbuild.Append("8" + helper_repository.colsep + (isHpyHr ? prd.Prd_CstmrSlsPrc : aw.ExtendedPrice) + helper_repository.colsep);
                        // KRTK - 01/13/2025 - Changed as per requirement
                        strbuild.Append("8" + helper_repository.colsep + aw.ExtendedPrice + helper_repository.colsep);
                        strbuild.Append("9" + helper_repository.colsep + aw.LineTotal + helper_repository.colsep);
                        strbuild.Append("10" + helper_repository.colsep + aw.UsedHHPrice + helper_repository.colsep);
                        strbuild.Append("11" + helper_repository.colsep + taxes + helper_repository.colsep);
                        strbuild.Append("12" + helper_repository.colsep + aw.UserID);

                        cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                        arrstrbuld[intCount] = strbuild.ToString();
                        arrtcmddb[intCount] = cmddb;
                        arrspname[intCount] = "S5NTP.AdHocSale_Save";

                        strbuild = new StringBuilder();
                        cmddb = new MySqlCommand();

                        intCount++;
                    }

                    // KRTK - 09/12/2024 - Added to deal with individual checks
                    if (gbl.GlbOpn_ChkType != null && gbl.GlbOpn_ChkType.Contains("Individual") && aw.PrdQty > 1)
                    {
                        for (int i = 0; i < aw.PrdQty; i++)
                        {
                            calcTaxes(1);
                        }
                    }
                    else
                    {
                        calcTaxes(aw.PrdQty);
                    }
                }

                dst1 = db1.DBTransact(arrspname, arrstrbuld, arrtcmddb, S5NTPDBMngt.IsnLevel.ReadCommited);

                if (dst1.Tables.Count > 0)
                {
                    for (int i = 0; i < dst1.Tables.Count; i++)
                    {
                        if (dst1.Tables[i].Columns.Count > 1)
                        {
                            cmrt.Comm_ErrorDesc = cmrt.Comm_ErrorDesc + dst1.Tables[i].Rows[0][0].ToString() + "|" + dst1.Tables[i].Rows[0][1].ToString() + "|";
                        }
                    }
                }
                else
                    cmrt.Comm_ErrorDesc = "-1|Save Failed";
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- SvAdhocSale", this.GetType().Name);
                cmrt.Comm_ErrorDesc = helper_repository.strinternalerror + "- SvAdhocSale";
            }
            return cmrt;
        }

        /// <summary>
        /// KRTK - 15/06/2023 - Gets data for web attendant sell or refill screen
        /// </summary>
        /// <param name="wa">WebAttendantSellOrRfl</param>
        /// <returns>
        /// [List<WebAttendantSellOrRfl>] - List of WebAttendantSellOrRfl objects
        /// </returns>
        public List<WebAttendantSellOrRfl> GetWebAttendantSellOrRfl(WebAttendantSellOrRfl wa)
        {
            List<WebAttendantSellOrRfl> LstWas = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            try
            {
                dictionputassvar.Add("int_Barid", (int)DataTypeId.VarChar);

                strbuild.Append("1" + helper_repository.colsep + wa.Barid);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.GetPrdInfoForWeb", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {

                        LstWas = GetWebAttendantSellOrRflDt(dst1);
                    }
                    else
                    {
                        LstWas = new List<WebAttendantSellOrRfl> { new WebAttendantSellOrRfl { ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() } };
                    }
                }
                else
                {
                    LstWas = new List<WebAttendantSellOrRfl> { new WebAttendantSellOrRfl { ErrorDesc = "-1|No data found" } };
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GetWebAttendantSellOrRfl", this.GetType().Name);
                LstWas = new List<WebAttendantSellOrRfl> { new WebAttendantSellOrRfl { ErrorDesc = helper_repository.strinternalerror + "- GetWebAttendantSellOrRfl" } };
            }
            return LstWas;
        }

        private List<WebAttendantSellOrRfl> GetWebAttendantSellOrRflDt(DataSet dst1)
        {
            List<WebAttendantSellOrRfl> LstWas = new();
            DataTable dt = dst1.Tables[0];
            LstWas = (from r in dt.AsEnumerable()
                     select new WebAttendantSellOrRfl
                     {
                         PrdID = helper_repository.CheckForDBNull(r["PrdId"]) ? Convert.ToInt32(r["PrdId"]) : 0,
                         Prd_Name = helper_repository.CheckForDBNull(r["Prd_Name"]) ? Convert.ToString(r["Prd_Name"]) : "",
                         ParLvl = helper_repository.CheckForDBNull(r["ParLvl"]) ? Convert.ToInt32(r["ParLvl"]) : 0,
                         QtyInBar = helper_repository.CheckForDBNull(r["QtyInBar"]) ? Convert.ToInt32(r["QtyInBar"]) : 0,
                         QtyInStck = helper_repository.CheckForDBNull(r["Prd_QtyInStck"]) ? Convert.ToInt32(r["Prd_QtyInStck"]) : 0,
                         ErrorDesc = "0|Success"
                     }).ToList();
            return LstWas;
        }

        /// <summary>
        /// KRTK - 19/06/2023 - Inserts room status from web attendant screen
        /// KRTK - 01/04/2024 - MS-136, MS-137 - Changed SP name to resolve the conflict
        /// ADH --  03/15/2024 - Added checks when stocking fee is selected from web attendants screen
        /// ADH --  11/11/2024 -  Added a check when stocking = 1 and stckobj.Stckng_ChrgReStckngFee == 1 then only save the data for stocking fee otherwise no
        /// ADH --  11/28/2024 -  Added a check LstattendantRefillsEvents.Count == 1 && stckobj.Stckng_ChrgReStckngFee == 0 && LstattendantRefillsEvents[0].AttdntRnt_StckngFee == 1 then show alert like The charge restocking fee is not checked in stocking fee
        /// MR  --  07/29/2025 - MS-1064, Removed the global scope of Events evnt = new(); and placed in the if block
        /// MR  --  08/28/2025 - MS-1064, Added the condition (LstattendantRefillsEvents.Count > 0 && stckobj.Stckng_ChrgReStckngFee == 0), to handle multiple destocking events when stocking fee is 0 
        /// MR  --  09/16/2025 - MS-1064, Added the condition (LstattendantRefillsEvents.Count > 0 && stckobj.Stckng_ChrgReStckngFee == 0 && LstattendantRefillsEvents.All(e => e.AttdntRnt_StckngFee == 1)),
        /// to handle multiple destocking events when stocking fee is 0
        /// </summary>
        /// <param name="LstattendantRefillsEvents"></param>
        /// <returns>
        ///     Comretvalues object
        /// </returns>  
        public Comretvalues InsAttendantRefillEvents(List<AttendantRefillEvents> LstattendantRefillsEvents)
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
            SaleOps slops = new(_appDflts);
            Sale sl = new();
            UserOps usrops = new(_appDflts);
            Stocking stckobj = new();
            //List<Product> Lstprd = new();
            Product prd = new();
            MenuOps mnuops = new(_appDflts);
            List<Users> LstUsr = new();
            Users usr = new();
            Comretvalues cmrt1 = new();
            //Events evnt = new();
            RoomsOps roomops = new(_appDflts);
            Room_new rmobj = new();
            EventOps evntops = new(_appDflts);
            TaxCalc taxCalc = new();
            decimal subtotal = 0, taxes = 0, serviceChrge = 0, serviceChrgTaxes = 0, total = 0;
            prd = mnuops.Get_DestockingPrdName();
            stckobj = usrops.Get_StockingDtls();
            //MenuOps mnuops = new(_appDflts);

            try
            {
                /*if(LstattendantRefillsEvents.Count == 1 && stckobj.Stckng_ChrgReStckngFee == 0 && LstattendantRefillsEvents[0].AttdntRnt_StckngFee == 1)
                {
                    cmrt.Comm_ErrorDesc = "-1|The charge restocking fee is not checked in stocking fee";
                    return cmrt;
                }*/
                if (LstattendantRefillsEvents.Count > 0 && stckobj.Stckng_ChrgReStckngFee == 0 && LstattendantRefillsEvents.All(e => e.AttdntRnt_StckngFee == 1))
                {
                    cmrt.Comm_ErrorDesc = "-1|The charge restocking fee is not checked in stocking fee";
                    return cmrt;
                }
                if (LstattendantRefillsEvents.Count > 0 )
                {
                    //ADH -- 11/28/2024 remove the records which are matching below conditions
                    LstattendantRefillsEvents = LstattendantRefillsEvents.Where(w => !(w.AttdntRnt_StckngFee == 1 && stckobj.Stckng_ChrgReStckngFee == 0)).ToList();

                    dictionputassvar.Add("int_AttdntREnt_RefillId", (int)DataTypeId.Int);
                    dictionputassvar.Add("int_AttdntREnt_UserID", (int)DataTypeId.Int);
                    dictionputassvar.Add("int_AttdntREnt_RoomID", (int)DataTypeId.Int);
                    dictionputassvar.Add("int_AttdntREnt_BarId", (int)DataTypeId.Int);
                    dictionputassvar.Add("var_AttdntREnt_RoomSts", (int)DataTypeId.VarChar);
                    dictionputassvar.Add("ty_AttdntREnt_StckngFee", (int)DataTypeId.TinyInt);
                    dictionputassvar.Add("ty_AttdntREnt_Reason", (int)DataTypeId.TinyInt);

                    arrstrbuld = new string[LstattendantRefillsEvents.Count];
                    arrspname = new string[LstattendantRefillsEvents.Count];
                    arrtcmddb = new MySqlCommand[LstattendantRefillsEvents.Count];

                    foreach (AttendantRefillEvents attendantRefillEvents in LstattendantRefillsEvents)
                    {

                            strbuild.Append("1" + helper_repository.colsep + attendantRefillEvents.AttdntREnt_RefillId + helper_repository.colsep);
                            strbuild.Append("2" + helper_repository.colsep + attendantRefillEvents.AttdntREnt_UserID + helper_repository.colsep);
                            strbuild.Append("3" + helper_repository.colsep + attendantRefillEvents.AttdntREnt_RoomID + helper_repository.colsep);
                            strbuild.Append("4" + helper_repository.colsep + attendantRefillEvents.AttdntREnt_BarId + helper_repository.colsep);
                            strbuild.Append("5" + helper_repository.colsep + (attendantRefillEvents.AttdntREnt_RoomSts != null ? attendantRefillEvents.AttdntREnt_RoomSts.GetValueOrDefault().ToString() : RoomRefillDataStatus.NOT_VISITED.ToString()) + helper_repository.colsep);
                            strbuild.Append("6" + helper_repository.colsep + attendantRefillEvents.AttdntRnt_StckngFee + helper_repository.colsep);
                            strbuild.Append("7" + helper_repository.colsep + (attendantRefillEvents.AttdntREnt_Reason != null ? (byte)attendantRefillEvents.AttdntREnt_Reason.GetValueOrDefault() : (byte)Reason.BAR_NOT_RELEASED));
                            cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                            arrstrbuld[intCount] = strbuild.ToString();
                            arrtcmddb[intCount] = cmddb;
                            arrspname[intCount] = "S5NTP.attendantrefilleventsweb_Ins";

                            strbuild = new StringBuilder();
                            cmddb = new MySqlCommand();
                            intCount++;
                       
                    }
                    dst1 = db1.DBTransact(arrspname, arrstrbuld, arrtcmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

                    if (dst1.Tables.Count > 0)
                    {

                        int x = 0;
                        for (int i = 0; i < dst1.Tables.Count; i++)
                        {
                            if (dst1.Tables[i].Columns.Count > 1)
                            {

                                if (!dst1.Tables[i].Rows[0][0].ToString().Contains("-1") && !dst1.Tables[i].Rows[0][1].ToString().ToLower().Contains("event"))
                                {   
                                    //When stocking fee is equal to 1 then store destocking information in sale table
                                    if (LstattendantRefillsEvents[x].AttdntRnt_StckngFee == 1 && stckobj.Stckng_ChrgReStckngFee == 1)
                                    {
                                        taxCalc = mnuops.SalesCategoryTaxValue_Calc(new TaxCalc { SalesCategoryID =     stckobj.SalesCategoryID, TaxCalc_BasePrice = stckobj.Stckng_Amount * 1 });

                                        if (!taxCalc.ErrorDesc.Contains("-1"))
                                        {
                                            subtotal = stckobj.Stckng_Amount * 1;
                                            serviceChrge = taxCalc.TaxCalc_SrvcBasePrice; //Service Base Price  // Service Charge
                                            taxes = taxCalc.LstTaxValues.Last().TaxPercentage_Total > 0 ? (taxCalc.LstTaxValues.Last().TaxPercentage_Total - subtotal) : 0;  // sum of all the taxes defined - sale price //Tax field
                                            serviceChrgTaxes = serviceChrge * (taxCalc.LstSrvChrgTaxValues.Sum(s => s.TaxPercentage_Prcntg) / 100); // sum of all the taxes defined * Service Charge //Service Charge tax
                                            total = subtotal + taxes + serviceChrge + serviceChrgTaxes;
                                        }
                                        else
                                        {

                                            subtotal = stckobj.Stckng_Amount * 1;
                                            total = subtotal + taxes + serviceChrge + serviceChrgTaxes;
                                        }


                                       
                                        usr.UserID = LstattendantRefillsEvents[x].AttdntREnt_UserID;
                                        LstUsr = usrops.GetUserInformation(usr);
                                        sl.Sale_BarId = LstattendantRefillsEvents[x].AttdntREnt_BarId;
                                        sl.Sale_RoomId = LstattendantRefillsEvents[x].AttdntREnt_RoomID;
                                        sl.Sale_UpdtType = "New";
                                        sl.Sale_SalesCategoryID = stckobj.SalesCategoryID;
                                        sl.Sale_ProductCategoryID = stckobj.ProductCategoryID;
                                        sl.Sale_Prd_ItemNo = int.Parse(stckobj.Stckng_PhoneID);
                                        sl.Sale_QtySold = 1;
                                        sl.Sale_CstmrSlsPrc = stckobj.Stckng_Amount;
                                        sl.Sale_SaleType = LstattendantRefillsEvents[x].AttdntREnt_RoomSts != null ? LstattendantRefillsEvents[x].AttdntREnt_RoomSts.GetValueOrDefault().ToString() : "";
                                        sl.Sale_PrdId = prd.PrdId;
                                        sl.Sale_Prd_ProductId = prd.Prd_ProductId;
                                        sl.Sale_User = LstUsr[0].User_FirstName;
                                        sl.Sale_SaleTimeStamp = DateTime.Now;
                                        sl.Sale_Status = "pending";
                                        sl.Sale_ChkSts = "posted";
                                        sl.SlsCtgryTx_SrcvChrgTax = serviceChrgTaxes; //Service Charge tax
                                        sl.TaxPercentage_Prcntg = taxes; // Tax field
                                        sl.SlsCtgryTx_SrcvChrgPrcng = serviceChrge; // Service Charge
                                        sl.Sale_LineTotal = total;
                                        cmrt1 = slops.SaveSaleDetails(sl);

                                        if(cmrt1.Comm_ErrorDesc.Contains("Save Successful"))
                                        {
                                            Events evnt = new();

                                            evnt.Event_RoomID     = LstattendantRefillsEvents[x].AttdntREnt_RoomID;
                                            evnt.Event_UserID     = LstUsr[0].UserID;
                                            evnt.Event_UserName   = LstUsr[0].User_FirstName;
                                            rmobj.RoomId = evnt.Event_RoomID;
                                            rmobj = roomops.GetIndividualRoomDtls_new(rmobj);
                                            evnt.Event_RoomNumber = rmobj.RoomNumber;
                                            evnt.Event_Type = "Sale";
                                            evnt.Event_DoorCode = "NONE";
                                            evnt.Event_SafeCode = "NONE";
                                            evnt.Event_CreateTime= DateTime.Now;
                                            evnt.Event_Desc = "Sale id: " + cmrt1.Comm_ErrorDesc.Split('|')[0] + " product: " + "Destocking Charge";
                                            evntops.Events_Save(evnt);


                                        }




                                    }
                                    x++;
                                }
                                else if (dst1.Tables[i].Rows[0][0].ToString().Contains("-1") && !dst1.Tables[i].Rows[0][1].ToString().ToLower().Contains("event"))
                                    x++;

                               cmrt.Comm_ErrorDesc = cmrt.Comm_ErrorDesc + dst1.Tables[i].Rows[0][0].ToString() + "|" + dst1.Tables[i].Rows[0][1].ToString() + "|";
                                
                            }
                        }
                       
                    }
                    else
                        cmrt.Comm_ErrorDesc = "-1|Failed";

                    
                }
                else
                {
                    cmrt.Comm_ErrorDesc = "-1|No data found";
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- InsAttendantRefillEvents", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- InsAttendantRefillEvents" };
            }
            return cmrt;
        }

        /// <summary>
        /// KRTK - 01/16/2024 - MS-138 - Added to get refill data for web attendant
        /// </summary>
        /// <returns>
        ///     DataSet object
        /// </returns>
        public DataSet GetRflDataForWeb()
        {
            MySqlCommand cmddb = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            try
            {
                dst1 = db1.DBTransact("S5NTP.GetRflDataForWeb", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + " - GetRflDataForWeb", this.GetType().Name);
            }
            return dst1;
        }
    }
}