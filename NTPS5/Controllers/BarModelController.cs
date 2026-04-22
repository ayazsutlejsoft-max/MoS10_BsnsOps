using BarModelBsnsOps;
using NTPS5.BsnsOps.BarEventsOps;
using S5NTP.BarCommandBsnsOps;
using System.Text;
using System.Xml;
using BarModelLogicalPlugin = NTPS5.BsnsOps.Model.Events.BarModelLogicalPlugin;

namespace NTPS5.Controllers
{

    public class BarModelController  : Controller
    {
        private ApplicationDefaults appDflts;
        helper_repository helper = new();
        /// <summary>
        /// Pick Config setting from appsettings.json
        /// </summary>
        /// <param name="ApplicationDefaults"></param>
        public BarModelController(IOptions<ApplicationDefaults> ApplicationDefaults)
        {
            appDflts = new ApplicationDefaults();
            appDflts = ApplicationDefaults.Value;
        }
        /// <summary>
        /// RD -- 02/28/2022  -- Bar Model Save
        /// </summary>
        /// <param name="BarmdlObj">BarModel</param>
        /// <returns>
        /// Comretvalues object
        /// </returns>
        [Route("BarModel/BarMdlSave")]
        [HttpPost]
        public Comretvalues BarModelSave([FromBody] BarModel BarmdlObj)
        {
            BarModelOps bmdops = new(appDflts);
            Comretvalues cmrt = new Comretvalues();
            BarOps barOps = new(appDflts);
            try
            {
                /// <summary>
                /// ADR -- 09/03/2022 -- addition of session validation for every api call
                /// Before doing any operation check for session expires or not
                /// 1 - session check flag should be true for this operation. if flag is true then check for session validation otherwise just skip the session validation step.
                /// 2 - if session does not expire then generate a new one and pass to front end.
                /// 3 - if expires then doesnot aliow to do any operation and log out.
                /// 4 - if wrong session passed then Check and pass invalid session.
                /// </summary>
                /// <returns>
                /// [Comretvalues] - Flag (Success/Fail) for Session
                /// </returns>


                string Session = helper.GenerateSession(BarmdlObj.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, BarmdlObj.UserID.ToString(), appDflts.TimeOut.ToString());
                //string SessionChk = helper.SessionCheckWithFlag(BarmdlObj.SessionId, BarmdlObj.UserID.ToString(), appDflts.TimeOut.ToString());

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
                    cmrt = bmdops.SaveBarmodel(BarmdlObj);
                    if(!cmrt.Comm_ErrorDesc.Contains("-1"))
                    {
                        int barMdlID = Convert.ToInt32(cmrt.Comm_ErrorDesc.Split("|")[0].Trim());
                        if(BarmdlObj.BarModelID == 0) //Only when it is a first import
                        {
                            List<BarModelLogicalPlugin> rLogicalCnfig = new List<BarModelLogicalPlugin>();
                            rLogicalCnfig = bmdops.GetAllLogicalPluginInfoFromBarMdlStrc(BarmdlObj.BarModel_Model, barMdlID);
                            bmdops.SvBrMdlLgclPlgn(rLogicalCnfig);
                        }                        
                    }
                    cmrt.SessionId = BarmdlObj.SessionId;
                }
                else
                {
                    cmrt = bmdops.SaveBarmodel(BarmdlObj);

                    if (!cmrt.Comm_ErrorDesc.Contains("-1"))
                    {
                        int barMdlID = Convert.ToInt32(cmrt.Comm_ErrorDesc.Split("|")[0].Trim());
                        if (BarmdlObj.BarModelID == 0) //Only when it is a first import
                        {
                            List<BarModelLogicalPlugin> rLogicalCnfig = new List<BarModelLogicalPlugin>();
                            rLogicalCnfig = bmdops.GetAllLogicalPluginInfoFromBarMdlStrc(BarmdlObj.BarModel_Model, barMdlID);
                            bmdops.SvBrMdlLgclPlgn(rLogicalCnfig);
                        }
                    }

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
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + " - BarModelSave()", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- BarModelSave()" };
                //bmdops.ErrorDesc = "-1 | Internal Server Error - UserLogin";
            }
            return cmrt;

        }

