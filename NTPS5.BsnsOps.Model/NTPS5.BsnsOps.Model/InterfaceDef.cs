using NTPS5.BsnsOps.Model.Events;
using static NTPS5.BsnsOps.Model.HHUEvents.BarEvent;
namespace NTPS5.BsnsOps.Model
{
    public interface IErrorDesc
    {
        string? ErrorDesc { get; set; }
    }
    public interface IRoles
    {
        int RoleId { get; set; }
        string? Role_Name { get; set; }
    }

    public interface IModules
    {
        int ModuleID { get; set; }
        string? Module_Name { get; set; }
    }
    public interface ILanguage
    {
        int LangId { get; set; }
        string? Lang_Desc { get; set; }
    }
    public interface IRolePrivileges
    {
        int RolePrivilegesID { get; set; }
    }
    public interface IUserPrivileges_UserID
    {
        int UserPrivileges_UserID { get; set; }
    }
    public interface IUsers
    {
        int UserID { get; set; }
        string? User_FirstName { get; set; }
        string? User_MiddleName { get; set; }
        string? User_LastName { get; set; }
        byte User_EmlLgnFlg { get; set; }
        string? User_EmailID { get; set; }
        string? User_LoginId { get; set; }
        byte User_AccessPrmsn { get; set; }

        string? User_NWebPswrd { get; set; }
        string? User_NHHUPswrd { get; set; }
        string? User_WebPswrd { get; set; }
        string? User_HHUPswrd { get; set; }
        string? User_MobileNo { get; set; }
        string? User_LogBrowser { get; set; }
        DateTime User_LastLogin { get; set; }
        int lggdInUserId { get; set; }
        byte User_IsNotify { get; set; }
        DateTime User_PswrdExtnDt { get; set; }
        byte User_InActivity { get; set; }
        byte User_FledLgnAttmpts { get; set; }
        DateTime User_LckOutEndTm { get; set; }
        DateTime UserLog_HHU_LstLgn { get; set; }
        byte UserLog_HHU_InAcitivty { get; set; }

    }

    public interface IRoomId
    {
        int RoomId { get; set; }


    }
    public interface IRoom_Number
    {
        string Room_Number { get; set; }
    }

    public interface IMultipleRooms
    {
        string RoomIds { get; set; }
    }

    public interface IRoom
    {
        int RoomSts { get; set; }
        int RmNoofBar { get; set; }
    }

    public interface IRoomNumber
    {
        string? RoomNumber { get; set; }
    }

    public interface IRmBarModelInfo
    {
        int RmBarId { get; set; }
        string? RmBarIp { get; set; }
        int RmBarSts { get; set; }
        string? RmBar_BarID { get; set; }
        int RmBarLockSts { get; set; }
    }

    public interface IRmBarStatusStr
    {
        string RmBarSts_Str { get; set; }
        string RmBarLockSts_Str { get; set; }
    }
    public interface IRoomFilter
    {
        string? RmRngStrt { get; set; }
        string? RmRngEnd { get; set; }
        string? RmPreFx { get; set; }
        string? RmSuFx { get; set; }
    }

    public interface IRoomPmsInfo
    {
        int RmPmsId { get; set; }
        int RmPms_PmsId { get; set; }
        string? RmPms_GuestNm { get; set; }
        int RmPms_NoOfGuest { get; set; }
        string? RmPms_AccNo { get; set; }
        byte RmPms_Sts { get; set; }
        byte RmPms_NoPost { get; set; } //1 => No Post enabled, 0 => No Post Disabled
        DateTime RmPms_CheckIn { get; set; }
        DateTime RmPms_CheckOut { get; set; }
        string RmPmsFld_CheckIn { get; set; }
        string RmPmsFld_CheckOut { get; set; }
        int RmPms_Sendinfo { get; set; }
        int RmPms_ChkinCout { get; set; }
        int RmPms_GuestProf { get; set; }
        string RmPms_VipSts { get; set; }
        string RmPms_Honors { get; set; }
        string RmPms_GroupNo { get; set; }
        string RmPms_ReqCodes { get; set; }
        long RmPms_GuestId { get; set; }
    }


    public interface IRoomRflrInfo
    {
        int RmRflrId { get; set; }
        int RmRflr_UserId { get; set; }
        string? RmEflrNm { get; set; }
        DateTime RmRflDateTm { get; set; }
        int RmRfilSts { get; set; }
        int RmRflr_SaleId { get; set; }
        int RmRflr_BarId { get; set; }
        string? RmRflr_RoomNum { get; set; }
        int RmRflr_RefillCount { get; set; }
        byte RmRflr_Reason { get; set; }
        byte RmRflr_IsConfrmd { get; set; }
    }

    public interface IRmMenuInfo
    {
        int RmMenuId { get; set; }
        int RmMenu_MenuId { get; set; }
        string? RmMenuNm { get; set; }
        int RmMenuSts { get; set; }
        byte RmPrfmMenuChng { get; set; }
    }

    public interface IRoomCom
    {
        int RC_PmsSts { get; set; }
        string RC_GuestNm { get; set; }
        int RC_NoOfGuest { get; set; }
        int RC_NoOfBar { get; set; }
        DateTime RC_CheckIn { get; set; }
        DateTime RC_CheckOut { get; set; }
        string? RC_RmBarId { get; set; }
        int RC_RmBarMOdelId { get; set; }
        int RC_BarSts { get; set; }
        int RC_LockSts { get; set; }
        int RC_MenuId { get; set; }
        string? RC_MenuNm { get; set; }
        int RC_RefilrId { get; set; }
        string? RC_RefilrName { get; set; }
        DateTime RC_RefillTm { get; set; }
    }

    public interface IProductCategory
    {
        int ProductCategoryID { get; set; }
        string? ProductCategory_Name { get; set; }

    }

    public interface ISalesCategory
    {
        int SalesCategoryID { get; set; }
        string? SalesCategory_Name { get; set; }
        long SaleCategory_TransactionCode { get; set; }

    }
    public interface ISalesPMS
    {
        int Sale_PmsStatus { get; set; }

    }
    public interface ISessionId
    {
        string? SessionId { get; set; }
    }

    public interface ITax
    {
        int TaxId { get; set; }
        string Tax_Name { get; set; }
    }

    public interface ITaxPercentage
    {
        int TaxPercentageId { get; set; }
        decimal TaxPercentage_Prcntg { get; set; }
        decimal TaxPercentage_Total { get; set; }
    }

    public interface ISalesCategoryTaxes
    {
        int SlsCtgryTxID { get; set; }
        byte SlsCtgryTx_SrvcChrg { get; set; }
        decimal SlsCtgryTx_SrcvChrgPrcng { get; set; }
        decimal SlsCtgryTx_SrcvChrgTax { get; set; }
        string? SlsCtgryTx_TaxChoices { get; set; }

        //SMR  - 03/10/2023 - New property for Service charge value -- (% or $)
        byte SlsCtgryTx_SrvcChrgVal { get; set; }
    }

    public interface ISalesCategoryTaxDlts
    {
        int SlsCtgryTxDtlsID { get; set; }
        int SlsCtgryTxDtls_SlsCtgryTxID { get; set; }
    }

    public interface ITaxCalc
    {
        int TaxCalcId { get; set; }
        decimal TaxCalc_BasePrice { get; set; }
        decimal TaxCalc_SrvChrg { get; set; }
        decimal TaxCalc_SrvChrgTx { get; set; }
        decimal TaxCalc_Total { get; set; }
    }

    /* Product Menu*/
    public interface IFltrdProductLvl
    {
        string? Prd_Size { get; set; }
        decimal Prd_CstmrSlsPrc { get; set; }
        int Prd_ParLvl { get; set; }
        int Prd_MinLvl { get; set; }
    }

    public interface IProductSrchCrtria
    {
        string? PrdctCtgryIds { get; set; }
        string? SlsCtgryIds { get; set; }
    }

    public interface IMenuDtls
    {
        int MnuDtlsId { get; set; }
    }

    public interface IMenu
    {
        int MenuID { get; set; }
        string? Menu_Name { get; set; }
    }

    public interface IBarMenuId
    {
        int BarMenuId { get; set; }
    }

    /* Bar Model Interfaces */

    public interface IBarModelName
    {
        string BarModel_Name { get; set; }
    }

    public interface IBarModelID
    {
        int BarModelID { get; set; }
    }
    public interface IBarModel
    {
        string BarModel_FmlyNm { get; set; }
        string BarModel_ChlrTyp { get; set; }
    }

    public interface IBarModel1
    {
        int OldBarModelId { get; set; }
    }

    public interface IDescriptnconfg
    {
        int DescnfgID { get; set; }
        string Descnfg_Flag { get; set; }

    }
    public interface IDescriptncomm
    {
        string Descnfg_Desc { get; set; }
    }
    public interface IDescriptncomm2
    {
        int Descnfg_Rows { get; set; }
        int Descnfg_Cols { get; set; }
        string Descnfg_DispNm { get; set; }
        string Descnfg_LogNum { get; set; }
    }
    public interface IDescriptncomm5
    {
        int Descnfg_GipN { get; set; }
        int Descnfg_PlgnAddrs { get; set; }
    }
    public interface IEssentlplgn
    {
        int EssplgnID { get; set; }

    }
    public interface IEssentlplgncomm
    {
        string EssplgnDesc { get; set; }
    }
    public interface IOptionalplgn
    {
        int OptinlplgnID { get; set; }
    }
    public interface IOptionalplgncomm
    {
        string OptinlplgnDesc { get; set; }
    }
    public interface IDoorplgn
    {
        int DoorplgnID { get; set; }
        string Doorplgn_Desc { get; set; }
    }


    public interface ITaxCalcDtls
    {
        int TaxCalcDtlsID { get; set; }
        int TaxCalcDtls_TaxCalcID { get; set; }
        decimal TaxCalcDtls_CalcVal { get; set; }
    }

    //Product
    public interface IProduct
    {
        int Prd_ItemNo { get; set; }
        string? Prd_Size { get; set; }
        int Prd_ProductId { get; set; }
        string? Prd_Manfctr { get; set; }
        string? Prd_ExprtnPrd { get; set; }
        byte Prd_NxtAvlId { get; set; }
        int Prd_QtyInStck { get; set; }
        int Prd_ReOrdrLvl { get; set; }
        decimal Prd_HtlCst { get; set; }
        decimal Prd_CstmrSlsPrc { get; set; }
        decimal Prd_HpyHrPrc { get; set; }
        byte Prd_Status { get; set; }
        DateTime? Prd_ExpryDt { get; set; }
        int Prd_QtyInBr { get; set; }
        long Prd_ArticleCode { get; set; }

    }

    public interface Irshlfplgncnfg
    {
        int IrShelfPlgnConfgID { get; set; }
        string IrShelfPlgnConfg_Desc { get; set; }
    }
    public interface IDescriptnPhyConfg
    {
        int DesPhyCnfgID { get; set; }
        int DesPhyCnfg_BarModelID { get; set; }
        string DesPhyCnfg_NameVal { get; set; }
    }
    public interface Idescriptnlogconfg
    {
        int DesLgCnfgID { get; set; }
        int DesLgCnfg_BarModelID { get; set; }
        string DesLgCnfg_NameVal { get; set; }
    }

    public interface Idescprtnphyconfgdtls
    {
        int DesPhyCnfgDtlID { get; set; }
        int DesPhyCnfgDtl_DesPhyCnfgID { get; set; }
        int DesPhyCnfgDtl_DescnfgID { get; set; }
    }

    public interface Idescprtnlogconfgdtls
    {
        int DesLgCnfgDtlID { get; set; }
        int DesLgCnfgDtl_DesLgCnfgID { get; set; }
        int DesLgCnfgDtl_DescnfgID { get; set; }
    }

