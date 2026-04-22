using NTPS5.BsnsOps.Model.Events;


namespace NTPS5.BsnsOps.Model
{
    public class WebAttendant : IWebAttendant, IRoomFilter, IRefillId, IRoomSetcomm, IErrorDesc, ISessionId , IUserID, IRoomId
    {
        public int RoomId { get; set; }
        public string Room_Number { get; set; }
        public byte RmPms_Sts { get; set; }
        public string? RmRngStrt { get; set; }
        public string? RmRngEnd { get; set; }
        public string? RmPreFx { get; set; }
        public string? RmSuFx { get; set; }
        public long RefillId { get; set; }
        public int RoomSetID { get; set; }
        public List<WebAttendantBar>? webAttendantBars { get; set; }
        public string? ErrorDesc { get; set; }
       public  string? SessionId { get; set; }
        public int UserID { get; set; }
        public bool priority { get; set; }
        public byte AttdntREnt_StckngFee { get; set; }
    }

    public class WebAttendantFilter : IErrorDesc, ISessionId, IUserID, IRflData
    {
        public List<RoomSet> LstRmSet { get; set; }
        public List<Refill> LstRfl { get; set; }

        public int refilled { get; set; }
        public int scheduled { get; set; }
        public string elapsed { get; set; }
        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }
        public int UserID { get; set; }
    }

    public class WebAttendantBar : IWebAttendantBar, IBarid
    {
        public int Barid { get; set; }
        public string RmBar_BarID { get; set; }
        public byte Bar_refillReason { get; set; }
        public string Bar_refillReason_str { get; set; }
        public byte Bar_refillStatus { get; set; }
        public string Bar_refillStatus_str { get; set; }
        public DateTime Bar_lastRefilled { get; set; }
        public string? Room_last_refilled_by { get; set; }
        public string? Room_scheduled_to { get; set; }
    }

    public class AdhocWebAttendant : IAdhocWebAttendant, IRoomId, IBarIDNum, IRefillId, IErrorDesc, ISessionId, IUserID
    {
        public int RoomId { get; set; }
        public string? Bar_barId { get; set; }
        public int PrdID { get; set; }
        public int PrdQty { get; set; }
        public long RefillId { get; set; }
        public decimal SrvcChrgTax { get; set; }
        public decimal SrvcChrgPrctg { get; set; }
        public decimal ExtendedPrice { get; set; }
        public decimal LineTotal { get; set; }
        public byte UsedHHPrice { get; set; }
        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }
        public int UserID { get; set; }
    }

    public class WebAttendantSellOrRfl : IWebAttendantSellOrRfl, IBarid, IErrorDesc, ISessionId, IUserID
    {
        public int PrdID { get; set; }
        public string Prd_Name { get; set; }
        public int ParLvl { get; set; }
        public int QtyInBar { get; set; }
        public int QtyInStck { get; set; }
        public int QtyAdhoc { get; set; }
        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }
        public int UserID { get; set; }
        public int Barid { get; set; }
    }
}