        /// <summary>
        /// RD -- 02/28/2022  -- BarModelGt
        /// </summary>
        /// <param name="BarmdlObj">BarModel</param>
        /// <returns>
        /// [List<BarModel>] - List object containning data object or error message if no data is found
        /// </returns>
        [Route("BarModel/BarMdlGt")]
        [HttpPost]
        public List<BarModel> BarModelGt([FromBody] BarModel BarmdlObj)
        {
            
            BarModelOps bmdops = new(appDflts);
            List<BarModel> lstbrmdlobj = new List<BarModel>();
            try
            {
                /// <summary>
                /// ADR -- 09/03/2022 -- addition of session validation for every api call
                /// Before doing any operation check for session expires or not
                /// 1 - session check flag should be true for this operation. if flag is true then check for session validation otherwise just skip the session validation step.
                /// 2 - if session does not expire then generate a new one and pass to front end.
                /// 3 - if expires then doesnot aliow to do any operation and log out.
                /// 4 - if wrong session passed then Check and pass invalid session.
                /// </summary>
                /// <returns>
                /// [Comretvalues] - Flag (Success/Fail) for Session
                /// </returns>


                string Session = helper.GenerateSession(BarmdlObj.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, BarmdlObj.UserID.ToString(), appDflts.TimeOut.ToString());
                //string SessionChk = helper.SessionCheckWithFlag(BarmdlObj.SessionId, BarmdlObj.UserID.ToString(), appDflts.TimeOut.ToString());


                if (SessionChk.Contains("-5"))
                {
                    /// <summary>
                    /// session expired
                    /// </summary>
                    BarmdlObj.ErrorDesc = SessionChk;
                    lstbrmdlobj.Add(BarmdlObj);
                }
                else if (SessionChk.Contains("-6"))
                {

                    /// <summary>
                    /// invalid session
                    /// </summary>
                    BarmdlObj.ErrorDesc = SessionChk;
                    lstbrmdlobj.Add(BarmdlObj);
                }
                /// <summary>
                ///  if sessioncheckflag is false -- dont check for session validation and pass the old session object back again
                /// </summary>
                else if (SessionChk == "false")
                {
                    lstbrmdlobj = bmdops.GetBarmodel(BarmdlObj);


                    if (lstbrmdlobj.Count > 0)
                    {

                        lstbrmdlobj.First().SessionId = BarmdlObj.SessionId;
                        //lstbrmdlobj.First().ErrorDesc = "0";
                    }
                    else
                    {

                        BarmdlObj.SessionId = BarmdlObj.SessionId;
                        //.ErrorDesc = "0";
                        lstbrmdlobj.Add(BarmdlObj);
                    }

                }
                else
                {

                    lstbrmdlobj = bmdops.GetBarmodel(BarmdlObj);


                    if (lstbrmdlobj.Count > 0)
                    {

                        string[] arrval = SessionChk.Split('|');
                        lstbrmdlobj.First().SessionId = arrval[1];
                        //lstbrmdlobj.First().ErrorDesc = "0";
                    }
                    else
                    {
                        /// <summary>
                        ///  Pass the new generated session object
                        /// </summary>
                        string[] arrval = SessionChk.Split('|');
                        BarmdlObj.SessionId = arrval[1];
                        //BarmdlObj.SessionId = "0";
                        lstbrmdlobj.Add(BarmdlObj);
                    }

                }
                
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "  - BarModelGt()", this.GetType().Name);
                BarmdlObj.ErrorDesc = helper_repository.strinternalerror + " - BarModelGt()";
                lstbrmdlobj.Add(BarmdlObj);

                
            }
            return lstbrmdlobj;

        }


