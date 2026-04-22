using Microsoft.AspNetCore.Mvc;
using MMSBsnsOps;
using NTPS5.BsnsOps.Model;
using Ste.MMS.Model;
using Ste.MMS.Model.POSAPI;
using Ste.MMS.Model.POSExport;
using System.Diagnostics.Eventing.Reader;
using SessionAuthentication = Ste.MMS.Model.POSExport.SessionAuthentication;

namespace NTPS5.Controllers
{
    public class MMSController : Controller
    {
        private ApplicationDefaults appDflts;
        helper_repository helper = new();
        public MMSController(IOptions<ApplicationDefaults> ApplicationDefaults)
        {
            appDflts = new ApplicationDefaults();
            appDflts = ApplicationDefaults.Value;
        }
      

        /// <summary>
        /// ADH - 05/09/2023 - This Method is used to Save Master Product Export Report to MMS 
        /// </summary>
        /// <returns></returns>
        [Route("MMS/SvMapMstrPrdLst")]
        [HttpPost]
        public Comretvalues Save_MasterProductExPort()
        {
            MMSOps mmsops = new(appDflts);
            POSMasterProduct posmsp = new();
            SessionHandshake shsk = new();
            Comretvalues cmrt = new();
            try
            {
                shsk = mmsops.GtGenSessionForLoc();
                if(shsk.ErrorDesc.Contains("Session generated successfully"))
                {
                    posmsp.ErrorDesc = shsk.ErrorDesc;
                    //mmsobj1.APIKey = mmsobj2.APIKey;
                    posmsp.SessionId = shsk.SessionId;
                    //mmsobj1.MonthRcrd_YearMonth = mmsobj2.MonthRcrd_YearMonth;
                    posmsp = mmsops.GtMasterProductExport_new(posmsp);
                    if(posmsp.lstlocmenuitem.First().ErrorDesc.Contains("0|Success"))
                    {
                        cmrt = mmsops.Save_MasterProductExport(posmsp);
                    }

                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- Save_MasterProductExPort", this.GetType().Name);
                //mmsobj1.ErrorDesc = helper_repository.strinternalerror + "- GetBarProblems";
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- Save_MasterProductExPort" };
            }
            return cmrt;

        }

        /// <summary>
        /// ADH - 05/09/2023 - This Method is used to Save Product Sales Export Report to MMS 
        /// </summary>
        /// <returns></returns>
        [Route("MMS/SvPrdSlExport")]
        [HttpPost]
        public Comretvalues SvPrdSlExport()
        {
            MMSOps mmsops = new(appDflts);
            SessionHandshake shsk = new();
            POSPS psps = new();
            Comretvalues cmrt = new();
            try
            {
                shsk = mmsops.GtGenSessionForLoc();
                if (shsk.ErrorDesc.Contains("Session generated successfully"))
                {
                    psps = mmsops.GetProductSalesExport();
                    psps.SessionId = shsk.SessionId;
                    if (psps.Lstprodsls.First().ErrorDesc.Contains("0|Success"))
                    {
                        cmrt = mmsops.Save_ProductSalesExport(psps);
                    }

                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- SvPrdSlExport", this.GetType().Name);
                //mmsobj1.ErrorDesc = helper_repository.strinternalerror + "- GetBarProblems";
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- SvPrdSlExport" };
            }
            return cmrt;

        }

        //[Route("MMS/GtMasterProductExPort")]
        //[HttpPost]

        //public POSMasterProduct GetMasterProductExPortDtls()
        //{
        //    MMSOps mmsops = new(appDflts);
        //    POSMasterProduct posmsp = new();
        //    SessionHandshake shsk = new();
        //    try
        //    {
        //        shsk = GtGenSessionForLoc();
        //        if (shsk.ErrorDesc.Contains("Session generated successfully"))
        //        {
        //            posmsp.ErrorDesc = shsk.ErrorDesc;
        //            //obj.APIKey = obj2.APIKey;
        //            posmsp.SessionId = shsk.SessionId;
        //            //obj.MonthRcrd_YearMonth = obj2.MonthRcrd_YearMonth;                     
        //            posmsp = mmsops.GtMasterProductExport_new(posmsp);
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        S5NTPErrorPublisher ErrorPublish = new(appDflts);
        //        DataSet dstDB = new();
        //        dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GetMasterProductExPortDtls", this.GetType().Name);
        //        posmsp.ErrorDesc = helper_repository.strinternalerror + " - GetMasterProductExPortDtls()";
        //    }
        //    return posmsp;
        //}

        //[Route("MMS/GtRAExport")]
        //[HttpPost]

        //public POSRA GtRAExportDtls()
        //{
        //    MMSOps mmsops = new(appDflts);
        //    POSRA obj = new();

        //    try
        //    {
        //        obj = mmsops.GetRefillAnalysisExport();

        //    }
        //    catch (Exception ex)
        //    {
        //        S5NTPErrorPublisher ErrorPublish = new(appDflts);
        //        DataSet dstDB = new();
        //        dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GtRAExportDtls", this.GetType().Name);
        //        obj.ErrorDesc = helper_repository.strinternalerror + " - GtRAExportDtls()";
        //    }
        //    return obj;
        //}

        //[Route("MMS/GtPSExport")]
        //[HttpPost]

        //public POSPS GtPSAExportDtls()
        //{
        //    MMSOps mmsops = new(appDflts);
        //    POSPS pospsobj = new();

        //    try
        //    {

        //        pospsobj = mmsops.GetProductSalesExport();


        //    }
        //    catch (Exception ex)
        //    {
        //        S5NTPErrorPublisher ErrorPublish = new(appDflts);
        //        DataSet dstDB = new();
        //        dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GtPSAExportDtls", this.GetType().Name);
        //        pospsobj.ErrorDesc = helper_repository.strinternalerror + " - GtPSAExportDtls()";
        //    }
        //    return pospsobj;
        //}


        /// <summary>
        /// ADH - 05/09/2023 - This Method is used to Save Refill Analysis Export Report to MMS 
        /// </summary>
        /// <returns></returns>
        [Route("MMS/SvRAExport")]
        [HttpPost]
        public Comretvalues SvrcRAExport()
        {
            MMSOps mmsops = new(appDflts);
            SessionHandshake shsk = new();
            POSRA posra = new();
            SessionAuthentication sa = new();
            Comretvalues cmrt = new();
            try
            {
                shsk = mmsops.GtGenSessionForLoc();
                if (shsk.ErrorDesc.Contains("Session generated successfully"))
                {
                    posra = mmsops.GetRefillAnalysisExport();
                    posra.SessionId = shsk.SessionId;
                    sa = mmsops.GetApiKeyFrmGlblOptn();                 
                    posra.APIKey = sa.APIKey;
                    if (posra.Lstrefill.First().ErrorDesc.Contains("0|Success"))
                    {
                        cmrt = mmsops.Save_RefillAnlsys(posra);
                    }

                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- SvRAExport", this.GetType().Name);
                //mmsobj1.ErrorDesc = helper_repository.strinternalerror + "- GetBarProblems";
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- SvRAExport" };
            }
            return cmrt;

        }

        /// <summary>
        /// ADH - 05/09/2023 - This Method is used to Save Refill Analysis Export Report to MMS 
        /// </summary>
        /// <returns></returns>
        [Route("MMS/SvSAExport")]
        [HttpPost]
        public Comretvalues SvSAExport()
        {
            MMSOps mmsops = new(appDflts);
            POSDAS4 psdas4 = new();
            SessionHandshake shsk = new();
            SessionAuthentication sa = new();
            Comretvalues cmrt = new();
            try
            {
                shsk = mmsops.GtGenSessionForLoc();
                if (shsk.ErrorDesc.Contains("Session generated successfully"))
                {
                    psdas4 = mmsops.GetSalesAnalysisExport();
                    psdas4.SessionId = shsk.SessionId;
                    sa= mmsops.GetApiKeyFrmGlblOptn();
                    psdas4.APIKey = sa.APIKey;
                    if (psdas4.DlyanalyS4.ErrorDesc.Contains("0|Success") && psdas4.Lstanlstctgry.First().ErrorDesc.Contains("0|Success"))
                    {
                        cmrt = mmsops.SaveSalesAnalysisExport(psdas4);
                    }

                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- SvRAExport", this.GetType().Name);
                //mmsobj1.ErrorDesc = helper_repository.strinternalerror + "- GetBarProblems";
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- SvRAExport" };
            }
            return cmrt;

        }
    }
}
