using NTPS5.BsnsOps.Model.Events;
using NTPS5.BsnsOps.Model.HHUEvents;

namespace NTPS5.BsnsOps.Model
{
    public class PmsStatusScreen : IPmsStatusScreen, IErrorDesc, ISessionId, IUserID
    {
        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }
        public int UserID { get; set; }
        public DateTime LastSaleDt { get; set; }
        public DateTime LastOcclusionSaleDt { get; set; }
        public DateTime LastPmsMsg { get; set; }
        public DateTime LastBsMsg { get; set; }
        public int LstMcsChk { get; set; }
        public int LstOccMcsChk { get; set; }
        public int NoOfErrors { get; set; }
        public int CurrentPmsAlarms { get; set; }
        public int LtstSaleMckChk { get; set; }
        public int NewTrnsfrNum { get; set; }
        public int CrntTrnsfrNum { get; set; }
    }

    public class Auto_Rprts : IErrorDesc, ISessionId, IUserID, IAuto_Rprts
    {
        public int auto_rprtsID { get; set; }
        public int auto_Rprt_name_id { get; set; }
        public string Rprts_Name { get; set; }
        public string Recipient_Emails { get; set; }
        public File_Type? auto_File_Type { get; set; }
        public string File_Type_str { get; set; }
        public Frequency? auto_Frequency { get; set; }
        public string Frequency_str { get; set; }
        public DateTime auto_rprts_DT { get; set; }
        public List<Report_Name> Lst_report_name { get; set; }
        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }
        public int UserID { get; set; }

    }


    public class Report_Name : IErrorDesc, ISessionId, IUserID, IReport_Name
    {
        public int ReportID { get; set; }
        public string report_nme { get; set; }
        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }
        public int UserID { get; set; }
    }

    public class SalesRprt : ISalesRprt, IErrorDesc, ISessionId, IUserID
    {
        public string RoomIDs { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string ProductIDs { get; set; }
        public string ProductCategoryIDs { get; set; }
        public string Sources { get; set; }
        public string SaleTypes { get; set; }
        public string Checks { get; set; }
        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }
        public int UserID { get; set; }
    }

    public class RoomStatusRprtFlt : IRoomStatusRprtFlt, IErrorDesc, ISessionId, IUserID, IRoomSts
    {
        public string RoomIDs { get; set; }
        public string RoomSts { get; set; }
        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }
        public int UserID { get; set; }
    }

    public class RoomStatusRprt : IRoomStatusRprt, IRoomNumber, IRoomId, IErrorDesc, ISessionId, IUserID, IRoomSts, IBarid, IBarIDNum
    {
        public string RoomSts { get; set; }
        public string BarLockSts { get; set; }
        public string BarIntndLck { get; set; }
        public string BarIntndLckTs { get; set; }
        public string BarIntndLckRfl { get; set; }
        public string RefillSts { get; set; }
        public string BarStageState { get; set; }
        public string GuestName { get; set; }
        public string AccNumber { get; set; }
        public string BarSecruityLckSts { get; set; }
        public DateTime CheckInDate { get; set; }
        public DateTime ExpDeparture { get; set; }
        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }
        public int UserID { get; set; }
        public int RoomId { get; set; }
        public string? RoomNumber { get; set; }
        public int Barid { get; set; }
        public string? Bar_barId { get; set; }
    }

    public class BarStatusRprtFlt : IMultipleRooms, IErrorDesc, ISessionId, IUserID
    {
        public string RoomIds { get; set; }
        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }
        public int UserID { get; set; }
    }

    public class BarStatusRprt : IRoomId, IRoomNumber, IBarid, IBar_BarId, IBarModelName, IBarStatusRprt, IErrorDesc, ISessionId, IUserID
    {
        public int RoomId { get; set; }
        public string? RoomNumber { get; set; }
        public int Barid { get; set; }
        public string Bar_BarId { get; set; }
        public string BarModel_Name { get; set; }
        public string CurrentMenu { get; set; }
        public string NewMenuName { get; set; }
        public string? BarResetState { get; set; }
        public string BarStageState { get; set; }
        public string BarLockSts { get; set; }

        //public DateTime Bar_lastRefilled {get;set;}
        public List<string> BarProblems { get; set; }
        public List<BarSensorStatusRprt> SensorsRprt { get; set; }
        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }
        public int UserID { get; set; }
    }

    public class BarSensorStatusRprt : IBarid, IBarSensorStatusRprt, IProductComm, IErrorDesc, ISessionId, IUserID
    {
        public int Barid { get; set; }
        public string Shelf { get; set; }
        public int X_Pos { get; set; }
        public int Y_Pos { get; set; }
        public string SensorState { get; set; }
        public DateTime ExpirationDate { get; set; }

        public DateTime Bar_lastRefilled { get; set; }
        public int PrdId { get; set; }
        public string? Prd_Name { get; set; }
        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }
        public int UserID { get; set; }
        public bool NdeFlg { get; set; }

    }

    public class SalesByPrdRprt : ISalesByPrd, IProductComm, IErrorDesc, ISessionId, IUserID
    {
        public int PrdId { get; set; }
        public string? Prd_Name { get; set; }
        public int SBP_QtySold { get; set; }
        public decimal SBP_Revenue { get; set; }
        public decimal SBP_SrvcChrg { get; set; }
        public decimal SBP_GrsPrdSls { get; set; }
        public decimal SBP_TtlUntCst { get; set; }
        public decimal SBP_GrsPrft { get; set; }
        public decimal SBP_PrcntgSlsTtl { get; set; }
        public decimal SBP_GrsMrginPrcntg { get; set; }


        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }
        public int UserID { get; set; }
    }

    public class EventsReport : IEventsReport, IErrorDesc, ISessionId, IUserID
    {
        public string? Evnt_UserName { get; set; }
        public string? Evnt_RoomNumber { get; set; }
        public string? Evnt_Type { get; set; }
        public string? Evnt_Desc { get; set; }
        public DateTime Evnt_CrtDtTime { get; set; }
        public DateTime Evnt_RptTime { get; set; }

        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }
        public int UserID { get; set; }
    }

    public class GuestSalesReport : IErrorDesc, ISessionId, IUserID
    {
        public List<GuestSalesSmry> LstGstSlsObj { get; set; }

        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }
        public int UserID { get; set; }
    }

    public class GuestSalesSmry : IGuestSalesSmry
    {
        public string GSS_RoomNum { get; set; }
        public DateTime GSS_CheckedIn { get; set; }
        public DateTime GSS_LstRflld { get; set; }

        public List<GuestSalesTableRow> lstgustSalesTblObj { get; set; }

    }

    public class GuestSalesTableRow : IGuestSalesTblrRw
    {
        public int GSR_SalesNum { get; set; }
        public DateTime GSR_SaleTime { get; set; }
        public string? GSR_PrdName { get; set; }
        public decimal GSR_Price { get; set; }
        public decimal GSR_SrvChrg { get; set; }
        public string? GSR_SlsStatus { get; set; }
        public string? GSR_Source { get; set; }
        public DateTime GSR_ExpctDepture { get; set; }
        public string? GSR_GstName { get; set; }
        public string? GSR_AccNum { get; set; }
        public byte GSR_OccByte { get; set; }
    }

    public class ProdByMenuReport : IProductByMenuRpt, IErrorDesc, ISessionId, IUserID
    {
        public string? PBM_MenuNm { get; set; }
        public string? PBM_PrdNm { get; set; }
        public int PBM_ProductId { get; set; }
        public string? PBM_ProdSize { get; set; }
        public decimal PBM_SellPrc { get; set; }
        public decimal PBM_UnitCst { get; set; }
        public int PBM_BarParLvl { get; set; }

        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }
        public int UserID { get; set; }
    }

    public class AttendantActReport : IAttendantActRpt, IErrorDesc, ISessionId, IUserID
    {
        public string? AAR_UserName { get; set; }
        public string? AAR_RmNum { get; set; }
        public string? AAR_BarId { get; set; }
        public string? AAR_RflSts { get; set; }
        public string? AAR_RflReason { get; set; }
        public DateTime AAR_RflDate { get; set; }
        public int AttdntREnt_RefillId { get; set; }
        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }
        public int UserID { get; set; }
        

    }

    public class RefillActReport : IRefillActivityRpt, IErrorDesc, ISessionId, IUserID
    {
        public string? RAR_UserName { get; set; }
        public DateTime RAR_StrtDt { get; set; }
        public DateTime RAR_EndDt { get; set; }
        public int RAR_Prpared { get; set; }
        public int RAR_Visited { get; set; }
        public int RAR_Refilled { get; set; }
        public int RAR_Dnd { get; set; }
        public int RAR_NtRflled { get; set; }
        public int RAR_RflPrDy { get; set; }
        public decimal RAR_RflEffcny { get; set; }
        public string? RAR_RflTime { get; set; }
        public decimal RAR_SrvcChrg { get; set; }

        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }
        public int UserID { get; set; }
    }

    public class RmReflDtlsReport : IRoomRflDtlsRpt, IErrorDesc, ISessionId, IUserID
    {
        public string? RRD_UserName { get; set; }
        public string? RRD_RmNum { get; set; }
        public string? RRD_BarId { get; set; }
        public string? RRD_BarMenuName { get; set; }
        public List<PrdExpSmryReport>? RRD_PrdInfo { get; set; }
        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }
        public int UserID { get; set; }
    }

    public class MaintenanceReport : IErrorDesc, ISessionId, IUserID
    {
        public MaintenanceSumry MntncSmryObj { get; set; }

        public List<MaintenanceReportRow> LstMntncRptRw { get; set; }
        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }
        public int UserID { get; set; }

    }

    public class MaintenanceReportRow : IMaintenanceRpt, IErrorDesc, ISessionId, IUserID
    {
        public string? MR_RoomNum { get; set; }
        public string? MR_BarID { get; set; }
        public byte MR_Commfail { get; set; }
        public byte MR_LockChk { get; set; }
        public byte MR_Miscnfgd { get; set; }
        public byte MR_Suspnd { get; set; }
        public byte MR_Untest { get; set; }
        public byte MR_Tested { get; set; }
        public byte MR_Actv { get; set; }
        public byte MR_Installed { get; set; }
        public List<MisconfiguredBar>? LstMscnfigSensors { get; set; }

        public byte MRR_DoorState { get; set; }

        public string? MRR_DoorState_str { get; set; }

        public int MRR_Temp { get; set; }
        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }
        public int UserID { get; set; }
    }

    public class MaintenanceSumry : IMaintenanceSmry
    {
        public int MRS_CommFailCnt { get; set; }
        public int MRS_LckChkCnt { get; set; }
        public int MRS_MisCnfgCnt { get; set; }
        public int MRS_SusPndCnt { get; set; }
        public int MRS_InstldCnt { get; set; }
        public int MRS_ActCnt { get; set; }
        public int MRS_TestdCnt { get; set; }

    }

    public class RflStckReport : IRflStckReport, IErrorDesc, ISessionId, IUserID
    {
        public string? RSR_AttdntName { get; set; }
        public string? RSR_PrdName { get; set; }
        public int RSR_Qty { get; set; }

        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }
        public int UserID { get; set; }
    }

    public class PrdExpDtlsReport : IPrdExpDtlsReport, IErrorDesc, ISessionId, IUserID, IBar_BarId
    {
        public string? PED_RoomNum { get; set; }
        public string? PED_PrdName { get; set; }
        public string? PED_ShlfName { get; set; }
        public string Bar_BarId { get; set; }

        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }
        public int UserID { get; set; }
    }

    public class PrdExpSmryReport : IPrdExpSmryReport, IErrorDesc, ISessionId, IUserID
    {
        public string? PES_PrdName { get; set; }
        public int PES_Qty { get; set; }

        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }
        public int UserID { get; set; }
    }

    public class CrntRmInvReport : ICrntRmInvReport, IErrorDesc, ISessionId, IUserID
    {
        public string? CRI_PrdName { get; set; }
        public int CRI_Qty { get; set; }
        public decimal CRI_TtlSaleVal { get; set; }
        public decimal CRI_TtlCst { get; set; }

        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }
        public int UserID { get; set; }
    }

    public class CrntInvtryReport : ICrntInvtryReport, IErrorDesc, ISessionId, IUserID
    {
        public string? CI_PrdName { get; set; }
        public int CI_ShlfQty { get; set; }
        public int CI_RmQty { get; set; }
        public int CI_TtlQty { get; set; }
        public decimal CI_UntCst { get; set; }
        public decimal CI_TtlCst { get; set; }

        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }
        public int UserID { get; set; }
    }

    public class InventoryOrdreport : IInventryOrdReport, IErrorDesc, ISessionId, IUserID
    {
        public string? IO_PrdName { get; set; }
        public int IO_StckQty { get; set; }
        public int IO_BarQty { get; set; }
        public int IO_ReOrdPt { get; set; }
        public int IO_ParLvl { get; set; }
        public decimal IO_QtyToOrd { get; set; }

        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }
        public int UserID { get; set; }
    }

    public class SalesByPrdRprtFlt : IMultipleRooms, ISalesByPrdRprtFlt, IDateFlt, IErrorDesc, ISessionId, IUserID
    {
        public string RoomIds { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string SBPF_ProductIDs { get; set; }
        public string SBPF_SalesCategoryIDs { get; set; }
        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }
        public int UserID { get; set; }
    }

    public class EventsRprtFlt : IMultipleRooms, IDateFlt, IEventsRprtFlt, IErrorDesc, ISessionId, IUserID
    {
        public string RoomIds { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string EF_Events { get; set; }
        public string EF_UserNames { get; set; }
        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }
        public int UserID { get; set; }
    }

    public class ProdByMenuReportFlt : IProdByMenuReportFlt, IErrorDesc, ISessionId, IUserID
    {
        public string PBMF_BarMenuIDs { get; set; }
        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }
        public int UserID { get; set; }
    }

    public class AttendantActReportFlt : IDateFlt, IUserIDs, IMultipleRooms, IRoomSts, IAttendantActReportFlt, IErrorDesc, ISessionId, IUserID
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string UserIDs { get; set; }
        public string RoomIds { get; set; }
        public string RoomSts { get; set; }
        public string AARF_RoomReasons { get; set; }
        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }
        public int UserID { get; set; }
       
    }

    public class AttendantActReportFltData : IErrorDesc, ISessionId, IUserID
    {
        public List<RoomReason> AARFD_RoomReasons { get; set; }
        public List<RoomStatus> AARFD_RoomStatuses { get; set; }
        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }
        public int UserID { get; set; }
    }

    public class RoomReason : IRoomReason
    {
        public int RR_ID { get; set; }
        public string RR_Reason { get; set; }
    }

    public class RefillActReportFlt : IDateFlt, IInputSource, IErrorDesc, ISessionId, IUserID
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public byte Source { get; set; }
        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }
        public int UserID { get; set; }
    }

    public class RmReflDtlsReportFlt : IUserIDs, IErrorDesc, ISessionId, IUserID, IReportFilters
    {
        public string UserIDs { get; set; }
        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }
        public int UserID { get; set; }
        public string StartDate { get; set; }
        public string EndDate { get; set; }
    }

    public class StckMvmntRprt : IProductComm, IStckMvmntRprt, IErrorDesc, ISessionId, IUserID
    {
        public int PrdId { get; set; }
        public string? Prd_Name { get; set; }
        public int SM_QtyInStck { get; set; }
        public string SM_Reference { get; set; }
        public int SM_Adjustment { get; set; }
        public DateTime SM_TimeStamp { get; set; }
        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }
        public int UserID { get; set; }
    }

    public class SalesAnalysisRprt : ISalesAnalysisRprt, IErrorDesc, ISessionId, IUserID
    {
        public decimal SA_Avgnoactbars { get; set; }
        public int SA_Avlbarnts { get; set; }
        public int SA_Occbarnts { get; set; }
        public int SA_InstalledRooms { get; set; }
        public int SA_Seclckbbrnts { get; set; }
        public int SA_Unlckbrnts { get; set; }
        public int SA_Usdbrnts { get; set; }
        public int SA_ArtclsSld { get; set; }
        public decimal SA_ArtclsperChk { get; set; }
        public decimal SA_PriceperArtcl { get; set; }
        public decimal SA_AvgChck { get; set; }
        public decimal SA_UtlzPer { get; set; }
        public decimal SA_SlsPerocdRm { get; set; }
        public decimal SA_OccpPer { get; set; }
        public decimal SA_SlsPerInstRm { get; set; }
        public decimal SA_CstGdsSold { get; set; }
        public decimal SA_GrsMrgn { get; set; }
        public decimal SA_Ttl_Sls_Exxl_Tx { get; set; }
        public decimal SA_Complmtr { get; set; }
        public decimal SA_Alwncs { get; set; }
        public decimal SA_Nt_Sls { get; set; }
        public decimal SA_AvgnoAttds { get; set; }
        public decimal SA_TtlHrsWrk { get; set; }
        public int SA_TtlRmsvstd { get; set; }
        public decimal SA_SlsPerocdBr { get; set; }
        public decimal SA_SlsPerInstBr { get; set; }
        public decimal SA_SlsPerUnlckdBr { get; set; }
        public int SA_Refilled { get; set; }
        public int SA_DND { get; set; }
        public List<SalesCategoryAnalysis>? SA_SlsCtrgy { get; set; }

        public decimal SC_OccTtlPrdSls { get; set; }
        public decimal SC_OccTtlSrvChrg { get; set; }
        public decimal SC_OccTtlSrvChrgTx { get; set; }
        public decimal SC_OccTtlPrdSlsTx { get; set; }
        public decimal SC_OccTtlGrssSls { get; set; }

        public decimal SA_AllSlsInclTx { get; set; }
        public decimal SA_AllSlsTx { get; set; }
        public decimal SA_AllSlsExclTx { get; set; }
        public decimal SA_Occ_Incl_Tx { get; set; }
        public decimal SA_Occ_Tx { get; set; }
        public decimal SA_Occ_Excl_Tx { get; set; }
        public decimal SA_GrsSlsInclTx { get; set; }
        public decimal SA_GrsSlsTx { get; set; }
        public decimal SA_GrsSlsExclTx { get; set; }

        public decimal SA_Prod_Sls_Incl_Tx { get; set; }
        public decimal SA_Prod_Sls_Tx { get; set; }
        public decimal SA_Prod_Sls_Excl_Tx { get; set; }
        public decimal SA_Srvc_Chrg_Incl_Tx { get; set; }
        public decimal SA_Srvc_Chrg_Tx { get; set; }
        public decimal SA_Srvc_Chrg_Excl_Tx { get; set; }

        public decimal SA_GrsSlsRvnInclTx { get; set; }
        public decimal SA_GrsSlsRvnTx { get; set; }
        public decimal SA_GrsSlsRvnExclTx { get; set; }
        public int SA_ErlstMcsChk { get; set; }
        public int SA_LtstMcsChk { get; set; }
        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }
        public int UserID { get; set; }
        public decimal SC_PrevOccTtlPrdSls { get; set; }
        public decimal SC_PrevOccTtlSrvChrg { get; set; }
        public decimal SC_PrevOccTtlSrvChrgTx { get; set; }
        public decimal SC_PrevOccTtlPrdSlsTx { get; set; }
        public decimal SC_PrevOccTtlGrssSls { get; set; }
    }

    public class SalesCategoryAnalysis : ISalesCategoryAnalysis, IErrorDesc, ISessionId, IUserID
    {
        public string SCA_Ctgry { get; set; }
        public decimal SCA_PrdSls { get; set; }
        public decimal SCA_SrvChrg { get; set; }
        public decimal SCA_SrvChrgTx { get; set; }
        public decimal SCA_PrdSlsTx { get; set; }
        public decimal SCA_GrssSls { get; set; }
        public decimal SCA_TtlSlsPrcnt { get; set; }
        public decimal SCA_Cst { get; set; }
        public decimal SCA_CstPrcnt { get; set; }
        public int SCA_QtySld { get; set; }
        public decimal SCA_QtySldPrcnt { get; set; }
        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }
        public int UserID { get; set; }
    }

    public class MaintenanceReportFlt : IMultipleRooms, IMaintenanceReportFlt, IErrorDesc, ISessionId, IUserID
    {
        public string RoomIds { get; set; }
        public DateTime MF_Date { get; set; }
        public string? MF_DataTypes { get; set; }
        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }
        public int UserID { get; set; }
    }

    public class AlarmReport : IAlarmReport, IErrorDesc, ISessionId, IUserID
    {
        public string alarmName { get; set; }
        public List<BarObjForAlarm> BarObj { get; set; }
        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }
        public int UserID { get; set; }
    }

    public class BarObjForAlarm : IBarIDNum, IBarObjForAlarm
    {
        public string? Bar_barId { get; set; }
        public byte priority { get; set; }
        public bool acknowledged { get; set; }
    }

    public class RoomStatus : IRoomStatus
    {
        public int RS_ID { get; set; }
        public string RS_Sts { get; set; }
    }

    public class RefillStatusRprt : IRefillStatusRprt, IErrorDesc, ISessionId, IUserID
    {
        public long RefillId { get; set; }
        public string? RefillIds { get; set; }
        public int Refill_CreatedBy { get; set; }
        public int Refill_RefillerId { get; set; }
        public string? Refill_RefillerName { get; set; }
        public DateTime Refill_CreatedDt { get; set; }
        public DateTime Refill_StartDt { get; set; }
        public DateTime Refill_EndDt { get; set; }
        public byte Refill_IsActive { get; set; }
        public int Refill_Refilled { get; set; }
        public int Refill_Scheduled { get; set; }
        public string? Refill_Elapsed { get; set; }
        public List<Refillroom>? Roominfo { get; set; }

        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }
        public int UserID { get; set; }

    }
    //public class NwTchReport : INwTchReport, IBarVersions, IErrorDesc, ISessionId, IUserID
    //{
    //    public int NwTch_RoomID { get; set; }
    //    public string? NwTch_RoomIDs { get; set; }
    //    public string? NWTch_Room_Number { get; set; }
    //    public string? NwTch_Bar_barId { get; set; }
    //    public Stage NWTch_RmBar_Sts { get; set; }
    //    public string? NWTch_RmBar_Sts_str { get; set; }
    //    public string? NwTch_BarPhyWip_MacAddr { get; set; }

    //    public string? NwTch_BarPhyXp_MacAddr { get; set; }
    //    public string? NwTch_BarPhyZig_MacAddr { get; set; }
    //    public string? NWTch_BarPhyBle_BleAddr { get; set; }
    //    public string? NWTch_BarIp { get; set; }
    //    public string? NWTch_ZigbeeIp { get; set; }
    //    public string? ErrorDesc { get; set; }
    //    public string? SessionId { get; set; }
    //    public int UserID { get; set; }
    //    public string? BarVer_SysVer { get; set; }
    //    public string? BarVer_PC503Ver { get; set; }
    //}


    public class NwTchReport : INwTchReport, IBarProperty, IErrorDesc, IUserID, ISessionId
    {
        public int NwTch_RoomID { get; set; }
        public string? NwTch_RoomIDs { get; set; }
        public string? NwTch_Room_Number { get; set; }
        public string? NwTch_Bar_barId { get; set; }
        public Stage NwTch_RmBar_Sts { get; set; }
        public string? NwTch_RmBar_Sts_str { get; set; }
        public string? NwTch_BarPhyWip_MacAddr { get; set; }

        public string? NwTch_BarPhyXp_MacAddr { get; set; }
        public string? NwTch_BarPhyZig_MacAddr { get; set; }
        public string? NwTch_BarPhyBle_BleAddr { get; set; }
        public string? NwTch_BarIp { get; set; }
        public string? NwTch_ZigbeeIp { get; set; }
        public string? NwTch_BarVer_SysVer { get; set; }
        public string? NwTch_BarVer_PC503Ver { get; set; }
        public BarStts NwTch_Bar_Status { get; set; }

        public string? NwTch_Bar_model { get; set; }
        public Stage? NwTch_Bar_stageState { get; set; }
        public byte NwTch_RmPms_Sts { get; set; }
        public byte NwTch_BarPhyDr_LockState { get; set; }
        public int NwTch_BarPhyZig_PrtnrNakCnt { get; set; }
        public int NwTch_BarPhyZig_PrtnrRbtCnt { get; set; }
        public string? NwTch_BarPhyZig_LinkState { get; set; }
        public string? NwTch_Comm_fail { get; set; }
        public string?  NwTch_Misconfig { get; set; }
        public  decimal NwTch_Online_Prct { get; set; }
        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }
        public int UserID { get; set; }
        
    }

    public class BarStts : IBarStts
    {
        public string? WiFiRSSILevel { get; set; }
        public string? WiFiNoiseLevel { get; set; }
        public string? WiFiBitRate { get; set; }
        public string? WiFiChannelFrequency { get; set; }
        public string? WiFiBandAndChannel { get; set; }
        public string? WiFiLinkStatus { get; set; }
        public string? EthernetLinkState { get; set; }
        public string? GipRxByteCount { get; set; }
        public string? GipTxByteCount { get; set; }
        public string? GipRxMsgCount { get; set; }
        public string? GipTxMsgCount { get; set; }
        public string? GipRxBccFailureCnt { get; set; }
        public string? GipRxTimeoutCount { get; set; }
        public string? GipRxStubCount { get; set; }
        public string? GipXferTimeoutCnt { get; set; }
        public string? GipXferRetryCount { get; set; }
        public string? GipXferRetryFailCnt { get; set; }
        public string? TotalEventCount { get; set; }
        public string? LostEventCount { get; set; }
        public string? CurrentEventCount { get; set; }
        public string? CpuUpTime { get; set; }
        public string? CpuLoad { get; set; }
        public string? CpuDieTemperature { get; set; }
        public string? RamTotal { get; set; }
        public string? RamUsed { get; set; }
        public string? FrSpcOnRtPrttn { get; set; }
        public string? FrSpcOnMdaCnfPrttn { get; set; }
        public string? FrSpcOnMdaDtPrttn { get; set; }
        public string? ColdBootCount { get; set; }
        public string? WarmBootCount { get; set; }
        public string? WatchdogBiteCnt { get; set; }
    }
    public class BarStatusLookup : IBarStatusLookup
    {

        public String? BSLK_Prpty { get; set; }
        public int BS_BSLKID { get; set; }
        public long BS_Value { get; set; }
        public string? BSLK_Units { get; set; }
    }
}
