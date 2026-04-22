using NTPS5.BsnsOps.Model;
using S5NTP.DBManagement;
using S5NTP.ErrorPublisher;
using S5NTP.MySQLCmdPrms;
using S5NTP.ResourcesBsnsOps;
using System.Data;

namespace MenuBsnsOps
{
    public class MenuLkUpCRUDOps : MySQLCmdRet
    {
        private ApplicationDefaults _appDflts;

        public MenuLkUpCRUDOps(ApplicationDefaults applicationDefaults)
        {
            _appDflts = applicationDefaults;
        }

        /// <summary>
        /// Get All Product Category Details and Individual ProductCategory based on ID
        /// SMR - 04/18/2022 - order by product category name
        /// </summary>
        /// <param name="pc">ProductCategory</param>
        /// <returns>
        /// List data - having one or more ProductCategory info
        /// </returns>
        public List<ProductCategory> GetAllProductCategoryDtls(ProductCategory pc)
        {
            DapperORM dpr = new(_appDflts);
            List<ProductCategory> LstPrdCatg = new();
            try
            {
                LstPrdCatg = dpr.GetAllRecordsGenericList<ProductCategory>().Cast<ProductCategory>().ToList();
                if (LstPrdCatg.Count > 0)
                {
                    if (pc.ProductCategoryID != 0)
                    {
                        pc = LstPrdCatg.SingleOrDefault(i => i.ProductCategoryID == pc.ProductCategoryID);
                        pc.ErrorDesc = "0 | Success";
                        LstPrdCatg.Clear();
                        LstPrdCatg.Add(pc);
                    }
                    LstPrdCatg.FirstOrDefault().ErrorDesc = "0 | Success";
                    LstPrdCatg.OrderBy(o => o.ProductCategory_Name).ToList();
                }
                else
                {
                    LstPrdCatg = new List<ProductCategory> { new ProductCategory { ErrorDesc = "-1 | No data found" } };
                }
            }
            catch (Exception execp)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(execp, "Internal Server Error - GetAllProductCategoryDtls", this.GetType().Name);
                LstPrdCatg = new List<ProductCategory> { new ProductCategory { ErrorDesc = helper_repository.strinternalerror + " - GetAllProductCategoryDtls" } };
            }
            LstPrdCatg = LstPrdCatg.OrderBy(i => i.ProductCategory_Name).ToList();
            return LstPrdCatg;
        }
 
