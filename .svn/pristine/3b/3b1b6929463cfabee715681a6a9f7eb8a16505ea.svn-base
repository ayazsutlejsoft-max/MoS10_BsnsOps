using NTPS5.BsnsOps.Model.Events;
using ReportsBsnsOps;

namespace NTPS5.Controllers
{
    public class ReportsController : Controller
    {
        private ApplicationDefaults appDflts;
        /// <summary>
        /// Pick Config setting from appsettings.json
        /// </summary>
        /// <param name="ApplicationDefaults"></param>
        public ReportsController(IOptions<ApplicationDefaults> ApplicationDefaults)
        {
            appDflts = new ApplicationDefaults();
            appDflts = ApplicationDefaults.Value;
        }
        [Route("Reports/GtRoomStatusReport")]
        [HttpPost]
        public List<RoomStatusRprt> GtRoomStatusReport([FromBody] RoomStatusRprtFlt rp)
        {
            ReportsOps rpo = new(appDflts);
            helper_repository helper = new();
            List<RoomStatusRprt> LstRprt = new();
            try
            {
                string Session = helper.GenerateSession(rp.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, rp.UserID.ToString(), appDflts.TimeOut.ToString());

                if (SessionChk.Contains("-5"))
                {
                    rp.ErrorDesc = SessionChk;
                    LstRprt.Add(new RoomStatusRprt() { ErrorDesc = rp.ErrorDesc});
                }
                else if (SessionChk.Contains("-6"))
                {
                    rp.ErrorDesc = SessionChk;
                    LstRprt.Add(new RoomStatusRprt() { ErrorDesc = rp.ErrorDesc });
                }
                else if (SessionChk == "false")
                {
                    LstRprt = rpo.GtRoomStatusRprt(rp);


                    if (LstRprt.Count > 0)
                    {

                        LstRprt.First().SessionId = rp.SessionId;
                        //LstRprt.First().ErrorDesc = "0";
                    }
                    else
                    {

                        rp.SessionId = rp.SessionId;
                        //mn.ErrorDesc = "0";
                        LstRprt.Add(new RoomStatusRprt() { SessionId = rp.SessionId });
                    }

                }
                else
                {

                    LstRprt = rpo.GtRoomStatusRprt(rp);


                    if (LstRprt.Count > 0)
                    {

                        string[] arrval = SessionChk.Split('|');
                        LstRprt.First().SessionId = arrval[1];
                        //LstRprt.First().ErrorDesc = "0";
                    }
                    else
                    {
                        /// <summary>
                        ///  Pass the new generated session object
                        /// </summary>
                        string[] arrval = SessionChk.Split('|');
                        rp.SessionId = arrval[1];
                        //mn.SessionId = "0";
                        LstRprt.Add(new RoomStatusRprt() { SessionId = rp.SessionId });
                    }

                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GtRoomStatusReport", this.GetType().Name);
                LstRprt = new List<RoomStatusRprt> { new RoomStatusRprt { ErrorDesc = helper_repository.strinternalerror + " - GtRoomStatusReport" } };
            }
            return LstRprt;
        }


        /// <summary>
        /// GP - 5/19/2023 - Gets all of sales records adds a new record displaying occlusion
        /// KRTK - 29/07/2023 - Added filters to the API
        /// </summary>
        /// <param name="sl"></param>
        /// <returns>
        /// [List<Sale>] - Gets List of sales records
        /// </returns>
        [Route("Reports/GetAllSaleReport")]
        [HttpPost]
        public List<Sale> GetAllSaleReport([FromBody]SalesRprt sl)
        {
            ReportsOps rpo = new(appDflts);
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
                    LstSl.Add(new Sale() { ErrorDesc = sl.ErrorDesc});
                }
                else if (SessionChk.Contains("-6"))
                {
                    sl.ErrorDesc = SessionChk;
                    LstSl.Add(new Sale() { ErrorDesc = sl.ErrorDesc });
                }
                else if (SessionChk == "false")
                {
                    LstSl = rpo.GetAllSaleDataReport(sl);


                    if (LstSl.Count > 0)
                    {

                        LstSl.First().SessionId = sl.SessionId;
                        //LstSl.First().ErrorDesc = "0";
                    }
                    else
                    {

                        sl.SessionId = sl.SessionId;
                        //sl.ErrorDesc = "0";
                        LstSl.Add(new Sale() { SessionId = sl.SessionId });
                    }

                }
                else
                {
                    /// <summary>
                    /// Gets sales data
                    /// </summary>
                    LstSl = rpo.GetAllSaleDataReport(sl);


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
                        LstSl.Add(new Sale() { ErrorDesc = sl.ErrorDesc });
                    }

                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GetAllSaleDataReport", this.GetType().Name);
                LstSl = new List<Sale> { new Sale { ErrorDesc = helper_repository.strinternalerror + " - GetAllSaleDataReport" } };
            }
            return LstSl;
        }


        /// <summary>
        /// KRTK - 13/06/2023 - Gets Pms status screen stats
        /// </summary>
        /// <returns>
        /// PmsStatusScreen object
        /// </returns>
        [Route("Reports/GetPmsStatusScreenReport")]
        [HttpPost]
        public PmsStatusScreen GetPmsStatusScreenReport([FromBody] PmsStatusScreen pms)
        {
            PmsReportsOps pmsops = new(appDflts);
            PmsStatusScreen pss = new();
            helper_repository helper = new();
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
                string Session = helper.GenerateSession(pms.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, pms.UserID.ToString(), appDflts.TimeOut.ToString());

                if (SessionChk.Contains("-5"))
                {
                    /// <summary>
                    /// session expired
                    /// </summary>
                    pms.ErrorDesc = SessionChk;
                    pss=pms;
                }
                else if (SessionChk.Contains("-6"))
                {
                    /// <summary>
                    /// invalid session
                    /// </summary>
                    
                    pms.ErrorDesc = SessionChk;
                    pss=pms;
                }

                /// <summary>
                ///  if sessioncheckflag is false -- dont check for session validation and pass the old session object back again
                /// </summary>
                
                else if (SessionChk == "false")
                {
                    pss = pmsops.GtPmsScrnStsRprt();
                    pss.SessionId = pms.SessionId;
                }
                else
                {
                    pss = pmsops.GtPmsScrnStsRprt();


                    /// <summary>
                    ///  Pass the new generated session object
                    /// </summary>
                    string[] arrval = SessionChk.Split('|');
                    pss.SessionId = arrval[1];
                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - PmsStatusScreenReport()", this.GetType().Name);
                pss.ErrorDesc = helper_repository.strinternalerror + " - PmsStatusScreenReport()";
            }
            return pss;
        }

        /// <summary>
        /// GP - 11/7/2023 - Saves individual Automatic report details. 
        /// </summary>
        /// <param name="auto_Rprts"></param>
        /// <returns></returns>

        [Route("Reports/Auto_Rprts_Save")]
        [HttpPost]
        public Comretvalues Auto_Rprts_Save([FromBody] Auto_Rprts auto_Rprts)
        {
            ReportsOps rpo = new(appDflts);
            helper_repository helper = new();
            Comretvalues comretvalues = new();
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
                string Session = helper.GenerateSession(auto_Rprts.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, auto_Rprts.UserID.ToString(), appDflts.TimeOut.ToString());

                if (SessionChk.Contains("-5"))
                {
                    comretvalues.Comm_ErrorDesc = SessionChk;

                }
                else if (SessionChk.Contains("-6"))
                {
                    comretvalues.Comm_ErrorDesc = SessionChk;

                }
                else if (SessionChk == "false")
                {
                    comretvalues = rpo.Auto_Rprts_Save(auto_Rprts);
                    comretvalues.SessionId = auto_Rprts.SessionId;

                }
                else
                {
                    /// <summary>
                    /// Gets sales data
                    /// </summary>
                    comretvalues = rpo.Auto_Rprts_Save(auto_Rprts);


                    string[] arrval = SessionChk.Split('|');
                    comretvalues.SessionId = arrval[1];

                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- Auto_Rprts_Save", this.GetType().Name);
                comretvalues = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- Auto_Rprts_Save" };
            }
            return comretvalues;
        }


