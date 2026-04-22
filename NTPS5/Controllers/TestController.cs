using ConfigurationBsnsOps;
using HHUBsnsOps;
using MMSBsnsOps;
using MySql.Data.MySqlClient;
using Newtonsoft.Json;
using NTPS5.BsnsOps.BarEventsOps;
using NTPS5.BsnsOps.Model.Events;
using NTPS5.Security;
using RefillBsnsOps;
using ReportsBsnsOps;
using S5NTP.DBManagement;
using Ste.MMS.Model.POSAPI;
using System.Text;
using UserBsnsOps;

namespace NTPS5.Controllers
{


    public class TestController : Controller
    {
        private ApplicationDefaults appDflts;
        helper_repository helper = new();
        public TestController(IOptions<ApplicationDefaults> ApplicationDefaults)
        {
            appDflts = new ApplicationDefaults();
            appDflts = ApplicationDefaults.Value;
        }


        // MR - 08/20/2025 - Method to get HotelData
        [Route("Config/HotelData")]
        [HttpPost]
        public HotelModel TestGetHotelData()
        {
            HotelModel Htl = new();
            ConfigurationOps confops = new(appDflts);

            try
            {
                Htl = confops.GetHotelData();
            }
            catch (Exception ex)    
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- TestGetHotelData", this.GetType().Name);
                Htl.ErrorDesc = helper_repository.strinternalerror + "- TestGetHotelData";
            }
            return Htl;

        }



        //GP - 04/28/2023 - Method to get list of bars with multiple bar_barid in one string input.
        [Route("Test/GetListOfBarUsingCommandStatus")]
        [HttpPost]

        public List<Bar> GetListOfBarUsingCommandStatus([FromBody] List<CommandStatus> LstcommandStatuses)
        {
            BarOps barOps = new(appDflts);
            List<Bar> LstBar = new();

            try
            {

                LstBar = barOps.GetListOfBarUsingCommandStatus(LstcommandStatuses);


            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GetListOfBarUsingCommandStatus", this.GetType().Name);
                LstBar = new List<Bar> { new Bar { ErrorDesc = helper_repository.strinternalerror + "- GetListOfBarUsingCommandStatus" } };
            }
            return LstBar;
        }

        [Route("Test/GtHHUEvnts")]
        [HttpPost]