    public interface Iessentlconfg
    {
        int EsscnfgID { get; set; }
        int Esscnfg_BarModelID { get; set; }
        int Esscnfg_EssplgnID { get; set; }
        string Esscnfg_Desc { get; set; }
    }
    public interface Iessentlplgndtls
    {
        int EssplgnDtlsID { get; set; }
        int EssplgnDtls_EsscnfgID { get; set; }

        int EssplgnDtls_BarModelID { get; set; }
        string EssplgnDtls_Val { get; set; }
    }

    public interface Ixportcommplgn
    {
        int XprtCmPlgnID { get; set; }
        int XprtCmPlgn_OptinlplgnID { get; set; }
        int XprtCmPlgn_BarModelID { get; set; }
        string XprtCmPlgn_Val { get; set; }
    }
    public interface Ibltthcommplgn
    {
        int BltCmplgnID { get; set; }
        int BltCmplgn_OptinlplgnID { get; set; }
        int BltCmplgn_BarModelID { get; set; }
        string BltCmplgn_Val { get; set; }
    }
    public interface Idoorplgndtls
    {
        int DoorplgnDtlsID { get; set; }
        int DoorplgnDtls_BarModelID { get; set; }
        string DoorplgnDtls_Val { get; set; }
    }
    public interface Iirshelfplugn
    {
        int IrShlfPlgn_Orderno { get; set; }
    }


    public interface Iirshlfplgncnfg
    {
        int IrShlfPlgnCnfgID { get; set; }
    }

    public interface Iirshlfplgncnfgcomm
    {
        string IrShlfPlgnCnfg_Desc { get; set; }
    }

    public interface Iirshelfplugndtls
    {
        int IrShlfDtlID { get; set; }
        int IrShlfDtl_IrShlfPlgnID { get; set; }
        int IrShlfDtl_IrShlfPlgnCnfgID { get; set; }
        string IrShlfDtl_Val { get; set; }
    }

    public interface IBarMdlLgclPlgnId
    {
        int BarLogPlgnId { get; set; }
    }

    public interface IRoomSet
    {

        string RoomSet_Name { get; set; }
    }

    public interface IRoomSetcomm
    {
        int RoomSetID { get; set; }


    }
    public interface IRoomSetcomm2
    {
        int RoomsetGtflg { get; set; }
        int RoomsetSvflg { get; set; }
    }
    public interface IRoomSetRm
    {
        int RoomSetRmID { get; set; }
    }
    public interface IStocking
    {
        int StckngID { get; set; }
        string Stckng_PhoneID { get; set; }
        decimal Stckng_Amount { get; set; }
        byte Stckng_ChrgReStckngFee { get; set; }

    }
    public interface IProductComm
    {
        int PrdId { get; set; }
        string? Prd_Name { get; set; }
    }
    public interface IDescriptncomm3
    {
        int Descnfg_Sensor { get; set; }
        int Descnfg_Colno { get; set; }
        int Descnfg_Colselect { get; set; }
        int Descnfg_SensorIndex { get; set; }
        int Descnfg_BarLocId { get; set; }
    }

    /* Bulk Room Update Property Start */
    public interface IRoomBulkInfo
    {
        string? RoomIdStr { get; set; }
        int BarModelId_Old { get; set; }
        int BarModelId_New { get; set; }

        int BarMenuId_Old { get; set; }
        int BarMenuId_New { get; set; }
        byte RoomUpdtFlg { get; set; }
    }

    //Created for Room common model - (primary key)
    public interface IRoomBarAndMenuID
    {
        int RmBarID { get; set; }
        int RmMenuID { get; set; }
        string? RoomBarModelNm { get; set; }
    }

    /* end */
    public interface IDescriptncomm4
    {
        int Descnfg_Rowno { get; set; }
    }

    public interface IUserID
    {
        int UserID { get; set; }
    }

    public interface IDevices
    {
        int DeviceID { get; set; }
        string? Device_Name { get; set; }
    }

    public interface IAlarmNotification
    {
        int AlrmNtfctnID { get; set; }
        string? AlrmNtfctn_Name { get; set; }

    }

    public interface IUserAlarmNotification
    {
        int UsrAlrmNtfctID { get; set; }
        int UserAlarmNtfctn_UserID { get; set; }
    }
    public interface IAddresses
    {
        int ADRID { get; set; }
        string ADR_HtlName { get; set; }
        string ADR_PrntHdr { get; set; }
        string ADR_PaprSz { get; set; }
        string ADR_Address { get; set; }
        string ADR_TlePhn { get; set; }
        string ADR_Fx { get; set; }
        string ADR_Mdem { get; set; }
        string ADR_Cntct { get; set; }
        string ADR_Email { get; set; }

    }

    public interface IAddresses2
    {
        string ADR_Key { get; set; }
    }
    //Smr - 02/17/2026 - Added this to pass in SYNC to HHU
    public interface ISyncAddress1
    {
        byte NetworkType { get; set; }
    }
    public interface IGlobalOption
    {
        int GlbOpnID { get; set; }
        string GlbOpn_DfultGstAcc { get; set; }
        DateTime GlbOpn_LckBrsIntvl { get; set; }
        string GlbOpn_LckBrsIntvl_str { get; set; }
        byte GlbOpn_LckOnStdBy { get; set; }
        byte GlbOpn_UseAccessLcks { get; set; }
        byte GlbOpn_PmsPrcIncludeTx { get; set; }
        byte GlbOpn_AlwnceMsgFrmPms { get; set; }
        byte GlbOpn_SndOcclnMsgToPms { get; set; }
        byte GlbOpn_HideTabs { get; set; }
        byte GlbOpn_ShwPopUps { get; set; }
        byte GlbOpn_SlesPrcIncldTx { get; set; }
        byte GlbOpn_SndTotlSleToPms { get; set; }
        byte GlbOpn_SfeSleChrgBySty { get; set; }
        byte GlbOpn_ScrtyLckOnChkn { get; set; }
        string GlbOpn_Currency { get; set; }
        decimal GlbOpn_CurreDec { get; set; }
        int GlbOpn_MxmumTmBtwnRfl { get; set; }
        byte GlbOpn_AutmBrRst { get; set; }
        int GlbOpn_AutmBrRstDely { get; set; }
        byte GlbOpn_LckBrsForNght { get; set; }
        byte GlbOpn_IncldeRplcmntInReflLst { get; set; }
        byte GlbOpn_IncldeGstLocInRefLst { get; set; }
        string GlbOpn_BrLckPolcy { get; set; }
        byte GlbOpn_EnbleStckCntrol { get; set; }
        byte GlbOpn_EnbleGstLocs { get; set; }
        byte GlbOpn_IncldeMsConfgInReprts { get; set; }
        byte GlbOpn_EnbleAutmtedMntnceReprts { get; set; }
        byte GlbOpn_SndTxToPms { get; set; }
        byte GlbOpn_SndSrvceChrgeToPms { get; set; }
        int GlbOpn_HlloCommdIntrvl { get; set; }
        int GlbOpn_KpAlveThrdSlep { get; set; }
        byte GlbOpn_ShwPrductExpirtionFtures { get; set; }
        byte GlbOpn_EnbleCndtnalRefls { get; set; }
        DateTime GlbOpn_SndMnthLyRprts { get; set; }
        string GlbOpn_SndMnthLyRprts_str { get; set; }
        string GlbOpn_ApiKey { get; set; }
        byte GlbOpn_TrnOnUdpBrPlling { get; set; }
        DateTime GlbOpn_LckBrAt { get; set; }
        string GlbOpn_LckBrAt_str { get; set; }
        DateTime GlbOpn_UnlckBrAt { get; set; }
        string GlbOpn_UnlckBrAt_str { get; set; }
        DateTime GlbOpn_AutmtedMntnceRprtRnTme { get; set; }
        string GlbOpn_AutmtedMntnceRprtRnTme_str { get; set; }
        string GlbOpn_RptDtFormat { get; set; }
        byte GlbOpn_Cooling { get; set; }
        decimal GlbOpn_Temp { get; set; }
        decimal GlbOpn_Vrnce { get; set; }
        byte GlbOptn_DualBar { get; set; }
        int GlbOpn_TooMnySlesTm { get; set; }
        int GlbOpn_TooMnySlesNm { get; set; }

        int GlbOpn_GuestMins { get; set; }
        int GlbOpn_HouseAccDelay { get; set; }

        byte GlbOpn_IncldeTmp { get; set; }
        string GlbOpn_ChkType { get; set; }
        byte GlbOpn_Network { get; set; }
        int GlbOpn_ShwInactvUsrs { get; set; }

    }

    public interface ILevels
    {
        int IntrLghtLvl { get; set; }
        int ExtrLghtLvl { get; set; }
    }

    public interface IAlarmOptions
    {
        int AlrmOptnID { get; set; }
        int AlrmOptn_AlarmOptnsLkUpsID { get; set; }
        byte AlrmOptn_Enbled { get; set; }
        string AlrmOptn_Thrshld { get; set; }
        byte Alrm_EmlNtifiEnbled { get; set; }
        string Alrm_EmlRcptnt { get; set; }
        string? Alrm_Name { get; set; }

        byte Alrm_Priority { get; set; }
        bool priority { get; set; }
    }

    public interface IBarOptions
    {
        int BarOptnID { get; set; }
        int BarOptn_VndTmOut { get; set; }
        string? BarOptn_SSID { get; set; }
        string? BarOptn_Password { get; set; }
        int BarOptn_UpdtFlg { get; set; }//SMR - 07/21/2024 - Values => 1: Vendtime, 2: Light Levels

    }

    public interface IBarTemp
    {
        decimal MiniBarTemp { get; set; }
        decimal FridgeTemp { get; set; }
    }

    public interface IHappyHourOptions
    {
        int HppyHurOptnID { get; set; }
        DateTime HppyHurOptn_StrtTm { get; set; }
        string HppyHurOptn_StrtTm_str { get; set; }
        DateTime HppyHurOptn_EndTm { get; set; }
        string HppyHurOptn_EndTm_str { get; set; }
        byte HppyHurOptn_Enbled { get; set; }

        string HppyHurOptn_DyOfTheWk { get; set; }
    }

    public interface IEmailOptions
    {
        int EmlOptnID { get; set; }
        string EmlOptn_SmtpHost { get; set; }
        int EmlOptn_SmtpPort { get; set; }
        string EmlOptn_Username { get; set; }
        string EmlOptn_Password { get; set; }
        byte EmlOptn_TlsEnbled { get; set; }
        string EmlOptn_MailDisply { get; set; }
        string EmlOptn_Name { get; set; }
        string EmlOptn_MailRplyTo { get; set; }
        string EmlOptn_MailRplyToDply { get; set; }

    }



    public interface IAlarmOptionsLKUPS
    {
        int AlarmOptnsLkUpsID { get; set; }
        string AlarmOptnsLkUps_Name { get; set; }
    }

    public interface IHappyHourFilters
    {
        int HpyHrFltrID { get; set; }
        byte HpyHrFltr_PriceFlag { get; set; }
        decimal HpyHrFltr_PerValue { get; set; }

    }

