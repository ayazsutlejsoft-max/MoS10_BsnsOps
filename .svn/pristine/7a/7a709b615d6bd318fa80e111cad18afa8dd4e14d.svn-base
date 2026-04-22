

namespace NTPS5.BsnsOps.Model
{
    public class Comretvalues : ISessionId, IUserID
    {
     
        public string? SessionId { get; set; }
        public string? Comm_ErrorDesc { get; set; }
        public int UserID { get; set; }
       
    }

    public class BarCommandStub : IBarCommandStub, ISessionId, IUserID, IErrorDesc, IBarCommandStub1
    {
        public long BCSID { get; set; }
        public string? BCS_Requstor { get; set; }
        public string? BCS_IPAddrs { get; set; }
        public string? BCS_CmdType { get; set; }
        public string? BCS_SubCmdType { get; set; }
        public int BCS_BarID { get; set; }
        public string? BCS_RoomId { get; set; }
        public int BCS_SeqN { get; set; }
        public string? BCS_CmdObj { get; set; }
        public string? BCS_CmdStr { get; set; }
        public string? BCS_Session { get; set; }
        public byte BCS_ReadSts { get; set; }
        public byte BCS_CmdSts { get; set; }
        public string? BCS_Guid { get; set; }
        public DateTime BCS_CrntStmp { get; set; }
        public string? SessionId { get; set; }
        public string? ErrorDesc { get; set; }
        public int UserID { get; set; }

        //SMR - 20/09/2022 - added to carry the actual class obj of every command
        public dynamic? OrgCmdObj { get; set; }
    }

    //carries bar status info
    public class BarSts : IBarStatus, ISessionId, IUserID, IErrorDesc
    {
        public int BSID { get; set; }
        public int BS_BarID { get; set; }
        public byte BS_Sts { get; set; }
        public DateTime BS_TimeStamp { get; set; }
        public string? SessionId { get; set; }
        public string? ErrorDesc { get; set; }
        public int UserID { get; set; }
    }

    public class BarCmdWrpr : IBarCmd, IBarCmd1, ISessionId, IUserID, IErrorDesc, ISessionToken
    {
        public string? BCW_RmIds { get; set; }
        public string? BCW_CmdTyp { get; set; }
        public string? BCS_SubCmdType { get; set; }
        //Receive the source of Command
        public string? BCS_CmdSrc { get; set; }
        public string? SessionId { get; set; }
        public string? ErrorDesc { get; set; }
        public int UserID { get; set; }
        public string? Token { get; set; }
        public byte BCW_SkipRfl { get; set; } /* 1 - checked , 2 - Unchecked*/
        public byte BCW_Reset { get; set; } // 0 - None, 1 - Reset

        // Madhu -- 08/oct/2025 -- Added int array for barstatuslkup ids
        public int[] BarStsLkupIds { get; set; }
    }

    public class BarCmdStbWrprSrvc : ISessionId, IUserID, IErrorDesc
    {
        public BarCmdWrpr? BrcmdStbObj { get; set; }

        public ApplicationDefaults? appDflts { get; set; }
        public string? SessionId { get; set; }
        public string? ErrorDesc { get; set; }
        public int UserID { get; set; }
    }

 
    public class CipherMaster: ICipherMaster
    {
        public string? EncryptData { get; set; }

        //public string? DecryptData { get; set; }
        public string? Token { get; set; }
        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }
        public int UserID { get; set; }
    }

}