        public List<HhuEvents> GtHHUEvnts()
        {
            HHUOps barOps = new(appDflts);
            List<HhuEvents> LstBar = new();

            try
            {

                LstBar = barOps.GetHhuEvents(1);
                List<HhuEvents> LstBar1 = LstBar
                            .GroupBy(p => p.Bar_ID)
                            .Select(g => g.First())
                            .ToList();

                foreach (HhuEvents h in LstBar1)
                {
                    List<HhuEvents> refillevnts = LstBar.Where(w => w.Bar_ID == h.Bar_ID).GroupBy(g => g.HhuEvntsID).Select(s => s.First()).ToList();
                    //1->On click of Done 2-> Reverse sync

                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GetListOfBarUsingCommandStatus", this.GetType().Name);
                //LstBar = new List<Bar> { new Bar { ErrorDesc = helper_repository.strinternalerror + "- GetListOfBarUsingCommandStatus" } };
            }
            return LstBar;
        }


        [Route("Test/GetBarDetailsByBarID_new")]
        [HttpPost]

        public List<Bar> GetBarDetailsByBarID_new([FromBody] Bar br)
        {
            BarOps barOps = new(appDflts);
            List<Bar> LstBar = new();

            try
            {

                LstBar = barOps.GetAllBarInfoForBarStageState(br);


            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GetSyncDtls_new", this.GetType().Name);
                LstBar = new List<Bar> { new Bar { ErrorDesc = helper_repository.strinternalerror + "- GetSyncDtls_new" } };
            }
            return LstBar;
        }

        [Route("Test/GetLogicalPluginInfoFrBarId")]
        [HttpPost]
        public BarModelLogicalPlugin GetLogicalPluginInfoFrBarId()
        {
            BarOps confops = new(appDflts);




            BarModelLogicalPlugin comretvalues = confops.GetLogicalPluginInfoFrBarId("119", 7, 2);


            return comretvalues;


        }


        [Route("Test/GetSyncDtls_new")]
        [HttpPost]

        public SyncWrapper_new GetSyncDtls_new()
        {
            HHUOps rm = new(appDflts);
            SyncWrapper_new LstSyncWrapper = new();

            try
            {

                LstSyncWrapper = rm.GetAllSyncDtls_new();


            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GetSyncDtls_new", this.GetType().Name);
                LstSyncWrapper = new SyncWrapper_new { ErrorDesc = helper_repository.strinternalerror + "- GetSyncDtls_new" };
            }
            return LstSyncWrapper;
        }

        [Route("Test/Get_AllBarinfo_Rmptrs")]
        [HttpPost]

        public List<RoomComModel> Get_AllBarinfo_Rmptrs(string s)
        {
            BarOps rm = new(appDflts);
            List<RoomComModel> LstRoles = new();

            try
            {

                // LstRoles = rm.Get_AllBarinfo_RmStr(s);


            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- Get_AllBarinfo_Rmptrs", this.GetType().Name);
                LstRoles = new List<RoomComModel> { new RoomComModel { ErrorDesc = helper_repository.strinternalerror + "- Get_AllBarinfo_Rmptrs" } };
            }
            return LstRoles;
        }

        [Route("Test/SaveSale")]
        [HttpPost]

        public Comretvalues SaveSale([FromBody] Sale lst)
        {
            SaleOps rm = new(appDflts);
            Comretvalues cmrt = new();
            try
            {

                cmrt = rm.SaveSaleDetails(lst);


            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- SaveSale", this.GetType().Name);
            }
            return cmrt;
        }

        [Route("Test/SaveRoomRefillData")]
        [HttpPost]

        public List<RoomComModel> SaveRoomRefillData([FromBody] List<RoomRefillData> lst)
        {
            RefillOps rm = new(appDflts);
            List<RoomComModel> LstRoles = new();
            Comretvalues cmrt = new();
            try
            {

                cmrt = rm.SvRmRflDt(lst);
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- Get_AllBarinfo_Rmptrs", this.GetType().Name);
                LstRoles = new List<RoomComModel> { new RoomComModel { ErrorDesc = helper_repository.strinternalerror + "- Get_AllBarinfo_Rmptrs" } };
            }
            return LstRoles;
        }

        [Route("Test/GetBarDtlsByBarId_new_test")]
        [HttpPost]

        public List<Bar> GetBarDtlsByBarId_new_Test([FromBody] Bar s)
        {
            BarOps rm = new(appDflts);
            List<Bar> LstBar = new();

            try
            {

                LstBar = rm.GetBarDtlsByBarId(s);


            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GetBarDtlsByBarId_new_Test", this.GetType().Name);
                LstBar = new List<Bar> { new Bar { ErrorDesc = helper_repository.strinternalerror + "- GetBarDtlsByBarId_new_Test" } };
            }
            return LstBar;
        }

        [Route("Test/GetBarPhyDtlsForBar")]
        [HttpPost]

        public List<BarPhysicalPlugin> GetBarPhyDtlsForBar()
        {
            BarOps rm = new(appDflts);
            List<Bar> LstBar = new();
            List<BarPhysicalPlugin> phyLst = new();
            MMSOps mmsOps = new(appDflts);

            try
            {

                //phyLst = rm.GetBarPhysicalPluginDtls("151");

                POSRA obj = mmsOps.GetRefillAnalysisExport();


            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GetBarPhyDtlsForBar", this.GetType().Name);
                LstBar = new List<Bar> { new Bar { ErrorDesc = helper_repository.strinternalerror + "- GetBarPhyDtlsForBar" } };
            }
            return phyLst;
        }

        [Route("Test/GetBarMenuLoc")]
        [HttpPost]
        //public Comretvalues GetBarMenuLoc([FromBody] Bar bar)
        //{
        //    InventoryOps mnu = new(appDflts);
        //    helper_repository helper = new helper_repository();
        //    Comretvalues cmrt = new();
        //    try
        //    {
        //        /// <summary>
        //        /// ADH -- 09/03/2022 -- addition of session validation for every api call
        //        /// Before doing any operation check for session expires or not
        //        /// 1 - session check flag should be true for this operation. if flag is true then check for session validation otherwise just skip the session validation step.
        //        /// 2 - if session does not expire then generate a new one and pass to front end.
        //        /// 3 - if expires then doesnot aliow to do any operation and log out.
        //        /// 4 - if wrong session passed then Check and pass invalid session.
        //        /// </summary>
        //        /// <returns>
        //        /// [Comretvalues] - Flag (Success/Fail) for Session
        //        /// </returns>


        //        string Session = helper.GenerateSession(bar.UserID.ToString());
        //        string SessionChk = helper.SessionCheckWithFlag(Session, bar.UserID.ToString(), appDflts.TimeOut.ToString());
        //        //string SessionChk = helper.SessionCheckWithFlag(mn.SessionId, mn.UserID.ToString(), appDflts.TimeOut.ToString());

        //        if (SessionChk.Contains("-5"))
        //        {
        //            /// <summary>
        //            /// session expired
        //            /// </summary>
        //            bar.ErrorDesc = SessionChk;
        //        }
        //        else if (SessionChk.Contains("-6"))
        //        {
        //            /// <summary>
        //            /// invalid session
        //            /// </summary>

        //            bar.ErrorDesc = SessionChk;
        //        }

        //        /// <summary>
        //        ///  if sessioncheckflag is false -- dont check for session validation and pass the old session object back again
        //        /// </summary>

        //        else if (SessionChk == "false")
        //        {
        //            cmrt = mnu.RoomBarInventorylocation(bar);
        //            bar.SessionId = bar.SessionId;
        //        }
        //        else
        //        {
        //            cmrt = mnu.RoomBarInventorylocation(bar);



        //            /// <summary>
        //            ///  Pass the new generated session object
        //            /// </summary>
        //            string[] arrval = SessionChk.Split('|');
        //            bar.SessionId = arrval[1];
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        S5NTPErrorPublisher ErrorPublish = new(appDflts);
        //        DataSet dstDB = new();
        //        dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GetBarMenuLoc()", this.GetType().Name);
        //        cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- GetBarMenuLoc()" };
        //    }
        //    return cmrt;
        //}

        [Route("Test/GetBarProblems")]
        [HttpPost]

        public List<BarProblems> GetBarProblems([FromBody] BarProblems barProblems)
        {
            BarOps rm = new(appDflts);
            List<BarProblems> LstBarProblems = new();

            try
            {

                LstBarProblems = rm.GetBarProblems(barProblems);
                //comretvalues = rm.SvBarProblems(barProblems);


            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GetBarProblems", this.GetType().Name);
                LstBarProblems = new List<BarProblems> { new BarProblems { ErrorDesc = helper_repository.strinternalerror + "- GetBarProblems" } };
            }
            return LstBarProblems;
        }


        //[Route("Test/SvBarProblems")]
        //[HttpPost]

        //public Comretvalues SvBarProblems([FromBody] BarProblems barProblems)
        //{
        //    BarOps rm = new(appDflts);
        //    Comretvalues comretvalues = new();

        //    try
        //    {

        //        comretvalues = rm.SvBarProblems(barProblems);


        //    }
        //    catch (Exception ex)
        //    {
        //        S5NTPErrorPublisher ErrorPublish = new(appDflts);
        //        DataSet dstDB = new();
        //        dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GetBarProblems", this.GetType().Name);
        //        comretvalues = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- GetBarProblems" } ;
        //    }
        //    return comretvalues;
        //}




        [Route("Test/DataEncryption")]
        [HttpPost]

        public CipherMaster DataEncryption([FromBody] Users usersObj)
        {
            CipherMaster master = new();

            try
            {


                //converted string into class
                //BarProblems barProblems = new() { BarPrblm_BarId = 1, BarPrblm_Bar_Barid = "1342566", BarPrblm_Reason = (Problem?)1, BarPrblm_Reason_string = "dsaf", BrPrblmId = 34 };

                //Users usersObj = new() { User_LoginId  = "john@gmail.com", User_WebPswrd = "123", User_LogBrowser = "chrome" };            

                //converted class to string 0
                string s = JsonConvert.SerializeObject(usersObj);

                //Encrypted class string into string
                master = new CipherMaster() { EncryptData = SecurityService.DataEncryption(s) };



            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- DataEncryptionDecryption", this.GetType().Name);
                master = new CipherMaster { ErrorDesc = helper_repository.strinternalerror + "- DataEncryptionDecryption" };
            }
            return master;
        }





        [Route("Test/DataEncryptionDecryption")]
        [HttpPost]

        public CipherMaster DataEncryptionDecryption([FromBody] CipherMaster master)
        {


            try
            {

                helper_security_layer<Users> maseterClass = new helper_security_layer<Users>();


                /* //Decrypted Encrypted data into string 
                 master.DecryptData = SecurityService.DataDecryption(master.EncryptData);

                 //converted string into class
                 //converted string into class
                 Users user = JsonConvert.DeserializeObject<Users>(master.DecryptData);
                */
                Users user = maseterClass.Security_Layer_DataDecryption(master);
                //Changed a value
                user.User_LoginId = "234547897643234546578";


                master = maseterClass.Security_Layer_DataEncryption(user);

                /*//converted class to string 
                string s = JsonConvert.SerializeObject(user);

                //Encrypted class string into string
                master.EncryptData = SecurityService.DataEncryption(s);
                master.DecryptData = "";*/


            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- DataEncryptionDecryption", this.GetType().Name);
                master = new CipherMaster { ErrorDesc = helper_repository.strinternalerror + "- DataEncryptionDecryption" };
            }
            return master;
        }

        [Route("Test/SampleDownloadFile")]
        [HttpPost]
        public IActionResult GtUserDtls()
        {
            //HHUOps rm = new(appDflts);
            UserOps usr = new(appDflts);
            List<Users> LstUsr = new();
            //SyncWrapper_new LstSyncWrapper = new();
            ReportsOps rp = new(appDflts);

            try
            {
                //LstSyncWrapper = rm.GetAllSyncDtls_new();
                Users us = new();
                LstUsr = usr.GetUserInformation(us);

                // Serialize the data to a JSON string
                string json = JsonConvert.SerializeObject(LstUsr);

                List<EventsReport> evntLst = rp.GtEventsRprt(new EventsRprtFlt { StartDate = DateTime.Now.AddDays(-500), EndDate = DateTime.Now });
                string json2 = JsonConvert.SerializeObject(evntLst);

                //// Define paths for the text file and the ZIP file
                //string directoryPath = @"C:\ELog";
                //string textFilePath = Path.Combine(directoryPath, "Sync.txt");
                //string zipFilePath = Path.Combine(directoryPath, "Sync.zip");

                //// Write the JSON string to a text file
                //System.IO.File.WriteAllText(textFilePath, json);

                //// Compress the text file into a ZIP file
                //using (FileStream zipToOpen = new FileStream(zipFilePath, FileMode.Create))
                //{
                //    using (ZipArchive archive = new ZipArchive(zipToOpen, ZipArchiveMode.Update))
                //    {
                //        archive.CreateEntryFromFile(textFilePath, Path.GetFileName(textFilePath));
                //    }
                //}

                // Read the ZIP file bytes
                //byte[] fileBytes = System.IO.File.ReadAllBytes(zipFilePath);

                byte[] data = Encoding.Unicode.GetBytes(json2);
                string s = BitConverter.ToString(data).Replace("-", " ");
                helper_repository.WriteToFile(BitConverter.ToString(data).Replace("-", " "), "C:\\Users\\Smruti\\Desktop\\BytesData.txt", "500");
                // Return the ZIP file as a FileResult
                return File(helper_repository.ConvertToDecombytes(json), "applicaton/json", Guid.NewGuid().ToString() + "_" + "UserData.txt");
                //return File(fileBytes, "application/zip", "Sync.zip");
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GtUserDtls", this.GetType().Name);
                LstUsr = new List<Users>
                                {
                                    new Users { ErrorDesc = helper_repository.strinternalerror + " - GtUserDtls" }
                                };
            }

            return File(Stream.Null, "application/json", Guid.NewGuid().ToString() + "_" + "SyncData.txt");
        }

        [Route("Test/SampleEventBytes")]
        [HttpPost]
        public string GtEvntBytes()
        {
            ReportsOps rp = new(appDflts);
            StringBuilder sb = new StringBuilder();
            try
            {
                List<EventsReport> evntLst = rp.GtEventsRprt(new EventsRprtFlt { StartDate = DateTime.Now.AddDays(-500), EndDate = DateTime.Now });
                string json2 = JsonConvert.SerializeObject(evntLst);
                byte[] data = Encoding.Unicode.GetBytes(json2);
                sb.Append(BitConverter.ToString(data).Replace("-", " "));
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GtEvntBytes", this.GetType().Name);
            }

            return sb.ToString();
        }


        [Route("Test/TestBarStatusDataSave")]
        [HttpPost]
        public Comretvalues TestBarStatusDataSave([FromBody] List<BarStatusData> LstBarStatusData)
        {
            BarOps barOps = new(appDflts);
            Comretvalues cmrt = new();

            try
            {
                cmrt = barOps.BarStatusData_Save(LstBarStatusData);
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- TestBarStatusDataSave", this.GetType().Name);
            }
            return cmrt;
        }


        [Route("Test/TestGetBarStatusData")]
        [HttpPost]
        public List<BarStatusData> TestGetBarStatusData([FromBody] BarStatusData bsd)
        {
            BarOps barOps = new(appDflts);
            List<BarStatusData> LstBarStatusData = new();

            try
            {
                LstBarStatusData = barOps.GetBarStatusData(bsd);
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- TestGetBarStatusData", this.GetType().Name);
                LstBarStatusData = new List<BarStatusData> { new BarStatusData { ErrorDesc = helper_repository.strinternalerror + "- TestGetBarStatusData" } };
            }
            return LstBarStatusData;

        }


        [Route("Test/TestGetHhuLoggerData")]
        [HttpPost]
        public List<HHULogger> TestGetHhuLoggerData()
        {
            HHUOps hhuOps = new(appDflts);
            List<HHULogger> LstHhuLggrData = new();

            try
            {
                LstHhuLggrData = hhuOps.GetHhuLoggerDetails();
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- TestGetHhuLoggerData", this.GetType().Name);
                LstHhuLggrData = new List<HHULogger> { new HHULogger { ErrorDesc = helper_repository.strinternalerror + "- TestGetHhuLoggerData" } };
            }
            return LstHhuLggrData;

        }




    }

    
}
