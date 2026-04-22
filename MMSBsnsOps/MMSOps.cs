using MySql.Data.MySqlClient;
using Newtonsoft.Json;
using NTPS5.BsnsOps.Model;
using ReportsBsnsOps;
using S5NTP.DBManagement;
using S5NTP.ErrorPublisher;
using S5NTP.MySQLCmdPrms;
using S5NTP.ResourcesBsnsOps;
using Ste.MMS.Model.Comp;
using Ste.MMS.Model.POSAPI;
using Ste.MMS.Model.POSExport;
using System.Data;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
namespace MMSBsnsOps
{
    public class MMSOps : MySQLCmdRet
    {
        private ApplicationDefaults _appDflts;
        public MMSOps(ApplicationDefaults applicationDefaults)
        {
            _appDflts = applicationDefaults;
        }


        //public Comretvalues Save_SessionGeneration(SessionAuthentication obj)
        //{
        //    string Url = "";
        //    //Url = "https://www.minibarsmartsnax.com:8083/POS/GenSessionForLoc";
        //    Url = "http://localhost:58991/POS/GenSessionForLoc";
        //    //StringContent? content = null;
        //    HttpClient client = new HttpClient();
        //    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        //    SessionAuthentication obj1 = new();

        //    Comretvalues cmrt = new();

        //    HttpResponseMessage? response = null;


        //    //string postdata = "";
        //    try
        //    {

        //        Uri uri = new Uri(string.Format(Url, string.Empty));
        //        //postdata = JsonConvert.SerializeObject(obj);
        //        //content = new StringContent(postdata, Encoding.UTF8, "application/json");

        //        response = client.PostAsJsonAsync(uri, obj).Result;

        //        if (response.IsSuccessStatusCode)
        //        {
        //            string result = response.Content.ReadAsStringAsync().Result;
        //            obj1 = JsonConvert.DeserializeObject<SessionAuthentication>(result)!;
        //            if (obj1.ErrorDesc.Contains("Session generated successfully"))
        //            {
        //                cmrt.Comm_ErrorDesc = obj1.ErrorDesc;
        //                cmrt.SessionId = obj1.SessionId;

        //            }


        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        S5NTPErrorPublisher ErrorPublish = new(_appDflts);
        //        DataSet dstDB = new();
        //        dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - Save_SessionGeneration()", this.GetType().Name);
        //        cmrt.Comm_ErrorDesc = helper_repository.strinternalerror + "- Save_SessionGeneration()";
        //    }
        //    return cmrt;

        //}
     
        private JsonSerializerOptions retsonoptions()
        {
            JsonSerializerOptions x = new();
            x.PropertyNameCaseInsensitive = true;
            x.PropertyNamingPolicy = null;
            return x;
        }

