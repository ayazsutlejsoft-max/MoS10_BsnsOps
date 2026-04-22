namespace NTPS5.BsnsOps.Model.Events
{
    public class RoomRefillDataMdl : IRoomRefillDataMdl
    {
        public long myId { get; set; } // Internal Identifier. // This is guaranteed unique.
        public long myRefill { get; set; } // Pointer to refill associated with this RRD. FK to Refill->ID.
        public string myRoomNumber { get; set; } // Room Number of Room associated with this RRD.  FK to Room->Number.
        public string myBarId { get; set; } // BarId associated with this RRD FK to LogicalBar->id
        public string myStatus { get; set; } // The current status of the room in this particular refill.
                                             // status 
                                             //  refiller did not open the bar or not visited room at all -- "NOT_VISITED", 
                                             // refiller opened the bar and provided a stock update -- "VISITED_NOT_REFILLED",
                                             // refiller provided a stock update and refill the bar -- "VISITED_REFILLED", 
                                             // bar (or room) is DND -- "DND", 
                                             // refiller visited the bar but it was not used (it was full) -- "BAR_NOT_USED"
        public bool myIsConfirmed { get; set; } // FALSE if this refill hasn't been confirmed, TRUE otherwise. NULL is
                                                // assumed to be FALSE. 
        public DateTime myTimestamp { get; set; } // the time at which this RRD was updated.
        public Reason myReason { get; set; } // String describing why we are or are not refilling this room.  Values:
                                            /// <summary>
                                            /// bar is not in use </summary>
                                            // "BAR_NOT_RELEASED",
                                            /// <summary>
                                            /// there is no reason to refill </summary>
                                            // "NO_REASON",
    }

    public interface IRoomRefillDataMdl
    {
        public long myId { get; set; } 
        public long myRefill { get; set; }
        public string myRoomNumber { get; set; }
        public string myBarId { get; set; } 
        public string myStatus { get; set; }
        public bool myIsConfirmed { get; set; } 
        public DateTime myTimestamp { get; set; }
        public Reason myReason { get; set; }
    }
}
