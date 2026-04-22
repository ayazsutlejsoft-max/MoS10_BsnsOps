
using UserBsnsOps;

namespace NTPS5.Controllers
{
    public class UserController : Controller
    {
        private ApplicationDefaults appDflts;
        helper_repository helper = new();
        /// <summary>
        /// Pick Config setting from appsettings.json
        /// </summary>
        /// <param name="ApplicationDefaults"></param>
        public UserController(IOptions<ApplicationDefaults> ApplicationDefaults)
        {
            appDflts = new ApplicationDefaults();
            appDflts = ApplicationDefaults.Value;
        }

        /// <summary>
        /// SMR -- 16/02/2022 -- User Login Api
        /// </summary>
        /// <param name="UsrObj">Users</param>
        /// <returns>
        /// [Users] - User Details
        /// </returns>
        [Route("User/UserLogin")]
        [HttpPost]
        public Users UserLogin([FromBody] Users UsrObj)
        {
            UserOps us = new(appDflts);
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


                string Session = helper.GenerateSession(UsrObj.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, UsrObj.UserID.ToString(), appDflts.TimeOut.ToString());
                //string SessionChk = helper.SessionCheckWithFlag(UsrObj.SessionId, UsrObj.UserID.ToString(), appDflts.TimeOut.ToString());

                if (SessionChk.Contains("-5"))
                {
                    /// <summary>
                    /// session expired
                    /// </summary>
                    UsrObj.ErrorDesc = SessionChk;
                }
                else if (SessionChk.Contains("-6"))
                {
                    /// <summary>
                    /// invalid session
                    /// </summary>

                    UsrObj.ErrorDesc = SessionChk;
                }

                /// <summary>
                ///  if sessioncheckflag is false -- dont check for session validation and pass the old session object back again
                /// </summary>

                else if (SessionChk == "false")
                {
                    UsrObj = us.User_Login(UsrObj);
                    string[] arrval = SessionChk.Split('|');
                    UsrObj.SessionId = arrval[1];
                }
                else
                {
                    UsrObj = us.User_Login(UsrObj);



                    /// <summary>
                    ///  Pass the new generated session object
                    /// </summary>
                    string[] arrval = SessionChk.Split('|');
                    UsrObj.SessionId = arrval[1];
                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - UserLogin()", this.GetType().Name);
                UsrObj.ErrorDesc = helper_repository.strinternalerror + " - UserLogin()";
            }
            return UsrObj;

        }

        /// <summary>
        /// SMR -- 16/02/2022 -- User Login Api
        /// </summary>
        /// <param name="UsrObj">Users</param>
        /// <returns>
        /// [Users] - User Details
        /// </returns>
        [Route("User/UserLogin_108")]
        [HttpPost]
        public CipherMaster UserLogin([FromBody] CipherMaster master)
        {
            UserOps us = new(appDflts);
            Users UsrObj = new();
            helper_security_layer<Users> maseterClass = new helper_security_layer<Users>();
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

                // Data Decryption 
              
                UsrObj = maseterClass.Security_Layer_DataDecryption(master);



                string Session = helper.GenerateSession(UsrObj.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, UsrObj.UserID.ToString(), appDflts.TimeOut.ToString());
                //string SessionChk = helper.SessionCheckWithFlag(UsrObj.SessionId, UsrObj.UserID.ToString(), appDflts.TimeOut.ToString());

                if (SessionChk.Contains("-5"))
                {
                    /// <summary>
                    /// session expired
                    /// </summary>
                    UsrObj.ErrorDesc = SessionChk;
                }
                else if (SessionChk.Contains("-6"))
                {
                    /// <summary>
                    /// invalid session
                    /// </summary>

                    UsrObj.ErrorDesc = SessionChk;
                }

                /// <summary>
                ///  if sessioncheckflag is false -- dont check for session validation and pass the old session object back again
                /// </summary>

                else if (SessionChk == "false")
                {
                    UsrObj = us.User_Login(UsrObj);
                    string[] arrval = SessionChk.Split('|');
                    UsrObj.SessionId = arrval[1];
                }
                else
                {
                    UsrObj = us.User_Login(UsrObj);



                    /// <summary>
                    ///  Pass the new generated session object
                    /// </summary>
                    string[] arrval = SessionChk.Split('|');
                    UsrObj.SessionId = arrval[1];
                    //Data Encryption
                    master = maseterClass.Security_Layer_DataEncryption(UsrObj);
                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - UserLogin()", this.GetType().Name);
                UsrObj.ErrorDesc = helper_repository.strinternalerror + " - UserLogin()";
                //Data Encryption
                master = maseterClass.Security_Layer_DataEncryption(UsrObj);
            }

           
            return master;

        }

