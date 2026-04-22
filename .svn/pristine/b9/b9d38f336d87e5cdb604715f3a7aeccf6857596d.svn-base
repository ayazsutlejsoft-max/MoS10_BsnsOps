using NTPS5.BsnsOps.BarEventsOps;
using NTPS5.BsnsOps.Model.Events;

namespace NTPS5.Controllers
{
    public class BarOpsController : Controller
    {
        private ApplicationDefaults appDflts;
        /// <summary>
        /// Pick Config setting from appsettings.json
        /// </summary>
        /// <param name="ApplicationDefaults"></param>
        public BarOpsController(IOptions<ApplicationDefaults> ApplicationDefaults)
        {
            appDflts = new ApplicationDefaults();
            appDflts = ApplicationDefaults.Value;
        }

        /// <summary>
        /// KRTK - 21/12/2022 - Gets plugin data of all barphy plugins or plugin data of a particular record using bar ID
        /// </summary>
        /// <param name="bp">BarPhysicalPlugin</param>
        /// <returns>
        /// [List<BarPhyPlugin>] - Plugin info of all barphy plugins
        /// </returns>
        [Route("BarOps/GtBarPhyPluginData")]
        [HttpPost]
        public List<BarPhysicalPlugin> GtBarPhyPluginData([FromBody] BarPhysicalPlugin bp)
        {
            BarOps bpo = new(appDflts);
            helper_repository helper = new();
            List<BarPhysicalPlugin> LstBarPhy = new();
            try
            {
                string Session = helper.GenerateSession(bp.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, bp.UserID.ToString(), appDflts.TimeOut.ToString());

                if (SessionChk.Contains("-5"))
                {
                    bp.ErrorDesc = SessionChk;
                    LstBarPhy.Add(bp);
                }
                else if (SessionChk.Contains("-6"))
                {
                    bp.ErrorDesc = SessionChk;
                    LstBarPhy.Add(bp);
                }
                else if (SessionChk == "false")
                {
                    LstBarPhy = bpo.GetBarPhysicalPluginDtls(bp.Bar_barId);


                    if (LstBarPhy.Count > 0)
                    {

                        LstBarPhy.First().SessionId = bp.SessionId;
                        //LstBmlp.First().ErrorDesc = "0";
                    }
                    else
                    {

                        bp.SessionId = bp.SessionId;
                        //mn.ErrorDesc = "0";
                        LstBarPhy.Add(bp);
                    }

                }
                else
                {

                    LstBarPhy = bpo.GetBarPhysicalPluginDtls(bp.Bar_barId);


                    if (LstBarPhy.Count > 0)
                    {

                        string[] arrval = SessionChk.Split('|');
                        //LstBmlp.First().SessionId = arrval[1];
                        //LstBmlp.First().ErrorDesc = "0";
                    }
                    else
                    {
                        /// <summary>
                        ///  Pass the new generated session object
                        /// </summary>
                        string[] arrval = SessionChk.Split('|');
                        bp.SessionId = arrval[1];
                        //mn.SessionId = "0";
                        LstBarPhy.Add(bp);
                    }

                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GtBarPhyPluginData", this.GetType().Name);
                LstBarPhy = new List<BarPhysicalPlugin> { new BarPhysicalPlugin { ErrorDesc = helper_repository.strinternalerror + " - GtBarPhyPluginData" } };
            }
            return LstBarPhy;
        }


        /// <summary>
        /// KRTK - 03/01/2023 - Inserts/updates a record in barphyplugin table using primary key. 0 for insertion, ID for updation
        /// </summary>
        /// <param name="bl">BarPhysicalPlugin</param>
        /// <returns>
        /// [Comretvalue] - Returns ID in error desc for insertion, 0 for updation, -1 for no matching record to update
        /// </returns>
        [Route("BarOps/SvBarPhysicalPlugin")]
        [HttpPost]
        public Comretvalues SvBarPhysicalPlugin([FromBody] BarPhysicalPlugin bl)
        {

            BarOps bpo = new(appDflts);
            helper_repository helper = new();
            Comretvalues cmrt = new();
            try
            {
                string Session = helper.GenerateSession(bl.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, bl.UserID.ToString(), appDflts.TimeOut.ToString());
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
                    cmrt = bpo.SvBrPhyPlgn(bl);
                    cmrt.SessionId = bl.SessionId;
                }
                else
                {
                    cmrt = bpo.SvBrPhyPlgn(bl);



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
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- SvBarPhysicalPlugin", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- SvBarPhysicalPlugin" };
            }

            return cmrt;
        }