        /// <summary>
        /// ADH - 05/09/2023 - This Method is used to Generate Session based on API Key
        /// </summary>
        /// <param name="sa"></param>
        /// <returns>
        /// it returns Success Message after it is generated the session 
        /// </returns>
        public SessionHandshake Gt_GenSession(SessionAuthentication sa)
        {
            //string Url = "";
            //Url = "https://www.minibarsmartsnax.com:8083/POS/GenSessionForLoc";
            //Url = "http://localhost:58991/POS/GenSessionForLoc";
            HttpClient client = new HttpClient();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            SessionHandshake shsk = new();      
            HttpResponseMessage? response = null;
            try
            {

                //Uri uri = new Uri(string.Format(helper_repository.MMSSessionGenApiUrl, string.Empty));
                Uri uri = new Uri(string.Format(_appDflts.MMSSERVICE == 1 ? helper_repository.MMSSessionGenApiUrl : helper_repository.LocalMMSSessionGenApiUrl, string.Empty));
                response = client.PostAsJsonAsync(uri, sa,retsonoptions()).Result;

                if (response.IsSuccessStatusCode)
                {
                    string result = response.Content.ReadAsStringAsync().Result;
                    shsk = JsonConvert.DeserializeObject<SessionHandshake>(result)!;
                    //if (obj1.ErrorDesc.Contains("Session generated successfully"))
                    //{
                    //    cmrt.Comm_ErrorDesc = obj1.ErrorDesc;
                    //    cmrt.SessionId = obj1.SessionId;

                    //}


                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - Gt_GenSession()", this.GetType().Name);
                shsk.ErrorDesc = helper_repository.strinternalerror + "- Gt_GenSession()";
            }
            return shsk;
        }

        /// <summary>
        /// ADH - 05/09/2023 - This Method is used to Save Master Product Export Report data to MMS
        /// </summary>
        /// <param name="posmsp"></param>
        /// <returns>
        /// it returns Success Message
        /// </returns>
        public Comretvalues Save_MasterProductExport(POSMasterProduct posmsp)
        {
            //string Url = "";
            //Url = "https://www.minibarsmartsnax.com:8083/POS/MapMstrPrdLst";
           //Url = "http://localhost:58991/POS/MapMstrPrdLst";
            HttpClient client = new HttpClient();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            Comretvalues cmrt = new();
            //helper_repository helper_Repository = new();
            HttpResponseMessage? response = null;

            try
            {

                Uri uri = new Uri(string.Format(_appDflts.MMSSERVICE == 1 ? helper_repository.MMSMstrPrdApiUrl : helper_repository.LocalMMSMstrPrdApiUrl, string.Empty));
                //response = client.PostAsJsonAsync(uri, posmstrprd, retsonoptions()).Result;
                var json = JsonConvert.SerializeObject(posmsp);
                var content = new StringContent(json, UTF8Encoding.UTF8, "application/json");

                response = client.PostAsync(uri, content).Result;
                if (response.IsSuccessStatusCode)
                {
                    string result = response.Content.ReadAsStringAsync().Result;
                    cmrt = JsonConvert.DeserializeObject<Comretvalues>(result)!;
                    //if (mmsobj.ErrorDesc.Contains("Success"))
                    //{
                    //    cmrt.Comm_ErrorDesc=cmrt.Comm_ErrorDesc;
                    //}


                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - Save_MasterProductExport()", this.GetType().Name);
                cmrt.Comm_ErrorDesc = helper_repository.strinternalerror + "- Save_MasterProductExport()";
            }
            return cmrt;
        }

        /// <summary>
        /// ADH - 05/09/2023 - This Method is used to generate Session for MMS Location based on Api Key
        /// </summary>
        /// <returns></returns>
        public SessionHandshake GtGenSessionForLoc()
        {
            //MMSOps mmsops = new(_appDflts);
            Comretvalues cmrt = new();
            Ste.MMS.Model.POSExport.SessionAuthentication sa = new();
            SessionHandshake shsk = new();
            try
            {
                sa = GetApiKeyFrmGlblOptn();
                if (sa.ErrorDesc.Contains("0|Success"))
                {
                    shsk = Gt_GenSession(sa);
                }



            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GtGenSessionForLoc", this.GetType().Name);
                shsk.ErrorDesc = helper_repository.strinternalerror + "- GtGenSessionForLoc";
            }
            return shsk;
        }




        /// <summary>
        /// ADH - 05/09/2023 - This Method is used to Save Master Product Export Report data to MMS
        /// </summary>
        /// <param name="posmsp"></param>
        /// <returns>
        /// it returns Success Message
        /// </returns>
        public Comretvalues Dlt_EomData(SessionAuthentication sa)
        {
            HttpClient client = new HttpClient();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            Comretvalues cmrt = new();
            HttpResponseMessage? response = null;

            try
            {

                Uri uri = new Uri(string.Format(_appDflts.MMSSERVICE == 1 ? helper_repository.MMSDltEOMApiUrl : helper_repository.LocalMMSDltEOMApiUrl, string.Empty));
                var json = JsonConvert.SerializeObject(sa);
                var content = new StringContent(json, UTF8Encoding.UTF8, "application/json");

                response = client.PostAsync(uri, content).Result;
                if (response.IsSuccessStatusCode)
                {
                    string result = response.Content.ReadAsStringAsync().Result;
                    cmrt = JsonConvert.DeserializeObject<Comretvalues>(result)!;
                    
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - Save_MasterProductExport()", this.GetType().Name);
                cmrt.Comm_ErrorDesc = helper_repository.strinternalerror + "- Save_MasterProductExport()";
            }
            return cmrt;
        }

        /// <summary>
        /// ADH - 25/10/2023 - This Method is used to Save Sales Analysis Export Report to MMS
        /// </summary>
        /// <param name="psdas4"></param>
        /// <returns>
        /// it returns Success Message
        /// </returns>
        public Comretvalues SaveSalesAnalysisExport(POSDAS4 psdas4)
        {
            //string Url = "";
            //Url = "https://www.minibarsmartsnax.com:8083/POS/GenSessionForLoc";
            //Url = "http://localhost:58991/POS/GenSessionForLoc";
            HttpClient client = new HttpClient();
            Comretvalues cmrt = new();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            HttpResponseMessage? response = null;
            try
            {

                Uri uri = new Uri(string.Format(_appDflts.MMSSERVICE == 1 ? helper_repository.MMSDAS4ApiUrl : helper_repository.LocalMMSDAS4ApiUrl, string.Empty));
                var json = JsonConvert.SerializeObject(psdas4);
                var content = new StringContent(json, UTF8Encoding.UTF8, "application/json");

                response = client.PostAsync(uri, content).Result;

                if (response.IsSuccessStatusCode)
                {
                    string result = response.Content.ReadAsStringAsync().Result;
                    cmrt = JsonConvert.DeserializeObject<Comretvalues>(result)!;


                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - SaveSalesAnalysisExport()", this.GetType().Name);
                cmrt.Comm_ErrorDesc = helper_repository.strinternalerror + "- SaveSalesAnalysisExport()";
            }
            return cmrt;
        }

        

        /// <summary>
        /// ADH - 05/09/2023 - This Method is used to Get Master Product Export data from db
        /// </summary>
        /// <param name="posmsp"></param>
        /// <returns>
        /// </returns>
        public POSMasterProduct GtMasterProductExport_new(POSMasterProduct posmsp)
        {
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            LocMenuItemInfo mmslc = new();
            posmsp.lstlocmenuitem = new();


            try
            {
                dst1 = db1.DBTransact("S5NTP.GetMasterProductExport", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        posmsp.APIKey = Convert.ToString(dst1.Tables[0].Rows[0]["GlbOpn_ApiKey"]);
                    }
                    else
                    {
                        posmsp.ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString();
                    }
                }

                posmsp.MonthRcrd_YearMonth = GenerateMonthRcrd_YearMonth();
                if (dst1.Tables[1].Rows.Count > 0)
                {
                    if (dst1.Tables[1].Rows[0][0].ToString() == "0")
                    {
                        //LocMenuItems locmnitms = new LocMenuItems();
                        List<LocMenuItemInfo> LstLcMnuItmInfo = new List<LocMenuItemInfo>();
                         LocMenuItemInfo LcMnuIrmInfo = new LocMenuItemInfo();
                        for (int i = 0; i < dst1.Tables[1].Rows.Count; i++)
                        {
                            LcMnuIrmInfo = new();
                            //mmslc.LMD_SellinggPrice = Convert.ToDecimal(dst1.Tables[1].Rows[i]["Prd_CstmrSlsPrc"]);
                            //mmslc.LMD_ItemCost = Convert.ToDecimal(dst1.Tables[1].Rows[i]["Prd_HtlCst"]);
                            //mmslc.Prd_Desc = Convert.ToString(dst1.Tables[1].Rows[i]["Prd_Name"]);
                            //mmslc.Prd_Size = Convert.ToString(dst1.Tables[1].Rows[i]["Prd_Size"]);
                            //mmslc.salesCtgry_Desc = Convert.ToString(dst1.Tables[1].Rows[i]["SalesCategory_Name"]);
                            //mmslc.PrdctCtgry_Desc = Convert.ToString(dst1.Tables[1].Rows[i]["ProductCategory_Name"]);
                            //obj.lstlocmenuitem.Add(mmslc);
                            LcMnuIrmInfo.LMD_SellinggPrice = Convert.ToDecimal(dst1.Tables[1].Rows[i]["Prd_CstmrSlsPrc"]);
                            LcMnuIrmInfo.LMD_ItemCost = Convert.ToDecimal(dst1.Tables[1].Rows[i]["Prd_HtlCst"]);
                            LcMnuIrmInfo.Prd_Desc = Convert.ToString(dst1.Tables[1].Rows[i]["Prd_Name"]);
                            LcMnuIrmInfo.Prd_Size = Convert.ToString(dst1.Tables[1].Rows[i]["Prd_Size"]);
                            LcMnuIrmInfo.salesCtgry_Desc = Convert.ToString(dst1.Tables[1].Rows[i]["SalesCategory_Name"]);
                            LcMnuIrmInfo.prdctCtgry_Desc= Convert.ToString(dst1.Tables[1].Rows[i]["ProductCategory_Name"]);
                            LcMnuIrmInfo.Brnd_Desc = "NONE";
                            LstLcMnuItmInfo.Add(LcMnuIrmInfo);
                        }
                        posmsp.lstlocmenuitem = LstLcMnuItmInfo;
                        posmsp.lstlocmenuitem.First().ErrorDesc = "0|Success";
                    }
                    else
                    {
                        posmsp.lstlocmenuitem = new List<LocMenuItemInfo> { new LocMenuItemInfo { ErrorDesc = dst1.Tables[1].Rows[0][0].ToString() + "|" + dst1.Tables[1].Rows[0][1].ToString() } };
                        //mnwp2.lstlocmenuitem = new List<MMSLocMenuItem> { new MMSLocMenuItem { ErrorDesc = dst1.Tables[1].Rows[0][0].ToString() + "|" + dst1.Tables[1].Rows[0][1].ToString() } };
                    }
                }
                else
                {
                    posmsp.lstlocmenuitem = new List<LocMenuItemInfo> { new LocMenuItemInfo { ErrorDesc = "-1|Data No data found" } };
                }
                posmsp.MenuInfo = new();
                if (dst1.Tables[2].Rows.Count > 0)
                {
                    if (dst1.Tables[2].Rows[0][0].ToString() == "0")
                    {
                        posmsp.MenuInfo.LM_NoOfRooms = Convert.ToInt32(dst1.Tables[2].Rows[0][1]);
                    }
                    else
                    {
                        posmsp.MenuInfo.ErrorDesc = dst1.Tables[2].Rows[0][0].ToString() + "|" + dst1.Tables[2].Rows[0][1].ToString();
                    }
                }
                else
                {
                    posmsp.MenuInfo.ErrorDesc = "-1|Data No data found";
                }
               
                
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - GtMasterProductExport_new", this.GetType().Name);
                posmsp.ErrorDesc = helper_repository.strinternalerror + " - GtMasterProductExport_new()";

            }
            return posmsp;

        }

        /// <summary>
        /// ADH - 05/09/2023 - This Method is used to Get Api Key From Global Options
        /// </summary>
        /// <returns></returns>
        public SessionAuthentication GetApiKeyFrmGlblOptn()
        {
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            SessionAuthentication sa= new();
            try
            {
                dst1 = db1.DBTransact("S5NTP.GetGblApiKey", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        sa.APIKey = Convert.ToString(dst1.Tables[0].Rows[0]["GlbOpn_ApiKey"]);
                        sa.ErrorDesc = "0|Success";
                    }
                    else
                    {
                        sa.ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString();
                    }
                }
                //obj.SessionId = "8d11080c6ab849a1";
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - GetApiKeyFrmGlblOptn", this.GetType().Name);
                sa.ErrorDesc = helper_repository.strinternalerror + " - GetApiKeyFrmGlblOptn()";

            }
            return sa;

        }

        /// <summary>
        /// ADH - 05/09/2023 - This Method is used to Get Refill Analysis Report Export from Db
        /// </summary>
        /// <returns></returns>
        public POSRA GetRefillAnalysisExport()
        {
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            POSRA posra = new();
            posra.Lstrefill = new();
            ReportsOps rpo = new(_appDflts);
            List<RefillActReport> LstRprt = new();
            RefillActReportFlt flt = new();

            var today = DateTime.Today;
            var month = new DateTime(today.Year, today.Month, 1);
            flt.StartDate = month.AddMonths(-1);
            // KRTK - 09/05/2025 - Adding timespan as 00:00:00 was going as input for end time leading to inaccurate data in the result
            flt.EndDate = month.AddDays(-1) + new TimeSpan(23, 59, 59);

            try
            {


                LstRprt = rpo.GtRefillActRprt(flt);
                foreach (RefillActReport rfactRprt in LstRprt)
                {
                    DlyRefill rfill = new();
                    if (rfactRprt.RAR_StrtDt.ToString("dd-MM-yyyy HH:mm:ss") == "01-01-0001 00:00:00")
                    {
                        rfill.DlyRefill_StrtDate = helper_repository.datetimedefaultforsql();
                    }
                    else
                    {
                        rfill.DlyRefill_StrtDate = rfactRprt.RAR_StrtDt;
                    }
                    if (rfactRprt.RAR_EndDt.ToString("dd-MM-yyyy HH:mm:ss") == "01-01-0001 00:00:00")
                    {
                        rfill.DlyRefill_EndDate = helper_repository.datetimedefaultforsql();
                    }
                    else
                    {
                        rfill.DlyRefill_EndDate = rfactRprt.RAR_EndDt;
                    }
                    rfill.DlyRefill_User = rfactRprt.RAR_UserName;
                    rfill.DlyRefill_Prepd = rfactRprt.RAR_Prpared;
                    rfill.DlyRefill_NtRefld = rfactRprt.RAR_NtRflled;
                    rfill.DlyRefill_Refld = rfactRprt.RAR_Refilled;
                    rfill.DlyRefill_Dnd = rfactRprt.RAR_Dnd;
                    rfill.DlyRefill_Effctv = rfactRprt.RAR_RflEffcny;
                    rfill.DlyRefill_Reflperdy = rfactRprt.RAR_RflPrDy;
                    rfill.DlyRefill_RflFlrtime = rfactRprt.RAR_RflTime;
                    rfill.DlyRefill_Vstd = rfactRprt.RAR_Visited;
                    try
                    {
                        rfill.DlyRefill_NoBrsPrHr = Math.Round(rfill.DlyRefill_Reflperdy / (decimal)((TimeSpan.ParseExact(rfill.DlyRefill_RflFlrtime, "hh\\:mm\\:ss", null).TotalSeconds) / 3600), 2);
                    }
                    catch (Exception)
                    {
                        rfill.DlyRefill_NoBrsPrHr = 0.00M;

                    }
                    posra.Lstrefill.Add(rfill);

                }
                posra.Lstrefill.First().ErrorDesc = "0|Success";
                posra.MonthRcrd_YearMonth = GenerateMonthRcrd_YearMonth();
                posra.ErrorDesc = "0|Success";
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - GetRefillAnalysisExport", this.GetType().Name);
                posra.ErrorDesc = helper_repository.strinternalerror + " - GetRefillAnalysisExport()";

            }

            return posra;

        }

        /// <summary>
        /// ADH - 05/09/2023 - This Method is used to generate previous Month Rcrd
        /// </summary>
        /// <returns></returns>

        public string GenerateMonthRcrd_YearMonth()
        {
            DateTime dt = DateTime.Now;
            dt = dt.AddMonths(-1);
            string MonthRcrd = "";
            MonthRcrd = dt.ToString("yyyy-M");
            return MonthRcrd;

        }

        /// <summary>
        /// ADH - 05/09/2023 - This Method is used to get Product sales Export Report Data
        /// </summary>
        /// <param name="posmsp"></param>
        /// <returns>
        /// it returns Success Message
        /// </returns>

        public POSPS GetProductSalesExport()
        {
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            POSPS psps = new POSPS();
            psps.Lstprodsum = new();
            psps.Lstprodsls = new();
            try
            {

                dst1 = db1.DBTransact("S5NTP.GetProductSalesExport", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        psps.APIKey = Convert.ToString(dst1.Tables[0].Rows[0]["GlbOpn_ApiKey"]);
                    }
                    else
                    {
                        psps.ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString();
                    }
                }

                if (dst1.Tables[1].Rows.Count > 0)
                {

                    if (dst1.Tables[1].Rows[0][0].ToString() == "0")
                    {
                        decimal TtlRvn = 0;
                        for (int i = 0; i < dst1.Tables[1].Rows.Count; i++)
                        {
                            Prodsales mmsprdsls = new();
                            mmsprdsls.ProductSales_Product_DescExcl = "NONE" + "#C!" + Convert.ToString(dst1.Tables[1].Rows[i]["Prd_Name"]) + "#C!" + Convert.ToString(dst1.Tables[1].Rows[i]["Prd_Size"]);
                            mmsprdsls.ProductSales_NofSales = Convert.ToInt32(dst1.Tables[1].Rows[i]["NoOfSales"]);
                            mmsprdsls.ProductSales_TtlCost = (mmsprdsls.ProductSales_NofSales) * (Convert.ToDecimal(dst1.Tables[1].Rows[i]["Sale_HtlCst"]));
                            //mmsprdsls.ProductSales_TtlCost = Convert.ToDecimal(dst1.Tables[1].Rows[i]["Sale_LineTotal"]);
                            mmsprdsls.ProductSales_ServChrg = (mmsprdsls.ProductSales_NofSales) * Convert.ToDecimal(dst1.Tables[1].Rows[i]["Sale_SrvcChrgTax"]);
                            mmsprdsls.ProductSales_Revn = (mmsprdsls.ProductSales_NofSales) * (Convert.ToDecimal(dst1.Tables[1].Rows[i]["Sale_CstmrSlsPrc"]));
                            //mmsprdsls.ProductSales_Revn = (Convert.ToDecimal(dst1.Tables[1].Rows[i]["Sale_HtlCst"])) * (Convert.ToDecimal(dst1.Tables[1].Rows[i]["Sale_CstmrSlsPrc"]));
                            mmsprdsls.ProductSales_GrsPrdSls = (mmsprdsls.ProductSales_Revn) + (mmsprdsls.ProductSales_ServChrg);
                            mmsprdsls.ProductSales_GrsPrft = (mmsprdsls.ProductSales_GrsPrdSls) - (mmsprdsls.ProductSales_TtlCost);
                            //mmsprdsls.ProductSales_GrsPrft = (mmsprdsls.ProductSales_GrsPrdSls) - (Convert.ToDecimal(dst1.Tables[1].Rows[i]["Sale_HtlCst"]));
                            try
                            {
                                // KRTK - 09/09/2025 - At most only 4 decimal places is allowed, hence rounding off the result
                                mmsprdsls.ProductSales_Grspercmrgn = Math.Round((mmsprdsls.ProductSales_GrsPrft / mmsprdsls.ProductSales_GrsPrdSls) * 100, 4);
                            }
                            catch(Exception ex)
                            {
                                mmsprdsls.ProductSales_Grspercmrgn = 0.0M;
                            }
                           
                            //mmsprdsls.ProductSales_PerctRvnTtl = (mmsprdsls.ProductSales_Revn / TtlRvn) * 100;
                            mmsprdsls.ErrorDesc = "0|Success";

                            psps.Lstprodsls.Add(mmsprdsls);
                            TtlRvn += mmsprdsls.ProductSales_Revn;
                           // need to be filled with actual data


                        }
                        foreach (Prodsales x in psps.Lstprodsls)
                        {
                            try
                            {
                                x.ProductSales_PerctRvnTtl = Math.Round((x.ProductSales_Revn / TtlRvn) * 100, 2);
                                //objposps.Lstprodsls.Add(x);
                            }
                            catch 
                            { 
                            
                            }
                        }
                        //objposps.Lstprodsum.Add(new Prodslssum());
                    }
                    else
                    {
                        psps.Lstprodsls = new List<Prodsales> { new Prodsales { ErrorDesc = dst1.Tables[1].Rows[0][0].ToString() + "|" + dst1.Tables[1].Rows[0][1].ToString() } };
                                              
                    }

                }
                else
                {
                    psps.Lstprodsls = new List<Prodsales> { new Prodsales { ErrorDesc = "-1|Data No data found" } };
                }
                psps.MonthRcrd_YearMonth = GenerateMonthRcrd_YearMonth();
                psps.ErrorDesc = "0|Success";
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - GetProductSalesExport", this.GetType().Name);
                psps.ErrorDesc = helper_repository.strinternalerror + " - GetProductSalesExport()";
            }
            return psps;
        }

        /// <summary>
        /// ADH - 05/09/2023 - This Method is used to Save Product Sales Report Export to MMS
        /// </summary>
        /// <param name="posmsp"></param>
        /// <returns>
        /// </returns>

        public Comretvalues Save_ProductSalesExport(POSPS psps)
        {
            //string Url = "";
            //Url = "https://www.minibarsmartsnax.com:8083/POS//PSExport";
            //Url = "http://localhost:58991/POS/PSExport";
            HttpClient client = new HttpClient();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            //POSPS mmsobj = new();
            Comretvalues cmrt = new();
            //helper_repository helper_Repository = new();
            HttpResponseMessage? response = null;

            try
            {
                Uri uri = new Uri(string.Format(_appDflts.MMSSERVICE == 1 ? helper_repository.MMSPrdSlsApiUrl : helper_repository.LocalMMSPrdSlsApiUrl, string.Empty));
                var json = JsonConvert.SerializeObject(psps);
                var content = new StringContent(json, UTF8Encoding.UTF8, "application/json");

                response = client.PostAsync(uri, content).Result;
                if (response.IsSuccessStatusCode)
                {
                    string result = response.Content.ReadAsStringAsync().Result;
                    cmrt = JsonConvert.DeserializeObject<Comretvalues>(result)!;
                    //if (mmsobj.ErrorDesc.Contains("Success"))
                    //{
                    //    cmrt.Comm_ErrorDesc=cmrt.Comm_ErrorDesc;
                    //}


                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - Save_ProductSalesExport()", this.GetType().Name);
                cmrt.Comm_ErrorDesc = helper_repository.strinternalerror + "- Save_ProductSalesExport()";
            }
            return cmrt;


        }

        /// <summary>
        /// ADH - 05/09/2023 - This Method is used to Save Refill Analysis Report Export to MMS
        /// </summary>
        /// <returns></returns>
        public Comretvalues Save_RefillAnlsys(POSRA posra)
        {
            //string Url = "";
            //Url = "https://www.minibarsmartsnax.com:8083/POS/RFExport";
            //Url = "http://localhost:58991/POS/RFExport";
            HttpClient client = new HttpClient();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            //helper_repository helper_Repository = new();
            //POSRA mmsobj = new();
            Comretvalues cmrt = new();
            HttpResponseMessage? response = null;

            try
            {
                //Uri uri = new Uri(string.Format(helper_repository.MMSRfillAlysApiUrl, string.Empty));
                Uri uri = new Uri(string.Format(_appDflts.MMSSERVICE == 1 ? helper_repository.MMSRfillAlysApiUrl : helper_repository.LocalMMSRfillAlysApiUrl, string.Empty));
                var json = JsonConvert.SerializeObject(posra);
                var content = new StringContent(json, UTF8Encoding.UTF8, "application/json");

                response = client.PostAsync(uri, content).Result;
                if (response.IsSuccessStatusCode)
                {
                    string result = response.Content.ReadAsStringAsync().Result;
                    cmrt = JsonConvert.DeserializeObject<Comretvalues>(result)!;
                    //if (mmsobj.ErrorDesc.Contains("Success"))
                    //{
                    //    cmrt.Comm_ErrorDesc=cmrt.Comm_ErrorDesc;
                    //}


                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - Save_ProductSalesExport()", this.GetType().Name);
                cmrt.Comm_ErrorDesc = helper_repository.strinternalerror + "- Save_ProductSalesExport()";
            }
            return cmrt;


        }

        /// <summary>
        /// ADH - 25/10/2023 - This Method is used to get Sales Analysis Export Report
        /// </summary>
        /// <returns>
        /// it returns Success Message
        /// </returns>

        public POSDAS4 GetSalesAnalysisExport()
        {
            POSDAS4 psdas4 = new();
            ReportsOps rpo = new(_appDflts);
            SalesAnalysisRprt Rprt = new();
            RefillActReportFlt flt = new();
            DlyAnlyS4Ctgry das4cty = new();
            psdas4.Lstanlstctgry = new();
            psdas4.DlyanalyS4 = new();

            var today = DateTime.Today;
            var month = new DateTime(today.Year, today.Month, 1);
            flt.StartDate = month.AddMonths(-1);
            // KRTK - 09/05/2025 - Adding timespan as 00:00:00 was going as input for end time leading to inaccurate data in the result
            flt.EndDate = month.AddDays(-1) + new TimeSpan(23, 59, 59);

            Rprt = rpo.GtSalesAnalysisRprt(flt);
            psdas4.DlyanalyS4.DlyAnlyS4_AllSls = Rprt.SA_AllSlsTx;
            psdas4.DlyanalyS4.DlyAnlyS4_Alwncs = Rprt.SA_Alwncs;
            psdas4.DlyanalyS4.DlyAnlyS4_ArtclsperChk = Rprt.SA_ArtclsperChk;
            psdas4.DlyanalyS4.DlyAnlyS4_ArtclsSld = Rprt.SA_ArtclsSld;
            psdas4.DlyanalyS4.DlyAnlyS4_AvgChck = Rprt.SA_AvgChck;
            psdas4.DlyanalyS4.DlyAnlyS4_Avgnoactbars = Rprt.SA_Avgnoactbars;
            psdas4.DlyanalyS4.DlyAnlyS4_AvgnoAttds = Rprt.SA_AvgnoAttds;
            psdas4.DlyanalyS4.DlyAnlyS4_Avlbarnts = Rprt.SA_Avlbarnts;
            psdas4.DlyanalyS4.DlyAnlyS4_Complmtr = Rprt.SA_Complmtr;
            psdas4.DlyanalyS4.DlyAnlyS4_CstGdsSold = Rprt.SA_CstGdsSold;
            psdas4.DlyanalyS4.DlyAnlyS4_GrsMrgn = Rprt.SA_GrsMrgn;
            psdas4.DlyanalyS4.DlyAnlyS4_GrsSls = Rprt.SA_GrsSlsTx;
            psdas4.DlyanalyS4.DlyAnlyS4_Nt_Sls = Rprt.SA_Nt_Sls;
            psdas4.DlyanalyS4.DlyAnlyS4_Occbarnts = Rprt.SA_Occbarnts;
            psdas4.DlyanalyS4.DlyAnlyS4_OccpPer = Rprt.SA_OccpPer;
            psdas4.DlyanalyS4.DlyAnlyS4_PriceperArtcl = Rprt.SA_PriceperArtcl;
            psdas4.DlyanalyS4.DlyAnlyS4_Prod_Sls_Excl_Tx = Rprt.SA_Prod_Sls_Excl_Tx;
            psdas4.DlyanalyS4.DlyAnlyS4_Prod_Sls_Incl_Tx = Rprt.SA_Prod_Sls_Incl_Tx;
            psdas4.DlyanalyS4.DlyAnlyS4_Prod_Sls_Tx = Rprt.SA_Prod_Sls_Tx;
            psdas4.DlyanalyS4.DlyAnlyS4_Seclckbbrnts = Rprt.SA_Seclckbbrnts;
            psdas4.DlyanalyS4.DlyAnlyS4_SlsPerInstRm = Rprt.SA_SlsPerInstRm;
            psdas4.DlyanalyS4.DlyAnlyS4_SlsPerocdRm = Rprt.SA_SlsPerocdRm;
            psdas4.DlyanalyS4.DlyAnlyS4_Srvc_Chrg_Excl_Tx = Rprt.SA_Srvc_Chrg_Excl_Tx;
            psdas4.DlyanalyS4.DlyAnlyS4_Srvc_Chrg_Incl_Tx = Rprt.SA_Srvc_Chrg_Incl_Tx;
            psdas4.DlyanalyS4.DlyAnlyS4_Srvc_Chrg_Tx = Rprt.SA_Srvc_Chrg_Tx;
            psdas4.DlyanalyS4.DlyAnlyS4_TtlHrsWrk = Rprt.SA_TtlHrsWrk;
            psdas4.DlyanalyS4.DlyAnlyS4_TtlRmsvstd = Rprt.SA_TtlRmsvstd;
            psdas4.DlyanalyS4.DlyAnlyS4_Ttl_Sls_Exxl_Tx = Rprt.SA_Ttl_Sls_Exxl_Tx;
            psdas4.DlyanalyS4.DlyAnlyS4_Unlckbrnts = Rprt.SA_Unlckbrnts;
            psdas4.DlyanalyS4.DlyAnlyS4_Usdbrnts = Rprt.SA_Usdbrnts;
            psdas4.DlyanalyS4.DlyAnlyS4_UtlzPer = Rprt.SA_UtlzPer;
            foreach(SalesCategoryAnalysis slcty in Rprt.SA_SlsCtrgy)
            {
                das4cty.DlyAnlyS4Ctgry_Cst = slcty.SCA_Cst;
                das4cty.DlyAnlyS4Ctgry_Cst_Per = slcty.SCA_CstPrcnt;
                das4cty.DlyAnlyS4Ctgry_Grs_Sls = slcty.SCA_GrssSls;
                das4cty.DlyAnlyS4Ctgry_Prod_Sls = slcty.SCA_PrdSls;
                das4cty.DlyAnlyS4Ctgry_Prod_Sls_Tx = slcty.SCA_PrdSlsTx;
                das4cty.DlyAnlyS4Ctgry_Qty = slcty.SCA_QtySld;
                das4cty.DlyAnlyS4Ctgry_Qty_Per = slcty.SCA_QtySldPrcnt;
                das4cty.DlyAnlyS4Ctgry_Srvc_Chrg = slcty.SCA_SrvChrg;
                das4cty.DlyAnlyS4Ctgry_Srvc_Chrg_Tx = slcty.SCA_SrvChrgTx;
                das4cty.DlyAnlyS4Ctgry_Ttl_Sls_Per = slcty.SCA_TtlSlsPrcnt;
                psdas4.Lstanlstctgry.Add(das4cty);
            }
            psdas4.Lstanlstctgry.First().ErrorDesc = "0|Success";
            psdas4.MonthRcrd_YearMonth = GenerateMonthRcrd_YearMonth();
            psdas4.DlyanalyS4.ErrorDesc = "0|Success";

            return psdas4;


        }
    }
}