    /* Interface for Logical Bar RD 27/11/2022*/
    public interface IMiscellaneous
    {
        long Misc_StctChkCntr { get; set; }
        long Misc_StctTrnCntr { get; set; }
        long Misc_Id { get; set; }
        long Misc_PstdTrnCntr { get; set; }
        string Misc_PstdTrnTyp2 { get; set; }
        bool Misc_IsPmsTmDlyEnbld { get; set; }
        double Misc_IsPmsTmDly { get; set; }
        bool Misc_IsPmsLdngZroRmMsg { get; set; }
        bool Misc_IsChkOtUpdtEnbld { get; set; }
        long Misc_ChkOtUpdtDys { get; set; }
        bool Misc_IsBrPlngEnbld { get; set; }
        double Misc_BrPlngIntvl { get; set; }
        bool Misc_MyIsBrEvntPlngEnbld { get; set; }
        double Misc_BrEvntPlngIntvrl { get; set; }
        string Misc_SltctdPrntr { get; set; }
        DateTime Misc_RmtoChkTmStmp { get; set; }
        long Misc_TlphnyMnRmDgts { get; set; }
        long Misc_TlphnyMxRmDgts { get; set; }
        long Misc_TlphnyMnPrdDgts { get; set; }
        long Misc_TlphnyMxPrdDgts { get; set; }
        string Misc_FlBckpDir { get; set; }
        int Misc_MinTemp { get; set; }
        int Misc_MaxTemp { get; set; }
        long Misc_GstMnts { get; set; }
        long Misc_HsAccnDly { get; set; }
        bool Misc_MyIsEnbldSndVdToPms { get; set; }
        bool Misc_MyIsEnbldRestckInvOnVd { get; set; }
        bool Misc_MyIsEnbldHdPhn { get; set; }
        string Misc_myAtmdtBrDfltIpAdd { get; set; }
        string Misc_SysTyp { get; set; }
        bool Misc_PmsLsOfln { get; set; }
        bool Misc_SttcPmsLsOfln { get; set; }
        int Misc_PmsDnChksTrshld { get; set; }
        DateTime Misc_LstPmsAdptTmstmp { get; set; }
        DateTime Misc_SttcLstPmsAdptTmstmp { get; set; }
        bool Misc_MyChrgRstckFee { get; set; }
        double Misc_MyRstckFee { get; set; }
        string Misc_StckPhnValue { get; set; }
        string Misc_myReStckngFeePrdCtgry { get; set; }
        string Misc_myReStckngFeeSaleCtgry { get; set; }
        string Misc_MaxNmBckps { get; set; }
        int Misc_MaxAgeBckps { get; set; }
        int Misc_VndTmOt { get; set; }
        string Misc_LicenseCode { get; set; }
        int Misc_OtgngPrcThrdCount { get; set; }
        int Misc_IncmngPrcThrdCount { get; set; }
        bool Misc_WrtDbgLines { get; set; }
        long Misc_ClrOutsndgCmdInt { get; set; }
        bool Misc_PshlrShlf { get; set; }
        bool Misc_SndKpAlvPlgns { get; set; }
        int Misc_GtPlgnAdrsSlp { get; set; }
        bool Misc_HideRSC { get; set; }
        int Misc_IncmngMsgNumThrds { get; set; }
        string Misc_BckUpStrtTm { get; set; }
    }
    public interface IConfigDevices
    {
        int DevID { get; set; }
        string Dev_Name { get; set; }
        string Dev_Device { get; set; }
        string Dev_Protocol { get; set; }
        int Dev_FIASInterface { get; set; }
        int Dev_CmdFrqncy { get; set; }
        int Dev_RplyFrqncy { get; set; }
        int Dev_DataRate { get; set; }
        int Dev_DataBits { get; set; }
        int Dev_StpBits { get; set; }
        string Dev_Parity { get; set; }
        string Dev_FlwCntrl { get; set; }
        int Dev_RmNmSz { get; set; }
        int Dev_LnkDwnTm { get; set; }
        int Dev_RstrtTm { get; set; }
        int Dev_UpdteTm { get; set; }
        int Dev_AckWaitTm { get; set; }
        int Dev_NakWaitTm { get; set; }
        byte Dev_SndSlesDrngUpdte { get; set; }
        byte Dev_NoRstrtMsgAtUpdte { get; set; }
        string Dev_IpAddress { get; set; }
        string Dev_IpPort { get; set; }
        byte Dev_Type { get; set; }
        string Dev_M10IPAddress { get; set; }
        string Dev_M10LstnrPort { get; set; }
        string Dev_Handshake { get; set; }
        int Dev_PollFreq { get; set; }
        decimal Dev_M10Version { get; set; }
        int Dev_SalesOutlet { get; set; }
        string Dev_InnerStateName { get; set; }
        string Dev_BaseUrl { get; set; }

        string Dev_ClientId { get; set; }

        string Dev_ClientSecret { get; set; }
        string Dev_AppKey { get; set; }
        string Dev_Scope { get; set; }
        string Dev_EnterpriseId { get; set; }

        string Dev_HotelId { get; set; }
        string Dev_ChainCode { get; set; }

        int Dev_CashierId { get; set; }
    }

     public interface IDevice
        {
            string? Dev_ComPort { get; set; }
            bool Dev_IsPollingEnabled { get; set; }
        }

     public interface IBarCommandStub
        {
            long BCSID { get; set; }
            string? BCS_Requstor { get; set; }
            string? BCS_IPAddrs { get; set; }
            string? BCS_CmdType { get; set; }
            int BCS_BarID { get; set; }
            string? BCS_RoomId { get; set; }
            int BCS_SeqN { get; set; }
            string? BCS_CmdObj { get; set; }
            string? BCS_CmdStr { get; set; }
            string? BCS_Session { get; set; }
            byte BCS_ReadSts { get; set; }
            byte BCS_CmdSts { get; set; }
            string? BCS_Guid { get; set; }
            DateTime BCS_CrntStmp { get; set; }
        }

        public interface IBarCommandStub1
        {
            dynamic OrgCmdObj { get; set; }
        }

        public interface IBarCmd
        {
            string? BCW_RmIds { get; set; }
            string? BCW_CmdTyp { get; set; }
            string? BCS_SubCmdType { get; set; }
            string? BCS_CmdSrc { get; set; }
            int[] BarStsLkupIds { get; set; }
            byte BCW_Reset { get; set; }
        }

        public interface IBarCmd1
        {
            byte BCW_SkipRfl { get; set; }
        }

        public interface IBarStatus
        {
            int BSID { get; set; }
            int BS_BarID { get; set; }
            byte BS_Sts { get; set; }
            DateTime BS_TimeStamp { get; set; }
        }

        public interface ISessionToken
        {
            string? Token { get; set; }
        }

        public interface ISyncUser
        {
            int UserID { get; set; }
            string User_FirstName { get; set; }
            string User_HHUPswrd { get; set; }
            string User_LoginId { get; set; }
            DateTime UserLog_HHU_LstLgn { get; set; }
            byte UserLog_HHU_InActivity { get; set; }
        }
        public interface ISyncRoomDtls
        {
            int RoomSetID { get; set; }
            string RoomSet_Name { get; set; }
            int RoomID { get; set; }
            string Room_Number { get; set; }
            int Room_NoOfBar { get; set; }
        }

        public interface IPMSLog
        {
            long PMSLOGID { get; set; }
            string PMSLOG_Bytes { get; set; }
            string PMSLOG_Data { get; set; }
            int PMSLOG_SentBy { get; set; }
            int PMSLOG_CmdTyp { get; set; }
            DateTime PMSLOG_TimeStmp { get; set; }
        }

        public interface ISyncRoomBarInfo
        {
            int RmBarID { get; set; }
            int RmBar_RoomID { get; set; }
            int RmBar_BarModelID { get; set; }
            string RmBar_BarID { get; set; }

            string BarPhyBle_BleAddr { get; set; }

            RoomRefillDataStatus? Bar_Status { get; set; }
            Reason? Bar_RefillReason { get; set; }

            string? Bar_Status_Str { get; set; }
            string? Bar_RefillReason_Str { get; set; }
            //RmBarModelInfo RmBarLockSts { get; set; }
            int RmBarLockSts { get; set; }
            string RmBarLockSts_Str { get; set; }



        }

        public interface ISyncBarDtls
        {
            int BrMnuDtlsId { get; set; }
            int BrMnuDtls_BarMenuId { get; set; }
            int BrMnuDtls_prdId { get; set; }
            int BarMenuId { get; set; }
            int BarMenu_MenuID { get; set; }
            decimal BrMnuDtls_prdPrc { get; set; }
            string BarMenu_Name { get; set; }

        }

    public interface ISale
    {
        long SaleId { get; set; }
        int Sale_BarId { get; set; }
        int Sale_RoomId { get; set; }
        int Sale_PrdId { get; set; }
        int Sale_ProductCategoryID { get; set; }
        int Sale_SalesCategoryID { get; set; }
        int Sale_TransactnId { get; set; }
        int Sale_Prd_ItemNo { get; set; }
        int Sale_Prd_ProductId { get; set; }
        string? Sale_SaleType { get; set; }
        decimal Sale_HtlCst { get; set; }
        decimal Sale_CstmrSlsPrc { get; set; }
        decimal Sale_HpyHrPrc { get; set; }
        int Sale_QtySold { get; set; }
        decimal Sale_ExtendedPrice { get; set; }
        decimal Sale_LineTotal { get; set; }
        int Sale_McsCheck { get; set; }
        byte Sale_UsedHHPrice { get; set; }
        string Sale_User { get; set; }
        string? Sale_Status { get; set; }
        DateTime Sale_SaleTimeStamp { get; set; }
        DateTime Sale_PstPmsDt { get; set; }
        DateTime Sale_VoidDt { get; set; }
        DateTime Sale_StsChngdDt { get; set; }
        string Sale_ChkSts { get; set; }
        string Sale_RmAccNum { get; set; }
        byte Sale_OcclusionByte { get; set; }
        long SaleCategory_TransactionCode { get; set; }
        long Prd_ArticleCode { get; set; }
        int? Sale_BarLocId { get; set; }
    }

            public interface IEvents
            {
                long EventId { get; set; }
                int Event_RoomID { get; set; }
                int Event_UserID { get; set; }
                string? Event_RoomNumber { get; set; }
                string? Event_UserName { get; set; }
                string? Event_Type { get; set; }
                string? Event_DoorCode { get; set; }
                string? Event_SafeCode { get; set; }
                string? Event_Desc { get; set; }
                DateTime Event_CreateTime { get; set; }
            }

            public interface IBarPhysicalPluginMdl
            {
                int BarPhy_BarId { get; set; }
                string? BarPhy_PluginType { get; set; }
                string? BarPhy_Name { get; set; }
                int BarPhy_Version { get; set; }
                DateTime BarPhy_LastUpdtd { get; set; }
                Bar BarPhy_parentBar { get; set; }
            }

            public interface IBarPhysicalId
            {
                int BarPhy_Id { get; set; }
            }

            public interface IBarModelLogicalPlugin
            {
                int BarLogPlgnId { get; set; }
                int BarLogPlgn_UnitIndex { get; set; } // the index by which this logicalplugin is referenced in bar shelf reports. 
                int BarLogPlgn_DescnfgID { get; set; }
                string BarLogPlgn_PluginType { get; set; }
                string BarLogPlgn_Name { get; set; }
                int BarLogPlgn_GipN { get; set; }
                int BarLogPlgn_GipAddr { get; set; }
                int BarLogPgn_Depth { get; set; }
                int BarLogPgn_Width { get; set; }
                DateTime BarLogPgn_LastUptd { get; set; }
            }

            public interface IBarPhyIrShelf
            {
                int BarPhyIR_Id { get; set; }
                int BarPhyIR_Depth { get; set; }
                int BarPhyIR_Width { get; set; }
                int BarPhyIR_nSensors { get; set; }
                byte BarPhyIR_RefillSts { get; set; }
                int BarPhyIR_PndingInactv { get; set; }
                int BarPhyIR_InactvDflt { get; set; }
                int BarPhyIR_ShlfSnsrState { get; set; }
                byte BarPhyIR_ShlfSnsrOccSts { get; set; }
                int BarPhyIR_ShlfSnsrVndCnt { get; set; }
                DateTime BarPhyIR_ShlfSnsrLastUpdtd { get; set; }
                int BarPhyIR_ShlfSnsrIdx { get; set; }

            }

            public interface IGipInfo
            {
                int GipNumber { get; set; }
                int GipAddress { get; set; }
            }

            public interface IBarIDNum
            {
                string? Bar_barId { get; set; }
            }