        /// <summary>
        /// RD -- 02/28/2022 -- Bar Model Lookup get
        /// </summary>
        /// <param name="BarmdlObj">BarModel</param>
        /// <returns>
        /// [BarModelLkup] - Returns BarModelLkup object with data or error message if no data is found
        /// </returns>
        [Route("BarModel/BarMdlLkupGt")]
        [HttpPost]
        public BarModelLkup BarModellookupGt(BarModelLkup barModelLkup)
        {
           
            BarModelOps bmdops = new(appDflts);
            BarModelLkup brmdllkupobj = new BarModelLkup();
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


                string Session = helper.GenerateSession(barModelLkup.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, barModelLkup.UserID.ToString(), appDflts.TimeOut.ToString());
                //string SessionChk = helper.SessionCheckWithFlag(barModelLkup.SessionId, barModelLkup.UserID.ToString(), appDflts.TimeOut.ToString());

                if (SessionChk.Contains("-5"))
                {
                    /// <summary>
                    /// session expired
                    /// </summary>
                    brmdllkupobj.ErrorDesc= SessionChk;
                }
                else if (SessionChk.Contains("-6"))
                {
                    /// <summary>
                    /// invalid session
                    /// </summary>

                    brmdllkupobj.ErrorDesc = SessionChk;
                }

                /// <summary>
                ///  if sessioncheckflag is false -- dont check for session validation and pass the old session object back again
                /// </summary>

                else if (SessionChk == "false")
                {
                    brmdllkupobj = bmdops.GetBarmodelLkup();
                    brmdllkupobj.SessionId = barModelLkup.SessionId;
                }
                else
                {
                    brmdllkupobj = bmdops.GetBarmodelLkup();



                    /// <summary>
                    ///  Pass the new generated session object
                    /// </summary>
                    string[] arrval = SessionChk.Split('|');
                    brmdllkupobj.SessionId = arrval[1];
                }
               
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "  - BarModellookupGt()", this.GetType().Name);
                brmdllkupobj.ErrorDesc = helper_repository.strinternalerror + " - BarModellookupGt()";
                //bmdops.ErrorDesc = "-1 | Internal Server Error - UserLogin";
            }
            return brmdllkupobj;

        }

        /// <summary>
        /// RD -- 02/28/2022  -- BarModelGt
        /// </summary>
        /// <param name="BarmdlObj">BarModel</param>
        /// <returns>
        /// [List<BarModel>] - List object containning data object or error message if no data is found
        /// </returns>
        [Route("BarModel/BarMdlSnsrAdd")]
        [HttpPost]
        public BarModelMnuDef BarModelSnsrAdd([FromBody] BarModel BarmdlObj)
        {
           
            //BarModelOps bmdops = new(appDflts);
            GenerateMenuStructure bmdops = new(appDflts);
            BarModelMnuDef brmdslmnobj = new BarModelMnuDef();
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


                string Session = helper.GenerateSession(BarmdlObj.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, BarmdlObj.UserID.ToString(), appDflts.TimeOut.ToString());
                //string SessionChk = helper.SessionCheckWithFlag(BarmdlObj.SessionId, BarmdlObj.UserID.ToString(), appDflts.TimeOut.ToString());

                if (SessionChk.Contains("-5"))
                {
                    /// <summary>
                    /// session expired
                    /// </summary>
                    brmdslmnobj.ErrorDesc = SessionChk;
                }
                else if (SessionChk.Contains("-6"))
                {
                    /// <summary>
                    /// invalid session
                    /// </summary>

                    brmdslmnobj.ErrorDesc = SessionChk;
                }

                /// <summary>
                ///  if sessioncheckflag is false -- dont check for session validation and pass the old session object back again
                /// </summary>

                else if (SessionChk == "false")
                {
                    brmdslmnobj = bmdops.GtNwBarmdlsensrstrc(BarmdlObj);
                    brmdslmnobj.SessionId = BarmdlObj.SessionId;
                }
                else
                {
                    //brmdslmnobj = bmdops.GtNwBarmdlsensrstrc(BarmdlObj);
                    brmdslmnobj = bmdops.GtNwBarmdlsensrstrc(BarmdlObj);



                    /// <summary>
                    ///  Pass the new generated session object
                    /// </summary>
                    string[] arrval = SessionChk.Split('|');
                    brmdslmnobj.SessionId = arrval[1];
                }
                
            }

            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "  - BarModelSnsrAdd", this.GetType().Name);
                BarmdlObj.ErrorDesc = helper_repository.strinternalerror + " - BarModelSnsrAdd()";
                //bmdops.ErrorDesc = "-1 | Internal Server Error - UserLogin";
            }
            return brmdslmnobj;

        }

        /// <summary>
        /// ADH -- 22/03/2022 -- Insert or Update Devices info
        /// </summary>
        /// <param name="ds">Devices</param>
        /// <returns>
        /// [Comretvalues] - Flag (Success/Fail)
        /// </returns>
        [Route("BarModel/SaveDevices")]
        [HttpPost]
        public Comretvalues Save_Devices([FromBody] Devices ds)
        {
            BarModelLkUpCRUDOps bmlkops = new(appDflts);
            Comretvalues cmrt = new();
            helper_repository helper = new helper_repository();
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


                string Session = helper.GenerateSession(ds.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, ds.UserID.ToString(), appDflts.TimeOut.ToString());
                //string SessionChk = helper.SessionCheckWithFlag(ds.SessionId, ds.UserID.ToString(), appDflts.TimeOut.ToString());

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
                    cmrt = bmlkops.Devices_Save(ds);
                    cmrt.SessionId = ds.SessionId;
                }
                else
                {
                    cmrt = bmlkops.Devices_Save(ds);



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
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - Save_Devices()", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- Save_Devices()" };
            }
            return cmrt;
        }

        /// <summary>
        /// ADH -- 22/03/2022 -- Get All And individual Devices Based On ID
        /// </summary>
        /// <param name="ds">Devices</param>
        /// <returns>
        /// List[Devices] -- Single or multiple Devices info
        /// </returns>
        [Route("BarModel/GtDevicesDtls")]
        [HttpPost]
        public List<Devices> Gt_DevicesDtls([FromBody] Devices ds)
        {

            BarModelLkUpCRUDOps bmlkops = new(appDflts);
            helper_repository helper = new helper_repository();
            List<Devices> Lstdevices = new();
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


                string Session = helper.GenerateSession(ds.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, ds.UserID.ToString(), appDflts.TimeOut.ToString());
                //string SessionChk = helper.SessionCheckWithFlag(ds.SessionId, ds.UserID.ToString(), appDflts.TimeOut.ToString());


                if (SessionChk.Contains("-5"))
                {
                    /// <summary>
                    /// session expired
                    /// </summary>
                    ds.ErrorDesc = SessionChk;
                    Lstdevices.Add(ds);
                }
                else if (SessionChk.Contains("-6"))
                {

                    /// <summary>
                    /// invalid session
                    /// </summary>
                    ds.ErrorDesc = SessionChk;
                    Lstdevices.Add(ds);
                }
                /// <summary>
                ///  if sessioncheckflag is false -- dont check for session validation and pass the old session object back again
                /// </summary>
                else if (SessionChk == "false")
                {
                    Lstdevices = bmlkops.GetAllDevicesDtls(ds);


                    if (Lstdevices.Count > 0)
                    {

                        Lstdevices.First().SessionId = ds.SessionId;
                        //LstPrdCatg.First().ErrorDesc = "0";
                    }
                    else
                    {

                        ds.SessionId = ds.SessionId;
                        //pcobj.ErrorDesc = "0";
                        Lstdevices.Add(ds);
                    }

                }
                else
                {

                    Lstdevices = bmlkops.GetAllDevicesDtls(ds);


                    if (Lstdevices.Count > 0)
                    {

                        string[] arrval = SessionChk.Split('|');
                        Lstdevices.First().SessionId = arrval[1];
                        //LstPrdCatg.First().ErrorDesc = "0";
                    }
                    else
                    {
                        /// <summary>
                        ///  Pass the new generated session object
                        /// </summary>
                        string[] arrval = SessionChk.Split('|');
                        ds.SessionId = arrval[1];
                        //pcobj.SessionId = "0";
                        Lstdevices.Add(ds);
                    }

                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - Gt_DevicesDtls", this.GetType().Name);
                Lstdevices = new List<Devices> { new Devices { ErrorDesc = helper_repository.strinternalerror + " - Gt_DevicesDtls" } };
            }
            return Lstdevices;
        }


        /// <summary>
        /// RD -- 03/24/2022  -- BarModelGt
        /// </summary>
        /// <param name="BarmdlObj">BarModel</param>
        /// <returns>
        /// [List<BarModel>] -  List<BarModel> containning data object or error message if no data is found
        /// </returns>
        [Route("BarModel/BarMdlSmlrStrGt")]
        [HttpPost]
        public List<BarModel> BarMdlSmlrstrcGt([FromBody] BarModel BarmdlObj)
        {
            bool blnret = false;
            BarModelOps bmdops = new(appDflts);
            List<BarModel> lstbrmdlobj = new List<BarModel>();
            try
            {
                /// <summary>
                /// ADR -- 09/03/2022 -- addition of session validation for every api call
                /// Before doing any operation check for session expires or not
                /// 1 - session check flag should be true for this operation. if flag is true then check for session validation otherwise just skip the session validation step.
                /// 2 - if session does not expire then generate a new one and pass to front end.
                /// 3 - if expires then doesnot aliow to do any operation and log out.
                /// 4 - if wrong session passed then Check and pass invalid session.
                /// </summary>
                /// <returns>
                /// [Comretvalues] - Flag (Success/Fail) for Session
                /// </returns>


                string Session = helper.GenerateSession(BarmdlObj.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, BarmdlObj.UserID.ToString(), appDflts.TimeOut.ToString());
                //string SessionChk = helper.SessionCheckWithFlag(BarmdlObj.SessionId, BarmdlObj.UserID.ToString(), appDflts.TimeOut.ToString());


                if (SessionChk.Contains("-5"))
                {
                    /// <summary>
                    /// session expired
                    /// </summary>
                    BarmdlObj.ErrorDesc = SessionChk;
                    lstbrmdlobj.Add(BarmdlObj);
                }
                else if (SessionChk.Contains("-6"))
                {

                    /// <summary>
                    /// invalid session
                    /// </summary>
                    BarmdlObj.ErrorDesc = SessionChk;
                    lstbrmdlobj.Add(BarmdlObj);
                }
                /// <summary>
                ///  if sessioncheckflag is false -- dont check for session validation and pass the old session object back again
                /// </summary>
                else if (SessionChk == "false")
                {
                    lstbrmdlobj = bmdops.GetBrmdlsmlrstruc(BarmdlObj);


                    if (lstbrmdlobj.Count > 0)
                    {

                        lstbrmdlobj.First().SessionId = BarmdlObj.SessionId;
                        //lstbrmdlobj.First().ErrorDesc = "0";
                    }
                    else
                    {

                        BarmdlObj.SessionId = BarmdlObj.SessionId;
                        //.ErrorDesc = "0";
                        lstbrmdlobj.Add(BarmdlObj);
                    }

                }
                else
                {

                    lstbrmdlobj = bmdops.GetBrmdlsmlrstruc(BarmdlObj);


                    if (lstbrmdlobj.Count > 0)
                    {

                        string[] arrval = SessionChk.Split('|');
                        lstbrmdlobj.First().SessionId = arrval[1];
                        //lstbrmdlobj.First().ErrorDesc = "0";
                    }
                    else
                    {
                        /// <summary>
                        ///  Pass the new generated session object
                        /// </summary>
                        string[] arrval = SessionChk.Split('|');
                        BarmdlObj.SessionId = arrval[1];
                        //BarmdlObj.SessionId = "0";
                        lstbrmdlobj.Add(BarmdlObj);
                    }

                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "  - BarModelGt()", this.GetType().Name);
                BarmdlObj.ErrorDesc = helper_repository.strinternalerror + " - BarModelGt()";
                lstbrmdlobj.Add(BarmdlObj);


            }
            return lstbrmdlobj;

        }





        /// <summary>
        /// </summary>
        /// <param name="UsrObj">Users</param>
        /// <returns>
        /// [Users] - User Details Test API to be removed during later phases!
        /// </returns>
        [Route("BarModel/Test1234")]
        [HttpPost]
        public bool Test12345([FromBody] BarModel Barmdl)
        {
            bool blnret = false;
            
            return blnret;

        }

        /// <summary>
        /// RD -- 05/06/2022  -- Bar Model Copy
        /// </summary>
        /// <param name="BarmdlObj">BarModel</param>
        /// <returns>
        /// Comretvalues object
        /// </returns>
        [Route("BarModel/BarMdlCpy")]
        [HttpPost]
        public Comretvalues BarModelCopy([FromBody] BarModel BarmdlObj)
        {
            BarModelOps bmdops = new(appDflts);
            Comretvalues cmrt = new Comretvalues();
            try
            {
                /// <summary>
                /// ADR -- 09/03/2022 -- addition of session validation for every api call
                /// Before doing any operation check for session expires or not
                /// 1 - session check flag should be true for this operation. if flag is true then check for session validation otherwise just skip the session validation step.
                /// 2 - if session does not expire then generate a new one and pass to front end.
                /// 3 - if expires then doesnot aliow to do any operation and log out.
                /// 4 - if wrong session passed then Check and pass invalid session.
                /// </summary>
                /// <returns>
                /// [Comretvalues] - Flag (Success/Fail) for Session
                /// </returns>


                string Session = helper.GenerateSession(BarmdlObj.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, BarmdlObj.UserID.ToString(), appDflts.TimeOut.ToString());
                //string SessionChk = helper.SessionCheckWithFlag(BarmdlObj.SessionId, BarmdlObj.UserID.ToString(), appDflts.TimeOut.ToString());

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
                    cmrt = bmdops.CopyBarmodel(BarmdlObj);
                    cmrt.SessionId = BarmdlObj.SessionId;
                }
                else
                {
                    cmrt = bmdops.CopyBarmodel(BarmdlObj);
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
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + " - BarModelSave()", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- BarModelSave()" };
                //bmdops.ErrorDesc = "-1 | Internal Server Error - UserLogin";
            }
            return cmrt;

        }

        /// <summary>
        /// KRTK - 21/12/2022 - Gets all data from logical plugin or a particular record using primary key
        /// </summary>
        /// <param name="bl">BarModelLogicalPlugin</param>
        /// <returns>
        /// [List<BarModelLogicalPlugin>] - List of records or a particular record from logical plugin table
        /// </returns>
        [Route("BarModel/GtBarModelLogicalPluginData")]
        [HttpPost]
        public List<BarModelLogicalPlugin> GtBarModelLogicalPluginData([FromBody] BarModelLogicalPlugin bl)
        {
            BarModelOps bmdops = new(appDflts);
            helper_repository helper = new();
            List<BarModelLogicalPlugin> LstBmlp = new();
            try
            {
                string Session = helper.GenerateSession(bl.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, bl.UserID.ToString(), appDflts.TimeOut.ToString());

                if (SessionChk.Contains("-5"))
                {
                    bl.ErrorDesc = SessionChk;
                    LstBmlp.Add(bl);
                }
                else if (SessionChk.Contains("-6"))
                {
                    bl.ErrorDesc = SessionChk;
                    LstBmlp.Add(bl);
                }
                else if (SessionChk == "false")
                {
                    LstBmlp = bmdops.GtBrMdlLglPlgnDt(bl);


                    if (LstBmlp.Count > 0)
                    {

                        LstBmlp.First().SessionId = bl.SessionId;
                        //LstBmlp.First().ErrorDesc = "0";
                    }
                    else
                    {

                        bl.SessionId = bl.SessionId;
                        //mn.ErrorDesc = "0";
                        LstBmlp.Add(bl);
                    }

                }
                else
                {

                    LstBmlp = bmdops.GtBrMdlLglPlgnDt(bl);


                    if (LstBmlp.Count > 0)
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
                        bl.SessionId = arrval[1];
                        //mn.SessionId = "0";
                        LstBmlp.Add(bl);
                    }

                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GtBarModelLogicalPluginData", this.GetType().Name);
                LstBmlp = new List<BarModelLogicalPlugin> { new BarModelLogicalPlugin { ErrorDesc = helper_repository.strinternalerror + " - GtBarModelLogicalPluginData" } };
            }
            return LstBmlp;
        }


        /// <summary>
        /// KRTK - 21/12/2022 - Inserts/updates a record in logical plugin using primary key. 0 for insertion, ID for updation
        /// </summary>
        /// <param name="bl">BarModelLogicalPlugin</param>
        /// <returns>
        /// [Comretvalue] - Returns ID in error desc for insertion, 0 for updation, -1 for no matching record to update
        /// </returns>
        [Route("BarModel/SvBarModelLogicalPlugin")]
        [HttpPost]
        public Comretvalues SvBarModelLogicalPlugin([FromBody] List<BarModelLogicalPlugin> bl)
        {
            BarModelOps bmdops = new(appDflts);
            helper_repository helper = new();
            Comretvalues cmrt = new();
            try
            {
                string Session = helper.GenerateSession(bl.First().UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, bl.First().UserID.ToString(), appDflts.TimeOut.ToString());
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
                    cmrt = bmdops.SvBrMdlLgclPlgn(bl);
                    cmrt.SessionId = bl.First().SessionId;
                }
                else
                {
                    cmrt = bmdops.SvBrMdlLgclPlgn(bl);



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
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- SvBarModelLogicalPlugin", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- SvBarModelLogicalPlugin" };
            }

            return cmrt;
        }

        /// <summary>
        /// GP - 4/7/2023 - Insert Bar model by importing xml file
        /// KRTK - 11/29/2023 - Added code to save XML file
        /// </summary>
        /// <param >xml file</param>
        /// <returns>
        /// [Comretvalue] - Returns BarModelID in error desc for insertion, -1 for import errors or xml errors or db errors
        /// </returns>

        [Route("BarModel/XMLImport")]
        [HttpPost]
        public Comretvalues SvBarModelXml()
        {
            Comretvalues cmrt = new();
            BarModelImport xr = new(appDflts);
            try
            {
                if (Request.Form.Files.Count > 0)
                {

                    var file = Request.Form.Files[0];

                    if (file.ContentType.Split("/")[1] == "xml" || file.ContentType.Split("/")[0] == "xml")
                    {
                        using (MemoryStream str = new MemoryStream())
                        {
                            string fileName = file.FileName.Split(".")[0];
                            file.CopyToAsync(str);
                            str.Position = 0;

                            MemoryStream temp = new MemoryStream();
                            file.CopyToAsync(temp);
                            temp.Position = 0;

                            // KRTK - 07/31/2025 - Added to identify whitespaces at the beginning of file
                            StreamReader reader = new StreamReader(temp, Encoding.UTF8);
                            string content = reader.ReadToEnd();
                            if(content.StartsWith(' ') || content.StartsWith('\t'))
                            {
                                cmrt.Comm_ErrorDesc = "-1|Whitespaces found at the beginning of file. Please verify the file content.";
                                return cmrt;
                            }


                            XmlDocument doc = new XmlDocument();
                            doc.Load(str);
                            //BarModelXMLRead xr = new(appDflts);

                            //cmrt = xr.XmlImport(doc, fileName);
                            cmrt = xr.XmlImport(doc, fileName);

                            if (cmrt?.Comm_ErrorDesc != null && !cmrt.Comm_ErrorDesc.Contains("-1"))
                            {
                                string folderPath = appDflts.BRMDLXMLSVPATH;
                                DirectoryInfo info = new DirectoryInfo(folderPath);
                                if (!info.Exists)
                                {
                                    info.Create();
                                }

                                string path = Path.Combine(folderPath, fileName + $"_{DateTime.Now.ToString("MM_dd_yyyy_HH_mm_ss")}.xml");
                                using (FileStream outputFileStream = new FileStream(path, FileMode.Create))
                                {
                                    file.CopyTo(outputFileStream);
                                }
                            }
                        }
                    }
                    else
                    {
                        cmrt = new Comretvalues { Comm_ErrorDesc = "-1 | Not an xml file" };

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
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + " - SvBarModelXml()", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- SvBarModelXml()" };

            }
            return cmrt;
        }

        /// <summary>
        /// SMR - 01/18/2024 - Get All BarModelLogicalPluginIrShelf based on ModelID
        /// </summary>
        /// <param name="bl"></param>
        /// <returns></returns>
        [Route("BarModel/GtAllBrMdlLgclIrShlfPlgns")]
        [HttpPost]
        public List<BarModelLogicalPluginIrShelf> GtAllBrMdlLgclIrShlfPlgns([FromBody] BarModelLogicalPluginIrShelf bl)
        {
            BarModelBarLogicalOps bmdops = new(appDflts);
            helper_repository helper = new();
            List<BarModelLogicalPluginIrShelf> cmrt = new();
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
                    cmrt = new List<BarModelLogicalPluginIrShelf> {  new BarModelLogicalPluginIrShelf { SessionId = SessionChk } };
                }
                else if (SessionChk.Contains("-6"))
                {
                    /// <summary>
                    /// invalid session
                    /// </summary>

                    cmrt = new List<BarModelLogicalPluginIrShelf> { new BarModelLogicalPluginIrShelf { SessionId = SessionChk } };
                }

                /// <summary>
                ///  if sessioncheckflag is false -- dont check for session validation and pass the old session object back again
                /// </summary>

                else if (SessionChk == "false")
                {
                    cmrt = bmdops.getAllIrShelfLogicalPlugins(bl);
                    cmrt.First().SessionId =  bl.SessionId;
                }
                else
                {
                    cmrt = bmdops.getAllIrShelfLogicalPlugins(bl);
                    /// <summary>
                    ///  Pass the new generated session object
                    /// </summary>
                    string[] arrval = SessionChk.Split('|');
                    cmrt.First().SessionId = arrval[1];
                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GtAllBrMdlLgclIrShlfPlgns", this.GetType().Name);
                cmrt = new List<BarModelLogicalPluginIrShelf> { new BarModelLogicalPluginIrShelf { ErrorDesc = helper_repository.strinternalerror + "- GtAllBrMdlLgclIrShlfPlgns" } };
            }
            return cmrt;
        }

        /// <summary>
        /// SMR - 01/18/2024 - Save IRShelfInfo from BarModelScreen
        /// </summary>
        /// <param name="bl"></param>
        /// <returns></returns>
        [Route("BarModel/SvBarModelLogicalIRShelfPlugin")]
        [HttpPost]
        public Comretvalues SvBarModelLogicalIRShelfPlugin([FromBody] List<BarModelLogicalPluginIrShelf> bl)
        {
            BarModelBarLogicalOps bmdops = new(appDflts);
            helper_repository helper = new();
            Comretvalues cmrt = new();
            BarCommandOps cmdOps = new(appDflts);
            try
            {
                string Session = helper.GenerateSession(bl.First().UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, bl.First().UserID.ToString(), appDflts.TimeOut.ToString());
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
                    cmrt = bmdops.SvBrLogPlgnIRs(bl);
                    cmrt.SessionId = bl.First().SessionId;

                    Task.Factory.StartNew(() =>
                    {
                        //once save is done - call barcommandapi service to send save settable params for connected bars
                        cmdOps.ExtApicallToSetSensitivitySettings(bl);
                        Thread.Yield();
                    }, TaskCreationOptions.PreferFairness);
                }
                else
                {
                    cmrt = bmdops.SvBrLogPlgnIRs(bl);
                    /// <summary>
                    ///  Pass the new generated session object
                    /// </summary>
                    string[] arrval = SessionChk.Split('|');
                    cmrt.SessionId = arrval[1];
                    Task.Factory.StartNew(() =>
                    {
                        //once save is done - call barcommandapi service to send save settable params for connected bars
                        cmdOps.ExtApicallToSetSensitivitySettings(bl);
                        Thread.Yield();
                    }, TaskCreationOptions.PreferFairness);
                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- SvBarModelLogicalIRShelfPlugin", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- SvBarModelLogicalIRShelfPlugin" };
            }

            return cmrt;
        }

        /// <summary>
        /// ADH - 04/03/2024 - Deletes barmodel details based on barmodelid
        /// </summary>
        /// <param name="brml">BarMenu<param>
        /// <returns>
        /// Comretvalues -- Affected Row ID
        /// </returns>
        [Route("BarModel/Barmodel_Dlt")]
        [HttpPost]
        public Comretvalues Brmdl_Del([FromBody] BarModel brml)
        {
            BarModelOps brops = new(appDflts);
            helper_repository helper = new();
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


                string Session = helper.GenerateSession(brml.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, brml.UserID.ToString(), appDflts.TimeOut.ToString());
                //string SessionChk = helper.SessionCheckWithFlag(tx.SessionId, tx.UserID.ToString(), appDflts.TimeOut.ToString());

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
                    cmrt = brops.Barmodel_Delete(brml);
                    cmrt.SessionId = brml.SessionId;
                }
                else
                {
                    cmrt = brops.Barmodel_Delete(brml);



                    /// <summary>
                    /// 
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
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - Brmnu_Del()", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + " - Brmnu_Del()" };
            }
            return cmrt;
        }
    }
}
