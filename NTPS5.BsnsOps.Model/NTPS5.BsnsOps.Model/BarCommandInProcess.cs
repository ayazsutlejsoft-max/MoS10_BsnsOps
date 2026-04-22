using NTPS5.BsnsOps.Model.Events;


namespace NTPS5.BsnsOps.Model
{
    public class BarCommandInProcess_SS : IBarCommandInProcess_SS, ISessionId, IUserID, IErrorDesc    
    {
        public string? SessionId { get; set; }
        public string? ErrorDesc { get; set; }
        public int UserID { get; set; }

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
        public DateTime BCS_ExpirationTime { get; set; }
        public DateTime BCS_CrntStmp { get; set; }
        public int BCS_commandRetry { get; set; }


        //SMR - 20/09/2022 - added to carry the actual class obj of every command
        public dynamic? BCS_OrgCmdObj { get; set; }

        //Hold Command Status For each command
        public CommandStatus BCS_CmdStsVal { get; set; }

    }

    //Holds command status based on statusValue Enum and keep on updating during Bar Communication respectively.
    //public class CommandStatusMdl : ICommandStatus
    //{
    //    public int CmdSts_RoomId { get; set; }
    //    public string CmdSts_BarId { get; set; }
    //    public StatusValue CmdSts_Status { get; set; }
    //    public int CmdSts_Sequence { get; set; }
    //    public bool CmdSts_IsCompoundMessage { get; set; }
    //}
}