            public interface IBar
            {
                int Barid { get; set; }
                ResetProcessingState? Bar_resetState { get; set; }
                DateTime? Bar_lastResetTime { get; set; }
                string? Bar_ipAddress { get; set; }
                string? Bar_barReportedModel { get; set; }
                BarModelReadLockState? Bar_barReportedModelReadLock { get; set; }
                Stage? Bar_stageState { get; set; }
                int Bar_myLastProcessedEventId { get; set; }
                int Bar_myLstSalePrcsdEvntId { get; set; }
                long Bar_myLastExternalEventTimeStamp { get; set; }
                bool Bar_myIsInHhuRefillMode { get; set; }
                BarStatus? Bar_status { get; set; }
                int Bar_myEventBaseTimeTicks { get; set; }
                long Bar_myEventBaseTimeMillis { get; set; }
                bool Bar_myIsEthernetCapable { get; set; }
                BarLockSts? Bar_myLockStatus { get; set; }
                // HashSet<string>? Bar_problems { get; set; } -- GP
                //Problem? Bar_problems { get; set; }

                // Room? Bar_parentRoom { get; set; } // GP - Removed for insertion of room data
                BarRefillType? Bar_currentRefillType { get; set; }
                int Bar_numRefilled { get; set; }
                int Bar_numLeftEmpty { get; set; }
                int Bar_unscheduledRefillID { get; set; }
                //string Bar_refillStatus { get; set; } 
                int Bar_refillStatus { get; set; }
                Reason? Bar_refillReason { get; set; }
                int Bar_refilledBy { get; set; }
                string Bar_lastRefilledString { get; set; }
                string Bar_lastScheduledRefiller { get; set; }
                DateTime? Bar_lastRefilled { get; set; }
                string Bar_barType { get; set; }

                static Dictionary<string, int>? Bar_SyncBarIds { get; set; }
            }

            public interface IBar1
            {
                int Bar_RmBar_BarModelID { get; set; }
                int Bar_RmMenu_MenuId { get; set; }
                int Bar_DeviceID { get; set; }
                int Bar_RmMenu_Sts { get; set; }
                int Bar_RmMenu_PrfmMenuChng { get; set; }
                string barmenuname { get; set; }
                string Bar_stageState_str { get; set; }
                string Bar_myLockStatus_str { get; set; }
                int Bar_DesiredMenuID { get; set; }
                byte Bar_isInInspectMode { get; set; } //1 => True 
                                                       //string Bar_problems_str { get; set; }
            }

            public interface IRoomBarInventoryLocation
            {
                long RmBrInvLcId { get; set; }
                int RmBrInvLc_BrMnuLocId { get; set; }
                int RmBrInvLc_SensorState { get; set; }

                LocationState? RmBrInvLc_RmLocSte { get; set; }
                int RmBrInvLc_BarID { get; set; }
                DateTime RmBrInvLc_ExpLstRfld { get; set; }
                DateTime RmBrInvLc_ExpDt { get; set; }
                byte RmBrInvLc_InspctMde { get; set; }
                Product RmBrInvLc_ProdInfo { get; set; }
                BarLocation RmBrInvLc_BarLocInfo { get; set; }

            }
            public interface IBarLoction
            {
                int BarLocId { get; set; }
                int BarLoc_PositionX { get; set; }
                int BarLoc_PositionY { get; set; }
                string BarLoc_ShelfName { get; set; }
                int DescnfgID { get; set; }
            }

            public interface IBarPhyBluetooth
            {
                int BarPhyBle_Id { get; set; }
                string? BarPhyBle_Mode { get; set; }
                string? BarPhyBle_BleAddr { get; set; }
                string? BarPhyBlr_KcSerialVer { get; set; }

            }

            public interface IBarPhyCoax
            {
                int BarPhyCx_Id { get; set; }
                int BarPhyCx_MsgCount { get; set; }
                int BarPhyCx_CRCCount { get; set; }
                int BarPhyCx_GipTimeoutCount { get; set; }
                int BarPhyCx_SignalStrngth { get; set; }
            }

            public interface IBarPhyConfig
            {
                int BarPhyCnfg_Id { get; set; }
                byte BarPhyCnfg_CnfgSts { get; set; }
                byte BarPhyCnfg_IsMisCnfgd { get; set; }
            }
            public interface IBarPhyDatastore
            {
                int BarPhyDs_Id { get; set; }
                int BarPhyDs_MxEvntSpce { get; set; }
                byte BarPhyDs_RstFlg { get; set; }
                int BarPhyDs_nEvnts { get; set; }
                int BarPhyDs_FrstEvntId { get; set; }
                int BarPhyDs_NxtEvntId { get; set; }
                int BarPhyDs_HeadOffst { get; set; }
                int BarPhyDs_TailOffst { get; set; }
                int BarPhyDs_CrntOffst { get; set; }
                int BarPhyDs_nRcrds { get; set; }
                int BarPhyDs_NxtRcrdOffst { get; set; }
                long BarPhyDs_RcrdFreeSpce { get; set; }
                int BarPhyDs_DataSz { get; set; }
                long BarPhyDs_MxEvntId { get; set; }
            }

            public interface IBarPhyDirectcomm
            {
                int BarPhyDc_Id { get; set; }
                int BarPhyDc_MsgCount { get; set; }
                int BarPhyDc_CRCCount { get; set; }
                int BarPhyDc_GipTimeoutCount { get; set; }
            }

            public interface IBarPhyDoor
            {
                int BarPhyDr_Id { get; set; }
                byte BarPhyDr_DoorState { get; set; }
                byte BarPhyDr_LockState { get; set; }
                int BarPhyDr_IntrLghLvl { get; set; }
                int BarPhyDr_ExtrLghtLvl { get; set; }
                byte BarPhyDr_HasLck { get; set; }
                byte BarPhyDr_HasLght { get; set; }
                string? BarPhyDr_LckTyp { get; set; }
                int BarPhyDr_Temp { get; set; }
                byte BarPhyDr_IntndLckState { get; set; }
                int BarPhyDr_Requestor { get; set; }
                int BarPhyDr_Idx { get; set; }
            }

            public interface IBarPhyGlobal
            {
                int BarPhyGbl_Id { get; set; }
                byte BarPhyGbl_IsCommUp { get; set; }
            }

            public interface IBarPhyPlComm
            {
                int BarPhyPlc_ID { get; set; }
                string? BarPhyPlc_Mode { get; set; }
                byte BarPhyPlc_ParamsValid { get; set; }
                string? BarPhyPlc_FaultRsn { get; set; }
                string? BarPhyPlc_NeuronId { get; set; }
                int BarPhyPlc_SwVersion { get; set; }
                int BarPhyPlc_nFlshWrites { get; set; }
                int BarPhyPlc_PlapIpAddr { get; set; }
                int BarPhyPlc_PlapPortNo { get; set; }
                string? BarPhyPlc_PlapNeuronId { get; set; }
            }

            public interface IBarPhyPower
            {
                int BarPhyPwr_ID { get; set; }
                byte BarPhyPwr_MainCnctd { get; set; }
                byte BarPhyPwr_BtryOK { get; set; }
                int BarPhyPwr_BtryLvl { get; set; }
            }

            public interface IBarPhyRefill
            {
                int BarPhyRfl_ID { get; set; }
                byte BarPhyRfl_RflState { get; set; }
                byte BarPhyRfl_RflLckState { get; set; }
                byte BarPhyRfl_RflLedIsOn { get; set; }
            }

            public interface IBarPhySafe
            {
                int BarPhySf_ID { get; set; }
                byte BarPhySf_Cnctd { get; set; }
                byte BarPhySf_Lckd { get; set; }
            }

            public interface IBarPhyTwistedPair
            {
                int BarPhyTp_Id { get; set; }
                int BarPhyTp_MsgCount { get; set; }
                int BarPhyTp_CRCCount { get; set; }
                int BarPhyTp_GipTimeoutCount { get; set; }
            }

            public interface IBarPhyWiPort
            {
                int BarPhyWip_Id { get; set; }
                string? BarPhyWip_Mode { get; set; }
                string? BarPhyWip_IpAddr { get; set; }
                int BarPhyWip_SwVerson { get; set; }
                string? BarPhyWip_FileNm { get; set; }
                byte BarPhyWip_FaultRsn { get; set; }
                byte BarPhyWip_ParamsValid { get; set; }
                string? BarPhyWip_MacAddr { get; set; }
            }

            public interface IBarPhyZigbee
            {
                int BarPhyZig_Id { get; set; }
                int BarPhyZig_MsgCount { get; set; }
                int BarPhyZig_CRCCount { get; set; }
                int BarPhyZig_GipTimeoutCount { get; set; }
                string? BarPhyZig_Mode { get; set; }
                int BarPhyZig_PrtnrNakCnt { get; set; }
                int BarPhyZig_PrtnrRbtCnt { get; set; }
                byte BarPhyZig_LinkState { get; set; }
                string? BarPhyZig_IpAddr { get; set; }
                string? BarPhyZig_MacAddr { get; set; }
            }

            public interface IBarPhyXport
            {
                int BarPhyXp_Id { get; set; }
                string? BarPhyXp_Mode { get; set; }
                string? BarPhyXp_IpAddr { get; set; }
                int BarPhyXp_SwVerson { get; set; }
                string? BarPhyXp_FileNm { get; set; }
                byte BarPhyXp_FaultRsn { get; set; }
                byte BarPhyXp_ParamsValid { get; set; }
                string? BarPhyXp_MacAddr { get; set; }
            }

            public interface ISaleAdditionalInfo
            {
                int Bar_BarId { get; set; }
                string Room_Number { get; set; }
                string Product_Name { get; set; }
                string ProductCategory_Name { get; set; }
                string SalesCategory_Name { get; set; }

            }

            public interface ISaleUpdateType
            {
                string Sale_UpdtType { get; set; }
            }

            public interface IRefill
            {
                long RefillId { get; set; }
                string? RefillIds { get; set; }
                int Refill_CreatedBy { get; set; }
                int Refill_RefillerId { get; set; }
                string? RefillRooms { get; set; }
                string? Refill_RefillerName { get; set; }
                DateTime Refill_CreatedDt { get; set; }
                DateTime Refill_StartDt { get; set; }
                DateTime Refill_EndDt { get; set; }
                byte Refill_IsActive { get; set; }
                string? RoomSetIDs { get; set; }

                List<RoomBars>? RoomBarsLst { get; set; }
            }



            public interface IRoomBars
            {
                int RoomId { get; set; }

                List<BarsInRoomLst>? BarsInRoom { get; set; }
            }

            public interface IBarsInRoomLst
            {
                int BR_BarId { get; set; }
                string? BR_Bar_BarId { get; set; }
                Reason? BR_Bar_RefillReason { get; set; }
            }


            public interface IRefillroom
            {
                long RflRmID { get; set; }
                long RflRm_RefillId { get; set; }
                int RflRm_RoomID { get; set; }
                string Room_Number { get; set; }
                byte RflRm_Sts { get; set; }
                byte RRfDt_Status { get; set; }
                byte RRfDt_Reason { get; set; }
                byte RRfDt_IsConfirmed { get; set; }
                int RRfDt_LastSale { get; set; }

                string? AttdntREnt_RoomSts { get; set; }
                byte AttdntREnt_Reason { get; set; }

                string? Bar_refillReason_str { get; set; }

                int Barid { get; set; }
                string? Bar_barId { get; set; }

                int RflRm_Refilled { get; set; }
                DateTime AttdntREnt_EndTimeStamp { get; set; }
            }

            public interface IMcsCheck
            {
                int McsChkID { get; set; }
                int McsChk_UserID { get; set; }
                int McsChk_RoomID { get; set; }
                long McsChk_TransacID { get; set; }
                string? McsChk_RoomNum { get; set; }
                string? McsChk_AccontNum { get; set; }
                DateTime McsChk_DateOfSale { get; set; }
                decimal McsChk_SubTotal { get; set; }
                decimal McsChk_SrvcChrgTax { get; set; }
                decimal McsChk_SrvcChrgPrctg { get; set; }
                decimal McsChk_TaxPercentage_Prcntg { get; set; }
                decimal McsChk_ChkSrvChrgTx { get; set; }
                decimal McsChk_GrandTotal { get; set; }
                DateTime McsChk_DatePostedPms { get; set; }
                DateTime McsChk_DateVoided { get; set; }
                DateTime McsChk_DateStsChngd { get; set; }
                byte McsChk_ChckStatus { get; set; }

            }

