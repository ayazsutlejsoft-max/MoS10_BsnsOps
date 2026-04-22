using NTPS5.BsnsOps.Model.Events;
namespace NTPS5.BsnsOps.Model
{    
    public class RoomSetStruc : ISessionId, IErrorDesc, IUserID
    {
        public List<RoomSet> LstRmSet { get; set; }
        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }

        public int UserID { get; set; }
    }
    public class RoomSet : IRoomSet, IRoomSetcomm, ISessionId, IErrorDesc, IRoomSetcomm2, IUserID
    {
        public int RoomSetID { get; set; }
        public string RoomSet_Name { get; set; }
        public List<RoomSetRm> LstRmSetRm { get; set; }
        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }
        public int RoomsetGtflg { get; set; }
        public int RoomsetSvflg { get; set; }

        public int UserID { get; set; }
    }
    public class RoomSetRm : IRoomSetRm, IRoomId, IRoomSetcomm, IRoom, IUserID, IRoomNumber, IErrorDesc
    {
        public int RoomId { get; set; }
        public int RoomSts { get; set; }
        public string? RoomNumber { get; set; }
        public int RmNoofBar { get; set; }
        public int RoomSetRmID { get; set; }
        public int RoomSetID { get; set; }
        public string RoomSet_Name { get; set; }
        // public List<Bar> bars { get; set; } //GP
        public int UserID { get; set; }
        public string? ErrorDesc { get; set; }

    }
    //Room Search model
    public class RoomFilter : IRoomFilter, IUserID, ISessionId, IErrorDesc
    {
        public string? RmRngStrt { get; set; }
        public string? RmRngEnd { get; set; }
        public string? RmPreFx { get; set; }
        public string? RmSuFx { get; set; }

        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }
        public int UserID { get; set; }
    }

    public class RoomPmsInfo : IRoomPmsInfo, IRoomId, ISessionId, IErrorDesc, IUserID, IRoomNumber
    {
        public int RmPmsId { get; set; }
        public int RmPms_PmsId { get; set; }
        public int RoomId { get; set; }
        public string? RmPms_GuestNm { get; set; }
        public int RmPms_NoOfGuest { get; set; }
        public string? RmPms_AccNo { get; set; }
        public DateTime RmPms_CheckIn { get; set; }
        public DateTime RmPms_CheckOut { get; set; }
        public string RmPmsFld_CheckIn { get; set; }
        public string RmPmsFld_CheckOut { get; set; }
        public byte RmPms_Sts { get; set; }
        public byte RmPms_NoPost { get; set; } //1 => No Post enabled, 0 => No Post Disabled
        public string RoomNumber { get; set; }
        public int RmPms_Sendinfo { get; set; }
        public int RmPms_ChkinCout { get; set; }
        public int RmPms_GuestProf { get; set; }
        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }

        public int UserID { get; set; }
        public string RmPms_VipSts { get; set; }
        public string RmPms_Honors { get; set; }
        public string RmPms_GroupNo { get; set; }
        public string RmPms_ReqCodes { get; set; }
        public long RmPms_GuestId { get; set; }
    }
  

    public class RoomRflrInfo : IRoomRflrInfo, IRoomId, ISessionId, IErrorDesc, IUserID
    {
        public int RmRflrId { get; set; }
        public int RmRflr_UserId { get; set; }
        public int RoomId { get; set; }
        public string? RmEflrNm { get; set; }
        public DateTime RmRflDateTm { get; set; }
        public int RmRfilSts { get; set; }
        public int RmRflr_SaleId { get; set; }
        public int RmRflr_BarId { get; set; }
        public string? RmRflr_RoomNum { get; set; }
        public int RmRflr_RefillCount { get; set; }
        public byte RmRflr_Reason { get; set; }
        public byte RmRflr_IsConfrmd { get; set; }
        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }

        public int UserID { get; set; }
    }

    public class RmMenuInfo : IRmMenuInfo, IRoomId, ISessionId, IErrorDesc, IUserID, IBarid, IBarIDNum
    {
        public int RmMenuId { get; set; }
        public int RmMenu_MenuId { get; set; }
        public int RoomId { get; set; }
        public string? RmMenuNm { get; set; }
        public int RmMenuSts { get; set; }
        public byte RmPrfmMenuChng { get; set; }
        public int Barid { get; set; }
        public string? Bar_barId { get; set; }
        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }

        public int UserID { get; set; }
    }

    public class RmBarModelInfo : IRmBarModelInfo, IRoomId, IBarModel, ISessionId, IErrorDesc, IUserID, IDevices, IBarid, IRmBarStatusStr
    {
        public int RmBarId { get; set; }
        public int RoomId { get; set; }
        public string? RmBarIp { get; set; }
        public int RmBarSts { get; set; }
        public string RmBarSts_Str { get; set; }
        public int RmBarLockSts { get; set; }
        public string RmBarLockSts_Str { get; set; }
        public int Barid { get; set; }
        public string? RmBar_BarID { get; set; }

        public int BarModelID { get; set; }
        public string? BarModel_FmlyNm { get; set; }
        public string? BarModel_Name { get; set; }
        public string? BarModel_ChlrTyp { get; set; }

        public int DeviceID { get; set; }
        public string? Device_Name { get; set; }

        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }
        public int UserID { get; set; }
    }

    public class Room : IRoom, ISessionId, IErrorDesc, IUserID, IRoomSetcomm, IRoomNumber, IRoomSet, IRoomId, IMultipleRooms
    {
        public int RoomId { get; set; }
        public string? RoomIds { get; set; }
        public int RoomSts { get; set; }
        public string? RoomNumber { get; set; }
        public int RmNoofBar { get; set; }
        public List<RmBarModelInfo>? LstBarModelInfo { get; set; }
        public List<RmMenuInfo>? LstMenuInfo { get; set; }
        public RoomRflrInfo? RflrInfo { get; set; }
        public RoomPmsInfo? PmsInfo { get; set; }

        //Attach roomset to rooms
        public int RoomSetID { get; set; }
        public string? RoomSet_Name { get; set; }

        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }
        public int UserID { get; set; }
    }

    public class Room_new : IRoom, ISessionId, IErrorDesc, IUserID, IRoomSetcomm, IRoomNumber, IRoomSet, IRoomId, IMultipleRooms
    {
        public int RoomId { get; set; }
        public string? RoomIds { get; set; }
        public int RoomSts { get; set; }
        public string? RoomNumber { get; set; }
        public int RmNoofBar { get; set; }
        public List<Bar>? LstBarInfo { get; set; } 
       // public RoomRflrInfo? RflrInfo { get; set; }
        public RoomPmsInfo? PmsInfo { get; set; }

        //Attach roomset to rooms
        public int RoomSetID { get; set; }
        public string? RoomSet_Name { get; set; }

        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }
        public int UserID { get; set; }
    }

    public class RoomComModel : IStagestate, IIpAddress, IRoomCom, IRoomId, IErrorDesc, ISessionId, IUserID, IRoomNumber, IRoomBarAndMenuID, IDevices, IRmBarStatusStr
    {
        public int RoomId { get; set; }
        public string? RoomNumber { get; set; }
        public int RC_PmsSts { get; set; }
        public string? RC_GuestNm { get; set; }
        public int RC_NoOfGuest { get; set; }
        public int RC_NoOfBar { get; set; }
        public  DateTime RC_CheckIn { get; set; }
        public DateTime RC_CheckOut { get; set; }

        //Bar model info
        public int RmBarID { get; set; }
        public string? RC_RmBarId { get; set; }
        public int RC_RmBarMOdelId { get; set; }
        public int RC_BarSts { get; set; }
        public string RmBarSts_Str { get; set; }
        public string RmBarLockSts_Str { get; set; }
        public int RC_LockSts { get; set; }
        public string? RoomBarModelNm { get; set; }
        public BarModelStruc? BarModelStruc { get; set; }

        //Bar menu info
        public int RmMenuID { get; set; }
        public int RC_MenuId { get; set; }
        public string? RC_MenuNm { get; set; }

        //Refiller Info
        public int RC_RefilrId { get; set; }
        public string? RC_RefilrName { get; set; }
        public DateTime RC_RefillTm { get; set; }

        //Device Info
        public int DeviceID { get; set; }
        public string? Device_Name { get; set; }

        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }
        public int UserID { get; set; }
        //IIpAddress 
        public string? Bar_ipAddress { get; set; }
        //IStagestate
        public Stage? Bar_stageState { get; set; }
    }

    public class RoomBulkInfo : IRoomBulkInfo, IRoom, IErrorDesc, ISessionId, IUserID
    {
        public List<RoomComModel> LstRoomInfo { get; set; }
        public string? RoomIdStr { get; set; }
        public byte RoomUpdtFlg { get; set; }

        /* Barmodel change - Old Model ID, New Model Id */
        public int BarModelId_Old { get; set; }
        public int BarModelId_New { get; set; }

        /* Bar Menu change - Old Menu ID, New Menu Id */
        public int BarMenuId_Old { get; set; }
        public int BarMenuId_New { get; set; }
        
        /* Room Status*/
        public int RoomSts { get; set; }
        public int RmNoofBar { get; set; }

        public int Bar_RmMenu_PrfmMenuChng { get; set; }

        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }
        public int UserID { get; set; }
    }

    public class RoomSetReason: IErrorDesc, ISessionId, IUserID, IRoomSetReason
    {
        public int RoomSetID { get; set; }
        public string? RoomSet_Name { get; set; }
        public List<RoomSetReason_Room> LstRoomSetReason_Room { get; set; }
        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }
        public int UserID { get; set; }

    }

    public class RoomSetReason_Room : IErrorDesc, ISessionId, IUserID, IRoomSetReason_Room
    {
        public int RoomId { get; set; }
        public string? RoomNumber { get; set; }
        public Reason Reason { get; set; }
        public List<RefillProductList> LstRefillProductList { get; set;}
        public List<BarsInRoomLst> LstBarsInRoomList {  get; set; }
        public string Reason_str { get; set; }
        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }
        public int UserID { get; set; }
    }

    public class RoomComModel_Barmenu: IErrorDesc, ISessionId, IUserID
    {
        public List<RoomComModel> LstRoomComModel { get; set;}
        public List<Menu> LstMenu { get; set;}
        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }
        public int UserID { get; set; }

    }

    public class barcincoutpms: Ibarcincoutpms, IErrorDesc, ISessionId, IUserID
    {
        public long BarcincoutpmsID { get; set; }
        public string Barcincoutpms_BarID { get; set; }
        public byte Barcincoutpms_StatFlg { get; set; }
        public string Baripcmdmsg { get; set; }
        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }
        public int UserID { get; set; }

    }


}
