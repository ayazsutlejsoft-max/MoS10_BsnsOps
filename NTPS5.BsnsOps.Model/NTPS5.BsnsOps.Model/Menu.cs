namespace NTPS5.BsnsOps.Model
{
    /// <summary>
    /// Look Up For ProductCategory Contains ProductCategoryID and ProductCategory_Name
    /// </summary>
    [Dapper.Contrib.Extensions.Table("productcategory")]
    public class ProductCategory : IProductCategory, IErrorDesc, ISessionId, IUserID
    {
        [Dapper.Contrib.Extensions.Key]
        public int ProductCategoryID { get; set; }
        public string? ProductCategory_Name { get; set; }



        [Dapper.Contrib.Extensions.Write(false)]
        public string? ErrorDesc { get; set; }


        [Dapper.Contrib.Extensions.Write(false)]
        public int UserID { get; set; }

        [Dapper.Contrib.Extensions.Write(false)]
        public string? SessionId { get; set; }

    }

    /// <summary>
    /// Look Up For SalesCategory Contains SalesCategoryID and SalesCategory_Name
    /// </summary>

    [Dapper.Contrib.Extensions.Table("salescategory")]
    public class SalesCategory : ISalesCategory, IErrorDesc, ISessionId, IUserID
    {
        [Dapper.Contrib.Extensions.Key]
        public int SalesCategoryID { get; set; }
        public string? SalesCategory_Name { get; set; }
        public long SaleCategory_TransactionCode { get; set; }

        [Dapper.Contrib.Extensions.Write(false)]
        public string? ErrorDesc { get; set; }

        [Dapper.Contrib.Extensions.Write(false)]
        public int UserID { get; set; }

        [Dapper.Contrib.Extensions.Write(false)]
        public string SessionId { get; set; }
    }

    /// <summary>
    /// Look Up For Tax Contains TaxID and Tax_Name
    /// </summary>
    [Dapper.Contrib.Extensions.Table("tax")]
    public class Tax : ITax, IErrorDesc, ISessionId, IUserID
    {
        [Dapper.Contrib.Extensions.Key]
        public int TaxId { get; set; }
        public string? Tax_Name { get; set; }
        [Dapper.Contrib.Extensions.Write(false)]
        public string? ErrorDesc { get; set; }

        [Dapper.Contrib.Extensions.Write(false)]
        public int UserID { get; set; }
        [Dapper.Contrib.Extensions.Write(false)]
        public string? SessionId { get; set; }
    }

    /// <summary>
    /// SetUp Tax rates (Reference Tax Look Up)
    /// </summary>
    public class TaxPercentage : ITax, ITaxPercentage, IErrorDesc, ISessionId, IUserID
    {
        public int TaxPercentageId { get; set; }
        public int TaxId { get; set; }
        public string? Tax_Name { get; set; }
        public decimal TaxPercentage_Prcntg { get; set; }
        public string? ErrorDesc { get; set; }
        public int UserID { get; set; }
        public string? SessionId { get; set; }
        public decimal TaxPercentage_Total { get; set; }
    }

    /// <summary>
    /// Details for individual taxID(Linked to each sales category)
    /// </summary>
    public class SalesCategoryTaxDlts : ISalesCategoryTaxDlts, ITaxPercentage, IErrorDesc, ISessionId, ITax, IUserID
    {
        public int SlsCtgryTxDtlsID { get; set; }
        public int SlsCtgryTxDtls_SlsCtgryTxID { get; set; }

        public int TaxPercentageId { get; set; }
        public decimal TaxPercentage_Prcntg { get; set; }

        public int TaxId { get; set; }
        public string? Tax_Name { get; set; }

        public int UserID { get; set; }

        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }
        decimal ITaxPercentage.TaxPercentage_Total { get; set; }
    }

    /// <summary>
    /// Tax applied on sales category
    /// </summary>
    public class SalesCategoryTaxes : ISalesCategoryTaxes, ISalesCategory, IErrorDesc, ISessionId, IUserID
    {
        public int SlsCtgryTxID { get; set; }

        public int SalesCategoryID { get; set; }
        public string? SalesCategory_Name { get; set; }
        public long SaleCategory_TransactionCode { get; set; }

        public byte SlsCtgryTx_SrvcChrg { get; set; }
        public decimal SlsCtgryTx_SrcvChrgPrcng { get; set; }
        //total tax %
        public decimal SlsCtgryTx_SrcvChrgTax { get; set; }
        //Holds SetUp Tax IDs with separators(#C!)
        public string? SlsCtgryTx_TaxChoices { get; set; }

        //Holds Different setup tax values with %
        public List<SalesCategoryTaxDlts>? TaxChoices { get; set; }


        //SMR  - 03/10/2023 - New property for Service charge value -- (% or $) 1 - Dollar and 2 - Percentage
        public byte SlsCtgryTx_SrvcChrgVal { get; set; }

        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }

        public int UserID { get; set; }
    }

    /// <summary>
    /// Detailed calculation on taxes selected(linked to sales category)
    /// </summary>
    //ublic class TaxCalcDtls : ITaxCalcDtls, ITaxPercentage, ITax, IErrorDesc, ISessionId
    public class TaxCalcDtls :  ITaxPercentage, ITax, IErrorDesc, ISessionId, IUserID
    {
        public int TaxCalcDtlsID { get; set; }
        public int TaxCalcDtls_TaxCalcID { get; set; }

        public int TaxPercentageId { get; set; }
        public decimal TaxPercentage_Prcntg { get; set; }

        public decimal TaxCalcDtls_CalcVal { get; set; }

        public decimal TaxPercentage_Total { get; set; }

        public int TaxId { get; set; }
        public string? Tax_Name { get; set; }

       

        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }
        public int UserID { get; set; }
    }

    /// <summary>
    /// Tax calculator for salwscategory
    /// SMR - Interface needs to be created -- TBD
    /// </summary>
   // public class TaxCalc : ITaxCalc, ISalesCategory, IErrorDesc, ISessionId
    public class TaxCalc :  ISalesCategory, IErrorDesc, ISessionId, IUserID
    {
        public int TaxCalcId { get; set; }

        public int SalesCategoryID { get; set; }
        public string? SalesCategory_Name { get; set; }
        public long SaleCategory_TransactionCode { get; set; }
        

        public decimal TaxCalc_BasePrice { get; set; }
        public decimal TaxCalc_SrvcBasePrice { get; set; }

        public decimal TaxCalc_SrvChrg { get; set; }
        public decimal TaxCalc_SrvChrgTx { get; set; }

        //Holds tax amount applied on sales category compared to base price
        public List<TaxCalcDtls>? LstTaxValues { get; set; }
        
        //Holds tax amount calculated against service charge
        public List<TaxCalcDtls>? LstSrvChrgTaxValues { get; set; }

        public decimal TaxCalc_Total { get; set; }

        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }

        public int UserID { get; set; }
    }

    /// <summary>
    /// Product
    /// </summary>

    public class Product : IProduct, IProductCategory, ISalesCategory, IErrorDesc, ISessionId, IProductComm, IUserID,IMenu

    {
        public int PrdId { get; set; }
        public string? Prd_Name { get; set; }
        public int Prd_ItemNo { get; set; }
        public string? Prd_Size { get; set; }
        public int Prd_ProductId { get; set; }
        public string? Prd_Manfctr { get; set; }
        public string? Prd_ExprtnPrd { get; set; }
        public byte Prd_NxtAvlId { get; set; }
        public int Prd_QtyInStck { get; set; }
        public int Prd_ReOrdrLvl { get; set; }
        public decimal Prd_HtlCst { get; set; }
        public decimal Prd_CstmrSlsPrc { get; set; }
        public decimal Prd_HpyHrPrc { get; set; }
        public byte Prd_Status { get; set; }
        /* SMR - 18/04/2022 - date field for expiration end*/
        public DateTime? Prd_ExpryDt { get; set; }

        public int Prd_QtyInBr { get; set; }

        //Link to Product category
        public int ProductCategoryID { get; set; }
        public string? ProductCategory_Name { get; set; }

        //Link to Sales category
        public int SalesCategoryID { get; set; }
        public string? SalesCategory_Name { get; set; }

        public long SaleCategory_TransactionCode { get; set; }
        public int MenuID { get; set; }
        public string? Menu_Name { get; set; }

        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }
        public int UserID { get; set; }

        public long Prd_ArticleCode { get; set; }
    }

    /* Product Menu*/
    public class ProductSrchCrtria : IProductSrchCrtria, IErrorDesc, ISessionId, IUserID
    {
        public string? PrdctCtgryIds { get; set; }
        public string? SlsCtgryIds { get; set; }

        public int UserID { get; set; }
        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }
    }

    public class FltrdProduct : IFltrdProductLvl, IProductCategory, ISalesCategory, IErrorDesc, ISessionId, IProductComm, IUserID
    {
        public int PrdId { get; set; }
        public string? Prd_Name { get; set; }
        public string? Prd_Size { get; set; }
        public decimal Prd_CstmrSlsPrc { get; set; }
        public int Prd_ParLvl { get; set; }
        public int Prd_MinLvl { get; set; }

        //Link to Product category
        public int ProductCategoryID { get; set; }
        public string? ProductCategory_Name { get; set; }

        //Link to Sales category
        public int SalesCategoryID { get; set; }
        public string? SalesCategory_Name { get; set; }
        public long SaleCategory_TransactionCode { get; set; }

        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }

        public int UserID { get; set; }
    }



    public class MenuDetails : IMenuDtls, IFltrdProductLvl, IMenu,ISalesCategory, IErrorDesc, ISessionId,IProductComm, IUserID, IBarLocId, IProductReference

    {
        public int MnuDtlsId { get; set; }

        public int MenuID { get; set; }
        public string? Menu_Name { get; set; }

        public int PrdId { get; set; }
        public string? Prd_Name { get; set; }
        public string? Prd_Size { get; set; }
        public decimal Prd_CstmrSlsPrc { get; set; }
        public int Prd_ParLvl { get; set; }
        public int Prd_MinLvl { get; set; }

        public string? BarLocIds { get; set; }
        //Link to Sales category
        public int SalesCategoryID { get; set; }
        public string? SalesCategory_Name { get; set; }
        public  long SaleCategory_TransactionCode { get; set; }

        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }

        public int UserID { get; set; }
        public int AddedQuantity { get; set; } //GP
        public int RemovedQuantity { get;set; } //GP
        public string Product_Reference { get; set; } //GP
    }

    public class Menu : IMenu, IErrorDesc, ISessionId, IUserID
    {
        public int MenuID { get; set; }
        public string? Menu_Name { get; set; }

        public List<MenuDetails>? LstMenuDtls { get; set; }

        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }

        public int UserID { get; set; }
    }

    /* Bar Menu */
    public class BarMenu: IBarMenuId, IMenu, IBarModel, IErrorDesc, IIsBarAttached, ISessionId,IUserID, IBarModel1
    {
        public int BarMenuId { get; set; }
        public int MenuID { get; set; }
        public string? Menu_Name { get; set; }
        public BarModelMnuDef BrMdlMnudef { get; set; }
        public int BarModelID { get; set; }
        public int OldBarModelId { get; set; }
        public string? BarModel_FmlyNm { get; set; }
        public string? BarModel_Name { get; set; }
        public string? BarModel_ChlrTyp { get; set; }
        public List<MenuDetails>? LstMenuDtls { get; set; }

        public int ISBarAttached { get; set; }
        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }

        public int UserID { get; set; }
    }

    public class BarMenuLocDtls : IBarMenuLocDtls, IBarMenuId, IProductComm, IExpirationCode, IErrorDesc, ISessionId, IUserID, IExtendPrdFlg
    {
        public int BrMLocId { get; set; }
        public int BrMLoc_BarLocId { get; set; }
        public int BarMenuId { get; set; }
        public int PrdId { get; set; }
        public string? Prd_Name { get; set; }
        public byte ExtndPrd_Flg { get; set; }
        public int ExpCdId { get; set; }
        public string? ExpCd_Desc { get; set; }
        public int ExpCd_ShlfLife { get; set; }
        public string? ErrorDesc { get; set; }
        public string? SessionId { get; set; }
        public int UserID { get; set; }
    }

}