        /// <summary>
        /// SMR -- 16/02/2022 -- Get All And individual Roles for User
        /// </summary>
        /// <param name="role">Roles</param>
        /// <returns>
        /// List[Roles] -- Single or multiple Roles info
        /// </returns>
        [Route("User/GtRoles")]
        [HttpPost]
        public List<Roles> GtRoles([FromBody] Roles role)
        {
            UserLkUpCRUDOps us = new(appDflts);
            List<Roles> LstRoles = new();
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


                string Session = helper.GenerateSession(role.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, role.UserID.ToString(), appDflts.TimeOut.ToString());
                //string SessionChk = helper.SessionCheckWithFlag(role.SessionId, role.UserID.ToString(), appDflts.TimeOut.ToString());


                if (SessionChk.Contains("-5"))
                {
                    /// <summary>
                    /// session expired
                    /// </summary>
                    role.ErrorDesc = SessionChk;
                    LstRoles.Add(role);
                }
                else if (SessionChk.Contains("-6"))
                {

                    /// <summary>
                    /// invalid session
                    /// </summary>
                    role.ErrorDesc = SessionChk;
                    LstRoles.Add(role);
                }
                /// <summary>
                ///  if sessioncheckflag is false -- dont check for session validation and pass the old session object back again
                /// </summary>
                else if (SessionChk == "false")
                {
                    LstRoles = us.GetAllRoles(role);


                    if (LstRoles.Count > 0)
                    {

                        LstRoles.First().SessionId = role.SessionId;
                        //LstRoles.First().ErrorDesc = "0";
                    }
                    else
                    {

                        role.SessionId = role.SessionId;
                        //role.ErrorDesc = "0";
                        LstRoles.Add(role);
                    }

                }
                else
                {

                    LstRoles = us.GetAllRoles(role);


                    if (LstRoles.Count > 0)
                    {

                        string[] arrval = SessionChk.Split('|');
                        LstRoles.First().SessionId = arrval[1];
                        //LstRoles.First().ErrorDesc = "0";
                    }
                    else
                    {
                        /// <summary>
                        ///  Pass the new generated session object
                        /// </summary>
                        string[] arrval = SessionChk.Split('|');
                        role.SessionId = arrval[1];
                        //role.SessionId = "0";
                        LstRoles.Add(role);
                    }

                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - GtRoles", this.GetType().Name);
                LstRoles = new List<Roles> { new Roles { ErrorDesc = helper_repository.strinternalerror + " - GtRoles" } };
            }
            return LstRoles;
        }

        /// <summary>
        /// SMR -- 16/02/2022 -- Insert or Update Roles info
        /// </summary>
        /// <param name="role">Roles</param>
        /// <returns>
        /// [Comretvalues] - Flag (Success/Fail)
        /// </returns>
        [Route("User/RolesSave")]
        [HttpPost]
        public Comretvalues RolesSave([FromBody] Roles role)
        {
            UserLkUpCRUDOps us = new(appDflts);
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


                string Session = helper.GenerateSession(role.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, role.UserID.ToString(), appDflts.TimeOut.ToString());
                //string SessionChk = helper.SessionCheckWithFlag(pobj.SessionId, role.UserID.ToString(), appDflts.TimeOut.ToString());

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
                    cmrt = us.Roles_Save(role);
                    cmrt.SessionId = role.SessionId;
                }
                else
                {
                    cmrt = us.Roles_Save(role);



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
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - RolesSave()", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + " - RolesSave()" };
            }
            return cmrt;
        }

