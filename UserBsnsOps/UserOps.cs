using ConfigurationBsnsOps;
using MySql.Data.MySqlClient;
//using Newtonsoft.Json;
using NTPS5.BsnsOps.Model;
using NTPS5.Security;
using S5NTP.DBManagement;
using S5NTP.ErrorPublisher;
using S5NTP.MySQLCmdPrms;
using S5NTP.ResourcesBsnsOps;
using System.Data;
using System.Text;

namespace UserBsnsOps
{
    public class UserOps : MySQLCmdRet
    {
        private ApplicationDefaults _appDflts;
        public UserOps(ApplicationDefaults applicationDefaults)
        {
            _appDflts = applicationDefaults;
        }

        /// <summary>
        /// SMR -- 16/02/2022 -- User Login
        /// ADH--  05/15/2024-- Added new checks for 1.Password needs to be changed every 90 days 2.Access disabled after 1 month inactivity 3.Restriction of re-use of last 3 password
        /// ADH--  05/24/2024-- Added new update method to update user InActivity,LockOutTm,FailedAttempts
        /// KRTK - 01/23/2025 - Updated the alerts for inactive user
        /// KRTK - 07/18/2025 - Added license related alerts for admins
        /// </summary>
        /// <param name="us">Users</param>
        /// <returns>
        /// [Users] - User details with UserType and last login details
        /// </returns>
        public Users User_Login(Users us)
        {
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            Users UsrObj = new();
            List<Users> LstUsers = new();
            ConfigurationOps cfgops = new(_appDflts);
            Comretvalues cmrt = new();
            string hashpassword = "";
            string hashsalt = "";
            string admin = "Administrator";
            //const int maxFailedAttempts = 5;
            //const int lockoutDurationMinutes = 30;

            try
            {
                //ADH-- 05/16/2024 to Get only individual User information
                LstUsers = GetUserInformation(UsrObj).Where(s=>s.User_LoginId == us.User_LoginId).ToList();
                if (LstUsers.Count > 0)
                {
                    UsrObj = new();
                    //ADH-- 05/16/2024  making  a check using linq query for existing login ID againts the list of user objects to get single existing hash password and hash salt from user table
                    UsrObj = LstUsers[0];
                    // Check if account is locked out
                    //--ADH 06/05/2024 need to get back on this account is getting blocked for users so commented
                    //if (UsrObj.User_LckOutEndTm != DateTime.MinValue && UsrObj.User_LckOutEndTm > DateTime.Now )
                    //{
                    //    UsrObj = new();
                    //    UsrObj.ErrorDesc = "-1|Account is locked due to multiple failed login attempts. Please try again later or contact an administrator.";
                    //    return UsrObj;
                    //}
                    //ADH-- 05/16/2024 hash the password which is entered from Raw password at the time of login with the exisitng salt stored in Db 
                    (hashpassword, hashsalt) = SecurityService.HashPassword(us.User_WebPswrd, UsrObj.User_Salt);
                    //ADH -- 05/16/2024 compare new hash password with existing hash password stored in db if matched then store exisiting hashpassword from db to us object

                    if (hashpassword.Equals(UsrObj.User_WebPswrd))
                    {
                        us.User_WebPswrd = UsrObj.User_WebPswrd;

                        //--ADH 06/05/2024 need to get back on this account is getting blocked for users so commented
                        //if(UsrObj.User_FledLgnAttmpts >= maxFailedAttempts)
                        //{
                        //UsrObj.User_FledLgnAttmpts = 0; // Reset failed login attempts
                        //UsrObj.User_LckOutEndTm = helper_repository.datetimedefault();
                        // cmrt = User_Update(UsrObj);
                        //}

                    }
                    else
                    {
                        //--ADH 06/05/2024 need to get back on this account is getting blocked for users so commented
                        // Failed login
                        //UsrObj.User_FledLgnAttmpts++;
                        //if (UsrObj.User_FledLgnAttmpts >= maxFailedAttempts)
                        //{
                        //UsrObj.User_LckOutEndTm = DateTime.Now.AddMinutes(lockoutDurationMinutes);
                        //}
                        //UsrObj.UsrFuncSet = null;
                        //UsrObj.LstUsrAlrm = null;
                        //UsrObj.User_WebPswrd = null;
                        //cmrt = User_Update(UsrObj); // Save the updated user info
                        //if (cmrt.Comm_ErrorDesc.Contains("Success"))
                        //{
                        UsrObj = new();
                            UsrObj.ErrorDesc = "-1|Invalid username and password";
                        //}
                        return UsrObj;
                    }
                    
                    // KRTK - Commented as logic moved to Get_LicenseDetails method
                    //if(UsrObj.Role_Name == admin)
                    //{
                    //    // KRTK - 07/22/2025 - commented as causing problems
                    //    //UsrObj = new();
                    //    //UsrObj.ErrorDesc = "0|Success";
                    //    License lcs = cfgops.Get_LicenseDetails();
                    //    if (lcs.ErrorDesc.Contains("License has been expired"))
                    //        UsrObj.ErrorDesc = "1|The License Key is Expired. Please Update a Valid License.";
                    //    else if (lcs.ErrorDesc.Contains("no valid license"))
                    //        UsrObj.ErrorDesc = "1|There is no valid License. Please add a License.";
                    //    else if (lcs.ErrorDesc.Contains("No Data"))
                    //        UsrObj.ErrorDesc = "1|Unable to verify License. please check.";
                    //    else if ((lcs.License_Exptn - DateTime.Now).TotalDays <= 30 && (lcs.License_Exptn - DateTime.Now).TotalDays > 0)
                    //        UsrObj.ErrorDesc = $"1|License is about to expire in {Math.Round((lcs.License_Exptn - DateTime.Now).TotalDays, 0)} days. Please update it before it expires.";
                    //    //return UsrObj;
                    //}
                    //ADH-- 05/16/2024 if current datetime is greater or equal to Password expiration date in user table then show the alert for user password is expired please enter unique password
                    //ADH-- 09/20/2024 added a check where admin user should not follow any conditions
                    if (UsrObj.User_PswrdExtnDt != DateTime.MinValue && DateTime.Now >= UsrObj.User_PswrdExtnDt && UsrObj.Role_Name!= admin)
                    {
                        UsrObj = new();
                        UsrObj.ErrorDesc = "-1|Password is expired please reset your password";
                        return UsrObj;
                    }
                    //ADH-- 05/16/2024 if current datetime is greater or equal to last login date in user table then show the alert for user account us disabled as it was inactive since once month and update to the inactivity flag with 2 
                    //ADH-- 09/20/2024 added a check where admin user should not follow any conditions
                    // KRTK - 01/23/2025 - Updated the alert
                    // KRTK - 01/31/2025 - Moved the block up
                    else if (UsrObj.User_LastLogin != DateTime.MinValue && (DateTime.Now - UsrObj.User_LastLogin).TotalDays >= 30 && UsrObj.Role_Name != admin)
                    {
                        UsrObj.User_WebPswrd = null;
                        UsrObj.User_InActivity = 2;
                        UsrObj.UsrFuncSet = null;
                        UsrObj.LstUsrAlrm = null;
                        cmrt = User_Update(UsrObj);
                        if (cmrt.Comm_ErrorDesc.Contains("Success"))
                        {
                            UsrObj = new();
                            UsrObj.ErrorDesc = "-1|Account is disabled as it is inactive for over a month";
                            return UsrObj;
                        }
                    }
                    //ADH-- 09/24/2024 added one more check if user is already inactive
                    // KRTK - 01/23/2025 - Updated the alert
                    else if(UsrObj.User_InActivity == 2)
                    {
                        //UsrObj.User_WebPswrd = null;
                        //UsrObj.User_InActivity = 2;
                        //UsrObj.UsrFuncSet = null;
                        //UsrObj.LstUsrAlrm = null;
                        //cmrt = User_Update(UsrObj);
                        //if (cmrt.Comm_ErrorDesc.Contains("Success"))
                        //{
                            UsrObj = new();
                            UsrObj.ErrorDesc = "-1|Account is inactive";
                            return UsrObj;
                        //}
                    }
                    else
                    {
                        dictionputassvar.Add("varUser_LoginId", (int)DataTypeId.VarChar);
                        dictionputassvar.Add("varUser_Password", (int)DataTypeId.VarChar);
                        dictionputassvar.Add("varUser_Browser", (int)DataTypeId.VarChar);

                        strbuild.Append("1" + helper_repository.colsep + us.User_LoginId + helper_repository.colsep);
                        strbuild.Append("2" + helper_repository.colsep + us.User_WebPswrd + helper_repository.colsep);
                        strbuild.Append("3" + helper_repository.colsep + us.User_LogBrowser);

                        cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                        dst1 = db1.DBTransact("S5NTP.User_Login", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

                        if (dst1.Tables[0].Rows.Count > 0 && dst1.Tables[0].Rows[0][0].ToString() != "-1")
                        {
                            cmddb = new();
                            cmddb = Retcmdupdtusrlgntmstmp(Convert.ToInt32(dst1.Tables[0].Rows[0]["UserID"]), us.User_LogBrowser);

                            // Run it as as seperate process ... Login Time stamp...
                            System.Threading.Thread thread = new System.Threading.Thread(() =>    updateusrlogintime(cmddb));
                            thread.Start();
                            System.Threading.Thread.Sleep(100);

                            // KRTK - 07/22/2025 - Added to keep license related info for admins
                            //if (UsrObj.ErrorDesc.StartsWith("1"))
                            //{
                            //    string temp = UsrObj.ErrorDesc;
                            //    UsrObj = getAftrLoginInfo(dst1);
                            //    UsrObj.ErrorDesc = temp + "|" + UsrObj.ErrorDesc;
                            //}
                            //else
                            //{
                                UsrObj = new();
                                UsrObj = getAftrLoginInfo(dst1);
                            //}

                        }
                        else
                        {
                            // KRTK - 07/22/2025 - Added to keep license related info for admins
                            //if (UsrObj.ErrorDesc.StartsWith("1"))
                            //    UsrObj.ErrorDesc += "|" + dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString();
                            //else
                                UsrObj.ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString();
                        }
                    }
                }
                else
                {
                    UsrObj.ErrorDesc = "-1|No user found";
                }
            }
            catch (Exception execp)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(execp, "Internal Server Error - User_Login", this.GetType().Name);
                UsrObj.ErrorDesc = helper_repository.strinternalerror + " - User_Login";
            }
            return UsrObj;
        }

