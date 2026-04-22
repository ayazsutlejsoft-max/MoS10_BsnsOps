using NTPS5.BsnsOps.Model.Events;

namespace NTPS5.BsnsOps.Model
{

    public class BarModel : IBarModel, IBarModelName, IBarModelID, IErrorDesc, ISessionId, IUserID

    {
        public int BarModelID { get ; set ; }
        public string BarModel_FmlyNm { get ; set ; }
        public string BarModel_Name { get ; set ; }
        public string BarModel_ChlrTyp { get ; set ; }
        public BarModelStruc BarModel_Model { get; set; }
        public List<BarModelLogicalPlugin>? LstBrLgclPlgn { get; set; } // BarModelLogicalPlugin class for XML import - GP - 04/06/2023 
        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }

        public int UserID { get; set; }

    }
    public class BarModelStruc  
    {
        public List<DescriptnPhyConfg> LstDescphyconfg { get; set; }
        public List<DescriptnLogConfg> LstDesclogconfg { get; set; }
        public List<essentlconfg> Lstessntlconfg { get; set; }
        public List<xportcommplgn> Lstxportcommplgn { get; set; }
        public List<bltthcommplgn> Lstbltthcommplgn { get; set; }
        public List<doorplugindtls> Lstdoorplgndtls { get; set; }
        public List<irshelfplugn> Lstirshelfplug { get; set; }
        
    }

    public class DescriptnPhyConfg : IDescriptnPhyConfg
    {
        public int DesPhyCnfgID { get ; set ; }
        public int DesPhyCnfg_BarModelID { get ; set ; }
        public string DesPhyCnfg_NameVal { get ; set ; }
        public List<Descprtnphyconfgdtls> LstDescphyconfgdtls { get; set; }
    }
    public class Descprtnphyconfgdtls : Idescprtnphyconfgdtls,IDescriptncomm
    {
        public int DesPhyCnfgDtlID { get ; set ; }
        public int DesPhyCnfgDtl_DesPhyCnfgID { get ; set ; }
        public int DesPhyCnfgDtl_DescnfgID { get ; set ; }
        public string Descnfg_Desc { get; set; }
    }
    public class DescriptnLogConfg : Idescriptnlogconfg
    {
        public int DesLgCnfgID { get; set; }
        public int DesLgCnfg_BarModelID { get; set; }
        public string DesLgCnfg_NameVal { get; set; }
        public List<Descprtnlogconfgdtls> LstDesclogconfgdtls { get; set; }
    }
    public class Descprtnlogconfgdtls : Idescprtnlogconfgdtls, IDescriptncomm
    {
        public int DesLgCnfgDtlID { get; set; }
        public int DesLgCnfgDtl_DesLgCnfgID { get; set; }
        public int DesLgCnfgDtl_DescnfgID { get; set; }
        public string Descnfg_Desc { get; set; }
    }

    public class essentlplgn : IEssentlplgn, IEssentlplgncomm
    {
        public int EssplgnID { get ; set ; }
        public string EssplgnDesc { get ; set ; }
    }

    public class essentlconfg : Iessentlconfg, IEssentlplgncomm
    {
        public int EsscnfgID { get; set; }
        public int Esscnfg_BarModelID { get; set; }
        public int Esscnfg_EssplgnID { get; set; }
        public string Esscnfg_Desc { get; set; }
        public string EssplgnDesc { get; set; }
        public List<essentlplgndtls> Lstessplgndtlsdtls { get; set; }

    }
 
    public class essentlplgndtls : Iessentlplgndtls, IEssentlplgncomm
    {
        public int EssplgnDtlsID { get ; set ; }
        public int EssplgnDtls_EsscnfgID { get ; set ; }
        public int EssplgnDtls_BarModelID { get ; set ; }
        public string EssplgnDesc { get; set; } 
        public string EssplgnDtls_Val { get ; set ; }
    }
    
    public class optionalplgn : IOptionalplgn, IOptionalplgncomm
    {
        public int OptinlplgnID { get ; set ; }
        public string OptinlplgnDesc { get ; set ; }
    }

    public class xportcommplgn : Ixportcommplgn, IOptionalplgncomm    
    {
        public int XprtCmPlgnID { get ; set ; }
        public int XprtCmPlgn_OptinlplgnID { get ; set ; }
        public string OptinlplgnDesc { get; set; }
        public int XprtCmPlgn_BarModelID { get ; set ; }
        public string XprtCmPlgn_Val { get ; set ; }

    }
    public class bltthcommplgn : Ibltthcommplgn, IOptionalplgncomm    

    {
        public int BltCmplgnID { get; set; }
        public int BltCmplgn_OptinlplgnID { get; set; }
        public string OptinlplgnDesc { get; set; }
        public int BltCmplgn_BarModelID { get; set; }
        public string BltCmplgn_Val { get; set; }
    }

    public class doorplugin : IDoorplgn
    {
        public int DoorplgnID { get; set; }
        public string Doorplgn_Desc { get; set; }
    }

    public class doorplugindtls : Idoorplgndtls, IDoorplgn
    {
        public int DoorplgnDtlsID { get ; set ; }
        public int DoorplgnID { get; set; }
        public string Doorplgn_Desc { get; set; }
        public int DoorplgnDtls_BarModelID { get ; set ; }
        public string DoorplgnDtls_Val { get ; set ; }
    }
    public class irshelfplugnconfg  : Iirshlfplgncnfg, Iirshlfplgncnfgcomm
    {
        public int IrShlfPlgnCnfgID { get; set; }
        public string IrShlfPlgnCnfg_Desc { get; set; }
    }
    public class irshelfplugn : Iirshelfplugn
    {
        public int IrShlfPlgn_Orderno { get; set; }

        public List<irshelfplugndtls> Lstirshlfplgndtls { get; set; }
    }

    public class irshelfplugndtls : Iirshelfplugndtls, Iirshlfplgncnfgcomm
    {
        public int IrShlfDtlID { get ; set ; }
        public int IrShlfDtl_IrShlfPlgnID { get ; set ; }
        public int IrShlfDtl_IrShlfPlgnCnfgID { get ; set ; }
        public string IrShlfPlgnCnfg_Desc { get ; set ; }
        public string IrShlfDtl_Val { get ; set ; }
    }

    public class Descriptnconfg : IDescriptnconfg, IDescriptncomm, IErrorDesc
    {
        public int DescnfgID { get; set; }
        public string Descnfg_Flag { get; set; }
        public string Descnfg_Desc { get; set; }
        public int Descnfg_Rows { get; set; }
        public int Descnfg_Cols { get; set; }
        public string Descnfg_DispNm { get; set; }
        public string? ErrorDesc { get; set; }
    }
    public class Essentlplgn : IEssentlplgn, IEssentlplgncomm
    {
        public int EssplgnID { get; set; }
        public string EssplgnDesc { get; set; }
    }
    public class Optinlplgn : IOptionalplgn, IOptionalplgncomm
    {
        public int OptinlplgnID { get; set; }
        public string OptinlplgnDesc { get; set; }
    }
    public class Doorplgn : IDoorplgn
    {
        public int DoorplgnID { get; set; }
        public string Doorplgn_Desc { get; set; }
    }
    public class irshlfplgncnfg : Irshlfplgncnfg
    {
        public int IrShelfPlgnConfgID { get; set; }
        public string IrShelfPlgnConfg_Desc { get; set; }
    }
    public class BarModelLkup : IErrorDesc, ISessionId, IUserID
    {
        public List<Descriptnconfg> LstDescconfg { get; set; }
        public List<essentlconfg> LstEssentlplgn { get; set; }
        public List<Optinlplgn> LstOptinlplgn { get; set; }
        public List<Doorplgn> LstDoorplgn { get; set; }
        public List<irshlfplgncnfg> Lstirshlfplgn { get; set; }
        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }

        public int UserID { get; set; }
    }


    public class BarModelMnuDef : IErrorDesc, ISessionId
    {
        public List<BarModelSensrSturc> LstBrMdlSensStrc { get; set; }
        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }
    }

    public class BarModelSensrSturc : IErrorDesc, ISessionId, IDescriptncomm2, IDescriptncomm5
    {
        public int Descnfg_Rows { get; set; }
        public int Descnfg_Cols { get; set; }
        public string? Descnfg_DispNm { get; set; }
        public string? Descnfg_LogNum { get; set; }

        public int Descnfg_GipN { get; set; }
        public int Descnfg_PlgnAddrs { get; set; }


        public List<BarModelRow>? LstBrMdlRwStrc { get; set; }
        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }
    }
   
    public class BarModelRow : IDescriptncomm4
    {
        public int Descnfg_Rowno { get; set; }
        public List<BarModelColSturc> LstBrMdlColStrc { get; set; }
    }
    public class BarModelColSturc : IProductComm, IDescriptncomm3
    {
        public int PrdId { get; set; }
        public string? Prd_Name { get; set; }
        public int Descnfg_Colno { get; set; }
        public int Descnfg_Sensor { get; set; }
        public int Descnfg_SensorIndex { get; set; }
        public int  Descnfg_Colselect { get; set; }
        public int Descnfg_BarLocId { get; set; }

    }
    /// <summary>
    /// Look Up For Devices Contains DeviceID and Device_Name
    /// </summary>
    [Dapper.Contrib.Extensions.Table("devices")]
    public class Devices : IDevices, IErrorDesc, ISessionId, IUserID
    {
        [Dapper.Contrib.Extensions.Key]
        public int DeviceID { get; set; }
        public string? Device_Name { get; set; }

        [Dapper.Contrib.Extensions.Write(false)]
        public string? ErrorDesc { get; set; }

        [Dapper.Contrib.Extensions.Write(false)]
        public string? SessionId { get; set; }
        [Dapper.Contrib.Extensions.Write(false)]
        public int UserID { get; set; }
    }

    //XML Import -GP

    public class BarModelLogicalPluginBluetooth : IBarMdlLgclPlgnId, IBarModelID, IGipInfo, IErrorDesc, ISessionId, IUserID, IBarModelLogicalPluginBluetooth
    {
        public int BarLogPlgnId { get; set; }
        public int BarModelID { get; set; }
        public int GipNumber { get; set; }
        public int GipAddress { get; set; }
        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }
        public int UserID { get; set; }

        public int BarLogPlgnBleId { get; set; }
        public string BarLogPlgnBle_HostCommTimeout { get; set; }

    }

    public class BarModelLogicalPluginDatastore : IBarMdlLgclPlgnId, IBarModelID, IGipInfo, IErrorDesc, ISessionId, IUserID, IBarModelLogicalPluginDatastore
    {

        public int BarLogPlgnId { get; set; }
        public int BarModelID { get; set; }
        public int GipNumber { get; set; }
        public int GipAddress { get; set; }
        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }
        public int UserID { get; set; }

        public int BarLogPlgnDsId { get; set; }
        public string BarLogPlgnDs_MaxEventSpace { get; set; }
    }

    public class BarModelLogicalPluginDirectcomm : IBarMdlLgclPlgnId, IBarModelID, IGipInfo, IErrorDesc, ISessionId, IUserID, IBarModelLogicalPluginDirectcomm
    {

        public int BarLogPlgnId { get; set; }
        public int BarModelID { get; set; }
        public int GipNumber { get; set; }
        public int GipAddress { get; set; }
        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }
        public int UserID { get; set; }

        public int BarLogPlgnDcId { get; set; }
        public string BarLogPlgnDc_HostCommTimeout { get; set; }
        public string BarLogPlgnDc_DirectConnectTime { get; set; }
    }

    public class BarModelLogicalPluginDoor : IBarMdlLgclPlgnId, IBarModelID, IGipInfo, IErrorDesc, ISessionId, IUserID, IBarModelLogicalPluginDoor
    {

        public int BarLogPlgnId { get; set; }
        public int BarModelID { get; set; }
        public int GipNumber { get; set; }
        public int GipAddress { get; set; }
        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }
        public int UserID { get; set; }

        public int BarLogPlgnDrId { get; set; }
        public string BarLogPlgnDr_HasLock { get; set; }
        public string BarLogPlgnDr_HasLights { get; set; }
        public string BarLogPlgnDr_LockType { get; set; }
        public string BarLogPlgnDr_DoorCloseDelay { get; set; }
        public string BarLogPlgnDr_MaxLockingTime { get; set; }
        public string BarLogPlgnDr_MaxUnlockingTime { get; set; }
        public string BarLogPlgnDr_ExtraLockingTime { get; set; }
        public string BarLogPlgnDr_ExtraUnlockingTime { get; set; }
        public string BarLogPlgnDr_LockOnMainsFailTime { get; set; }
        public string BarLogPlgnDr_LockOnCommFailTime { get; set; }
        public string BarLogPlgnDr_UnlockOnOpen { get; set; }
        public string BarLogPlgnDr_InteriorLightLevel { get; set; }
        public string BarLogPlgnDr_ExteriorLightLevel { get; set; }
    }

    public class BarModelLogicalPluginGlobal : IBarMdlLgclPlgnId, IBarModelID, IGipInfo, IErrorDesc, ISessionId, IUserID, IBarModelLogicalPluginGlobal
    {

        public int BarLogPlgnId { get; set; }
        public int BarModelID { get; set; }
        public int GipNumber { get; set; }
        public int GipAddress { get; set; }
        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }
        public int UserID { get; set; }

        public int BarLogPlgnGblId { get; set; }
        public string BarLogPlgnGbl_BarIdentifier { get; set; }
    }

    public class BarModelLogicalPluginIrShelf : IBarMdlLgclPlgnId, IBarModelID, IGipInfo, IErrorDesc, ISessionId, IUserID, IBarModelLogicalPluginIrShelf
    {

        public int BarLogPlgnId { get; set; }
        public int BarModelID { get; set; }
        public int GipNumber { get; set; }
        public int GipAddress { get; set; }
        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }
        public int UserID { get; set; }

        public int BarLogPlgnIRId { get; set; }
        public string BarLogPlgnIR_Depth { get; set; }
        public string BarLogPlgnIR_Width { get; set; }
        public string BarLogPlgnIR_T0 { get; set; }
        public string BarLogPlgnIR_T1 { get; set; }
        public string BarLogPlgnIR_PgaPower1 { get; set; }
        public string BarLogPlgnIR_PgaPower2 { get; set; }
        public string BarLogPlgnIR_CmpPower { get; set; }
        public string BarLogPlgnIR_Sensitivity { get; set; }
        public string BarLogPlgnIR_InactiveSensors { get; set; }
        public string BarLogPlgnIR_InactiveDefaults { get; set; }
        public string BarLogPlgnIR_GainAmp1Low { get; set; }
        public string BarLogPlgnIR_GainAmp1High { get; set; }
        public string BarLogPlgnIR_GainAmp2Low { get; set; }
        public string BarLogPlgnIR_GainAmp2High { get; set; }
        public string BarLogPlgnIR_CmpThresholdLow { get; set; }
        public string BarLogPlgnIR_CmpThresholdHigh { get; set; }
        public string BarLogPlgnIR_DebounceScans { get; set; }
        public string BarLogPlgnIR_VendTime { get; set; }
        public string BarLogPlgnIR_OccludeTime { get; set; }
        public string BarLogPlgnIR_InitialRefillRequired { get; set; }
    }

    public class BarModelLogicalPluginPower : IBarMdlLgclPlgnId, IBarModelID, IGipInfo, IErrorDesc, ISessionId, IUserID, IBarModelLogicalPluginPower
    {

        public int BarLogPlgnId { get; set; }
        public int BarModelID { get; set; }
        public int GipNumber { get; set; }
        public int GipAddress { get; set; }
        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }
        public int UserID { get; set; }
        public int BarLogPlgnPwrId { get; set; }
        public string BarLogPlgnPwr_BatteryThreshold { get; set; }
        public string BarLogPlgnPwr_ShutdownDelay { get; set; }
    }

    public class BarModelLogicalPluginWiportcomm : IBarMdlLgclPlgnId, IBarModelID, IGipInfo, IErrorDesc, ISessionId, IUserID, IBarModelLogicalPluginWiportcomm
    {

        public int BarLogPlgnId { get; set; }
        public int BarModelID { get; set; }
        public int GipNumber { get; set; }
        public int GipAddress { get; set; }
        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }
        public int UserID { get; set; }

        public int BarLogPlgnWipId { get; set; }
        public string BarLogPlgnWip_HostCommTimeout { get; set; }
        public string BarLogPlgnWip_HostCommFailTime { get; set; }
        public string BarLogPlgnWip_EventPollTime { get; set; }
        public string BarLogPlgnWip_HostIPAddress { get; set; }
        public string BarLogPlgnWip_HostPort { get; set; }
        public string BarLogPlgnWip_RegisterPeriod { get; set; }
        public string BarLogPlgnWip_PluginIPAddress { get; set; }
        public string BarLogPlgnWip_HostNBits { get; set; }
        public string BarLogPlgnWip_GatewayIPAddress { get; set; }
        public string BarLogPlgnWip_SecurityEnables { get; set; }
    }

    public class BarModelLogicalPluginXportcomm : IBarMdlLgclPlgnId, IBarModelID, IGipInfo, IErrorDesc, ISessionId, IUserID, IBarModelLogicalPluginXportcomm
    {
        public int BarLogPlgnId { get; set; }
        public int BarModelID { get; set; }
        public int GipNumber { get; set; }
        public int GipAddress { get; set; }
        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }
        public int UserID { get; set; }

        public int BarLogPlgnXpId { get; set; }
        public string BarLogPlgnXp_HostCommTimeout { get; set; }
        public string BarLogPlgnXp_HostCommFailTime { get; set; }
        public string BarLogPlgnXp_EventPollTime { get; set; }
        public string BarLogPlgnXp_HostIPAddress { get; set; }
        public string BarLogPlgnXp_HostPort { get; set; }
        public string BarLogPlgnXp_RegisterPeriod { get; set; }
        public string BarLogPlgnXp_PluginIPAddress { get; set; }
        public string BarLogPlgnXp_HostNBits { get; set; }
        public string BarLogPlgnXp_GatewayIPAddress { get; set; }
        public string BarLogPlgnXp_SecurityEnables { get; set; }
    }

    public class BarModelLogicalPluginZigbeecomm : IBarMdlLgclPlgnId, IBarModelID, IGipInfo, IErrorDesc, ISessionId, IUserID, IBarModelLogicalPluginZigbeecomm
    {

        public int BarLogPlgnId { get; set; }
        public int BarModelID { get; set; }
        public int GipNumber { get; set; }
        public int GipAddress { get; set; }
        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }
        public int UserID { get; set; }

        public int BarLogPlgnZigId { get; set; }
        public string BarLogPlgnZig_HostCommTimeout { get; set; }
        public string BarLogPlgnZig_HostCommFailTime { get; set; }
        public string BarLogPlgnZig_EventPollTime { get; set; }
        public string BarLogPlgnZig_HostIPAddress { get; set; }
        public string BarLogPlgnZig_HostPort { get; set; }
        public string BarLogPlgnZig_RegisterPeriod { get; set; }
        public string BarLogPlgnZig_PluginIPAddress { get; set; }
        public string BarLogPlgnZig_HostNBits { get; set; }
        public string BarLogPlgnZig_GatewayIPAddress { get; set; }
        public string BarLogPlgnZig_SecurityEnables { get; set; }
    }

}
