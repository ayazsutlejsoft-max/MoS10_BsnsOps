using NTPS5.BsnsOps.Model.Events;
using WebAttendantBsnsOps;

namespace NTPS5.Controllers
{
    public class WebAttendantController : Controller
    {
        private ApplicationDefaults appDflts;
        /// <summary>
        /// Pick Config setting from appsettings.json
        /// </summary>
        /// <param name="ApplicationDefaults"></param>
        public WebAttendantController(IOptions<ApplicationDefaults> ApplicationDefaults)
        {
            appDflts = new ApplicationDefaults();
            appDflts = ApplicationDefaults.Value;
        }

        /// <summary>
        /// KRTK - 23/01/2023 - Gets data for web attendant screeen
        /// </summary>
        /// <param name="wa">WebAttendant</param>
        /// <returns>
        /// [List<WebAttendant>] - List of web attendant objects
        /// </returns>
        [Route("WebAttendant/GtWebAttendantData")]
        [HttpPost]
        public List<WebAttendant> GtWebAttendantData([FromBody] WebAttendant wa)
        {
            WebAttendantOps wao = new(appDflts);
            helper_repository helper = new();
            List<WebAttendant> LstWa = new();
            try
            {
                string Session = helper.GenerateSession(wa.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, wa.UserID.ToString(), appDflts.TimeOut.ToString());

                if (SessionChk.Contains("-5"))
                {
                    wa.ErrorDesc = SessionChk;
                    LstWa.Add(wa);
                }
                else if (SessionChk.Contains("-6"))
                {
                    wa.ErrorDesc = SessionChk;
                    LstWa.Add(wa);
                }
                else if (SessionChk == "false")
                {
                    LstWa = wao.GetWebAttendantDtls(wa);


                    if (LstWa.Count > 0)
                    {

                        LstWa.First().SessionId = wa.SessionId;
                        //LstBmlp.First().ErrorDesc = "0";
                    }
                    else
                    {

                        wa.SessionId = wa.SessionId;
                        //mn.ErrorDesc = "0";
                        LstWa.Add(wa);
                    }

                }
                else
                {

                    LstWa = wao.GetWebAttendantDtls(wa);


                    if (LstWa.Count > 0)
                    {

                        string[] arrval = SessionChk.Split('|');
                        LstWa.First().SessionId = arrval[1];
                        //LstBmlp.First().ErrorDesc = "0";
                    }
                    else
                    {
                        /// <summary>
                        ///  Pass the new generated session object
                        /// </summary>
                        string[] arrval = SessionChk.Split('|');
                        wa.SessionId = arrval[1];
                        //mn.SessionId = "0";
                        LstWa.Add(wa);
                    }

                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GtWebAttendantData", this.GetType().Name);
                LstWa = new List<WebAttendant> { new WebAttendant { ErrorDesc = helper_repository.strinternalerror + " - GtWebAttendantData" } };
            }
            return LstWa;
        }

        /// <summary>
        /// KRTK - 30/01/2023 - Gets data for web attendant filters
        /// </summary>
        /// <returns>
        ///     WebAttendantFilter object
        /// </returns>
        [Route("WebAttendant/GtWebAttendantFilterData")]
        [HttpPost]
        public WebAttendantFilter GtWebAttendantFilterData([FromBody] WebAttendantFilter wa)
        {
            WebAttendantOps waops = new(appDflts);
            helper_repository helper = new();
            try
            {


                string Session = helper.GenerateSession(wa.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, wa.UserID.ToString(), appDflts.TimeOut.ToString());

                if (SessionChk.Contains("-5"))
                {
                    wa.ErrorDesc = SessionChk;
                }
                else if (SessionChk.Contains("-6"))
                {
                    wa.ErrorDesc = SessionChk;
                }

                else if (SessionChk == "false")
                {
                    wa = waops.GetWebAttendantFltDtls();
                    wa.SessionId = wa.SessionId;
                }
                else
                {
                    wa = waops.GetWebAttendantFltDtls();

                    string[] arrval = SessionChk.Split('|');
                    wa.SessionId = arrval[1];
                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GtWebAttendantFilterData", this.GetType().Name);
                wa = new WebAttendantFilter { ErrorDesc = helper_repository.strinternalerror + "- GtWebAttendantFilterData" };
            }
            return wa;
        }

        /// <summary>
        /// KRTK - 14/06/2023 - Generates and saves an Adhoc sale
        /// KRTK -   12/21/2023 - MS-115 - If empty object received returning cmrt with appropriate errodesc
        /// KRTK - 01/03/2024 - Changed error desc in case empty object received
        /// </summary>
        /// <param name="adhocWeb"></param>
        /// <returns>
        ///     Comretvalues object
        /// </returns>
        [Route("WebAttendant/SaveAdHocSale")]
        [HttpPost]
        public Comretvalues SaveAdHocSale([FromBody] List<AdhocWebAttendant> adhocWeb)
        {
            WebAttendantOps waops = new(appDflts);
            Comretvalues cmrt = new();
            helper_repository helper = new();
            try
            {
                /// <summary>
                /// KRTK -- 14/06/2023 -- addition of session validation for every api call
                /// Before doing any operation check for session expires or not
                /// 1 - session check flag should be true for this operation. if flag is true then check for session validation otherwise just skip the session validation step.
                /// 2 - if session does not expire then generate a new one and pass to front end.
                /// 3 - if expires then doesnot aliow to do any operation and log out.
                /// 4 - if wrong session passed then Check and pass invalid session.
                /// </summary>
                /// <returns>
                /// [Comretvalues] - Flag (Success/Fail) for Session
                /// </returns>
                if (adhocWeb.Count == 0)
                {
                    cmrt.Comm_ErrorDesc = "-1|Please make an Ad Hoc sale then click on Update";
                    return cmrt;
                }
                string Session = helper.GenerateSession(adhocWeb.FirstOrDefault().UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, adhocWeb.FirstOrDefault().UserID.ToString(), appDflts.TimeOut.ToString());

                if (SessionChk.Contains("-5"))
                {
                    /// <summary>
                    /// session expired
                    /// </summary>
                    adhocWeb.FirstOrDefault().ErrorDesc = SessionChk;
                    cmrt.Comm_ErrorDesc = adhocWeb.FirstOrDefault().ErrorDesc;
                }
                else if (SessionChk.Contains("-6"))
                {
                    /// <summary>
                    /// invalid session
                    /// </summary>

                    adhocWeb.FirstOrDefault().ErrorDesc = SessionChk;
                    cmrt.Comm_ErrorDesc = adhocWeb.FirstOrDefault().ErrorDesc;
                }

                /// <summary>
                ///  if sessioncheckflag is false -- dont check for session validation and pass the old session object back again
                /// </summary>

                else if (SessionChk == "false")
                {
                    cmrt = waops.SvAdhocSale(adhocWeb);
                    cmrt.SessionId = adhocWeb.FirstOrDefault().SessionId;
                }
                else
                {
                    cmrt = waops.SvAdhocSale(adhocWeb);


                    /// <summary>
                    ///  Pass the new generated session object
                    /// </summary>
                    string[] arrval = SessionChk.Split('|');
                    cmrt.SessionId = arrval[1];
                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - SaveAdHocSale()", this.GetType().Name);
                cmrt.Comm_ErrorDesc = helper_repository.strinternalerror + " - SaveAdHocSale()";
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
        [Route("WebAttendant/GetWebAttendantSellOrRflScrn")]
        [HttpPost]
        public List<WebAttendantSellOrRfl> GetWebAttendantSellOrRflScrn([FromBody] WebAttendantSellOrRfl wasr)
        {
            WebAttendantOps waops = new(appDflts);
            List<WebAttendantSellOrRfl> LstWasr = new() { new WebAttendantSellOrRfl()};
            helper_repository helper = new();
            try
            {
                /// <summary>
                /// KRTK -- 15/06/2023 -- addition of session validation for every api call
                /// Before doing any operation check for session expires or not
                /// 1 - session check flag should be true for this operation. if flag is true then check for session validation otherwise just skip the session validation step.
                /// 2 - if session does not expire then generate a new one and pass to front end.
                /// 3 - if expires then doesnot aliow to do any operation and log out.
                /// 4 - if wrong session passed then Check and pass invalid session.
                /// </summary>
                /// <returns>
                /// [Comretvalues] - Flag (Success/Fail) for Session
                /// </returns>
                string Session = helper.GenerateSession(wasr.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, wasr.UserID.ToString(), appDflts.TimeOut.ToString());

                if (SessionChk.Contains("-5"))
                {
                    /// <summary>
                    /// session expired
                    /// </summary>
                    wasr.ErrorDesc = SessionChk;
                    LstWasr.FirstOrDefault().ErrorDesc = wasr.ErrorDesc;
                }
                else if (SessionChk.Contains("-6"))
                {
                    /// <summary>
                    /// invalid session
                    /// </summary>

                    wasr.ErrorDesc = SessionChk;
                    LstWasr.FirstOrDefault().ErrorDesc = wasr.ErrorDesc;
                }

                /// <summary>
                ///  if sessioncheckflag is false -- dont check for session validation and pass the old session object back again
                /// </summary>

                else if (SessionChk == "false")
                {
                    LstWasr = waops.GetWebAttendantSellOrRfl(wasr);
                    LstWasr.FirstOrDefault().SessionId = wasr.SessionId;
                }
                else
                {
                    LstWasr = waops.GetWebAttendantSellOrRfl(wasr);


                    /// <summary>
                    ///  Pass the new generated session object
                    /// </summary>
                    string[] arrval = SessionChk.Split('|');
                    LstWasr.FirstOrDefault().SessionId = arrval[1];
                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - GetWebAttendantSellOrRflScrn()", this.GetType().Name);
                LstWasr.FirstOrDefault().ErrorDesc = helper_repository.strinternalerror + " - GetWebAttendantSellOrRflScrn()";
            }
            return LstWasr;
        }

        /// <summary>
        /// KRTK - 16/06/2023 - Inserts room status from web attendant screen
        /// KRTK - 01/03/2024 - Added check in case empty list is sent
        /// </summary>
        /// <param name="LstRefWeb"></param>
        /// <returns>
        ///     Comretvalues object
        /// </returns>
        [Route("WebAttendant/SaveAttendantRefillEventsWeb")]
        [HttpPost]
        public Comretvalues SaveAttendantRefillEventsWeb([FromBody] List<AttendantRefillEvents> LstRefWeb)
        {
            WebAttendantOps waops = new(appDflts);
            Comretvalues cmrt = new();
            helper_repository helper = new();
            try
            {
                /// <summary>
                /// KRTK -- 14/06/2023 -- addition of session validation for every api call
                /// Before doing any operation check for session expires or not
                /// 1 - session check flag should be true for this operation. if flag is true then check for session validation otherwise just skip the session validation step.
                /// 2 - if session does not expire then generate a new one and pass to front end.
                /// 3 - if expires then doesnot aliow to do any operation and log out.
                /// 4 - if wrong session passed then Check and pass invalid session.
                /// </summary>
                /// <returns>
                /// [Comretvalues] - Flag (Success/Fail) for Session
                /// </returns>
                if (LstRefWeb.Count == 0)
                {
                    cmrt.Comm_ErrorDesc = "-1|Please select an event then click on Send Event";
                    return cmrt;
                }
                string Session = helper.GenerateSession(LstRefWeb.FirstOrDefault().UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, LstRefWeb.FirstOrDefault().UserID.ToString(), appDflts.TimeOut.ToString());

                //if (LstRefWeb.Count > 0)
                //{
                //    foreach (AttendantRefillEvents afe in LstRefWeb)
                //    {
                //        DateTime dt = DateTime.Now;
                //        afe.AttdntREnt_StrtTimeStamp = dt;
                //        afe.AttdntREnt_EndTimeStamp = dt;
                //    }
                //}

                if (SessionChk.Contains("-5"))
                {
                    /// <summary>
                    /// session expired
                    /// </summary>
                    LstRefWeb.FirstOrDefault().ErrorDesc = SessionChk;
                    cmrt.Comm_ErrorDesc = LstRefWeb.FirstOrDefault().ErrorDesc;
                }
                else if (SessionChk.Contains("-6"))
                {
                    /// <summary>
                    /// invalid session
                    /// </summary>

                    LstRefWeb.FirstOrDefault().ErrorDesc = SessionChk;
                    cmrt.Comm_ErrorDesc = LstRefWeb.FirstOrDefault().ErrorDesc;
                }

                /// <summary>
                ///  if sessioncheckflag is false -- dont check for session validation and pass the old session object back again
                /// </summary>

                else if (SessionChk == "false")
                {
                    cmrt = waops.InsAttendantRefillEvents(LstRefWeb);
                    cmrt.SessionId = LstRefWeb.FirstOrDefault().SessionId;
                }
                else
                {
                    cmrt = waops.InsAttendantRefillEvents(LstRefWeb);


                    /// <summary>
                    ///  Pass the new generated session object
                    /// </summary>
                    string[] arrval = SessionChk.Split('|');
                    cmrt.SessionId = arrval[1];
                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - SaveAttendantRefillEventsWeb()", this.GetType().Name);
                cmrt.Comm_ErrorDesc = helper_repository.strinternalerror + " - SaveAttendantRefillEventsWeb()";
            }
            return cmrt;
        }
    }
}
