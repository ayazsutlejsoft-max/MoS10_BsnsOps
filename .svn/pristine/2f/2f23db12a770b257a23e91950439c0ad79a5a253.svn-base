using MySql.Data.MySqlClient;
using NTPS5.BsnsOps.Model;
using S5NTP.DBManagement;
using S5NTP.ErrorPublisher;
using S5NTP.MySQLCmdPrms;
using S5NTP.ResourcesBsnsOps;
using System.Data;
using System.Text;

namespace UserBsnsOps
{
    public class UserLkUpCRUDOps : MySQLCmdRet
    {
        private ApplicationDefaults _appDflts;
        public UserLkUpCRUDOps(ApplicationDefaults applicationDefaults)
        {
            _appDflts = applicationDefaults;
        }

        /// <summary>
        /// SMR -- 16/02/2022 -- Get All Roles Details and Individual Role based on ID
        /// </summary>
        /// <param name="role">Roles</param>
        /// <returns>
        /// List[Roles] - List data - having one or more Role info
        /// </returns>
        public List<Roles> GetAllRoles(Roles role)
        {
            DapperORM dpr = new(_appDflts);
            List<Roles> LstRoles = new();
            try
            {
                LstRoles = dpr.GetAllRecordsGenericList<Roles>().Cast<Roles>().ToList();
                if (LstRoles.Count > 0)
                {
                    if (role.RoleId != 0)
                    {
                        role = LstRoles.SingleOrDefault(i => i.RoleId == role.RoleId);
                        role.ErrorDesc = "0 | Success";
                        LstRoles.Clear();
                        LstRoles.Add(role);
                    }
                    LstRoles.FirstOrDefault().ErrorDesc = "0 | Success";
                }
                else
                {
                    LstRoles = new List<Roles> { new Roles { ErrorDesc = "-1 | No data found" } };
                }
            }
            catch (Exception execp)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(execp, "Internal Server Error - GetAllRoles", this.GetType().Name);
                LstRoles = new List<Roles> { new Roles { ErrorDesc = helper_repository.strinternalerror + " - GetAllRoles" } };
            }
            return LstRoles;
        }

        /// <summary>
        /// SMR -- 16/02/2022 -- Insert or Update Roles Info
        /// </summary>
        /// <param name="role">Roles</param>
        /// <returns>
        /// [Comretvalues] - Flag (success/fail)
        /// </returns>
        public Comretvalues Roles_Save(Roles RoleObj)
        {
            Comretvalues Cmrt = new();
            DapperORM dpr = new(_appDflts);
            try
            {
                if (RoleObj.RoleId > 0)
                {
                    int  affectedFlag = dpr.UpdateGeneric<Roles>(RoleObj);
                    if (affectedFlag==0)
                        Cmrt = new Comretvalues { Comm_ErrorDesc = RoleObj.RoleId + "| Roles Updated Successfully" };
                    else if (affectedFlag == -3)
                    Cmrt = new Comretvalues { Comm_ErrorDesc = "-1|Duplicate User Role" };
                    else
                        Cmrt = new Comretvalues { Comm_ErrorDesc = "-1|Roles Update Failed" };
                }
                else
                {
                    int affectedRowId = dpr.InsertGeneric<Roles>(RoleObj);
                    if (affectedRowId > 0)
                        Cmrt = new Comretvalues { Comm_ErrorDesc = affectedRowId + "|Roles Added Successfully" };
                    else if (affectedRowId == -3)
                        Cmrt = new Comretvalues{Comm_ErrorDesc = "-1|Duplicate User Role"};
                    else
                        Cmrt = new Comretvalues { Comm_ErrorDesc = "-1|Roles Insert Failed" };
                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new S5NTPErrorPublisher(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - Roles_Save", this.GetType().Name);
                Cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + " - Roles_Save" };
            }
            return Cmrt;
        }

        /// <summary>
        /// SMR -- 17/02/2022 -- Get All Module Details and Individual Module based on ID
        /// </summary>
        /// <param name="mod">Modules</param>
        /// <returns>
        /// List[Modules] - List data - having one or more Modules info
        /// </returns>
        public List<Modules> GetAllModules(Modules mod)
        {
            DapperORM dpr = new(_appDflts);
            List<Modules> LstModules = new();
            try
            {
                LstModules = dpr.GetAllRecordsGenericList<Modules>().Cast<Modules>().ToList();
                if (LstModules.Count > 0)
                {
                    if (mod.ModuleID != 0)
                    {
                        mod = LstModules.SingleOrDefault(i => i.ModuleID == mod.ModuleID);
                        mod.ErrorDesc = "0 | Success";
                        LstModules.Clear();
                        LstModules.Add(mod);
                    }
                    LstModules.FirstOrDefault().ErrorDesc = "0|Success";
                }
                else
                {
                    LstModules = new List<Modules> { new Modules { ErrorDesc = "-1|No data found" } };
                }
            }
            catch (Exception execp)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(execp, "Internal Server Error - GetAllRoles", this.GetType().Name);
                LstModules = new List<Modules> { new Modules { ErrorDesc = helper_repository.strinternalerror + " - GetAllRoles" } };
            }
            return LstModules;
        }

