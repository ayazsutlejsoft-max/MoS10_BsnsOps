

namespace NTPS5.BsnsOps.Model.Events
{
    public class RoomBarInventoryLocation : IRoomBarInventoryLocation, IBarIDNum, IErrorDesc, ISessionId, IUserID, IBarMenuId, IRmBrInvId
    {
        public long RmBrInvLcId { get; set; }
        public int RmBrInvLc_BrMnuLocId { get; set; }
        public int RmBrInvLc_SensorState { get; set; }
        public LocationState? RmBrInvLc_RmLocSte { get; set; }
        public string? Bar_barId { get; set; }
        public int RmBrInvLc_BarID { get; set; }
        public DateTime RmBrInvLc_ExpLstRfld { get; set; }
        public DateTime RmBrInvLc_ExpDt { get; set; }
        public byte RmBrInvLc_InspctMde { get; set; }

        public int BarMenuId { get; set; }
        public long RmBrInvId { get; set; }
        public Product RmBrInvLc_ProdInfo { get; set; }
        public BarLocation RmBrInvLc_BarLocInfo { get; set; }

        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }
        public int UserID { get; set; }
        
    }

    public class RoomBarInventory : IRoomBarInventory, IErrorDesc, ISessionId, IUserID, IBarMenuId
    {
        public long RmBrInvId { get; set; }
        public int RmBrInv_RoomID { get; set; }
        public int RmBrInv_BarId { get; set; }
        public int RmBrInv_ProductId { get; set; }
        public int RmBrInv_QtyInBar { get; set; }
        public int BarMenuId { get; set; }
        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }
        public int UserID { get; set; }
    }


    public class ProductDtls_Inspect: IErrorDesc, ISessionId, IUserID, IProductDtls_Inspect
    {
        public int RmBrInv_ProductId { get; set; }
        public byte RmBrInvLc_InspctMde { get; set; }
        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }
        public int UserID { get; set; }
    }

    public class RoomBarInventory_Inspect: IErrorDesc, ISessionId, IUserID
    {
        public List<int> Lst_RoomId { get; set; }
       public List<ProductDtls_Inspect> Lst_productDtls_Inspects { get; set; }
        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }
        public int UserID { get; set; }
    }

    public class Inspect_Record : IErrorDesc, ISessionId, IUserID
    {
        public int Inspct_Roomset { get; set; }
        public List<string> Inspct_RoomPrdInfo { get;set; }
        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }
        public int UserID { get; set; }
    }

}