            public interface IRoomBarInventory
            {
                long RmBrInvId { get; set; }
                int RmBrInv_RoomID { get; set; }
                int RmBrInv_BarId { get; set; }
                int RmBrInv_ProductId { get; set; }
                int RmBrInv_QtyInBar { get; set; }

            }

            public interface IBarMenuLocDtls
            {
                int BrMLocId { get; set; }
                int BrMLoc_BarLocId { get; set; }

            }

            public interface IExpirationCode
            {
                int ExpCdId { get; set; }
                string? ExpCd_Desc { get; set; }
                int ExpCd_ShlfLife { get; set; }
            }

            public interface IExtendPrdFlg
            {
                byte ExtndPrd_Flg { get; set; }
            }

            public interface IBarLocId
            {
                string? BarLocIds { get; set; }
            }
            public interface IBarid
            {
                int Barid { get; set; }

            }
            public interface IBar_BarId
            {
                string Bar_BarId { get; set; }
            }

            public interface IRmBrInvId
            {
                long RmBrInvId { get; set; }
            }

            public interface IIsBarAttached
            {
                int ISBarAttached { get; set; }
            }
            public interface IWebAttendant
            {
                string Room_Number { get; set; }
                byte RmPms_Sts { get; set; }
                bool priority { get; set; }
                byte AttdntREnt_StckngFee { get; set; }



            }

            public interface IRefillId
            {
                long RefillId { get; set; }
            }

            public interface IWebAttendantBar
            {
                string RmBar_BarID { get; set; }
                byte Bar_refillReason { get; set; }
                string Bar_refillReason_str { get; set; }
                byte Bar_refillStatus { get; set; }
                string Bar_refillStatus_str { get; set; }
                DateTime Bar_lastRefilled { get; set; }
                string? Room_last_refilled_by { get; set; }
                string? Room_scheduled_to { get; set; }
            }

            public interface IBarCommandInProcess_SS
            {
                long BCSID { get; set; }
                string? BCS_Requstor { get; set; }
                string? BCS_IPAddrs { get; set; }
                string? BCS_CmdType { get; set; }
                string? BCS_SubCmdType { get; set; }
                int BCS_BarID { get; set; }
                string? BCS_RoomId { get; set; }
                int BCS_SeqN { get; set; }
                string? BCS_CmdObj { get; set; }
                string? BCS_CmdStr { get; set; }
                string? BCS_Session { get; set; }
                byte BCS_ReadSts { get; set; }
                byte BCS_CmdSts { get; set; }
                DateTime BCS_ExpirationTime { get; set; }
                DateTime BCS_CrntStmp { get; set; }
                int BCS_commandRetry { get; set; }
                //SMR - 20/09/2022 - added to carry the actual class obj of every command
                dynamic? BCS_OrgCmdObj { get; set; }
            }

            public interface IReportFilters
            {
                string? StartDate { get; set; }
                string? EndDate { get; set; }
            }

            public interface IHhuEvents
            {
                long HhuEvntsID { get; set; }
                int EvntID { get; set; }
                string Bar_ID { get; set; }
                string Evntstr { get; set; }
                byte EvntPrcssdState { get; set; }
                string Event_Type { get; set; }
                int Event_Src { get; set; }
                DateTime Event_OccTimeStamp { get; set; }
                string Event_DeviceInfo { get; set; }
            }

            public interface ICommandStatus
            {
                int CmdSts_RoomId { get; set; }
                string CmdSts_BarId { get; set; }
                //StatusValue CmdSts_Status { get; set; }
                int CmdSts_Sequence { get; set; }
                bool CmdSts_IsCompoundMessage { get; set; }
            }

            public interface IRoomRefilllData
            {
                long RRfDt_Id { get; set; }
                RoomRefillDataStatus? RRfDt_Status { get; set; }
                string RRfDt_Status_str { get; set; }
                Reason? RRfDt_Reason { get; set; }
                string RRfDt_Reason_str { get; set; }
                byte RRfDt_IsConfirmed { get; set; }
                int RRfDt_LastSale { get; set; }
            }

            public interface IIpAddress
            {
                public string? Bar_ipAddress { get; set; }
            }

            public interface IStagestate
            {
                public Stage? Bar_stageState { get; set; }
            }

            //xml import -GP

            public interface IBarModelLogicalPluginBluetooth
            {
                int BarLogPlgnBleId { get; set; }
                string BarLogPlgnBle_HostCommTimeout { get; set; }
            }

            public interface IBarModelLogicalPluginDatastore
            {
                int BarLogPlgnDsId { get; set; }
                string BarLogPlgnDs_MaxEventSpace { get; set; }
            }

            public interface IBarModelLogicalPluginDirectcomm
            {
                int BarLogPlgnDcId { get; set; }
                string BarLogPlgnDc_HostCommTimeout { get; set; }
                string BarLogPlgnDc_DirectConnectTime { get; set; }
            }

            public interface IBarModelLogicalPluginDoor
            {
                int BarLogPlgnDrId { get; set; }
                string BarLogPlgnDr_HasLock { get; set; }
                string BarLogPlgnDr_HasLights { get; set; }
                string BarLogPlgnDr_LockType { get; set; }
                string BarLogPlgnDr_DoorCloseDelay { get; set; }
                string BarLogPlgnDr_MaxLockingTime { get; set; }
                string BarLogPlgnDr_MaxUnlockingTime { get; set; }
                string BarLogPlgnDr_ExtraLockingTime { get; set; }
                string BarLogPlgnDr_ExtraUnlockingTime { get; set; }
                string BarLogPlgnDr_LockOnMainsFailTime { get; set; }
                string BarLogPlgnDr_LockOnCommFailTime { get; set; }
                string BarLogPlgnDr_UnlockOnOpen { get; set; }
                string BarLogPlgnDr_InteriorLightLevel { get; set; }
                string BarLogPlgnDr_ExteriorLightLevel { get; set; }
            }

            public interface IBarModelLogicalPluginGlobal
            {
                int BarLogPlgnGblId { get; set; }
                string BarLogPlgnGbl_BarIdentifier { get; set; }
            }

            public interface IBarModelLogicalPluginIrShelf
            {
                int BarLogPlgnIRId { get; set; }
                string BarLogPlgnIR_Depth { get; set; }
                string BarLogPlgnIR_Width { get; set; }
                string BarLogPlgnIR_T0 { get; set; }
                string BarLogPlgnIR_T1 { get; set; }
                string BarLogPlgnIR_PgaPower1 { get; set; }
                string BarLogPlgnIR_PgaPower2 { get; set; }
                string BarLogPlgnIR_CmpPower { get; set; }
                string BarLogPlgnIR_Sensitivity { get; set; }
                string BarLogPlgnIR_InactiveSensors { get; set; }
                string BarLogPlgnIR_InactiveDefaults { get; set; }
                string BarLogPlgnIR_GainAmp1Low { get; set; }
                string BarLogPlgnIR_GainAmp1High { get; set; }
                string BarLogPlgnIR_GainAmp2Low { get; set; }
                string BarLogPlgnIR_GainAmp2High { get; set; }
                string BarLogPlgnIR_CmpThresholdLow { get; set; }
                string BarLogPlgnIR_CmpThresholdHigh { get; set; }
                string BarLogPlgnIR_DebounceScans { get; set; }
                string BarLogPlgnIR_VendTime { get; set; }
                string BarLogPlgnIR_OccludeTime { get; set; }
                string BarLogPlgnIR_InitialRefillRequired { get; set; }
            }

            public interface IBarModelLogicalPluginPower
            {
                int BarLogPlgnPwrId { get; set; }
                string BarLogPlgnPwr_BatteryThreshold { get; set; }
                string BarLogPlgnPwr_ShutdownDelay { get; set; }
            }

            public interface IBarModelLogicalPluginWiportcomm
            {
                int BarLogPlgnWipId { get; set; }
                string BarLogPlgnWip_HostCommTimeout { get; set; }
                string BarLogPlgnWip_HostCommFailTime { get; set; }
                string BarLogPlgnWip_EventPollTime { get; set; }
                string BarLogPlgnWip_HostIPAddress { get; set; }
                string BarLogPlgnWip_HostPort { get; set; }
                string BarLogPlgnWip_RegisterPeriod { get; set; }
                string BarLogPlgnWip_PluginIPAddress { get; set; }
                string BarLogPlgnWip_HostNBits { get; set; }
                string BarLogPlgnWip_GatewayIPAddress { get; set; }
                string BarLogPlgnWip_SecurityEnables { get; set; }
            }

            public interface IBarModelLogicalPluginZigbeecomm
            {
                int BarLogPlgnZigId { get; set; }
                string BarLogPlgnZig_HostCommTimeout { get; set; }
                string BarLogPlgnZig_HostCommFailTime { get; set; }
                string BarLogPlgnZig_EventPollTime { get; set; }
                string BarLogPlgnZig_HostIPAddress { get; set; }
                string BarLogPlgnZig_HostPort { get; set; }
                string BarLogPlgnZig_RegisterPeriod { get; set; }
                string BarLogPlgnZig_PluginIPAddress { get; set; }
                string BarLogPlgnZig_HostNBits { get; set; }
                string BarLogPlgnZig_GatewayIPAddress { get; set; }
                string BarLogPlgnZig_SecurityEnables { get; set; }
            }

            public interface IBarModelLogicalPluginXportcomm
            {
                int BarLogPlgnXpId { get; set; }
                string BarLogPlgnXp_HostCommTimeout { get; set; }
                string BarLogPlgnXp_HostCommFailTime { get; set; }
                string BarLogPlgnXp_EventPollTime { get; set; }
                string BarLogPlgnXp_HostIPAddress { get; set; }
                string BarLogPlgnXp_HostPort { get; set; }
                string BarLogPlgnXp_RegisterPeriod { get; set; }
                string BarLogPlgnXp_PluginIPAddress { get; set; }
                string BarLogPlgnXp_HostNBits { get; set; }
                string BarLogPlgnXp_GatewayIPAddress { get; set; }
                string BarLogPlgnXp_SecurityEnables { get; set; }
            }

            public interface IAdHocSale
            {
                long SaleTime { get; set; }
                int RoomId { get; set; }
                int UserId { get; set; }
                int PrdId { get; set; }
                int Quantity { get; set; }
                int CouponQuantity { get; set; }
                string Prd_Name { get; set; }
            }

            public interface IBarEvent
            {
                int _id { get; set; }
                int _barId { get; set; }
                bool _sent { get; set; }
                sbyte[] _encodedData { get; set; }
                TransactionType _transactionType { get; set; }
            }

            public interface IHHUEvent
            {
                long _timestamp { get; set; }
                int _barId { get; set; }
                int _refillId { get; set; }
                int _userId { get; set; }
            }

            public interface IExpiration
            {
                string mBarId { get; set; }
                int mLocationId { get; set; }
                string mExpiration { get; set; }
                string mLastRefillDate { get; set; }
                int mXmlMenuIndex { get; set; }
                int mShelfLife { get; set; }
            }

            public interface ILocationReportEvent
            {
                int _logicalNumber { get; set; }
                int _offset { get; set; }
            }

            public interface IMenuChangeEvent
            {
                int _menuId { get; set; }
            }

            public interface IMenuLocation
            {
                public int _shelfIndex { get; set; }
                public int _productId { get; set; }
                public bool _filled { get; set; }
                public bool _sensorLess { get; set; }
                public int _expirationIndex { get; set; }
                public int _menuLocationId { get; set; }
            }

            public interface IPoint
            {
                int _x { get; set; }
                int _y { get; set; }
            }
            public interface ISize
            {
                int _width { get; set; }
                int _height { get; set; }
            }

