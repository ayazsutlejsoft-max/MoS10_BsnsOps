using MenuBsnsOps;
using NTPS5.BsnsOps.DelBsnRule;
using NTPS5.BsnsOps.Model.Events;

namespace NTPS5.Controllers
{
    public class BsnsRuleController : Controller
    {
        private ApplicationDefaults appDflts;
        public helper_repository helper = new();
        public BsnsRuleController(IOptions<ApplicationDefaults> ApplicationDefaults)
        {
            appDflts = new ApplicationDefaults();
            appDflts = ApplicationDefaults.Value;
        }

        /// <summary>
        /// RD -- 12/05/2024 -- Delete Room Set
        /// </summary>
        /// <param name="rmst">DlRoomeSt</param>
        /// <returns>
        /// [Comretvalues] - Flag (Success/Fail)
        /// </returns>
        [Route("BsnsRule/DltRoomSet")]
        [HttpPost]
        public Comretvalues DlRoomSt([FromBody] RoomSet rmst)
        {
            DelBsnsRule delbsnsops = new(appDflts);
            Comretvalues cmrt = new();

            try
            {
                /// <summary>
                /// Before doing any operation check for session expires or not
                /// 1 - session check flag should be true for this operation. if flag is true then check for session validation otherwise just skip the session validation step.
                /// 2 - if session does not expire then generate a new one and pass to front end.
                /// 3 - if expires then doesnot aliow to do any operation and log out.
                /// 4 - if wrong session passed then Check and pass invalid session.
                /// </summary>
                /// <returns>
                /// [Comretvalues] - Flag (Success/Fail) for Session
                /// </returns>


                string Session = helper.GenerateSession(rmst.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, rmst.UserID.ToString(), appDflts.TimeOut.ToString());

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
                    cmrt = delbsnsops.DeleteRoomSet(rmst.RoomSetID);
                    cmrt.SessionId = rmst.SessionId;
                }
                else
                {
                    cmrt = delbsnsops.DeleteRoomSet(rmst.RoomSetID);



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
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - DlRoomSt()", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- DlRoomSt()" };
            }
            return cmrt;
        }


