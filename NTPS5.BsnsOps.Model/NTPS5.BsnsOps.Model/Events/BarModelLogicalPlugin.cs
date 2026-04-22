namespace NTPS5.BsnsOps.Model.Events
{
    public class BarModelLogicalPlugin : IBarModelLogicalPlugin, IBarModelID, IBarModelName, IErrorDesc, ISessionId, IUserID
    {
        public int BarLogPlgnId { get; set; }
        public int BarLogPlgn_UnitIndex { get; set; } // the index by which this logicalplugin is referenced in bar shelf reports. 
        public int BarLogPlgn_DescnfgID { get; set; } //bind DesCnfg ID from look up table for each plugin 
        public string BarLogPlgn_PluginType { get; set; }
        public string BarLogPlgn_Name { get; set; }
        public int BarLogPlgn_GipN { get; set; }
        public int BarLogPlgn_GipAddr { get; set; }
        public int BarLogPgn_Depth { get; set; }
        public int BarLogPgn_Width { get; set; }
        public DateTime BarLogPgn_LastUptd { get; set; }

        public string BarModel_Name { get; set; }
        public int BarModelID { get; set; }

        public dynamic BarMdl_ChildObj { get; set; } // XML import - GP - 4/6/2023

        public string? ErrorDesc { get; set; }
        public int UserID { get; set; }
        public string? SessionId { get; set; }
    }

    public class BarProblems : IErrorDesc, ISessionId, IUserID , IBarProblems
    {
        public int BrPrblmId { get; set; }
        public int BarPrblm_BarId { get; set; }
        public string BarPrblm_Bar_Barid { get; set; }
        public Problem? BarPrblm_Reason { get; set; }
        public string BarPrblm_Reason_string { get; set; }
        public string? ErrorDesc { get; set; }
        public int UserID { get; set; }
        public string? SessionId { get; set; }
        public DateTime BarPrblm_CurrentTimeStamp { get; set; }
    }

    public class BarProblemsAutoReset: IErrorDesc, ISessionId, IUserID, IBarProblemsAutoReset
    {
        public int Barid { get; set; }
        public string Bar_barId { get; set; }
        public string Bar_ipAddress { get; set; }
        public DateTime BarPrblm_CurrentTimeStamp { get; set; }
        public string? ErrorDesc { get; set; }
        public int UserID { get; set; }
        public string? SessionId { get; set; }
    }

    }