        /// <summary>
        /// SMR - 03/29/2022 - get all the modules with its associated sub modules
        /// </summary>
        /// <param name="mod">Modules</param>
        /// <returns>
        /// [List<Modules>] - list of submodules for every modules
        /// </returns>
        public List<Modules> GetAllModulesWithSubModules(Modules mod)
        {
            List<Modules> LstModules = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            try
            {
                dst1 = db1.DBTransact("S5NTP.Get_MdlsWithSbMdlsAll", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        LstModules = GetAllModulesWithAssociatedSubModules(dst1);
                    }
                    else
                    {
                        LstModules = new List<Modules> { new Modules { ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() } };
                    }
                }
            }
            catch (Exception execp)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(execp, helper_repository.strinternalerror + " - GetAllModulesWithSubModules", this.GetType().Name);
                LstModules = new List<Modules> { new Modules { ErrorDesc = helper_repository.strinternalerror + " - GetAllModulesWithSubModules" } };
            }
            return LstModules;
        }

        /// <summary>
        /// Get All the modules detailed list
        /// </summary>
        /// <param name="dst1">DataSet</param>
        /// <returns>
        /// [List<Modules>]
        /// </returns>
        private List<Modules> GetAllModulesWithAssociatedSubModules(DataSet dst1)
        {
            List<Modules> LstModules = new();
            LstModules = (from rw in dst1.Tables[0].AsEnumerable()
                          select new Modules
                          {
                              ModuleID = helper_repository.CheckForDBNull(rw["ModuleID"]) ? Convert.ToInt32(rw["ModuleID"]) : 0,
                              Module_Name = helper_repository.CheckForDBNull(rw["Module_Name"]) ? Convert.ToString(rw["Module_Name"]) : "",
                              SbMdlList = GetSubmoduleList(dst1.Tables[1], Convert.ToInt32(rw["ModuleID"])),
                              ErrorDesc = "0|Success"
                          }).ToList();
            return LstModules;
        }

        /// <summary>
        /// Get All the submodules for  a module
        /// </summary>
        /// <param name="dataTable">datatable</param>
        /// <returns>
        /// [List<Modules>]
        /// </returns>
        private List<Modules> GetSubmoduleList(DataTable dataTable, int moduleId)
        {
            List<Modules> LstSbModules = new();
            LstSbModules = (from rw in dataTable.AsEnumerable()
                            where rw.Field<int>("SubMdls_ModuleID") == moduleId
                            select new Modules
                            {
                                ModuleID = helper_repository.CheckForDBNull(rw["SubMdlsID"]) ? Convert.ToInt32(rw["SubMdlsID"]) : 0,
                                Module_Name = helper_repository.CheckForDBNull(rw["SubMdls_Name"]) ? Convert.ToString(rw["SubMdls_Name"]) : "",
                                ErrorDesc = "0|Success"
                            }).ToList();
            return LstSbModules;
        }

        /// <summary>
        /// SMR -- 17/02/2022 -- Insert or Update Module Info
        /// </summary>
        /// <param name="mod">Modules</param>
        /// <returns>
        /// [Comretvalues] - Flag (success/fail)
        /// </returns>
        public Comretvalues Modules_Save(Modules mod)
        {
            Comretvalues Cmrt = new();
            DapperORM dpr = new(_appDflts);
            try
            {
                if (mod.ModuleID > 0)
                {
                    int  affectedFlag = dpr.UpdateGeneric<Modules>(mod);
                    if (affectedFlag==0)
                        Cmrt = new Comretvalues { Comm_ErrorDesc = mod.ModuleID + "|Module Updated Successfully" };
                    else if (affectedFlag == -3)
                        Cmrt = new Comretvalues { Comm_ErrorDesc = "-3 | Duplicate Module Name Name" };
                    else
                        Cmrt = new Comretvalues { Comm_ErrorDesc = "-1|Module Update Failed" };
                }
                else
                {
                    int affectedRowId = dpr.InsertGeneric<Modules>(mod);
                    if (affectedRowId > 0)
                        Cmrt = new Comretvalues { Comm_ErrorDesc = affectedRowId + "|Module Added Successfully" };
                    else if (affectedRowId == -3)
                        Cmrt = new Comretvalues { Comm_ErrorDesc = "-3 | Duplicate Module Name Name" };
                    else
                        Cmrt = new Comretvalues { Comm_ErrorDesc = "-1|Module Insert Failed" };
                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new S5NTPErrorPublisher(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - Modules_Save", this.GetType().Name);
                Cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + " - Modules_Save" };
            }
            return Cmrt;
        }

        /// <summary>
        /// ADH -- 30/03/2022 -- Get All AlarmNotification Details and Individual AlarmNotification based on ID
        /// </summary>
        /// <param name="an">AlarmNotification</param>
        /// <returns>
        /// List[AlarmNotification] - List data - having one or more AlarmNotification info
        /// </returns>
        public List<AlarmNotification> GetAllAlarmNotification(AlarmNotification an)
        {
            DapperORM dpr = new(_appDflts);
            List<AlarmNotification> Lstan = new();
            try
            {
                Lstan = dpr.GetAllRecordsGenericList<AlarmNotification>().Cast<AlarmNotification>().ToList();
                if (Lstan.Count > 0)
                {
                    if (an.AlrmNtfctnID != 0)
                    {
                        an = Lstan.SingleOrDefault(i => i.AlrmNtfctnID == an.AlrmNtfctnID);
                        an.ErrorDesc = "0 | Success";
                        Lstan.Clear();
                        Lstan.Add(an);
                    }
                    Lstan.FirstOrDefault().ErrorDesc = "0 | Success";
                }
                else
                {
                    Lstan = new List<AlarmNotification> { new AlarmNotification { ErrorDesc = "-1 | No data found" } };
                }
            }
            catch (Exception execp)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(execp, "Internal Server Error - GetAllAlarmNotification", this.GetType().Name);
                Lstan = new List<AlarmNotification> { new AlarmNotification { ErrorDesc = helper_repository.strinternalerror + " - GetAllAlarmNotification" } };
            }
            return Lstan;
        }
    }
}
