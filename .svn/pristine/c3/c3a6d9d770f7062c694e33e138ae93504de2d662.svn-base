namespace NTPS5.BsnsOps.Model.Events
{
    public enum LocationState
    {
        /** no product was on the location at the end of the refill */
        EMPTY = 1,
        /** product is on the location ready to be sold */
        READY = 2,
        /** the product is already sold */
        SOLD = 3,
        /** the product has been replaced and no sale had been made */
        REPLACED = 4,
        /** the product has been replaced and a sale had been made */
        OCCLUDED = 5,
        /** the product is a guest location	 */
        GUEST_LOCATION = 6,
        /** guest location in use */
        GUEST_LOCATION_IN_USE = 7,
        /** Extended Product */
        EXTENDED_PRODUCT = 8,
        /** no sensor information has read */
        UNDEFINED = 9
    };

    public enum ResetProcessingState
    {
        /**
         * Normal state, not processing reset
         */
        NOT_PROCESSING_RESET = 1,
        /**
         * Processing reset
         */
        PROCESSING_RESET = 2,
        /**
         * Processed reset, but the bar still has an unprocessed reset event
         */
        WAITING_FOR_RESET_EVENT = 3
    }

    /**
     * The stages in the bar's lifecycle
     */
    public enum Stage
    {
        /*
         * Default
         */
        DEFAULT = 0,
        /**
         * New bars are untested
         */
        UNTESTED = 1,
        /**
         * The first time they are successfully tested, they become TESTED, but don't communicate
         */
        TESTED = 2,
        /**
         * Once they have been tested, polling may be started and the bar becomes RELEASED
         */
        RELEASED = 3,

        /**
         * An alternate version of Release used with ethernet bars so that we can process 
         * sales but we won't poll the bars -- the bars should be set up to volunteer their 
         * information. Most useful in  a setup where you have both serial bars (which must be polled)
         * and ethernet bars (which don't need to be polled and , for performance reasons, normally
         *  shouldn't. 
         */
        RELEASED_NOPOLL = 4,
        /**
         * It then may be suspended so polling does not occur
         */
        SUSPENDED = 5,

        INSPECT = 6
    }

    /**
     * The state of whether or not the Bar's reported model should be read from.
     */
    public enum BarModelReadLockState
    {
        WRITE = 1,
        /**
         * This state means that access to read the barReportedModel is NOT ALLOWED
         */
        READ = 2,
        /**
         * This state means that access to read the barReportedModel is ALLOWED
         */
        FAIL = 3
        /**
         * This state means that there was a communication failure after the time
         * the request to obtain the barReportedModel was sent.
         */
    }

    /// <summary>
    /// last visit was a long time ago </summary>
    //"LAST_VISIT_TOO_OLD",
    /// <summary>
    /// door has been opened since last visit </summary>
    //"DOOR_OPENED",
    /// <summary>
    /// replacement or occlusion happened </summary>
    //"REPLACEMENT",
    /// <summary>
    /// a product is missing from one of the bars </summary>
    // "MISSING_PRODUCT",
    /// <summary>
    /// the bar is misconfigured, we should repait it </summary>
    // "MISCONFIGURED",
    /// <summary>
    /// a bar's comm's failed </summary>
    // "COMMS_FAILED",
    /// <summary>
    /// menu change required </summary>
    // "MENU_CHANGE";
    // We insisted it be in this refill; manual override. 
    // "MANUAL_SELECTION"

    /// <summary>
    /// ------------------IMPORTANT!!! PLEASE READ BEFORE ADDING VALUESTO THIS ENUM CLASS!!!------------------------
    /// The ordinal value of the enum is used to determine reason for refill on the tablet side when the sqlite DB is created.
    /// Due to this, adding new reasons (if ever) should be added to the very end of the last listed refill reason to
    /// ensure our logic syncs up with the tablet logic.
    /// </summary>
    public enum Reason
    {
        // negative reasons, means bar is to be excluded from the refill ##############################################
        /** bar is not in use */
        BAR_NOT_RELEASED = 1,
        /** there is no reason to refill */
        // note that NO_REASON is used as a default state after a refill is completed, so it still needs to exist here
        NO_REASON = 2, // prior to 5/14/2018 this, and BAR_NOT_RELEASED where the only two reasons used when a room was excluded from a refill
                   // any reasons from now mean that the bar should be refilled #################################################
        /** last visit was a long time ago */
        LAST_VISIT_TOO_OLD = 3,
        /** door has been opened since last visit [Flexibar]*/
        DOOR_OPENED = 4,
        /** replacement or occlusion happened */
        REPLACEMENT = 5,
        /** a product is missing from one of the bars */
        MISSING_PRODUCT = 6,
        /** the bar is misconfigured, we should repait it */
        MISCONFIGURED = 7,
        /** a bar's comm's failed */
        COMMS_FAILED = 8,
        /** menu change required */
        MENU_CHANGE =9,
        /** Guest location in use */
        GL_IN_US = 10,
        /**Below for MCS system only - Upon a room check in, we schedule an Honour bar for a refill*/
        ROOM_OCCUPIED = 11,
        /** Destocking Refill Reason causes the bar to come up for refill until Restocked in MCS system */
        CHECKED_OUT = 12,
        /** End of MCS system Refill Reasons*/
        DESTOCKED = 13,
        /** In this scenario the guest is still occupying the room but is sceduled for check out on the same day the refill is being scheduled. Considered a priority room.*/
        DUE_OUT = 14,
        /** The room has been checked out and has not been refilled for the day*/
        /** Possible to add in for SmartCube System, Add a bar to be reset if the bar is in AA state */
        REQUIRED = 15,
        /** Used as a flag to prevent sales from generating if an initial refill is required*/
        //    BAR_AWAITING_ACTIVE,
        //TODO WARNING INSERT NEW REFILL REASONS BEFORE THIS LINE ONLY DUE TO CONDITIONAL REFILL AND TABLET LOGIC STRUCTURE
        //TODO WARNING DO NOT INSERT AFTER ("PRODUCT_ABOVE_MIN_LEVEL")!!
        //used for conditional refill UI logic
        /** the only product in the menu that needs refilled was in the Excluded Products select */
        PRODUCT_EXCLUDED = 16, // used in schedule refill flow, only applies if user manually excludes a product during refill scheduling flow
        /** there is not enough product in stock */
        INSUFFICIENT_STOCK = 17, // used in schedule refill flow, would only apply if user manually sets a product qty below what is required
        /** every product that is being considered for refill is above the par level */
        PRODUCT_ABOVE_MIN_LEVEL = 18
    }// used in schedule refill flow, would only apply if 'Refill only if below Min Level' is checked
    /**
     * @return if the response is positive, meaning the bar should be visited for a refill
     */
    /// <returns> if the response is positive, meaning the bar should be visited for a refill </returns>
    //    public boolean isPositive()
    //{
    //    return ordinal() > NO_REASON.ordinal();
    //}

    public enum BarStatus
    {
        NONE = 9,
        VACANT = 0,
        OCCUPIED = 1,
        READY = 2,
        REFILL = 3
    }

    public enum MisConfigState
    {
        NOT_CONFIGURED = 0,
        CONFIGURED_BAD = 1,
        CONFIGURED_OK = 2
    }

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
    public enum BarLockSts
    {
        NONE = 0,
        LOCKED  = 2,
        UNLOCKED = 1,
        SECURITY_LOCKED = 3,
        SECURITY_UNLOCKED = 4
    }

    public enum RoomRefillDataStatus
    {
    /* refiller did not open the bar or not visited room at all */
        NOT_VISITED = 1, 
    /* refiller opened the bar and provided a stock update */
        VISITED_NOT_REFILLED = 2, 
    /* refiller provided a stock update and refill the bar */
        VISITED_REFILLED_ALL = 3,
    /* refiller provided a stock update and refilled some items in the bar as there is no stock */
        VISITED_REFILLED_SOME = 4,
    /* refiller visited the bar but it was not used (it was full). It refers to BNU as well */
        BAR_NOT_USED = 5,
    /* refiller visited the bar but guest refused service */
        GRS = 6,
    /* bar (or room) is DND */
        DND = 7,
    /*Guest Location Sensore*/
        PIB = 8,
        /*Stocking*/
        DESTOCKED = 9
    }

    public enum PMSCheckStatus
    {
        DEFAULT = 0,
        POSTED = 1,
        RETURNED = 2
    }


    public enum PhysicalDoorLockState
    {
        UNKNOWN_LOCK_STATE = 0,
        UNLOCKED_LOCK_STATE = 1,
        LOCKED_LOCK_STATE = 2,
        CHANGING_LOCK_STATE = 3, 
        FAULTY_LOCK_STATE = 4
    }

    public enum PhysicalDoorState
    {
        UNKNOWN_DOOR_STATE = 0,
        OPEN_DOOR_STATE = 1,
        CLOSED_DOOR_STATE = 2
    }

    public enum StatusValue
    {
        INITIAL = 0,
        GENERATED_MESSAGE = 1,
        IN_TRANSIT = 2,
        REPLY_RECEIVED = 3,
        PLUGINS_INITIALIZING = 4,
        SUCCESSFUL = 5,
        COMM_FAILED = 6, 
        BAR_MODEL_FAIL = 7,
        QUERYING_BAR_MODEL = 8,
        INSPECT_MODE = 9,
        INSPECT_MODE_BAR_NOT_LOCKED = 10,
        VACANT = 11,
        OTHER_ERROR = 12,
        ALREADY_OCCUPIED = 13,
        BAR_IS_ALREADY_RELEASED = 14,
        NO_INVENTORY = 15,
    }

    public enum Problem
    {
        /**
         * Can't communicate with bar via host interface
         */
        COMM_FAILED=1,
        /**
         * Bar reports Bluetooth failure
         */
        BLUETOOTH_FAILED=2,
        /**
         * Bar reports mains failure
         */
        MAINS_FAILED=3,
        /**
         * Bar's battery is dead
         */
        BATTERY_FAILED=4,
        /**
         * Access door open too long
         */
        DOOR_OPEN_TOO_LONG=5,
        /**
         * Lock is faulty
         */
        LOCK_FAULT=6,
        /**
         * There is a mismatch between the bar's stored model name and the
         * model name the physical bar reports 
         */
        MODEL_NAME_MISMATCH=7,
        /**
         * Bar is misconfigured
         */
        MISCONFIGURED=8,
        /**
         * Safe is disconnected
         */
        SAFE_DISCONNECTED=9,
        /**
         * Bar in refill mode for too long
         */
        REFILL_UNLOCKED_TOO_LONG=10,
        /**
         * If the logical unit <=> physical plugin mapping is incomplete (there is
         * either a logical or physical unit which don't have an associated pair)
         */
        LOGICAL_CONFIG_INCOMPLETE=11,
        /* 
         * If the event received from the bar is not the next expected event. 
         */
        EVENT_SYNCH_FAILED=12,
        /* 
         * If the ticks in a bar time stamp are radically different from what is expected. 
         */
        TIME_SYNCH_FAILED=13,

        /* 
         * If the temperature controller failed 
         */

        TEMP_FAILED=14,

        /*
         * If  a sale is posted from a security locked room. 
         */

        SECURITY_LOCK_SALE=15,

        /*
         * If the "too many sales" threshold has been exceeded.
         */

        TOO_MANY_SALES=16,

        /*
         * If a sale is posted from a vacant room. 
         */

        VACANT_SALE=17,

        /*
         * If a Guest Location sensor is occupied at CheckIn
         */
        GUEST_LOCATION_IN_USE_AT_CHECKIN=18,

        /*
         * If a Guest Location sensor is occupied at CheckOut
         */
        GUEST_LOCATION_IN_USE_AT_CHECKOUT=19,

        /*
         * If a WiPort Comm in AWAITING_ACTIVE state
         */
        BAR_COMM_IN_AWAIT_ACTIVE_STATE=20


        //public static List<string> names()
        //{
        //    Problem[] problems = values();
        //    List<String> result = new List<string>();
        //    for (int i = 0; i < problems.length; i++)
        //    {
        //        result.add(problems[i].name());
        //    }

        //    return result;
        //}

    }

    public enum LockValue
    {
        LOCK = 1,
        UNLOCK = 2
    }


    public enum File_Type
    {
        EXCEL = 1,
        PDF = 2,
        PDFEXCEL =3
    }

    public enum Frequency
    {
        Daily = 1,
        Monthly = 2
    }

    public enum ReasonPriority_New
    {
        REQUIRED = 1,
        MISSING_PRODUCT = 2,
        COMMS_FAILED = 3,
        MISCONFIGURED = 4,
        REPLACEMENT = 5,
        MENU_CHANGE = 6,
        GL_IN_US = 7,
        DOOR_OPENED = 8,
        LAST_VISIT_TOO_OLD = 9,
        BAR_NOT_RELEASED = 10,
        DESTOCKED = 11,
        NO_REASON = 12
    }
}