        /// <summary>
        /// RD -- 12/05/2024 -- Delete User Privielege
        /// </summary>
        /// <param name="roles">DlUsrPrvlg</param>
        /// <returns>
        /// [Comretvalues] - Flag (Success/Fail)
        /// </returns>
        [Route("BsnsRule/DltUsrPrvlg")]
        [HttpPost]
        public Comretvalues DlUsrPrvlg([FromBody] Roles roles)
        {
            DelBsnsRule delbsnsops = new(appDflts);
            Comretvalues cmrt = new();

            try
            {
                /// <summary>
                /// Before doing any operation check for session expires or not
                /// 1 - session check flag should be true for this operation. if flag is true then check for session validation otherwise just skip the session validation step.
                /// 2 - if session does not expire then generate a new one and pass to front end.
                /// 3 - if expires then doesnot aliow to do any operation and log out.
                /// 4 - if wrong session passed then Check and pass invalid session.
                /// </summary>
                /// <returns>
                /// [Comretvalues] - Flag (Success/Fail) for Session
                /// </returns>


                string Session = helper.GenerateSession(roles.RoleId.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, roles.RoleId.ToString(), appDflts.TimeOut.ToString());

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
                    cmrt = delbsnsops.DeleteRolePrvlg(roles.RoleId);
                    cmrt.SessionId = roles.SessionId;
                }
                else
                {
                    cmrt = delbsnsops.DeleteRolePrvlg(roles.RoleId);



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
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - DltUsrPrvlg()", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- DltUsrPrvlg()" };
            }
            return cmrt;
        }


        /// <summary>
        /// RD -- 12/05/2024 -- Delete Room 
        /// KRTK -- 07/28/2025 -- Passing User Id to the method
        /// </summary>
        /// <param name="rm">DlRoomeSt</param>
        /// <returns>
        /// [Comretvalues] - Flag (Success/Fail)
        /// </returns>
        [Route("BsnsRule/DltRoom")]
        [HttpPost]
        public Comretvalues DlRoom([FromBody] Room rm)
        {
            DelBsnsRule delbsnsops = new(appDflts);
            Comretvalues cmrt = new();

            try
            {
                /// <summary>
                /// Before doing any operation check for session expires or not
                /// 1 - session check flag should be true for this operation. if flag is true then check for session validation otherwise just skip the session validation step.
                /// 2 - if session does not expire then generate a new one and pass to front end.
                /// 3 - if expires then doesnot aliow to do any operation and log out.
                /// 4 - if wrong session passed then Check and pass invalid session.
                /// </summary>
                /// <returns>
                /// [Comretvalues] - Flag (Success/Fail) for Session
                /// </returns>


                string Session = helper.GenerateSession(rm.RoomId.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, rm.RoomId.ToString(), appDflts.TimeOut.ToString());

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
                    cmrt = delbsnsops.DeleteRoom(rm.RoomId, rm.UserID);
                    cmrt.SessionId = rm.SessionId;
                }
                else
                {
                    cmrt = delbsnsops.DeleteRoom(rm.RoomId, rm.UserID);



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
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - DlRoom()", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- DlRoom()" };
            }
            return cmrt;
        }



        /// <summary>
        /// RD -- 12/05/2024 -- Delete User
        /// </summary>
        /// <param name="usr">DltUser</param>
        /// <returns>
        /// [Comretvalues] - Flag (Success/Fail)
        /// </returns>
        [Route("BsnsRule/DltUser")]
        [HttpPost]
        public Comretvalues DlUser([FromBody] Users usr)
        {
            DelBsnsRule delbsnsops = new(appDflts);
            Comretvalues cmrt = new();

            try
            {
                /// <summary>
                /// Before doing any operation check for session expires or not
                /// 1 - session check flag should be true for this operation. if flag is true then check for session validation otherwise just skip the session validation step.
                /// 2 - if session does not expire then generate a new one and pass to front end.
                /// 3 - if expires then doesnot aliow to do any operation and log out.
                /// 4 - if wrong session passed then Check and pass invalid session.
                /// </summary>
                /// <returns>
                /// [Comretvalues] - Flag (Success/Fail) for Session
                /// </returns>


                string Session = helper.GenerateSession(usr.lggdInUserId.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, usr.lggdInUserId.ToString(), appDflts.TimeOut.ToString());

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
                    cmrt = delbsnsops.DeleteUser(usr.UserID);
                    cmrt.SessionId = usr.SessionId;
                }
                else
                {
                    cmrt = delbsnsops.DeleteUser(usr.UserID);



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
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - DlUser()", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- DlUser()" };
            }
            return cmrt;
        }


        /// <summary>
        /// RD -- 12/05/2024 -- Delete Bar Model
        /// RD -- 07/28/2025 -- Passing BarMdl to the method
        /// </summary>
        /// <param name="brmdl">DltBarMdl</param>
        /// <returns>
        /// [Comretvalues] - Flag (Success/Fail)
        /// </returns>
        [Route("BsnsRule/DltBarMdl")]
        [HttpPost]
        public Comretvalues DlBarMdl([FromBody] BarModel brmdl)
        {
            DelBsnsRule delbsnsops = new(appDflts);
            Comretvalues cmrt = new();

            try
            {
                /// <summary>
                /// Before doing any operation check for session expires or not
                /// 1 - session check flag should be true for this operation. if flag is true then check for session validation otherwise just skip the session validation step.
                /// 2 - if session does not expire then generate a new one and pass to front end.
                /// 3 - if expires then doesnot aliow to do any operation and log out.
                /// 4 - if wrong session passed then Check and pass invalid session.
                /// </summary>
                /// <returns>
                /// [Comretvalues] - Flag (Success/Fail) for Session
                /// </returns>


                string Session = helper.GenerateSession(brmdl.BarModelID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, brmdl.BarModelID.ToString(), appDflts.TimeOut.ToString());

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
                    cmrt = delbsnsops.DeleteBarModel(brmdl.BarModelID);
                    cmrt.SessionId = brmdl.SessionId;
                }
                else
                {
                    cmrt = delbsnsops.DeleteBarModel(brmdl.BarModelID);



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
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - DlBarMdl()", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- DlBarMdl()" };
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
        [Route("BsnsRule/Barmenu_Dlt")]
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
        /// RD -- 14/05/2024 -- Delete Bar Model
        /// </summary>
        /// <param name="prdct">DlPrd</param>
        /// <returns>
        /// [Comretvalues] - Flag (Success/Fail)
        /// </returns>
        [Route("BsnsRule/DltPrd")]
        [HttpPost]
        public Comretvalues DlPrd([FromBody] Product prdct)
        {
            DelBsnsRule delbsnsops = new(appDflts);
            Comretvalues cmrt = new();

            try
            {
                /// <summary>
                /// Before doing any operation check for session expires or not
                /// 1 - session check flag should be true for this operation. if flag is true then check for session validation otherwise just skip the session validation step.
                /// 2 - if session does not expire then generate a new one and pass to front end.
                /// 3 - if expires then doesnot aliow to do any operation and log out.
                /// 4 - if wrong session passed then Check and pass invalid session.
                /// </summary>
                /// <returns>
                /// [Comretvalues] - Flag (Success/Fail) for Session
                /// </returns>


                string Session = helper.GenerateSession(prdct.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, prdct.UserID.ToString(), appDflts.TimeOut.ToString());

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
                    cmrt = delbsnsops.DeleteProd(prdct.PrdId);
                    cmrt.SessionId = prdct.SessionId;
                }
                else
                {
                    cmrt = delbsnsops.DeleteProd(prdct.PrdId);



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
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - DlPrd()", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- DlPrd()" };
            }
            return cmrt;
        }


        /// <summary>
        /// RD -- 14/05/2024 -- Delete Bar Model
        /// </summary>
        /// <param name="prdctgry">DlPrdCat</param>
        /// <returns>
        /// [Comretvalues] - Flag (Success/Fail)
        /// </returns>
        [Route("BsnsRule/DltPrdCat")]
        [HttpPost]
        public Comretvalues DlPrdCat([FromBody] ProductCategory prdctgry)
        {
            DelBsnsRule delbsnsops = new(appDflts);
            Comretvalues cmrt = new();

            try
            {
                /// <summary>
                /// Before doing any operation check for session expires or not
                /// 1 - session check flag should be true for this operation. if flag is true then check for session validation otherwise just skip the session validation step.
                /// 2 - if session does not expire then generate a new one and pass to front end.
                /// 3 - if expires then doesnot aliow to do any operation and log out.
                /// 4 - if wrong session passed then Check and pass invalid session.
                /// </summary>
                /// <returns>
                /// [Comretvalues] - Flag (Success/Fail) for Session
                /// </returns>


                string Session = helper.GenerateSession(prdctgry.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, prdctgry.UserID.ToString(), appDflts.TimeOut.ToString());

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
                    cmrt = delbsnsops.DeleteProdCat(prdctgry.ProductCategoryID);
                    cmrt.SessionId = prdctgry.SessionId;
                }
                else
                {
                    cmrt = delbsnsops.DeleteProdCat(prdctgry.ProductCategoryID);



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
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - DlPrdCat()", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- DlPrdCat()" };
            }
            return cmrt;
        }


        /// <summary>
        /// RD -- 14/05/2024 -- Delete Sales Category
        /// </summary>
        /// <param name="slsctgy">DltSalesCat</param>
        /// <returns>
        /// [Comretvalues] - Flag (Success/Fail)
        /// </returns>
        [Route("BsnsRule/DltSalesCat")]
        [HttpPost]
        public Comretvalues DlSalesCat([FromBody] SalesCategory slsctgy)
        {
            DelBsnsRule delbsnsops = new(appDflts);
            Comretvalues cmrt = new();

            try
            {
                /// <summary>
                /// Before doing any operation check for session expires or not
                /// 1 - session check flag should be true for this operation. if flag is true then check for session validation otherwise just skip the session validation step.
                /// 2 - if session does not expire then generate a new one and pass to front end.
                /// 3 - if expires then doesnot aliow to do any operation and log out.
                /// 4 - if wrong session passed then Check and pass invalid session.
                /// </summary>
                /// <returns>
                /// [Comretvalues] - Flag (Success/Fail) for Session
                /// </returns>


                string Session = helper.GenerateSession(slsctgy.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, slsctgy.UserID.ToString(), appDflts.TimeOut.ToString());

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
                    cmrt = delbsnsops.DeleteSalesCat(slsctgy.SalesCategoryID);
                    cmrt.SessionId = slsctgy.SessionId;
                }
                else
                {
                    cmrt = delbsnsops.DeleteSalesCat(slsctgy.SalesCategoryID);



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
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - DlSalesCat()", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- DlSalesCat()" };
            }
            return cmrt;
        }


        /// <summary>
        /// RD -- 14/05/2024 -- Delete Menu
        /// </summary>
        /// <param name="mnu">DlMenu</param>
        /// <returns>
        /// [Comretvalues] - Flag (Success/Fail)
        /// </returns>
        [Route("BsnsRule/DltMenu")]
        [HttpPost]
        public Comretvalues DlMenu([FromBody] Menu mnu)
        {
            DelBsnsRule delbsnsops = new(appDflts);
            Comretvalues cmrt = new();

            try
            {
                /// <summary>
                /// Before doing any operation check for session expires or not
                /// 1 - session check flag should be true for this operation. if flag is true then check for session validation otherwise just skip the session validation step.
                /// 2 - if session does not expire then generate a new one and pass to front end.
                /// 3 - if expires then doesnot aliow to do any operation and log out.
                /// 4 - if wrong session passed then Check and pass invalid session.
                /// </summary>
                /// <returns>
                /// [Comretvalues] - Flag (Success/Fail) for Session
                /// </returns>


                string Session = helper.GenerateSession(mnu.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, mnu.UserID.ToString(), appDflts.TimeOut.ToString());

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
                    cmrt = delbsnsops.Delete_Menu(mnu.MenuID);
                    cmrt.SessionId = mnu.SessionId;
                }
                else
                {
                    cmrt = delbsnsops.Delete_Menu(mnu.MenuID);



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
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - DlMenu()", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- DlMenu()" };
            }
            return cmrt;
        }

        /// <summary>
        /// RD -- 21/05/2024 -- Delete Bar
        /// </summary>
        /// <param name="mnu">DltBar</param>
        /// <returns>
        /// [Comretvalues] - Flag (Success/Fail)
        /// </returns>
        [Route("BsnsRule/DltBar")]
        [HttpPost]
        public Comretvalues DlBar([FromBody] Bar Barmdl)
        {
            DelBsnsRule delbsnsops = new(appDflts);
            Comretvalues cmrt = new();

            try
            {
                /// <summary>
                /// Before doing any operation check for session expires or not
                /// 1 - session check flag should be true for this operation. if flag is true then check for session validation otherwise just skip the session validation step.
                /// 2 - if session does not expire then generate a new one and pass to front end.
                /// 3 - if expires then doesnot aliow to do any operation and log out.
                /// 4 - if wrong session passed then Check and pass invalid session.
                /// </summary>
                /// <returns>
                /// [Comretvalues] - Flag (Success/Fail) for Session
                /// </returns>


                string Session = helper.GenerateSession(Barmdl.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, Barmdl.UserID.ToString(), appDflts.TimeOut.ToString());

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
                    cmrt = delbsnsops.Delete_Bar(Barmdl);
                    cmrt.SessionId = Barmdl.SessionId;
                }
                else
                {
                    cmrt = delbsnsops.Delete_Bar(Barmdl);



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
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - DlBar()", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- DlBar()" };
            }
            return cmrt;
        }

        /// <summary>
        /// RD -- 21/05/2024 -- Delete Bar
        /// </summary>
        /// <param name="mnu">DltBar</param>
        /// <returns>
        /// [Comretvalues] - Flag (Success/Fail)
        /// </returns>
        [Route("BsnsRule/DltAtRpt")]
        [HttpPost]
        public Comretvalues DlAutoRpt([FromBody] Auto_Rprts Atrpt)
        {
            DelBsnsRule delbsnsops = new(appDflts);
            Comretvalues cmrt = new();

            try
            {
                /// <summary>
                /// Before doing any operation check for session expires or not
                /// 1 - session check flag should be true for this operation. if flag is true then check for session validation otherwise just skip the session validation step.
                /// 2 - if session does not expire then generate a new one and pass to front end.
                /// 3 - if expires then doesnot aliow to do any operation and log out.
                /// 4 - if wrong session passed then Check and pass invalid session.
                /// </summary>
                /// <returns>
                /// [Comretvalues] - Flag (Success/Fail) for Session
                /// </returns>


                string Session = helper.GenerateSession(Atrpt.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, Atrpt.UserID.ToString(), appDflts.TimeOut.ToString());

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
                    cmrt = delbsnsops.Delete_AutomatedRpt(Atrpt.auto_rprtsID);
                    cmrt.SessionId = Atrpt.SessionId;
                }
                else
                {
                    cmrt = delbsnsops.Delete_AutomatedRpt(Atrpt.auto_rprtsID);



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
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - DlAutoRpt()", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- DlAutoRpt()" };
            }
            return cmrt;
        }

    }
}
