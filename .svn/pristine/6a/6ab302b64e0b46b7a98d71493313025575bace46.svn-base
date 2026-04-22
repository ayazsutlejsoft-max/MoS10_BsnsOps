using NTPS5.BsnsOps.BarEventsOps;
using NTPS5.BsnsOps.Model.Events;

namespace NTPS5.Controllers
{
    public class BarEventsController : Controller
    {
        private ApplicationDefaults appDflts;
        /// <summary>
        /// Pick Config setting from appsettings.json
        /// </summary>
        /// <param name="ApplicationDefaults"></param>
        /// 


        public BarEventsController(IOptions<ApplicationDefaults> ApplicationDefaults)
        {
            appDflts = new ApplicationDefaults();
            appDflts = ApplicationDefaults.Value;
        }


        /// <summary>
        /// KRTK - 19/12/2022 - Gets sale info related to all records
        /// </summary>
        /// <param name="sl">Sale</param>
        /// <returns>
        /// [List<Sale>] - Sale info of all records stored in the DB
        /// </returns>
        [Route("Sales/GtSaleData")]
        [HttpPost]
        public List<Sale> GtSaleData()
        {
            Sale sl = new();
            SaleOps slo = new(appDflts);
            helper_repository helper = new();
            List<Sale> LstSl = new();
            try
            {
                /// <summary>
                /// KRTK -- 19/12/2022 -- addition of session validation for every api call
                /// Before doing any operation check for session expires or not
                /// 1 - session check flag should be true for this operation. if flag is true then check for session validation otherwise just skip the session validation step.
                /// 2 - if session does not expire then generate a new one and pass to front end.
                /// 3 - if expires then doesnot aliow to do any operation and log out.
                /// 4 - if wrong session passed then Check and pass invalid session.
                /// </summary>
                /// <returns>
                /// [Comretvalues] - Flag (Success/Fail) for Session
                /// </returns>
                string Session = helper.GenerateSession(sl.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, sl.UserID.ToString(), appDflts.TimeOut.ToString());

                if (SessionChk.Contains("-5"))
                {
                    sl.ErrorDesc = SessionChk;
                    LstSl.Add(sl);
                }
                else if (SessionChk.Contains("-6"))
                {
                    sl.ErrorDesc = SessionChk;
                    LstSl.Add(sl);
                }
                else if (SessionChk == "false")
                {
                    LstSl = slo.GetSaleData(sl);


                    if (LstSl.Count > 0)
                    {

                        LstSl.First().SessionId = sl.SessionId;
                        //LstSl.First().ErrorDesc = "0";
                    }
                    else
                    {

                        sl.SessionId = sl.SessionId;
                        //sl.ErrorDesc = "0";
                        LstSl.Add(sl);
                    }

                }
                else
                {
                    /// <summary>
                    /// Gets sales data
                    /// </summary>
                    LstSl = slo.GetSaleData(sl);


                    if (LstSl.Count > 0)
                    {

                        string[] arrval = SessionChk.Split('|');
                        //LstSl.First().SessionId = arrval[1];
                        //LstSl.First().ErrorDesc = "0";
                    }
                    else
                    {
                        /// <summary>
                        ///  Pass the new generated session object
                        /// </summary>
                        string[] arrval = SessionChk.Split('|');
                        sl.SessionId = arrval[1];
                        //sl.SessionId = "0";
                        LstSl.Add(sl);
                    }

                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GtSaleData", this.GetType().Name);
                LstSl = new List<Sale> { new Sale { ErrorDesc = helper_repository.strinternalerror + " - GtSaleData" } };
            }
            return LstSl;
        }

        [Route("Sales/UpdateSalePmsSts")]
        [HttpPost]
        public Comretvalues UpdateSalePmsSts([FromBody] Sale sl)
        {

            SaleOps slo = new(appDflts);
            helper_repository helper = new();
            Comretvalues cmrt = new();
            try
            {
                string Session = helper.GenerateSession(sl.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, sl.UserID.ToString(), appDflts.TimeOut.ToString());
                //string SessionChk = helper.SessionCheckWithFlag(mn.SessionId, mn.UserID.ToString(), appDflts.TimeOut.ToString());

                if (SessionChk.Contains("-5"))
                {
                    /// <summary>
                    /// session expired
                    /// </summary>
                    cmrt.Comm_ErrorDesc = SessionChk;
                }
                else if (SessionChk.Contains("-6"))
                {
                    /// <summary>
                    /// invalid session
                    /// </summary>

                    cmrt.Comm_ErrorDesc = SessionChk;
                }

                /// <summary>
                ///  if sessioncheckflag is false -- dont check for session validation and pass the old session object back again
                /// </summary>

                else if (SessionChk == "false")
                {
                    cmrt = slo.UpdataSalePmsStatus(sl);
                    cmrt.SessionId = sl.SessionId;
                }
                else
                {
                    cmrt = slo.UpdataSalePmsStatus(sl);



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
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- UpdateSalePmsSts", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- UpdateSalePmsSts" };
            }

            return cmrt;
        }

        /// <summary>
        /// KRTK - 16/01/2023 - Gets all events data
        /// </summary>
        /// <returns>
        /// [List<Events>] - List of event records stored in the DB
        /// </returns>
        [Route("Sales/GtEventsData")]
        [HttpPost]
        public List<Events> GtEventsData()
        {
            Events et = new();
            SaleOps slo = new(appDflts);
            helper_repository helper = new();
            List<Events> LstEt = new();
            try
            {

                string Session = helper.GenerateSession(et.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, et.UserID.ToString(), appDflts.TimeOut.ToString());

                if (SessionChk.Contains("-5"))
                {
                    et.ErrorDesc = SessionChk;
                    LstEt.Add(et);
                }
                else if (SessionChk.Contains("-6"))
                {
                    et.ErrorDesc = SessionChk;
                    LstEt.Add(et);
                }
                else if (SessionChk == "false")
                {
                    LstEt = slo.GtEvntsData(et);


                    if (LstEt.Count > 0)
                    {

                        LstEt.First().SessionId = et.SessionId;
                        //LstSl.First().ErrorDesc = "0";
                    }
                    else
                    {

                        et.SessionId = et.SessionId;
                        //sl.ErrorDesc = "0";
                        LstEt.Add(et);
                    }

                }
                else
                {
                    /// <summary>
                    /// Gets sales data
                    /// </summary>
                    LstEt = slo.GtEvntsData(et);


                    if (LstEt.Count > 0)
                    {

                        string[] arrval = SessionChk.Split('|');
                        //LstSl.First().SessionId = arrval[1];
                        //LstSl.First().ErrorDesc = "0";
                    }
                    else
                    {
                        /// <summary>
                        ///  Pass the new generated session object
                        /// </summary>
                        string[] arrval = SessionChk.Split('|');
                        et.SessionId = arrval[1];
                        //sl.SessionId = "0";
                        LstEt.Add(et);
                    }

                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GtEventsData", this.GetType().Name);
                LstEt = new List<Events> { new Events { ErrorDesc = helper_repository.strinternalerror + " - GtEventsData" } };
            }
            return LstEt;
        }
    }
}