            public interface IHHULogger
            {
                int HHULgrID { get; set; }
                string HHULgr_CallerID { get; set; }
                List<HhuEvents> HHULgr_RflEvnts { get; set; }
                string? HHULgr_RflJSON { get; set; }
                byte HHULgr_ReadFlag { get; set; }
                DateTime HHULgr_InsertTime { get; set; }
            }

            public interface ISyncRoomDetails
            {
                int RoomId { get; set; }
                string? RoomNumber { get; set; }
                int RoomSetID { get; set; }
                int Barid { get; set; }
                int Bar_RmBar_BarModelID { get; set; }
                int Bar_RmMenu_MenuId { get; set; }
                string? Bar_barId { get; set; }
                int BarMenuId { get; set; }
                string BarMenuName { get; set; }
                BarModelMnuDef BrMdlMnudef { get; set; }
                RoomRefillDataStatus? RRfDt_Status { get; set; }

                Reason? Bar_refillReason { get; set; }

                string RmBar_Status_Str { get; set; }
                string RmBar_RefillReason_Str { get; set; }
                Reason? RRfDt_Reason { get; set; }
                string BarPhyBle_BleAddr { get; set; }
                byte RmPms_Sts { get; set; }
                long RefillId { get; set; }
                int Refill_RefillerId { get; set; }
                byte Refill_IsActive { get; set; }
            }

            // SMR - 19/08/2023
            public interface ISyncRoomDetails1
            {
                byte Bar_RmMenu_PrfmMenuChng { get; set; }
                int Bar_DesiredMenuID { get; set; }
                string Expctd_BarMenuName { get; set; }
                BarModelMnuDef Expctd_BrMdlMnudef { get; set; }
                string Bar_ipAddress { get; set; } //SMR - 02/17/2026 - Added barIP Address
            }

            public interface IBarProblems
            {
                int BrPrblmId { get; set; }
                int BarPrblm_BarId { get; set; }
                string BarPrblm_Bar_Barid { get; set; }
                Problem? BarPrblm_Reason { get; set; }
                string BarPrblm_Reason_string { get; set; }
                string? ErrorDesc { get; set; }
                int UserID { get; set; }
                string? SessionId { get; set; }
                DateTime BarPrblm_CurrentTimeStamp { get; set; }

            }

            public interface ICipherMaster
            {
                string EncryptData { get; set; }

                //string DecryptData { get; set; }

                string Token { get; set; }
                string? ErrorDesc { get; set; }
                string? SessionId { get; set; }
                int UserID { get; set; }
            }

            public interface IProductReference
            {
                int AddedQuantity { get; set; } //GP
                int RemovedQuantity { get; set; } //GP
                string Product_Reference { get; set; } //GP
            }

            public interface IAttendantRefill
            {
                long AttdntRflId { get; set; }
                int AttdntRfl_UserID { get; set; }
                int AttdntRfl_RoomID { get; set; }
                int AttdntRfl_BarId { get; set; }
                int AttdntRfl_PrdId { get; set; }
                int AttdntRfl_Qty { get; set; }
                int AttdntRfl_PhoneId { get; set; }
            }

            public interface IAttendantRefillEvents
            {
                long AttdntREntId { get; set; }
                int AttdntREnt_RefillId { get; set; }
                int AttdntREnt_UserID { get; set; }
                int AttdntREnt_RoomID { get; set; }
                int AttdntREnt_BarId { get; set; }
                RoomRefillDataStatus? AttdntREnt_RoomSts { get; set; }
                Reason? AttdntREnt_Reason { get; set; }
                DateTime AttdntREnt_StrtTimeStamp { get; set; }
                DateTime AttdntREnt_EndTimeStamp { get; set; }
            }
            public interface ISaleTaxField
            {
                decimal Sale_TaxField { get; set; }
            }

            public interface IRefillProductList
            {
                int RefillProductList_PrdId { get; set; }
                string RefillProductList_Prd_Name { get; set; }
                int RefillProductList_MinLvl { get; set; }
                int RefillProductList_Parlvl { get; set; }
                int RefillProductList_Requirement { get; set; }
                int RefillProductList_HotelStock { get; set; }
                int RefillProductList_ProductOnHand { get; set; }

            }

            public interface IRoomSetReason
            {
                int RoomSetID { get; set; }
                string? RoomSet_Name { get; set; }


            }

            public interface IRoomSetReason_Room
            {
                int RoomId { get; set; }
                string? RoomNumber { get; set; }
                Reason Reason { get; set; }
                string Reason_str { get; set; }
            }

            public interface IRoomRefillStatus
            {
                int ID { get; set; }
                int RoomID { get; set; }
                int UserID { get; set; }

                string Bar_BarID { get; set; }

                string Rm_Status { get; set; }

                string Rm_Reason { get; set; }
                string Rfflag { get; set; }
            }
            public interface IPmsStatusScreen
            {
                DateTime LastSaleDt { get; set; }
                DateTime LastOcclusionSaleDt { get; set; }
                DateTime LastPmsMsg { get; set; }
                DateTime LastBsMsg { get; set; }
                int LstMcsChk { get; set; }
                int LstOccMcsChk { get; set; }
                int NoOfErrors { get; set; }
                int CurrentPmsAlarms { get; set; }
                int LtstSaleMckChk { get; set; }
                int NewTrnsfrNum { get; set; }
                int CrntTrnsfrNum { get; set; }
            }
            public interface IBarProblemsAutoReset
            {
                int Barid { get; set; }
                string Bar_barId { get; set; }
                string Bar_ipAddress { get; set; }
                DateTime BarPrblm_CurrentTimeStamp { get; set; }
            }
            public interface IAdhocWebAttendant
            {
                int PrdID { get; set; }
                int PrdQty { get; set; }
                decimal SrvcChrgTax { get; set; }
                decimal SrvcChrgPrctg { get; set; }
                decimal ExtendedPrice { get; set; }
                decimal LineTotal { get; set; }
                public byte UsedHHPrice { get; set; }
            }

            public interface IWebAttendantSellOrRfl
            {
                int PrdID { get; set; }
                string Prd_Name { get; set; }
                int ParLvl { get; set; }
                int QtyInBar { get; set; }
                int QtyInStck { get; set; }
                int QtyAdhoc { get; set; }
            }

            public interface IProductDtls_Inspect
            {
                int RmBrInv_ProductId { get; set; }
                byte RmBrInvLc_InspctMde { get; set; }

            }

            public interface IAuto_Rprts
            {
                int auto_rprtsID { get; set; }
                int auto_Rprt_name_id { get; set; }
                string Rprts_Name { get; set; }
                string Recipient_Emails { get; set; }
                File_Type? auto_File_Type { get; set; }
                string File_Type_str { get; set; }
                Frequency? auto_Frequency { get; set; }
                string Frequency_str { get; set; }
                DateTime auto_rprts_DT { get; set; }
            }

            public interface IReport_Name
            {
                int ReportID { get; set; }
                string report_nme { get; set; }
            }

            public interface IMMSInWrapper
            {

                string APIKey { get; set; }
                // int LocID { get; set; } 
                // string Loc_CustID { get; set; }
                // string Loc_Systm { get; set; }
                // //int MonthRcrdID { get; set; }
                string MonthRcrd_YearMonth { get; set; }
                string Rptheader { get; set; }
                // int LMDID { get; set; }
                // int LMID { get; set; }
                // int LM_LocID { get; set; }
                // string LM_Desc { get; set; }
                //DateTime LM_DateCreated { get; set; }
                //int LM_NoOfRooms { get; set; }

            }

            public interface IMMSMenuInfo
            {
                //int LMID { get; set; }
                //int LM_LocID { get; set; }
                //string LM_Desc { get; set; }
                ////DateTime LM_DateCreated { get; set; }
                int LM_NoOfRooms { get; set; }
                //int LM_EmployeeID { get; set; }
                //DateTime LM_ChangeDate { get; set; }
                //int MonthRcrdID { get; set; }
                //DateTime MonthRcrd_YearMonth { get; set; }
            }

            public interface IMMSLocMenuItem
            {
                //int LMD_LMID { get; set; }
                //int LMD_ProductID { get; set; }
                //int LMD_BarPar { get; set; }
                //int LMD_NoOfFacings { get; set; }
                //int LMD_SuppID { get; set; }
                //string Supp_Desc { get; set; }
                //int LMD_StatusID { get; set; }
                //int LMD_EmployeeID { get; set; }
                //DateTime LMD_ChangeDate { get; set; }
                decimal LMD_SellinggPrice { get; set; }
                decimal LMD_ItemCost { get; set; }
                //DateTime LMD_CrntTime { get; set; }
                string Prd_Size { get; set; }
                string Prd_Desc { get; set; }
                //int salesCtgryID { get; set; }
                string salesCtgry_Desc { get; set; }
                //int ManufacrID { get; set; }
                //string Manufactr_Desc { get; set; }
                //int PrdctCtgryID { get;set; }
                string PrdctCtgry_Desc { get; set; }
                //int BrndID { get; set; }
                //string Brnd_Desc { get; set; }


            }

            public interface IMMSDlyanalyS4
            {
                int DlyAnlyS4_Avgnoactbars { get; set; }
                int DlyAnlyS4_Avlbarnts { get; set; }
                int DlyAnlyS4_Occbarnts { get; set; }
                int DlyAnlyS4_Seclckbbrnts { get; set; }
                int DlyAnlyS4_Unlckbrnts { get; set; }
                int DlyAnlyS4_Usdbrnts { get; set; }
                int DlyAnlyS4_ArtclsSld { get; set; }
                decimal DlyAnlyS4_ArtclsperChk { get; set; }
                decimal DlyAnlyS4_PriceperArtcl { get; set; }
                decimal DlyAnlyS4_AvgChck { get; set; }
                int DlyAnlyS4_UtlzPer { get; set; }
                decimal DlyAnlyS4_SlsPerocdRm { get; set; }
                decimal DlyAnlyS4_OccpPer { get; set; }
                decimal DlyAnlyS4_SlsPerInstRm { get; set; }
                decimal DlyAnlyS4_AllSls { get; set; }
                //int DlyAnlyS4_Genoclsons_Incl_Tx { get; set; }
                decimal DlyAnlyS4_GrsSls { get; set; }
                int DlyAnlyS4_Prod_Sls_Incl_Tx { get; set; }
                decimal DlyAnlyS4_Srvc_Chrg_Incl_Tx { get; set; }
                //int DlyAnlyS4_Prod_Sls_Excl_Tx { get; set; }
                //int DlyAnlyS4_Srvc_Chrg_Tx { get; set; }
                int DlyAnlyS4_Prod_Sls_Tx { get; set; }
                decimal DlyAnlyS4_Srvc_Chrg_Excl_Tx { get; set; }
                int DlyAnlyS4_CstGdsSold { get; set; }
                //int DlyAnlyS4_GrsMrgn { get; set; }
                //int DlyAnlyS4_Ttl_Sls_Exxl_Tx { get; set; }
                decimal DlyAnlyS4_Complmtr { get; set; }
                decimal DlyAnlyS4_Alwncs { get; set; }
                decimal DlyAnlyS4_Nt_Sls { get; set; }
                decimal DlyAnlyS4_AvgnoAttds { get; set; }
                decimal DlyAnlyS4_TtlHrsWrk { get; set; }
                int DlyAnlyS4_TtlRmsvstd { get; set; }
            }

