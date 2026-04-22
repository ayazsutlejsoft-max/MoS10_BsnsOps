namespace NTPS5.BsnsOps.Model
{
    [Dapper.Contrib.Extensions.Table("roles")]
    public class Roles : IErrorDesc, IRoles, ISessionId,
        IUserID
    {
        [Dapper.Contrib.Extensions.Key]
        public int RoleId { get; set; }
        public string? Role_Name { get; set; }
        [Dapper.Contrib.Extensions.Write(false)]
        public string? ErrorDesc { get; set; }
        [Dapper.Contrib.Extensions.Write(false)]
        public string? SessionId { get; set; }

        [Dapper.Contrib.Extensions.Write(false)]
        public int UserID { get; set; }
    }

    [Dapper.Contrib.Extensions.Table("modules")]
    public class Modules : IErrorDesc, IModules, ISessionId, IUserID
    {
        [Dapper.Contrib.Extensions.Key]
        public int ModuleID { get; set; }
        public string? Module_Name { get; set; }

        [Dapper.Contrib.Extensions.Write(false)]
        public List<Modules>? SbMdlList { get; set; }

        [Dapper.Contrib.Extensions.Write(false)]
        public string? ErrorDesc { get; set; }
        [Dapper.Contrib.Extensions.Write(false)]
        public string? SessionId { get; set; }

        [Dapper.Contrib.Extensions.Write(false)]
        public int UserID { get; set; }
    }
    public class Language : ILanguage, ISessionId, IUserID
    {
        public int LangId { get; set; }
        public string? Lang_Desc { get; set; }
        public string? SessionId { get; set; }

        public int UserID { get; set; }
    }
    public class RolePrivileges : IErrorDesc, IRolePrivileges, IRoles,ISessionId, IUserID
    {
        public int RolePrivilegesID { get; set; }
        public int RoleId { get; set; }
        public string? Role_Name { get; set; }
        public List<Modules>? LstModules { get; set; }
        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }

        public int UserID { get; set; }
    }

    public class RoleWrapper : IRoles, IErrorDesc, ISessionId, IUserID
    {
        public int RoleId { get; set; }
        public string? Role_Name { get; set; }
        public List<Modules>? LstModules { get; set; }
        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }

        public int UserID { get; set; }
    }

    public class UserRoleWrapper : IRoles, IErrorDesc, ISessionId, IUserID, IUserPrivileges_UserID
    {
        public int UserPrivileges_UserID { get; set; }
        public int RoleId { get; set; }
        public string? Role_Name { get; set; }
        public List<Modules>? LstModules { get; set; }
        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }

        public int UserID { get; set; }
    }

    public class Users : IErrorDesc, IUsers, IRoles, ILanguage, ISessionId
    {
        public int UserID { get; set; }
        public int RoleId { get; set; }
        public string? Role_Name { get; set; }
        public int LangId { get; set; }
        public string? Lang_Desc { get; set; }
        public string? User_FirstName { get; set; }
        public string? User_MiddleName { get; set; }
        public string? User_LastName { get; set; }
        public byte User_EmlLgnFlg { get; set; }
        public string? User_EmailID { get; set; }
        public string? User_LoginId { get; set; }
        public byte User_AccessPrmsn { get; set; }

        public string? User_NWebPswrd { get; set; }
        public string? User_NHHUPswrd { get; set; }
        public string? User_WebPswrd { get; set; }
        public string? User_HHUPswrd { get; set; }
        public string? User_MobileNo { get; set; }
        public string? User_LogBrowser { get; set; }
        public DateTime User_LastLogin { get; set; }

        //SMR - 03/29/2021 - parameter for user function set
        public UserRoleWrapper? UsrFuncSet { get; set; }

        //SMR - 02/31/2021 - parameter for user alarm notification
        public List<UserAlarmNotification>? LstUsrAlrm { get; set; }
        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }
        public int lggdInUserId { get; set; }
        public byte User_IsNotify { get; set; }

        public DateTime User_PswrdExtnDt { get; set; }

        public byte User_InActivity { get; set; }

        public string? User_Salt { get; set; }
        public byte User_FledLgnAttmpts { get; set; }
        public DateTime User_LckOutEndTm { get; set; }
        public DateTime UserLog_HHU_LstLgn { get; set; }
        public byte UserLog_HHU_InAcitivty { get; set; }
    }
    /// <summary>
    /// Stocking for User
    /// </summary>
    public class Stocking : IStocking,IErrorDesc,ISessionId, IUserID, ISalesCategory,IProductCategory
    {
        public int StckngID { get; set; }
        public string? Stckng_PhoneID { get; set; }
        public decimal Stckng_Amount { get; set; }
        public byte Stckng_ChrgReStckngFee { get; set; }

        public int SalesCategoryID { get; set; }
        public string? SalesCategory_Name { get; set; }
        public long SaleCategory_TransactionCode { get; set; }

        public int ProductCategoryID { get; set; }

        public string? ProductCategory_Name { get; set; }

        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }

        public int UserID { get; set; }

    }

    
    [Dapper.Contrib.Extensions.Table("alarmnotification")]
    public class AlarmNotification : IAlarmNotification,IErrorDesc,ISessionId,IUserID
    {
        
        [Dapper.Contrib.Extensions.Key]
        public int AlrmNtfctnID { get; set; }
        public string? AlrmNtfctn_Name { get; set; }

        [Dapper.Contrib.Extensions.Write(false)]
        public string? ErrorDesc { get; set; }

        [Dapper.Contrib.Extensions.Write(false)]
        public string? SessionId { get; set; }

        [Dapper.Contrib.Extensions.Write(false)]
        public int UserID { get; set; }
    }

    public class UserAlarmNotification : IUserAlarmNotification, IErrorDesc, ISessionId,IUserID, IAlarmNotification
    {
        public int UsrAlrmNtfctID { get; set; }
        public int UserAlarmNtfctn_UserID { get; set; }

        public int AlrmNtfctnID { get; set; }
        public string? AlrmNtfctn_Name { get; set; }

        public int UserID { get; set; }
        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set;}
    }

    public class UserPswrdLog: IUserPswrdLog, IErrorDesc, ISessionId
    {
        public int UPLID { get; set; }
        public int UPL_UserID { get; set; }

        public string? UPL_Password { get; set; }
        public DateTime UPL_CreatedDt { get; set; }
        public DateTime UPL_ExpirationDt { get; set; }

        public string? UPL_Salt { get; set; }
        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }
    }
}