        /// <summary>
        /// ADH -- 17/02/2022 -- Insert or Update Product Category Info
        /// ADH -- 08/04/2022 -- Changed Alert Message for Success,Duplicates
        /// </summary>
        /// <param name="pc">ProductCategory</param>
        /// <returns>
        /// [Comretvalues] - Flag (success/fail)
        /// </returns>
        public Comretvalues ProductCategory_Save(ProductCategory pc)
        {
            Comretvalues Cmrt = new();
            DapperORM dpr = new(_appDflts);
            try
            {
                if (pc.ProductCategoryID > 0)
                {
                    int affectedFlag = dpr.UpdateGeneric<ProductCategory>(pc);
                    if (affectedFlag==0)
                        Cmrt = new Comretvalues { Comm_ErrorDesc = "0 | Product Category Updated Successfully" };

                    else if(affectedFlag== -3)
                        Cmrt = new Comretvalues { Comm_ErrorDesc = "-3 | Duplicate Product Category name" };


                    else
                        Cmrt = new Comretvalues { Comm_ErrorDesc = "-1 | Product Category Update Failed" };
                }
                else
                {
                    int affectedRowId = dpr.InsertGeneric<ProductCategory>(pc);
                    if (affectedRowId > 0)
                    Cmrt = new Comretvalues { Comm_ErrorDesc = "0 | Product Category Added Successfully" };

                   else if(affectedRowId == -3)
                 
                       Cmrt = new Comretvalues { Comm_ErrorDesc = "-1 | Duplicate Product Category Name" };

                    else
                        Cmrt = new Comretvalues { Comm_ErrorDesc = "-1 | Product Category Insert Failed" };
                }

            }
            
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new S5NTPErrorPublisher(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - ProductCategory_Save", this.GetType().Name);
                Cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + " - ProductCategory_Save" };
            }
            return Cmrt;
        }


        /// <summary>
        /// ADH -- 17/02/2022 -- Delete Product Category Info
        /// </summary>
        /// <param name="pc">ProductCategory</param>
        /// <returns>
        /// [Comretvalues] - Flag (success/fail)
        /// </returns>
        public Comretvalues ProductCategory_Delete(ProductCategory pc)
        {
            Comretvalues Cmrt = new();
            DapperORM dpr = new(_appDflts);
            try
            {

                bool affectedFlag = dpr.DeleteGeneric<ProductCategory>(pc);
                if (affectedFlag)
                    Cmrt = new Comretvalues { Comm_ErrorDesc = "0 | Product Category Deleted Successfully" };
                else
                    Cmrt = new Comretvalues { Comm_ErrorDesc = "-1 | No data found" };
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new S5NTPErrorPublisher(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - ProductCategory_Delete", this.GetType().Name);
                Cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + " - ProductCategory_Delete" };
            }
            return Cmrt;
        }

        /// <summary>
        /// Get All Sales Category Details and Individual Sales Category based on ID
        /// SMR - 04/18/2022 - order by sales category name
        /// </summary>
        /// <param name="sc">SalesCategory</param>
        /// <returns>
        /// List data - having one or more SalesCategory info
        /// </returns>
        public List<SalesCategory> GetAllSalesCategoryDtls(SalesCategory sc)
        {
            DapperORM dpr = new(_appDflts);
            List<SalesCategory> LstSalCatg = new();
            try
            {
                LstSalCatg = dpr.GetAllRecordsGenericList<SalesCategory>().Cast<SalesCategory>().ToList();
                if (LstSalCatg.Count > 0)
                {
                    if (sc.SalesCategoryID != 0)
                    {
                        sc = LstSalCatg.SingleOrDefault(i => i.SalesCategoryID == sc.SalesCategoryID);
                        sc.ErrorDesc = "0 | Success";
                        LstSalCatg.Clear();
                        LstSalCatg.Add(sc);
                    }
                    LstSalCatg.FirstOrDefault().ErrorDesc = "0 | Success";
                    LstSalCatg.OrderBy(o => o.SalesCategory_Name).ToList();
                }
                else
                {
                    LstSalCatg = new List<SalesCategory> { new SalesCategory { ErrorDesc = "-1 | No data found" } };
                }
            }
            catch (Exception execp)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(execp, "Internal Server Error - GetAllSalesCategoryDtls", this.GetType().Name);
                LstSalCatg = new List<SalesCategory> { new SalesCategory { ErrorDesc = helper_repository.strinternalerror + " - GetAllSalesCategoryDtls" } };
            }
            LstSalCatg= LstSalCatg.OrderBy(i => i.SalesCategory_Name).ToList();



            return LstSalCatg;
        }

        /// <summary>
        /// ADH -- 17/02/2022 -- Insert or Update Sales Category  Info
        /// </summary>
        /// <param name="sc">SalesCategory</param>
        /// <returns>
        /// [Comretvalues] - Flag (success/fail)
        /// </returns>
        public Comretvalues SalesCategory_Save(SalesCategory sc)
        {
            Comretvalues Cmrt = new();
            DapperORM dpr = new(_appDflts);
            try
            {
                if (sc.SalesCategoryID > 0)
                {
                    int affectedFlag = dpr.UpdateGeneric<SalesCategory>(sc);
                    if (affectedFlag==0)
                        Cmrt = new Comretvalues { Comm_ErrorDesc = "0 | Sales Category Updated Successfully" };
                    else if (affectedFlag == -3)
                        Cmrt = new Comretvalues { Comm_ErrorDesc = "-1 | Duplicate Sales Category Name" };
                    else
                        Cmrt = new Comretvalues { Comm_ErrorDesc = "-1 |  Sales Category Update Failed" };
                }
                else
                {
                    int affectedRowId = dpr.InsertGeneric<SalesCategory>(sc);
                    if (affectedRowId > 0)
                        Cmrt = new Comretvalues { Comm_ErrorDesc = "0 | Sales Category Added Successfully" };
                    else if (affectedRowId == -3)

                        Cmrt = new Comretvalues { Comm_ErrorDesc = "-1 | Duplicate Sales Category Name" };
                    else
                        Cmrt = new Comretvalues { Comm_ErrorDesc = "-1 | Sales Category Insert Failed" };
                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new S5NTPErrorPublisher(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - SalesCategory_Save", this.GetType().Name);
                Cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + " - SalesCategory_Save" };
            }
            return Cmrt;
        }


        /// <summary>
        /// ADH -- 17/02/2022 -- Delete Sales Category Info based On ID 
        /// </summary>
        /// <param name="sc">SalesCategory</param>
        /// <returns>
        /// [Comretvalues] - Flag (success/fail)
        /// </returns>
        public Comretvalues SalesCategory_Delete(SalesCategory sc)
        {
            Comretvalues Cmrt = new();
            DapperORM dpr = new(_appDflts);
            try
            {

                bool affectedFlag = dpr.DeleteGeneric<SalesCategory>(sc);
                if (affectedFlag)
                    Cmrt = new Comretvalues { Comm_ErrorDesc = "0 | Sales Category Deleted Successfully" };
                else
                    Cmrt = new Comretvalues { Comm_ErrorDesc = "-1 | No data found" };
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new S5NTPErrorPublisher(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - ProductCategory_Delete", this.GetType().Name);
                Cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + " - SalesCategory_Delete" };
            }
            return Cmrt;
        }

        /// <summary>
        /// SMR - 24/02/2022 - Get All or Individual Tax
        /// </summary>
        /// <param name="tx">Tax</param>
        /// <returns>
        /// List of Taxes
        /// </returns>
        public List<Tax> GetAllTax(Tax tx)
        {
            DapperORM dpr = new(_appDflts);
            List<Tax> LstTax = new();
            try
            {
                LstTax = dpr.GetAllRecordsGenericList<Tax>().Cast<Tax>().ToList();
                if (LstTax.Count > 0)
                {
                    if (tx.TaxId != 0)
                    {
                        tx = LstTax.SingleOrDefault(i => i.TaxId == tx.TaxId);
                        tx.ErrorDesc = "0 | Success";
                        LstTax.Clear();
                        LstTax.Add(tx);
                    }
                    LstTax.FirstOrDefault().ErrorDesc = "0 | Success";
                }
                else
                {
                    LstTax = new List<Tax> { new Tax { ErrorDesc = "-1 | No data found" } };
                }
            }
            catch (Exception execp)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(execp, "Internal Server Error - GetAllTax", this.GetType().Name);
                LstTax = new List<Tax> { new Tax { ErrorDesc = helper_repository.strinternalerror + " - GetAllTax" } };
            }
            return LstTax;
        }

        /// <summary>
        /// SMR - 24/02/2022 - Insert and Update Tax Look Up
        /// </summary>
        /// <param name="tx">Tax</param>
        /// <returns>
        /// Comretvalues -- Id - affected Row Id
        /// </returns>
        public Comretvalues Tax_Save(Tax tx)
        {
            Comretvalues Cmrt = new();
            DapperORM dpr = new(_appDflts);
            try
            {
                if (tx.TaxId > 0)
                {
                    int affectedFlag = dpr.UpdateGeneric<Tax>(tx);
                    if (affectedFlag==0)
                        Cmrt = new Comretvalues { Comm_ErrorDesc = "0| Tax Updated Successfully" };
                    else if (affectedFlag == -3)
                        Cmrt = new Comretvalues { Comm_ErrorDesc = "-3 | Duplicate Tax Name" };
                    else
                        Cmrt = new Comretvalues { Comm_ErrorDesc = "-1 | Tax Update Failed" };
                }
                else
                {
                    int affectedRowId = dpr.InsertGeneric<Tax>(tx);
                    if (affectedRowId > 0)
                        Cmrt = new Comretvalues { Comm_ErrorDesc = affectedRowId + "| Tax Inserted Successfully" };
                    else if (affectedRowId == -3)
                        Cmrt = new Comretvalues { Comm_ErrorDesc = "-3 | Duplicate Tax Name" };
                    else
                        Cmrt = new Comretvalues { Comm_ErrorDesc = "-1 | Tax Insert Failed" };
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new S5NTPErrorPublisher(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - Tax_Save", this.GetType().Name);
                Cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + " - Tax_Save" };
            }
            return Cmrt;
        }
    }
}