        /// <summary>
        /// GP - 11/7/2023 - Gets all of Auto_Rprts when int_auto_rprtsID is 0 else individual report 
        /// </summary>
        /// <param name="auto_Rprts"></param>
        /// <returns></returns>
        [Route("Reports/Get_Auto_Rprts")]
        [HttpPost]
        public List<Auto_Rprts> Get_Auto_Rprts([FromBody] Auto_Rprts auto_Rprts)
        {
            ReportsOps rpo = new(appDflts);
            helper_repository helper = new();
            List<Auto_Rprts> Lst_auto_Rprts = new();
            try
            {
                string Session = helper.GenerateSession(auto_Rprts.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, auto_Rprts.UserID.ToString(), appDflts.TimeOut.ToString());

                if (SessionChk.Contains("-5"))
                {
                    auto_Rprts.ErrorDesc = SessionChk;
                    Lst_auto_Rprts.Add(auto_Rprts);
                }
                else if (SessionChk.Contains("-6"))
                {
                    auto_Rprts.ErrorDesc = SessionChk;
                    Lst_auto_Rprts.Add(auto_Rprts);
                }
                else if (SessionChk == "false")
                {
                    Lst_auto_Rprts = rpo.Get_Auto_Rprts(auto_Rprts);


                    if (Lst_auto_Rprts.Count > 0)
                    {

                        Lst_auto_Rprts.First().SessionId = auto_Rprts.SessionId;
                        //LstRfl.First().ErrorDesc = "0";
                    }
                    else
                    {

                        auto_Rprts.SessionId = auto_Rprts.SessionId;
                        //mn.ErrorDesc = "0";
                        Lst_auto_Rprts.Add(auto_Rprts);
                    }

                }
                else
                {

                    Lst_auto_Rprts = rpo.Get_Auto_Rprts(auto_Rprts);


                    if (Lst_auto_Rprts.Count > 0)
                    {

                        string[] arrval = SessionChk.Split('|');
                        //LstRfl.First().SessionId = arrval[1];
                        //LstRfl.First().ErrorDesc = "0";
                    }
                    else
                    {
                        /// <summary>
                        ///  Pass the new generated session object
                        /// </summary>
                        string[] arrval = SessionChk.Split('|');
                        auto_Rprts.SessionId = arrval[1];
                        //mn.SessionId = "0";
                        Lst_auto_Rprts.Add(auto_Rprts);
                    }

                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GtRflData", this.GetType().Name);
                Lst_auto_Rprts = new List<Auto_Rprts> { new Auto_Rprts { ErrorDesc = helper_repository.strinternalerror + " - GtRflData" } };
            }
            return Lst_auto_Rprts;
        }

        [Route("Reports/GtBarStatusReport")]
        [HttpPost]
        public List<BarStatusRprt> GtBarStatusReport([FromBody] BarStatusRprtFlt bp)
        {
            ReportsOps rpo = new(appDflts);
            helper_repository helper = new();
            List<BarStatusRprt> LstRprt = new();
            try
            {
                string Session = helper.GenerateSession(bp.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, bp.UserID.ToString(), appDflts.TimeOut.ToString());

                if (SessionChk.Contains("-5"))
                {
                    bp.ErrorDesc = SessionChk;
                    LstRprt.Add(new BarStatusRprt() { ErrorDesc = bp.ErrorDesc });
                }
                else if (SessionChk.Contains("-6"))
                {
                    bp.ErrorDesc = SessionChk;
                    LstRprt.Add(new BarStatusRprt() { ErrorDesc = bp.ErrorDesc });
                }
                else if (SessionChk == "false")
                {
                    LstRprt = rpo.GtBarStatusRprt(bp);


                    if (LstRprt.Count > 0)
                    {

                        LstRprt.First().SessionId = bp.SessionId;
                        //LstRprt.First().ErrorDesc = "0";
                    }
                    else
                    {

                        bp.SessionId = bp.SessionId;
                        //mn.ErrorDesc = "0";
                        LstRprt.Add(new BarStatusRprt() { SessionId = bp.SessionId });
                    }

                }
                else
                {

                    LstRprt = rpo.GtBarStatusRprt(bp);


                    if (LstRprt.Count > 0)
                    {

                        string[] arrval = SessionChk.Split('|');
                        LstRprt.First().SessionId = arrval[1];
                        //LstRprt.First().ErrorDesc = "0";
                    }
                    else
                    {
                        /// <summary>
                        ///  Pass the new generated session object
                        /// </summary>
                        string[] arrval = SessionChk.Split('|');
                        bp.SessionId = arrval[1];
                        //mn.SessionId = "0";
                        LstRprt.Add(new BarStatusRprt() { SessionId = bp.SessionId });
                    }

                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GtBarStatusReport", this.GetType().Name);
                LstRprt = new List<BarStatusRprt> { new BarStatusRprt { ErrorDesc = helper_repository.strinternalerror + " - GtBarStatusReport" } };
            }
            return LstRprt;
        }

        /// <summary>
        /// SMR - 24/08/2023 - Get Sales By Product Report Controller
        /// </summary>
        /// <param name="bp"></param>
        /// <returns></returns>
        [Route("Reports/GtSalesByPrdReport")]
        [HttpPost]
        public List<SalesByPrdRprt> GtSalesByPrdReport([FromBody] SalesByPrdRprtFlt bp)
        {
            ReportsOps rpo = new(appDflts);
            helper_repository helper = new();
            List<SalesByPrdRprt> LstRprt = new();
            try
            {
                string Session = helper.GenerateSession(bp.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, bp.UserID.ToString(), appDflts.TimeOut.ToString());

                if (SessionChk.Contains("-5"))
                {
                    bp.ErrorDesc = SessionChk;
                    LstRprt.Add(new SalesByPrdRprt() { ErrorDesc = bp.ErrorDesc });
                }
                else if (SessionChk.Contains("-6"))
                {
                    bp.ErrorDesc = SessionChk;
                    LstRprt.Add(new SalesByPrdRprt() { ErrorDesc = bp.ErrorDesc });
                }
                else if (SessionChk == "false")
                {
                    LstRprt = rpo.GtSalesByProductRprt(bp);


                    if (LstRprt.Count > 0)
                    {

                        LstRprt.First().SessionId = bp.SessionId;
                        //LstRprt.First().ErrorDesc = "0";
                    }
                    else
                    {

                        bp.SessionId = bp.SessionId;
                        //mn.ErrorDesc = "0";
                        LstRprt.Add(new SalesByPrdRprt() { SessionId = bp.SessionId });
                    }

                }
                else
                {

                    LstRprt = rpo.GtSalesByProductRprt(bp);


                    if (LstRprt.Count > 0)
                    {

                        string[] arrval = SessionChk.Split('|');
                        LstRprt.First().SessionId = arrval[1];
                        //LstRprt.First().ErrorDesc = "0";
                    }
                    else
                    {
                        /// <summary>
                        ///  Pass the new generated session object
                        /// </summary>
                        string[] arrval = SessionChk.Split('|');
                        bp.SessionId = arrval[1];
                        //mn.SessionId = "0";
                        LstRprt.Add(new SalesByPrdRprt() { SessionId = bp.SessionId });
                    }

                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GtBarStatusReport", this.GetType().Name);
                LstRprt = new List<SalesByPrdRprt> { new SalesByPrdRprt { ErrorDesc = helper_repository.strinternalerror + " - GtBarStatusReport" } };
            }
            return LstRprt;
        }


        /// <summary>
        /// SMR - 24/08/2023 - get Events Report Controller
        /// </summary>
        /// <param name="bp"></param>
        /// <returns></returns>
        [Route("Reports/GtEvntsReport")]
        [HttpPost]
        public List<EventsReport> GtEvntsReport([FromBody] EventsRprtFlt bp)
        {
            ReportsOps rpo = new(appDflts);
            helper_repository helper = new();
            List<EventsReport> LstRprt = new();
            try
            {
                string Session = helper.GenerateSession(bp.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, bp.UserID.ToString(), appDflts.TimeOut.ToString());

                if (SessionChk.Contains("-5"))
                {
                    bp.ErrorDesc = SessionChk;
                    LstRprt.Add(new EventsReport() { ErrorDesc = bp.ErrorDesc });
                }
                else if (SessionChk.Contains("-6"))
                {
                    bp.ErrorDesc = SessionChk;
                    LstRprt.Add(new EventsReport() { ErrorDesc = bp.ErrorDesc });
                }
                else if (SessionChk == "false")
                {
                    LstRprt = rpo.GtEventsRprt(bp);


                    if (LstRprt.Count > 0)
                    {

                        LstRprt.First().SessionId = bp.SessionId;
                        //LstRprt.First().ErrorDesc = "0";
                    }
                    else
                    {

                        bp.SessionId = bp.SessionId;
                        //mn.ErrorDesc = "0";
                        LstRprt.Add(new EventsReport() { SessionId = bp.SessionId });
                    }

                }
                else
                {

                    LstRprt = rpo.GtEventsRprt(bp);


                    if (LstRprt.Count > 0)
                    {

                        string[] arrval = SessionChk.Split('|');
                        LstRprt.First().SessionId = arrval[1];
                        //LstRprt.First().ErrorDesc = "0";
                    }
                    else
                    {
                        /// <summary>
                        ///  Pass the new generated session object
                        /// </summary>
                        string[] arrval = SessionChk.Split('|');
                        bp.SessionId = arrval[1];
                        //mn.SessionId = "0";
                        LstRprt.Add(new EventsReport() { SessionId = bp.SessionId });
                    }

                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GtEvntsReport", this.GetType().Name);
                LstRprt = new List<EventsReport> { new EventsReport { ErrorDesc = helper_repository.strinternalerror + " - GtEvntsReport" } };
            }
            return LstRprt;
        }

        /// <summary>
        /// SMR - 28/08/2023 - get Guest Sales report controller
        /// </summary>
        /// <param name="bp"></param>
        /// <returns></returns>
        [Route("Reports/GtGstSalesReport")]
        [HttpPost]
        public GuestSalesReport GtGstSalesReport([FromBody] BarStatusRprtFlt bp)
        {
            ReportsOps rpo = new(appDflts);
            helper_repository helper = new();
            GuestSalesReport RprtObj = new();
            try
            {
                string Session = helper.GenerateSession(bp.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, bp.UserID.ToString(), appDflts.TimeOut.ToString());

                if (SessionChk.Contains("-5"))
                {
                    bp.ErrorDesc = SessionChk;
                    RprtObj = new GuestSalesReport() { ErrorDesc = bp.ErrorDesc };
                }
                else if (SessionChk.Contains("-6"))
                {
                    bp.ErrorDesc = SessionChk;
                    RprtObj = new GuestSalesReport() { ErrorDesc = bp.ErrorDesc };
                }
                else if (SessionChk == "false")
                {
                    RprtObj = rpo.GtGuestSalesRprt(bp);
                    RprtObj.SessionId = bp.SessionId;
                }
                else
                {

                    RprtObj = rpo.GtGuestSalesRprt(bp);
                    string[] arrval = SessionChk.Split('|');
                    RprtObj.SessionId = arrval[1];

                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GtGstSalesReport", this.GetType().Name);
                RprtObj = new GuestSalesReport { ErrorDesc = helper_repository.strinternalerror + " - GtGstSalesReport" } ;
            }
            return RprtObj;
        }

        /// <summary>
        /// SMR - 28/08/2023 - get Product Menu report controller
        /// </summary>
        /// <param name="bp"></param>
        /// <returns></returns>
        [Route("Reports/GtPrdMenuReport")]
        [HttpPost]
        public List<ProdByMenuReport> GtPrdMenuReport([FromBody] ProdByMenuReportFlt bp)
        {
            ReportsOps rpo = new(appDflts);
            helper_repository helper = new();
            List<ProdByMenuReport> LstRprt = new();
            try
            {
                string Session = helper.GenerateSession(bp.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, bp.UserID.ToString(), appDflts.TimeOut.ToString());

                if (SessionChk.Contains("-5"))
                {
                    bp.ErrorDesc = SessionChk;
                    LstRprt.Add(new ProdByMenuReport() { ErrorDesc = bp.ErrorDesc });
                }
                else if (SessionChk.Contains("-6"))
                {
                    bp.ErrorDesc = SessionChk;
                    LstRprt.Add(new ProdByMenuReport() { ErrorDesc = bp.ErrorDesc });
                }
                else if (SessionChk == "false")
                {
                    LstRprt = rpo.GtPrdMenuRprt(bp);


                    if (LstRprt.Count > 0)
                    {

                        LstRprt.First().SessionId = bp.SessionId;
                        //LstRprt.First().ErrorDesc = "0";
                    }
                    else
                    {

                        bp.SessionId = bp.SessionId;
                        //mn.ErrorDesc = "0";
                        LstRprt.Add(new ProdByMenuReport() { SessionId = bp.SessionId });
                    }

                }
                else
                {

                    LstRprt = rpo.GtPrdMenuRprt(bp);


                    if (LstRprt.Count > 0)
                    {

                        string[] arrval = SessionChk.Split('|');
                        LstRprt.First().SessionId = arrval[1];
                        //LstRprt.First().ErrorDesc = "0";
                    }
                    else
                    {
                        /// <summary>
                        ///  Pass the new generated session object
                        /// </summary>
                        string[] arrval = SessionChk.Split('|');
                        bp.SessionId = arrval[1];
                        //mn.SessionId = "0";
                        LstRprt.Add(new ProdByMenuReport() { SessionId = bp.SessionId });
                    }

                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GtPrdMenuReport", this.GetType().Name);
                LstRprt = new List<ProdByMenuReport> { new ProdByMenuReport { ErrorDesc = helper_repository.strinternalerror + " - GtPrdMenuReport" } };
            }
            return LstRprt;
        }

        /// <summary>
        /// SMR - 28/08/2023 - get Attemdant Activity report controller
        /// </summary>
        /// <param name="bp"></param>
        /// <returns></returns>
        [Route("Reports/GtAttdntActyReport")]
        [HttpPost]
        public List<AttendantActReport> GtAttdntActyReport([FromBody] AttendantActReportFlt bp)
        {
            ReportsOps rpo = new(appDflts);
            helper_repository helper = new();
            List<AttendantActReport> LstRprt = new();
            try
            {
                string Session = helper.GenerateSession(bp.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, bp.UserID.ToString(), appDflts.TimeOut.ToString());

                if (SessionChk.Contains("-5"))
                {
                    bp.ErrorDesc = SessionChk;
                    LstRprt.Add(new AttendantActReport() { ErrorDesc = bp.ErrorDesc });
                }
                else if (SessionChk.Contains("-6"))
                {
                    bp.ErrorDesc = SessionChk;
                    LstRprt.Add(new AttendantActReport() { ErrorDesc = bp.ErrorDesc });
                }
                else if (SessionChk == "false")
                {
                    LstRprt = rpo.GtAttdntActRprt(bp);


                    if (LstRprt.Count > 0)
                    {

                        LstRprt.First().SessionId = bp.SessionId;
                        //LstRprt.First().ErrorDesc = "0";
                    }
                    else
                    {

                        bp.SessionId = bp.SessionId;
                        //mn.ErrorDesc = "0";
                        LstRprt.Add(new AttendantActReport() { SessionId = bp.SessionId });
                    }

                }
                else
                {

                    LstRprt = rpo.GtAttdntActRprt(bp);


                    if (LstRprt.Count > 0)
                    {

                        string[] arrval = SessionChk.Split('|');
                        LstRprt.First().SessionId = arrval[1];
                        //LstRprt.First().ErrorDesc = "0";
                    }
                    else
                    {
                        /// <summary>
                        ///  Pass the new generated session object
                        /// </summary>
                        string[] arrval = SessionChk.Split('|');
                        bp.SessionId = arrval[1];
                        //mn.SessionId = "0";
                        LstRprt.Add(new AttendantActReport() { SessionId = bp.SessionId });
                    }

                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GtAttdntActyReport", this.GetType().Name);
                LstRprt = new List<AttendantActReport> { new AttendantActReport { ErrorDesc = helper_repository.strinternalerror + " - GtAttdntActyReport" } };
            }
            return LstRprt;
        }

        /// <summary>
        /// SMR - 28/08/2023 - get Refill Activity report controller
        /// </summary>
        /// <param name="bp"></param>
        /// <returns></returns>
        [Route("Reports/GtRefillActyReport")]
        [HttpPost]
        public List<RefillActReport> GtRefillActyReport([FromBody] RefillActReportFlt bp)
        {
            ReportsOps rpo = new(appDflts);
            helper_repository helper = new();
            List<RefillActReport> LstRprt = new();
            try
            {
                string Session = helper.GenerateSession(bp.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, bp.UserID.ToString(), appDflts.TimeOut.ToString());

                if (SessionChk.Contains("-5"))
                {
                    bp.ErrorDesc = SessionChk;
                    LstRprt.Add(new RefillActReport() { ErrorDesc = bp.ErrorDesc });
                }
                else if (SessionChk.Contains("-6"))
                {
                    bp.ErrorDesc = SessionChk;
                    LstRprt.Add(new RefillActReport() { ErrorDesc = bp.ErrorDesc });
                }
                else if (SessionChk == "false")
                {
                    LstRprt = rpo.GtRefillActRprt(bp);


                    if (LstRprt.Count > 0)
                    {

                        LstRprt.First().SessionId = bp.SessionId;
                        //LstRprt.First().ErrorDesc = "0";
                    }
                    else
                    {

                        bp.SessionId = bp.SessionId;
                        //mn.ErrorDesc = "0";
                        LstRprt.Add(new RefillActReport() { SessionId = bp.SessionId });
                    }

                }
                else
                {

                    LstRprt = rpo.GtRefillActRprt(bp);


                    if (LstRprt.Count > 0)
                    {

                        string[] arrval = SessionChk.Split('|');
                        LstRprt.First().SessionId = arrval[1];
                        //LstRprt.First().ErrorDesc = "0";
                    }
                    else
                    {
                        /// <summary>
                        ///  Pass the new generated session object
                        /// </summary>
                        string[] arrval = SessionChk.Split('|');
                        bp.SessionId = arrval[1];
                        //mn.SessionId = "0";
                        LstRprt.Add(new RefillActReport() { SessionId = bp.SessionId });
                    }

                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GtRefillActyReport", this.GetType().Name);
                LstRprt = new List<RefillActReport> { new RefillActReport { ErrorDesc = helper_repository.strinternalerror + " - GtRefillActyReport" } };
            }
            return LstRprt;
        }

        /// <summary>
        /// SMR - 28/08/2023 - get Room Refill Details report controller
        /// </summary>
        /// <param name="bp"></param>
        /// <returns></returns>
        [Route("Reports/GtRmRflDtlsReport")]
        [HttpPost]
        public List<RmReflDtlsReport> GtRmRflDtlsReport([FromBody] RmReflDtlsReportFlt bp)
        {
            ReportsOps rpo = new(appDflts);
            helper_repository helper = new();
            List<RmReflDtlsReport> LstRprt = new();
            try
            {
                string Session = helper.GenerateSession(bp.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, bp.UserID.ToString(), appDflts.TimeOut.ToString());

                if (SessionChk.Contains("-5"))
                {
                    bp.ErrorDesc = SessionChk;
                    LstRprt.Add(new RmReflDtlsReport() { ErrorDesc = bp.ErrorDesc });
                }
                else if (SessionChk.Contains("-6"))
                {
                    bp.ErrorDesc = SessionChk;
                    LstRprt.Add(new RmReflDtlsReport() { ErrorDesc = bp.ErrorDesc });
                }
                else if (SessionChk == "false")
                {
                    LstRprt = rpo.GtRmRflDtlsRprt(bp);


                    if (LstRprt.Count > 0)
                    {

                        LstRprt.First().SessionId = bp.SessionId;
                        //LstRprt.First().ErrorDesc = "0";
                    }
                    else
                    {

                        bp.SessionId = bp.SessionId;
                        //mn.ErrorDesc = "0";
                        LstRprt.Add(new RmReflDtlsReport() { SessionId = bp.SessionId });
                    }

                }
                else
                {

                    LstRprt = rpo.GtRmRflDtlsRprt(bp);


                    if (LstRprt.Count > 0)
                    {

                        string[] arrval = SessionChk.Split('|');
                        LstRprt.First().SessionId = arrval[1];
                        //LstRprt.First().ErrorDesc = "0";
                    }
                    else
                    {
                        /// <summary>
                        ///  Pass the new generated session object
                        /// </summary>
                        string[] arrval = SessionChk.Split('|');
                        bp.SessionId = arrval[1];
                        //mn.SessionId = "0";
                        LstRprt.Add(new RmReflDtlsReport() { SessionId = bp.SessionId });
                    }

                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GtRmRflDtlsReport", this.GetType().Name);
                LstRprt = new List<RmReflDtlsReport> { new RmReflDtlsReport { ErrorDesc = helper_repository.strinternalerror + " - GtRmRflDtlsReport" } };
            }
            return LstRprt;
        }

        /// <summary>
        /// SMR - 28/08/2023 - get maintenance report controller
        /// KRTK - 17/10/2023 - Modified maintenance report as per new requirement
        /// </summary>
        /// <param name="bp"></param>
        /// <returns></returns>
        [Route("Reports/GtMaintenanceReport")]
        [HttpPost]
        public MaintenanceReport GtMaintenanceReport([FromBody] MaintenanceReportFlt bp)
        {
            ReportsOps rpo = new(appDflts);
            helper_repository helper = new();
            MaintenanceReport RprtObj = new();
            try
            {
                string Session = helper.GenerateSession(bp.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, bp.UserID.ToString(), appDflts.TimeOut.ToString());

                if (SessionChk.Contains("-5"))
                {
                    bp.ErrorDesc = SessionChk;
                    RprtObj = new MaintenanceReport() { ErrorDesc = bp.ErrorDesc };
                }
                else if (SessionChk.Contains("-6"))
                {
                    bp.ErrorDesc = SessionChk;
                    RprtObj = new MaintenanceReport() { ErrorDesc = bp.ErrorDesc };
                }
                else if (SessionChk == "false")
                {
                    RprtObj = rpo.GtMaintenanceRprt(bp);


                    if (!RprtObj.ErrorDesc.Contains("-1"))
                    {

                        RprtObj.SessionId = bp.SessionId;
                        //LstRprt.First().ErrorDesc = "0";
                    }
                    else
                    {

                        bp.SessionId = bp.SessionId;
                        //mn.ErrorDesc = "0";
                        RprtObj.SessionId = bp.SessionId;
                    }

                }
                else
                {

                    RprtObj = rpo.GtMaintenanceRprt(bp);


                    if (!RprtObj.ErrorDesc.Contains("-1"))
                    {

                        string[] arrval = SessionChk.Split('|');
                        RprtObj.SessionId = arrval[1];
                        //LstRprt.First().ErrorDesc = "0";
                    }
                    else
                    {
                        /// <summary>
                        ///  Pass the new generated session object
                        /// </summary>
                        string[] arrval = SessionChk.Split('|');
                        bp.SessionId = arrval[1];
                        //mn.SessionId = "0";
                        RprtObj.SessionId = bp.SessionId;
                    }

                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GtMaintenanceReport", this.GetType().Name);
                RprtObj =  new MaintenanceReport { ErrorDesc = helper_repository.strinternalerror + " - GtMaintenanceReport" } ;
            }
            return RprtObj;
        }

        /// <summary>
        /// SMR - 11/09/2023 - get refill stock report controller
        /// </summary>
        /// <param name="bp"></param>
        /// <returns></returns>
        [Route("Reports/GtRflStckReport")]
        [HttpPost]
        public List<RflStckReport> GtRflStckReport([FromBody] RmReflDtlsReportFlt bp)
        {
            ReportsOps rpo = new(appDflts);
            helper_repository helper = new();
            List<RflStckReport> LstRprt = new();
            try
            {
                string Session = helper.GenerateSession(bp.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, bp.UserID.ToString(), appDflts.TimeOut.ToString());

                if (SessionChk.Contains("-5"))
                {
                    bp.ErrorDesc = SessionChk;
                    LstRprt.Add(new RflStckReport() { ErrorDesc = bp.ErrorDesc });
                }
                else if (SessionChk.Contains("-6"))
                {
                    bp.ErrorDesc = SessionChk;
                    LstRprt.Add(new RflStckReport() { ErrorDesc = bp.ErrorDesc });
                }
                else if (SessionChk == "false")
                {
                    LstRprt = rpo.GtRefillStckRprt(bp);


                    if (LstRprt.Count > 0)
                    {

                        LstRprt.First().SessionId = bp.SessionId;
                        //LstRprt.First().ErrorDesc = "0";
                    }
                    else
                    {

                        bp.SessionId = bp.SessionId;
                        //mn.ErrorDesc = "0";
                        LstRprt.Add(new RflStckReport() { SessionId = bp.SessionId });
                    }

                }
                else
                {

                    LstRprt = rpo.GtRefillStckRprt(bp);


                    if (LstRprt.Count > 0)
                    {

                        string[] arrval = SessionChk.Split('|');
                        LstRprt.First().SessionId = arrval[1];
                        //LstRprt.First().ErrorDesc = "0";
                    }
                    else
                    {
                        /// <summary>
                        ///  Pass the new generated session object
                        /// </summary>
                        string[] arrval = SessionChk.Split('|');
                        bp.SessionId = arrval[1];
                        //mn.SessionId = "0";
                        LstRprt.Add(new RflStckReport() { SessionId = bp.SessionId });
                    }

                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GtRflStckReport", this.GetType().Name);
                LstRprt = new List<RflStckReport> { new RflStckReport { ErrorDesc = helper_repository.strinternalerror + " - GtRflStckReport" } };
            }
            return LstRprt;
        }

        /// <summary>
        /// SMR - 11/09/2023 - get Product Expiration Details report controller
        /// </summary>
        /// <param name="bp"></param>
        /// <returns></returns>
        [Route("Reports/GtPrdExpDtlsReport")]
        [HttpPost]
        public List<PrdExpDtlsReport> GtPrdExpDtlsReport([FromBody] BarStatusRprtFlt bp)
        {
            ReportsOps rpo = new(appDflts);
            helper_repository helper = new();
            List<PrdExpDtlsReport> LstRprt = new();
            try
            {
                string Session = helper.GenerateSession(bp.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, bp.UserID.ToString(), appDflts.TimeOut.ToString());

                if (SessionChk.Contains("-5"))
                {
                    bp.ErrorDesc = SessionChk;
                    LstRprt.Add(new PrdExpDtlsReport() { ErrorDesc = bp.ErrorDesc });
                }
                else if (SessionChk.Contains("-6"))
                {
                    bp.ErrorDesc = SessionChk;
                    LstRprt.Add(new PrdExpDtlsReport() { ErrorDesc = bp.ErrorDesc });
                }
                else if (SessionChk == "false")
                {
                    LstRprt = rpo.GtPrdExpDtlsRprt(bp);


                    if (LstRprt.Count > 0)
                    {

                        LstRprt.First().SessionId = bp.SessionId;
                        //LstRprt.First().ErrorDesc = "0";
                    }
                    else
                    {

                        bp.SessionId = bp.SessionId;
                        //mn.ErrorDesc = "0";
                        LstRprt.Add(new PrdExpDtlsReport() { SessionId = bp.SessionId });
                    }

                }
                else
                {

                    LstRprt = rpo.GtPrdExpDtlsRprt(bp);


                    if (LstRprt.Count > 0)
                    {

                        string[] arrval = SessionChk.Split('|');
                        LstRprt.First().SessionId = arrval[1];
                        //LstRprt.First().ErrorDesc = "0";
                    }
                    else
                    {
                        /// <summary>
                        ///  Pass the new generated session object
                        /// </summary>
                        string[] arrval = SessionChk.Split('|');
                        bp.SessionId = arrval[1];
                        //mn.SessionId = "0";
                        LstRprt.Add(new PrdExpDtlsReport() { SessionId = bp.SessionId });
                    }

                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GtPrdExpDtlsReport", this.GetType().Name);
                LstRprt = new List<PrdExpDtlsReport> { new PrdExpDtlsReport { ErrorDesc = helper_repository.strinternalerror + " - GtPrdExpDtlsReport" } };
            }
            return LstRprt;
        }

        /// <summary>
        /// SMR - 11/09/2023 - get Product Expiration Summary report controller
        /// </summary>
        /// <param name="bp"></param>
        /// <returns></returns>
        [Route("Reports/GtPrdExpSmryReport")]
        [HttpPost]
        public List<PrdExpSmryReport> GtPrdExpSmryReport([FromBody] PrdExpSmryReport bp)
        {
            ReportsOps rpo = new(appDflts);
            helper_repository helper = new();
            List<PrdExpSmryReport> LstRprt = new();
            try
            {
                string Session = helper.GenerateSession(bp.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, bp.UserID.ToString(), appDflts.TimeOut.ToString());

                if (SessionChk.Contains("-5"))
                {
                    bp.ErrorDesc = SessionChk;
                    LstRprt.Add(new PrdExpSmryReport() { ErrorDesc = bp.ErrorDesc });
                }
                else if (SessionChk.Contains("-6"))
                {
                    bp.ErrorDesc = SessionChk;
                    LstRprt.Add(new PrdExpSmryReport() { ErrorDesc = bp.ErrorDesc });
                }
                else if (SessionChk == "false")
                {
                    LstRprt = rpo.GtPrdExpSmryRprt();


                    if (LstRprt.Count > 0)
                    {

                        LstRprt.First().SessionId = bp.SessionId;
                        //LstRprt.First().ErrorDesc = "0";
                    }
                    else
                    {

                        bp.SessionId = bp.SessionId;
                        //mn.ErrorDesc = "0";
                        LstRprt.Add(new PrdExpSmryReport() { SessionId = bp.SessionId });
                    }

                }
                else
                {

                    LstRprt = rpo.GtPrdExpSmryRprt();


                    if (LstRprt.Count > 0)
                    {

                        string[] arrval = SessionChk.Split('|');
                        LstRprt.First().SessionId = arrval[1];
                        //LstRprt.First().ErrorDesc = "0";
                    }
                    else
                    {
                        /// <summary>
                        ///  Pass the new generated session object
                        /// </summary>
                        string[] arrval = SessionChk.Split('|');
                        bp.SessionId = arrval[1];
                        //mn.SessionId = "0";
                        LstRprt.Add(new PrdExpSmryReport() { SessionId = bp.SessionId });
                    }

                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GtPrdExpSmryReport", this.GetType().Name);
                LstRprt = new List<PrdExpSmryReport> { new PrdExpSmryReport { ErrorDesc = helper_repository.strinternalerror + " - GtPrdExpSmryReport" } };
            }
            return LstRprt;
        }

        /// <summary>
        /// SMR - 11/09/2023 - get Current Room Inventory report controller
        /// </summary>
        /// <param name="bp"></param>
        /// <returns></returns>
        [Route("Reports/GtCrntRmInvReport")]
        [HttpPost]
        public List<CrntRmInvReport> GtCrntRmInvReport([FromBody] BarStatusRprtFlt bp)
        {
            ReportsOps rpo = new(appDflts);
            helper_repository helper = new();
            List<CrntRmInvReport> LstRprt = new();
            try
            {
                string Session = helper.GenerateSession(bp.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, bp.UserID.ToString(), appDflts.TimeOut.ToString());

                if (SessionChk.Contains("-5"))
                {
                    bp.ErrorDesc = SessionChk;
                    LstRprt.Add(new CrntRmInvReport() { ErrorDesc = bp.ErrorDesc });
                }
                else if (SessionChk.Contains("-6"))
                {
                    bp.ErrorDesc = SessionChk;
                    LstRprt.Add(new CrntRmInvReport() { ErrorDesc = bp.ErrorDesc });
                }
                else if (SessionChk == "false")
                {
                    LstRprt = rpo.GtCrntRmInvRprt(bp);


                    if (LstRprt.Count > 0)
                    {

                        LstRprt.First().SessionId = bp.SessionId;
                        //LstRprt.First().ErrorDesc = "0";
                    }
                    else
                    {

                        bp.SessionId = bp.SessionId;
                        //mn.ErrorDesc = "0";
                        LstRprt.Add(new CrntRmInvReport() { SessionId = bp.SessionId });
                    }

                }
                else
                {

                    LstRprt = rpo.GtCrntRmInvRprt(bp);


                    if (LstRprt.Count > 0)
                    {

                        string[] arrval = SessionChk.Split('|');
                        LstRprt.First().SessionId = arrval[1];
                        //LstRprt.First().ErrorDesc = "0";
                    }
                    else
                    {
                        /// <summary>
                        ///  Pass the new generated session object
                        /// </summary>
                        string[] arrval = SessionChk.Split('|');
                        bp.SessionId = arrval[1];
                        //mn.SessionId = "0";
                        LstRprt.Add(new CrntRmInvReport() { SessionId = bp.SessionId });
                    }

                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GtCrntRmInvReport", this.GetType().Name);
                LstRprt = new List<CrntRmInvReport> { new CrntRmInvReport { ErrorDesc = helper_repository.strinternalerror + " - GtCrntRmInvReport" } };
            }
            return LstRprt;
        }

        /// <summary>
        /// SMR - 11/09/2023 - get Current Inventory report controller
        /// </summary>
        /// <param name="bp"></param>
        /// <returns></returns>
        [Route("Reports/GtCrntInvReport")]
        [HttpPost]
        public List<CrntInvtryReport> GtCrntInvReport([FromBody] BarStatusRprtFlt bp)
        {
            ReportsOps rpo = new(appDflts);
            helper_repository helper = new();
            List<CrntInvtryReport> LstRprt = new();
            try
            {
                string Session = helper.GenerateSession(bp.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, bp.UserID.ToString(), appDflts.TimeOut.ToString());

                if (SessionChk.Contains("-5"))
                {
                    bp.ErrorDesc = SessionChk;
                    LstRprt.Add(new CrntInvtryReport() { ErrorDesc = bp.ErrorDesc });
                }
                else if (SessionChk.Contains("-6"))
                {
                    bp.ErrorDesc = SessionChk;
                    LstRprt.Add(new CrntInvtryReport() { ErrorDesc = bp.ErrorDesc });
                }
                else if (SessionChk == "false")
                {
                    LstRprt = rpo.GtCrntInvRprt(bp);


                    if (LstRprt.Count > 0)
                    {

                        LstRprt.First().SessionId = bp.SessionId;
                        //LstRprt.First().ErrorDesc = "0";
                    }
                    else
                    {

                        bp.SessionId = bp.SessionId;
                        //mn.ErrorDesc = "0";
                        LstRprt.Add(new CrntInvtryReport() { SessionId = bp.SessionId });
                    }

                }
                else
                {

                    LstRprt = rpo.GtCrntInvRprt(bp);


                    if (LstRprt.Count > 0)
                    {

                        string[] arrval = SessionChk.Split('|');
                        LstRprt.First().SessionId = arrval[1];
                        //LstRprt.First().ErrorDesc = "0";
                    }
                    else
                    {
                        /// <summary>
                        ///  Pass the new generated session object
                        /// </summary>
                        string[] arrval = SessionChk.Split('|');
                        bp.SessionId = arrval[1];
                        //mn.SessionId = "0";
                        LstRprt.Add(new CrntInvtryReport() { SessionId = bp.SessionId });
                    }

                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GtCrntInvReport", this.GetType().Name);
                LstRprt = new List<CrntInvtryReport> { new CrntInvtryReport { ErrorDesc = helper_repository.strinternalerror + " - GtCrntInvReport" } };
            }
            return LstRprt;
        }

        /// <summary>
        /// SMR - 11/09/2023 - get Inventory Order report controller
        /// </summary>
        /// <param name="bp"></param>
        /// <returns></returns>
        [Route("Reports/GtIntryOrdReport")]
        [HttpPost]
        public List<InventoryOrdreport> GtIntryOrdReport([FromBody] BarStatusRprtFlt bp)
        {
            ReportsOps rpo = new(appDflts);
            helper_repository helper = new();
            List<InventoryOrdreport> LstRprt = new();
            try
            {
                string Session = helper.GenerateSession(bp.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, bp.UserID.ToString(), appDflts.TimeOut.ToString());

                if (SessionChk.Contains("-5"))
                {
                    bp.ErrorDesc = SessionChk;
                    LstRprt.Add(new InventoryOrdreport() { ErrorDesc = bp.ErrorDesc });
                }
                else if (SessionChk.Contains("-6"))
                {
                    bp.ErrorDesc = SessionChk;
                    LstRprt.Add(new InventoryOrdreport() { ErrorDesc = bp.ErrorDesc });
                }
                else if (SessionChk == "false")
                {
                    LstRprt = rpo.GtInventoryOrderRprt(bp);


                    if (LstRprt.Count > 0)
                    {

                        LstRprt.First().SessionId = bp.SessionId;
                        //LstRprt.First().ErrorDesc = "0";
                    }
                    else
                    {

                        bp.SessionId = bp.SessionId;
                        //mn.ErrorDesc = "0";
                        LstRprt.Add(new InventoryOrdreport() { SessionId = bp.SessionId });
                    }

                }
                else
                {

                    LstRprt = rpo.GtInventoryOrderRprt(bp);


                    if (LstRprt.Count > 0)
                    {

                        string[] arrval = SessionChk.Split('|');
                        LstRprt.First().SessionId = arrval[1];
                        //LstRprt.First().ErrorDesc = "0";
                    }
                    else
                    {
                        /// <summary>
                        ///  Pass the new generated session object
                        /// </summary>
                        string[] arrval = SessionChk.Split('|');
                        bp.SessionId = arrval[1];
                        //mn.SessionId = "0";
                        LstRprt.Add(new InventoryOrdreport() { SessionId = bp.SessionId });
                    }

                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GtIntryOrdReport", this.GetType().Name);
                LstRprt = new List<InventoryOrdreport> { new InventoryOrdreport { ErrorDesc = helper_repository.strinternalerror + " - GtIntryOrdReport" } };
            }
            return LstRprt;
        }

        /// <summary>
        /// KRTK - 12/09/2023 - gets data for Attendant Activity report filters
        /// </summary>
        /// <param name="bp"></param>
        /// <returns></returns>
        [Route("Reports/GtAttdntActyReportFltData")]
        [HttpPost]
        public AttendantActReportFltData GtAttdntActyReportFltData([FromBody] AttendantActReportFltData bp)
        {
            ReportsOps rpo = new(appDflts);
            helper_repository helper = new();
            AttendantActReportFltData fltData = new();
            try
            {
                string Session = helper.GenerateSession(bp.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, bp.UserID.ToString(), appDflts.TimeOut.ToString());

                if (SessionChk.Contains("-5"))
                {
                    bp.ErrorDesc = SessionChk;
                    fltData.ErrorDesc = bp.ErrorDesc;
                }
                else if (SessionChk.Contains("-6"))
                {
                    bp.ErrorDesc = SessionChk;
                    fltData.ErrorDesc = bp.ErrorDesc;
                }
                else if (SessionChk == "false")
                {
                    fltData = rpo.GtAttdntActRprtFltData(bp);

                    bp.SessionId = bp.SessionId;
                    
                    fltData.SessionId = bp.SessionId;

                }
                else
                {

                    fltData = rpo.GtAttdntActRprtFltData(bp);


                    /// <summary>
                    ///  Pass the new generated session object
                    /// </summary>
                    string[] arrval = SessionChk.Split('|');
                    bp.SessionId = arrval[1];
                    //mn.SessionId = "0";
                    fltData.SessionId = bp.SessionId;

                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GtAttdntActyReportFltData", this.GetType().Name);
                fltData = new(){ ErrorDesc = helper_repository.strinternalerror + " - GtAttdntActyReportFltData" };
            }
            return fltData;
        }

        /// <summary>
        /// KRTK - 13/09/2023 - gets data for Stock Movement report
        /// </summary>
        /// <param name="bp"></param>
        /// <returns></returns>
        [Route("Reports/GtStckMvmntReport")]
        [HttpPost]
        public List<StckMvmntRprt> GtStckMvmntReport([FromBody] RefillActReportFlt bp)
        {
            ReportsOps rpo = new(appDflts);
            helper_repository helper = new();
            List<StckMvmntRprt> LstRprt = new();
            try
            {
                string Session = helper.GenerateSession(bp.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, bp.UserID.ToString(), appDflts.TimeOut.ToString());

                if (SessionChk.Contains("-5"))
                {
                    bp.ErrorDesc = SessionChk;
                    LstRprt.Add(new StckMvmntRprt() { ErrorDesc = bp.ErrorDesc });
                }
                else if (SessionChk.Contains("-6"))
                {
                    bp.ErrorDesc = SessionChk;
                    LstRprt.Add(new StckMvmntRprt() { ErrorDesc = bp.ErrorDesc });
                }
                else if (SessionChk == "false")
                {
                    LstRprt = rpo.GtStockMovementRprt(bp);


                    if (LstRprt.Count > 0)
                    {

                        LstRprt.First().SessionId = bp.SessionId;
                        //LstRprt.First().ErrorDesc = "0";
                    }
                    else
                    {

                        bp.SessionId = bp.SessionId;
                        //mn.ErrorDesc = "0";
                        LstRprt.Add(new StckMvmntRprt() { SessionId = bp.SessionId });
                    }

                }
                else
                {

                    LstRprt = rpo.GtStockMovementRprt(bp);


                    if (LstRprt.Count > 0)
                    {

                        string[] arrval = SessionChk.Split('|');
                        LstRprt.First().SessionId = arrval[1];
                        //LstRprt.First().ErrorDesc = "0";
                    }
                    else
                    {
                        /// <summary>
                        ///  Pass the new generated session object
                        /// </summary>
                        string[] arrval = SessionChk.Split('|');
                        bp.SessionId = arrval[1];
                        //mn.SessionId = "0";
                        LstRprt.Add(new StckMvmntRprt() { SessionId = bp.SessionId });
                    }

                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GtStckMvmntReport", this.GetType().Name);
                LstRprt = new List<StckMvmntRprt> { new StckMvmntRprt { ErrorDesc = helper_repository.strinternalerror + " - GtStckMvmntReport" } };
            }
            return LstRprt;
        }

        /// <summary>
        /// KRTK - 10/10/2023 - gets data for Sales Analysis Report
        /// </summary>
        /// <param name="bp"></param>
        /// <returns>SalesAnalysisRprt</returns>
        [Route("Reports/GtSlsAnlyssReport")]
        [HttpPost]
        public SalesAnalysisRprt GtSlsAnlyssReport([FromBody] RefillActReportFlt bp)
        {
            ReportsOps rpo = new(appDflts);
            helper_repository helper = new();
            SalesAnalysisRprt Rprt = new();
            try
            {
                string Session = helper.GenerateSession(bp.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, bp.UserID.ToString(), appDflts.TimeOut.ToString());

                if (SessionChk.Contains("-5"))
                {
                    bp.ErrorDesc = SessionChk;
                    Rprt.ErrorDesc = bp.ErrorDesc;
                }
                else if (SessionChk.Contains("-6"))
                {
                    bp.ErrorDesc = SessionChk;
                    Rprt.ErrorDesc = bp.ErrorDesc;
                }
                else if (SessionChk == "false")
                {
                    Rprt = rpo.GtSalesAnalysisRprt(bp);

                    bp.SessionId = bp.SessionId;

                    Rprt.SessionId = bp.SessionId;

                }
                else
                {

                    Rprt = rpo.GtSalesAnalysisRprt(bp);


                    /// <summary>
                    ///  Pass the new generated session object
                    /// </summary>
                    string[] arrval = SessionChk.Split('|');
                    bp.SessionId = arrval[1];
                    //mn.SessionId = "0";
                    Rprt.SessionId = bp.SessionId;

                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GtSlsAnlyssReport", this.GetType().Name);
                Rprt = new SalesAnalysisRprt { ErrorDesc = helper_repository.strinternalerror + " - GtSlsAnlyssReport" };
            }
            return Rprt;
        }


        /// <summary>
        /// KRTK - 02/02/2024 - Sets new transfer number for PMS Adapter
        /// </summary>
        /// <param name="pss"></param>
        /// <returns>Comretvalues</returns>
        [Route("Reports/StNewTransferNumber")]
        [HttpPost]
        public Comretvalues StNewTransferNumber([FromBody] PmsStatusScreen pss)
        {
            Comretvalues cmrt = new();
            helper_repository helper = new();
            PmsReportsOps rops = new(appDflts);
            try
            {
                /// <summary>
                /// KRTK -- 02/02/2024 -- addition of session validation for every api call
                /// Before doing any operation check for session expires or not
                /// 1 - session check flag should be true for this operation. if flag is true then check for session validation otherwise just skip the session validation step.
                /// 2 - if session does not expire then generate a new one and pass to front end.
                /// 3 - if expires then doesnot aliow to do any operation and log out.
                /// 4 - if wrong session passed then Check and pass invalid session.
                /// </summary>
                /// <returns>
                /// [Comretvalues] - Flag (Success/Fail) for Session
                /// </returns>
                string Session = helper.GenerateSession(pss.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, pss.UserID.ToString(), appDflts.TimeOut.ToString());

                if (SessionChk.Contains("-5"))
                {
                    /// <summary>
                    /// session expired
                    /// </summary>
                    pss.ErrorDesc = SessionChk;
                    cmrt.Comm_ErrorDesc = pss.ErrorDesc;
                }
                else if (SessionChk.Contains("-6"))
                {
                    /// <summary>
                    /// invalid session
                    /// </summary>

                    pss.ErrorDesc = SessionChk;
                    cmrt.Comm_ErrorDesc = pss.ErrorDesc;
                }

                /// <summary>
                ///  if sessioncheckflag is false -- dont check for session validation and pass the old session object back again
                /// </summary>

                else if (SessionChk == "false")
                {
                    cmrt = rops.StNewTrnsfrNmbr(pss);
                    cmrt.SessionId = pss.SessionId;
                }
                else
                {
                    cmrt = rops.StNewTrnsfrNmbr(pss);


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
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - StNewTransferNumber()", this.GetType().Name);
                cmrt.Comm_ErrorDesc = helper_repository.strinternalerror + " - StNewTransferNumber()";
            }
            return cmrt;
        }

        /// <summary>
        /// ADH - 04/24/2024  - Gets all Active refill status details
        /// </summary>
        /// <param name="sl"></param>
        /// <returns>
        /// [List<RefillStatusRprt>] - Gets List of Refill status details
        /// </returns>
        [Route("Reports/GetRflStatusRprt")]
        [HttpPost]
        public List<RefillStatusRprt> GtRflStatusRprtDtls([FromBody] RefillStatusRprt sl)
        {
            ReportsOps rpo = new(appDflts);
            helper_repository helper = new();
            List<RefillStatusRprt> Lstobj = new();
            try
            {
                /// <summary>
                /// ADH -- 04/24/2022 -- addition of session validation for every api call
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
                    Lstobj.Add(new RefillStatusRprt() { ErrorDesc = sl.ErrorDesc });
                }
                else if (SessionChk.Contains("-6"))
                {
                    sl.ErrorDesc = SessionChk;
                    Lstobj.Add(new RefillStatusRprt() { ErrorDesc = sl.ErrorDesc });
                }
                else if (SessionChk == "false")
                {
                    Lstobj = rpo.GetRefillStatusReport(sl);


                    if (Lstobj.Count > 0)
                    {

                        Lstobj.First().SessionId = sl.SessionId;
                        //LstSl.First().ErrorDesc = "0";
                    }
                    else
                    {

                        sl.SessionId = sl.SessionId;
                        //sl.ErrorDesc = "0";
                        Lstobj.Add(new RefillStatusRprt() { SessionId = sl.SessionId });
                    }

                }
                else
                {
                   
                    Lstobj = rpo.GetRefillStatusReport(sl);


                    if (Lstobj.Count > 0)
                    {

                        string[] arrval = SessionChk.Split('|');
                        
                    }
                    else
                    {
                        /// <summary>
                        ///  Pass the new generated session object
                        /// </summary>
                        string[] arrval = SessionChk.Split('|');
                        sl.SessionId = arrval[1];
                        //sl.SessionId = "0";
                        Lstobj.Add(new RefillStatusRprt() { ErrorDesc = sl.ErrorDesc });
                    }

                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GtRflStatusRprtDtls", this.GetType().Name);
                Lstobj = new List<RefillStatusRprt> { new RefillStatusRprt { ErrorDesc = helper_repository.strinternalerror + " - GtRflStatusRprtDtls" } };
            }
            return Lstobj;
        }

        /// <summary>
        /// ADH - 04/24/2024 - Gets the List of Rooms New Tech Report Details
        /// </summary>
        /// <param name = "nwtchrprt" ></ param >
        /// <returns>[List<NwTchReport>] - Get A List of New Tech Report Details </returns>

        //[Route("Reports/GetNewTechReport")]
        //[HttpPost]
        //public List<NwTchReport> GtNwTchRprtDetails([FromBody] NwTchReport nwtchrprt)
        //{
        //    ReportsOps rpo = new(appDflts);
        //    helper_repository helper = new();
        //    List<NwTchReport> LstNwTchRprtObj = new();
        //    try
        //    {
        //        /// <summary>
        //        /// ADH -- 04/24/2022 -- addition of session validation for every api call
        //        /// Before doing any operation check for session expires or not
        //        /// 1 - session check flag should be true for this operation. if flag is true then check for session validation otherwise just skip the session validation step.
        //        /// 2 - if session does not expire then generate a new one and pass to front end.
        //        /// 3 - if expires then doesnot aliow to do any operation and log out.
        //        /// 4 - if wrong session passed then Check and pass invalid session.
        //        /// </summary>
        //        /// <returns>
        //        /// [Comretvalues] - Flag (Success/Fail) for Session
        //        /// </returns>
        //        string Session = helper.GenerateSession(nwtchrprt.UserID.ToString());
        //        string SessionChk = helper.SessionCheckWithFlag(Session, nwtchrprt.UserID.ToString(), appDflts.TimeOut.ToString());

        //        if (SessionChk.Contains("-5"))
        //        {
        //            nwtchrprt.ErrorDesc = SessionChk;
        //            LstNwTchRprtObj.Add(new NwTchReport() { ErrorDesc = nwtchrprt.ErrorDesc });
        //        }
        //        else if (SessionChk.Contains("-6"))
        //        {
        //            nwtchrprt.ErrorDesc = SessionChk;
        //            LstNwTchRprtObj.Add(new NwTchReport() { ErrorDesc = nwtchrprt.ErrorDesc });
        //        }
        //        else if (SessionChk == "false")
        //        {
        //            LstNwTchRprtObj = rpo.GtNewTechRprt(nwtchrprt);


        //            if (LstNwTchRprtObj.Count > 0)
        //            {

        //                LstNwTchRprtObj.First().SessionId = nwtchrprt.SessionId;
        //            }
        //            else
        //            {

        //                nwtchrprt.SessionId = nwtchrprt.SessionId;
        //                //sl.ErrorDesc = "0";
        //                LstNwTchRprtObj.Add(new NwTchReport() { SessionId = nwtchrprt.SessionId });
        //            }

        //        }
        //        else
        //        {

        //             LstNwTchRprtObj = rpo.GtNewTechRprt(nwtchrprt);


        //            if (LstNwTchRprtObj.Count > 0)
        //            {

        //                string[] arrval = SessionChk.Split('|');
        //            }
        //            else
        //            {
        //                /// <summary>
        //                ///  Pass the new generated session object
        //                /// </summary>
        //                string[] arrval = SessionChk.Split('|');
        //                nwtchrprt.SessionId = arrval[1];
        //                //sl.SessionId = "0";
        //                LstNwTchRprtObj.Add(new NwTchReport() { ErrorDesc = nwtchrprt.ErrorDesc });
        //            }

        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        S5NTPErrorPublisher ErrorPublish = new(appDflts);
        //        DataSet dstDB = new();
        //        dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GtNwTchRprtDetails", this.GetType().Name);
        //        LstNwTchRprtObj = new List<NwTchReport> { new NwTchReport { ErrorDesc = helper_repository.strinternalerror + " - GtNwTchRprtDetails" } };
        //    }
        //    return LstNwTchRprtObj;
        //}

        /// <summary>
        /// CHAI - 10/15/2025 - Gets the List of Rooms and  Tech Report Details
        /// </summary>
        /// <param name = "nwtchrprt" ></ param >
        /// <returns>[List<NewTechReport>] - Get A List of New Tech Report Details </returns>
        [Route("Reports/GetNewTechReport")]
        [HttpPost]
        public List<NwTchReport> GtNwTchRprtDetails([FromBody] NwTchReport nwtchrprt)
        {
            ReportsOps rpo = new(appDflts);
            helper_repository helper = new();
            List<NwTchReport> LstNwTchRprtObj = new();
            try
            {
                /// <summary>
                /// ADH -- 04/24/2022 -- addition of session validation for every api call
                /// Before doing any operation check for session expires or not
                /// 1 - session check flag should be true for this operation. if flag is true then check for session validation otherwise just skip the session validation step.
                /// 2 - if session does not expire then generate a new one and pass to front end.
                /// 3 - if expires then doesnot aliow to do any operation and log out.
                /// 4 - if wrong session passed then Check and pass invalid session.
                /// </summary>
                /// <returns>
                /// [Comretvalues] - Flag (Success/Fail) for Session
                /// </returns>
                string Session = helper.GenerateSession(nwtchrprt.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, nwtchrprt.UserID.ToString(), appDflts.TimeOut.ToString());

                if (SessionChk.Contains("-5"))
                {
                    nwtchrprt.ErrorDesc = SessionChk;
                    LstNwTchRprtObj.Add(new NwTchReport() { ErrorDesc = nwtchrprt.ErrorDesc });
                }
                else if (SessionChk.Contains("-6"))
                {
                    nwtchrprt.ErrorDesc = SessionChk;
                    LstNwTchRprtObj.Add(new NwTchReport() { ErrorDesc = nwtchrprt.ErrorDesc });
                }
                else if (SessionChk == "false")
                {
                    LstNwTchRprtObj = rpo.GtNewTechRprt(nwtchrprt);


                    if (LstNwTchRprtObj.Count > 0)
                    {

                        LstNwTchRprtObj.First().SessionId = nwtchrprt.SessionId;
                    }
                    else
                    {

                        nwtchrprt.SessionId = nwtchrprt.SessionId;
                        //sl.ErrorDesc = "0";
                        LstNwTchRprtObj.Add(new NwTchReport() { SessionId = nwtchrprt.SessionId });
                    }

                }
                else
                {

                    LstNwTchRprtObj = rpo.GtNewTechRprt(nwtchrprt);


                    if (LstNwTchRprtObj.Count > 0)
                    {

                        string[] arrval = SessionChk.Split('|');
                    }
                    else
                    {
                        /// <summary>
                        ///  Pass the new generated session object
                        /// </summary>
                        string[] arrval = SessionChk.Split('|');
                        nwtchrprt.SessionId = arrval[1];
                        //sl.SessionId = "0";
                        LstNwTchRprtObj.Add(new NwTchReport() { ErrorDesc = nwtchrprt.ErrorDesc });
                    }

                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GtNwTchRprtDetails", this.GetType().Name);
                LstNwTchRprtObj = new List<NwTchReport> { new NwTchReport { ErrorDesc = helper_repository.strinternalerror + " - GtNwTchRprtDetails" } };
            }
            return LstNwTchRprtObj;
        }
    }
}
