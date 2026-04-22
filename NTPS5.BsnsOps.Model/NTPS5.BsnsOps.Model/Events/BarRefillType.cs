namespace NTPS5.BsnsOps.Model.Events
{
    /**
* This enumeration is used to track the type of refill that was performed based on
* the LocationEvents returned by the bar.
* 
*/
    public enum BarRefillType
    {

        /** all missing product was refilled to par levels */
        FULL,
        /** some of the missing product was not refilled and was left empty */
        PARTIAL,
        /** none of the missing product was refilled and all empty sensors were left empty */
        NONE

    }
}
