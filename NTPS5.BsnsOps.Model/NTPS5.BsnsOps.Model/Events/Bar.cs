namespace NTPS5.BsnsOps.Model.Events
{
    public class Bar :IBar, IBarIDNum, IBarModelName, IErrorDesc, ISessionId, IUserID, IBar1
    {
        //primary unique key
        public int Barid { get; set; }

        // Indicates the current reset state of the bar.
        public ResetProcessingState? Bar_resetState { get; set; } 

        // Track the last time the bar was reset (used by automatic reset process)
        public DateTime? Bar_lastResetTime { get; set; }  

        // For an  ethernet bar, the ipAddress which the bar uses. 
        public string? Bar_ipAddress { get; set; }  
        
        //what model file the bar is programmed to
        public string? Bar_barReportedModel { get; set; }

        
        //SMR - Need to check whether this property is useful or not
        //tells the servlet when its fine for the servlet to read the barReportedModel.
        // Values are 	WRITE : servlet is NOT allowed to read the column
        // 				READ  : servlet is allowed to read the coloumn
        // 				FAIL  : there was a possible error in communications between the initial request from the servlet to the bar
        public BarModelReadLockState? Bar_barReportedModelReadLock { get; set; }

        // The model associated with this bar.  It is a foreign key
        // to the barmodel table.  One bar must have exactly one model file, but many bars may be assigned
        // to the same model file.
        public string? BarModel_Name { get; set; }  

        // String which normally corresponds to the unique ID of the bar
        // room. It is a foreign key to the roombarinfo table.
        public string? Bar_barId { get; set; }    

        // indicates whether the bar is untested, tested, suspended, or released (released or released_nonpoll variant). 
        // a released bar will either be polled for events or volunteer them, depending on 
        // the configuration. 
        public Stage? Bar_stageState { get; set; } 

        // the number of the last event processed by the bar. Any
        // event with an earlier number should be discarded as outdated.
        public int Bar_myLastProcessedEventId { get; set; }    
        
        //the shelf event id processed by the bar. Any event with an earlier number should be discarded as outdated
        public int Bar_myLstSalePrcsdEvntId { get; set; }

        // time in milliseconds at which the last external event timestamp was
        // recorded. Not all external events have timestamps; only REFILL_START, bar not used, and DND events do.
        public long Bar_myLastExternalEventTimeStamp { get; set; }  

        // boolean. Set to false if we are not in refill mode and true if we are.
        // this is related to but different from the status field which also tracks whether we are in REFILL
        // or READY mode.The difference is that status is based off of events from the bar itself 
        // (REFILL_EVENT) where myIsInHhuRefillMode is set by events that originate from the HHU 
        // (REFILL_START_EVENT and REFILL_END_EVENT). Because of this, it is possible for there to be a
        // momentary discrepancy between these two fields, although it should clear up quickly. 
        public bool Bar_myIsInHhuRefillMode { get; set; }        

        // Field for capturing status of the logical bar. It is related to the 
        // myIsInHhuRefillMode field, but is not quite the same, as discussed in comments on that field.
        public BarStatus? Bar_status { get; set; }  

        // the base number of ticks we use to calculate the bar time, used by the event calculator.
        public int Bar_myEventBaseTimeTicks { get; set; }   

        // the number of milliseconds since 0-time (sometime in the 1970s, I believe)
        // corresponding to the number of ticks stored in eventBaseTimeTicks.
        public long Bar_myEventBaseTimeMillis { get; set; }     

        // A property not explicitly set by the user. Instead,
        // if this property is null we iterate over the bar's model 
        // and, if we find an ethernet-capable plugin (Plcplugin, wiportplugin,
        // xportplugin), this value is set to true, otherwise false.  This will 
        // be set whenever we access this property and it is null, or a logical bar
        // is edited.
        public bool Bar_myIsEthernetCapable { get; set; } 

        // A property which indicates the current status of the system, separate from the
        // vacant/occupied status of the Room. Possible states:
        // LOCKED (System is locked but not security-locked), SECURITY_LOCKED,
        // and UNLOCKED.
        // Security locking is a special state which normally occurs when a room is
        // occupied but the hotel won't let the guest use the minibar. This might be
        // because the room is age-restricted or is in an hourly period (such as late at
        // night) when hotels lock their bars.
        // It is possible for a room to be locked (for instance, when the room is vacant)
        // but not security locked, which is why we have three states, so there is
        // never any ambiguity about the lock status.
        // All bars are considered LOCKED when initially created in the database.
        public BarLockSts? Bar_myLockStatus { get; set; }    

        // list of problems associated with this bar.  It is stored here rather than in Bar because the list will be stored in the database.
        //public HashSet<string>? Bar_problems { get; set; } -- GP 
        public List<BarProblems>? Bar_problems { get; set; }

        //  public Room_new? Bar_parentRoom { get; set; }  //from public Room? Bar_parentRoom { get; set; } 
        public Room_new? Bar_parentRoom { get; set; }

        // Refill Parameters
        public BarRefillType? Bar_currentRefillType { get; set; }
        public int Bar_numRefilled { get; set; }
        public int Bar_numLeftEmpty { get; set; }
        public int Bar_unscheduledRefillID { get; set; }

        //used to indicate whether a room is refilled or not
        // public string Bar_refillStatus { get; set; } 
        public int Bar_refillStatus { get; set; }            

        //used to specify the reason for the refill
        public Reason? Bar_refillReason { get; set; }           

        // FK to User->name. The last user to refill this room. Before initial refill this will by default say 'No refills'
        public int Bar_refilledBy { get; set; }              

        // lastRefilled in date1 string format. For use in output.  Not stored in hibernate.
        public string Bar_lastRefilledString { get; set; }      

        //	the refiller set to refill this room on the last refill scheduled.
        public string Bar_lastScheduledRefiller { get; set; }   
        
        // the time stamp indicating the last time the room was refilled. Do not look to this for initial refill as this is set after the I&R
        public DateTime? Bar_lastRefilled { get; set; }              
        
        //	values : HONOUR, FLEXI_NO_IR_SELF, FLEXI_WITH_IR_SELF, S3 (stands for Smartcube)
        public string Bar_barType { get; set; }                 
        
        //Used to prevent database errors when processing multiple messages for the same bar id
        public  Dictionary<string, int>? Bar_SyncBarIds { get; set; } 

        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }
        public int UserID { get; set; }
        //GP - New Properties for bar and menu info
        public int Bar_RmBar_BarModelID { get; set; }
        public int Bar_RmMenu_MenuId { get; set; }
        public int Bar_DeviceID { get; set; }
        public int Bar_RmMenu_Sts { get; set; }
        public int Bar_RmMenu_PrfmMenuChng { get; set; }
        public string barmenuname { get; set; }
        public string Bar_stageState_str { get; set; }
        public string Bar_myLockStatus_str { get; set; }
        public List<string> Bar_problems_str { get; set; }
        public int Bar_DesiredMenuID { get; set; }
        public byte Bar_isInInspectMode { get; set; } //1 => True 
    }

    /**
     * This class is used in menus, bar models, and room inventory to represent a 3-d location in a bar, where the
     * three dimensions are: shelfname [string, z-axis], x [int, x-axis], y [int, y-axis].
     * The Z-axis is arbitrary and may contain any string value. The x and y axis are of the range [0...N].  Negative
     * numbers are not permitted. If a location is a 'dummy' shelf, which is a place that a salable item can be placed,
     * but there is no actual sensor, then isDummy should be set to true.
     */

    public class BarLocation : IBarLoction, IBarModelID, IBarMdlLgclPlgnId, IErrorDesc, ISessionId, IUserID, IBarModelName
    {
        public int BarLocId { get; set; }// internal Identifier. 
        public int BarLoc_PositionX { get; set; }// x-coordinate from 0..N
        public int BarLoc_PositionY { get; set; }// y-coordinate from 0..N
        public string BarLoc_ShelfName { get; set; } // z-coordinate; arbitrary string.

        public int BarModelID { get; set; }
        public string BarModel_Name { get; set; }// The name of the associated bar model. 	

        public int BarLogPlgnId { get; set; }

        public int DescnfgID { get; set; }
        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }
        public int UserID { get; set; }
    }

    public class BarIrShlfDoorPlugin : IBarIrShlfDoorPlugin, IBarid, IBar_BarId, IGipInfo, IErrorDesc, ISessionId, IUserID
    {
        public string Bar_IpAddress { get; set; }
        public string Bar_PluginType { get; set; }
        public string Bar_PluginName { get; set; }
        public int Barid { get; set; }
        public string Bar_BarId { get; set; }
        public int GipNumber { get; set; }
        public int GipAddress { get; set; }

        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }
        public int UserID { get; set; }
    }

    public class ZigbeeConfig : IZigbeeConfig, IErrorDesc, ISessionId, IUserID
    {
        public int ZCID { get; set; }
        public string ZC_BarId { get; set; }
        public string ZC_DstRm { get; set; }
        public string ZC_DstAddr { get; set; }
        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }
        public int UserID { get; set; }
    }

    public class BarVersions : IBarIDNum, IBarVersions, IErrorDesc, ISessionId, IUserID
    {
        public string? Bar_barId { get; set; }
        public string? BarVer_SysVer { get; set; }
        public string? BarVer_PC503Ver { get; set; }
        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }
        public int UserID { get; set; }
    }

    public class ServerLink : IServerLink, IMultipleRooms, IErrorDesc, ISessionId, IUserID
    {
        public string RoomIds { get; set; }
        public byte SrvrLnk_ServerLnk { get; set; }
        public byte SrvrLnk_RespTimeout { get; set; }
        public byte SrvrLnk_MaxRetries { get; set; }
        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }
        public int UserID { get; set; }
    }


    /// <summary>
    /// Madhu - 08/oct/2025 - BarStatusData properties
    /// Madhu - 10/15/2025 - Changed the datatype of BS_Value from int to long
    /// </summary>
    public class BarStatusData : IBarStatusData, IErrorDesc, ISessionId, IUserID
    {
        public int BSID { get; set; }
        public int BS_BarID { get; set; }
        public int BS_BSLKID { get; set; }
        public String? BSLK_Prpty { get; set; }
        public String? BSLK_Unts { get; set; }
        public long BS_Value { get; set; }
        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }
        public int UserID { get; set; }
    }

    /// <summary>
    /// Madhu - 08/oct/2025 - BarStatusLkUp properties
    /// </summary>
    public class BarStatusLkUp : IBarStatusLkUp, IErrorDesc, ISessionId, IUserID
    {
        public int BSLKID { get; set; }
        public String? BSLK_Prpty { get; set; }
        public String? BSLK_Unts { get; set; }
        public String? BSLK_Desc { get; set; }
        public String? BSLK_Frmt { get; set; }
        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }
        public int UserID { get; set; }
    }

    /// <summary>
    /// CHAI - 12/05/2025  - RegisterMessage properties
    /// </summary>
    
    public class RegisterMessage :IRegisterMessage , IErrorDesc, ISessionId, IUserID
    {
       public long RM_id { get; set; }

       public string RM_bar_id { get; set; }

       public DateTime RM_rcvd_at { get; set; }

       public DateTime RM_LastOffline { get; set; }

       public DateTime RM_CrntTimeStamp { get; set; }

       public string? ErrorDesc { get; set; }
       public string? SessionId { get; set; }
       public int UserID { get; set; }
    }
}


