using MySql.Data.MySqlClient;
using NTPS5.BsnsOps.Model;
using NTPS5.BsnsOps.Model.Events;
using S5NTP.DBManagement;
using S5NTP.ErrorPublisher;
using S5NTP.MySQLCmdPrms;
using S5NTP.ResourcesBsnsOps;
using System.Data;
using System.Text;

namespace NTPS5.BsnsOps.DelBsnRule
{
    public class DelBsnsRule : MySQLCmdRet
    {

        private ApplicationDefaults _appDflts;
        public DelBsnsRule(ApplicationDefaults applicationDefaults)
        {
            _appDflts = applicationDefaults;
        }
        /// <summary>
        /// RD - 12/05/2024 - Deletes all records from roomsetrm table and foreign key of roomsetrm(table) refrenced tables using int_RoomSetID        /// 
        /// Refer MoS 10 delete features documemt!
        /// </summary>
        /// <param name="int_RoomSetID"></param>
        /// <returns>0 for success, -1 for fail</returns>
        public Comretvalues DeleteRoomSet(int int_RoomSetID)
        {
            Comretvalues cmrt = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);

            try
            {

                dictionputassvar.Add("int_RoomSetID", (int)DataTypeId.Int);

                strbuild.Append("1" + helper_repository.colsep + int_RoomSetID);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.roomsetrm_dlt", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    cmrt = new Comretvalues { Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() };
                }
                else
                {
                    cmrt = new Comretvalues { Comm_ErrorDesc = "-1|Failed" };
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- DeleteRoomSet", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- DeleteRoomSet" };
            }
            return cmrt;
        }

        /// <summary>
        /// RD - 12/05/2024 - Deletes all records from roles table and foreign key of roles(table) refrenced tables using int_RoomSetID
        /// Refer MoS 10 delete features documemt!
        /// </summary>
        /// <param name="int_RoomSetID"></param>
        /// <returns>0 for success, -1 for fail</returns>
        public Comretvalues DeleteRolePrvlg(int int_RoleId)
        {
            Comretvalues cmrt = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);

            try
            {

                dictionputassvar.Add("int_RoleID", (int)DataTypeId.Int);

                strbuild.Append("1" + helper_repository.colsep + int_RoleId);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.UserRole_dlt", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    cmrt = new Comretvalues { Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() };
                }
                else
                {
                    cmrt = new Comretvalues { Comm_ErrorDesc = "-1|Failed" };
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- DeleteRolePrvlg", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- DeleteRolePrvlg" };
            }
            return cmrt;
        }
        /// <summary>
        /// RD - 12/05/2024 - Deletes all records from room table and foreign key of room(table) refrenced tables using int_RoomID
        /// KRTK - 07/28/2025 - Added user ID for event generation
        /// Refer MoS 10 delete features documemt!
        /// </summary>
        /// <param name="int_RoomID"></param>
        /// <returns>0 for success, -1 for fail</returns>
        public Comretvalues DeleteRoom(int int_RoomID, int UserID)
        {
            Comretvalues cmrt = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);

            try
            {

                dictionputassvar.Add("int_RoomId", (int)DataTypeId.Int);
                dictionputassvar.Add("int_UserID", (int)DataTypeId.Int);

                strbuild.Append("1" + helper_repository.colsep + int_RoomID + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + UserID);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.Room_Dlt", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    cmrt = new Comretvalues { Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() };
                }
                else
                {
                    cmrt = new Comretvalues { Comm_ErrorDesc = "-1|Failed" };
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- DeleteRoom", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- DeleteRoom" };
            }
            return cmrt;
        }

        /// <summary>
        /// RD - 12/05/2024 - Deletes all records from user table and foreign key of user(table) refrenced tables using int_UserID
        ///  Refer MoS 10 delete features documemt!
        /// </summary>
        /// <param name="int_UserID"></param>
        /// <returns>0 for success, -1 for fail</returns>
        public Comretvalues DeleteUser(int int_UserID)
        {
            Comretvalues cmrt = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);

            try
            {

                dictionputassvar.Add("int_UserID", (int)DataTypeId.Int);

                strbuild.Append("1" + helper_repository.colsep + int_UserID);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.User_Dlt", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    cmrt = new Comretvalues { Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() };
                }
                else
                {
                    cmrt = new Comretvalues { Comm_ErrorDesc = "-1|Failed" };
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- DeleteUser", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- DeleteUser" };
            }
            return cmrt;
        }

        /// <summary>
        /// RD - 12/05/2024 - Deletes all records from barmodel table and foreign key of barmodel(table) refrenced tables using int_UserID
        /// Refer MoS 10 delete features documemt!
        /// </summary>
        /// <param name="int_BarModelID"></param>
        /// <returns>0 for success, -1 for fail</returns>
        public Comretvalues DeleteBarModel(int int_BarModelID)
        {
            Comretvalues cmrt = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);

            try
            {

                dictionputassvar.Add("int_BarModelID", (int)DataTypeId.Int);

                strbuild.Append("1" + helper_repository.colsep + int_BarModelID);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.Barmodel_Dlt", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    cmrt = new Comretvalues { Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() };
                }
                else
                {
                    cmrt = new Comretvalues { Comm_ErrorDesc = "-1|Failed" };
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- DeleteBarModel", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- DeleteBarModel" };
            }
            return cmrt;
        }

        /// RD - 12/05/2024 - Deletes all records from Product table and foreign key of Product(table) refrenced tables using int_PrdId
        /// Refer MoS 10 delete features documemt!
        /// </summary>
        /// <param name="int_PrdId"></param>
        /// <returns>0 for success, -1 for fail</returns>
        public Comretvalues DeleteProd(int int_PrdId)
        {
            Comretvalues cmrt = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);

            try
            {

                dictionputassvar.Add("int_PrdId", (int)DataTypeId.Int);

                strbuild.Append("1" + helper_repository.colsep + int_PrdId);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.Product_Dlt", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    cmrt = new Comretvalues { Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() };
                }
                else
                {
                    cmrt = new Comretvalues { Comm_ErrorDesc = "-1|Failed" };
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- DeleteProd", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- DeleteProd" };
            }
            return cmrt;
        }
        /// RD - 12/05/2024 - Deletes all records from productcategory table and foreign key of productcategory(table) refrenced tables using int_PrdCatId
        /// Refer MoS 10 delete features documemt!
        /// </summary>
        /// <param name="int_PrdCatId"></param>
        /// <returns>0 for success, -1 for fail</returns>
        public Comretvalues DeleteProdCat(int int_PrdCatId)
        {
            Comretvalues cmrt = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);

            try
            {

                dictionputassvar.Add("int_PrdCatId", (int)DataTypeId.Int);

                strbuild.Append("1" + helper_repository.colsep + int_PrdCatId);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.ProductCategory_Dlt", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    cmrt = new Comretvalues { Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() };
                }
                else
                {
                    cmrt = new Comretvalues { Comm_ErrorDesc = "-1|Failed" };
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- DeleteProdCat", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- DeleteProdCat" };
            }
            return cmrt;

        }

        /// RD - 12/05/2024 - Deletes all records from salescategory table and foreign key of salescategory(table) refrenced tables using int_SalesCatId
        /// Refer MoS 10 delete features documemt!
        /// </summary>
        /// <param name="int_PrdId"></param>
        /// <returns>0 for success, -1 for fail</returns>
        public Comretvalues DeleteSalesCat(int int_SalesCatId)
        {
            Comretvalues cmrt = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);

            try
            {

                dictionputassvar.Add("int_SalesCatId", (int)DataTypeId.Int);

                strbuild.Append("1" + helper_repository.colsep + int_SalesCatId);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.salescategory_dlt", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    cmrt = new Comretvalues { Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() };
                }
                else
                {
                    cmrt = new Comretvalues { Comm_ErrorDesc = "-1|Failed" };
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- DeleteSalesCat", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- DeleteSalesCat" };
            }
            return cmrt;

        }


        /// RD - 12/05/2024 - Deletes all records from salescategory table and foreign key of salescategory(table) refrenced tables using int_SalesCatId
        /// Refer MoS 10 delete features documemt!
        /// </summary>
        /// <param name="int_MenuId"></param>
        /// <returns>0 for success, -1 for fail</returns>
        public Comretvalues Delete_Menu(int int_MenuId)
        {
            Comretvalues cmrt = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);

            try
            {

                dictionputassvar.Add("int_MenuId", (int)DataTypeId.Int);

                strbuild.Append("1" + helper_repository.colsep + int_MenuId);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.Menu_Dlt", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    cmrt = new Comretvalues { Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() };
                }
                else
                {
                    cmrt = new Comretvalues { Comm_ErrorDesc = "-1|Failed" };
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- Delete_Menu", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- Delete_Menu" };
            }
            return cmrt;

        }


        /// RD - 21/05/2024 - Deletes all records from Bar table and foreign key of bar(table) refrenced tables using int_BarID
        /// KRTK - 07/28/2025 - Added user ID for event generation
        /// Refer MoS 10 delete features documemt!
        /// </summary>
        /// <param name="int_BarID"></param>
        /// <returns>0 for success, -1 for fail</returns>
        public Comretvalues Delete_Bar(Bar bar)
        {
            Comretvalues cmrt = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);

            try
            {

                dictionputassvar.Add("int_BarID", (int)DataTypeId.Int);
                dictionputassvar.Add("int_UserID", (int)DataTypeId.Int);

                strbuild.Append("1" + helper_repository.colsep + bar.Barid + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + bar.UserID);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.Bar_Dlt", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    cmrt = new Comretvalues { Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() };
                }
                else
                {
                    cmrt = new Comretvalues { Comm_ErrorDesc = "-1|Failed" };
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- Delete_Bar", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- Delete_Bar" };
            }
            return cmrt;

        }

        /// RD - 21/05/2024 - Deletes all records from auto_rprts table
        /// Refer MoS 10 delete features documemt!
        /// </summary>
        /// <param name="int_autorptID"></param>
        /// <returns>0 for success, -1 for fail</returns>
        public Comretvalues Delete_AutomatedRpt(int int_autorptID)
        {
            Comretvalues cmrt = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);

            try
            {

                dictionputassvar.Add("int_auto_rprtsID", (int)DataTypeId.Int);

                strbuild.Append("1" + helper_repository.colsep + int_autorptID);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.auto_rprts_Dlt", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    cmrt = new Comretvalues { Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() };
                }
                else
                {
                    cmrt = new Comretvalues { Comm_ErrorDesc = "-1|Failed" };
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- Delete_AutomatedRpt", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- Delete_AutomatedRpt" };
            }
            return cmrt;

        }

    }
    }
