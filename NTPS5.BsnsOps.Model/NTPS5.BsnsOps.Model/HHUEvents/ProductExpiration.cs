
namespace NTPS5.BsnsOps.Model.HHUEvents
{
    public class ProductExpiration: IProductExpiration
    {
        public int PrdExpID { get; set; }
        public long RmBrInvLocId { get; set; }
        public int RmBrInv_RoomID { get; set; }
        public string? Bar_barId { get; set; }
        public int RmBrInv_ProductId { get; set; }
        public DateTime? RmBrInvLoc_ExptnDt { get; set; }
        public DateTime PrdExp_CurrentTimeStamp { get; set; }
    }
}