        /// <summary>
        /// SMR -- 16/02/2022 -- Fetch user related required info during login process
        /// </summary>
        /// <param name="dst1">DataSet</param>
        /// <returns>
        /// [Users] -- Object containing all info required post login
        /// </returns>
        private Users getAftrLoginInfo(DataSet dst1)
        {
            Users em = new();
            em.UserID = Convert.ToInt32(dst1.Tables[0].Rows[0]["UserID"]);
            em.RoleId = Convert.ToInt32(dst1.Tables[0].Rows[0]["User_RoleID"]);
            em.Role_Name = Convert.ToString(dst1.Tables[0].Rows[0]["Role_Name"].ToString());
            em.User_FirstName = dst1.Tables[0].Rows[0]["User_FirstName"].ToString();
            em.User_LastName = dst1.Tables[0].Rows[0]["User_LastName"].ToString();
            em.User_LoginId = dst1.Tables[0].Rows[0]["User_LoginId"].ToString();
            em.User_EmlLgnFlg = Convert.ToByte(dst1.Tables[0].Rows[0]["User_EmlLgnFlg"]);
            em.LangId = Convert.ToInt32(dst1.Tables[0].Rows[0]["User_LanguageID"]);
            if (dst1.Tables[0].Rows[0]["user_lgntmstmp"] != System.DBNull.Value)
                em.User_LastLogin = Convert.ToDateTime(dst1.Tables[0].Rows[0]["user_lgntmstmp"]);
            if (dst1.Tables[0].Rows[0]["user_lgntmstmp"] != System.DBNull.Value)
                em.User_PswrdExtnDt = Convert.ToDateTime(dst1.Tables[0].Rows[0]["User_PswrdExtnDt"]);
            //em.User_InActivity = 2;
            helper_repository hr = new helper_repository();
            //em.SessionId = hr.GenerateSession(em.EmployeeID + "");
            em.ErrorDesc = "0|Success";
            return em;
        }

        /// <summary>
        /// SMR -- 16/02/2022 -- construct the update command with parameters for update last login time in different thread
        /// </summary>
        /// <param name="userid">int</param>
        /// <param name="strlogbrwsr">string</param>
        /// <returns>
        /// [MySqlCommand] - command to save the user logged in browder with time
        /// </returns>
        private MySqlCommand Retcmdupdtusrlgntmstmp(int userid, string strlogbrwsr)
        {
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();

            dictionputassvar.Add("intUserID", (int)DataTypeId.Int);
            dictionputassvar.Add("varUserLogBrowser", (int)DataTypeId.VarChar);


            strbuild.Append("1" + helper_repository.colsep + userid + helper_repository.colsep);
            strbuild.Append("2" + helper_repository.colsep + strlogbrwsr);

            cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

            return cmddb;
        }

        /// <summary>
        /// SMR -- 16/02/2022 -- update login time for logged in user
        /// </summary>
        /// <param name="cmddb">MySqlCommand</param>
        private void updateusrlogintime(MySqlCommand cmddb)
        {
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            S5NTPDBMngt db1 = new(_appDflts);
            DataSet dst1;
            try
            {
                strbuild.Append("1" + (char)195 + cmddb.Parameters[0].ToString() + (char)195 + "2" + cmddb.Parameters[1].ToString());
                dst1 = db1.DBTransact("S5NTP.UserLog_Save", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);
            }
            catch (Exception x)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dst2 = new DataSet();
                dst2 = ErrorPublish.ErrorPublish(x, "Internal Server Error - updateusrlogintime", "User ID: " + cmddb.Parameters[0].ToString());

            }
        }


        /// <summary>
        /// ADH -- 08/05/2022 -- Insert data to userlog when user is inactive.
        /// </summary>
        /// <param name="usrobj">MySqlCommand</param>
        private Comretvalues UserLog_Insert(Users usrobj)
        {
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            Comretvalues cmrt = new();
            helper_repository hr = new();

            try
            {
                dictionputassvar.Add("intUserID", (int)DataTypeId.Int);
                dictionputassvar.Add("varUserLogBrowser", (int)DataTypeId.VarChar);

                strbuild.Append("1" + helper_repository.colsep + usrobj.UserID + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + (usrobj.User_LogBrowser != null && usrobj.User_LogBrowser != "" ? usrobj.User_LogBrowser: ""));

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());
                dst1 = db1.DBTransact("S5NTP.UserLog_Save", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  

                if (dst1.Tables[0].Rows.Count > 0)
                {
                    cmrt = new Comretvalues { Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() };

                }
                else
                {
                    cmrt = new Comretvalues { Comm_ErrorDesc = "-1|Save Failed" };
                }
            }
            catch(Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - UserLog_Insert", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + " - UserLog_Insert" };
            }
            return cmrt;
            

        }