            public interface IMMSPrdSls
            {
                //int ProductSalesId { get; set; }
                //int ProductSales_MthID { get; set; }
                //int ProductSales_LocID { get; set; }
                //int ProductSales_ProductID { get; set; }
                int ProductSales_NofSales { get; set; }
                decimal ProductSales_TtlCost { get; set; }
                decimal ProductSales_Revn { get; set; }
                decimal ProductSales_ServChrg { get; set; }
                //int ProductSales_PerctSlsTtl { get; set; }
                decimal ProductSales_PerctRvnTtl { get; set; }
                decimal ProductSales_GrsPrft { get; set; }
                //int ProductSales_PerctMrgCtrb { get; set; }
                //int ProductSales_NoYrlySls { get; set; }
                string ProductSales_Product_DescExcl { get; set; }
                //int ProductSales_Selprc { get; set; }
                //int ProductSales_Itmcst { get; set; }
                //string Brand_CharID { get; set; }
                //string Product_Desc { get; set; }
                //int Product_Size { get; set; }
                //int ProductSales_Gross { get; set; }
                decimal ProductSales_GrsPrdSls { get; set; }
                decimal ProductSales_Grspercmrgn { get; set; }
            }

            public interface IMMSRefill
            {
                //int DlyRefillID { get; set; }
                //int DlyRefill_MthID { get; set; }
                //int DlyRefill_LocID { get; set; }
                //string DlyRefill_User { get; set; }
                DateTime DlyRefill_StrtDate { get; set; }
                DateTime DlyRefill_EndDate { get; set; }
                int DlyRefill_Prepd { get; set; }
                int DlyRefill_Refld { get; set; }
                int DlyRefill_Dnd { get; set; }
                //int DlyRefill_NtRefld { get; set; }
                int DlyRefill_Reflperdy { get; set; }
                decimal DlyRefill_Effctv { get; set; }
                string DlyRefill_RflFlrtime { get; set; }
                decimal DlyRefill_NoBrsPrHr { get; set; }
                decimal DlyRefill_SrvcChrg { get; set; }
                //string DlyRefill_Comm { get; set; }
                //int DlyRefill_Vstd { get; set; }
            }

            public interface ISalesByPrd
            {
                int SBP_QtySold { get; set; }
                decimal SBP_Revenue { get; set; }
                decimal SBP_SrvcChrg { get; set; }
                decimal SBP_GrsPrdSls { get; set; }
                decimal SBP_TtlUntCst { get; set; }
                decimal SBP_GrsPrft { get; set; }
                decimal SBP_PrcntgSlsTtl { get; set; }
                decimal SBP_GrsMrginPrcntg { get; set; }
            }

            public interface IEventsReport
            {
                string? Evnt_UserName { get; set; }
                string? Evnt_RoomNumber { get; set; }
                string? Evnt_Type { get; set; }
                string? Evnt_Desc { get; set; }
                DateTime Evnt_CrtDtTime { get; set; }
                DateTime Evnt_RptTime { get; set; }
            }

            public interface IGuestSalesSmry
            {
                string GSS_RoomNum { get; set; }
                DateTime GSS_CheckedIn { get; set; }
                DateTime GSS_LstRflld { get; set; }

            }

            public interface IGuestSalesTblrRw
            {
                int GSR_SalesNum { get; set; }
                DateTime GSR_SaleTime { get; set; }
                string? GSR_PrdName { get; set; }
                decimal GSR_Price { get; set; }
                decimal GSR_SrvChrg { get; set; }
                string? GSR_SlsStatus { get; set; }
                string? GSR_Source { get; set; }
                DateTime GSR_ExpctDepture { get; set; }
                string? GSR_GstName { get; set; }
                string? GSR_AccNum { get; set; }
                byte GSR_OccByte { get; set; }
            }

            public interface IProductByMenuRpt
            {
                string? PBM_MenuNm { get; set; }
                string? PBM_PrdNm { get; set; }
                int PBM_ProductId { get; set; }
                string? PBM_ProdSize { get; set; }
                decimal PBM_SellPrc { get; set; }
                decimal PBM_UnitCst { get; set; }
                int PBM_BarParLvl { get; set; }
            }

            public interface IAttendantActRpt
            {
                string? AAR_UserName { get; set; }
                string? AAR_RmNum { get; set; }
                string? AAR_BarId { get; set; }
                string? AAR_RflSts { get; set; }
                string? AAR_RflReason { get; set; }
                DateTime AAR_RflDate { get; set; }
                int AttdntREnt_RefillId { get; set; }
            }

            public interface IRefillActivityRpt
            {
                string? RAR_UserName { get; set; }
                DateTime RAR_StrtDt { get; set; }
                DateTime RAR_EndDt { get; set; }
                int RAR_Prpared { get; set; }
                int RAR_Visited { get; set; }
                int RAR_Refilled { get; set; }
                int RAR_Dnd { get; set; }
                int RAR_NtRflled { get; set; }
                int RAR_RflPrDy { get; set; }
                decimal RAR_RflEffcny { get; set; }
                string? RAR_RflTime { get; set; }
                decimal RAR_SrvcChrg { get; set; }

            }

            public interface IRoomRflDtlsRpt
            {
                string? RRD_UserName { get; set; }
                string? RRD_RmNum { get; set; }
                string? RRD_BarId { get; set; }
                string? RRD_BarMenuName { get; set; }
            }

            public interface IMaintenanceRpt
            {
                string MR_RoomNum { get; set; }
                string? MR_BarID { get; set; }
                byte MR_Commfail { get; set; }
                byte MR_LockChk { get; set; }
                byte MR_Miscnfgd { get; set; }
                byte MR_Suspnd { get; set; }
                byte MR_Untest { get; set; }
                byte MR_Tested { get; set; }
                byte MR_Actv { get; set; }
                byte MR_Installed { get; set; }

                byte MRR_DoorState { get; set; }

                string? MRR_DoorState_str { get; set; }

                int MRR_Temp { get; set; }
                //string MRR_MscnfgrdSnsrs { get; set; }
            }

            public interface IRflStckReport
            {
                string? RSR_AttdntName { get; set; }
                string? RSR_PrdName { get; set; }
                int RSR_Qty { get; set; }
            }

            public interface IPrdExpDtlsReport
            {
                string? PED_RoomNum { get; set; }
                string? PED_PrdName { get; set; }
                string? PED_ShlfName { get; set; }
            }

            public interface IPrdExpSmryReport
            {
                string? PES_PrdName { get; set; }
                int PES_Qty { get; set; }
            }

            public interface ICrntRmInvReport
            {
                string? CRI_PrdName { get; set; }
                int CRI_Qty { get; set; }
                decimal CRI_TtlSaleVal { get; set; }
                decimal CRI_TtlCst { get; set; }
            }

            public interface ICrntInvtryReport
            {
                string? CI_PrdName { get; set; }
                int CI_ShlfQty { get; set; }
                int CI_RmQty { get; set; }
                int CI_TtlQty { get; set; }
                decimal CI_UntCst { get; set; }
                decimal CI_TtlCst { get; set; }
            }

            public interface IInventryOrdReport
            {
                string? IO_PrdName { get; set; }
                int IO_StckQty { get; set; }
                int IO_BarQty { get; set; }
                int IO_ReOrdPt { get; set; }
                int IO_ParLvl { get; set; }
                decimal IO_QtyToOrd { get; set; }
            }

            public interface IMaintenanceSmry
            {
                int MRS_CommFailCnt { get; set; }
                int MRS_LckChkCnt { get; set; }
                int MRS_MisCnfgCnt { get; set; }
                int MRS_SusPndCnt { get; set; }
                int MRS_InstldCnt { get; set; }
                int MRS_ActCnt { get; set; }
                int MRS_TestdCnt { get; set; }

            }

            public interface ISalesRprt
            {
                string RoomIDs { get; set; }
                DateTime StartDate { get; set; }
                DateTime EndDate { get; set; }
                string ProductIDs { get; set; }
                string ProductCategoryIDs { get; set; }
                string Sources { get; set; }
                string SaleTypes { get; set; }
                string Checks { get; set; }
            }
            public interface IRoomStatusRprtFlt
            {
                string RoomIDs { get; set; }
            }

            public interface IRoomStatusRprt
            {
                string BarLockSts { get; set; }
                string BarIntndLck { get; set; }
                string BarIntndLckTs { get; set; }
                string BarIntndLckRfl { get; set; }
                string RefillSts { get; set; }
                string BarStageState { get; set; }
                string GuestName { get; set; }
                string AccNumber { get; set; }
                DateTime CheckInDate { get; set; }
                DateTime ExpDeparture { get; set; }
                string BarSecruityLckSts { get; set; }

            }

            public interface IBarStatusRprt
            {
                string CurrentMenu { get; set; }
                string NewMenuName { get; set; }
                string? BarResetState { get; set; }
                string BarStageState { get; set; }
                string BarLockSts { get; set; }
            }

            public interface IBarSensorStatusRprt
            {
                string Shelf { get; set; }
                int X_Pos { get; set; }
                int Y_Pos { get; set; }
                string SensorState { get; set; }
                DateTime ExpirationDate { get; set; }
                DateTime Bar_lastRefilled { get; set; }
                public bool NdeFlg { get; set; }
            }

            public interface ISyncProductInfoInBar
            {
                long RmBrInvId { get; set; }
                string Room_Number { get; set; }
                string Bar_barId { get; set; }
                //int RmBrInv_BarId { get; set; }
                string? Prd_Name { get; set; }
                int RmBrInv_QtyInBar { get; set; }

            }

            public interface ISyncRoomBarInventory
            {
                long RmBrInvLocId { get; set; }
                int RmBrInv_RoomID { get; set; }
                int RmBrInv_BarId { get; set; }
                string? Bar_barId { get; set; }
                int RmBrInv_ProductId { get; set; }
                DateTime? RmBrInvLoc_ExptnDt { get; set; }
                string? Prd_ExprtnPrd { get; set; }
                public int RmBrInvLoc_BrMnuLocId { get; set; }
                public int RmBrInvLoc_BarLocId { get; set; }
            }

            public interface ISalesByPrdRprtFlt
            {
                string SBPF_ProductIDs { get; set; }
                string SBPF_SalesCategoryIDs { get; set; }
            }

            public interface IDateFlt
            {
                DateTime StartDate { get; set; }
                DateTime EndDate { get; set; }
            }

            public interface IEventsRprtFlt
            {
                string EF_Events { get; set; }
                string EF_UserNames { get; set; }
            }

            public interface IProdByMenuReportFlt
            {
                string PBMF_BarMenuIDs { get; set; }
            }

            public interface IAttendantActReportFlt
            {
                string AARF_RoomReasons { get; set; }


            }

            public interface IUserIDs
            {
                string UserIDs { get; set; }
            }

            public interface IRoomSts
            {
                string RoomSts { get; set; }
            }

            public interface IRoomReason
            {
                int RR_ID { get; set; }
                string RR_Reason { get; set; }
            }

            public interface IStckMvmntRprt
            {
                int SM_QtyInStck { get; set; }
                string SM_Reference { get; set; }
                int SM_Adjustment { get; set; }
                DateTime SM_TimeStamp { get; set; }
            }

            public interface IProductExpiration
            {
                public int PrdExpID { get; set; }
                public long RmBrInvLocId { get; set; }
                public int RmBrInv_RoomID { get; set; }
                public string? Bar_barId { get; set; }
                public int RmBrInv_ProductId { get; set; }
                public DateTime? RmBrInvLoc_ExptnDt { get; set; }
                public DateTime PrdExp_CurrentTimeStamp { get; set; }
            }

