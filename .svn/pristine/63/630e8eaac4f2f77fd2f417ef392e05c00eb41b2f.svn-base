using ConfigurationBsnsOps;
using NTPS5.BsnsOps.Model.Events;
using S5NTP.BarCommandBsnsOps;
using System.Text;

namespace NTPS5.Controllers
{
    public class ConfigController : Controller
    {
        private ApplicationDefaults appDflts;
        public helper_repository helper = new();
        public ConfigController(IOptions<ApplicationDefaults> ApplicationDefaults)
        {
            appDflts = new ApplicationDefaults();
            appDflts = ApplicationDefaults.Value;
        }

        /// <summary>
        /// ADH -- 11/04/2022 -- Save Addresses info
        /// </summary>
        /// <param name="adr">Addresses</param>
        /// <returns>
        /// [Comretvalues] - Flag (Success/Fail)
        /// </returns>
        [Route("Config/SaveAddresses")]
        [HttpPost]
        public Comretvalues Save_Addresses([FromBody] Addresses adr)
        {
            ConfigurationOps confops = new(appDflts);
            Comretvalues cmrt = new();

            try
            {
                /// <summary>
                /// ADH -- 09/03/2022 -- addition of session validation for every api call
                /// Before doing any operation check for session expires or not
                /// 1 - session check flag should be true for this operation. if flag is true then check for session validation otherwise just skip the session validation step.
                /// 2 - if session does not expire then generate a new one and pass to front end.
                /// 3 - if expires then doesnot aliow to do any operation and log out.
                /// 4 - if wrong session passed then Check and pass invalid session.
                /// </summary>
                /// <returns>
                /// [Comretvalues] - Flag (Success/Fail) for Session
                /// </returns>


                string Session = helper.GenerateSession(adr.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, adr.UserID.ToString(), appDflts.TimeOut.ToString());
                //string SessionChk = helper.SessionCheckWithFlag(adr.SessionId, adr.UserID.ToString(), appDflts.TimeOut.ToString());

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
                    cmrt = confops.Addresses_Save(adr);
                    cmrt.SessionId = adr.SessionId;
                }
                else
                {
                    cmrt = confops.Addresses_Save(adr);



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
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - Save_Addresses()", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- Save_Addresses()" };
            }
            return cmrt;
        }

        /// <summary>
        /// ADH -- 11/04/2022 -- Get Individual Addresses Details info Based On ID
        /// <param name="adr">Addresses</param>
        /// </summary>
        /// <returns>
        /// Addresses -- ID for Success -1 for Fail
        /// </returns>
        [Route("Config/GtAddressesDtls")]
        [HttpPost]
        public Addresses Gt_AddressesDtls([FromBody] Addresses adr)
        {
            ConfigurationOps confops = new(appDflts);
            try
            {
                /// <summary>
                /// ADH -- 09/03/2022 -- addition of session validation for every api call
                /// Before doing any operation check for session expires or not
                /// 1 - session check flag should be true for this operation. if flag is true then check for session validation otherwise just skip the session validation step.
                /// 2 - if session does not expire then generate a new one and pass to front end.
                /// 3 - if expires then doesnot aliow to do any operation and log out.
                /// 4 - if wrong session passed then Check and pass invalid session.
                /// </summary>
                /// <returns>
                /// [Comretvalues] - Flag (Success/Fail) for Session
                /// </returns>


                string Session = helper.GenerateSession(adr.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, adr.UserID.ToString(), appDflts.TimeOut.ToString());
                //string SessionChk = helper.SessionCheckWithFlag(adr.SessionId, adr.UserID.ToString(), appDflts.TimeOut.ToString());

                if (SessionChk.Contains("-5"))
                {
                    /// <summary>
                    /// session expired
                    /// </summary>
                    adr.ErrorDesc = SessionChk;
                }
                else if (SessionChk.Contains("-6"))
                {
                    /// <summary>
                    /// invalid session
                    /// </summary>

                    adr.ErrorDesc = SessionChk;
                }

                /// <summary>
                ///  if sessioncheckflag is false -- dont check for session validation and pass the old session object back again
                /// </summary>

                else if (SessionChk == "false")
                {
                    adr = confops.Get_AddressesDtls();
                    adr.SessionId = adr.SessionId;
                }
                else
                {
                    adr = confops.Get_AddressesDtls();



                    /// <summary>
                    ///  Pass the new generated session object
                    /// </summary>
                    string[] arrval = SessionChk.Split('|');
                    adr.SessionId = arrval[1];
                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - Gt_AddressesDtls()", this.GetType().Name);
                adr.ErrorDesc = helper_repository.strinternalerror + " - Gt_AddressesDtls()";
            }
            return adr;
        }

        /// <summary>
        /// ADH -- 13/04/2022 -- Save Global Options info
        /// </summary>
        /// <param name="LstGlb">List[GlobalOption]</param>
        /// <returns>
        /// ComretValues- Flag (Success/Fail)
        /// </returns>
        [Route("Config/SaveGlobalOptions")]
        [HttpPost]
        public Comretvalues Save_GlobalOptions([FromBody] List<GlobalOption> LstGlb)
        {
            ConfigurationOps confops = new(appDflts);
            Comretvalues cmrt = new();

            try
            {
                /// <summary>
                /// ADH -- 09/03/2022 -- addition of session validation for every api call
                /// Before doing any operation check for session expires or not
                /// 1 - session check flag should be true for this operation. if flag is true then check for session validation otherwise just skip the session validation step.
                /// 2 - if session does not expire then generate a new one and pass to front end.
                /// 3 - if expires then doesnot aliow to do any operation and log out.
                /// 4 - if wrong session passed then Check and pass invalid session.
                /// </summary>
                /// <returns>
                /// [Comretvalues] - Flag (Success/Fail) for Session
                /// </returns>


                string Session = helper.GenerateSession(LstGlb.First().UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, LstGlb.First().UserID.ToString(), appDflts.TimeOut.ToString());
                //string SessionChk = helper.SessionCheckWithFlag(LstGlb.First().SessionId, LstGlb.First().UserID.ToString(), appDflts.TimeOut.ToString());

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
                    cmrt = confops.GlobalOption_Save(LstGlb);
                    cmrt.SessionId = LstGlb.First().SessionId;
                }
                else
                {
                    cmrt = confops.GlobalOption_Save(LstGlb);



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
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - Save_GlobalOptions()", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- Save_GlobalOptions()" };
            }
            return cmrt;
        }