        /// <summary>
        /// SMR -- 17/02/2022 -- Get All And individual Roles for User
        /// </summary>
        /// <param name="mod">Modules</param>
        /// <returns>
        /// List[Roles] -- Single or multiple Roles info
        /// </returns>
        [Route("User/GtModules")]
        [HttpPost]
        public List<Modules> GtModules([FromBody] Modules mod)
        {
            UserLkUpCRUDOps us = new(appDflts);
            List<Modules> LstModules = new();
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


                string Session = helper.GenerateSession(mod.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, mod.UserID.ToString(), appDflts.TimeOut.ToString());
                //string SessionChk = helper.SessionCheckWithFlag(mod.SessionId, mod.UserID.ToString(), appDflts.TimeOut.ToString());


                if (SessionChk.Contains("-5"))
                {
                    /// <summary>
                    /// session expired
                    /// </summary>
                    mod.ErrorDesc = SessionChk;
                    LstModules.Add(mod);
                }
                else if (SessionChk.Contains("-6"))
                {

                    /// <summary>
                    /// invalid session
                    /// </summary>
                    mod.ErrorDesc = SessionChk;
                    LstModules.Add(mod);
                }
                /// <summary>
                ///  if sessioncheckflag is false -- dont check for session validation and pass the old session object back again
                /// </summary>
                else if (SessionChk == "false")
                {
                    LstModules = us.GetAllModulesWithSubModules(mod);


                    if (LstModules.Count > 0)
                    {

                        LstModules.First().SessionId = mod.SessionId;
                        //LstModules.First().ErrorDesc = "0";
                    }
                    else
                    {

                        mod.SessionId = mod.SessionId;
                        //mod.ErrorDesc = "0";
                        LstModules.Add(mod);
                    }

                }
                else
                {

                    LstModules = us.GetAllModulesWithSubModules(mod);


                    if (LstModules.Count > 0)
                    {

                        string[] arrval = SessionChk.Split('|');
                        LstModules.First().SessionId = arrval[1];
                        //LstModules.First().ErrorDesc = "0";
                    }
                    else
                    {
                        /// <summary>
                        ///  Pass the new generated session object
                        /// </summary>
                        string[] arrval = SessionChk.Split('|');
                        mod.SessionId = arrval[1];
                        //mod.SessionId = "0";
                        LstModules.Add(mod);
                    }

                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - GtModules", this.GetType().Name);
                LstModules = new List<Modules> { new Modules { ErrorDesc = helper_repository.strinternalerror + " - GtModules" } };
            }
            return LstModules;
        }

