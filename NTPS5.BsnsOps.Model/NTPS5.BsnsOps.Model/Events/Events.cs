
namespace NTPS5.BsnsOps.Model.Events
{
    [Dapper.Contrib.Extensions.Table("events")]
    public class Events : IEvents, IErrorDesc, ISessionId, IUserID
    {
        [Dapper.Contrib.Extensions.Key]
        public long EventId { get; set; }
        public int Event_RoomID { get; set; }
        public int Event_UserID { get; set; }
        public string? Event_RoomNumber { get; set; }
        public string? Event_UserName { get; set; }
        public string? Event_Type { get; set; }
        public string? Event_DoorCode { get; set; }
        public string? Event_SafeCode { get; set; }
        public string? Event_Desc { get; set; }
        public DateTime Event_CreateTime { get; set; }



        [Dapper.Contrib.Extensions.Write(false)]
        public string? ErrorDesc { get; set; }


        [Dapper.Contrib.Extensions.Write(false)]
        public int UserID { get; set; }

        [Dapper.Contrib.Extensions.Write(false)]
        public string? SessionId { get; set; }

    }

    public class ShelfEventStub :  IShelfEventStub, IErrorDesc, ISessionId, IUserID
    {
        public long SEId { get; set; }
        public string? SE_BarId { get; set; }
        public int SE_EvntId { get; set; }
        public int SE_GipN { get; set; }
        public int SE_PlgnAddr { get; set; }
        public string? SE_ShlfStatus { get; set; }
        public int SE_SensorNum { get; set; }
        public int SE_PrdId { get; set; }
        public string? SE_PrdName { get; set; }
        public int SE_BarLocID { get; set; }
        public int SE_BarMenuID { get; set; }
        public int SE_BarMdlLgcPlgnId { get; set; }
        public int SE_PosX { get; set; }
        public int SE_PosY { get; set; }
        public string? SE_RawEvent { get; set; }
        public string? ErrorDesc { get; set; }
        public int UserID { get; set; }
        public string? SessionId { get; set; }
    }
}