            public interface ISalesAnalysisRprt
            {
                decimal SA_Avgnoactbars { get; set; }
                int SA_Avlbarnts { get; set; }
                int SA_Occbarnts { get; set; }
                int SA_InstalledRooms { get; set; }
                int SA_Seclckbbrnts { get; set; }
                int SA_Unlckbrnts { get; set; }
                int SA_Usdbrnts { get; set; }
                int SA_ArtclsSld { get; set; }
                decimal SA_ArtclsperChk { get; set; }
                decimal SA_PriceperArtcl { get; set; }
                decimal SA_AvgChck { get; set; }
                decimal SA_UtlzPer { get; set; }
                decimal SA_SlsPerocdRm { get; set; }
                decimal SA_OccpPer { get; set; }
                decimal SA_SlsPerInstRm { get; set; }
                decimal SA_AllSlsInclTx { get; set; }
                decimal SA_AllSlsTx { get; set; }
                decimal SA_AllSlsExclTx { get; set; }
                decimal SA_Occ_Incl_Tx { get; set; }
                decimal SA_Occ_Tx { get; set; }
                decimal SA_Occ_Excl_Tx { get; set; }
                decimal SA_GrsSlsInclTx { get; set; }
                decimal SA_GrsSlsTx { get; set; }
                decimal SA_GrsSlsExclTx { get; set; }
                decimal SA_Prod_Sls_Incl_Tx { get; set; }
                decimal SA_Srvc_Chrg_Incl_Tx { get; set; }
                decimal SA_Prod_Sls_Excl_Tx { get; set; }
                decimal SA_Srvc_Chrg_Tx { get; set; }
                decimal SA_Prod_Sls_Tx { get; set; }
                decimal SA_Srvc_Chrg_Excl_Tx { get; set; }
                decimal SA_CstGdsSold { get; set; }
                decimal SA_GrsMrgn { get; set; }
                decimal SA_Ttl_Sls_Exxl_Tx { get; set; }
                decimal SA_Complmtr { get; set; }
                decimal SA_Alwncs { get; set; }
                decimal SA_Nt_Sls { get; set; }
                decimal SA_AvgnoAttds { get; set; }
                decimal SA_TtlHrsWrk { get; set; }
                int SA_TtlRmsvstd { get; set; }
                decimal SA_SlsPerocdBr { get; set; }
                decimal SA_SlsPerInstBr { get; set; }
                decimal SA_SlsPerUnlckdBr { get; set; }
                int SA_Refilled { get; set; }
                int SA_DND { get; set; }

                decimal SC_OccTtlPrdSls { get; set; }
                decimal SC_OccTtlSrvChrg { get; set; }
                decimal SC_OccTtlSrvChrgTx { get; set; }
                decimal SC_OccTtlPrdSlsTx { get; set; }
                decimal SC_OccTtlGrssSls { get; set; }

                decimal SA_GrsSlsRvnInclTx { get; set; }
                decimal SA_GrsSlsRvnTx { get; set; }
                decimal SA_GrsSlsRvnExclTx { get; set; }
                int SA_ErlstMcsChk { get; set; }
                int SA_LtstMcsChk { get; set; }

                decimal SC_PrevOccTtlPrdSls { get; set; }
                decimal SC_PrevOccTtlSrvChrg { get; set; }
                decimal SC_PrevOccTtlSrvChrgTx { get; set; }
                decimal SC_PrevOccTtlPrdSlsTx { get; set; }
                decimal SC_PrevOccTtlGrssSls { get; set; }
            }

            public interface ISalesCategoryAnalysis
            {
                string SCA_Ctgry { get; set; }
                decimal SCA_PrdSls { get; set; }
                decimal SCA_SrvChrg { get; set; }
                decimal SCA_SrvChrgTx { get; set; }
                decimal SCA_PrdSlsTx { get; set; }
                decimal SCA_GrssSls { get; set; }
                decimal SCA_TtlSlsPrcnt { get; set; }
                decimal SCA_Cst { get; set; }
                decimal SCA_CstPrcnt { get; set; }
                int SCA_QtySld { get; set; }
                decimal SCA_QtySldPrcnt { get; set; }
            }

            public interface IShelfEventStub
            {
                long SEId { get; set; }
                string? SE_BarId { get; set; }
                int SE_EvntId { get; set; }
                int SE_GipN { get; set; }
                int SE_PlgnAddr { get; set; }
                string? SE_ShlfStatus { get; set; }
                int SE_SensorNum { get; set; }
                int SE_PrdId { get; set; }
                string? SE_PrdName { get; set; }
                int SE_BarLocID { get; set; }
                int SE_BarMenuID { get; set; }
                int SE_BarMdlLgcPlgnId { get; set; }
                int SE_PosX { get; set; }
                int SE_PosY { get; set; }
                string? SE_RawEvent { get; set; }
            }

            public interface IMaintenanceReportFlt
            {
                DateTime MF_Date { get; set; }
                string? MF_DataTypes { get; set; }
            }

            public interface IInputSource
            {
                byte Source { get; set; }
            }

            public interface IAlarmReport
            {
                string alarmName { get; set; }
            }

            public interface IBarObjForAlarm
            {
                byte priority { get; set; }
                bool acknowledged { get; set; }
            }
            public interface IRoomStatus
            {
                int RS_ID { get; set; }
                string RS_Sts { get; set; }
            }

            public interface IFullBarRflLocEvnt
            {
                long FBRLEID { get; set; }
                int FBRLE_BarID { get; set; }
                string FBRLE_BarAddress { get; set; }
                int FBRLE_ShelfNUm { get; set; }
                string FBRLE_LocData { get; set; }

            }

            public interface IBarIrShlfDoorPlugin
            {
                string Bar_IpAddress { get; set; }
                string Bar_PluginType { get; set; }
                string Bar_PluginName { get; set; }
            }

            public interface IZigbeeConfig
            {
                int ZCID { get; set; }
                string ZC_BarId { get; set; }
                string ZC_DstRm { get; set; }
                string ZC_DstAddr { get; set; }
            }

            public interface IRflData
            {
                int refilled { get; set; }
                int scheduled { get; set; }
                string elapsed { get; set; }
            }

            public interface IRefillStatusRprt
            {
                long RefillId { get; set; }
                int Refill_CreatedBy { get; set; }
                int Refill_RefillerId { get; set; }
                string? Refill_RefillerName { get; set; }
                DateTime Refill_CreatedDt { get; set; }
                DateTime Refill_StartDt { get; set; }
                DateTime Refill_EndDt { get; set; }
                byte Refill_IsActive { get; set; }
                int Refill_Refilled { get; set; }
                int Refill_Scheduled { get; set; }
                string? Refill_Elapsed { get; set; }

            }

            public interface ILicense
            {
                string License_CustID { get; set; }
                string License_Key { get; set; }
                DateTime License_Exptn { get; set; }
            }

            public interface Ibarcincoutpms
            {
                long BarcincoutpmsID { get; set; }
                string Barcincoutpms_BarID { get; set; }
                byte Barcincoutpms_StatFlg { get; set; }
                string Baripcmdmsg { get; set; }

            }

            public interface IMisconfiguredBar
            {
                string? shelfName { get; set; }
                string? shelfstr { get; set; }
            }

            public interface INwTchReport
            {
                int NwTch_RoomID { get; set; }

                string NwTch_RoomIDs { get; set; }
                string NwTch_Room_Number { get; set; }
                string NwTch_Bar_barId { get; set; }
                Stage NwTch_RmBar_Sts { get; set; }
                string NwTch_RmBar_Sts_str { get; set; }
                string NwTch_BarPhyWip_MacAddr { get; set; }

                string NwTch_BarPhyXp_MacAddr { get; set; }
                string NwTch_BarPhyZig_MacAddr { get; set; }
                string NwTch_BarPhyBle_BleAddr { get; set; }
                string NwTch_BarIp { get; set; }
                string? NwTch_ZigbeeIp { get; set; }


            }

            public interface IUserPswrdLog
            {
                int UPLID { get; set; }
                int UPL_UserID { get; set; }

                string UPL_Password { get; set; }
                DateTime UPL_CreatedDt { get; set; }
                DateTime UPL_ExpirationDt { get; set; }
                string UPL_Salt { get; set; }
            }

            public interface IBackupOptns
            {
                int BckupOptnsID { get; set; }
                DateTime BckupOptns_Time { get; set; }
                int BckupOptns_Days { get; set; }
            }

            public interface IInternalGipLinkFailure
            {
                string IntrnlGF_Bar_BarID { get; set; }
                int IntrnlGF_GipN { get; set; }
                int IntrnlGF_PluginN { get; set; }
                int IntrnlGF_EventTime { get; set; }
                int IntrnlGF_ErrorCode { get; set; }
                int IntrnlGF_Data { get; set; }
            }

            public interface IZigbeeParams
            {
                int ZbPrms_ID { get; set; }
                int HostCommTimeout { get; set; }
                int HostConnTimeout { get; set; }
                int EventPollTime { get; set; }
                string HostIPAddress { get; set; }
                int RegisterPeriod { get; set; }
            }

            public interface IServerLink
            {
                byte SrvrLnk_ServerLnk { get; set; }
                byte SrvrLnk_RespTimeout { get; set; }
                byte SrvrLnk_MaxRetries { get; set; }
            }

            public interface IBarVersions
            {
                string BarVer_SysVer { get; set; }
                string BarVer_PC503Ver { get; set; }
            }

            /// Madhu - 10/15/2025 - Changed the datatype of BS_Value from int to long
            public interface IBarStatusData
            {
                public int BSID { get; set; }
                public int BS_BarID { get; set; }
                public int BS_BSLKID { get; set; }
                public String? BSLK_Prpty { get; set; }
                public String? BSLK_Unts { get; set; }
                public long BS_Value { get; set; }
            }

            public interface IBarStatusLkUp
            {
                public int BSLKID { get; set; }
                public String? BSLK_Prpty { get; set; }
                public String? BSLK_Unts { get; set; }
                public String? BSLK_Desc { get; set; }
                public String? BSLK_Frmt { get; set; }
            }

            public interface IBarStatusLookup
            {

                String? BSLK_Prpty { get; set; }
                int BS_BSLKID { get; set; }
                long BS_Value { get; set; }

                string BSLK_Units { get; set; }



            }

            public interface IBarStts
            {
                string? WiFiRSSILevel { get; set; }
                string? WiFiNoiseLevel { get; set; }
                string? WiFiBitRate { get; set; }
                string? WiFiChannelFrequency { get; set; }
                string? WiFiBandAndChannel { get; set; }
                string? WiFiLinkStatus { get; set; }
                string? EthernetLinkState { get; set; }
                string? GipRxByteCount { get; set; }
                string? GipTxByteCount { get; set; }
                string? GipRxMsgCount { get; set; }
                string? GipTxMsgCount { get; set; }
                string? GipRxBccFailureCnt { get; set; }
                string? GipRxTimeoutCount { get; set; }
                string? GipRxStubCount { get; set; }
                string? GipXferTimeoutCnt { get; set; }
                string? GipXferRetryCount { get; set; }
                string? GipXferRetryFailCnt { get; set; }
                string? TotalEventCount { get; set; }
                string? LostEventCount { get; set; }
                string? CurrentEventCount { get; set; }
                string? CpuUpTime { get; set; }
                string? CpuLoad { get; set; }
                string? CpuDieTemperature { get; set; }
                string? RamTotal { get; set; }
                string? RamUsed { get; set; }
                string? FrSpcOnRtPrttn { get; set; }
                string? FrSpcOnMdaCnfPrttn { get; set; }
                string? FrSpcOnMdaDtPrttn { get; set; }
                string? ColdBootCount { get; set; }
                string? WarmBootCount { get; set; }
                string? WatchdogBiteCnt { get; set; }
            }

            public interface IBarProperty
            {
                public string? NwTch_Bar_model { get; set; }
                Stage? NwTch_Bar_stageState { get; set; }
                public BarStts NwTch_Bar_Status { get; set; }
                byte NwTch_RmPms_Sts { get; set; }
                byte NwTch_BarPhyDr_LockState { get; set; }
                int NwTch_BarPhyZig_PrtnrNakCnt { get; set; }
                int NwTch_BarPhyZig_PrtnrRbtCnt { get; set; }
                public string? NwTch_BarPhyZig_LinkState { get; set; }
                string? NwTch_Comm_fail { get; set; }
                string? NwTch_Misconfig { get; set; }
                decimal NwTch_Online_Prct { get; set; }


            }

            public interface IRegisterMessage
            {
                long RM_id { get; set; }

                string RM_bar_id { get; set; }

                DateTime RM_rcvd_at { get; set; }

                DateTime RM_LastOffline { get; set; }

                DateTime RM_CrntTimeStamp { get; set; }
            }
 }
 