using MenuBsnsOps;
using Newtonsoft.Json;
using NTPS5.BsnsOps.Model.Events;

namespace NTPS5.Controllers
{
    public class MenuController : Controller
    {
        private ApplicationDefaults appDflts;
        /// <summary>
        /// Pick Config setting from appsettings.json
        /// </summary>
        /// <param name="ApplicationDefaults"></param>
        public MenuController(IOptions<ApplicationDefaults> ApplicationDefaults)
        {
            appDflts = new ApplicationDefaults();
            appDflts = ApplicationDefaults.Value;
        }


        /// <summary>
        /// ADH -- 17/02/2022 -- Insert or Update Product Category info
        /// </summary>
        /// <param name="pcobj">ProductCategory</param>
        /// <returns>
        /// [Comretvalues] - Flag (Success/Fail)
        /// </returns>
        [Route("Menu/SaveProductCategory")]
        [HttpPost]
        public Comretvalues Save_ProductCategory([FromBody] ProductCategory pcobj)
        {
            MenuLkUpCRUDOps mnu = new(appDflts);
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


                string Session = helper.GenerateSession(pcobj.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, pcobj.UserID.ToString(), appDflts.TimeOut.ToString());
                //string SessionChk = helper.SessionCheckWithFlag(pcobj.SessionId, pcobj.UserID.ToString(), appDflts.TimeOut.ToString());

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
                    cmrt = mnu.ProductCategory_Save(pcobj);
                    cmrt.SessionId = pcobj.SessionId;
                }
                else
                {
                    cmrt = mnu.ProductCategory_Save(pcobj);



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
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - Save_ProductCategory", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- Save_ProductCategory" };
            }
            return cmrt;
        }

        /// <summary>
        /// ADH -- 17/02/2022 -- Get All And individual Product Category Based On ID
        /// </summary>
        /// <param name="pcobj">ProductCategory</param>
        /// <returns>
        /// List[ProductCategory] -- Single or multiple Product Category info
        /// </returns>
        [Route("Menu/GtProductCategoryDtls")]
        [HttpPost]
        public List<ProductCategory> Gt_ProductCategoryDtls([FromBody] ProductCategory pcobj)
        {

            MenuLkUpCRUDOps mnu = new(appDflts);
            helper_repository helper = new helper_repository();
            List<ProductCategory> LstPrdCatg = new();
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


                string Session = helper.GenerateSession(pcobj.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, pcobj.UserID.ToString(), appDflts.TimeOut.ToString());
                //string SessionChk = helper.SessionCheckWithFlag(pcobj.SessionId, pcobj.UserID.ToString(), appDflts.TimeOut.ToString());


                if (SessionChk.Contains("-5"))
                {
                    /// <summary>
                    /// session expired
                    /// </summary>
                    pcobj.ErrorDesc = SessionChk;
                    LstPrdCatg.Add(pcobj);
                }
                else if (SessionChk.Contains("-6"))
                {

                    /// <summary>
                    /// invalid session
                    /// </summary>
                    pcobj.ErrorDesc = SessionChk;
                    LstPrdCatg.Add(pcobj);
                }
                /// <summary>
                ///  if sessioncheckflag is false -- dont check for session validation and pass the old session object back again
                /// </summary>
                else if (SessionChk == "false")
                {
                    LstPrdCatg = mnu.GetAllProductCategoryDtls(pcobj);


                    if (LstPrdCatg.Count > 0)
                    {

                        LstPrdCatg.First().SessionId = pcobj.SessionId;
                        //LstPrdCatg.First().ErrorDesc = "0";
                    }
                    else
                    {

                        pcobj.SessionId = pcobj.SessionId;
                        //pcobj.ErrorDesc = "0";
                        LstPrdCatg.Add(pcobj);
                    }

                }
                else
                {

                    LstPrdCatg = mnu.GetAllProductCategoryDtls(pcobj);


                    if (LstPrdCatg.Count > 0)
                    {

                        string[] arrval = SessionChk.Split('|');
                        LstPrdCatg.First().SessionId = arrval[1];
                        //LstPrdCatg.First().ErrorDesc = "0";
                    }
                    else
                    {
                        /// <summary>
                        ///  Pass the new generated session object
                        /// </summary>
                        string[] arrval = SessionChk.Split('|');
                        pcobj.SessionId = arrval[1];
                        //pcobj.SessionId = "0";
                        LstPrdCatg.Add(pcobj);
                    }

                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - Gt_ProductCategoryDtls", this.GetType().Name);
                LstPrdCatg = new List<ProductCategory> { new ProductCategory { ErrorDesc = helper_repository.strinternalerror + " - Gt_ProductCategoryDtls" } };
            }
            return LstPrdCatg;
        }

        /// <summary>
        /// ADH -- 17/02/2022 -- Delete Product Category info Based on ID
        /// </summary>
        /// <param name="pcobj">ProductCategory</param>
        /// <returns>
        /// [Comretvalues] - Flag (Success/Fail)
        /// </returns>
        [Route("Menu/ProductCategoryDlt")]
        [HttpPost]
        public Comretvalues ProductCategoryDlt([FromBody] ProductCategory pcobj)
        {
            MenuLkUpCRUDOps mnu = new(appDflts);
            helper_repository helper = new helper_repository();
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


                string Session = helper.GenerateSession(pcobj.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, pcobj.UserID.ToString(), appDflts.TimeOut.ToString());
                //string SessionChk = helper.SessionCheckWithFlag(pcobj.SessionId, pcobj.UserID.ToString(), appDflts.TimeOut.ToString());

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
                    cmrt = mnu.ProductCategory_Delete(pcobj);
                    cmrt.SessionId = pcobj.SessionId;
                }
                else
                {
                    cmrt = mnu.ProductCategory_Delete(pcobj);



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
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - ProductCategoryDlt", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + " - ProductCategoryDlt" };
            }
            return cmrt;
        }

        /// <summary>
        /// ADH -- 17/02/2022 -- Insert or Update Sales Category info
        /// </summary>
        /// <param name="scobj">SalesCategory</param>
        /// <returns>
        /// [Comretvalues] - Flag (Success/Fail)
        /// </returns>
        [Route("Menu/SaveSalesCategory")]
        [HttpPost]
        public Comretvalues Save_SalesCategory([FromBody] SalesCategory scobj)
        {
            MenuLkUpCRUDOps mnu = new(appDflts);
            helper_repository helper = new helper_repository();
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


                string Session = helper.GenerateSession(scobj.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, scobj.UserID.ToString(), appDflts.TimeOut.ToString());
                //string SessionChk = helper.SessionCheckWithFlag(scobj.SessionId, scobj.UserID.ToString(), appDflts.TimeOut.ToString());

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
                    cmrt = mnu.SalesCategory_Save(scobj);
                    cmrt.SessionId = scobj.SessionId;
                }
                else
                {
                    cmrt = mnu.SalesCategory_Save(scobj);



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
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - Save_SalesCategory", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + " - Save_SalesCategory" };
            }
            return cmrt;
        }

        /// <summary>
        /// ADH -- 17/02/2022 -- Get All And individual Sales Category Based On ID
        /// </summary>
        /// <param name="scobj">SalesCategory</param>
        /// <returns>
        /// List[SalesCategory] -- Single or multiple Sales Category info
        /// </returns>
        [Route("Menu/GtSalesCategoryDtls")]
        [HttpPost]
        public List<SalesCategory> Gt_SalesCategoryDtls([FromBody] SalesCategory scobj)
        {
            MenuLkUpCRUDOps mnu = new(appDflts);
            helper_repository helper = new();
            List<SalesCategory> LstSalCatg = new();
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


                string Session = helper.GenerateSession(scobj.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, scobj.UserID.ToString(), appDflts.TimeOut.ToString());
                //string SessionChk = helper.SessionCheckWithFlag(scobj.SessionId, scobj.UserID.ToString(), appDflts.TimeOut.ToString());


                if (SessionChk.Contains("-5"))
                {
                    /// <summary>
                    /// session expired
                    /// </summary>
                    scobj.ErrorDesc = SessionChk;
                    LstSalCatg.Add(scobj);
                }
                else if (SessionChk.Contains("-6"))
                {

                    /// <summary>
                    /// invalid session
                    /// </summary>
                    scobj.ErrorDesc = SessionChk;
                    LstSalCatg.Add(scobj);
                }
                /// <summary>
                ///  if sessioncheckflag is false -- dont check for session validation and pass the old session object back again
                /// </summary>
                else if (SessionChk == "false")
                {
                    LstSalCatg = mnu.GetAllSalesCategoryDtls(scobj);


                    if (LstSalCatg.Count > 0)
                    {

                        LstSalCatg.First().SessionId = scobj.SessionId;
                        //LstSalCatg.First().ErrorDesc = "0";
                    }
                    else
                    {

                        scobj.SessionId = scobj.SessionId;
                        //scobj.ErrorDesc = "0";
                        LstSalCatg.Add(scobj);
                    }

                }
                else
                {

                    LstSalCatg = mnu.GetAllSalesCategoryDtls(scobj);


                    if (LstSalCatg.Count > 0)
                    {

                        string[] arrval = SessionChk.Split('|');
                        LstSalCatg.First().SessionId = arrval[1];
                        //LstSalCatg.First().ErrorDesc = "0";
                    }
                    else
                    {
                        /// <summary>
                        ///  Pass the new generated session object
                        /// </summary>
                        string[] arrval = SessionChk.Split('|');
                        scobj.SessionId = arrval[1];
                        //scobj.SessionId = "0";
                        LstSalCatg.Add(scobj);
                    }

                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - Gt_SalesCategoryDtls", this.GetType().Name);
                LstSalCatg = new List<SalesCategory> { new SalesCategory { ErrorDesc = helper_repository.strinternalerror + " - Gt_SalesCategoryDtls" } };
            }
            return LstSalCatg;
        }

        /// <summary>
        /// ADH -- 17/02/2022 -- Delete Sales Category info
        /// </summary>
        /// <param name="scobj">SalesCategory</param>
        /// <returns>
        /// Delete - Flag (Success/Fail)
        /// </returns>
        [Route("Menu/SalesCategoryDlt")]
        [HttpPost]
        public Comretvalues SalesCategoryDlt([FromBody] SalesCategory scobj)
        {
            MenuLkUpCRUDOps mnu = new(appDflts);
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


                string Session = helper.GenerateSession(scobj.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, scobj.UserID.ToString(), appDflts.TimeOut.ToString());
                //string SessionChk = helper.SessionCheckWithFlag(scobj.SessionId, scobj.UserID.ToString(), appDflts.TimeOut.ToString());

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
                    cmrt = mnu.SalesCategory_Delete(scobj);
                    cmrt.SessionId = scobj.SessionId;
                }
                else
                {
                    cmrt = mnu.SalesCategory_Delete(scobj);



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
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - SalesCategoryDlt", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + " - SalesCategoryDlt" };
            }
            return cmrt;
        }

        /// <summary>
        /// SMR -- 03/01/2022 -- Save Product info
        /// </summary>
        /// <param name="pobj">Product</param>
        /// <returns>
        /// Comretvalues - flag(pass/fail)
        /// </returns>
        [Route("Menu/SvPrd")]
        [HttpPost]
        public Comretvalues ProductSave([FromBody] Product pobj)
        {
            MenuOps mnu = new(appDflts);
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


                string Session = helper.GenerateSession(pobj.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, pobj.UserID.ToString(), appDflts.TimeOut.ToString());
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
                    cmrt = mnu.Product_Save(pobj);
                    cmrt.SessionId = pobj.SessionId;
                }
                else
                {
                    cmrt = mnu.Product_Save(pobj);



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
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - ProductSave", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + " - ProductSave" };
            }
            return cmrt;
        }

        /// <summary>
        /// SMR -- 03/01/2022 -- Get All And individual Product info
        /// </summary>
        /// <param name="obj">Product</param>
        /// <returns>
        /// List[Product] -- Single or multiple Product info
        /// </returns>
        [Route("Menu/GtProduct")]
        [HttpPost]
        public List<Product> GtProduct([FromBody] Product obj)
        {
            MenuOps mnu = new(appDflts);
            helper_repository helper = new();
            List<Product> LstPrd = new();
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


                string Session = helper.GenerateSession(obj.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, obj.UserID.ToString(), appDflts.TimeOut.ToString());
                //string SessionChk = helper.SessionCheckWithFlag(obj.SessionId, obj.UserID.ToString(), appDflts.TimeOut.ToString());


                if (SessionChk.Contains("-5"))
                {
                    /// <summary>
                    /// session expired
                    /// </summary>
                    obj.ErrorDesc = SessionChk;
                    LstPrd.Add(obj);
                }
                else if (SessionChk.Contains("-6"))
                {

                    /// <summary>
                    /// invalid session
                    /// </summary>
                    obj.ErrorDesc = SessionChk;
                    LstPrd.Add(obj);
                }
                /// <summary>
                ///  if sessioncheckflag is false -- dont check for session validation and pass the old session object back again
                /// </summary>
                else if (SessionChk == "false")
                {
                    LstPrd = mnu.GetProductInfo(obj);


                    if (LstPrd.Count > 0)
                    {

                        LstPrd.First().SessionId = obj.SessionId;
                        //LstPrd.First().ErrorDesc = "0";
                    }
                    else
                    {

                        obj.SessionId = obj.SessionId;
                        //obj.ErrorDesc = "0";
                        LstPrd.Add(obj);
                    }

                }
                else
                {

                    LstPrd = mnu.GetProductInfo(obj);


                    if (LstPrd.Count > 0)
                    {

                        string[] arrval = SessionChk.Split('|');
                        LstPrd.First().SessionId = arrval[1];
                        //LstPrd.First().ErrorDesc = "0";
                    }
                    else
                    {
                        /// <summary>
                        ///  Pass the new generated session object
                        /// </summary>
                        string[] arrval = SessionChk.Split('|');
                        obj.SessionId = arrval[1];
                        //obj.SessionId = "0";
                        LstPrd.Add(obj);
                    }

                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - GtProduct", this.GetType().Name);
                LstPrd = new List<Product> { new Product { ErrorDesc = helper_repository.strinternalerror + " - GtProduct" } };
            }
            return LstPrd;
        }

        [Route("Menu/GtPrdBsdonCrtera")]
        [HttpPost]
        public List<FltrdProduct> GtPrdBsdonCrtera([FromBody] ProductSrchCrtria obj)
        {
            MenuOps mnu = new(appDflts);
            helper_repository helper = new();
            List<FltrdProduct> LstPrd = new();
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


                string Session = helper.GenerateSession(obj.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, obj.UserID.ToString(), appDflts.TimeOut.ToString());
                //string SessionChk = helper.SessionCheckWithFlag(obj.SessionId, obj.UserID.ToString(), appDflts.TimeOut.ToString());


                if (SessionChk.Contains("-5"))
                {
                    /// <summary>
                    /// session expired
                    /// </summary>
                    obj.ErrorDesc = SessionChk;
                    LstPrd.First().ErrorDesc = obj.ErrorDesc;


                }
                else if (SessionChk.Contains("-6"))
                {

                    /// <summary>
                    /// invalid session
                    /// </summary>
                    obj.ErrorDesc = SessionChk;
                    LstPrd.First().ErrorDesc = obj.ErrorDesc;
                }
                /// <summary>
                ///  if sessioncheckflag is false -- dont check for session validation and pass the old session object back again
                /// </summary>
                else if (SessionChk == "false")
                {
                    LstPrd = mnu.GetFilteredProductBasedOnCriteria(obj);


                    if (LstPrd.Count > 0)
                    {

                        LstPrd.First().SessionId = obj.SessionId;
                        //LstPrd.First().ErrorDesc = "0";
                    }
                    else
                    {

                        LstPrd.First().SessionId = obj.SessionId;

                    }

                }
                else
                {

                    LstPrd = mnu.GetFilteredProductBasedOnCriteria(obj);


                    if (LstPrd.Count > 0)
                    {

                        string[] arrval = SessionChk.Split('|');
                        LstPrd.First().SessionId = arrval[1];
                        //LstPrd.First().ErrorDesc = "0";
                    }
                    else
                    {
                        /// <summary>
                        ///  Pass the new generated session object
                        /// </summary>
                        string[] arrval = SessionChk.Split('|');
                        obj.SessionId = arrval[1];
                        LstPrd.First().SessionId = obj.SessionId;

                    }

                }


            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + " - GtPrdBsdonCrtera", this.GetType().Name);
                LstPrd = new List<FltrdProduct> { new FltrdProduct { ErrorDesc = helper_repository.strinternalerror + " - GtPrdBsdonCrtera" } };
            }
            return LstPrd;
        }

        /// <summary>
        /// SMR - 22/02/2022 - Get All or Single Taxes
        /// </summary>
        /// <param name="tx"></param>
        /// <returns></returns>
        [Route("Menu/GtTaxes")]
        [HttpPost]
        public List<Tax> GtTaxes([FromBody] Tax tx)
        {
            MenuLkUpCRUDOps mnu = new(appDflts);
            helper_repository helper = new();
            List<Tax> LstSalCatg = new();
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


                string Session = helper.GenerateSession(tx.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, tx.UserID.ToString(), appDflts.TimeOut.ToString());
                //string SessionChk = helper.SessionCheckWithFlag(tx.SessionId, tx.UserID.ToString(), appDflts.TimeOut.ToString());


                if (SessionChk.Contains("-5"))
                {
                    /// <summary>
                    /// session expired
                    /// </summary>
                    tx.ErrorDesc = SessionChk;
                    LstSalCatg.Add(tx);
                }
                else if (SessionChk.Contains("-6"))
                {

                    /// <summary>
                    /// invalid session
                    /// </summary>
                    tx.ErrorDesc = SessionChk;
                    LstSalCatg.Add(tx);
                }
                /// <summary>
                ///  if sessioncheckflag is false -- dont check for session validation and pass the old session object back again
                /// </summary>
                else if (SessionChk == "false")
                {
                    LstSalCatg = mnu.GetAllTax(tx);


                    if (LstSalCatg.Count > 0)
                    {

                        LstSalCatg.First().SessionId = tx.SessionId;
                        //LstSalCatg.First().ErrorDesc = "0";
                    }
                    else
                    {

                        tx.SessionId = tx.SessionId;
                        tx.ErrorDesc = "0";
                        //LstSalCatg.Add(tx);
                    }

                }
                else
                {

                    LstSalCatg = mnu.GetAllTax(tx);


                    if (LstSalCatg.Count > 0)
                    {

                        string[] arrval = SessionChk.Split('|');
                        LstSalCatg.First().SessionId = arrval[1];
                        //LstSalCatg.First().ErrorDesc = "0";
                    }
                    else
                    {
                        /// <summary>
                        ///  Pass the new generated session object
                        /// </summary>
                        string[] arrval = SessionChk.Split('|');
                        tx.SessionId = arrval[1];
                        tx.SessionId = "0";
                        LstSalCatg.Add(tx);
                    }

                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - GtTaxes()", this.GetType().Name);
                LstSalCatg = new List<Tax> { new Tax { ErrorDesc = helper_repository.strinternalerror + "- GtTaxes()" } };
            }
            return LstSalCatg;
        }

        /// <summary>
        /// SMR - 24/02/2022 - Save Tax Look Up Info
        /// </summary>
        /// <param name="tx">Tax<param>
        /// <returns>
        /// Comretvalues -- Affected Row ID
        /// </returns>
        [Route("Menu/SaveTax")]
        [HttpPost]
        public Comretvalues SaveTax([FromBody] Tax tx)
        {
            MenuLkUpCRUDOps mnu = new(appDflts);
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


                string Session = helper.GenerateSession(tx.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, tx.UserID.ToString(), appDflts.TimeOut.ToString());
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
                    cmrt = mnu.Tax_Save(tx);
                    cmrt.SessionId = tx.SessionId;
                }
                else
                {
                    cmrt = mnu.Tax_Save(tx);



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
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - SaveTax()", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + " - SaveTax()" };
            }
            return cmrt;
        }

        /// <summary>
        /// ADH -- 28/02/2022 -- Save SetUpTaxes info
        /// </summary>
        /// <param name="LstTxPng">TaxPercentage</param>
        /// <returns>
        /// Insert- Flag (Success/Fail)
        /// </returns>
        [Route("Menu/SvSetUpTaxes")]
        [HttpPost]
        public Comretvalues Sv_SetUpTaxes([FromBody] List<TaxPercentage> LstTxPng)
        {
            MenuOps mnuops = new(appDflts);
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


                string Session = helper.GenerateSession(LstTxPng.First().UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, LstTxPng.First().UserID.ToString(), appDflts.TimeOut.ToString());
                //string SessionChk = helper.SessionCheckWithFlag(LstTxPng.First().SessionId, LstTxPng.First().UserID.ToString(), appDflts.TimeOut.ToString());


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
                    cmrt = mnuops.SaveSetUpTaxes(LstTxPng);






                }
                else
                {
                    cmrt = mnuops.SaveSetUpTaxes(LstTxPng);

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
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - Sv_SetUpTaxes()", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + " - Sv_SetUpTaxes()" };
            }
            return cmrt;
        }

        /// <summary>
        /// ADH - 28/02/2022 - Get All SetUp Taxes Info
        /// </summary>
        /// <returns>
        /// List[TaxPercentage] - All tax value in list collection
        /// </returns>
        [Route("Menu/GtSetUpTaxes")]
        [HttpPost]
        public List<TaxPercentage> Gt_SetUpTaxes(TaxPercentage taxpercentage)
        {
            MenuOps mnuops = new(appDflts);
            helper_repository helper = new();
            List<TaxPercentage> LstTxPng = new();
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


                string Session = helper.GenerateSession(taxpercentage.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, taxpercentage.UserID.ToString(), appDflts.TimeOut.ToString());
                //string SessionChk = helper.SessionCheckWithFlag(taxpercentage.SessionId, taxpercentage.UserID.ToString(), appDflts.TimeOut.ToString());


                if (SessionChk.Contains("-5"))
                {
                    /// <summary>
                    /// session expired
                    /// </summary>
                    taxpercentage.ErrorDesc = SessionChk;
                    LstTxPng.Add(taxpercentage);
                }
                else if (SessionChk.Contains("-6"))
                {

                    /// <summary>
                    /// invalid session
                    /// </summary>
                    taxpercentage.ErrorDesc = SessionChk;
                    LstTxPng.Add(taxpercentage);
                }
                /// <summary>
                ///  if sessioncheckflag is false -- dont check for session validation and pass the old session object back again
                /// </summary>
                else if (SessionChk == "false")
                {
                    LstTxPng = mnuops.GetSetUpTaxes();


                    if (LstTxPng.Count > 0)
                    {

                        LstTxPng.First().SessionId = taxpercentage.SessionId;

                    }
                    else
                    {

                        LstTxPng.First().SessionId = taxpercentage.SessionId;


                    }

                }
                else
                {

                    LstTxPng = mnuops.GetSetUpTaxes();


                    if (LstTxPng.Count > 0)
                    {

                        string[] arrval = SessionChk.Split('|');
                        LstTxPng.First().SessionId = arrval[1];
                        //LstSalCatg.First().ErrorDesc = "0";
                    }
                    else
                    {
                        /// <summary>
                        ///  Pass the new generated session object
                        /// </summary>
                        string[] arrval = SessionChk.Split('|');
                        LstTxPng.First().SessionId = arrval[1];

                    }

                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - Gt_SetUpTaxes()", this.GetType().Name);
                LstTxPng = new List<TaxPercentage> { new TaxPercentage { ErrorDesc = helper_repository.strinternalerror + " - Gt_SetUpTaxes()" } };
            }
            return LstTxPng;
        }


        /// <summary>
        /// ADH - 28/02/2022 - get all tax percentages for all sales category
        /// </summary>
        /// <returns>
        /// List[SalesCategoryTaxes] - list of fresh data or existing data 
        /// </returns>
        [Route("Menu/GtSalesCategoryTaxPercentage")]
        [HttpPost]
        public List<SalesCategoryTaxes> Gt_SalesCategoryTaxPercentage(SalesCategoryTaxes slstaxes)
        {
            MenuOps mnuops = new(appDflts);
            helper_repository helper = new();
            List<SalesCategoryTaxes> LstTxPng = new();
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


                string Session = helper.GenerateSession(slstaxes.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, slstaxes.UserID.ToString(), appDflts.TimeOut.ToString());
                //string SessionChk = helper.SessionCheckWithFlag(slstaxes.SessionId, slstaxes.UserID.ToString(), appDflts.TimeOut.ToString());


                if (SessionChk.Contains("-5"))
                {
                    /// <summary>
                    /// session expired
                    /// </summary>
                    slstaxes.ErrorDesc = SessionChk;
                    LstTxPng.Add(slstaxes);
                }
                else if (SessionChk.Contains("-6"))
                {

                    /// <summary>
                    /// invalid session
                    /// </summary>
                    slstaxes.ErrorDesc = SessionChk;
                    LstTxPng.Add(slstaxes);
                }
                /// <summary>
                ///  if sessioncheckflag is false -- dont check for session validation and pass the old session object back again
                /// </summary>
                else if (SessionChk == "false")
                {
                    LstTxPng = mnuops.GetSalesCategoryTaxPercentage();


                    if (LstTxPng.Count > 0)
                    {

                        LstTxPng.First().SessionId = slstaxes.SessionId;
                    }
                    else
                    {

                        LstTxPng.First().SessionId = slstaxes.SessionId;
                    }

                }
                else
                {

                    LstTxPng = mnuops.GetSalesCategoryTaxPercentage();


                    if (LstTxPng.Count > 0)
                    {

                        string[] arrval = SessionChk.Split('|');
                        LstTxPng.First().SessionId = arrval[1];
                        //LstSalCatg.First().ErrorDesc = "0";
                    }
                    else
                    {
                        /// <summary>
                        ///  Pass the new generated session object
                        /// </summary>
                        string[] arrval = SessionChk.Split('|');
                        LstTxPng.First().SessionId = arrval[1];

                    }

                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - Gt_SalesCategoryTaxPercentage", this.GetType().Name);
                LstTxPng = new List<SalesCategoryTaxes> { new SalesCategoryTaxes { ErrorDesc = helper_repository.strinternalerror + " - Gt_SalesCategoryTaxPercentage" } };
            }
            return LstTxPng;
        }

        /// <summary>
        /// ADH - 28/02/2022 - save sales category tax details 
        /// </summary>
        /// <param name="LstSlsTx">List[SalesCategoryTaxes]</param>
        /// <returns>
        /// Comretvalues - Flag(Success - Fail)
        /// </returns>
        [Route("Menu/SvSalesCategoryTax")]
        [HttpPost]
        public Comretvalues Sv_SalesCategoryTax([FromBody] List<SalesCategoryTaxes> LstSlsTx)
        {
            MenuOps mnuops = new(appDflts);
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


                string Session = helper.GenerateSession(LstSlsTx.First().UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, LstSlsTx.First().UserID.ToString(), appDflts.TimeOut.ToString());
                //string SessionChk = helper.SessionCheckWithFlag(LstSlsTx.First().SessionId, LstSlsTx.First().UserID.ToString(), appDflts.TimeOut.ToString());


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
                    cmrt = mnuops.SalesCategoryTax_Save(LstSlsTx);
                }
                else
                {
                    cmrt = mnuops.SalesCategoryTax_Save(LstSlsTx);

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
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - Sv_SalesCategoryTax()", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + " - Sv_SalesCategoryTax()" };
            }
            return cmrt;
        }

        /// <summary>
        /// ADH - 28/02/2022 - get the tax calcuation values for each sales category
        /// </summary>
        /// <param name="tc"></param>
        /// <returns></returns>
        [Route("Menu/GtTaxCalcValuesForSalesCategory")]
        [HttpPost]
        public TaxCalc Gt_TaxCalcValuesForSalesCategory([FromBody] TaxCalc tc)
        {
            MenuOps mnuops = new(appDflts);
            TaxCalc taxCalc = new();
            helper_repository helper = new();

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


                string Session = helper.GenerateSession(tc.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, tc.UserID.ToString(), appDflts.TimeOut.ToString());
                //string SessionChk = helper.SessionCheckWithFlag(tc.SessionId, tc.UserID.ToString(), appDflts.TimeOut.ToString());

                if (SessionChk.Contains("-5"))
                {
                    /// <summary>
                    /// session expired
                    /// </summary>
                    taxCalc.ErrorDesc = SessionChk;
                }
                else if (SessionChk.Contains("-6"))
                {
                    /// <summary>
                    /// invalid session
                    /// </summary>

                    taxCalc.ErrorDesc = SessionChk;
                }

                /// <summary>
                ///  if sessioncheckflag is false -- dont check for session validation and pass the old session object back again
                /// </summary>

                else if (SessionChk == "false")
                {
                    taxCalc = mnuops.GetTaxCalcValuesForSalesCategory(tc);
                    taxCalc.SessionId = tc.SessionId;
                }
                else
                {
                    taxCalc = mnuops.GetTaxCalcValuesForSalesCategory(tc);



                    /// <summary>
                    ///  Pass the new generated session object
                    /// </summary>
                    string[] arrval = SessionChk.Split('|');
                    taxCalc.SessionId = arrval[1];
                }


            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - Gt_TaxCalcValuesForSalesCategory", this.GetType().Name);
                taxCalc.ErrorDesc = helper_repository.strinternalerror + " - Gt_TaxCalcValuesForSalesCategory()";
            }
            return taxCalc;
        }

        /// <summary>
        /// ADH - 28/02/2022 - Save Tax calc values
        /// </summary>
        /// <param name="tx">TaxCalc</param>
        /// <returns>
        /// Comretvalues - Success - Pass/Fail
        /// </returns>
        [Route("Menu/SvTaxValueForSlsCtgry")]
        [HttpPost]
        public Comretvalues Sv_TaxValueForSlsCtgry([FromBody] TaxCalc tx)
        {
            MenuOps mnuops = new(appDflts);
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


                string Session = helper.GenerateSession(tx.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, tx.UserID.ToString(), appDflts.TimeOut.ToString());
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
                    cmrt = mnuops.TaxValueForSlsCtgry_Save(tx);
                    cmrt.SessionId = tx.SessionId;
                }
                else
                {
                    cmrt = mnuops.TaxValueForSlsCtgry_Save(tx);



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
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - Sv_TaxValueForSlsCtgry()", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + " - Sv_TaxValueForSlsCtgry()" };
            }
            return cmrt;
        }

        /// <summary>
        /// SMR - 03/24/2022 - get the calculated taxes for selected salescategory along with base price 
        /// </summary>
        /// <param name="tc">TaxCalc</param>
        /// <returns>
        /// [TaxCalc] - calculated values for selected sales category
        /// </returns>
        [Route("Menu/CalculateTaxValues")]
        [HttpPost]
        public TaxCalc CalculateTaxValues([FromBody] TaxCalc tc)
        {
            MenuOps mnu = new(appDflts);
            helper_repository helper = new();
            TaxCalc tcv = new();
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
                string Session = helper.GenerateSession(tc.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, tc.UserID.ToString(), appDflts.TimeOut.ToString());
                //string SessionChk = helper.SessionCheckWithFlag(mn.SessionId, mn.UserID.ToString(), appDflts.TimeOut.ToString());

                if (SessionChk.Contains("-5"))
                {
                    /// <summary>
                    /// session expired
                    /// </summary>
                    tcv.ErrorDesc = SessionChk;
                }
                else if (SessionChk.Contains("-6"))
                {
                    /// <summary>
                    /// invalid session
                    /// </summary>

                    tcv.ErrorDesc = SessionChk;
                }

                /// <summary>
                ///  if sessioncheckflag is false -- dont check for session validation and pass the old session object back again
                /// </summary>

                else if (SessionChk == "false")
                {
                    tcv = mnu.SalesCategoryTaxValue_Calc(tc);
                    tcv.SessionId = tc.SessionId;
                }
                else
                {
                    tcv = mnu.SalesCategoryTaxValue_Calc(tc);
                    /// <summary>
                    ///  Pass the new generated session object
                    /// </summary>
                    string[] arrval = SessionChk.Split('|');
                    tcv.SessionId = arrval[1];
                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- CalculateTaxValues", this.GetType().Name);
                tcv = new TaxCalc { ErrorDesc = helper_repository.strinternalerror + "- CalculateTaxValues" };
            }
            return tcv;

        }

        /// <summary>
        /// SMR - 03/08/2022 - Save Menu, product details for menu
        /// </summary>
        /// <param name="mn">Menu</param>
        /// <returns>
        /// Comretvalues - Success(ID) - fail(-1/-3)
        /// </returns>
        [Route("Menu/SvMenu")]
        [HttpPost]
        public Comretvalues SvMenu([FromBody] Menu mn)
        {
            MenuOps mnu = new(appDflts);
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


                string Session = helper.GenerateSession(mn.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, mn.UserID.ToString(), appDflts.TimeOut.ToString());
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
                    cmrt = mnu.SaveMenuDetails(mn);
                    cmrt.SessionId = mn.SessionId;
                }
                else
                {
                    cmrt = mnu.SaveMenuDetails(mn);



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
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- SvMenu", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- SvMenu" };
            }
            return cmrt;
        }

        /// <summary>
        /// SMR - 03/08/2022 - Get All/Individaul Menu info with Associated products
        /// </summary>
        /// <param name="mn">Menu</param>
        /// <returns>
        /// [List<Menu>] - Menu info with Products
        /// </returns>
        [Route("Menu/GtPrdMenu")]
        [HttpPost]
        public List<Menu> GtPrdMenu([FromBody] Menu mn)
        {
            MenuOps mnuops = new(appDflts);
            helper_repository helper = new();
            List<Menu> LstMnu = new();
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


                string Session = helper.GenerateSession(mn.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, mn.UserID.ToString(), appDflts.TimeOut.ToString());
                //string SessionChk = helper.SessionCheckWithFlag(mn.SessionId, mn.UserID.ToString(), appDflts.TimeOut.ToString());


                if (SessionChk.Contains("-5"))
                {
                    /// <summary>
                    /// session expired
                    /// </summary>
                    mn.ErrorDesc = SessionChk;
                    LstMnu.Add(mn);
                }
                else if (SessionChk.Contains("-6"))
                {

                    /// <summary>
                    /// invalid session
                    /// </summary>
                    mn.ErrorDesc = SessionChk;
                    LstMnu.Add(mn);
                }
                /// <summary>
                ///  if sessioncheckflag is false -- dont check for session validation and pass the old session object back again
                /// </summary>
                else if (SessionChk == "false")
                {
                    LstMnu = mnuops.GetProductMenu(mn);


                    if (LstMnu.Count > 0)
                    {

                        LstMnu.First().SessionId = mn.SessionId;
                        //LstMnu.First().ErrorDesc = "0";
                    }
                    else
                    {

                        mn.SessionId = mn.SessionId;
                        //mn.ErrorDesc = "0";
                        LstMnu.Add(mn);
                    }

                }
                else
                {

                    LstMnu = mnuops.GetProductMenu(mn);


                    if (LstMnu.Count > 0)
                    {

                        string[] arrval = SessionChk.Split('|');
                        //LstMnu.First().SessionId = arrval[1];
                        //LstMnu.First().ErrorDesc = "0";
                    }
                    else
                    {
                        /// <summary>
                        ///  Pass the new generated session object
                        /// </summary>
                        string[] arrval = SessionChk.Split('|');
                        mn.SessionId = arrval[1];
                        //mn.SessionId = "0";
                        LstMnu.Add(mn);
                    }

                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GtPrdMenu()", this.GetType().Name);
                LstMnu = new List<Menu> { new Menu { ErrorDesc = helper_repository.strinternalerror + " - GtPrdMenu()" } };
            }
            return LstMnu;
        }


        /// <summary>
        /// SMR - 03/10/2022 - Save Menu, product details for bar menu
        /// GP - 04/24/2023 -  New method for SvBarMenu
        /// </summary>
        /// <param name="mn"></param>
        /// <returns>[Comretvalues] -  Gets successful or fail message when updated or inserted</returns>

        [Route("Menu/SvBarMenu")]
        [HttpPost]
        public Comretvalues SvBarMenu([FromBody] BarMenu mn)
        {
            MenuOps mnu = new(appDflts);
            helper_repository helper = new helper_repository();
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


                string Session = helper.GenerateSession(mn.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, mn.UserID.ToString(), appDflts.TimeOut.ToString());
                //string SessionChk = helper.SessionCheckWithFlag(mn.SessionId, mn.UserID.ToString(), appDflts.TimeOut.ToString());

                if (SessionChk.Contains("-5"))
                {
                    /// <summary>
                    /// session expired
                    /// </summary>
                    mn.ErrorDesc = SessionChk;
                }
                else if (SessionChk.Contains("-6"))
                {
                    /// <summary>
                    /// invalid session
                    /// </summary>

                    mn.ErrorDesc = SessionChk;
                }

                /// <summary>
                ///  if sessioncheckflag is false -- dont check for session validation and pass the old session object back again
                /// </summary>

                else if (SessionChk == "false")
                {
                    cmrt = mnu.SaveBarMenuDetails(mn);
                    mn.SessionId = mn.SessionId;
                }
                else
                {
                    cmrt = mnu.SaveBarMenuDetails(mn);



                    /// <summary>
                    ///  Pass the new generated session object
                    /// </summary>
                    string[] arrval = SessionChk.Split('|');
                    mn.SessionId = arrval[1];
                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- SvBarMenu()", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- SvBarMenu()" };
            }
            return cmrt;
        }

        /// <summary>
        /// SMR - 03/10/2022 - Get All/Individaul bar Menu info with Associated products and barmodel info
        /// </summary>
        /// <param name="mn">BarMenu</param>
        /// <returns>
        /// [List<Menu>] - bar Menu info with Products and barmodel info
        /// </returns>
        [Route("Menu/GtBarPrdMenu")]
        [HttpPost]
        public List<BarMenu> GtBarPrdMenu([FromBody] BarMenu mn)
        {
            MenuOps mnuops = new(appDflts);
            helper_repository helper = new();
            List<BarMenu> LstMnu = new();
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


                string Session = helper.GenerateSession(mn.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, mn.UserID.ToString(), appDflts.TimeOut.ToString());
                //string SessionChk = helper.SessionCheckWithFlag(mn.SessionId, mn.UserID.ToString(), appDflts.TimeOut.ToString());


                if (SessionChk.Contains("-5"))
                {
                    /// <summary>
                    /// session expired
                    /// </summary>
                    mn.ErrorDesc = SessionChk;
                    LstMnu.Add(mn);
                }
                else if (SessionChk.Contains("-6"))
                {

                    /// <summary>
                    /// invalid session
                    /// </summary>
                    mn.ErrorDesc = SessionChk;
                    LstMnu.Add(mn);
                }
                /// <summary>
                ///  if sessioncheckflag is false -- dont check for session validation and pass the old session object back again
                /// </summary>
                else if (SessionChk == "false")
                {
                    LstMnu = mnuops.GetBarMenuDetails(mn);


                    if (LstMnu.Count > 0)
                    {

                        LstMnu.First().SessionId = mn.SessionId;
                        //LstMnu.First().ErrorDesc = "0";
                    }
                    else
                    {

                        mn.SessionId = mn.SessionId;
                        //mn.ErrorDesc = "0";
                        LstMnu.Add(mn);
                    }

                }
                else
                {

                    LstMnu = mnuops.GetBarMenuDetails(mn);


                    if (LstMnu.Count > 0)
                    {

                        string[] arrval = SessionChk.Split('|');
                        //LstMnu.First().SessionId = arrval[1];
                        //LstMnu.First().ErrorDesc = "0";
                    }
                    else
                    {
                        /// <summary>
                        ///  Pass the new generated session object
                        /// </summary>
                        string[] arrval = SessionChk.Split('|');
                        mn.SessionId = arrval[1];
                        //mn.SessionId = "0";
                        LstMnu.Add(mn);
                    }

                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GtBarPrdMenu()", this.GetType().Name);
                LstMnu = new List<BarMenu> { new BarMenu { ErrorDesc = helper_repository.strinternalerror + " - GtBarPrdMenu()" } };
            }
            return LstMnu;
        }

        /// <summary>
        /// AP -- 14/03/2022 -- Get Menu Details By Barmodel ID 
        /// </summary>
        /// <returns>
        /// List[BarMenu] - Fail/success
        /// </returns>

        [Route("Menu/GtMenuByBarModelID")]
        [HttpPost]
        public List<BarMenu> Gt_MenuByBarModelID([FromBody] BarMenu brmu)
        {
            helper_repository helper = new();
            MenuOps mnuops = new(appDflts);
            List<BarMenu> LstMnu = new();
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


                string Session = helper.GenerateSession(brmu.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, brmu.UserID.ToString(), appDflts.TimeOut.ToString());
                //string SessionChk = helper.SessionCheckWithFlag(brmu.SessionId, brmu.UserID.ToString(), appDflts.TimeOut.ToString());


                if (SessionChk.Contains("-5"))
                {
                    /// <summary>
                    /// session expired
                    /// </summary>
                    brmu.ErrorDesc = SessionChk;
                    LstMnu.Add(brmu);
                }
                else if (SessionChk.Contains("-6"))
                {

                    /// <summary>
                    /// invalid session
                    /// </summary>
                    brmu.ErrorDesc = SessionChk;
                    LstMnu.Add(brmu);
                }
                /// <summary>
                ///  if sessioncheckflag is false -- dont check for session validation and pass the old session object back again
                /// </summary>
                else if (SessionChk == "false")
                {
                    LstMnu = mnuops.Get_MenuByBarModelID(brmu);


                    if (LstMnu.Count > 0)
                    {

                        LstMnu.First().SessionId = brmu.SessionId;
                        //LstMnu.First().ErrorDesc = "0";
                    }
                    else
                    {

                        brmu.SessionId = brmu.SessionId;
                        //brmu.ErrorDesc = "0";
                        LstMnu.Add(brmu);
                    }

                }
                else
                {

                    LstMnu = mnuops.Get_MenuByBarModelID(brmu);


                    if (LstMnu.Count > 0)
                    {

                        string[] arrval = SessionChk.Split('|');
                        LstMnu.First().SessionId = arrval[1];
                        //LstMnu.First().ErrorDesc = "0";
                    }
                    else
                    {
                        /// <summary>
                        ///  Pass the new generated session object
                        /// </summary>
                        string[] arrval = SessionChk.Split('|');
                        brmu.SessionId = arrval[1];
                        //brmu.SessionId = "0";
                        LstMnu.Add(brmu);
                    }

                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - Gt_StockingDtls()", this.GetType().Name);
                brmu.ErrorDesc = helper_repository.strinternalerror + " - Sv_Stockng()";
                LstMnu.Add(brmu);
            }
            return LstMnu;
        }

        /// <summary>
        /// ADH - 14/03/2022 - Copy BarMenu for Old BarMenuID
        /// </summary>
        /// <param name="brmu">BarMenu</param>
        /// <returns>
        /// Comretvalues - Success(ID) - fail(-1/-3)
        /// </returns>
        [Route("Menu/CpyBrMnu")]
        [HttpPost]
        public Comretvalues CpyBrMnu([FromBody] BarMenu brmu)
        {
            MenuOps mnu = new(appDflts);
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


                string Session = helper.GenerateSession(brmu.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, brmu.UserID.ToString(), appDflts.TimeOut.ToString());
                //string SessionChk = helper.SessionCheckWithFlag(brmu.SessionId, brmu.UserID.ToString(), appDflts.TimeOut.ToString());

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
                    cmrt = mnu.CopyBarMenu(brmu);
                    cmrt.SessionId = brmu.SessionId;
                }
                else
                {
                    cmrt = mnu.CopyBarMenu(brmu);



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
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- CpyBrMnu", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- CpyBrMnu" };
            }
            return cmrt;
        }


        /// <summary>
        /// GP - 05/15/2023 - Updates product quantity and Save Product Reference 
        /// KRTK - 12/26/2023 - Modified catch block error desc
        /// </summary>
        /// <param name="Lst_MenuDetails"></param>
        /// <returns>
        /// [Comretvalues] -  Gets successful or fail message when updated or inserted
        /// </returns>
        [Route("Menu/Sv_ProRefQuantity")]
        [HttpPost]
        public Comretvalues Sv_ProRefQuantity([FromBody] List<MenuDetails> Lst_MenuDetails)
        {
            MenuOps mnu = new(appDflts);
            helper_repository helper = new();
            Comretvalues cmrt = new();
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


                string Session = helper.GenerateSession(Lst_MenuDetails.First().UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, Lst_MenuDetails.First().UserID.ToString(), appDflts.TimeOut.ToString());
                //string SessionChk = helper.SessionCheckWithFlag(LstSlsTx.First().SessionId, LstSlsTx.First().UserID.ToString(), appDflts.TimeOut.ToString());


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
                    cmrt = mnu.Sv_ProRefQuantity(Lst_MenuDetails);
                    cmrt.SessionId = Lst_MenuDetails.First().SessionId;
                }
                else
                {
                    cmrt = mnu.Sv_ProRefQuantity(Lst_MenuDetails);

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
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- Sv_ProRefQuantity", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- Sv_ProRefQuantity" };
            }
            return cmrt;
        }

        /// <summary>
        /// GP - 05/15/2023 - Gets Product details and latest Reference
        /// </summary>
        /// <param name="menuDetails"></param>
        /// <returns>
        /// [List<MenuDetails>] - Gets LstMenuDetails of Product details info if data present else single object with ErrorDesc in list
        /// </returns>
        [Route("Menu/Get_AllProRefQuantity")]
        [HttpPost]
        public List<MenuDetails> Get_AllProRefQuantity([FromBody] MenuDetails menuDetails)
        {

            MenuOps mnu = new(appDflts);
            helper_repository helper = new();
            List<MenuDetails> LstMenuDetails = new();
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


                string Session = helper.GenerateSession(menuDetails.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, menuDetails.UserID.ToString(), appDflts.TimeOut.ToString());
                //string SessionChk = helper.SessionCheckWithFlag(rmcommodel.SessionId, rmcommodel.UserID.ToString(), appDflts.TimeOut.ToString());


                if (SessionChk.Contains("-5"))
                {
                    /// <summary>
                    /// session expired
                    /// </summary>
                    menuDetails.ErrorDesc = SessionChk;
                    LstMenuDetails.Add(menuDetails);
                }
                else if (SessionChk.Contains("-6"))
                {

                    /// <summary>
                    /// invalid session
                    /// </summary>
                    menuDetails.ErrorDesc = SessionChk;
                    LstMenuDetails.Add(menuDetails);
                }
                /// <summary>
                ///  if sessioncheckflag is false -- dont check for session validation and pass the old session object back again
                /// </summary>
                else if (SessionChk == "false")
                {
                    LstMenuDetails = mnu.Get_ProRefQuantity();


                    if (LstMenuDetails.Count > 0)
                    {

                        LstMenuDetails.First().SessionId = menuDetails.SessionId;
                        //LstUP.First().ErrorDesc = "0";
                    }
                    else
                    {

                        LstMenuDetails.First().SessionId = menuDetails.SessionId;
                        //up.ErrorDesc = "0";
                        LstMenuDetails.Add(menuDetails);
                    }

                }
                else
                {

                    LstMenuDetails = mnu.Get_ProRefQuantity();


                    if (LstMenuDetails.Count > 0)
                    {

                        string[] arrval = SessionChk.Split('|');
                        LstMenuDetails.First().SessionId = arrval[1];
                        //LstUP.First().ErrorDesc = "0";
                    }
                    else
                    {
                        /// <summary>
                        ///  Pass the new generated session object
                        /// </summary>
                        string[] arrval = SessionChk.Split('|');
                        LstMenuDetails.First().SessionId = arrval[1];


                    }

                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- Get_ProRefQuantity", this.GetType().Name);
                LstMenuDetails = new List<MenuDetails> { new MenuDetails { ErrorDesc = helper_repository.strinternalerror + "- Get_ProRefQuantity" } };
            }
            return LstMenuDetails;
        }

        /// <summary>
        /// GP - 06/07/2023 - Updates Inspect mode in roombarinventorylocation of roomid and list of products.
        /// </summary>
        /// <param name="roomBarInventory_Inspect"></param>
        /// <returns></returns>
        [Route("Menu/RmInvInspctModeUpdt")]
        [HttpPost]
        public Comretvalues RmInvInspctModeUpdt([FromBody] RoomBarInventory_Inspect roomBarInventory_Inspect)
        {
            MenuOps mnu = new(appDflts);
            helper_repository helper = new();
            Comretvalues cmrt = new();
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


                string Session = helper.GenerateSession(roomBarInventory_Inspect.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, roomBarInventory_Inspect.UserID.ToString(), appDflts.TimeOut.ToString());
                //string SessionChk = helper.SessionCheckWithFlag(LstSlsTx.First().SessionId, LstSlsTx.First().UserID.ToString(), appDflts.TimeOut.ToString());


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
                    //SMR - 09/22/2025
                    //MS-1201 Print Room Numbers for Inspect Mode, Confirm Refills and Scheduled bar Events
                    //Logging the datawhile saving Inspect data
                    helper_repository.WriteToFile($"{DateTime.Now} Postdata for Save Inspect Mode is {JsonConvert.SerializeObject(roomBarInventory_Inspect)}", appDflts.POSTDATAPATH, appDflts.LOGFILESIZEMB);
                   // cmrt = mnu.UpdateInspectMode(roomBarInventory_Inspect);
                    cmrt = mnu.UpdtInspectMode(roomBarInventory_Inspect); //Kokila - 12/04/2025- Added to call UpdtInspectMode method
                    cmrt.SessionId = roomBarInventory_Inspect.SessionId;
                }
                else
                {
                    //SMR - 09/22/2025
                    //MS-1201 Print Room Numbers for Inspect Mode, Confirm Refills and Scheduled bar Events
                    //Logging the datawhile saving Inspect data
                    helper_repository.WriteToFile($"{DateTime.Now} Postdata for Save Inspect Mode is {JsonConvert.SerializeObject(roomBarInventory_Inspect)}", appDflts.POSTDATAPATH, appDflts.LOGFILESIZEMB);
                   // cmrt = mnu.UpdateInspectMode(roomBarInventory_Inspect);
                    cmrt = mnu.UpdtInspectMode(roomBarInventory_Inspect); //Kokila - 12/04/2025-Added to call UpdtInspectMode method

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
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- RmInvInspctModeUpdt", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- RmInvInspctModeUpdt" };
            }
            return cmrt;
        }

        /// <summary>
        /// SMR - 10/31/2023 - Clear all the inspect mode flags
        /// KRTK - 12/31/2024 - Made changes to deal with selected rooms
        /// </summary>
        /// <param name="roomBarInventory_Inspect"></param>
        /// <returns></returns>
        [Route("Menu/ClrInspctMde")]
        [HttpPost]
        public Comretvalues ClrInspctMde([FromBody] RoomBarInventory_Inspect roomBarInventory_Inspect)
        {
            MenuOps mnu = new(appDflts);
            helper_repository helper = new();
            Comretvalues cmrt = new();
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


                string Session = helper.GenerateSession(roomBarInventory_Inspect.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, roomBarInventory_Inspect.UserID.ToString(), appDflts.TimeOut.ToString());
                //string SessionChk = helper.SessionCheckWithFlag(LstSlsTx.First().SessionId, LstSlsTx.First().UserID.ToString(), appDflts.TimeOut.ToString());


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
                    //SMR - 09/22/2025
                    //MS-1201 Print Room Numbers for Inspect Mode, Confirm Refills and Scheduled bar Events
                    //Logging the data while clearing Inspect data
                    helper_repository.WriteToFile($"{DateTime.Now} Postdata for Clear Inspect Mode is {JsonConvert.SerializeObject(roomBarInventory_Inspect)}", appDflts.POSTDATAPATH, appDflts.LOGFILESIZEMB);
                    cmrt = mnu.ClearInspectModeData(roomBarInventory_Inspect);
                    cmrt.SessionId = roomBarInventory_Inspect.SessionId;
                }
                else
                {
                    //SMR - 09/22/2025
                    //MS-1201 Print Room Numbers for Inspect Mode, Confirm Refills and Scheduled bar Events
                    //Logging the data while clearing Inspect data
                    helper_repository.WriteToFile($"{DateTime.Now} Postdata for Clear Inspect Mode is {JsonConvert.SerializeObject(roomBarInventory_Inspect)}", appDflts.POSTDATAPATH, appDflts.LOGFILESIZEMB);
                    cmrt = mnu.ClearInspectModeData(roomBarInventory_Inspect);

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
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- ClrInspctMde", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- ClrInspctMde" };
            }
            return cmrt;
        }

        /// <summary>
        /// ADH - 04/03/2024 - Deletes barmenu details based on barmenuid
        /// </summary>
        /// <param name="brm">BarMenu<param>
        /// <returns>
        /// Comretvalues -- Affected Row ID
        /// </returns>
        [Route("Menu/Barmenu_Dlt")]
        [HttpPost]
        public Comretvalues Brmnu_Del([FromBody] BarMenu brm)
        {
            MenuOps mnu = new(appDflts);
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


                string Session = helper.GenerateSession(brm.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, brm.UserID.ToString(), appDflts.TimeOut.ToString());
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
                    cmrt = mnu.Barmenu_DelDtls(brm);
                    cmrt.SessionId = brm.SessionId;
                }
                else
                {
                    cmrt = mnu.Barmenu_DelDtls(brm);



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
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - Brmnu_Del()", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + " - Brmnu_Del()" };
            }
            return cmrt;
        }

        /// <summary>
        /// ADH - 07/20/2024 - Deletes product from product template
        /// </summary>
        /// <param name="brm">MenuDetails<param>
        /// <returns>
        /// Comretvalues -- Affected Row ID
        /// </returns>
        [Route("Menu/PrdFromPrdTmpl_Del")]
        [HttpPost]
        public Comretvalues Prd_DeletefromPrdTmplte([FromBody] MenuDetails brm)
        {
            MenuOps mnu = new(appDflts);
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


                string Session = helper.GenerateSession(brm.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, brm.UserID.ToString(), appDflts.TimeOut.ToString());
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
                    cmrt = mnu.Prd_Tmp_Prd_Dlt(brm);
                    cmrt.SessionId = brm.SessionId;
                }
                else
                {
                    cmrt = mnu.Prd_Tmp_Prd_Dlt(brm);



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
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - Prd_DeletefromPrdTmplte()", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + " - Prd_DeletefromPrdTmplte()" };
            }
            return cmrt;
        }

    }


}