        /// <summary>
        /// ADH - 13/04/2022 - Get All Global Options Info
        /// <param name="glb">GlobalOption</param>
        /// </summary>
        /// <returns>
        /// [List<GlobalOption>] - Get A list of all GlobalOption with ErrorDesc in list
        /// </returns>
        [Route("Config/GtAllGlobalOptions")]
        [HttpPost]
        public List<GlobalOption> Gt_AllGlobalOptionsDtls([FromBody] GlobalOption glb)
        {
            ConfigurationOps confops = new(appDflts);
            List<GlobalOption> LstGlb = new();
            try
            {
                /// <summary>
                /// ADH -- 09/03/2022 -- addition of session validation for every api call
                /// Before doing any operation check for session expires or not
                /// 1 - session check flag should be true for this operation. if flag is true then check for session validation otherwise just skip the session validation step.
                /// 2 - if session does not expire then generate a new one and pass to front end.
                /// 3 - if expires then doesnot aliow to do any operation and log out.
                /// 4 - if wrong session passed then Check and pass invalid session.
                /// </summary>
                /// <returns>
                /// [Comretvalues] - Flag (Success/Fail) for Session
                /// </returns>


                string Session = helper.GenerateSession(glb.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, glb.UserID.ToString(), appDflts.TimeOut.ToString());
                //string SessionChk = helper.SessionCheckWithFlag(glb.SessionId, glb.UserID.ToString(), appDflts.TimeOut.ToString());


                if (SessionChk.Contains("-5"))
                {
                    /// <summary>
                    /// session expired
                    /// </summary>
                    glb.ErrorDesc = SessionChk;
                    LstGlb.Add(glb);
                }
                else if (SessionChk.Contains("-6"))
                {

                    /// <summary>
                    /// invalid session
                    /// </summary>
                    glb.ErrorDesc = SessionChk;
                    LstGlb.Add(glb);
                }
                /// <summary>
                ///  if sessioncheckflag is false -- dont check for session validation and pass the old session object back again
                /// </summary>
                else if (SessionChk == "false")
                {
                    LstGlb = confops.GetGlobalOptionsDtls();


                    if (LstGlb.Count > 0)
                    {

                        LstGlb.First().SessionId = glb.SessionId;
                        //LstUP.First().ErrorDesc = "0";
                    }


                }
                else
                {

                    LstGlb = confops.GetGlobalOptionsDtls();


                    if (LstGlb.Count > 0)
                    {

                        string[] arrval = SessionChk.Split('|');
                        LstGlb.First().SessionId = arrval[1];
                        //LstUP.First().ErrorDesc = "0";
                    }
                    else
                    {
                        /// <summary>
                        ///  Pass the new generated session object
                        /// </summary>
                        string[] arrval = SessionChk.Split('|');
                        LstGlb.First().SessionId = arrval[1];


                    }

                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GtAllGlobalOptionsDtls()", this.GetType().Name);
                LstGlb = new List<GlobalOption> { new GlobalOption { ErrorDesc = helper_repository.strinternalerror + "- GtAllGlobalOptionsDtls()" } };
            }
            return LstGlb;
        }

        /// <summary>
        /// ADH -- 15/04/2022 -- Save Alarm Options info
        /// </summary>
        /// <param name="Lstalm">List[AlarmOptions]</param>
        /// <returns>
        /// ComretValues - Flag (Success/Fail)
        /// </returns>
        [Route("Config/SaveAlarmOptions")]
        [HttpPost]
        public Comretvalues Save_AlarmOptions([FromBody] List<AlarmOptions> Lstalm)
        {
            ConfigurationOps confops = new(appDflts);
            Comretvalues cmrt = new();

            try
            {
                /// <summary>
                /// ADH -- 09/03/2022 -- addition of session validation for every api call
                /// Before doing any operation check for session expires or not
                /// 1 - session check flag should be true for this operation. if flag is true then check for session validation otherwise just skip the session validation step.
                /// 2 - if session does not expire then generate a new one and pass to front end.
                /// 3 - if expires then doesnot aliow to do any operation and log out.
                /// 4 - if wrong session passed then Check and pass invalid session.
                /// </summary>
                /// <returns>
                /// [Comretvalues] - Flag (Success/Fail) for Session
                /// </returns>


                string Session = helper.GenerateSession(Lstalm.First().UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, Lstalm.First().UserID.ToString(), appDflts.TimeOut.ToString());
                //string SessionChk = helper.SessionCheckWithFlag(Lstalm.First().SessionId, Lstalm.First().UserID.ToString(), appDflts.TimeOut.ToString());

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
                    cmrt = confops.AlarmOptions_Save(Lstalm);
                    cmrt.SessionId = Lstalm.First().SessionId;
                }
                else
                {
                    cmrt = confops.AlarmOptions_Save(Lstalm);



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
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - Save_AlarmOptions()", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- Save_AlarmOptions()" };
            }
            return cmrt;
        }


