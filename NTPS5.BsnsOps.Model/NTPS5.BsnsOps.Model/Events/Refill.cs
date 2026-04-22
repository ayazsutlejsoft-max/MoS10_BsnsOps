

namespace NTPS5.BsnsOps.Model.Events
{
    public class Refill : IRefill, IErrorDesc, ISessionId, IUserID 
    {
        public long RefillId { get; set; }
        public string? RefillIds { get; set; }
        public int Refill_CreatedBy { get; set; }
        public int Refill_RefillerId { get; set; }
        public string? RefillRooms { get; set; }
        public string? Refill_RefillerName { get; set; }
        public DateTime Refill_CreatedDt { get; set; }
        public DateTime Refill_StartDt { get; set; }
        public DateTime Refill_EndDt { get; set;  }
        public byte Refill_IsActive { get; set; }
        //public DateTime Refill_CurrentTimeStamp { get; set; }

        public List<Refillroom>? Roominfo { get; set; }
        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }
        public int UserID { get; set; }
        public string? RoomSetIDs { get; set; }

        public List<RoomBars>? RoomBarsLst { get; set; }
    }


    public class RoomBars : IRoomBars
    {
        public int RoomId { get; set; }

        public List<BarsInRoomLst>? BarsInRoom { get; set; }
    }

    public class BarsInRoomLst : IBarsInRoomLst
    {
        public int BR_BarId { get; set; }
        public string? BR_Bar_BarId { get; set; }
        public Reason? BR_Bar_RefillReason { get; set; }
    }


    public class Refillroom : IRefillroom, IErrorDesc, ISessionId, IUserID
    {
        public long RRfDt_Id { get; set; }
        public long RflRmID { get; set; }
        public long RflRm_RefillId { get; set; }
        public int RflRm_RoomID { get; set; }
        public string? Room_Number { get; set; }
        public string? AttdntREnt_RoomSts { get; set; }
	    public byte AttdntREnt_Reason { get; set; }
        public byte RRfDt_Status { get; set; }
        public byte RRfDt_Reason { get; set; }
        public byte RRfDt_IsConfirmed { get; set; }
        public int RRfDt_LastSale { get; set; }
        public string? Bar_refillReason_str { get; set; }

        public int Barid { get; set; }
	     public string? Bar_barId { get; set; }
         public int RflRm_Refilled { get; set; }
        public byte RflRm_Sts { get; set; }
        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }
        public int UserID { get; set; }
        public DateTime AttdntREnt_EndTimeStamp { get; set; }
        //public DateTime RflRm_CurrentTimeStamp { get; set; }
    }

    public class RoomRefillData : IRoomRefilllData, IRefillId, IRoomId, IBarid, ISessionId, IUserID, IErrorDesc, IRoom_Number, IBar_BarId
    {
        public long RRfDt_Id { get; set; }
        public long RefillId { get; set; }
        public int RoomId { get; set; }
        public string Room_Number { get; set; }
        public int Barid { get; set; }
        public string Bar_BarId { get; set; }
        public RoomRefillDataStatus? RRfDt_Status { get; set; }
        public string RRfDt_Status_str { get; set; }
        public Reason? RRfDt_Reason { get; set; }
        public string RRfDt_Reason_str { get; set; }
        public byte RRfDt_IsConfirmed { get; set; }
        public int RRfDt_LastSale { get; set; }
   
        public string? SessionId { get; set; }
        public int UserID { get; set; }
        public string? ErrorDesc { get; set; }
    }

    public class AttendantRefill: ISessionId, IUserID, IErrorDesc, IAttendantRefill
    {
        public long AttdntRflId { get; set; }
        public int AttdntRfl_UserID { get; set; }
        public int AttdntRfl_RoomID { get; set; }
        public string AttdntRfl_RoomNumber { get; set; }
        public int AttdntRfl_BarId { get; set; }
        public string AttdntRfl_Bar_BarId { get; set; }
        public int AttdntRfl_PrdId { get; set; }
        public int AttdntRfl_Qty { get; set; }
        public int AttdntRfl_PhoneId { get; set; }
        public string? SessionId { get; set; }
        public int UserID { get; set; }
        public string? ErrorDesc { get; set; }

    }

    public class AttendantRefillEvents : ISessionId, IUserID, IErrorDesc, IAttendantRefillEvents
    {
        public long AttdntREntId { get; set; }
        public int AttdntREnt_RefillId { get; set; }
        public int AttdntREnt_UserID { get; set; }
        public int AttdntREnt_RoomID { get; set; }
        public string AttdntREnt_RoomNumber { get; set; }
        public int AttdntREnt_BarId { get; set; }
        public string AttdntREnt_Bar_BarId { get; set; }
       // public string AttdntREnt_RoomSts { get; set; }
        public RoomRefillDataStatus? AttdntREnt_RoomSts { get; set; }
        public Reason? AttdntREnt_Reason { get;set; }
        public string AttdntREnt_Reason_str { get; set; }
        public DateTime AttdntREnt_StrtTimeStamp { get; set; }
        public DateTime AttdntREnt_EndTimeStamp { get; set; }

        public byte AttdntRnt_StckngFee { get; set; }
        public string? SessionId { get; set; }
        public int UserID { get; set; }
        public string? ErrorDesc { get; set; }


    }

    public class RefillProductList: ISessionId, IUserID, IErrorDesc, IRefillProductList
    {
        public int RefillProductList_PrdId { get; set; }
        public string RefillProductList_Prd_Name { get; set; }
        public int RefillProductList_MinLvl { get; set; }
        public int RefillProductList_Parlvl { get; set; }
        public int RefillProductList_Requirement { get; set; }
        public int RefillProductList_HotelStock { get; set; }
        public int RefillProductList_ProductOnHand { get; set; }
        public string? SessionId { get; set; }
        public int UserID { get; set; }
        public string? ErrorDesc { get; set; }

    }

    

    public class RefillRoomsetProductlist: ISessionId, IUserID, IErrorDesc
    {
        public List<RoomSetReason> LstRoomSetReason { get; set; }
        public List<RefillProductList> LstRefillProductList { get; set; }
        public string? SessionId { get; set; }
        public int UserID { get; set; }
        public string? ErrorDesc { get; set; }
    }

    public class FullBarRflLocEvnt : IFullBarRflLocEvnt, ISessionId, IUserID, IErrorDesc
    {
        public long FBRLEID { get; set; }
        public int FBRLE_BarID { get; set; }
        public string FBRLE_BarAddress { get; set; }
        public int FBRLE_ShelfNUm { get; set; }
        public string FBRLE_LocData { get; set; }
        public string? SessionId { get; set; }
        public int UserID { get; set; }
        public string? ErrorDesc { get; set; }

    }






}