        /// <summary>
        /// SMR -- 18/02/2022 -- Get All RolePrivileges Modules by A Role
        /// </summary>
        /// <param name="up">RolePrivileges</param>
        /// <returns>
        /// [List(RolePrivileges)] - List of modules accessed by a role
        /// </returns>
        public List<RolePrivileges> GetAllModulesGrantedForRole(RolePrivileges up)
        {
            List<RolePrivileges> LstUsrPrvgls = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            try
            {
                dictionputassvar.Add("int_RoleID", (int)DataTypeId.Int);

                strbuild.Append("1" + helper_repository.colsep + up.RoleId);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.Get_RolePrivileges", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        LstUsrPrvgls = GetModuleListForRole(dst1.Tables[0], up);
                    }
                    else
                    {
                        LstUsrPrvgls = new List<RolePrivileges>
                                        { new RolePrivileges
                                            {
                                                ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + " | " + dst1.Tables[0].Rows[0][1].ToString()
                                            }
                                        };
                    }
                }
                else
                {
                    LstUsrPrvgls = new List<RolePrivileges>
                                   {
                                        new RolePrivileges { ErrorDesc = "-1 | No data found" }
                                    };
                }
            }
            catch (Exception x)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new DataSet();
                dstDB = ErrorPublish.ErrorPublish(x, "Internal Server Error - GetAllModulesGrantedForRole", this.GetType().Name);
                LstUsrPrvgls = new List<RolePrivileges>
                                {
                                    new RolePrivileges { ErrorDesc = helper_repository.strinternalerror + " - GetAllModulesGrantedForRole" }
                                };
            }

            return LstUsrPrvgls;
        }

        /// <summary>
        /// Internal method to convert Datatable to List[UserPrivileges]
        /// </summary>
        /// <param name="dt">DataTable</param>
        /// <param name="rp">RolePrivileges</param>
        /// <returns>
        /// List[RolePrivileges]
        /// </returns>
        private List<RolePrivileges> GetModuleListForRole(DataTable dt, RolePrivileges rp)
        {
            List<RolePrivileges> LstRolePrvgls = new();
            if (rp.RoleId > 0)
            {
                DataTable dt1 = dt.AsEnumerable().GroupBy(g => g.Field<int>("RolePrivilegesID")).Select(s => s.First()).CopyToDataTable();

                LstRolePrvgls = (from rw in dt1.AsEnumerable()
                                 select new RolePrivileges()
                                 {
                                     RolePrivilegesID = helper_repository.CheckForDBNull(rw["RolePrivilegesID"]) ? Convert.ToInt32(rw["RolePrivilegesID"]) : 0,
                                     RoleId = helper_repository.CheckForDBNull(rw["RolePrivileges_RoleID"]) ? Convert.ToInt32(rw["RolePrivileges_RoleID"]) : 0,
                                     Role_Name = helper_repository.CheckForDBNull(rw["Role_Name"]) ? Convert.ToString(rw["Role_Name"]) : "",
                                     LstModules = GetAllModulesForRolePrivleges(dt, Convert.ToInt32(rw["RolePrivilegesID"])),
                                     ErrorDesc = "0|Success"
                                 }).ToList();
            }
            else
            {
                LstRolePrvgls = (from rw in dt.AsEnumerable()
                                 select new RolePrivileges()
                                 {
                                     RolePrivilegesID = helper_repository.CheckForDBNull(rw["RolePrivilegesID"]) ? Convert.ToInt32(rw["RolePrivilegesID"]) : 0,
                                     RoleId = helper_repository.CheckForDBNull(rw["RolePrivileges_RoleID"]) ? Convert.ToInt32(rw["RolePrivileges_RoleID"]) : 0,
                                     Role_Name = helper_repository.CheckForDBNull(rw["Role_Name"]) ? Convert.ToString(rw["Role_Name"]) : "",
                                     ErrorDesc = "0|Success"
                                 }).ToList();
            }

            return LstRolePrvgls;
        }

        /// <summary>
        /// get all modules for role privileges
        /// </summary>
        /// <param name="dt">datatable</param>
        /// <param name="rolePvId">int</param>
        /// <returns>
        /// list[modules]
        /// </returns>
        private List<Modules> GetAllModulesForRolePrivleges(DataTable dt, int rolePvId)
        {
            List<Modules> lstSbMdls = new();
            DataTable dt1 = dt.AsEnumerable().Where(g => g.Field<int>("RolePrivilegesID") == rolePvId).GroupBy(g => g.Field<int>("RolePrivileges_ModuleID")).Select(s => s.First()).CopyToDataTable();
            lstSbMdls = (from rw in dt1.AsEnumerable()
                         where rw.Field<int>("RolePrivilegesID") == rolePvId
                         select new Modules
                         {
                             ModuleID = helper_repository.CheckForDBNull(rw["RolePrivileges_ModuleID"]) ? Convert.ToInt32(rw["RolePrivileges_ModuleID"]) : 0,
                             Module_Name = helper_repository.CheckForDBNull(rw["Module_Name"]) ? Convert.ToString(rw["Module_Name"]) : "",
                             SbMdlList = GetSubModulesForRole(dt, rolePvId, Convert.ToInt32(rw["RolePrivileges_ModuleID"])),
                         }).ToList();
            return lstSbMdls;
        }

        /// <summary>
        /// get all sub - modules for role privileges and module
        /// </summary>
        /// <param name="dt">datatable</param>
        /// <param name="rolePvId">int</param>
        /// <param name="moduleID">int</param>
        /// <returns>
        /// list[modules]
        /// </returns>
        private List<Modules> GetSubModulesForRole(DataTable dt, int rolePvId, int moduleID)
        {
            List<Modules> lstSbMdls = new();
            lstSbMdls = (from rw in dt.AsEnumerable()
                         where rw.Field<int>("RolePrivilegesID") == rolePvId && rw.Field<int>("RolePrivileges_ModuleID") == moduleID
                         select new Modules
                         {
                             ModuleID = helper_repository.CheckForDBNull(rw["RolFunSt_SubMdlsID"]) ? Convert.ToInt32(rw["RolFunSt_SubMdlsID"]) : 0,
                             Module_Name = helper_repository.CheckForDBNull(rw["SubMdls_Name"]) ? Convert.ToString(rw["SubMdls_Name"]) : "",
                         }).ToList();
            if (lstSbMdls.Count > 0)
            {
                if (lstSbMdls.First().ModuleID == 0)
                    lstSbMdls = new();
            }
            return lstSbMdls;
        }

        /// <summary>
        /// SMR -- 18/02/2022 -- Delete All Modules Accessed By a Role
        /// </summary>
        /// <param name="roleID">int</param>
        /// <returns>
        /// Delete flag - success or failure
        /// </returns>
        private bool DeleteAllModulesAccessedByRole(int roleID)
        {
            bool BlnDltFlg = false;
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            try
            {
                dictionputassvar.Add("int_RoleID", (int)DataTypeId.Int);

                strbuild.Append("1" + helper_repository.colsep + roleID);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.RolePrivileges_Dlt", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        BlnDltFlg = true;
                    }
                    else
                    {
                        BlnDltFlg = false;
                    }
                }
                else
                {
                    BlnDltFlg = false;
                }
            }
            catch (Exception x)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new DataSet();
                dstDB = ErrorPublish.ErrorPublish(x, "Internal Server Error - DeleteAllModulesAccessedByRole", this.GetType().Name);
                BlnDltFlg = false;
            }

            return BlnDltFlg;
        }

        /// <summary>
        /// SMR -- 18/02/2022 -- Save Granted module for each role, before saving, delete existing role as this is a bulk save and to avoid duplication
        /// KRTK - 07/24/2025 - Changed error alert for role save
        /// </summary>
        /// <param name="up">RoleWrapper</param>
        /// <returns>
        /// [Comretvalues] -- with process flag
        /// </returns>
        public Comretvalues SaveRolePrivileges(RoleWrapper up)
        {
            Comretvalues cmrt = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1;
            S5NTPDBMngt db1 = new(_appDflts);
            string[] arrstrbuld;
            string[] arrspname;
            MySqlCommand[] arrtcmddb;
            int intCount = 0;
            bool BlnDltFlg = false;
            int roleID = 0;
            UserLkUpCRUDOps us = new(_appDflts);
            try
            {
                //if role id is 0 - first insert Role Info - get the ID then save the same in roleID
                // KRTK - 02/27/2025 - Commented if else block as both have same code
                //if (up.RoleId == 0)
                //{
                //    Roles r = new Roles { Role_Name = up.Role_Name };
                //    cmrt = us.Roles_Save(r);
                //    if (Convert.ToInt32(cmrt.Comm_ErrorDesc.Split("|")[0]) > 0)
                //        roleID = Convert.ToInt32(cmrt.Comm_ErrorDesc.Split("|")[0]);
                //    else
                //        return new Comretvalues { Comm_ErrorDesc = "-1|Error" };
                //}
                //else
                //{
                    //roleID = up.RoleId;
                    Roles r = new Roles { Role_Name = up.Role_Name, RoleId = up.RoleId };
                    cmrt = us.Roles_Save(r);
                    if (Convert.ToInt32(cmrt.Comm_ErrorDesc.Split("|")[0]) > 0)
                        roleID = Convert.ToInt32(cmrt.Comm_ErrorDesc.Split("|")[0]);
                    else
                        return cmrt;
                        //return new Comretvalues { Comm_ErrorDesc = "-1|Error" };
                //}


                if (up.LstModules.Count != 0)
                {
                    //Delete Existing modules for role
                    BlnDltFlg = DeleteAllModulesAccessedByRole(roleID);
                }

                if (BlnDltFlg)
                {
                    foreach (Modules m in up.LstModules)
                    {
                        dictionputassvar.Add("int_RoleID", (int)DataTypeId.Int);
                        dictionputassvar.Add("int_ModuleID", (int)DataTypeId.Int);

                        strbuild.Append("1" + helper_repository.colsep + roleID + helper_repository.colsep);
                        strbuild.Append("2" + helper_repository.colsep + m.ModuleID);

                        cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                        dst1 = db1.DBTransact("S5NTP.RolePrivileges_Save", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
                        if (dst1.Tables[0].Rows.Count > 0)
                        {
                            if (dst1.Tables[0].Rows[0][0].ToString() != "-1")
                            {
                                if (m.SbMdlList.Count > 0)
                                {
                                    cmrt = SaveSubModulesforRole(m.SbMdlList, Convert.ToInt32(dst1.Tables[0].Rows[0][0]));
                                    if (cmrt.Comm_ErrorDesc.Contains("-1"))
                                        return cmrt;
                                }
                                cmrt.Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString();
                            }
                            else
                            {
                                cmrt.Comm_ErrorDesc = "-1|Module save failed for this role";
                                return cmrt;
                            }
                        }
                        else
                        {
                            cmrt.Comm_ErrorDesc = "-1|Module save failed for this role";
                            return cmrt;
                        }

                        dictionputassvar.Clear();
                        strbuild.Clear();
                        cmddb = new MySqlCommand();
                    }
                }
                else
                {
                    cmrt = new Comretvalues { Comm_ErrorDesc = "-1 | Save Failed" };
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - SaveRolePrivileges", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + " - SaveRolePrivileges" };
            }
            return cmrt;
        }

        /// <summary>
        /// save submodules for a role
        /// </summary>
        /// <param name="lstSbMdls">[List<Modules>]</param>
        /// <param name="rolePrvID">int</param>
        /// <returns>
        /// [Comretvalues] -- with process flag
        /// </returns>
        private Comretvalues SaveSubModulesforRole(List<Modules> lstSbMdls, int rolePrvID)
        {
            Comretvalues cmrt = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1;
            S5NTPDBMngt db1 = new(_appDflts);
            string[] arrstrbuld;
            string[] arrspname;
            MySqlCommand[] arrtcmddb;
            int intCount = 0;
            try
            {
                dictionputassvar.Add("int_RolePrivilegeID", (int)DataTypeId.Int);
                dictionputassvar.Add("int_FunctionSetID", (int)DataTypeId.Int);

                List<string> strlistholder = new List<string>();

                arrstrbuld = new string[lstSbMdls.Count];
                arrspname = new string[lstSbMdls.Count];
                arrtcmddb = new MySqlCommand[lstSbMdls.Count];
                foreach (Modules m in lstSbMdls)
                {
                    strbuild.Append("1" + helper_repository.colsep + rolePrvID + helper_repository.colsep);
                    strbuild.Append("2" + helper_repository.colsep + m.ModuleID);

                    cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                    arrstrbuld[intCount] = strbuild.ToString();
                    arrtcmddb[intCount] = cmddb;
                    arrspname[intCount] = "S5NTP.RoleFunctionSets_Save";

                    strbuild = new StringBuilder();
                    cmddb = new MySqlCommand();

                    intCount++;
                }
                dst1 = db1.DBTransact(arrspname, arrstrbuld, arrtcmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

                if (dst1.Tables.Count > 0)
                {
                    cmrt.Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString();
                }
                else
                    cmrt.Comm_ErrorDesc = "-1|Save Failed";
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - SaveSubModulesforRole", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + " - SaveSubModulesforRole" };
            }

            return cmrt;
        }

        /// <summary>
        /// SMR -- 23/02/2022 -- Save User Infomation
        /// SMR -- 03/29/2022 -- save user function sets 
        /// KRTK - 12/28/2023 - MS-43 - Added logged in user ID for event generataion
        /// ADH -  05/05/2024 - Added new properties Like User_PswrdExtnDt,Inactivity,salt for hashing password
        /// ADH -  08/05/2024 - used same web password hashing password algorithm for hhu password also
        /// ADH-- 11/28/2024  -- sending email to the user need to be done in background because response was taking more time whenever password is updated 
        /// </summary>
        /// <param name="us">Users</param>
        /// <returns>
        /// [Comretvalues] - Save user info
        /// </returns>
        public Comretvalues User_Save(Users us)
        {
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            Comretvalues cmrt = new();
            helper_repository hr = new();
            ConfigurationOps configops = new(_appDflts);
            string hashhhupassword = "";
            string hashpassword = "";
            string hashsalt = "";
            //ADH -- 08/05/2024 making a check if User_AccessPrmsn = 2 then create new salt and hashpassword 
            if (us.User_AccessPrmsn == (byte)helper_repository.LoginAccess.AccessToWeb)
            {
                //Adh -- 05/15/2024  Non-Reversible hashing password for every user
                (hashpassword, hashsalt) = SecurityService.HashPassword(us.User_WebPswrd, null);
            }
            //ADH -- 08/05/2024 making a check if User_AccessPrmsn = 2 then create new salt and hashpassword 
            else if (us.User_AccessPrmsn == 2)
            {
                //Adh -- 05/15/2024  Non-Reversible hashing password for every user
                (hashhhupassword, hashsalt) = SecurityService.HashPassword(us.User_HHUPswrd, null);
            }
            //ADH -- 08/05/2024 making a check if User_AccessPrmsn = 3 then create new hashhhupassword and use same user salt during web password
            else
            {
                //Adh -- 05/15/2024  Non-Reversible hashing password for every user
                (hashpassword, hashsalt) = SecurityService.HashPassword(us.User_WebPswrd, null);
                (hashhhupassword, hashsalt) = SecurityService.HashPassword(us.User_HHUPswrd, hashsalt);
            }

            // KRTK - 01/29/2025 - Added to stop the login ID from being updated with invalid input
            if (string.IsNullOrWhiteSpace(us.User_LoginId))
            {
                cmrt.Comm_ErrorDesc = "-1|Invalid Login ID received";
                return cmrt;
            }

            Addresses adr = new();
            try
            {
                dictionputassvar.Add("int_UserID", (int)DataTypeId.Int);
                dictionputassvar.Add("int_User_RoleID", (int)DataTypeId.Int);
                dictionputassvar.Add("int_User_LanguageID", (int)DataTypeId.Int);
                dictionputassvar.Add("var_User_FirstName", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_User_MiddleName", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_User_LastName", (int)DataTypeId.VarChar);
                dictionputassvar.Add("ty_User_EmlLgnFlg", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("var_User_EmailID", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_User_LoginId", (int)DataTypeId.VarChar);
                dictionputassvar.Add("ty_User_AccessPrmsn", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("var_User_WebPswrd", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_User_HHUPswrd", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_User_Salt", (int)DataTypeId.VarChar);
                dictionputassvar.Add("tyint_User_FledLgnAttmpts", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("dt_User_LckOutEndTm", (int)DataTypeId.DateTime);
                dictionputassvar.Add("var_User_MobileNo", (int)DataTypeId.VarChar);
                dictionputassvar.Add("int_lggdInUserId", (int)DataTypeId.Int);
                dictionputassvar.Add("tyint_User_IsNotify", (int)DataTypeId.Int);
                dictionputassvar.Add("dt_User_PswrdExtnDt", (int)DataTypeId.DateTime);
                dictionputassvar.Add("tyint_User_InActivity", (int)DataTypeId.TinyInt);




                strbuild.Append("1" + helper_repository.colsep + us.UserID + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + us.RoleId + helper_repository.colsep);
                strbuild.Append("3" + helper_repository.colsep + us.LangId + helper_repository.colsep);
                strbuild.Append("4" + helper_repository.colsep + us.User_FirstName + helper_repository.colsep);
                strbuild.Append("5" + helper_repository.colsep + us.User_MiddleName + helper_repository.colsep);
                strbuild.Append("6" + helper_repository.colsep + us.User_LastName + helper_repository.colsep);
                strbuild.Append("7" + helper_repository.colsep + us.User_EmlLgnFlg + helper_repository.colsep);

                //if (us.User_EmlLgnFlg == (byte)helper_repository.LoginByFlag.LoginByEmail)
                //{
                //    strbuild.Append("8" + helper_repository.colsep + us.User_EmailID + helper_repository.colsep);
                //    strbuild.Append("9" + helper_repository.colsep + us.User_EmailID + helper_repository.colsep);
                //}
                //else if (us.User_EmlLgnFlg == (byte)helper_repository.LoginByFlag.LoginByUserID)
                //{
                //    strbuild.Append("8" + helper_repository.colsep + us.User_LoginId + helper_repository.colsep);
                //    strbuild.Append("9" + helper_repository.colsep + us.User_LoginId + helper_repository.colsep);
                //}
                //else
                //{
                strbuild.Append("8" + helper_repository.colsep + us.User_EmailID + helper_repository.colsep);
                strbuild.Append("9" + helper_repository.colsep + us.User_LoginId + helper_repository.colsep);
                //}
                strbuild.Append("10" + helper_repository.colsep + us.User_AccessPrmsn + helper_repository.colsep);
                if (us.UserID == 0)
                {
                    if (us.User_AccessPrmsn == (byte)helper_repository.LoginAccess.AccessToWeb)
                    {

                        strbuild.Append("11" + helper_repository.colsep + hashpassword + helper_repository.colsep);
                        strbuild.Append("12" + helper_repository.colsep + null + helper_repository.colsep);
                        strbuild.Append("13" + helper_repository.colsep + hashsalt + helper_repository.colsep);
                        strbuild.Append("14" + helper_repository.colsep + us.User_FledLgnAttmpts + helper_repository.colsep);
                        strbuild.Append("15" + helper_repository.colsep + us.User_LckOutEndTm + helper_repository.colsep);
                    }
                    else if (us.User_AccessPrmsn == (byte)helper_repository.LoginAccess.AccessToHHU)
                    {
                        strbuild.Append("11" + helper_repository.colsep + null + helper_repository.colsep);
                        strbuild.Append("12" + helper_repository.colsep + hashhhupassword + helper_repository.colsep);
                        strbuild.Append("13" + helper_repository.colsep + hashsalt + helper_repository.colsep);
                        strbuild.Append("14" + helper_repository.colsep + us.User_FledLgnAttmpts + helper_repository.colsep);
                        strbuild.Append("15" + helper_repository.colsep + us.User_LckOutEndTm + helper_repository.colsep);

                    }
                    else
                    {
                        strbuild.Append("11" + helper_repository.colsep + hashpassword + helper_repository.colsep);
                        strbuild.Append("12" + helper_repository.colsep + hashhhupassword + helper_repository.colsep);
                        strbuild.Append("13" + helper_repository.colsep + hashsalt + helper_repository.colsep);
                        strbuild.Append("14" + helper_repository.colsep + us.User_FledLgnAttmpts + helper_repository.colsep);
                        strbuild.Append("15" + helper_repository.colsep + us.User_LckOutEndTm + helper_repository.colsep);
                    }
                }
                else
                {
                    strbuild.Append("11" + helper_repository.colsep + "" + helper_repository.colsep);
                    strbuild.Append("12" + helper_repository.colsep + "" + helper_repository.colsep);
                    strbuild.Append("13" + helper_repository.colsep + us.User_Salt + helper_repository.colsep);
                    strbuild.Append("14" + helper_repository.colsep + us.User_FledLgnAttmpts + helper_repository.colsep);
                    strbuild.Append("15" + helper_repository.colsep + us.User_LckOutEndTm + helper_repository.colsep);
                }

                strbuild.Append("16" + helper_repository.colsep + us.User_MobileNo + helper_repository.colsep);
                strbuild.Append("17" + helper_repository.colsep + us.lggdInUserId + helper_repository.colsep);
                strbuild.Append("18" + helper_repository.colsep + us.User_IsNotify + helper_repository.colsep);
                strbuild.Append("19" + helper_repository.colsep + DateTime.Now.AddDays(90) + helper_repository.colsep);
                strbuild.Append("20" + helper_repository.colsep + us.User_InActivity);


                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.User_Save", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

                if (dst1.Tables[0].Rows.Count > 0)
                {
                    cmrt = new Comretvalues { Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() };
                    if (us.UserID == 0)
                        us.UserID = Convert.ToInt32(dst1.Tables[0].Rows[0][0]);


                    if (us.UsrFuncSet == null)
                    {
                        us.UsrFuncSet = new();
                    }
                    //save user function sets 
                    else if (us.UsrFuncSet != null && us.UserID > 0)
                    {
                        us.UsrFuncSet.UserPrivileges_UserID = us.UserID;
                        SaveUserPrivileges(us.UsrFuncSet);
                    }
                    if (us.LstUsrAlrm == null)
                    {
                        us.LstUsrAlrm = new();

                    }
                    else if (us.LstUsrAlrm.Count > 0 && us.UserID > 0)
                    {
                        UserAlarmNotofication_Save(us.LstUsrAlrm, us.UserID);
                    }

                    /// ADH -- 14/05/2024 -- Send Email for every new user registration
                    if (us.User_IsNotify == 1 && us.UserID > 0)
                    {
                        adr = configops.Get_AddressesDtls();
                        if (adr.ADRID > 0)
                        {
                            EmailOptions emloptn = new();
                            emloptn = configops.Get_EmailOptionsDtls();
                            CommChannel chnl = new(_appDflts, emloptn);
                            Task.Factory.StartNew(() =>
                            {
                                chnl.SendMail_UserCredntals(us, adr, 1);
                            }).ConfigureAwait(false);
                            
                        }

                    }
                    /// ADH -- 14/05/2024 -- Save User Password for every User Save  and password change
                    if (us.User_WebPswrd != null & us.UserID > 0)
                    {
                        UserPswrdLog usrpswrdlog = new();
                        usrpswrdlog.UPL_UserID = us.UserID;
                        usrpswrdlog.UPL_Password = hashpassword;
                        usrpswrdlog.UPL_CreatedDt = DateTime.Now;
                        usrpswrdlog.UPL_ExpirationDt = DateTime.Now.AddDays(90);
                        usrpswrdlog.UPL_Salt = hashsalt;
                        UserPswrdLog_Ins(usrpswrdlog);
                    }


                }
                else
                {
                    cmrt = new Comretvalues { Comm_ErrorDesc = "-1|Save Failed" };
                }
            }
            catch (Exception execp)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(execp, "Internal Server Error - User_Save", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + " - User_Save" };
            }
            return cmrt;
        }

        /// <summary>
        /// SMR -- 23/02/2022 -- Get All Or Individual User Information
        /// </summary>
        /// <param name="us">Users</param>
        /// <returns>
        /// [List(Users)] - List of users
        /// </returns>
        public List<Users> GetUserInformation(Users us)
        {
            List<Users> LstUsr = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            try
            {
                dictionputassvar.Add("int_UserID", (int)DataTypeId.Int);

                strbuild.Append("1" + helper_repository.colsep + us.UserID);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.Get_UserInfo", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        LstUsr = GetSingleOrAllUserInfo(dst1.Tables[0]);
                    }
                    else
                    {
                        LstUsr = new List<Users>
                                        { new Users
                                            {
                                                ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + " | " + dst1.Tables[0].Rows[0][1].ToString()
                                            }
                                        };
                    }
                }
                else
                {
                    LstUsr = new List<Users>
                                   {
                                        new Users { ErrorDesc = "-1 | No data found" }
                                    };
                }
            }
            catch (Exception x)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new DataSet();
                dstDB = ErrorPublish.ErrorPublish(x, "Internal Server Error - GetUserInformation", this.GetType().Name);
                LstUsr = new List<Users>
                                {
                                    new Users { ErrorDesc = helper_repository.strinternalerror + " - GetUserInformation" }
                                };
            }

            return LstUsr;
        }

        /// <summary>
        /// Extract and bind to list User obj
        /// SMR - 3/30/2022 - get user function set for each user
        /// </summary>
        /// <param name="dataTable"></param>
        /// <returns></returns>
        private List<Users> GetSingleOrAllUserInfo(DataTable dataTable)
        {
            List<Users> LstUsr = new();
            LstUsr = (from rw in dataTable.AsEnumerable()
                      select new Users()
                      {
                          UserID = helper_repository.CheckForDBNull(rw["UserID"]) ? Convert.ToInt32(rw["UserID"]) : 0,
                          RoleId = helper_repository.CheckForDBNull(rw["User_RoleID"]) ? Convert.ToInt32(rw["User_RoleID"]) : 0,
                          Role_Name = helper_repository.CheckForDBNull(rw["Role_Name"]) ? Convert.ToString(rw["Role_Name"]) : "",
                          LangId = helper_repository.CheckForDBNull(rw["User_LanguageID"]) ? Convert.ToInt32(rw["User_LanguageID"]) : 0,
                          Lang_Desc = helper_repository.CheckForDBNull(rw["Lang_Desc"]) ? Convert.ToString(rw["Lang_Desc"]) : "",
                          User_FirstName = helper_repository.CheckForDBNull(rw["User_FirstName"]) ? Convert.ToString(rw["User_FirstName"]) : "",
                          User_MiddleName = helper_repository.CheckForDBNull(rw["User_MiddleName"]) ? Convert.ToString(rw["User_MiddleName"]) : "",
                          User_LastName = helper_repository.CheckForDBNull(rw["User_LastName"]) ? Convert.ToString(rw["User_LastName"]) : "",
                          User_EmlLgnFlg = helper_repository.CheckForDBNull(rw["User_EmlLgnFlg"]) ? Convert.ToByte(rw["User_EmlLgnFlg"]) : (byte)0,
                          User_EmailID = helper_repository.CheckForDBNull(rw["User_EmailID"]) ? Convert.ToString(rw["User_EmailID"]) : "",
                          User_LoginId = helper_repository.CheckForDBNull(rw["User_LoginId"]) ? Convert.ToString(rw["User_LoginId"]) : "",
                          User_AccessPrmsn = helper_repository.CheckForDBNull(rw["User_AccessPrmsn"]) ? Convert.ToByte(rw["User_AccessPrmsn"]) : (byte)0,
                          User_WebPswrd = helper_repository.CheckForDBNull(rw["User_WebPswrd"]) ? Convert.ToString(rw["User_WebPswrd"]) : "",
                          User_HHUPswrd = helper_repository.CheckForDBNull(rw["User_HHUPswrd"]) ? Convert.ToString(rw["User_HHUPswrd"]) : "",
                          User_MobileNo = helper_repository.CheckForDBNull(rw["User_MobileNo"]) ? Convert.ToString(rw["User_MobileNo"]) : "",
                          User_PswrdExtnDt = helper_repository.CheckForDBNull(rw["User_PswrdExtnDt"]) ? Convert.ToDateTime(rw["User_PswrdExtnDt"]) : helper_repository.datetimedefault(),
                          User_InActivity = helper_repository.CheckForDBNull(rw["User_InActivity"]) ? Convert.ToByte(rw["User_InActivity"]) : (byte)0,
                          User_Salt = helper_repository.CheckForDBNull(rw["User_Salt"]) ? Convert.ToString(rw["User_Salt"]) : "",
                          User_LastLogin = helper_repository.CheckForDBNull(rw["UserLog_LastLogin"]) ? Convert.ToDateTime(rw["UserLog_LastLogin"]) : helper_repository.datetimedefault(),
                          User_FledLgnAttmpts = helper_repository.CheckForDBNull(rw["User_FledLgnAttmpts"]) ? Convert.ToByte(rw["User_FledLgnAttmpts"]) : (byte)0,
                          User_LckOutEndTm = helper_repository.CheckForDBNull(rw["User_LckOutEndTm"]) ? Convert.ToDateTime(rw["User_LckOutEndTm"]) : helper_repository.datetimedefault(),
                          UserLog_HHU_LstLgn = helper_repository.CheckForDBNull(rw["UserLog_HHU_LstLgn"]) ? Convert.ToDateTime(rw["UserLog_HHU_LstLgn"]) : helper_repository.datetimedefault(),
                          UserLog_HHU_InAcitivty = helper_repository.CheckForDBNull(rw["UserLog_HHU_InActivity"]) ? Convert.ToByte(rw["UserLog_HHU_InActivity"]) : (byte)0,

                          //get user function set for each user
                          UsrFuncSet = GetUserRoleDetails(Convert.ToInt32(rw["UserID"])),

                          //getAlarm notification list
                          LstUsrAlrm = Get_UserAlarmNotificationDtls(new UserAlarmNotification { UserAlarmNtfctn_UserID = Convert.ToInt32(rw["UserID"]) }),
                          ErrorDesc = "0 | Success"
                      }).ToList();
            return LstUsr;
        }

        /// <summary>
        /// get user privileges details for a user
        /// </summary>
        /// <param name="UserId"></param>
        /// <returns>
        /// UserRoleWrapper - contains list of module and sub modules for a role associated with user
        /// </returns>
        private UserRoleWrapper GetUserRoleDetails(int UserId)
        {
            UserRoleWrapper UsrRoleWrpr = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            try
            {
                dictionputassvar.Add("int_UserID", (int)DataTypeId.Int);

                strbuild.Append("1" + helper_repository.colsep + UserId);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.Get_UserPrivileges", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        //group by user role ID
                        DataTable dt = dst1.Tables[0].AsEnumerable().GroupBy(g => g.Field<int>("UserPrivileges_RoleID")).Select(s => s.First()).CopyToDataTable();
                        //group by module id - as one role can have multiple modules
                        DataTable dt1 = dst1.Tables[0].AsEnumerable().GroupBy(g => g.Field<int>("UserPrivileges_ModuleID")).Select(s => s.First()).CopyToDataTable();

                        //As for a user only one role will be assigned - for loop is not required
                        UsrRoleWrpr = new UserRoleWrapper
                        {
                            RoleId = helper_repository.CheckForDBNull(dt.Rows[0]["UserPrivileges_RoleID"]) ? Convert.ToInt32(dt.Rows[0]["UserPrivileges_RoleID"]) : 0,
                            Role_Name = helper_repository.CheckForDBNull(dt.Rows[0]["Role_Name"]) ? Convert.ToString(dt.Rows[0]["Role_Name"]) : "",
                            LstModules = GetAllModulesForUserPrivleges(dt1, dst1.Tables[0]),
                            ErrorDesc = "0|Success"
                        };
                    }
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new DataSet();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - GetUserRoleDetails", this.GetType().Name);
            }
            return UsrRoleWrpr;
        }

        /// <summary>
        /// get module list for user privileges
        /// </summary>
        /// <param name="MdlDt">DataTable</param>
        /// <param name="mainDt">DataTable</param>
        /// <returns>
        /// List<Modules> - module list
        /// </returns>
        private List<Modules> GetAllModulesForUserPrivleges(DataTable MdlDt, DataTable mainDt)
        {
            List<Modules> lstSbMdls = new();
            //DataTable dt1 = MdlDt.AsEnumerable().Where(g => g.Field<int>("UserPrivilegesID") == UsrPvID).GroupBy(g => g.Field<int>("UserPrivileges_ModuleID")).Select(s => s.First()).CopyToDataTable();
            lstSbMdls = (from rw in MdlDt.AsEnumerable()
                         select new Modules
                         {
                             ModuleID = helper_repository.CheckForDBNull(rw["UserPrivileges_ModuleID"]) ? Convert.ToInt32(rw["UserPrivileges_ModuleID"]) : 0,
                             Module_Name = helper_repository.CheckForDBNull(rw["Module_Name"]) ? Convert.ToString(rw["Module_Name"]) : "",
                             SbMdlList = GetSubModulesForUserRole(mainDt, Convert.ToInt32(rw["UserPrivileges_ModuleID"])),
                         }).ToList();
            return lstSbMdls;
        }

        /// <summary>
        /// get sub module list for user privileges
        /// </summary>
        /// <param name="dt">DataTable</param>
        /// <param name="moduleID">int</param>
        /// <returns>
        /// List<Modules> - submodule list
        /// </returns>
        private List<Modules> GetSubModulesForUserRole(DataTable dt, int moduleID)
        {
            List<Modules> lstSbMdls = new();
            lstSbMdls = (from rw in dt.AsEnumerable()
                         where rw.Field<int>("UserPrivileges_ModuleID") == moduleID
                         select new Modules
                         {
                             ModuleID = helper_repository.CheckForDBNull(rw["UsrFunSt_SubMdlsID"]) ? Convert.ToInt32(rw["UsrFunSt_SubMdlsID"]) : 0,
                             Module_Name = helper_repository.CheckForDBNull(rw["SubMdls_Name"]) ? Convert.ToString(rw["SubMdls_Name"]) : "",
                         }).ToList();
            return lstSbMdls;
        }

        /// <summary>
        /// ADH -- 25/02/2022 -- Updates User Password  Based On Access Permissions  1 for Web and 2 For HHU and 3 For Both
        /// ADH-- 05/16/2024  --  Added var_User_OldWebPswrd to show alert for Password is already used please enter unique password
        /// ADH-- 08/13/2024  -- Commented old password check as sometime it was failing so
        /// ADH-- 11/28/2024  -- sending email to the user need to be done in background because response was taking more time whenever password is updated 
        /// </summary>
        /// <param name="us">Users</param>
        /// <returns>
        /// [Comretvalues] - Updates User Password
        /// </returns>
        public Comretvalues UpdateUsrPswrd(Users us)
        {
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            Comretvalues cmrt = new();
            List<Users> LstUsers = new();
            Users UsrObj = new();
            string hashpassword = "";
            string hashsalt = "";
            List<UserPswrdLog> LstObj = new();
            helper_repository hr = new();
            ConfigurationOps configops = new(_appDflts);
            Addresses adr = new();
            try
            {
                //ADH-- 05/16/2024 to Get All User information
                UsrObj = GetUserInformation(UsrObj).Single(r=>r.UserID == us.UserID);
                if (UsrObj.UserID> 0)
                {
                    (hashpassword, hashsalt) = SecurityService.HashPassword(us.User_NWebPswrd, UsrObj.User_Salt);
                    ////ADH-- 05/16/2024  making  a check using linq query for existing User ID againts the list of user objects to get single existing hash password and hash salt from user table
                    ////UsrObj = LstUsers.Single(s => s.UserID == us.UserID);

                    //////ADH-- 08/05/2024 If any user is active then if admin or manger tries to update the password then update inactivity status back to 1 in db
                    //if(UsrObj.User_InActivity == 2)
                    //{
                    //     UserLog_Insert(UsrObj);
                    //     UsrObj.User_InActivity = 1;
                    //     User_Update(UsrObj);
                    //}
                    ////ADH-- 05/16/2024 Get all User password loh info for exisitng userID
                    //LstObj = GetUserPasswordLog(UsrObj.UserID);
                    //if (LstObj.First().UPL_UserID>0)
                    //{
                    //    //ADH-- 05/16/2024 hash the password which is entered from new Raw password at the time of reseting the password  with the exisitng salt stored in Db 


                    //    //ADH-- 05/16/2024 Match new hashpassword with the list of user password log object if matched then show alert Password is already used please enter unique password else update new password to existing UserID and also insert new record into the User password log table in DB
                    //    if (LstObj.Any(s => s.UPL_Password == hashpassword))
                    //    {
                    //        us.User_WebPswrd = hashpassword;
                    //        hashpassword = "";
                    //    }



                    //}
                    //else
                    //{
                    //    (hashpassword, hashsalt) = SecurityService.HashPassword(us.User_NWebPswrd, UsrObj.User_Salt);
                    //}

                }

                dictionputassvar.Add("int_UserID", (int)DataTypeId.Int);
                dictionputassvar.Add("tyint_Usr_AccessPrmsn", (int)DataTypeId.TinyInt);
                //dictionputassvar.Add("var_User_OldWebPswrd", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_User_NWebPswrd", (int)DataTypeId.VarChar);
                //dictionputassvar.Add("var_User_Salt", (int)DataTypeId.VarChar);
                //dictionputassvar.Add("var_User_NHHUPswrd", (int)DataTypeId.VarChar);


                strbuild.Append("1" + helper_repository.colsep + us.UserID + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + us.User_AccessPrmsn + helper_repository.colsep);

                if (us.User_AccessPrmsn == (byte)helper_repository.LoginAccess.AccessToWeb)
                {
                    //strbuild.Append("3" + helper_repository.colsep + us.User_WebPswrd + helper_repository.colsep);
                    strbuild.Append("3" + helper_repository.colsep + hashpassword);
                    //strbuild.Append("5" + helper_repository.colsep + hashsalt + helper_repository.colsep);
                    //strbuild.Append("5" + helper_repository.colsep + null);
                }
                else if (us.User_AccessPrmsn == (byte)helper_repository.LoginAccess.AccessToHHU)
                {
                    //strbuild.Append("3" + helper_repository.colsep + null + helper_repository.colsep);
                    strbuild.Append("3" + helper_repository.colsep + hashpassword);
                    //strbuild.Append("5" + helper_repository.colsep + null + helper_repository.colsep);
                    //strbuild.Append("5" + helper_repository.colsep + SecurityService.Encrypt(us.User_NHHUPswrd));
                }
                else
                {
                    //strbuild.Append("3" + helper_repository.colsep + us.User_WebPswrd + helper_repository.colsep);
                    strbuild.Append("3" + helper_repository.colsep + hashpassword);
                    //strbuild.Append("5" + helper_repository.colsep + hashsalt + helper_repository.colsep);
                    //strbuild.Append("5" + helper_repository.colsep + SecurityService.Encrypt(us.User_NHHUPswrd));
                }

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.UsrPwd_Update", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

                if (dst1.Tables.Count > 0)
                {
                    cmrt.Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString();
                    if (cmrt.Comm_ErrorDesc.Contains("Success"))
                    {
                        /// ADH -- 14/05/2024 -- Save User Password for new Updated password in UserPswrdLg
                        UserPswrdLog usrpswrdlog = new();
                        usrpswrdlog.UPL_UserID = us.UserID;
                        usrpswrdlog.UPL_Password = hashpassword;
                        usrpswrdlog.UPL_CreatedDt = DateTime.Now;
                        usrpswrdlog.UPL_ExpirationDt = DateTime.Now.AddDays(90);
                        usrpswrdlog.UPL_Salt = hashsalt;
                        UserPswrdLog_Ins(usrpswrdlog);



                        adr = configops.Get_AddressesDtls();
                        if (adr.ADRID > 0)
                        {
                            EmailOptions emloptn = new();
                            emloptn = configops.Get_EmailOptionsDtls();
                            CommChannel chnl = new(_appDflts, emloptn);
                            us.User_WebPswrd = us.User_NWebPswrd;
                            us.User_EmailID = UsrObj.User_EmailID;
                            us.User_FirstName = UsrObj.User_FirstName;
                            us.User_LoginId = UsrObj.User_LoginId;
                            us.User_HHUPswrd = !string.IsNullOrEmpty(UsrObj.User_HHUPswrd)?"1234":"";
                            /// ADH -- 14/05/2024 -- Send email whenever the password is changed
                            Task.Factory.StartNew(() =>
                            {
                                chnl.SendMail_UserCredntals(us, adr, 2);
                            }).ConfigureAwait(false);
                           
                        }



                        //}
                    }
                }
                else
                    cmrt.Comm_ErrorDesc = "-1|Save Failed";
            }
            catch (Exception execp)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(execp, "Internal Server Error - UpdateUsrPswrd", this.GetType().Name);
                cmrt.Comm_ErrorDesc = helper_repository.strinternalerror + " - UpdateUsrPswrd";
            }
            return cmrt;
        }

        /// <summary>
        /// ADH -- 02/03/2022 -- Saves Stocking info
        /// </summary>
        /// <param name="stckng">Users</param>
        /// <returns>
        /// [Comretvalues] - Saves Stocking info
        /// </returns>
        public Comretvalues Stocking_Save(Stocking stckng)
        {
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            Comretvalues cmrt = new();
            try
            {
                //dictionputassvar.Add("int_StckngID", (int)DataTypeId.Int);
                dictionputassvar.Add("var_Stckng_PhoneID", (int)DataTypeId.VarChar);
                dictionputassvar.Add("dec_Stckng_Amount", (int)DataTypeId.Decimal);
                dictionputassvar.Add("tinyint_Stckng_ChrgeReStckngFee", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("int_Stckng_SalesCategoryID", (int)DataTypeId.Int);
                dictionputassvar.Add("int_Stckng_ProductCategoryID", (int)DataTypeId.Int);

                //strbuild.Append("1" + helper_repository.colsep + stckng.StckngID + /helper_repository.colsep);
                strbuild.Append("1" + helper_repository.colsep + stckng.Stckng_PhoneID + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + stckng.Stckng_Amount + helper_repository.colsep);
                strbuild.Append("3" + helper_repository.colsep + stckng.Stckng_ChrgReStckngFee + helper_repository.colsep);
                strbuild.Append("4" + helper_repository.colsep + stckng.SalesCategoryID + helper_repository.colsep);
                strbuild.Append("5" + helper_repository.colsep + stckng.ProductCategoryID);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.Stocking_Save", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

                if (dst1.Tables.Count > 0)
                {
                    cmrt.Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString();
                }
                else
                    cmrt.Comm_ErrorDesc = "-1|Save Failed";
            }

            catch (Exception execp)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(execp, "Internal Server Error - Stocking_Save()", this.GetType().Name);
                cmrt.Comm_ErrorDesc = helper_repository.strinternalerror + "- Stocking_Save()";
            }
            return cmrt;
        }

        /// <summary>
        /// ADH -- 02/03/2022 -- Get All Stocking  Details info
        /// </summary>
        /// <returns>
        /// List[Stocking] - All Stocking Details
        /// </returns>
        public Stocking Get_StockingDtls()
        {
            //List<Stocking> Lststckng = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            Stocking stocking = new();
            try
            {
                //dictionputassvar.Add("int_StockingID", (int)DataTypeId.Int);
                //strbuild.Append("1" + helper_repository.colsep + stckng.StckngID);

                //cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.Get_StockingDtls", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);

                if (dst1.Tables[0].Rows.Count > 0)
                {

                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        stocking = GetAllStockingDetails(dst1);
                    }
                    else
                    {
                        stocking.ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString();
                    }
                }
                else
                {
                    stocking.ErrorDesc = "-1|Save Failed";
                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - Get_StockingDtls()", this.GetType().Name);
                stocking.ErrorDesc = helper_repository.strinternalerror + " - Get_StockingDtls() ";
            }
            return stocking;
        }

        /// <summary>
        /// get stocking details from dataset
        /// </summary>
        /// <param name="dst"></param>
        /// <returns></returns>
        private Stocking GetAllStockingDetails(DataSet dst)
        {
            Stocking stckng = new();


            stckng.StckngID = Convert.ToInt32(dst.Tables[0].Rows[0]["StckngID"]);
            stckng.Stckng_PhoneID = Convert.ToString(dst.Tables[0].Rows[0]["Stckng_PhoneID"]);
            stckng.Stckng_Amount = Convert.ToDecimal(dst.Tables[0].Rows[0]["Stckng_Amount"]);
            stckng.Stckng_ChrgReStckngFee = Convert.ToByte(dst.Tables[0].Rows[0]["Stckng_ChrgeReStckngFee"]);
            stckng.SalesCategoryID = Convert.ToInt32(dst.Tables[0].Rows[0]["Stckng_SalesCategoryID"]);
            stckng.ProductCategoryID = Convert.ToInt32(dst.Tables[0].Rows[0]["Stckng_ProductCategoryID"]);
            stckng.ErrorDesc = "0|Success";
            return stckng;
        }

        /// <summary>
        /// SMR - 03/29/2022 - delete all modules saved for a user
        /// </summary>
        /// <param name="userID">int</param>
        /// <returns>bool</returns>
        private bool DeleteAllModulesForUser(int userID)
        {
            bool BlnDltFlg = false;
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            try
            {
                dictionputassvar.Add("int_UserID", (int)DataTypeId.Int);

                strbuild.Append("1" + helper_repository.colsep + userID);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.UserPrivileges_Dlt", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        BlnDltFlg = true;
                    }
                    else
                    {
                        BlnDltFlg = false;
                    }
                }
                else
                {
                    BlnDltFlg = false;
                }
            }
            catch (Exception x)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new DataSet();
                dstDB = ErrorPublish.ErrorPublish(x, "Internal Server Error - DeleteAllModulesForUser", this.GetType().Name);
                BlnDltFlg = false;
            }

            return BlnDltFlg;
        }

        /// <summary>
        /// Save role, modules, sub modules details for a user
        /// </summary>
        /// <param name="up"></param>
        /// <returns></returns>
        public Comretvalues SaveUserPrivileges(UserRoleWrapper up)
        {
            Comretvalues cmrt = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1;
            S5NTPDBMngt db1 = new(_appDflts);
            string[] arrstrbuld;
            string[] arrspname;
            MySqlCommand[] arrtcmddb;
            int intCount = 0;
            bool BlnDltFlg = false;
            int roleID = 0;
            UserLkUpCRUDOps us = new(_appDflts);
            try
            {
                if (up.LstModules.Count != 0)
                {
                    //Delete Existing modules for role
                    BlnDltFlg = DeleteAllModulesForUser(up.UserPrivileges_UserID);
                }

                if (BlnDltFlg)
                {
                    foreach (Modules m in up.LstModules)
                    {
                        dictionputassvar.Add("int_UserID", (int)DataTypeId.Int);
                        dictionputassvar.Add("int_RoleID", (int)DataTypeId.Int);
                        dictionputassvar.Add("int_ModuleID", (int)DataTypeId.Int);

                        strbuild.Append("1" + helper_repository.colsep + up.UserPrivileges_UserID + helper_repository.colsep);
                        strbuild.Append("2" + helper_repository.colsep + up.RoleId + helper_repository.colsep);
                        strbuild.Append("3" + helper_repository.colsep + m.ModuleID);

                        cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                        dst1 = db1.DBTransact("S5NTP.UserPrivileges_Save", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
                        if (dst1.Tables[0].Rows.Count > 0)
                        {
                            if (dst1.Tables[0].Rows[0][0].ToString() != "-1")
                            {
                                if (m.SbMdlList.Count > 0)
                                {
                                    cmrt = SaveSubModulesforUser(m.SbMdlList, Convert.ToInt32(dst1.Tables[0].Rows[0][0]));
                                    if (cmrt.Comm_ErrorDesc.Contains("-1"))
                                        return cmrt;
                                }
                                cmrt.Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][0].ToString();
                            }
                            else
                            {
                                cmrt.Comm_ErrorDesc = "-1|Module save failed for this user";
                                return cmrt;
                            }
                        }
                        else
                        {
                            cmrt.Comm_ErrorDesc = "-1|Module save failed for this user";
                            return cmrt;
                        }

                        dictionputassvar.Clear();
                        strbuild.Clear();
                        cmddb = new MySqlCommand();
                    }
                }
                else
                {
                    cmrt = new Comretvalues { Comm_ErrorDesc = "-1 | Save Failed" };
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - SaveUserPrivileges", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + " - SaveUserPrivileges" };
            }
            return cmrt;
        }

        /// <summary>
        /// save user privileges for user
        /// </summary>
        /// <param name="lstSbMdls">List<Modules></param>
        /// <param name="UsrPvID">int</param>
        /// <returns>
        /// Comretvalues - save falg
        /// </returns>
        private Comretvalues SaveSubModulesforUser(List<Modules> lstSbMdls, int UsrPvID)
        {
            Comretvalues cmrt = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1;
            S5NTPDBMngt db1 = new(_appDflts);
            string[] arrstrbuld;
            string[] arrspname;
            MySqlCommand[] arrtcmddb;
            int intCount = 0;
            try
            {
                dictionputassvar.Add("int_UserPrivilegesID", (int)DataTypeId.Int);
                dictionputassvar.Add("int_SubMdlsID", (int)DataTypeId.Int);

                List<string> strlistholder = new List<string>();

                arrstrbuld = new string[lstSbMdls.Count];
                arrspname = new string[lstSbMdls.Count];
                arrtcmddb = new MySqlCommand[lstSbMdls.Count];
                foreach (Modules m in lstSbMdls)
                {
                    strbuild.Append("1" + helper_repository.colsep + UsrPvID + helper_repository.colsep);
                    strbuild.Append("2" + helper_repository.colsep + m.ModuleID);

                    cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                    arrstrbuld[intCount] = strbuild.ToString();
                    arrtcmddb[intCount] = cmddb;
                    arrspname[intCount] = "S5NTP.UserFunctionSets_Save";

                    strbuild = new StringBuilder();
                    cmddb = new MySqlCommand();

                    intCount++;
                }
                dst1 = db1.DBTransact(arrspname, arrstrbuld, arrtcmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

                if (dst1.Tables.Count > 0)
                {
                    cmrt.Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString();
                }
                else
                    cmrt.Comm_ErrorDesc = "-1|Save Failed";
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - SaveSubModulesforUser", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + " - SaveSubModulesforUser" };
            }

            return cmrt;
        }

        /// <summary>
        /// ADH -- 30/03/2022 -- Saves User Alarm Notification info
        /// </summary>
        /// <param name="uan">UserAlarmNotification</param>
        /// <returns>
        /// [Comretvalues] - Saves User Alarm Notification info
        /// </returns>
        public Comretvalues UserAlarmNotofication_Save(List<UserAlarmNotification> uan, int UsrID)
        {
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            Comretvalues cmrt = new();
            string[] arrstrbuld;
            string[] arrspname;
            int intCount = 0;
            MySqlCommand[] arrtcmddb;
            try
            {
                //SMR - 03/31/2022 - delete first existing records - then save
                if (UserAlarmNotofication_Delete(UsrID))
                {
                    List<string> strlistholder = new List<string>();

                    arrstrbuld = new string[uan.Count];
                    arrspname = new string[uan.Count];
                    arrtcmddb = new MySqlCommand[uan.Count];

                    dictionputassvar.Add("int_UsrAlrmNtcfID", (int)DataTypeId.Int);
                    dictionputassvar.Add("int_UserID", (int)DataTypeId.Int);
                    dictionputassvar.Add("int_AlarmNotifID", (int)DataTypeId.Int);

                    foreach (UserAlarmNotification u in uan)
                    {

                        //as we are deleteing before save - UsrAlrmNtfctID value will go as 0 always
                        strbuild.Append("1" + helper_repository.colsep + 0 + helper_repository.colsep);
                        strbuild.Append("2" + helper_repository.colsep + UsrID + helper_repository.colsep);
                        strbuild.Append("3" + helper_repository.colsep + u.AlrmNtfctnID);

                        cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                        arrstrbuld[intCount] = strbuild.ToString();
                        arrtcmddb[intCount] = cmddb;
                        arrspname[intCount] = "S5NTP.UserAlarmNtfctn_Save";

                        strbuild = new StringBuilder();
                        cmddb = new MySqlCommand();

                        intCount++;
                    }
                    dst1 = db1.DBTransact(arrspname, arrstrbuld, arrtcmddb, S5NTPDBMngt.IsnLevel.ReadCommited);

                    if (dst1.Tables.Count > 0)
                    {
                        cmrt.Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString();
                    }
                    else
                        cmrt.Comm_ErrorDesc = "-1|Save Failed";
                }
            }

            catch (Exception execp)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(execp, "Internal Server Error - UserAlarmNotofication_Save()", this.GetType().Name);
                cmrt.Comm_ErrorDesc = helper_repository.strinternalerror + "- UserAlarmNotofication_Save()";
            }
            return cmrt;
        }

        /// <summary>
        /// ADH -- 02/03/2022 -- Get UserAlarmNotification Details info Based on UserID
        ///<param name="uan">UserAlarmNotification</param>
        /// </summary>
        /// <returns>
        /// List<UserAlarmNotification> - Get UserAlarmNotification Details info Based on UserID
        /// </returns>
        public List<UserAlarmNotification> Get_UserAlarmNotificationDtls(UserAlarmNotification uan)
        {
            List<UserAlarmNotification> lstAlrmNtfc = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            try
            {
                dictionputassvar.Add("int_UserID", (int)DataTypeId.Int);
                strbuild.Append("1" + helper_repository.colsep + uan.UserAlarmNtfctn_UserID);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.GetUseralarmntfctnByUserID", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);

                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        lstAlrmNtfc = GetUserAlarmNotificationDetails(dst1.Tables[0]);
                    }
                    else
                    {
                        lstAlrmNtfc = new List<UserAlarmNotification> { new UserAlarmNotification { ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() } };
                    }
                }
                else
                {
                    lstAlrmNtfc = new List<UserAlarmNotification> { new UserAlarmNotification { ErrorDesc = "-1|Failed" } };
                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - Get_UserAlarmNotificationDtls()", this.GetType().Name);
                lstAlrmNtfc = new List<UserAlarmNotification> { new UserAlarmNotification { ErrorDesc = helper_repository.strinternalerror + "- Get_UserAlarmNotificationDtls" } };
            }
            return lstAlrmNtfc;
        }

        /// <summary>
        /// get alarm notification details from dataset
        /// </summary>
        /// <param name="dt">DataTable</param>
        /// <returns>List<UserAlarmNotification></returns>
        private List<UserAlarmNotification> GetUserAlarmNotificationDetails(DataTable dt)
        {
            List<UserAlarmNotification> lstAlrmNtfc = new();

            lstAlrmNtfc = (from rw in dt.AsEnumerable()
                           select new UserAlarmNotification
                           {
                               UserAlarmNtfctn_UserID = helper_repository.CheckForDBNull(rw["UserAlarmNtfctn_UserID"]) ? Convert.ToInt32(rw["UserAlarmNtfctn_UserID"]) : 0,
                               AlrmNtfctnID = helper_repository.CheckForDBNull(rw["UserAlarmNtfctn_AlrmNtfctnID"]) ? Convert.ToInt32(rw["UserAlarmNtfctn_AlrmNtfctnID"]) : 0,
                               AlrmNtfctn_Name = helper_repository.CheckForDBNull(rw["AlrmNtfctn_Name"]) ? Convert.ToString(rw["AlrmNtfctn_Name"]) : "",

                               ErrorDesc = "0|Success"
                           }).ToList();
            return lstAlrmNtfc;
        }

        /// <summary>
        /// ADH -- 30/03/2022 -- Delete User Alarm Notification info based on UserID
        /// </summary>
        /// <param name="uan">UserAlarmNotification</param>
        /// <returns>
        /// boolean flag
        /// </returns>
        public bool UserAlarmNotofication_Delete(int UsrId)
        {
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            Comretvalues cmrt = new();
            bool dltFlag = false;
            try
            {
                dictionputassvar.Add("int_UserID", (int)DataTypeId.Int);
                strbuild.Append("1" + helper_repository.colsep + UsrId);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.Useralarmntfctn_Dlt", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

                if (dst1.Tables.Count > 0)
                {
                    //cmrt.Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString();
                    dltFlag = true;
                }
                else
                    //cmrt.Comm_ErrorDesc = "-1|Save Failed";
                    dltFlag = false;
            }

            catch (Exception execp)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(execp, "Internal Server Error - UserAlarmNotofication_Delete()", this.GetType().Name);
                //cmrt.Comm_ErrorDesc = helper_repository.strinternalerror + " - UserAlarmNotofication_Delete()";
                dltFlag = false;
            }
            return dltFlag;

        }

        /// <summary>
        /// ADH -- 14/05/2024 -- Save User Password for every User Save  and password change
        /// </summary>
        /// <param name="usr">Users</param>
        /// <returns>
        /// [Comretvalues] - User Password
        /// </returns>
        public Comretvalues UserPswrdLog_Ins(UserPswrdLog usr)
        {
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            Comretvalues cmrt = new();

            try
            {
                dictionputassvar.Add("int_UPL_UserID", (int)DataTypeId.Int);
                dictionputassvar.Add("var_UPL_Password", (int)DataTypeId.VarChar);
                dictionputassvar.Add("dt_UPL_CreatedDt", (int)DataTypeId.DateTime);
                dictionputassvar.Add("dt_UPL_ExpirationDt", (int)DataTypeId.DateTime);
                dictionputassvar.Add("var_UPL_Salt", (int)DataTypeId.VarChar);


                strbuild.Append("1" + helper_repository.colsep + usr.UPL_UserID + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + usr.UPL_Password + helper_repository.colsep);
                strbuild.Append("3" + helper_repository.colsep + usr.UPL_CreatedDt + helper_repository.colsep);
                strbuild.Append("4" + helper_repository.colsep + usr.UPL_ExpirationDt + helper_repository.colsep);
                strbuild.Append("5" + helper_repository.colsep + usr.UPL_Salt);


                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.UsrPswrdLog_Ins", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

                if (dst1.Tables[0].Rows.Count > 0)
                {
                    cmrt = new Comretvalues { Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() };

                }
                else
                {
                    cmrt = new Comretvalues { Comm_ErrorDesc = "-1|Save Failed" };
                }
            }
            catch (Exception execp)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(execp, "Internal Server Error - UserPswrdLog_Ins", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + " - UserPswrdLog_Ins" };
            }
            return cmrt;
        }

        /// <summary>
        /// SMR -- 16/02/2022 -- Get All Individual UserPassword log Information based on UserID
        /// </summary>
        /// <param name="UserID">Users</param>
        /// <returns>
        /// [List(UserPswrdLog)] - List of UserPswrdLog
        /// </returns>
        public List<UserPswrdLog> GetUserPasswordLog(int UserID)
        {
            List<UserPswrdLog> LstUsr = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            try
            {
                dictionputassvar.Add("int_UserID", (int)DataTypeId.Int);

                strbuild.Append("1" + helper_repository.colsep + UserID);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.GetUserPswrdlog", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        LstUsr = GetAllUserPswrdInfo(dst1.Tables[0]);
                    }
                    else
                    {
                        LstUsr = new List<UserPswrdLog>
                                        { new UserPswrdLog
                                            {
                                                ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + " | " + dst1.Tables[0].Rows[0][1].ToString()
                                            }
                                        };
                    }
                }
                else
                {
                    LstUsr = new List<UserPswrdLog>
                                   {
                                        new UserPswrdLog { ErrorDesc = "-1 | No data found" }
                                    };
                }
            }
            catch (Exception x)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new DataSet();
                dstDB = ErrorPublish.ErrorPublish(x, "Internal Server Error - GetUserPasswordLog", this.GetType().Name);
                LstUsr = new List<UserPswrdLog>
                                {
                                    new UserPswrdLog { ErrorDesc = helper_repository.strinternalerror + " - GetUserPasswordLog" }
                                };
            }

            return LstUsr;
        }

        /// <summary>
        /// ADH - 05/16/2024 - Extract and bind to list UserPswrdLog obj for a particular userID
        /// </summary>
        /// <param name="dt"></param>
        /// <returns></returns>
        private List<UserPswrdLog> GetAllUserPswrdInfo(DataTable dt)
        {
            List<UserPswrdLog> LstUsr = new();
            LstUsr = (from rw in dt.AsEnumerable()
                      select new UserPswrdLog()
                      {

                          UPLID = helper_repository.CheckForDBNull(rw["UPLID"]) ? Convert.ToInt32(rw["UPLID"]) : 0,
                          UPL_UserID = helper_repository.CheckForDBNull(rw["UPL_UserID"]) ? Convert.ToInt32(rw["UPL_UserID"]) : 0,
                          UPL_Password = helper_repository.CheckForDBNull(rw["UPL_Password"]) ? Convert.ToString(rw["UPL_Password"]) : "",
                          UPL_Salt = helper_repository.CheckForDBNull(rw["UPL_Salt"]) ? Convert.ToString(rw["UPL_Salt"]) : "",

                          ErrorDesc = "0 | Success"
                      }).ToList();
            return LstUsr;
        }


        /// <summary>
        /// ADH -- 24/05/2024 -- Update User for InActivity,Lckouttm,FailedAttempts
        /// tyint_User_InActivity
        /// </summary>
        /// <param name="usr">Users</param>
        /// <returns>
        /// Comretvalues - User 
        /// </returns>
        public Comretvalues User_Update(Users usr)
        {
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            Comretvalues cmrt = new();

            try
            {
                dictionputassvar.Add("dt_User_LckOutEndTm", (int)DataTypeId.DateTime);
                dictionputassvar.Add("tyint_User_FledLgnAttmpts", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("int_UserID", (int)DataTypeId.Int);
                dictionputassvar.Add("tyint_User_InActivity", (int)DataTypeId.TinyInt);
               


                strbuild.Append("1" + helper_repository.colsep + usr.User_LckOutEndTm + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + usr.User_FledLgnAttmpts + helper_repository.colsep);
                strbuild.Append("3" + helper_repository.colsep + usr.UserID + helper_repository.colsep);
                strbuild.Append("4" + helper_repository.colsep + usr.User_InActivity);


                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.User_Updt", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

                if (dst1.Tables[0].Rows.Count > 0)
                {
                    cmrt = new Comretvalues { Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() };

                }
                else
                {
                    cmrt = new Comretvalues { Comm_ErrorDesc = "-1|Save Failed" };
                }
            }
            catch (Exception execp)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(execp, "Internal Server Error - User_Update", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + " - User_Update" };
            }
            return cmrt;
        }

        /// <summary>
        /// ADH -- 11/14/2024 -- Update HHU user inactivity status
        /// </summary>
        /// <param name="usr">Users</param>
        /// <returns>
        /// Comretvalues - User 
        /// </returns>
        public Comretvalues UserHHU_Update(Users usr)
        {
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            Comretvalues cmrt = new();

            try
            {
                dictionputassvar.Add("int_UserID", (int)DataTypeId.Int);
                dictionputassvar.Add("tyint_User_HHU_InActivity", (int)DataTypeId.TinyInt);


                strbuild.Append("1" + helper_repository.colsep + usr.UserID + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + usr.UserLog_HHU_InAcitivty);


                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.UsrHhu_Active", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

                if (dst1.Tables[0].Rows.Count > 0)
                {
                    cmrt = new Comretvalues { Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() };

                }
                else
                {
                    cmrt = new Comretvalues { Comm_ErrorDesc = "-1|Save Failed" };
                }
            }
            catch (Exception execp)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(execp, "Internal Server Error - UserHHU_Update", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + " - UserHHU_Update" };
            }
            return cmrt;
        }


    }
}
