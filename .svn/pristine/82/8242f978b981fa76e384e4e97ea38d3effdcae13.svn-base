using NTPS5.BsnsOps.Model.Events;
using NTPS5.BsnsOps.Model.HHUEvents;

namespace NTPS5.BsnsOps.Model
{
    public  class SyncWrapper: IErrorDesc, ISessionId, IUserID
    { 
        public List<SyncUser> LstSyncUser { get; set; }
        public List<Room> LstSyncRm { get; set; }

        public List<RoomSet> LstSyncRmSt { get; set; }

        public List<RoomSetRm> LstSyncRmStRm { get; set; }

        public List<Menu> LstSyncMenu { get; set; }

        //public List<BarModel> LstSyncBarModel { get; set; }

        public List<Product> LstSyncProduct { get; set; }

        //public List<RmMenuInfo> LstSyncRmMenuInfo { get; set; }

        //public List<SyncRoomBarInfo> LstSyncRoomBarInfo { get; set; }

        //public List<BarMenu> LstSyncBarMenu { get; set; }

        //public List<RoomPmsInfo> LstSyncRoomPmsInfo { get; set; }
        
        public List<SyncBarMenuDtls> LstSyncBarMenuDtls { get; set; }

        public List<Refill> LstSyncRefill { get; set; }

        public List<Refillroom> LstSyncRefillroom { get; set; }

        

        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }

        public int UserID { get; set; }


    }



    public class SyncUser : ISyncUser, IErrorDesc, ISessionId
    {
        public int UserID { get; set; }
        public string? User_FirstName { get; set; }
        public string? User_HHUPswrd { get; set; }
        public string? User_LoginId { get; set; }
        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }
        public DateTime UserLog_HHU_LstLgn { get; set; }
        public byte UserLog_HHU_InActivity { get; set; }
    }


    public class SyncRoomBarInfo : ISyncRoomBarInfo, IErrorDesc
    {
       public int RmBarID { get; set; }
       public int RmBar_RoomID { get; set; }
       public int RmBar_BarModelID { get; set; }
       public string RmBar_BarID { get; set; }
       public string BarPhyBle_BleAddr { get; set; }
       public string? ErrorDesc { get; set; }
       public RoomRefillDataStatus? Bar_Status { get; set; }
       public Reason? Bar_RefillReason { get; set; }
       public string? Bar_Status_Str { get; set; }
       public string? Bar_RefillReason_Str { get; set; }
        public int RmBarLockSts { get; set; }
        public string? RmBarLockSts_Str { get; set; }
    }
    
    public class SyncBarMenuDtls: ISyncBarDtls, IErrorDesc
    {
      public  int BrMnuDtlsId { get; set; }
      public  int BrMnuDtls_BarMenuId { get; set; }
      public int BrMnuDtls_prdId { get; set; }
      public int BarMenuId { get; set; }
      public int BarMenu_MenuID { get; set; }
      public decimal BrMnuDtls_prdPrc { get; set; }
      public string BarMenu_Name { get; set; }
      public string? ErrorDesc { get; set; }
    }

    public class SyncRoomSetDtlsWpr : IErrorDesc, ISessionId, IUserID
    {
        public List<SynRoomSetDtls> LstSyncRmStDtls { get; set; }
        

        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }

        public int UserID { get; set; }


    }

    public class SynRoomSetDtls: ISyncRoomDtls
    {
        public int RoomSetID { get;set; }
        public string RoomSet_Name { get; set; }
        public int RoomID { get; set; }
        public string Room_Number { get; set; }
        public int Room_NoOfBar { get; set; }
    }

    public class HhuEvents : IHhuEvents, IBarid, ISessionId, IUserID, IErrorDesc
    {
        public long HhuEvntsID { get; set; }
        public int EvntID { get; set; }
        public string Bar_ID { get; set; }
        public string Evntstr { get; set; }
        public byte EvntPrcssdState { get; set; }
        public string Event_Type { get; set; }
        public int Event_Src { get; set; }

        public string Event_DeviceInfo { get; set; }

        public DateTime Event_OccTimeStamp { get; set; }
        public int Barid { get; set; }
        public string? SessionId { get; set; }
        public int UserID { get; set; }
        public string? ErrorDesc { get; set; }
      
        //public List<HHULogger>? LstHHULogger { get; set; }
    }

    public class HHULogger : IHHULogger, ISessionId, IUserID, IErrorDesc
    {
        public int HHULgrID { get; set; }
        public string? HHULgr_CallerID { get; set; }
        public List<HhuEvents> HHULgr_RflEvnts { get; set; }
        public string? HHULgr_RflJSON { get; set; }
        public byte HHULgr_ReadFlag { get; set; }
        public DateTime HHULgr_InsertTime { get; set; }

        public string? SessionId { get; set; }
        public int UserID { get; set; }
        public string? ErrorDesc { get; set; }
    }

    public class HHUEvntLgrWrpper
    {
        public List<HhuEvents>? LstEvnts { get; set; }
        //public List<HHULogger>? LstHHULogger { get; set; }

        public List<ProductExpiration>? LstPrdExp { get; set; }

        public List<SyncUser>? LstSyncUser { get; set; }
    }

    public class SyncRoomDetails: ISessionId, IUserID, IErrorDesc, ISyncRoomDetails, ISyncRoomDetails1
    {
        public int  RoomId { get; set; }
        public string? RoomNumber { get; set; }
        public int RoomSetID { get; set; }
        public int Barid { get; set; }
        public int Bar_RmBar_BarModelID { get; set; }
        public int Bar_RmMenu_MenuId { get; set; }
        public string? Bar_barId { get; set; }
        public int BarMenuId { get; set; }
        public string BarMenuName { get; set; }
        public BarModelMnuDef BrMdlMnudef { get; set; }
        public RoomRefillDataStatus? RRfDt_Status { get; set; }

        public Reason? Bar_refillReason { get; set; }
        public Reason? RRfDt_Reason { get; set; }

        public string? RmBar_Status_Str { get; set; }
        public string? RmBar_RefillReason_Str { get; set; }
        public string BarPhyBle_BleAddr { get; set; }
        public string? RmPms_AccNo { get; set; }
        public DateTime RmPms_CheckIn { get; set; }
        public DateTime RmPms_CheckOut { get; set; }
        public string? RmPms_GuestNm { get; set; }
        public byte RmPms_Sts { get; set; }
        public BarLockSts? Bar_myLockStatus { get; set; }
        
        public long RefillId { get; set; }
        public int Refill_RefillerId { get; set; }
        public byte Refill_IsActive { get; set; }

        // SMR - 19/08/2023
        #region MENU_CHANGE_FIELDS
        public byte Bar_RmMenu_PrfmMenuChng { get; set; }
        public int Bar_DesiredMenuID { get; set; }
        public string Expctd_BarMenuName { get; set; }
        public BarModelMnuDef Expctd_BrMdlMnudef { get; set; }
        #endregion

        public string? SessionId { get; set; }
        public int UserID { get; set; }
        public string? ErrorDesc { get; set; }
        public string Bar_ipAddress { get; set; } //SMR - 02/17/2026 - Added barIP Address
    }

    public class SyncWrapper_new : IErrorDesc, ISessionId, IUserID
    {
        public List<SyncRoomDetails> LstSyncRoomDetails { get; set; }
        public List<SyncUser> LstSyncUser { get; set; }

       // public List<Menu> LstSyncMenu { get; set; }

       // public List<BarModel> LstSyncBarModel { get; set; }

        public List<Product> LstSyncProduct { get; set; }

        public List<BarMenu> LstSyncBarMenuDtls { get; set; }
        public List<RoomSet> LstSyncRmSt { get; set; }

        public List<RoomSetRm> LstSyncRmStRm { get; set; }
        public List<Refill> LstSyncRefill { get; set; }

        public List<Refillroom> LstSyncRefillroom { get; set; }

        public List<BarLocation> LstSyncBrLc { get; set; }

        public List<SyncProductInfoInBar> LstSyncPrdInfInBr { get; set; }

        public List<SyncRoomBarInventory> LstRoomBarInventory { get; set; }

        public List<Addresses> LstSyncAddress { get; set; }

        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }
        public int UserID { get; set; }

    }

    public class SyncProductInfoInBar: ISyncProductInfoInBar, IErrorDesc, ISessionId,IUserID
    {
        public long RmBrInvId { get; set; }
        public string? Room_Number { get; set; }
        public string? Bar_barId { get; set; }
        public string? Prd_Name { get; set; }
        public int RmBrInv_QtyInBar { get; set; }
        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }
        public int UserID { get; set; }

    }

    public class SyncRoomBarInventory: ISyncRoomBarInventory
    {
        public long RmBrInvLocId { get; set; }
        public int RmBrInv_RoomID { get; set; }
        public int RmBrInv_BarId { get; set; }
        public string? Bar_barId { get; set; }
        public int RmBrInv_ProductId { get; set; }
        public DateTime? RmBrInvLoc_ExptnDt { get; set; }

        public string? Prd_ExprtnPrd { get; set; }

        public int RmBrInvLoc_BrMnuLocId { get; set; }
        public int RmBrInvLoc_BarLocId { get; set; }
        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }
        public int UserID { get; set; }
    }




}
