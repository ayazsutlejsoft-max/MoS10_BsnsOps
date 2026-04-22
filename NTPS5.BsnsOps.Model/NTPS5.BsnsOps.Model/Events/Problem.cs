namespace NTPS5.BsnsOps.Model.Events
{
    public enum Problem
    {
        /**
         * Can't communicate with bar via host interface
         */
        COMM_FAILED,
        /**
         * Bar reports Bluetooth failure
         */
        BLUETOOTH_FAILED,
        /**
         * Bar reports mains failure
         */
        MAINS_FAILED,
        /**
         * Bar's battery is dead
         */
        BATTERY_FAILED,
        /**
         * Access door open too long
         */
        DOOR_OPEN_TOO_LONG,
        /**
         * Lock is faulty
         */
        LOCK_FAULT,
        /**
         * There is a mismatch between the bar's stored model name and the
         * model name the physical bar reports 
         */
        MODEL_NAME_MISMATCH,
        /**
         * Bar is misconfigured
         */
        MISCONFIGURED,
        /**
         * Safe is disconnected
         */
        SAFE_DISCONNECTED,
        /**
         * Bar in refill mode for too long
         */
        REFILL_UNLOCKED_TOO_LONG,
        /**
         * If the logical unit <=> physical plugin mapping is incomplete (there is
         * either a logical or physical unit which don't have an associated pair)
         */
        LOGICAL_CONFIG_INCOMPLETE,
        /* 
         * If the event received from the bar is not the next expected event. 
         */
        EVENT_SYNCH_FAILED,
        /* 
         * If the ticks in a bar time stamp are radically different from what is expected. 
         */
        TIME_SYNCH_FAILED,

        /* 
         * If the temperature controller failed 
         */

        TEMP_FAILED,

        /*
         * If  a sale is posted from a security locked room. 
         */

        SECURITY_LOCK_SALE,

        /*
         * If the "too many sales" threshold has been exceeded.
         */

        TOO_MANY_SALES,

        /*
         * If a sale is posted from a vacant room. 
         */

        VACANT_SALE,

        /*
         * If a Guest Location sensor is occupied at CheckIn
         */
        GUEST_LOCATION_IN_USE_AT_CHECKIN,

        /*
         * If a Guest Location sensor is occupied at CheckOut
         */
        GUEST_LOCATION_IN_USE_AT_CHECKOUT,

        /*
         * If a WiPort Comm in AWAITING_ACTIVE state
         */
        BAR_COMM_IN_AWAIT_ACTIVE_STATE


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
}
