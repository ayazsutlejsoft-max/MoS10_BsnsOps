namespace NTPS5.BsnsOps.Model
{
    public class ZigbeeParams : IZigbeeParams, IUserID, ISessionId, IErrorDesc
    {
        public int ZbPrms_ID { get; set; }
        public int HostCommTimeout { get; set; }
        public int HostConnTimeout { get; set; }
        public int EventPollTime { get; set; }
        public string? HostIPAddress { get; set; }
        public int RegisterPeriod { get; set; }
        public int UserID { get; set; }
        public string? SessionId { get; set; }
        public string? ErrorDesc { get; set; }
    }
}
