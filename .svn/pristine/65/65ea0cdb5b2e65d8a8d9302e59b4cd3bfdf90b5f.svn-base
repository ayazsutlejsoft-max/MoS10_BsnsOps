
namespace NTPS5.BsnsOps.Model.Events
{
    public class Sale : ISale, ISaleAdditionalInfo, ISalesCategoryTaxes, ISalesCategoryTaxDlts, ITaxPercentage, IErrorDesc, ISessionId, IUserID, ISalesPMS, IBarLoction, IBarModelID, ISaleUpdateType, ISaleTaxField
    {
       
        // sale number, automatically generated and internal. Guaranteed unique.
        public long SaleId { get; set; }

        //Linked to Bar table
        public int Sale_BarId { get; set; }

        public int Bar_BarId { get; set; }


        // the room for which this sale is generated.
        public int Sale_RoomId { get; set; }

        public string Room_Number { get; set; }

        public int Sale_PrdId { get; set; }

        public string Product_Name { get; set; }

        

        // category such as "beer", "candy", "chocolate".
        public int Sale_ProductCategoryID { get; set; }
        public string ProductCategory_Name { get; set; }

        // The sale category (service charge and sales tax) associated with this
        // sale.  Pre-R1.03, this was associated with the product. Since 1.03,
        // different sales categories may be assigned to the same product on different
        // menus. So we must now explicitly record the sales category used with a sale
        // on the sale itself.  In the event this setting is null or '', the category
        // will be pulled from the product.
        // ** DAO pattern ; methods return a list of Sales and execute control actions.
        public int Sale_SalesCategoryID { get; set; }
        public string SalesCategory_Name { get; set; }
        // If Hotel is using 'Total Check' transaction type,
        // the column has no meaning to Sale and is set to 0.
        // If the hotel is using 'Individual Sale',
        // this number indicates that the sale is assigned a PMS transaction number
        // (the same as the associated check) and should be transmitted to the PMS.
        // In Individual sale there is always exactly one check assigned to one sale.

        public int Sale_TransactnId { get; set; }

        // External number which identifies this product to a PMS.
        public int Sale_Prd_ItemNo { get; set; }

        // a 9-digit DTMF string that uniquely identifies the
        public int Sale_Prd_ProductId { get; set; }

        //Values are :  "Occupied", "Vacant", "Security", "Complimentary", "Destocking" and "Adhoc"s
        public string? Sale_SaleType { get; set; }
        public decimal Sale_HtlCst { get; set; }

        // cost charged the customer, not including service charge. Taxes are included
        // IF inclusive taxes is set to "true", otherwise not.
        public decimal Sale_CstmrSlsPrc { get; set; }
        public decimal Sale_HpyHrPrc { get; set; }

        // normally this is the sale price of an item multiplied by the number
        // of items sold.
        public decimal Sale_ExtendedPrice { get; set; }

        // extendedPrice + taxes + service charge + service charge taxes.
        public decimal Sale_LineTotal { get; set; }

        // the quantity of items sold in this sale. Must be a minimum of 1.
        public int Sale_QtySold { get; set; }

        // Integer value indicating the identity of the check that this sale is a
        // part of. FK to McsCheck table. This table is called "MCSCheck" instead of
        // "check" because hibernate/mysql has a problem with "check".
        public int Sale_McsCheck { get ; set ; }

        //1 - if the sale was generated during Happy Hour
        public byte Sale_UsedHHPrice { get ; set ; }

        // the user who recorded the sale.
        public string Sale_User { get; set; }

        // indicates status of sale.  Should only be set to one of the pre-defined STATUS_ strings in this class.
        // Current status is  'pending' (if put into the system but not sent to PMS yet),
        // 'void_pending' (if voided, the void needs to go to the PMS , but hasn't been sent yet),
        // 'void_intransit' (if voided and being sent), 'intransit' ( a standard sale in the
        // process of being sent), or 'void'. If 'void',
        // the sale has been cancelled and this sale will have an entry in the VoidSale table.
        //"posted" / "Returned"
        public string? Sale_Status { get; set; }

        // the time at which the sale occurred.
        public DateTime Sale_SaleTimeStamp { get; set; }

        /* Taxes info - Start */
        public int SlsCtgryTxID { get; set; }

        // the portion of the sale price which is a service charge.  Essentially
        // an additional charge to cover re-stocking the bar.

        public decimal Sale_TaxField { get; set; } //GP
        public byte SlsCtgryTx_SrvcChrg { get; set; }

        // taxes on service charge.
        public decimal SlsCtgryTx_SrcvChrgPrcng { get; set; }
        public decimal SlsCtgryTx_SrcvChrgTax { get; set; }
        public string? SlsCtgryTx_TaxChoices { get; set; }
        public int SlsCtgryTxDtlsID { get; set; }
        public int SlsCtgryTxDtls_SlsCtgryTxID { get; set; }
        public int TaxPercentageId { get; set; }

        // Contains all sales taxes. Does NOT contain service charge taxes.
        public decimal TaxPercentage_Prcntg { get; set; }
        /* Taxes info - End */
        /* SMR - Start */
        public DateTime Sale_PstPmsDt { get; set; }
        public DateTime Sale_VoidDt { get; set; }
        public DateTime Sale_StsChngdDt { get; set; }
        public string Sale_ChkSts { get; set; }
        public string Sale_RmAccNum { get; set; }
        public byte Sale_OcclusionByte { get; set; }
        public int? Sale_BarLocId { get; set; }
        public int BarLocId { get; set; }
        public int BarLoc_PositionX { get; set; }
        public int BarLoc_PositionY { get; set; }
        public string BarLoc_ShelfName { get; set; }
        public int DescnfgID { get; set; }
        public int BarModelID { get; set; }
        public string Sale_UpdtType { get; set; }
        /* SMR - End */
        public int Sale_PmsStatus { get; set; }

        //SMR  - 03/10/2023 - New property for Service charge value -- (% or $)
        public byte SlsCtgryTx_SrvcChrgVal { get; set; }

        public long SaleCategory_TransactionCode { get; set; } 
        public long Prd_ArticleCode { get; set; }

        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }
        public int UserID { get; set; }
        public decimal TaxPercentage_Total { get; set; }

        //public string Account_Number { get; set; }

    }

    public class McsCheck : IMcsCheck, IErrorDesc, ISessionId, IUserID
    {
        public int McsChkID { get; set; }
        public int McsChk_UserID { get; set; }
        public int McsChk_RoomID { get; set; }
        public long McsChk_TransacID { get; set; }
        public string? McsChk_RoomNum { get; set; }
        public string? McsChk_AccontNum { get; set; }
        public DateTime McsChk_DateOfSale { get; set; }
        public decimal McsChk_SubTotal { get; set; }
        public decimal McsChk_SrvcChrgTax { get; set; }
        public decimal McsChk_SrvcChrgPrctg { get; set; }
        public decimal McsChk_TaxPercentage_Prcntg { get; set; }
        public decimal McsChk_ChkSrvChrgTx { get; set; }
        public decimal McsChk_GrandTotal { get; set; }
        public DateTime McsChk_DatePostedPms { get; set; }
        public DateTime McsChk_DateVoided { get; set; }
        public DateTime McsChk_DateStsChngd { get; set; }
        public byte McsChk_ChckStatus { get; set; }
        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }
        public int UserID { get; set; }
    }
}