        /*
        /// <summary>
        /// KRTK - 03/01/2023 - Inserts/updates a record in barphypluginirshelf table using primary key. 0 for insertion, ID for updation
        /// </summary>
        /// <param name="bl">BarPhyPluginIrShelf</param>
        /// <returns>
        /// [Comretvalue] - Returns ID in error desc for insertion, 0 for updation, -1 for no matching record to update
        /// </returns>
        [Route("BarOps/SvBarPhyPluginIrShelf")]
        [HttpPost]
        public Comretvalues SvBarPhyPluginIrShelf([FromBody] BarPhyPluginIrShelf bl)
        {

            BarOps bpo = new(appDflts);
            helper_repository helper = new();
            Comretvalues cmrt = new();
            try
            {
                string Session = helper.GenerateSession(bl.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, bl.UserID.ToString(), appDflts.TimeOut.ToString());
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
                    cmrt = bpo.SvBrPhyPlgnIRs(bl);
                    cmrt.SessionId = bl.SessionId;
                }
                else
                {
                    cmrt = bpo.SvBrPhyPlgnIRs(bl);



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
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- SvBarPhyPluginIrShelf", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- SvBarPhyPluginIrShelf" };
            }

            return cmrt;
        }
        */

        [Route("BarOps/SvBarPhyPluginBluetooth")]
        [HttpPost]
        public Comretvalues SvBarPhyPluginBluetooth([FromBody] BarPhyPluginBluetooth bl)
        {

            BarOps bpo = new(appDflts);
            helper_repository helper = new();
            Comretvalues cmrt = new();
            try
            {
                string Session = helper.GenerateSession(bl.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, bl.UserID.ToString(), appDflts.TimeOut.ToString());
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
                    cmrt = bpo.SvBrPhyPlgnBl(bl);
                    cmrt.SessionId = bl.SessionId;
                }
                else
                {
                    cmrt = bpo.SvBrPhyPlgnBl(bl);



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
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- SvBarPhyPluginBluetooth", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- SvBarPhyPluginBluetooth" };
            }

            return cmrt;
        }

        [Route("BarOps/SvBarPhyPluginConfig")]
        [HttpPost]
        public Comretvalues SvBarPhyPluginConfig([FromBody] BarPhyPluginConfig bl)
        {

            BarOps bpo = new(appDflts);
            helper_repository helper = new();
            Comretvalues cmrt = new();
            try
            {
                string Session = helper.GenerateSession(bl.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, bl.UserID.ToString(), appDflts.TimeOut.ToString());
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
                    cmrt = bpo.SvBrPhyPlgnCfg(bl);
                    cmrt.SessionId = bl.SessionId;
                }
                else
                {
                    cmrt = bpo.SvBrPhyPlgnCfg(bl);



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
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- SvBarPhyPluginConfig", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- SvBarPhyPluginConfig" };
            }