        /// <summary>
        /// SMR -- 17/02/2022 -- Insert or Update Modules info
        /// </summary>
        /// <param name="mod">Modules</param>
        /// <returns>
        /// [Comretvalues] - Flag (Success/Fail)
        /// </returns>
        [Route("User/ModuleSave")]
        [HttpPost]
        public Comretvalues ModuleSave([FromBody] Modules mod)
        {
            UserLkUpCRUDOps us = new(appDflts);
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


                string Session = helper.GenerateSession(mod.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, mod.UserID.ToString(), appDflts.TimeOut.ToString());
                //string SessionChk = helper.SessionCheckWithFlag(mod.SessionId, mod.UserID.ToString(), appDflts.TimeOut.ToString());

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
                    cmrt = us.Modules_Save(mod);
                    cmrt.SessionId = mod.SessionId;
                }
                else
                {
                    cmrt = us.Modules_Save(mod);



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
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - ModuleSave", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + " - ModuleSave" };
            }
            return cmrt;
        }

        /// <summary>
        /// SMR -- 18/02/2022 -- Get All RolePrivileged Modules by A Role
        /// </summary>
        /// <param name="up">UserPrivileges</param>
        /// <returns>
        /// List[UserPrivileges] -- multiple UserPrivileges info
        /// </returns>
        [Route("User/GtAllRolePrivileges")]
        [HttpPost]
        public List<RolePrivileges> GtAllRolePrivileges([FromBody] RolePrivileges up)
        {
            UserOps us = new(appDflts);
            List<RolePrivileges> LstUP = new();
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


                string Session = helper.GenerateSession(up.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, up.UserID.ToString(), appDflts.TimeOut.ToString());
                //string SessionChk = helper.SessionCheckWithFlag(tx.SessionId, up.UserID.ToString(), appDflts.TimeOut.ToString());


                if (SessionChk.Contains("-5"))
                {
                    /// <summary>
                    /// session expired
                    /// </summary>
                    up.ErrorDesc = SessionChk;
                    LstUP.Add(up);
                }
                else if (SessionChk.Contains("-6"))
                {

                    /// <summary>
                    /// invalid session
                    /// </summary>
                    up.ErrorDesc = SessionChk;
                    LstUP.Add(up);
                }
                /// <summary>
                ///  if sessioncheckflag is false -- dont check for session validation and pass the old session object back again
                /// </summary>
                else if (SessionChk == "false")
                {
                    LstUP = us.GetAllModulesGrantedForRole(up);


                    if (LstUP.Count > 0)
                    {

                        LstUP.First().SessionId = up.SessionId;
                        //LstUP.First().ErrorDesc = "0";
                    }
                    else
                    {

                        up.SessionId = up.SessionId;
                        //up.ErrorDesc = "0";
                        LstUP.Add(up);
                    }

                }
                else
                {

                    LstUP = us.GetAllModulesGrantedForRole(up);


                    if (LstUP.Count > 0)
                    {

                        string[] arrval = SessionChk.Split('|');
                        LstUP.First().SessionId = arrval[1];
                        //LstUP.First().ErrorDesc = "0";
                    }
                    else
                    {
                        /// <summary>
                        ///  Pass the new generated session object
                        /// </summary>
                        string[] arrval = SessionChk.Split('|');
                        up.SessionId = arrval[1];
                        //up.SessionId = "0";
                        LstUP.Add(up);
                    }

                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - GtAllRolePrivileges", this.GetType().Name);
                LstUP = new List<RolePrivileges> { new RolePrivileges { ErrorDesc = helper_repository.strinternalerror + " - GtAllRolePrivileges" } };
            }
            return LstUP;
        }

        /// <summary>
        /// SMR -- 21/02/2022 -- Insert or Update User Privileges info
        /// </summary>
        /// <param name="LstUp">List[UserPrivileges]</param>
        /// <returns>
        /// [Comretvalues] - Flag (Success/Fail)
        /// </returns>
        [Route("User/RolePrivilegesSave")]
        [HttpPost]
        public Comretvalues RolePrivilegesSave([FromBody] RoleWrapper urwp)
        {
            UserOps us = new(appDflts);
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


                string Session = helper.GenerateSession(urwp.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, urwp.UserID.ToString(), appDflts.TimeOut.ToString());
                //string SessionChk = helper.SessionCheckWithFlag(urwp.SessionId, urwp.UserID.ToString(), appDflts.TimeOut.ToString());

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
                    cmrt = us.SaveRolePrivileges(urwp);
                    cmrt.SessionId = urwp.SessionId;
                }
                else
                {
                    cmrt = us.SaveRolePrivileges(urwp);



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
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - RolePrivilegesSave", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + " - RolePrivilegesSave" };
            }
            return cmrt;
        }

        /// <summary>
        /// SMR -- 23/02/2022 -- Insert or Update User info
        /// </summary>
        /// <param name="us">[Users]</param>
        /// <returns>
        /// [Comretvalues] - Flag (Success/Fail)
        /// </returns>
        [Route("User/UserSave")]
        [HttpPost]
        public Comretvalues UserSv([FromBody] Users usObj)
        {
            UserOps us = new(appDflts);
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


                string Session = helper.GenerateSession(usObj.lggdInUserId.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, usObj.lggdInUserId.ToString(), appDflts.TimeOut.ToString());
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
                    cmrt = us.User_Save(usObj);
                    cmrt.SessionId = usObj.SessionId;
                }
                else
                {
                    cmrt = us.User_Save(usObj);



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
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - UserSv", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + " - UserSv" };
            }
            return cmrt;
        }

        /// <summary>
        /// SMR -- 23/02/2022 -- Get All Or Individual User Info
        /// </summary>
        /// <param name="usObj">Users</param>
        /// <returns>
        /// List[Users] -- multiple or single User Info
        /// </returns>
        [Route("User/GtUserInfo")]
        [HttpPost]
        public List<Users> GtUserInfo([FromBody] Users usObj)
        {
            UserOps us = new(appDflts);
            List<Users> LstUP = new();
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


                string Session = helper.GenerateSession(usObj.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, usObj.UserID.ToString(), appDflts.TimeOut.ToString());
                //string SessionChk = helper.SessionCheckWithFlag(tx.SessionId, tx.UserID.ToString(), appDflts.TimeOut.ToString());


                if (SessionChk.Contains("-5"))
                {
                    /// <summary>
                    /// session expired
                    /// </summary>
                    usObj.ErrorDesc = SessionChk;
                    LstUP.Add(usObj);
                }
                else if (SessionChk.Contains("-6"))
                {

                    /// <summary>
                    /// invalid session
                    /// </summary>
                    usObj.ErrorDesc = SessionChk;
                    LstUP.Add(usObj);
                }
                /// <summary>
                ///  if sessioncheckflag is false -- dont check for session validation and pass the old session object back again
                /// </summary>
                else if (SessionChk == "false")
                {
                    LstUP = us.GetUserInformation(usObj);


                    if (LstUP.Count > 0)
                    {

                        LstUP.First().SessionId = usObj.SessionId;
                        //LstUP.First().ErrorDesc = "0";
                    }
                    else
                    {

                        usObj.SessionId = usObj.SessionId;
                        //usObj.ErrorDesc = "0";
                        LstUP.Add(usObj);
                    }

                }
                else
                {

                    LstUP = us.GetUserInformation(usObj);


                    if (LstUP.Count > 0)
                    {

                        string[] arrval = SessionChk.Split('|');
                        LstUP.First().SessionId = arrval[1];
                        //LstUP.First().ErrorDesc = "0";
                    }
                    else
                    {
                        /// <summary>
                        ///  Pass the new generated session object
                        /// </summary>
                        string[] arrval = SessionChk.Split('|');
                        usObj.SessionId = arrval[1];
                        //usObj.SessionId = "0";
                        LstUP.Add(usObj);
                    }

                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - GtUserInfo", this.GetType().Name);
                LstUP = new List<Users> { new Users { ErrorDesc = helper_repository.strinternalerror + " - GtUserInfo" } };
            }
            return LstUP;
        }

        /// <summary>
        /// ADH -- 25/02/2022 -- Updates User Password  Based On Access Permissions  1 for Web and 2 For HHU and 3 For Both
        /// </summary>
        /// <param name="usObj">Users</param>
        /// <returns>
        /// [Comretvalues] - Flag (Success/Fail)
        /// </returns>
        [Route("User/ChangeUsrPswrd")]
        [HttpPost]
        public Comretvalues UpdateUserPswrd([FromBody] Users usObj)
        {
            UserOps us = new(appDflts);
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


                string Session = helper.GenerateSession(usObj.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, usObj.UserID.ToString(), appDflts.TimeOut.ToString());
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
                    cmrt = us.UpdateUsrPswrd(usObj);
                    cmrt.SessionId = usObj.SessionId;
                }
                else
                {
                    cmrt = us.UpdateUsrPswrd(usObj);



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
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - UpdateUserPswrd()", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + " - UpdateUserPswrd()" };
            }
            return cmrt;
        }

        /// <summary>
        /// ADH -- 02/03/2022 -- Save Stocking info
        /// </summary>
        /// <param name="stckng">Stocking</param>
        /// <returns>
        /// [Comretvalues] - Flag (Success/Fail)
        /// </returns>
        [Route("User/SvStocking")]
        [HttpPost]
        public Comretvalues Sv_Stockng([FromBody] Stocking stckng)
        {
            UserOps us = new(appDflts);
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


                string Session = helper.GenerateSession(stckng.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, stckng.UserID.ToString(), appDflts.TimeOut.ToString());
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
                    cmrt = us.Stocking_Save(stckng);
                    cmrt.SessionId = stckng.SessionId;
                }
                else
                {
                    cmrt = us.Stocking_Save(stckng);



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
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - Sv_Stockng()", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + " - Sv_Stockng()" };
            }
            return cmrt;
        }

        /// <summary>
        /// ADH -- 02/03/2022 -- Get All Stocking Details info
        /// </summary>
        /// <returns>
        /// Stocking -- All Stocking Details
        /// </returns>
        [Route("User/GtStockingDtls")]
        [HttpPost]
        public Stocking Gt_StockingDtls([FromBody] Stocking stckng)
        {
            UserOps us = new(appDflts);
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


                string Session = helper.GenerateSession(stckng.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, stckng.UserID.ToString(), appDflts.TimeOut.ToString());
                //string SessionChk = helper.SessionCheckWithFlag(stckng.SessionId, stckng.UserID.ToString(), appDflts.TimeOut.ToString());

                if (SessionChk.Contains("-5"))
                {
                    /// <summary>
                    /// session expired
                    /// </summary>
                    stckng.ErrorDesc = SessionChk;
                }
                else if (SessionChk.Contains("-6"))
                {
                    /// <summary>
                    /// invalid session
                    /// </summary>

                    stckng.ErrorDesc = SessionChk;
                }

                /// <summary>
                ///  if sessioncheckflag is false -- dont check for session validation and pass the old session object back again
                /// </summary>

                else if (SessionChk == "false")
                {
                    stckng = us.Get_StockingDtls();
                    stckng.SessionId = stckng.SessionId;
                }
                else
                {
                    stckng = us.Get_StockingDtls();



                    /// <summary>
                    ///  Pass the new generated session object
                    /// </summary>
                    string[] arrval = SessionChk.Split('|');
                    stckng.SessionId = arrval[1];
                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - Gt_StockingDtls()", this.GetType().Name);
                stckng.ErrorDesc = helper_repository.strinternalerror + " - Sv_Stockng()";
            }
            return stckng;
        }

        /// <summary>
        /// ADH -- 30/03/2022 -- Save UserAlarmNotification info
        /// </summary>
        /// <param name="uan">UserAlarmNotification</param>
        /// <returns>
        /// [Comretvalues] - Flag (Success/Fail)
        /// </returns>
        //[Route("User/SvUserAlarmNotification")]
        //[HttpPost]
        //public Comretvalues Sv_UserAlarmNotification([FromBody] UserAlarmNotification uan)
        //{
        //    UserOps us = new(appDflts);
        //    Comretvalues cmrt = new();
        //    try
        //    {
        //        /// <summary>
        //        /// ADD -- 09/03/2022 -- addition of session validation for every api call
        //        /// Before doing any operation check for session expires or not
        //        /// 1 - session check flag should be true for this operation. if flag is true then check for session validation otherwise just skip the session validation step.
        //        /// 2 - if session does not expire then generate a new one and pass to front end.
        //        /// 3 - if expires then doesnot aliow to do any operation and log out.
        //        /// 4 - if wrong session passed then Check and pass invalid session.
        //        /// </summary>
        //        /// <returns>
        //        /// [Comretvalues] - Flag (Success/Fail) for Session
        //        /// </returns>


        //        string Session = helper.GenerateSession(uan.UserID.ToString());
        //        string SessionChk = helper.SessionCheckWithFlag(Session, uan.UserID.ToString(), appDflts.TimeOut.ToString());
        //        //string SessionChk = helper.SessionCheckWithFlag(uan.SessionId, uan.UserID.ToString(), appDflts.TimeOut.ToString());

        //        if (SessionChk.Contains("-5"))
        //        {
        //            /// <summary>
        //            /// session expired
        //            /// </summary>
        //            cmrt.Comm_ErrorDesc = SessionChk;
        //        }
        //        else if (SessionChk.Contains("-6"))
        //        {
        //            /// <summary>
        //            /// invalid session
        //            /// </summary>

        //            cmrt.Comm_ErrorDesc = SessionChk;
        //        }

        //        /// <summary>
        //        ///  if sessioncheckflag is false -- dont check for session validation and pass the old session object back again
        //        /// </summary>

        //        else if (SessionChk == "false")
        //        {
        //            cmrt = us.UserAlarmNotofication_Save(uan);
        //            cmrt.SessionId = uan.SessionId;
        //        }
        //        else
        //        {
        //            cmrt = us.UserAlarmNotofication_Save(uan);



        //            /// <summary>
        //            ///  Pass the new generated session object
        //            /// </summary>
        //            string[] arrval = SessionChk.Split('|');
        //            cmrt.SessionId = arrval[1];
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        S5NTPErrorPublisher ErrorPublish = new(appDflts);
        //        DataSet dstDB = new();
        //        dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - Sv_UserAlarmNotification()", this.GetType().Name);
        //        cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + " - Sv_UserAlarmNotification()" };
        //    }
        //    return cmrt;
        //}

        ///// <summary>
        ///// ADH -- 02/03/2022 -- Get Individual UserAlarmNotification  Details   info based on UserID
        ///// <param name="uan">UserAlarmNotification</param>
        ///// </summary>
        ///// <returns>
        ///// UserAlarmNotification -- Get Individual UserAlarmNotification  Details   info based on UserID
        ///// </returns>
        //[Route("User/GtUserAlarmNotificationDtls")]
        //[HttpPost]
        //public UserAlarmNotification Gt_UserAlarmNotificationDtls([FromBody] UserAlarmNotification uan)
        //{
        //    UserOps us = new(appDflts);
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


        //        string Session = helper.GenerateSession(uan.UserID.ToString());
        //        string SessionChk = helper.SessionCheckWithFlag(Session, uan.UserID.ToString(), appDflts.TimeOut.ToString());
        //        //string SessionChk = helper.SessionCheckWithFlag(uan.SessionId, uan.UserID.ToString(), appDflts.TimeOut.ToString());

        //        if (SessionChk.Contains("-5"))
        //        {
        //            /// <summary>
        //            /// session expired
        //            /// </summary>
        //            uan.ErrorDesc = SessionChk;
        //        }
        //        else if (SessionChk.Contains("-6"))
        //        {
        //            /// <summary>
        //            /// invalid session
        //            /// </summary>

        //            uan.ErrorDesc = SessionChk;
        //        }

        //        /// <summary>
        //        ///  if sessioncheckflag is false -- dont check for session validation and pass the old session object back again
        //        /// </summary>

        //        else if (SessionChk == "false")
        //        {
        //            uan = us.Get_UserAlarmNotificationDtls(uan);
        //            uan.SessionId = uan.SessionId;
        //        }
        //        else
        //        {
        //            uan = us.Get_UserAlarmNotificationDtls(uan);



        //            /// <summary>
        //            ///  Pass the new generated session object
        //            /// </summary>
        //            string[] arrval = SessionChk.Split('|');
        //            uan.SessionId = arrval[1];
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        S5NTPErrorPublisher ErrorPublish = new(appDflts);
        //        DataSet dstDB = new();
        //        dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - Gt_UserAlarmNotificationDtls()", this.GetType().Name);
        //        uan.ErrorDesc = helper_repository.strinternalerror + " - Gt_UserAlarmNotificationDtls()";
        //    }
        //    return uan;
        //}

        ///// <summary>
        ///// ADH -- 30/03/2022 -- Delete UserAlarmNotification info based on UserID
        ///// </summary>
        ///// <param name="uan">UserAlarmNotification</param>
        ///// <returns>
        ///// [Comretvalues] - Flag (Success/Fail)
        ///// </returns>
        //[Route("User/DltUserAlarmNotification")]
        //[HttpPost]
        //public Comretvalues UserAlarmNotification_Dlt([FromBody] UserAlarmNotification uan)
        //{
        //    UserOps us = new(appDflts);
        //    Comretvalues cmrt = new();
        //    try
        //    {
        //        /// <summary>
        //        /// ADD -- 09/03/2022 -- addition of session validation for every api call
        //        /// Before doing any operation check for session expires or not
        //        /// 1 - session check flag should be true for this operation. if flag is true then check for session validation otherwise just skip the session validation step.
        //        /// 2 - if session does not expire then generate a new one and pass to front end.
        //        /// 3 - if expires then doesnot aliow to do any operation and log out.
        //        /// 4 - if wrong session passed then Check and pass invalid session.
        //        /// </summary>
        //        /// <returns>
        //        /// [Comretvalues] - Flag (Success/Fail) for Session
        //        /// </returns>


        //        string Session = helper.GenerateSession(uan.UserID.ToString());
        //        string SessionChk = helper.SessionCheckWithFlag(Session, uan.UserID.ToString(), appDflts.TimeOut.ToString());
        //        //string SessionChk = helper.SessionCheckWithFlag(uan.SessionId, uan.UserID.ToString(), appDflts.TimeOut.ToString());

        //        if (SessionChk.Contains("-5"))
        //        {
        //            /// <summary>
        //            /// session expired
        //            /// </summary>
        //            cmrt.Comm_ErrorDesc = SessionChk;
        //        }
        //        else if (SessionChk.Contains("-6"))
        //        {
        //            /// <summary>
        //            /// invalid session
        //            /// </summary>

        //            cmrt.Comm_ErrorDesc = SessionChk;
        //        }

        //        /// <summary>
        //        ///  if sessioncheckflag is false -- dont check for session validation and pass the old session object back again
        //        /// </summary>

        //        else if (SessionChk == "false")
        //        {
        //            cmrt = us.UserAlarmNotofication_Delete(uan);
        //            cmrt.SessionId = uan.SessionId;
        //        }
        //        else
        //        {
        //            cmrt = us.UserAlarmNotofication_Delete(uan);



        //            /// <summary>
        //            ///  Pass the new generated session object
        //            /// </summary>
        //            string[] arrval = SessionChk.Split('|');
        //            cmrt.SessionId = arrval[1];
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        S5NTPErrorPublisher ErrorPublish = new(appDflts);
        //        DataSet dstDB = new();
        //        dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - UserAlarmNotification_Dlt()", this.GetType().Name);
        //        cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + " - UserAlarmNotification_Dlt()" };
        //    }
        //    return cmrt;
        //}

        /// <summary>
        /// ADH -- 30/03/2022 -- Get All And individual AlarmNotification info
        /// </summary>
        /// <param name="al">AlarmNotification</param>
        /// <returns>
        /// List[AlarmNotification] -- Single or multiple AlarmNotification info
        /// </returns>
        [Route("User/GtAlarmNotification")]
        [HttpPost]
        public List<AlarmNotification> GtAlarmNotificationDtls([FromBody] AlarmNotification al)
        {
            UserLkUpCRUDOps us = new(appDflts);
            List<AlarmNotification> Lstan = new();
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


                string Session = helper.GenerateSession(al.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, al.UserID.ToString(), appDflts.TimeOut.ToString());
                //string SessionChk = helper.SessionCheckWithFlag(al.SessionId, al.UserID.ToString(), appDflts.TimeOut.ToString());


                if (SessionChk.Contains("-5"))
                {
                    /// <summary>
                    /// session expired
                    /// </summary>
                    al.ErrorDesc = SessionChk;
                    Lstan.Add(al);
                }
                else if (SessionChk.Contains("-6"))
                {

                    /// <summary>
                    /// invalid session
                    /// </summary>
                    al.ErrorDesc = SessionChk;
                    Lstan.Add(al);
                }
                /// <summary>
                ///  if sessioncheckflag is false -- dont check for session validation and pass the old session object back again
                /// </summary>
                else if (SessionChk == "false")
                {
                    Lstan = us.GetAllAlarmNotification(al);


                    if (Lstan.Count > 0)
                    {

                        Lstan.First().SessionId = al.SessionId;
                        //LstRoles.First().ErrorDesc = "0";
                    }
                    else
                    {

                        al.SessionId = al.SessionId;
                        //role.ErrorDesc = "0";
                        Lstan.Add(al);
                    }

                }
                else
                {

                    Lstan = us.GetAllAlarmNotification(al);


                    if (Lstan.Count > 0)
                    {

                        string[] arrval = SessionChk.Split('|');
                        Lstan.First().SessionId = arrval[1];
                        
                    }
                    else
                    {
                        /// <summary>
                        ///  Pass the new generated session object
                        /// </summary>
                        string[] arrval = SessionChk.Split('|');
                        al.SessionId = arrval[1];
                        Lstan.Add(al);
                    }

                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - GtAlarmNotificationDtls", this.GetType().Name);
                Lstan = new List<AlarmNotification> { new AlarmNotification { ErrorDesc = helper_repository.strinternalerror + " - GtAlarmNotificationDtls" } };
            }
            return Lstan;
        }

        /// <summary>
        /// ADH -- 09/20/2024 -- Update Active User Info 
        /// </summary>
        /// <param name="usr">Stocking</param>
        /// <returns>
        /// [Comretvalues] - Flag (Success/Fail)
        /// </returns>
        [Route("User/User_ActvUsrUpdt")]
        [HttpPost]
        public Comretvalues Update_ActiveOrInActiveUserInfo([FromBody] Users usr)
        {
            UserOps us = new(appDflts);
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


                string Session = helper.GenerateSession(usr.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, usr.UserID.ToString(), appDflts.TimeOut.ToString());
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
                    cmrt = us.User_Update(usr);
                    cmrt.SessionId = usr.SessionId;
                }
                else
                {
                    cmrt = us.User_Update(usr);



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
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - Update_ActiveOrInActiveUserInfo()", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + " - Update_ActiveOrInActiveUserInfo()" };
            }
            return cmrt;
        }

        /// <summary>
        /// ADH -- 11/14/2024 -- Update Active HHU User Info 
        /// </summary>
        /// <param name="usr">Stocking</param>
        /// <returns>
        /// [Comretvalues] - Flag (Success/Fail)
        /// </returns>
        [Route("User/User_HHUActvUsrUpdt")]
        [HttpPost]
        public Comretvalues Updt_HhuUsrActOrInactve([FromBody] Users usr)
        {
            UserOps us = new(appDflts);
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


                string Session = helper.GenerateSession(usr.UserID.ToString());
                string SessionChk = helper.SessionCheckWithFlag(Session, usr.UserID.ToString(), appDflts.TimeOut.ToString());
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
                    cmrt = us.UserHHU_Update(usr);
                    cmrt.SessionId = usr.SessionId;
                }
                else
                {
                    cmrt = us.UserHHU_Update(usr);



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
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - Upd_HhuUsrActOrIactve()", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + " - Updt_HhuUsrActOrIactve()" };
            }
            return cmrt;
        }
    }



}
