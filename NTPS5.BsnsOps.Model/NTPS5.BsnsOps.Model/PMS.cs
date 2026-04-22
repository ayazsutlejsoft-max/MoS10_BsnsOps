

namespace NTPS5.BsnsOps.Model
{
    public  class PMSLog : IPMSLog, ISessionId, IErrorDesc,IUserID
    {
        public long PMSLOGID { get; set; }
        public string PMSLOG_Bytes { get; set; }
        public string PMSLOG_Data { get; set; }
        public int PMSLOG_SentBy { get; set; }
        public int PMSLOG_CmdTyp { get; set; }
        public DateTime PMSLOG_TimeStmp { get; set; }
        public int UserID { get; set; }
        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }
    }
}
