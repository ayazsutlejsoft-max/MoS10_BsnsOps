namespace NTPS5.BsnsOps.Model.Events
{


    public class BarPhysicalPlugin : IBarPhysicalId, IBarPhysicalPluginMdl, IBarModelID, IBarIDNum, IBarModelName, IGipInfo, IErrorDesc, ISessionId, IUserID
    {
        public int BarPhy_Id { get; set; }
        public int BarPhy_BarId { get; set; }
        public string? BarPhy_PluginType { get; set; }
        public string? BarPhy_Name { get; set; }
        public int GipNumber { get; set; }
        public int GipAddress { get; set; }
        public int BarPhy_Version { get; set; }
        public DateTime BarPhy_LastUpdtd { get; set; }
        public Bar BarPhy_parentBar { get; set; }

        public string? Bar_barId { get; set; }
        public string BarModel_Name { get; set; }
        public int BarModelID { get; set; }


        public dynamic BarPhy_ChildObj { get; set; }

        public string? ErrorDesc { get; set; }
        public int UserID { get; set; }
        public string? SessionId { get; set; }
    }
    public class BarPhyPluginIrShelf : IBarPhysicalId, IBarPhyIrShelf, IBarIDNum, IGipInfo, IErrorDesc, ISessionId, IUserID
    {
        public int BarPhy_Id { get; set; }
        public int BarPhyIR_Id { get; set; }
        public int BarPhyIR_Depth { get; set; }
        public int BarPhyIR_Width { get; set; }
        public int BarPhyIR_nSensors { get; set; }
        public byte BarPhyIR_RefillSts { get; set; }
        public int BarPhyIR_PndingInactv { get; set; }
        public int BarPhyIR_InactvDflt { get; set; }
        public int BarPhyIR_ShlfSnsrState { get; set; }
        public byte BarPhyIR_ShlfSnsrOccSts { get; set; }
        public int BarPhyIR_ShlfSnsrVndCnt { get; set; }
        public DateTime BarPhyIR_ShlfSnsrLastUpdtd { get; set; }

        public int BarPhyIR_ShlfSnsrIdx { get; set; }

        public string? Bar_barId { get; set; }
        public int GipNumber { get; set; }
        public int GipAddress { get; set; }

        public string? ErrorDesc { get; set; }
        public int UserID { get; set; }
        public string? SessionId { get; set; }

    }

    public class BarPhyPluginBluetooth : IBarPhyBluetooth, IBarPhysicalId, IBarIDNum, IGipInfo, IErrorDesc, ISessionId, IUserID
    {

        public int BarPhy_Id { get; set; }

        public int BarPhyBle_Id { get; set; }
        //public int BarPhyBle_BarPhyID { get; set; }
        public string? BarPhyBle_Mode { get; set; }
        public string? BarPhyBle_BleAddr { get; set; }
        public string? BarPhyBlr_KcSerialVer { get; set; }

        public string? Bar_barId { get; set; }
        public int GipNumber { get; set; }
        public int GipAddress { get; set; }

        public string? ErrorDesc { get; set; }
        public int UserID { get; set; }
        public string? SessionId { get; set; }

    }

    public class BarPhyPluginCoax : IBarPhyCoax, IBarPhysicalId, IBarIDNum, IGipInfo, IErrorDesc, ISessionId, IUserID
    {

        public int BarPhy_Id { get; set; }

        public int BarPhyCx_Id { get; set; }
        public int BarPhyCx_MsgCount { get; set; }
        public int BarPhyCx_CRCCount { get; set; }
        public int BarPhyCx_GipTimeoutCount { get; set; }
        public int BarPhyCx_SignalStrngth { get; set; }

        public string? Bar_barId { get; set; }
        public int GipNumber { get; set; }
        public int GipAddress { get; set; }

        public string? ErrorDesc { get; set; }
        public int UserID { get; set; }
        public string? SessionId { get; set; }

    }

    public class BarPhyPluginConfig : IBarPhyConfig, IBarPhysicalId, IBarIDNum, IGipInfo, IErrorDesc, ISessionId, IUserID
    {

        public int BarPhy_Id { get; set; }

        public int BarPhyCnfg_Id { get; set; }
        public byte BarPhyCnfg_CnfgSts { get; set; }
        public byte BarPhyCnfg_IsMisCnfgd { get; set; }

        public string? Bar_barId { get; set; }
        public int GipNumber { get; set; }
        public int GipAddress { get; set; }

        public string? ErrorDesc { get; set; }
        public int UserID { get; set; }
        public string? SessionId { get; set; }

    }

    public class BarPhyPluginDatastore : IBarPhyDatastore, IBarPhysicalId, IBarIDNum, IGipInfo, IErrorDesc, ISessionId, IUserID
    {

        public int BarPhy_Id { get; set; }

        public int BarPhyDs_Id { get; set; }
        public int BarPhyDs_MxEvntSpce { get; set; }
        public byte BarPhyDs_RstFlg { get; set; }
        public int BarPhyDs_nEvnts { get; set; }
        public int BarPhyDs_FrstEvntId { get; set; }
        public int BarPhyDs_NxtEvntId { get; set; }
        public int BarPhyDs_HeadOffst { get; set; }
        public int BarPhyDs_TailOffst { get; set; }
        public int BarPhyDs_CrntOffst { get; set; }
        public int BarPhyDs_nRcrds { get; set; }
        public int BarPhyDs_NxtRcrdOffst { get; set; }
        public long BarPhyDs_RcrdFreeSpce { get; set; }
        public int BarPhyDs_DataSz { get; set; }
        public long BarPhyDs_MxEvntId { get; set; }

        public string? Bar_barId { get; set; }
        public int GipNumber { get; set; }
        public int GipAddress { get; set; }

        public string? ErrorDesc { get; set; }
        public int UserID { get; set; }
        public string? SessionId { get; set; }

    }

    public class BarPhyPluginDirectcomm : IBarPhyDirectcomm, IBarPhysicalId, IBarIDNum, IGipInfo, IErrorDesc, ISessionId, IUserID
    {

        public int BarPhy_Id { get; set; }

        public int BarPhyDc_Id { get; set; }
        public int BarPhyDc_MsgCount { get; set; }
        public int BarPhyDc_CRCCount { get; set; }
        public int BarPhyDc_GipTimeoutCount { get; set; }

        public string? Bar_barId { get; set; }
        public int GipNumber { get; set; }
        public int GipAddress { get; set; }

        public string? ErrorDesc { get; set; }
        public int UserID { get; set; }
        public string? SessionId { get; set; }

    }

    public class BarPhyPluginDoor : IBarPhyDoor, IBarPhysicalId, IBarIDNum, IGipInfo, IErrorDesc, ISessionId, IUserID
    {

        public int BarPhy_Id { get; set; }

        public int BarPhyDr_Id { get; set; }
        public byte BarPhyDr_DoorState { get; set; }
        public byte BarPhyDr_LockState { get; set; }
        public int BarPhyDr_IntrLghLvl { get; set; }
        public int BarPhyDr_ExtrLghtLvl { get; set; }
        public byte BarPhyDr_HasLck { get; set; }
        public byte BarPhyDr_HasLght { get; set; }
        public string? BarPhyDr_LckTyp { get; set; }
        public int BarPhyDr_Temp { get; set; }
        public byte BarPhyDr_IntndLckState { get; set; }
        public int BarPhyDr_Requestor { get; set; }
        public int BarPhyDr_Idx { get; set; }

        public string? Bar_barId { get; set; }
        public int GipNumber { get; set; }
        public int GipAddress { get; set; }

        public string? ErrorDesc { get; set; }
        public int UserID { get; set; }
        public string? SessionId { get; set; }

    }

    public class BarPhyPluginGlobal : IBarPhyGlobal, IBarPhysicalId, IBarIDNum, IGipInfo, IErrorDesc, ISessionId, IUserID
    {

        public int BarPhy_Id { get; set; }

        public int BarPhyGbl_Id { get; set; }
        public byte BarPhyGbl_IsCommUp { get; set; }

        public string? Bar_barId { get; set; }
        public int GipNumber { get; set; }
        public int GipAddress { get; set; }

        public string? ErrorDesc { get; set; }
        public int UserID { get; set; }
        public string? SessionId { get; set; }

    }

    public class BarPhyPluginPlComm : IBarPhyPlComm, IBarPhysicalId, IBarIDNum, IGipInfo, IErrorDesc, ISessionId, IUserID
    {

        public int BarPhy_Id { get; set; }

        public int BarPhyPlc_ID { get; set; }
        public string? BarPhyPlc_Mode { get; set; }
        public byte BarPhyPlc_ParamsValid { get; set; }
        public string? BarPhyPlc_FaultRsn { get; set; }
        public string? BarPhyPlc_NeuronId { get; set; }
        public int BarPhyPlc_SwVersion { get; set; }
        public int BarPhyPlc_nFlshWrites { get; set; }
        public int BarPhyPlc_PlapIpAddr { get; set; }
        public int BarPhyPlc_PlapPortNo { get; set; }
        public string? BarPhyPlc_PlapNeuronId { get; set; }

        public string? Bar_barId { get; set; }
        public int GipNumber { get; set; }
        public int GipAddress { get; set; }

        public string? ErrorDesc { get; set; }
        public int UserID { get; set; }
        public string? SessionId { get; set; }
    }

    public class BarPhyPluginPower : IBarPhyPower, IBarPhysicalId, IBarIDNum, IGipInfo, IErrorDesc, ISessionId, IUserID
    {

        public int BarPhy_Id { get; set; }

        public int BarPhyPwr_ID { get; set; }
        public byte BarPhyPwr_MainCnctd { get; set; }
        public byte BarPhyPwr_BtryOK { get; set; }
        public int BarPhyPwr_BtryLvl { get; set; }

        public string? Bar_barId { get; set; }
        public int GipNumber { get; set; }
        public int GipAddress { get; set; }

        public string? ErrorDesc { get; set; }
        public int UserID { get; set; }
        public string? SessionId { get; set; }

    }

    public class BarPhyPluginRefill : IBarPhyRefill, IBarPhysicalId, IBarIDNum, IGipInfo, IErrorDesc, ISessionId, IUserID
    {

        public int BarPhy_Id { get; set; }

        public int BarPhyRfl_ID { get; set; }
        public byte BarPhyRfl_RflState { get; set; }
        public byte BarPhyRfl_RflLckState { get; set; }
        public byte BarPhyRfl_RflLedIsOn { get; set; }

        public string? Bar_barId { get; set; }
        public int GipNumber { get; set; }
        public int GipAddress { get; set; }

        public string? ErrorDesc { get; set; }
        public int UserID { get; set; }
        public string? SessionId { get; set; }

    }

    public class BarPhyPluginSafe : IBarPhySafe, IBarPhysicalId, IBarIDNum, IGipInfo, IErrorDesc, ISessionId, IUserID
    {

        public int BarPhy_Id { get; set; }

        public int BarPhySf_ID { get; set; }
        public byte BarPhySf_Cnctd { get; set; }
        public byte BarPhySf_Lckd { get; set; }

        public string? Bar_barId { get; set; }
        public int GipNumber { get; set; }
        public int GipAddress { get; set; }

        public string? ErrorDesc { get; set; }
        public int UserID { get; set; }
        public string? SessionId { get; set; }

    }

    public class BarPhyPluginTwistedPair : IBarPhyTwistedPair, IBarPhysicalId, IBarIDNum, IGipInfo, IErrorDesc, ISessionId, IUserID
    {

        public int BarPhy_Id { get; set; }

        public int BarPhyTp_Id { get; set; }
        public int BarPhyTp_MsgCount { get; set; }
        public int BarPhyTp_CRCCount { get; set; }
        public int BarPhyTp_GipTimeoutCount { get; set; }

        public string? Bar_barId { get; set; }
        public int GipNumber { get; set; }
        public int GipAddress { get; set; }

        public string? ErrorDesc { get; set; }
        public int UserID { get; set; }
        public string? SessionId { get; set; }

    }

    public class BarPhyPluginWiPort : IBarPhyWiPort, IBarPhysicalId, IBarIDNum, IGipInfo, IErrorDesc, ISessionId, IUserID
    {

        public int BarPhy_Id { get; set; }

        public int BarPhyWip_Id { get; set; }
        public string? BarPhyWip_Mode { get; set; }
        public string? BarPhyWip_IpAddr { get; set; }
        public int BarPhyWip_SwVerson { get; set; }
        public string? BarPhyWip_FileNm { get; set; }
        public byte BarPhyWip_FaultRsn { get; set; }
        public byte BarPhyWip_ParamsValid { get; set; }
        public string? BarPhyWip_MacAddr { get; set; }

        public string? Bar_barId { get; set; }
        public int GipNumber { get; set; }
        public int GipAddress { get; set; }

        public string? ErrorDesc { get; set; }
        public int UserID { get; set; }
        public string? SessionId { get; set; }

    }

    public class BarPhyPluginXport : IBarPhyXport, IBarPhysicalId, IBarIDNum, IGipInfo, IErrorDesc, ISessionId, IUserID
    {

        public int BarPhy_Id { get; set; }

        public int BarPhyXp_Id { get; set; }
        public string? BarPhyXp_Mode { get; set; }
        public string? BarPhyXp_IpAddr { get; set; }
        public int BarPhyXp_SwVerson { get; set; }
        public string? BarPhyXp_FileNm { get; set; }
        public byte BarPhyXp_FaultRsn { get; set; }
        public byte BarPhyXp_ParamsValid { get; set; }
        public string? BarPhyXp_MacAddr { get; set; }

        public string? Bar_barId { get; set; }
        public int GipNumber { get; set; }
        public int GipAddress { get; set; }

        public string? ErrorDesc { get; set; }
        public int UserID { get; set; }
        public string? SessionId { get; set; }

    }

    public class BarPhyPluginZigbee : IBarPhyZigbee, IBarPhysicalId, IBarIDNum, IGipInfo, IErrorDesc, ISessionId, IUserID
    {

        public int BarPhy_Id { get; set; }
        public int BarPhyZig_MsgCount { get; set; }
        public int BarPhyZig_CRCCount { get; set; }
        public int BarPhyZig_GipTimeoutCount { get; set; }
        public int BarPhyZig_Id { get; set; }
        public string? BarPhyZig_Mode { get; set; }
        public int BarPhyZig_PrtnrNakCnt { get; set; }
        public int BarPhyZig_PrtnrRbtCnt { get; set; }
        public byte BarPhyZig_LinkState { get; set; }
        public string? BarPhyZig_IpAddr { get; set; }
        public string? BarPhyZig_MacAddr { get; set; }

        public string? Bar_barId { get; set; }
        public int GipNumber { get; set; }
        public int GipAddress { get; set; }

        public string? ErrorDesc { get; set; }
        public int UserID { get; set; }
        public string? SessionId { get; set; }
    }
}
