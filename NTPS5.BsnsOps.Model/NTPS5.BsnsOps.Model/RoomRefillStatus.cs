namespace NTPS5.BsnsOps.Model
{   public class RoomRefillStatus: IRoomRefillStatus
    {
        public int ID { get; set; }
        public int RoomID { get; set; }
        public int UserID { get; set; }
        public string Bar_BarID { get; set; }

        public string Rm_Status { get; set; }
        public string Rm_Reason { get; set; }
        public string Rfflag { get; set; }
        public int RefillID { get; set; }
    }
}