        /// <summary>
        /// ADH - 15/04/2022 - Get All Alarm Options Info
        /// <param name="alm">AlarmOptions</param>
        /// </summary>
        /// <returns>
        /// [List<AlarmOptions>] - Get A list of all AlarmOptions with ErrorDesc in list
        /// </returns>
        [Route("Config/GtAllAlarmOptions")]
        [HttpPost]
        public List<AlarmOptions> GtAllAlarmOptionsDtls([FromBody] AlarmOptions alm)
        {
            ConfigurationOps confops = new(appDflts);
            List<AlarmOptions> Lstalm = new();
            try
            {
                /// <summary>
                /// ADH -- 09/03/2022 -- addition of session validation for every api call
                /// Before doing any operation check for session expires or not
                /// 1 - session check flag should be true for this operation. if flag is true then check for session validation otherwise just skip the session validation step.
                /// 2 - if session does not expire then generate a new one and pass to front end.
                /// 3 - if expires then doesnot allow to do any operation and log out.
                /// 4 - if wrong session passed then Check and pass invalid session.
                /// </summary>
                /// <returns>
                /// [Comretvalues] - Flag (Success/Fail) for Session
                /// </returns>


                string Session = helper.GenerateSession(alm.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, alm.UserID.ToString(), appDflts.TimeOut.ToString());
                //string SessionChk = helper.SessionCheckWithFlag(alm.SessionId, alm.UserID.ToString(), appDflts.TimeOut.ToString());


                if (SessionChk.Contains("-5"))
                {
                    /// <summary>
                    /// session expired
                    /// </summary>
                    alm.ErrorDesc = SessionChk;
                    Lstalm.Add(alm);
                }
                else if (SessionChk.Contains("-6"))
                {

                    /// <summary>
                    /// invalid session
                    /// </summary>
                    alm.ErrorDesc = SessionChk;
                    Lstalm.Add(alm);
                }
                /// <summary>
                ///  if sessioncheckflag is false -- dont check for session validation and pass the old session object back again
                /// </summary>
                else if (SessionChk == "false")
                {
                    Lstalm = confops.GetAlarmOptionsDtls();


                    if (Lstalm.Count > 0)
                    {

                        Lstalm.First().SessionId = alm.SessionId;
                        //LstUP.First().ErrorDesc = "0";
                    }


                }
                else
                {

                    Lstalm = confops.GetAlarmOptionsDtls();


                    if (Lstalm.Count > 0)
                    {

                        string[] arrval = SessionChk.Split('|');
                        Lstalm.First().SessionId = arrval[1];
                        //LstUP.First().ErrorDesc = "0";
                    }
                    else
                    {
                        /// <summary>
                        ///  Pass the new generated session object
                        /// </summary>
                        string[] arrval = SessionChk.Split('|');
                        Lstalm.First().SessionId = arrval[1];


                    }

                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GtAllGlobalOptionsDtls()", this.GetType().Name);
                Lstalm = new List<AlarmOptions> { new AlarmOptions { ErrorDesc = helper_repository.strinternalerror + "- GtAllAlarmOptionsDtls()" } };
            }
            return Lstalm;
        }

        /// <summary>
        /// ADH -- 18/04/2022 -- Save Bar Options info
        /// </summary>
        /// <param name="LstGlb">List[BarOptions]</param>
        /// <returns>
        /// Comretvalues - Flag (Success/Fail)
        /// </returns>
        [Route("Config/SaveBarOptions")]
        [HttpPost]
        public Comretvalues Save_BarOptions([FromBody] List<BarOptions> LstGlb)
        {
            ConfigurationOps confops = new(appDflts);
            Comretvalues cmrt = new();
            BarCommandOps cmdOps = new(appDflts);
            try
            {
                /// <summary>
                /// ADH -- 09/03/2022 -- addition of session validation for every api call
                /// Before doing any operation check for session expires or not
                /// 1 - session check flag should be true for this operation. if flag is true then check for session validation otherwise just skip the session validation step.
                /// 2 - if session does not expire then generate a new one and pass to front end.
                /// 3 - if expires then doesnot aliow to do any operation and log out.
                /// 4 - if wrong session passed then Check and pass invalid session.
                /// </summary>
                /// <returns>
                /// [Comretvalues] - Flag (Success/Fail) for Session
                /// </returns>


                string Session = helper.GenerateSession(LstGlb.First().UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, LstGlb.First().UserID.ToString(), appDflts.TimeOut.ToString());
                //string SessionChk = helper.SessionCheckWithFlag(LstGlb.First().SessionId, LstGlb.First().UserID.ToString(), appDflts.TimeOut.ToString());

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
                    cmrt = confops.BarOptions_Save(LstGlb);
                    cmrt.SessionId = LstGlb.First().SessionId;

                    //once save is done - call barcommandapi service to send vendtime and light levels for connected bars
                    Task.Factory.StartNew(() =>
                    {
                        cmdOps.ExtApicallForLightLvlVendTimeChngs(LstGlb.First());
                        Thread.Yield();
                    }, TaskCreationOptions.PreferFairness);
                }
                else
                {
                    cmrt = confops.BarOptions_Save(LstGlb);



                    /// <summary>
                    ///  Pass the new generated session object
                    /// </summary>
                    string[] arrval = SessionChk.Split('|');
                    cmrt.SessionId = arrval[1];

                    //once save is done - call barcommandapi service to send vendtime and light levels for connected bars
                    Task.Factory.StartNew(() =>
                    {
                        cmdOps.ExtApicallForLightLvlVendTimeChngs(LstGlb.First());
                        Thread.Yield();
                    }, TaskCreationOptions.PreferFairness);
                }


            }

            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - Save_BarOptions()", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- Save_BarOptions()" };
            }
            return cmrt;
        }


        /// <summary>
        /// ADH - 18/04/2022 - Get All Bar Options Info
        /// <param name="glb">BarOptions</param>
        /// </summary>
        /// <returns>
        /// [List<BarOptions>] - Get A list of all Bar Options with ErrorDesc in list
        /// </returns>
        [Route("Config/GtAllBarOptions")]
        [HttpPost]
        public List<BarOptions> Gt_AllBarOptionsDtls([FromBody] BarOptions glb)
        {
            ConfigurationOps confops = new(appDflts);
            List<BarOptions> LstGlb = new();
            try
            {
                /// <summary>
                /// ADH -- 09/03/2022 -- addition of session validation for every api call
                /// Before doing any operation check for session expires or not
                /// 1 - session check flag should be true for this operation. if flag is true then check for session validation otherwise just skip the session validation step.
                /// 2 - if session does not expire then generate a new one and pass to front end.
                /// 3 - if expires then doesnot aliow to do any operation and log out.
                /// 4 - if wrong session passed then Check and pass invalid session.
                /// </summary>
                /// <returns>
                /// [Comretvalues] - Flag (Success/Fail) for Session
                /// </returns>


                string Session = helper.GenerateSession(glb.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, glb.UserID.ToString(), appDflts.TimeOut.ToString());
                //string SessionChk = helper.SessionCheckWithFlag(glb.SessionId, glb.UserID.ToString(), appDflts.TimeOut.ToString());


                if (SessionChk.Contains("-5"))
                {
                    /// <summary>
                    /// session expired
                    /// </summary>
                    glb.ErrorDesc = SessionChk;
                    LstGlb.Add(glb);
                }
                else if (SessionChk.Contains("-6"))
                {

                    /// <summary>
                    /// invalid session
                    /// </summary>
                    glb.ErrorDesc = SessionChk;
                    LstGlb.Add(glb);
                }
                /// <summary>
                ///  if sessioncheckflag is false -- dont check for session validation and pass the old session object back again
                /// </summary>
                else if (SessionChk == "false")
                {
                    LstGlb = confops.GetBarOptionsDtls();


                    if (LstGlb.Count > 0)
                    {

                        LstGlb.First().SessionId = glb.SessionId;
                        //LstUP.First().ErrorDesc = "0";
                    }


                }
                else
                {

                    LstGlb = confops.GetBarOptionsDtls();


                    if (LstGlb.Count > 0)
                    {

                        string[] arrval = SessionChk.Split('|');
                        LstGlb.First().SessionId = arrval[1];
                        //LstUP.First().ErrorDesc = "0";
                    }
                    else
                    {
                        /// <summary>
                        ///  Pass the new generated session object
                        /// </summary>
                        string[] arrval = SessionChk.Split('|');
                        LstGlb.First().SessionId = arrval[1];


                    }

                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- Gt_AllBarOptionsDtls()", this.GetType().Name);
                LstGlb = new List<BarOptions> { new BarOptions { ErrorDesc = helper_repository.strinternalerror + "- Gt_AllBarOptionsDtls()" } };
            }
            return LstGlb;
        }

        /// <summary>
        /// ADH -- 18/04/2022 -- Save Happy Hour Options info and 
        /// ADH -- 05/05/2022 -- Save Filter Selections For Pricing
        /// </summary>
        /// <param name="hppyhroptnWrp">HappyHourOptionsWrapper</param>
        /// <returns>
        /// Comretvalues - Flag (Success/Fail)
        /// </returns>
        [Route("Config/SaveHappyHourOptions")]
        [HttpPost]
        public Comretvalues Save_HappyHourOptions([FromBody] HappyHourOptionsWrapper hppyhroptnWrp)
        {
            ConfigurationOps confops = new(appDflts);
            Comretvalues cmrt = new();

            try
            {
                /// <summary>
                /// ADH -- 09/03/2022 -- addition of session validation for every api call
                /// Before doing any operation check for session expires or not
                /// 1 - session check flag should be true for this operation. if flag is true then check for session validation otherwise just skip the session validation step.
                /// 2 - if session does not expire then generate a new one and pass to front end.
                /// 3 - if expires then doesnot aliow to do any operation and log out.
                /// 4 - if wrong session passed then Check and pass invalid session.
                /// </summary>
                /// <returns>
                /// [Comretvalues] - Flag (Success/Fail) for Session
                /// </returns>


                string Session = helper.GenerateSession(hppyhroptnWrp.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, hppyhroptnWrp.UserID.ToString(), appDflts.TimeOut.ToString());
                //string SessionChk = helper.SessionCheckWithFlag(LstGlb.First().SessionId, LstGlb.First().UserID.ToString(), appDflts.TimeOut.ToString());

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
                    cmrt = confops.HappyHourOptions_Save(hppyhroptnWrp);
                    cmrt.SessionId = hppyhroptnWrp.SessionId;
                }
                else
                {
                    cmrt = confops.HappyHourOptions_Save(hppyhroptnWrp);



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
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - Save_HappyHourOptions()", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- Save_HappyHourOptions()" };
            }
            return cmrt;
        }


        /// <summary>
        /// ADH - 18/04/2022 - Get All Happy Hour Options Info as List Object as well as Filter Selection for Pricing
        /// <param name="hppyhroptnWrp">HappyHourOptions</param>
        /// </summary>
        /// <returns>
        ///  HappyHourOptionsWrapper - Get All Happy Hour Options Info as List Object as well as Filter Selection for Pricing
        /// </returns>
        [Route("Config/GtAllHappyHourOptions")]
        [HttpPost]
        public HappyHourOptionsWrapper Gt_AllHappyHourOptionsDtls([FromBody] HappyHourOptionsWrapper hppyhroptnWrp)
        {
            ConfigurationOps confops = new(appDflts);

            try
            {
                /// <summary>
                /// ADH -- 09/03/2022 -- addition of session validation for every api call
                /// Before doing any operation check for session expires or not
                /// 1 - session check flag should be true for this operation. if flag is true then check for session validation otherwise just skip the session validation step.
                /// 2 - if session does not expire then generate a new one and pass to front end.
                /// 3 - if expires then doesnot aliow to do any operation and log out.
                /// 4 - if wrong session passed then Check and pass invalid session.
                /// </summary>
                /// <returns>
                /// [Comretvalues] - Flag (Success/Fail) for Session
                /// </returns>


                string Session = helper.GenerateSession(hppyhroptnWrp.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, hppyhroptnWrp.UserID.ToString(), appDflts.TimeOut.ToString());
                //string SessionChk = helper.SessionCheckWithFlag(glb.SessionId, glb.UserID.ToString(), appDflts.TimeOut.ToString());


                if (SessionChk.Contains("-5"))
                {
                    /// <summary>
                    /// session expired
                    /// </summary>
                    hppyhroptnWrp.ErrorDesc = SessionChk;

                }
                else if (SessionChk.Contains("-6"))
                {

                    /// <summary>
                    /// invalid session
                    /// </summary>
                    hppyhroptnWrp.ErrorDesc = SessionChk;

                }
                /// <summary>
                ///  if sessioncheckflag is false -- dont check for session validation and pass the old session object back again
                /// </summary>
                else if (SessionChk == "false")
                {
                    hppyhroptnWrp = confops.GetHappyHourOptionsDtls();
                    hppyhroptnWrp.SessionId = hppyhroptnWrp.SessionId;

                }
                else
                {

                    hppyhroptnWrp = confops.GetHappyHourOptionsDtls();



                    /// <summary>
                    ///  Pass the new generated session object
                    /// </summary>
                    string[] arrval = SessionChk.Split('|');
                    hppyhroptnWrp.SessionId = arrval[1];


                }



            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- Gt_AllHappyHourOptionsDtls()", this.GetType().Name);
                hppyhroptnWrp.ErrorDesc = helper_repository.strinternalerror + "- Gt_AllHappyHourOptionsDtls()";
            }
            return hppyhroptnWrp;
        }

        /// <summary>
        /// ADH -- 24/03/2022 -- Save Email Options info
        /// </summary>
        /// <param name="eml">EmailOptions</param>
        /// <returns>
        /// [Comretvalues] - Flag (Success/Fail)
        /// </returns>
        [Route("Config/SaveEmailOptions")]
        [HttpPost]
        public Comretvalues Sv_EmailOptions([FromBody] EmailOptions eml)
        {
            ConfigurationOps confops = new(appDflts);
            Comretvalues cmrt = new();
            try
            {
                /// <summary>
                /// ADD -- 09/03/2022 -- addition of session validation for every api call
                /// Before doing any operation check for session expires or not
                /// 1 - session check flag should be true for this operation. if flag is true then check for session validation otherwise just skip the session validation step.
                /// 2 - if session does not expire then generate a new one and pass to front end.
                /// 3 - if expires then doesnot aliow to do any operation and log out.
                /// 4 - if wrong session passed then Check and pass invalid session.
                /// </summary>
                /// <returns>
                /// [Comretvalues] - Flag (Success/Fail) for Session
                /// </returns>


                string Session = helper.GenerateSession(eml.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, eml.UserID.ToString(), appDflts.TimeOut.ToString());
                //string SessionChk = helper.SessionCheckWithFlag(pobj.SessionId, pobj.UserID.ToString(), appDflts.TimeOut.ToString());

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
                    cmrt = confops.EmailOptions_Save(eml);
                    cmrt.SessionId = eml.SessionId;
                }
                else
                {
                    cmrt = cmrt = confops.EmailOptions_Save(eml);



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
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - Sv_EmailOptions()", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + " - Sv_EmailOptions()" };
            }
            return cmrt;
        }

        /// <summary>
        /// ADH -- 24/04/2022 -- Get single or empty Email Options Deatls info
        /// </summary>
        /// <returns>
        /// [EmailOptions]-- All Email Options Details
        /// </returns>
        [Route("Config/GtEmailOptionsDetails")]
        [HttpPost]
        public EmailOptions Gt_EmailOptionsDtls([FromBody] EmailOptions eml)
        {
            ConfigurationOps confops = new(appDflts);
            try
            {
                /// <summary>
                /// ADH -- 09/03/2022 -- addition of session validation for every api call
                /// Before doing any operation check for session expires or not
                /// 1 - session check flag should be true for this operation. if flag is true then check for session validation otherwise just skip the session validation step.
                /// 2 - if session does not expire then generate a new one and pass to front end.
                /// 3 - if expires then doesnot aliow to do any operation and log out.
                /// 4 - if wrong session passed then Check and pass invalid session.
                /// </summary>
                /// <returns>
                /// [Comretvalues] - Flag (Success/Fail) for Session
                /// </returns>


                string Session = helper.GenerateSession(eml.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, eml.UserID.ToString(), appDflts.TimeOut.ToString());
                //string SessionChk = helper.SessionCheckWithFlag(eml.SessionId, eml.UserID.ToString(), appDflts.TimeOut.ToString());

                if (SessionChk.Contains("-5"))
                {
                    /// <summary>
                    /// session expired
                    /// </summary>
                    eml.ErrorDesc = SessionChk;
                }
                else if (SessionChk.Contains("-6"))
                {
                    /// <summary>
                    /// invalid session
                    /// </summary>

                    eml.ErrorDesc = SessionChk;
                }

                /// <summary>
                ///  if sessioncheckflag is false -- dont check for session validation and pass the old session object back again
                /// </summary>

                else if (SessionChk == "false")
                {
                    eml = confops.Get_EmailOptionsDtls();
                    eml.SessionId = eml.SessionId;
                }
                else
                {
                    eml = confops.Get_EmailOptionsDtls();



                    /// <summary>
                    ///  Pass the new generated session object
                    /// </summary>
                    string[] arrval = SessionChk.Split('|');
                    eml.SessionId = arrval[1];
                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - Gt_EmailOptionsDtls()", this.GetType().Name);
                eml.ErrorDesc = helper_repository.strinternalerror + " - Gt_EmailOptionsDtls()";
            }
            return eml;
        }

        /// <summary>
        /// ADH - 26/07/2022 - Get All Alarm Option Names As Lookup
        /// <param name="almlk">AlarmOptionsLKUPS</param>
        /// </summary>
        /// <returns>
        /// [List<AlarmOptionsLKUPS>] - Get A list of all Alarm Option Names with ErrorDesc in list
        /// </returns>
        [Route("Config/GtAllAlarmOptionsLkupName")]
        [HttpPost]
        public List<AlarmOptionsLKUPS> Gt_AlarmOptionsLKUPSDtls([FromBody] AlarmOptionsLKUPS almlk)
        {
            ConfigurationOps confops = new(appDflts);
            List<AlarmOptionsLKUPS> Lstalm = new();
            try
            {
                /// <summary>
                /// ADH -- 09/03/2022 -- addition of session validation for every api call
                /// Before doing any operation check for session expires or not
                /// 1 - session check flag should be true for this operation. if flag is true then check for session validation otherwise just skip the session validation step.
                /// 2 - if session does not expire then generate a new one and pass to front end.
                /// 3 - if expires then doesnot aliow to do any operation and log out.
                /// 4 - if wrong session passed then Check and pass invalid session.
                /// </summary>
                /// <returns>
                /// [Comretvalues] - Flag (Success/Fail) for Session
                /// </returns>


                string Session = helper.GenerateSession(almlk.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, almlk.UserID.ToString(), appDflts.TimeOut.ToString());
                //string SessionChk = helper.SessionCheckWithFlag(glb.SessionId, glb.UserID.ToString(), appDflts.TimeOut.ToString());


                if (SessionChk.Contains("-5"))
                {
                    /// <summary>
                    /// session expired
                    /// </summary>
                    almlk.ErrorDesc = SessionChk;
                    Lstalm.Add(almlk);
                }
                else if (SessionChk.Contains("-6"))
                {

                    /// <summary>
                    /// invalid session
                    /// </summary>
                    almlk.ErrorDesc = SessionChk;
                    Lstalm.Add(almlk);
                }
                /// <summary>
                ///  if sessioncheckflag is false -- dont check for session validation and pass the old session object back again
                /// </summary>
                else if (SessionChk == "false")
                {
                    Lstalm = confops.Get_AlarmOptionsLKUPSDtls();


                    if (Lstalm.Count > 0)
                    {

                        Lstalm.First().SessionId = almlk.SessionId;

                    }


                }
                else
                {

                    Lstalm = confops.Get_AlarmOptionsLKUPSDtls();


                    if (Lstalm.Count > 0)
                    {

                        string[] arrval = SessionChk.Split('|');
                        Lstalm.First().SessionId = arrval[1];
                        //LstUP.First().ErrorDesc = "0";
                    }
                    else
                    {
                        /// <summary>
                        ///  Pass the new generated session object
                        /// </summary>
                        string[] arrval = SessionChk.Split('|');
                        Lstalm.First().SessionId = arrval[1];


                    }

                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- Gt_AlarmOptionsLKUPSDtls()", this.GetType().Name);
                Lstalm = new List<AlarmOptionsLKUPS> { new AlarmOptionsLKUPS { ErrorDesc = helper_repository.strinternalerror + "- Gt_AlarmOptionsLKUPSDtls()" } };
            }
            return Lstalm;
        }

        /// <summary>
        /// ADH -- 06/05/2022 -- Save Pms Device info
        /// </summary>
        /// <param name="adr">Addresses</param>
        /// <returns>
        /// [Comretvalues] - Flag (Success/Fail)
        /// </returns>
        [Route("Config/SavePmsDevice")]
        [HttpPost]
        public Comretvalues Save_PmsDevice([FromBody] ConfigDevices adr)
        {
            ConfigurationOps confops = new(appDflts);
            Comretvalues cmrt = new();

            try
            {
                /// <summary>
                /// ADH -- 09/03/2022 -- addition of session validation for every api call
                /// Before doing any operation check for session expires or not
                /// 1 - session check flag should be true for this operation. if flag is true then check for session validation otherwise just skip the session validation step.
                /// 2 - if session does not expire then generate a new one and pass to front end.
                /// 3 - if expires then doesnot aliow to do any operation and log out.
                /// 4 - if wrong session passed then Check and pass invalid session.
                /// </summary>
                /// <returns>
                /// [Comretvalues] - Flag (Success/Fail) for Session
                /// </returns>


                string Session = helper.GenerateSession(adr.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, adr.UserID.ToString(), appDflts.TimeOut.ToString());
                //string SessionChk = helper.SessionCheckWithFlag(adr.SessionId, adr.UserID.ToString(), appDflts.TimeOut.ToString());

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
                    cmrt = confops.PmsDevice_Save(adr);
                    cmrt.SessionId = adr.SessionId;
                }
                else
                {
                    cmrt = confops.PmsDevice_Save(adr);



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
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - Save_PmsDevice()", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- Save_PmsDevice()" };
            }
            return cmrt;
        }

        /// <summary>
        /// ADH -- 06/05/2022 -- Get Pms Device Details info 
        /// <param name="adr">ConfigDevices</param>
        /// </summary>
        /// <returns>
        /// ConfigDevices -- 0 - Success -1 for Fail
        /// </returns>
        [Route("Config/GtPmsDeviceDtls")]
        [HttpPost]
        public ConfigDevices Gt_PmsDeviceDtls([FromBody] ConfigDevices adr)
        {
            ConfigurationOps confops = new(appDflts);
            try
            {
                /// <summary>
                /// ADH -- 09/03/2022 -- addition of session validation for every api call
                /// Before doing any operation check for session expires or not
                /// 1 - session check flag should be true for this operation. if flag is true then check for session validation otherwise just skip the session validation step.
                /// 2 - if session does not expire then generate a new one and pass to front end.
                /// 3 - if expires then doesnot aliow to do any operation and log out.
                /// 4 - if wrong session passed then Check and pass invalid session.
                /// </summary>
                /// <returns>
                /// [Comretvalues] - Flag (Success/Fail) for Session
                /// </returns>


                string Session = helper.GenerateSession(adr.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, adr.UserID.ToString(), appDflts.TimeOut.ToString());
                //string SessionChk = helper.SessionCheckWithFlag(adr.SessionId, adr.UserID.ToString(), appDflts.TimeOut.ToString());

                if (SessionChk.Contains("-5"))
                {
                    /// <summary>
                    /// session expired
                    /// </summary>
                    adr.ErrorDesc = SessionChk;
                }
                else if (SessionChk.Contains("-6"))
                {
                    /// <summary>
                    /// invalid session
                    /// </summary>

                    adr.ErrorDesc = SessionChk;
                }

                /// <summary>
                ///  if sessioncheckflag is false -- dont check for session validation and pass the old session object back again
                /// </summary>

                else if (SessionChk == "false")
                {
                    adr = confops.Get_PmsDeviceDtls();
                    adr.SessionId = adr.SessionId;

                }
                else
                {
                    adr = confops.Get_PmsDeviceDtls();



                    /// <summary>
                    ///  Pass the new generated session object
                    /// </summary>
                    string[] arrval = SessionChk.Split('|');
                    adr.SessionId = arrval[1];
                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - Gt_PmsDeviceDtls()", this.GetType().Name);
                adr.ErrorDesc = helper_repository.strinternalerror + " - Gt_PmsDeviceDtls()";
            }
            return adr;
        }

        /// <summary>
        /// ADH -- 06/05/2022 -- Com2 Device info
        /// </summary>
        /// <param name="adr">ConfigDevices</param>
        /// <returns>
        /// [Comretvalues] - Flag (Success/Fail)
        /// </returns>
        [Route("Config/SaveCom2Device")]
        [HttpPost]
        public Comretvalues Save_Com2Device([FromBody] ConfigDevices adr)
        {
            ConfigurationOps confops = new(appDflts);
            Comretvalues cmrt = new();

            try
            {
                /// <summary>
                /// ADH -- 09/03/2022 -- addition of session validation for every api call
                /// Before doing any operation check for session expires or not
                /// 1 - session check flag should be true for this operation. if flag is true then check for session validation otherwise just skip the session validation step.
                /// 2 - if session does not expire then generate a new one and pass to front end.
                /// 3 - if expires then doesnot aliow to do any operation and log out.
                /// 4 - if wrong session passed then Check and pass invalid session.
                /// </summary>
                /// <returns>
                /// [Comretvalues] - Flag (Success/Fail) for Session
                /// </returns>


                string Session = helper.GenerateSession(adr.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, adr.UserID.ToString(), appDflts.TimeOut.ToString());
                //string SessionChk = helper.SessionCheckWithFlag(adr.SessionId, adr.UserID.ToString(), appDflts.TimeOut.ToString());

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
                    cmrt = confops.Com2Device_Save(adr);
                    cmrt.SessionId = adr.SessionId;
                }
                else
                {
                    cmrt = confops.Com2Device_Save(adr);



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
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - Save_Com2Device()", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- Save_Com2Device()" };
            }
            return cmrt;
        }

        /// <summary>
        /// ADH -- 06/05/2022 -- Get Com2 Device Details info 
        /// <param name="adr">ConfigDevices</param>
        /// </summary>
        /// <returns>
        /// ConfigDevices -- 0 - Success -1 for Fail
        /// </returns>
        [Route("Config/GtCom2DeviceDtls")]
        [HttpPost]
        public ConfigDevices Gt_Com2DeviceDtls([FromBody] ConfigDevices adr)
        {
            ConfigurationOps confops = new(appDflts);
            try
            {
                /// <summary>
                /// ADH -- 09/03/2022 -- addition of session validation for every api call
                /// Before doing any operation check for session expires or not
                /// 1 - session check flag should be true for this operation. if flag is true then check for session validation otherwise just skip the session validation step.
                /// 2 - if session does not expire then generate a new one and pass to front end.
                /// 3 - if expires then doesnot aliow to do any operation and log out.
                /// 4 - if wrong session passed then Check and pass invalid session.
                /// </summary>
                /// <returns>
                /// [Comretvalues] - Flag (Success/Fail) for Session
                /// </returns>


                string Session = helper.GenerateSession(adr.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, adr.UserID.ToString(), appDflts.TimeOut.ToString());
                //string SessionChk = helper.SessionCheckWithFlag(adr.SessionId, adr.UserID.ToString(), appDflts.TimeOut.ToString());

                if (SessionChk.Contains("-5"))
                {
                    /// <summary>
                    /// session expired
                    /// </summary>
                    adr.ErrorDesc = SessionChk;
                }
                else if (SessionChk.Contains("-6"))
                {
                    /// <summary>
                    /// invalid session
                    /// </summary>

                    adr.ErrorDesc = SessionChk;
                }

                /// <summary>
                ///  if sessioncheckflag is false -- dont check for session validation and pass the old session object back again
                /// </summary>

                else if (SessionChk == "false")
                {
                    adr = confops.Get_Com2DeviceDtls();
                    adr.SessionId = adr.SessionId;
                }
                else
                {
                    adr = confops.Get_Com2DeviceDtls();



                    /// <summary>
                    ///  Pass the new generated session object
                    /// </summary>
                    string[] arrval = SessionChk.Split('|');
                    adr.SessionId = arrval[1];
                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - Gt_Com2DeviceDtls()", this.GetType().Name);
                adr.ErrorDesc = helper_repository.strinternalerror + " - Gt_Com2DeviceDtls()";
            }
            return adr;
        }

        /// <summary>
        /// ADH -- 06/05/2022 -- Save Com1 Device info
        /// </summary>
        /// <param name="adr">ConfigDevices</param>
        /// <returns>
        /// [Comretvalues] - Flag (Success/Fail)
        /// </returns>
        [Route("Config/SaveCom1Device")]
        [HttpPost]
        public Comretvalues Save_Com1Device([FromBody] ConfigDevices adr)
        {
            ConfigurationOps confops = new(appDflts);
            Comretvalues cmrt = new();

            try
            {
                /// <summary>
                /// ADH -- 09/03/2022 -- addition of session validation for every api call
                /// Before doing any operation check for session expires or not
                /// 1 - session check flag should be true for this operation. if flag is true then check for session validation otherwise just skip the session validation step.
                /// 2 - if session does not expire then generate a new one and pass to front end.
                /// 3 - if expires then doesnot aliow to do any operation and log out.
                /// 4 - if wrong session passed then Check and pass invalid session.
                /// </summary>
                /// <returns>
                /// [Comretvalues] - Flag (Success/Fail) for Session
                /// </returns>


                string Session = helper.GenerateSession(adr.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, adr.UserID.ToString(), appDflts.TimeOut.ToString());
                //string SessionChk = helper.SessionCheckWithFlag(adr.SessionId, adr.UserID.ToString(), appDflts.TimeOut.ToString());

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
                    cmrt = confops.Com1Device_Save(adr);
                    cmrt.SessionId = adr.SessionId;
                }
                else
                {
                    cmrt = confops.Com1Device_Save(adr);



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
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - Save_Com1Device()", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- Save_Com1Device()" };
            }
            return cmrt;
        }

        /// <summary>
        /// ADH -- 06/05/2022 -- Get Com1 Device Details info 
        /// <param name="adr">ConfigDevices</param>
        /// </summary>
        /// <returns>
        /// ConfigDevices -- 0 - Success -1 for Fail
        /// </returns>
        [Route("Config/GtCom1DeviceDtls")]
        [HttpPost]
        public ConfigDevices Gt_Com1DeviceDtls([FromBody] ConfigDevices adr)
        {
            ConfigurationOps confops = new(appDflts);
            try
            {
                /// <summary>
                /// ADH -- 09/03/2022 -- addition of session validation for every api call
                /// Before doing any operation check for session expires or not
                /// 1 - session check flag should be true for this operation. if flag is true then check for session validation otherwise just skip the session validation step.
                /// 2 - if session does not expire then generate a new one and pass to front end.
                /// 3 - if expires then doesnot aliow to do any operation and log out.
                /// 4 - if wrong session passed then Check and pass invalid session.
                /// </summary>
                /// <returns>
                /// [Comretvalues] - Flag (Success/Fail) for Session
                /// </returns>


                string Session = helper.GenerateSession(adr.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, adr.UserID.ToString(), appDflts.TimeOut.ToString());
                //string SessionChk = helper.SessionCheckWithFlag(adr.SessionId, adr.UserID.ToString(), appDflts.TimeOut.ToString());

                if (SessionChk.Contains("-5"))
                {
                    /// <summary>
                    /// session expired
                    /// </summary>
                    adr.ErrorDesc = SessionChk;
                }
                else if (SessionChk.Contains("-6"))
                {
                    /// <summary>
                    /// invalid session
                    /// </summary>

                    adr.ErrorDesc = SessionChk;
                }

                /// <summary>
                ///  if sessioncheckflag is false -- dont check for session validation and pass the old session object back again
                /// </summary>

                else if (SessionChk == "false")
                {
                    adr = confops.Get_Com1DeviceDtls();
                    adr.SessionId = adr.SessionId;
                }
                else
                {
                    adr = confops.Get_Com1DeviceDtls();



                    /// <summary>
                    ///  Pass the new generated session object
                    /// </summary>
                    string[] arrval = SessionChk.Split('|');
                    adr.SessionId = arrval[1];
                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - Gt_Com1DeviceDtls()", this.GetType().Name);
                adr.ErrorDesc = helper_repository.strinternalerror + " - Gt_Com1DeviceDtls()";
            }
            return adr;
        }

        /// <summary>
        /// ADH -- 23/11/2023 -- Update Pms Device Info
        /// </summary>
        /// <param name="adr">ConfigDevices</param>
        /// <returns>
        /// [Comretvalues] - Flag (Success/Fail)
        /// </returns>
        [Route("Config/UpdtePmsDevice")]
        [HttpPost]
        public Comretvalues Updt_PmsDevice([FromBody] ConfigDevices adr)
        {
            ConfigurationOps confops = new(appDflts);
            Comretvalues cmrt = new();

            try
            {
                /// <summary>
                /// ADH -- 09/03/2022 -- addition of session validation for every api call
                /// Before doing any operation check for session expires or not
                /// 1 - session check flag should be true for this operation. if flag is true then check for session validation otherwise just skip the session validation step.
                /// 2 - if session does not expire then generate a new one and pass to front end.
                /// 3 - if expires then doesnot aliow to do any operation and log out.
                /// 4 - if wrong session passed then Check and pass invalid session.
                /// </summary>
                /// <returns>
                /// [Comretvalues] - Flag (Success/Fail) for Session
                /// </returns>


                string Session = helper.GenerateSession(adr.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, adr.UserID.ToString(), appDflts.TimeOut.ToString());
                //string SessionChk = helper.SessionCheckWithFlag(adr.SessionId, adr.UserID.ToString(), appDflts.TimeOut.ToString());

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
                    cmrt = confops.Update_PmsDevice(adr);
                    cmrt.SessionId = adr.SessionId;
                }
                else
                {
                    cmrt = confops.Update_PmsDevice(adr);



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
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - Updt_PmsDevice()", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- Updt_PmsDevice()" };
            }
            return cmrt;
        }

        /// <summary>
        /// RD - 5/17/2024 - Insert license from text file
        
        /// </summary>
        /// <param >xml file</param>
        /// <returns>
        /// [Comretvalue] - Returns 0 in error desc for updation, -1 for import errors or xml errors or db errors
        /// </returns>

        [Route("Config/LicenseImp")]
        [HttpPost]
        public Comretvalues SvLicenseFile()
        {
            Comretvalues cmrt = new();
            ConfigurationOps confops = new(appDflts);
            Addresses adr = new();
            try
            {
                if (Request.Form.Files.Count > 0)
                {

                    var file = Request.Form.Files[0];

                    if (file.ContentType.Split("/")[0] == "text" || file.ContentType.Split("/")[1] == "plain")
                    {
                        using (MemoryStream str = new MemoryStream())
                        {
                            string fileName = file.FileName.Split(".")[0];

                            var result = new StringBuilder();
                            using (var reader = new StreamReader(file.OpenReadStream()))
                            {
                                while (reader.Peek() >= 0)
                                    result.AppendLine(reader.ReadLine());
                            }
                            if (result.ToString() != "")
                            {
                                adr.ADR_Key = result.ToString();
                                cmrt=confops.License_Update(adr);
                            }
                            else
                            {
                                cmrt.Comm_ErrorDesc = "-1 | Empty File";
                            }

                        }
                    }
                    else
                    {
                        cmrt = new Comretvalues { Comm_ErrorDesc = "-1 | Not a text file" };

                    }
                }
                else
                {
                    cmrt = new Comretvalues { Comm_ErrorDesc = "-1 | 0 files are present" };

                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + " - SvLicenseFile()", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- SvLicenseFile()" };

            }
            return cmrt;
        }

        /// <summary>
        /// SMR - 05/17/2024 - get license details from Address table
        /// </summary>
        /// <returns></returns>
        [Route("Config/GtLicenseDtls")]
        [HttpPost]
        public License GtLicenseDtls([FromBody] License adr)
        {
            ConfigurationOps confops = new(appDflts);
            License cmrt = new();

            try
            {
                /// <summary>
                /// ADH -- 09/03/2022 -- addition of session validation for every api call
                /// Before doing any operation check for session expires or not
                /// 1 - session check flag should be true for this operation. if flag is true then check for session validation otherwise just skip the session validation step.
                /// 2 - if session does not expire then generate a new one and pass to front end.
                /// 3 - if expires then doesnot aliow to do any operation and log out.
                /// 4 - if wrong session passed then Check and pass invalid session.
                /// </summary>
                /// <returns>
                /// [Comretvalues] - Flag (Success/Fail) for Session
                /// </returns>


                string Session = helper.GenerateSession(adr.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, adr.UserID.ToString(), appDflts.TimeOut.ToString());
                //string SessionChk = helper.SessionCheckWithFlag(adr.SessionId, adr.UserID.ToString(), appDflts.TimeOut.ToString());

                if (SessionChk.Contains("-5"))
                {
                    /// <summary>
                    /// session expired
                    /// </summary>
                    cmrt.ErrorDesc = SessionChk;
                }
                else if (SessionChk.Contains("-6"))
                {
                    /// <summary>
                    /// invalid session
                    /// </summary>

                    cmrt.ErrorDesc = SessionChk;
                }

                /// <summary>
                ///  if sessioncheckflag is false -- dont check for session validation and pass the old session object back again
                /// </summary>

                else if (SessionChk == "false")
                {
                    cmrt = confops.Get_LicenseDetails();
                    cmrt.SessionId = adr.SessionId;
                }
                else
                {
                    cmrt = confops.Get_LicenseDetails();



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
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - GtLicenseDtls()", this.GetType().Name);
                cmrt = new License { ErrorDesc = helper_repository.strinternalerror + "- GtLicenseDtls()" };
            }
            return cmrt;
        }

        /// <summary>
        /// KRTK - 09/17/2024 - Gets backup options
        /// </summary>
        /// <returns>BackupOptions</returns>
        [Route("Config/GtBackupOptions")]
        [HttpPost]
        public BackupOptions GtBackupOptions([FromBody] BackupOptions bo)
        {
            ConfigurationOps confops = new(appDflts);
            BackupOptions bo1 = new();

            try
            {
                /// <summary>
                /// ADH -- 09/03/2022 -- addition of session validation for every api call
                /// Before doing any operation check for session expires or not
                /// 1 - session check flag should be true for this operation. if flag is true then check for session validation otherwise just skip the session validation step.
                /// 2 - if session does not expire then generate a new one and pass to front end.
                /// 3 - if expires then doesnot aliow to do any operation and log out.
                /// 4 - if wrong session passed then Check and pass invalid session.
                /// </summary>
                /// <returns>
                /// [Comretvalues] - Flag (Success/Fail) for Session
                /// </returns>


                string Session = helper.GenerateSession(bo.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, bo.UserID.ToString(), appDflts.TimeOut.ToString());
                //string SessionChk = helper.SessionCheckWithFlag(adr.SessionId, adr.UserID.ToString(), appDflts.TimeOut.ToString());

                if (SessionChk.Contains("-5"))
                {
                    /// <summary>
                    /// session expired
                    /// </summary>
                    bo1.ErrorDesc = SessionChk;
                }
                else if (SessionChk.Contains("-6"))
                {
                    /// <summary>
                    /// invalid session
                    /// </summary>

                    bo1.ErrorDesc = SessionChk;
                }

                /// <summary>
                ///  if sessioncheckflag is false -- dont check for session validation and pass the old session object back again
                /// </summary>

                else if (SessionChk == "false")
                {
                    bo1 = confops.Get_BackupOptns();
                    bo1.SessionId = bo.SessionId;
                }
                else
                {
                    bo1 = confops.Get_BackupOptns();



                    /// <summary>
                    ///  Pass the new generated session object
                    /// </summary>
                    string[] arrval = SessionChk.Split('|');
                    bo1.SessionId = arrval[1];
                }


            }

            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - GtBackupOptions()", this.GetType().Name);
                bo1 = new() { ErrorDesc = helper_repository.strinternalerror + "- GtBackupOptions()" };
            }
            return bo1;
        }

        /// <summary>
        /// KRTK - 09/17/2024 - Saves backup options
        /// </summary>
        /// <returns>Comrevalues</returns>
        [Route("Config/SvBackupOptions")]
        [HttpPost]
        public Comretvalues SvBackupOptions([FromBody] BackupOptions bo)
        {
            ConfigurationOps confops = new(appDflts);
            Comretvalues cmrt = new Comretvalues();

            try
            {
                /// <summary>
                /// ADH -- 09/03/2022 -- addition of session validation for every api call
                /// Before doing any operation check for session expires or not
                /// 1 - session check flag should be true for this operation. if flag is true then check for session validation otherwise just skip the session validation step.
                /// 2 - if session does not expire then generate a new one and pass to front end.
                /// 3 - if expires then doesnot aliow to do any operation and log out.
                /// 4 - if wrong session passed then Check and pass invalid session.
                /// </summary>
                /// <returns>
                /// [Comretvalues] - Flag (Success/Fail) for Session
                /// </returns>

                string Session = helper.GenerateSession(bo.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, bo.UserID.ToString(), appDflts.TimeOut.ToString());
                //string SessionChk = helper.SessionCheckWithFlag(adr.SessionId, adr.UserID.ToString(), appDflts.TimeOut.ToString());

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
                    cmrt = confops.BackupOptions_Save(bo);
                    cmrt.SessionId = bo.SessionId;
                }
                else
                {
                    cmrt = confops.BackupOptions_Save(bo);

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
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - SvBackupOptions()", this.GetType().Name);
                cmrt = new() { Comm_ErrorDesc = helper_repository.strinternalerror + "- SvBackupOptions()" };
            }
            return cmrt;
        }

        /// <summary>
        /// KRTK - 01/27/2025 - Saves Wi-Fi configuration to bar options
        /// </summary>
        /// <param name="br">BarOptions</param>
        /// <returns>
        /// [Comretvalues] - Flag (Success/Fail)
        /// </returns>
        [Route("Config/BrOptnsWiFiCfgSave")]
        [HttpPost]
        public Comretvalues BrOptnsWiFiCfgSave([FromBody] BarOptions br)
        {
            ConfigurationOps confops = new(appDflts);
            Comretvalues cmrt = new();
            BarCommandOps cmdOps = new(appDflts);

            try
            {
                /// <summary>
                /// ADH -- 09/03/2022 -- addition of session validation for every api call
                /// Before doing any operation check for session expires or not
                /// 1 - session check flag should be true for this operation. if flag is true then check for session validation otherwise just skip the session validation step.
                /// 2 - if session does not expire then generate a new one and pass to front end.
                /// 3 - if expires then doesnot aliow to do any operation and log out.
                /// 4 - if wrong session passed then Check and pass invalid session.
                /// </summary>
                /// <returns>
                /// [Comretvalues] - Flag (Success/Fail) for Session
                /// </returns>


                string Session = helper.GenerateSession(br.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, br.UserID.ToString(), appDflts.TimeOut.ToString());
                //string SessionChk = helper.SessionCheckWithFlag(adr.SessionId, adr.UserID.ToString(), appDflts.TimeOut.ToString());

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
                    cmrt = confops.BarOptionsWiFiCfg_Save(br);
                    cmrt.SessionId = br.SessionId;
                }
                else
                {
                    cmrt = confops.BarOptionsWiFiCfg_Save(br);



                    /// <summary>
                    ///  Pass the new generated session object
                    /// </summary>
                    string[] arrval = SessionChk.Split('|');
                    cmrt.SessionId = arrval[1];
                }

                //once save is done - call barcommandapi service to send Set Wi-Fi Configuration command to all bars
                if (!cmrt.Comm_ErrorDesc.StartsWith("-1"))
                {
                    Task.Factory.StartNew(() =>
                    {
                        cmdOps.ExtApicallForSetWiFiConfig(br);
                        Thread.Yield();
                    }, TaskCreationOptions.PreferFairness);
                }
            }

            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - BrOptnsWiFiCfgSave()", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- BrOptnsWiFiCfgSave()" };
            }
            return cmrt;
        }


        /// <summary>
        /// KRTK - 02/11/2025 - Saves and sends new Zigbee params to the bars
        /// </summary>
        /// <param name="zp">ZigbeeParams</param>
        /// <returns>
        /// [Comretvalues] - Flag (Success/Fail)
        /// </returns>
        [Route("Config/SetZigbeeParams")]
        [HttpPost]
        public Comretvalues SetZigbeeParams([FromBody] ZigbeeParams zp)
        {
            ConfigurationOps confops = new(appDflts);
            Comretvalues cmrt = new();
            BarCommandOps cmdOps = new(appDflts);

            try
            {
                /// <summary>
                /// ADH -- 09/03/2022 -- addition of session validation for every api call
                /// Before doing any operation check for session expires or not
                /// 1 - session check flag should be true for this operation. if flag is true then check for session validation otherwise just skip the session validation step.
                /// 2 - if session does not expire then generate a new one and pass to front end.
                /// 3 - if expires then doesnot aliow to do any operation and log out.
                /// 4 - if wrong session passed then Check and pass invalid session.
                /// </summary>
                /// <returns>
                /// [Comretvalues] - Flag (Success/Fail) for Session
                /// </returns>


                string Session = helper.GenerateSession(zp.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, zp.UserID.ToString(), appDflts.TimeOut.ToString());
                //string SessionChk = helper.SessionCheckWithFlag(adr.SessionId, adr.UserID.ToString(), appDflts.TimeOut.ToString());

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
                    cmrt = confops.ZigbeeParams_Save(zp);
                    cmrt.SessionId = zp.SessionId;
                }
                else
                {
                    cmrt = confops.ZigbeeParams_Save(zp);



                    /// <summary>
                    ///  Pass the new generated session object
                    /// </summary>
                    string[] arrval = SessionChk.Split('|');
                    cmrt.SessionId = arrval[1];
                }

                //once save is done - call barcommandapi service to send Set Params command to all bars
                if (!cmrt.Comm_ErrorDesc.StartsWith("-1"))
                {
                    Task.Factory.StartNew(() =>
                    {
                        cmdOps.ExtApicallForSetZigbeeParams(zp);
                        Thread.Yield();
                    }, TaskCreationOptions.PreferFairness);
                }
            }

            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - SetZigbeeParams()", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- SetZigbeeParams()" };
            }
            return cmrt;
        }

        /// <summary>
        /// KRTK - 02/18/2025 - Gets Zigbee params from db
        /// </summary>
        /// <param name=""></param>
        /// <returns>
        /// Zigbeeparams - Flag (Success/Fail)
        /// </returns>
        [Route("Config/GetZigbeeParams")]
        [HttpPost]
        public ZigbeeParams GetZigbeeParams()
        {
            ConfigurationOps confops = new(appDflts);
            ZigbeeParams zp = new();
            BarCommandOps cmdOps = new(appDflts);

            try
            {
                /// <summary>
                /// ADH -- 09/03/2022 -- addition of session validation for every api call
                /// Before doing any operation check for session expires or not
                /// 1 - session check flag should be true for this operation. if flag is true then check for session validation otherwise just skip the session validation step.
                /// 2 - if session does not expire then generate a new one and pass to front end.
                /// 3 - if expires then doesnot aliow to do any operation and log out.
                /// 4 - if wrong session passed then Check and pass invalid session.
                /// </summary>
                /// <returns>
                /// [Comretvalues] - Flag (Success/Fail) for Session
                /// </returns>


                string Session = helper.GenerateSession(zp.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, zp.UserID.ToString(), appDflts.TimeOut.ToString());
                //string SessionChk = helper.SessionCheckWithFlag(adr.SessionId, adr.UserID.ToString(), appDflts.TimeOut.ToString());

                if (SessionChk.Contains("-5"))
                {
                    /// <summary>
                    /// session expired
                    /// </summary>
                    zp.ErrorDesc = SessionChk;
                }
                else if (SessionChk.Contains("-6"))
                {
                    /// <summary>
                    /// invalid session
                    /// </summary>

                    zp.ErrorDesc = SessionChk;
                }

                /// <summary>
                ///  if sessioncheckflag is false -- dont check for session validation and pass the old session object back again
                /// </summary>

                else if (SessionChk == "false")
                {
                    zp = confops.GetZigbeeParams();
                    zp.SessionId = zp.SessionId;
                }
                else
                {
                    zp = confops.GetZigbeeParams();



                    /// <summary>
                    ///  Pass the new generated session object
                    /// </summary>
                    string[] arrval = SessionChk.Split('|');
                    zp.SessionId = arrval[1];
                }
            }

            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - GetZigbeeParams()", this.GetType().Name);
                zp = new (){ ErrorDesc = helper_repository.strinternalerror + "- GetZigbeeParams()" };
            }
            return zp;
        }

        /// <summary>
        /// KRTK - 03/11/2025 - Saves Server Link info to db
        /// </summary>
        /// <param name="sl">ServerLink</param>
        /// <returns>
        /// [Comretvalues] - Flag (Success/Fail)
        /// </returns>
        [Route("Config/ServerLinkSave")]
        [HttpPost]
        public Comretvalues ServerLinkSave([FromBody] ServerLink sl)
        {
            ConfigurationOps confops = new(appDflts);
            Comretvalues cmrt = new();
            BarCommandOps cmdOps = new(appDflts);

            try
            {
                /// <summary>
                /// ADH -- 09/03/2022 -- addition of session validation for every api call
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
                //string SessionChk = helper.SessionCheckWithFlag(adr.SessionId, adr.UserID.ToString(), appDflts.TimeOut.ToString());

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
                    cmrt = confops.ServerLink_Save(sl);
                    cmrt.SessionId = sl.SessionId;
                }
                else
                {
                    cmrt = confops.ServerLink_Save(sl);



                    /// <summary>
                    ///  Pass the new generated session object
                    /// </summary>
                    string[] arrval = SessionChk.Split('|');
                    cmrt.SessionId = arrval[1];
                }

                //once save is done - call barcommandapi service to send Set Wi-Fi Configuration command to all bars
                if (!cmrt.Comm_ErrorDesc.StartsWith("-1"))
                {
                    Task.Factory.StartNew(() =>
                    {
                        cmdOps.ExtApicallForSetServerLink(sl);
                        Thread.Yield();
                    }, TaskCreationOptions.PreferFairness);
                }
            }

            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - ServerLinkSave()", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- ServerLinkSave()" };
            }
            return cmrt;
        }

        /// <summary>
        /// KRTK - 03/18/2025 - Gets server link info from db
        /// </summary>
        /// <param name=""></param>
        /// <returns>
        /// ServerLink - Flag (Success/Fail)
        /// </returns>
        [Route("Config/GetServerLink")]
        [HttpPost]
        public ServerLink GetServerLink()
        {
            ConfigurationOps confops = new(appDflts);
            ServerLink sl = new();
            BarCommandOps cmdOps = new(appDflts);

            try
            {
                /// <summary>
                /// ADH -- 09/03/2022 -- addition of session validation for every api call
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
                //string SessionChk = helper.SessionCheckWithFlag(adr.SessionId, adr.UserID.ToString(), appDflts.TimeOut.ToString());

                if (SessionChk.Contains("-5"))
                {
                    /// <summary>
                    /// session expired
                    /// </summary>
                    sl.ErrorDesc = SessionChk;
                }
                else if (SessionChk.Contains("-6"))
                {
                    /// <summary>
                    /// invalid session
                    /// </summary>

                    sl.ErrorDesc = SessionChk;
                }

                /// <summary>
                ///  if sessioncheckflag is false -- dont check for session validation and pass the old session object back again
                /// </summary>

                else if (SessionChk == "false")
                {
                    sl = confops.GetServerLink();
                    sl.SessionId = sl.SessionId;
                }
                else
                {
                    sl = confops.GetServerLink();



                    /// <summary>
                    ///  Pass the new generated session object
                    /// </summary>
                    string[] arrval = SessionChk.Split('|');
                    sl.SessionId = arrval[1];
                }
            }

            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - GetServerLink()", this.GetType().Name);
                sl = new() { ErrorDesc = helper_repository.strinternalerror + "- GetServerLink()" };
            }
            return sl;
        }
    }
}