            return cmrt;
        }

        [Route("BarOps/SvBarPhyPluginDatastore")]
        [HttpPost]
        public Comretvalues SvBarPhyPluginDatastore([FromBody] BarPhyPluginDatastore bl)
        {

            BarOps bpo = new(appDflts);
            helper_repository helper = new();
            Comretvalues cmrt = new();
            try
            {
                string Session = helper.GenerateSession(bl.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, bl.UserID.ToString(), appDflts.TimeOut.ToString());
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
                    cmrt = bpo.SvBrPhyPlgnDs(bl);
                    cmrt.SessionId = bl.SessionId;
                }
                else
                {
                    cmrt = bpo.SvBrPhyPlgnDs(bl);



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
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- SvBarPhyPluginDatastore", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- SvBarPhyPluginDatastore" };
            }

            return cmrt;
        }

        [Route("BarOps/SvBarPhyPluginDirectcomm")]
        [HttpPost]
        public Comretvalues SvBarPhyPluginDirectcomm([FromBody] BarPhyPluginDirectcomm bl)
        {

            BarOps bpo = new(appDflts);
            helper_repository helper = new();
            Comretvalues cmrt = new();
            try
            {
                string Session = helper.GenerateSession(bl.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, bl.UserID.ToString(), appDflts.TimeOut.ToString());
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
                    cmrt = bpo.SvBrPhyPlgnDc(bl);
                    cmrt.SessionId = bl.SessionId;
                }
                else
                {
                    cmrt = bpo.SvBrPhyPlgnDc(bl);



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
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- SvBarPhyPluginDirectcomm", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- SvBarPhyPluginDirectcomm" };
            }

            return cmrt;
        }
        /*
        [Route("BarOps/SvBarPhyPluginDoor")]
        [HttpPost]
        public Comretvalues SvBarPhyPluginDoor([FromBody] BarPhyPluginDoor bl)
        {

            BarOps bpo = new(appDflts);
            helper_repository helper = new();
            Comretvalues cmrt = new();
            try
            {
                string Session = helper.GenerateSession(bl.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, bl.UserID.ToString(), appDflts.TimeOut.ToString());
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
                    cmrt = bpo.SvBrPhyPlgnDr(bl);
                    cmrt.SessionId = bl.SessionId;
                }
                else
                {
                    cmrt = bpo.SvBrPhyPlgnDr(bl);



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
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- SvBarPhyPluginDoor", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- SvBarPhyPluginDoor" };
            }

            return cmrt;
        }
        */

        [Route("BarOps/SvBarPhyPluginGlobal")]
        [HttpPost]
        public Comretvalues SvBarPhyPluginGlobal([FromBody] BarPhyPluginGlobal bl)
        {

            BarOps bpo = new(appDflts);
            helper_repository helper = new();
            Comretvalues cmrt = new();
            try
            {
                string Session = helper.GenerateSession(bl.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, bl.UserID.ToString(), appDflts.TimeOut.ToString());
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
                    cmrt = bpo.SvBrPhyPlgnGbl(bl);
                    cmrt.SessionId = bl.SessionId;
                }
                else
                {
                    cmrt = bpo.SvBrPhyPlgnGbl(bl);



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
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- SvBarPhyPluginGlobal", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- SvBarPhyPluginGlobal" };
            }

            return cmrt;
        }

        [Route("BarOps/SvBarPhyPluginPower")]
        [HttpPost]
        public Comretvalues SvBarPhyPluginPower([FromBody] BarPhyPluginPower bl)
        {

            BarOps bpo = new(appDflts);
            helper_repository helper = new();
            Comretvalues cmrt = new();
            try
            {
                string Session = helper.GenerateSession(bl.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, bl.UserID.ToString(), appDflts.TimeOut.ToString());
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
                    cmrt = bpo.SvBrPhyPlgnPwr(bl);
                    cmrt.SessionId = bl.SessionId;
                }
                else
                {
                    cmrt = bpo.SvBrPhyPlgnPwr(bl);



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
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- SvBarPhyPluginPower", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- SvBarPhyPluginPower" };
            }

            return cmrt;
        }

        [Route("BarOps/SvBarPhyPluginRefill")]
        [HttpPost]
        public Comretvalues SvBarPhyPluginRefill([FromBody] BarPhyPluginRefill bl)
        {

            BarOps bpo = new(appDflts);
            helper_repository helper = new();
            Comretvalues cmrt = new();
            try
            {
                string Session = helper.GenerateSession(bl.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, bl.UserID.ToString(), appDflts.TimeOut.ToString());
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
                    cmrt = bpo.SvBrPhyPlgnRfl(bl);
                    cmrt.SessionId = bl.SessionId;
                }
                else
                {
                    cmrt = bpo.SvBrPhyPlgnRfl(bl);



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
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- SvBarPhyPluginRefill", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- SvBarPhyPluginRefill" };
            }

            return cmrt;
        }

        [Route("BarOps/SvBarPhyPluginSafe")]
        [HttpPost]
        public Comretvalues SvBarPhyPluginSafe([FromBody] BarPhyPluginSafe bl)
        {

            BarOps bpo = new(appDflts);
            helper_repository helper = new();
            Comretvalues cmrt = new();
            try
            {
                string Session = helper.GenerateSession(bl.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, bl.UserID.ToString(), appDflts.TimeOut.ToString());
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
                    cmrt = bpo.SvBrPhyPlgnSf(bl);
                    cmrt.SessionId = bl.SessionId;
                }
                else
                {
                    cmrt = bpo.SvBrPhyPlgnSf(bl);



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
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- SvBarPhyPluginSafe", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- SvBarPhyPluginSafe" };
            }

            return cmrt;
        }

        [Route("BarOps/SvBarPhyPluginWiPort")]
        [HttpPost]
        public Comretvalues SvBarPhyPluginWiPort([FromBody] BarPhyPluginWiPort bl)
        {

            BarOps bpo = new(appDflts);
            helper_repository helper = new();
            Comretvalues cmrt = new();
            try
            {
                string Session = helper.GenerateSession(bl.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, bl.UserID.ToString(), appDflts.TimeOut.ToString());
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
                    cmrt = bpo.SvBrPhyPlgnWp(bl);
                    cmrt.SessionId = bl.SessionId;
                }
                else
                {
                    cmrt = bpo.SvBrPhyPlgnWp(bl);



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
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- SvBarPhyPluginWiPort", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- SvBarPhyPluginWiPort" };
            }

            return cmrt;
        }

    }
}
