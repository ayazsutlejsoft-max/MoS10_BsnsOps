using MySql.Data.MySqlClient;
using Newtonsoft.Json;
using NTPS5.BsnsOps.Model;
using NTPS5.BsnsOps.Model.Events;
using NTPS5.BsnsOps.Model.HHUEvents;
using S5NTP.BarCommandBsnsOps;
using S5NTP.DBManagement;
using S5NTP.ErrorPublisher;
using S5NTP.MySQLCmdPrms;
using S5NTP.ResourcesBsnsOps;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace HHUBsnsOps
{
    public class HHUOps : MySQLCmdRet
    {
        private ApplicationDefaults _appDflts;
        public HHUOps(ApplicationDefaults applicationDefaults)
        {
            _appDflts = applicationDefaults;
        }
        /// <summary>
        /// ANl - 22/08/2022 - Get Data to Sync with the HHU
        /// </summary>
        /// <returns>
        /// List[<SyncWrapperObj>] - return list By calling Method GetRetriveSyncData()
        /// </returns>
        //public SyncWrapper GetAllSyncDtls()
        //{
        //    SyncWrapper SyncWrapperObj = new();
        //    MySqlCommand cmddb = new();
        //    Dictionary<string, int> dictionputassvar = new();
        //    StringBuilder strbuild = new();
        //    DataSet dst1 = new();
        //    S5NTPDBMngt db1 = new(_appDflts);
        //    try
        //    {
        //        dst1 = db1.DBTransact("S5NTP.GetSyncDtls_new", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
        //        if (dst1.Tables[0].Rows.Count > 0)
        //        {
        //            if (dst1.Tables[0].Rows[0][0].ToString() == "0")
        //            {
        //                SyncWrapperObj = GetRetriveSyncData(dst1);
        //            }
        //            else
        //            {
        //                SyncWrapperObj.ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + " | " + dst1.Tables[0].Rows[0][1].ToString();
        //            }
        //        }
        //        else
        //        {
        //            SyncWrapperObj.ErrorDesc = "-1 | No data found";

        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        S5NTPErrorPublisher ErrorPublish = new(_appDflts);
        //        DataSet dstDB = new();
        //        dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - GetAllSyncDtls", this.GetType().Name);
        //        SyncWrapperObj.ErrorDesc = helper_repository.strinternalerror + " - GetAllSyncDtls";
        //    }
        //    return SyncWrapperObj;
        //}

        /// <summary>
        /// ANl - 22/08/2022 - Get data from user and Wrap with room and roomset
        /// </summary>
        /// <returns>
        /// List[<SyncWrapperObj>] - return a data from user,room, roomset.
        /// </returns>
        private SyncWrapper GetRetriveSyncData(DataSet dst)
        {
            SyncWrapper SyncWrapperObj = new();
            SyncWrapperObj.LstSyncUser = new();
            SyncUser SyncUsr = new();

            if (dst.Tables[0].Rows.Count > 0)
            {
                if (dst.Tables[0].Rows[0][0].ToString() == "0")
                {
                    SyncWrapperObj.LstSyncRm = new();
                    SyncWrapperObj.LstSyncRm = GetSyncRm(dst);
                }
                else
                {
                    SyncWrapperObj.LstSyncRm = new List<Room> { new Room { ErrorDesc = dst.Tables[0].Rows[0][0].ToString() + "|" + dst.Tables[0].Rows[0][1].ToString() } };
                }
            }

            if (dst.Tables[1].Rows.Count > 0)
            {
                for (int i = 0; i < dst.Tables[1].Rows.Count; i++)
                {
                    SyncUsr = new();

                    if (dst.Tables[1].Rows[i]["UserID"] != DBNull.Value)
                        SyncUsr.UserID = Convert.ToInt32(dst.Tables[1].Rows[i]["UserID"]);
                    if (dst.Tables[1].Rows[i]["User_FirstName"] != DBNull.Value)
                        SyncUsr.User_FirstName = (string?)dst.Tables[1].Rows[i]["User_FirstName"];
                    if (dst.Tables[1].Rows[i]["User_HHUPswrd"] != DBNull.Value)
                        SyncUsr.User_HHUPswrd = (string?)dst.Tables[1].Rows[i]["User_HHUPswrd"];
                    if (dst.Tables[1].Rows[i]["User_LoginId"] != DBNull.Value)
                        SyncUsr.User_LoginId = (string?)dst.Tables[1].Rows[i]["User_LoginId"];
                    SyncWrapperObj.LstSyncUser.Add(SyncUsr);
                }
            }



            if (dst.Tables[0].Rows.Count > 0)
            {
                if (dst.Tables[0].Rows[0][0].ToString() == "0")
                {
                    SyncWrapperObj.LstSyncRmSt = new();
                    SyncWrapperObj.LstSyncRmSt = GetSyncRoomSet(dst.Tables[0]);

                }
                else
                {
                    SyncWrapperObj.LstSyncRmSt = new List<RoomSet> { new RoomSet { ErrorDesc = dst.Tables[0].Rows[0][0].ToString() + "|" + dst.Tables[0].Rows[0][1].ToString() } };
                }
            }






            if (dst.Tables[4].Rows.Count > 0)
            {
                if (dst.Tables[4].Rows[0][0].ToString() == "0")
                {
                    SyncWrapperObj.LstSyncMenu = new();
                    SyncWrapperObj.LstSyncMenu = GetSyncMenu(dst.Tables[4]);
                }
                else
                {
                    SyncWrapperObj.LstSyncMenu = new List<Menu> { new Menu { ErrorDesc = dst.Tables[4].Rows[0][0].ToString() + "|" + dst.Tables[4].Rows[0][1].ToString() } };
                }
            }


            //if (dst.Tables[5].Rows.Count > 0)
            //{
            //    if (dst.Tables[5].Rows[0][0].ToString() == "0")
            //    {
            //        SyncWrapperObj.LstSyncBarModel = new();
            //        SyncWrapperObj.LstSyncBarModel = GetSyncBarModel(dst);
            //    }
            //    else
            //    {
            //        SyncWrapperObj.LstSyncBarModel = new List<BarModel> { new BarModel { ErrorDesc = dst.Tables[5].Rows[0][0].ToString() + "|" + dst.Tables[5].Rows[0][1].ToString() } };
            //    }
            //}




            if (dst.Tables[6].Rows.Count > 0)
            {
                if (dst.Tables[6].Rows[0][0].ToString() == "0")
                {
                    SyncWrapperObj.LstSyncProduct = new();
                    SyncWrapperObj.LstSyncProduct = GetSyncProduct(dst.Tables[6]);
                }
                else
                {
                    SyncWrapperObj.LstSyncProduct = new List<Product> { new Product { ErrorDesc = dst.Tables[6].Rows[0][0].ToString() + "|" + dst.Tables[6].Rows[0][1].ToString() } };
                }
            }

            //if (dst.Tables[8].Rows.Count > 0)
            //{
            //    if (dst.Tables[8].Rows[0][0].ToString() == "0")
            //    {
            //        SyncWrapperObj.LstSyncRmMenuInfo = new();
            //        SyncWrapperObj.LstSyncRmMenuInfo = GetSyncRmMenuInfo(dst);
            //    }
            //    else
            //    {
            //        SyncWrapperObj.LstSyncRmMenuInfo = new List<RmMenuInfo> { new RmMenuInfo { ErrorDesc = dst.Tables[8].Rows[0][0].ToString() + "|" + dst.Tables[8].Rows[0][1].ToString() } };
            //    }
            //}

            //if (dst.Tables[9].Rows.Count > 0)
            //{
            //    if (dst.Tables[9].Rows[0][0].ToString() == "0")
            //    {
            //        SyncWrapperObj.LstSyncRoomBarInfo = new();
            //        SyncWrapperObj.LstSyncRoomBarInfo = GetSyncRoomBarInfo(dst);
            //    }
            //    else
            //    {
            //        SyncWrapperObj.LstSyncRoomBarInfo = new List<SyncRoomBarInfo> { new SyncRoomBarInfo { ErrorDesc = dst.Tables[9].Rows[0][0].ToString() + "|" + dst.Tables[9].Rows[0][1].ToString() } };
            //    }
            //}


            //if (dst.Tables[10].Rows.Count > 0)
            //{
            //    if (dst.Tables[10].Rows[0][0].ToString() == "0")
            //    {
            //        SyncWrapperObj.LstSyncBarMenu = new();
            //        SyncWrapperObj.LstSyncBarMenu = GetSyncBarMenu(dst);
            //    }
            //    else
            //    {
            //        SyncWrapperObj.LstSyncBarMenu = new List<BarMenu> { new BarMenu { ErrorDesc = dst.Tables[10].Rows[0][0].ToString() + "|" + dst.Tables[10].Rows[0][1].ToString() } };
            //    }
            //}


            if (dst.Tables[11].Rows.Count > 0)
            {
                if (dst.Tables[11].Rows[0][0].ToString() == "0")
                {
                    SyncWrapperObj.LstSyncBarMenuDtls = new();
                    SyncWrapperObj.LstSyncBarMenuDtls = GetSyncBarMenuDtls(dst.Tables[11]);
                }
                else
                {
                    SyncWrapperObj.LstSyncBarMenuDtls = new List<SyncBarMenuDtls> { new SyncBarMenuDtls { ErrorDesc = dst.Tables[11].Rows[0][0].ToString() + "|" + dst.Tables[11].Rows[0][1].ToString() } };
                }
            }

            //if (dst.Tables[7].Rows.Count > 0)
            //{
            //    if (dst.Tables[7].Rows[0][0].ToString() == "0")
            //    {
            //        SyncWrapperObj.LstSyncRoomPmsInfo = new();
            //        SyncWrapperObj.LstSyncRoomPmsInfo = GetSyncRoomPmsInfo(dst);
            //    }
            //    else
            //    {
            //        SyncWrapperObj.LstSyncRoomPmsInfo = new List<RoomPmsInfo> { new RoomPmsInfo { ErrorDesc = dst.Tables[7].Rows[0][0].ToString() + "|" + dst.Tables[7].Rows[0][1].ToString() } };
            //    }
            //}


            if (dst.Tables[3].Rows.Count > 0)
            {
                if (dst.Tables[3].Rows[0][0].ToString() == "0")
                {
                    SyncWrapperObj.LstSyncRmStRm = new();
                    SyncWrapperObj.LstSyncRmStRm = GetSyncRoomSetRm(dst.Tables[3]);
                }
                else
                {
                    SyncWrapperObj.LstSyncRmStRm = new List<RoomSetRm> { new RoomSetRm { ErrorDesc = dst.Tables[3].Rows[0][0].ToString() + "|" + dst.Tables[3].Rows[0][1].ToString() } };
                }
            }

            if (dst.Tables[12].Rows.Count > 0)
            {
                if (dst.Tables[12].Rows[0][0].ToString() == "0")
                {
                    SyncWrapperObj.LstSyncRefill = new();
                    SyncWrapperObj.LstSyncRefill = GetSyncRefill(dst.Tables[12]);
                }
                else
                {
                    SyncWrapperObj.LstSyncRefill = new List<Refill> { new Refill { ErrorDesc = dst.Tables[12].Rows[0][0].ToString() + "|" + dst.Tables[12].Rows[0][1].ToString() } };
                }
            }
            if (dst.Tables[13].Rows.Count > 0)
            {
                if (dst.Tables[13].Rows[0][0].ToString() == "0")
                {
                    SyncWrapperObj.LstSyncRefillroom = new();
                    SyncWrapperObj.LstSyncRefillroom = GetSyncRefillroom(dst.Tables[13]);
                }
                else
                {
                    SyncWrapperObj.LstSyncRefillroom = new List<Refillroom> { new Refillroom { ErrorDesc = dst.Tables[13].Rows[0][0].ToString() + "|" + dst.Tables[13].Rows[0][1].ToString() } };
                }
            }



            SyncWrapperObj.ErrorDesc = "0|Success";
            return SyncWrapperObj;
        }

        /// <summary>
        /// ANL - 22/08/2022 - Retrieve data from Room
        /// </summary>
        /// <param name="dataTable"></param>
        /// <returns>
        /// List[SyncRoom] - 
        /// </returns>

        private List<Room> GetSyncRm(DataSet dst1)
        {
            List<Room> LstSyncRm = new();
            for (int i = 0; i < dst1.Tables[0].Rows.Count; i++)
            {
                Room SyncRm = new();
                if (dst1.Tables[0].Rows[i]["RoomID"] != DBNull.Value)
                    SyncRm.RoomId = (Convert.ToInt32(dst1.Tables[0].Rows[i]["RoomID"]));
                if (dst1.Tables[0].Rows[i]["Room_Number"] != DBNull.Value)
                    SyncRm.RoomNumber = (string?)dst1.Tables[0].Rows[i]["Room_Number"];
                if (dst1.Tables[0].Rows[i]["Room_NoOfBar"] != DBNull.Value)
                    SyncRm.RmNoofBar = Convert.ToInt32(dst1.Tables[0].Rows[i]["Room_NoOfBar"]);
                LstSyncRm.Add(SyncRm);

            }
            return LstSyncRm;
        }

        /// <summary>
        /// ANL - 22/08/2022 - Retrieve Data from Roomset
        /// </summary>
        /// <param name="dataTable"></param>
        /// <returns>
        /// List[<SyncRoomSet>] - return list from the table roomset
        /// </returns>

        private List<RoomSet> GetSyncRoomSet(DataTable dst1)
        {
            List<RoomSet> LstSyncRmSt = new();
            for (int i = 0; i < dst1.Rows.Count; i++)
            {
                RoomSet SyncRmSt = new();
                if (dst1.Rows[i]["RoomSetID"] != DBNull.Value)
                    SyncRmSt.RoomSetID = Convert.ToInt32(dst1.Rows[i]["RoomSetID"]);
                if (dst1.Rows[i]["RoomSet_Name"] != DBNull.Value)
                    SyncRmSt.RoomSet_Name = (string?)dst1.Rows[i]["RoomSet_Name"];
                LstSyncRmSt.Add(SyncRmSt);

            }
            return LstSyncRmSt;
        }


        /// <summary>
        /// ANl - 14/09/2022 - Get data from menu
        /// </summary>
        /// <returns>
        /// List[<SyncWrapperObj>] - return data from menu table
        /// </returns>

        private List<Menu> GetSyncMenu(DataTable dst1)
        {
            List<Menu> LstSyncMenu = new();
            for (int i = 0; i < dst1.Rows.Count; i++)
            {
                Menu SyncMenu = new();
                if (dst1.Rows[i]["MenuID"] != DBNull.Value)
                    SyncMenu.MenuID = Convert.ToInt32(dst1.Rows[i]["MenuID"]);
                if (dst1.Rows[i]["Menu_Name"] != DBNull.Value)
                    SyncMenu.Menu_Name = (string?)dst1.Rows[i]["Menu_Name"];
                LstSyncMenu.Add(SyncMenu);

            }
            return LstSyncMenu;
        }

        /// <summary>
        /// ANl - 14/09/2022 - Get data barmodel
        /// </summary>
        /// <returns>
        /// List[<SyncWrapperObj>] - return data from barmodel
        /// </returns>
        private List<BarModel> GetSyncBarModel(DataTable dst1)
        {
            List<BarModel> LstSyncBarModel = new();
            for (int i = 0; i < dst1.Rows.Count; i++)
            {
                BarModel SyncBrMdl = new();
                if (dst1.Rows[i]["BarModelID"] != DBNull.Value)
                    SyncBrMdl.BarModelID = Convert.ToInt32(dst1.Rows[i]["BarModelID"]);
                if (dst1.Rows[i]["BarModel_Name"] != DBNull.Value)
                    SyncBrMdl.BarModel_Name = (string?)dst1.Rows[i]["BarModel_Name"];
                LstSyncBarModel.Add(SyncBrMdl);

            }
            return LstSyncBarModel;
        }

        /// <summary>
        /// ANl - 14/09/2022 - Get data from product
        /// Madhu - 13/04/2026 - Mapping the property 'Prd_ExprtnPrd' from dataset
        /// </summary>
        /// <returns>
        /// List[<SyncWrapperObj>] - return Data from product table
        /// </returns>

        private List<Product> GetSyncProduct(DataTable dst1)
        {
            List<Product> LstSyncProduct = new();
            for (int i = 0; i < dst1.Rows.Count; i++)
            {
                Product SyncPrd = new();
                if (dst1.Rows[i]["PrdID"] != DBNull.Value)
                    SyncPrd.PrdId = Convert.ToInt32(dst1.Rows[i]["PrdID"]);
                if (dst1.Rows[i]["Prd_Name"] != DBNull.Value)
                    SyncPrd.Prd_Name = (string?)dst1.Rows[i]["Prd_Name"];
                if (dst1.Rows[i]["Prd_ExpryDt"] != DBNull.Value)
                    SyncPrd.Prd_ExpryDt = Convert.ToDateTime(dst1.Rows[i]["Prd_ExpryDt"]);
                if (dst1.Rows[i]["Prd_ExprtnPrd"] != DBNull.Value)
                    SyncPrd.Prd_ExprtnPrd = (string?)dst1.Rows[i]["Prd_ExprtnPrd"];
            LstSyncProduct.Add(SyncPrd);

            }
            return LstSyncProduct;
        }

        /// <summary>
        /// AP - 05/09/2023 - Get data from Bar Location
        /// </summary>
        /// <param name="dst"></param>
        /// <returns>
        ///  List[<SyncWrapperObj>] - return Data from Bar Location table
        /// </returns>

        private List<BarLocation> GetSyncBarLocation(DataSet dst1)
        {
            List<BarLocation> LstSyncBarLocation = new();
            for (int i = 0; i < dst1.Tables[8].Rows.Count; i++)
            {
                BarLocation brlc = new();
                if (dst1.Tables[8].Rows[i]["BarLocId"] != DBNull.Value)
                    brlc.BarLocId = Convert.ToInt32(dst1.Tables[8].Rows[i]["BarLocId"]);
                if (dst1.Tables[8].Rows[i]["BarLoc_BarModelId"] != DBNull.Value)
                    brlc.BarModelID = Convert.ToInt32(dst1.Tables[8].Rows[i]["BarLoc_BarModelId"]);
                if (dst1.Tables[8].Rows[i]["BarLoc_BarLogPlgnId"] != DBNull.Value)
                    brlc.BarLogPlgnId = Convert.ToInt32(dst1.Tables[8].Rows[i]["BarLoc_BarLogPlgnId"]);
                if (dst1.Tables[8].Rows[i]["BarLoc_BarLogPlgnId"] != DBNull.Value)
                    brlc.BarLogPlgnId = Convert.ToInt32(dst1.Tables[8].Rows[i]["BarLoc_BarLogPlgnId"]);
                if (dst1.Tables[8].Rows[i]["BarLoc_PositionX"] != DBNull.Value)
                    brlc.BarLoc_PositionX = Convert.ToInt32(dst1.Tables[8].Rows[i]["BarLoc_PositionX"]);
                if (dst1.Tables[8].Rows[i]["BarLoc_PositionY"] != DBNull.Value)
                    brlc.BarLoc_PositionY = Convert.ToInt32(dst1.Tables[8].Rows[i]["BarLoc_PositionY"]);
                if (dst1.Tables[8].Rows[i]["BarLoc_ShelfName"] != DBNull.Value)
                    brlc.BarLoc_ShelfName = (string?)dst1.Tables[8].Rows[i]["BarLoc_ShelfName"];
                LstSyncBarLocation.Add(brlc);

            }
            return LstSyncBarLocation;
        }

        //CHAI - 04/15/2026 - Changed RmBrInvId from INT to BIGINT
        private List<SyncProductInfoInBar> GetSyncPrdInfoInBr(DataSet dst1)
        {
            List<SyncProductInfoInBar> LstSyncPrdInfoBrObj = new();
            for (int i = 0; i < dst1.Tables[9].Rows.Count; i++)
            {
                SyncProductInfoInBar SyncPrdBr = new();
                if (dst1.Tables[9].Rows[i]["RmBrInvId"] != DBNull.Value)
                    SyncPrdBr.RmBrInvId = Convert.ToInt64(dst1.Tables[9].Rows[i]["RmBrInvId"]);
                if (dst1.Tables[9].Rows[i]["Room_Number"] != DBNull.Value)
                    SyncPrdBr.Room_Number = Convert.ToString(dst1.Tables[9].Rows[i]["Room_Number"]);
                if (dst1.Tables[9].Rows[i]["Bar_barId"] != DBNull.Value)
                    SyncPrdBr.Bar_barId = Convert.ToString(dst1.Tables[9].Rows[i]["Bar_barId"]);
                //if (dst1.Tables[8].Rows[i]["RmBrInvLocId"] != DBNull.Value)
                //SyncPrdBr.RmBrInvLocId = Convert.ToInt32(dst1.Tables[8].Rows[i]["RmBrInvLocId"]);
                if (dst1.Tables[9].Rows[i]["Prd_Name"] != DBNull.Value)
                    SyncPrdBr.Prd_Name = Convert.ToString(dst1.Tables[9].Rows[i]["Prd_Name"]);
                if (dst1.Tables[9].Rows[i]["Qty"] != DBNull.Value)
                    SyncPrdBr.RmBrInv_QtyInBar = Convert.ToInt32(dst1.Tables[9].Rows[i]["Qty"]);
                //if (dst1.Tables[8].Rows[i]["RmBrInv_BarMenuId"] != DBNull.Value)
                //SyncPrdBr.RmBrInv_BarMenuId = Convert.ToInt32(dst1.Tables[8].Rows[i]["RmBrInv_BarMenuId"]);

                LstSyncPrdInfoBrObj.Add(SyncPrdBr);

            }
            return LstSyncPrdInfoBrObj;

        }

        //CHAI - 04/15/2026 - Changed RmBrInvLocId from INT to BIGINT
        private List<SyncRoomBarInventory> GetSyncRoomBarInventory(DataSet dst1)
        {
            List<SyncRoomBarInventory> LstSyncRmBrInv = new();
            for (int i = 0; i < dst1.Tables[10].Rows.Count; i++)
            {
                SyncRoomBarInventory SyncRmBrInv = new();
                if (dst1.Tables[10].Rows[i]["RmBrInvLocId"] != DBNull.Value)
                    SyncRmBrInv.RmBrInvLocId = Convert.ToInt64(dst1.Tables[10].Rows[i]["RmBrInvLocId"]);
                if (dst1.Tables[10].Rows[i]["RmBrInv_RoomID"] != DBNull.Value)
                    SyncRmBrInv.RmBrInv_RoomID = Convert.ToInt32(dst1.Tables[10].Rows[i]["RmBrInv_RoomID"]);
                if (dst1.Tables[10].Rows[i]["RmBrInv_BarId"] != DBNull.Value)
                    SyncRmBrInv.RmBrInv_BarId = Convert.ToInt32(dst1.Tables[10].Rows[i]["RmBrInv_BarId"]);
                if (dst1.Tables[10].Rows[i]["Bar_barId"] != DBNull.Value)
                    SyncRmBrInv.Bar_barId = Convert.ToString(dst1.Tables[10].Rows[i]["Bar_barId"]);
                if (dst1.Tables[10].Rows[i]["RmBrInv_ProductId"] != DBNull.Value)
                    SyncRmBrInv.RmBrInv_ProductId = Convert.ToInt32(dst1.Tables[10].Rows[i]["RmBrInv_ProductId"]);
                if (dst1.Tables[10].Rows[i]["RmBrInvLoc_ExptnDt"] != DBNull.Value)
                    SyncRmBrInv.RmBrInvLoc_ExptnDt = Convert.ToDateTime(dst1.Tables[10].Rows[i]["RmBrInvLoc_ExptnDt"]);
                if (dst1.Tables[10].Rows[i]["Prd_ExprtnPrd"] != DBNull.Value)
                    SyncRmBrInv.Prd_ExprtnPrd = Convert.ToString(dst1.Tables[10].Rows[i]["Prd_ExprtnPrd"]);
                if (dst1.Tables[10].Rows[i]["RmBrInvLoc_BrMnuLocId"] != DBNull.Value)
                    SyncRmBrInv.RmBrInvLoc_BrMnuLocId = Convert.ToInt32(dst1.Tables[10].Rows[i]["RmBrInvLoc_BrMnuLocId"]);
                if (dst1.Tables[10].Rows[i]["BrMLoc_BarLocId"] != DBNull.Value)
                    SyncRmBrInv.RmBrInvLoc_BarLocId = Convert.ToInt32(dst1.Tables[10].Rows[i]["BrMLoc_BarLocId"]);


                LstSyncRmBrInv.Add(SyncRmBrInv);

            }
            return LstSyncRmBrInv;
        }

        /// <summary>
        /// ANl - 14/09/2022 - Get data from roommenuinfo
        /// </summary>
        /// <returns>
        /// List[<SyncWrapperObj>] - return  data from roommenuinfo table
        /// </returns>
        private List<RmMenuInfo> GetSyncRmMenuInfo(DataSet dst1)
        {
            List<RmMenuInfo> LstSyncRmMenuInfo = new();
            for (int i = 0; i < dst1.Tables[8].Rows.Count; i++)
            {
                RmMenuInfo SyncRmMnuInf = new();
                if (dst1.Tables[8].Rows[i]["RmMenuID"] != DBNull.Value)
                    SyncRmMnuInf.RmMenuId = Convert.ToInt32(dst1.Tables[8].Rows[i]["RmMenuID"]);
                if (dst1.Tables[8].Rows[i]["RmMenu_MenuId"] != DBNull.Value)
                    SyncRmMnuInf.RmMenu_MenuId = Convert.ToInt32(dst1.Tables[8].Rows[i]["RmMenu_MenuId"]);
                if (dst1.Tables[8].Rows[i]["RmMenu_RoomID"] != DBNull.Value)
                    SyncRmMnuInf.RoomId = Convert.ToInt32(dst1.Tables[8].Rows[i]["RmMenu_RoomID"]);

                LstSyncRmMenuInfo.Add(SyncRmMnuInf);

            }
            return LstSyncRmMenuInfo;
        }

        /// <summary>
        /// ANl - 14/09/2022 - Get data from roombarinfo
        /// ADH - 28/03/2023 - Added SyncRmBarInf.RmBarLockSts  and  SyncRmBarInf.RmBarLockSts_Str field
        /// </summary>
        /// <returns>
        /// List[<SyncWrapperObj>] - return  data roombarinfo table
        /// </returns>
        private List<SyncRoomBarInfo> GetSyncRoomBarInfo(DataSet dst1)
        {
            string? EnumName = "";
            List<SyncRoomBarInfo> LstSyncRmMenuInfo = new();
            for (int i = 0; i < dst1.Tables[9].Rows.Count; i++)
            {
                SyncRoomBarInfo SyncRmBarInf = new();
                if (dst1.Tables[9].Rows[i]["RmBarID"] != DBNull.Value)
                    SyncRmBarInf.RmBarID = Convert.ToInt32(dst1.Tables[9].Rows[i]["RmBarID"]);
                if (dst1.Tables[9].Rows[i]["RmBar_RoomID"] != DBNull.Value)
                    SyncRmBarInf.RmBar_RoomID = Convert.ToInt32(dst1.Tables[9].Rows[i]["RmBar_RoomID"]);
                if (dst1.Tables[9].Rows[i]["RmBar_BarModelID"] != DBNull.Value)
                    SyncRmBarInf.RmBar_BarModelID = Convert.ToInt32(dst1.Tables[9].Rows[i]["RmBar_BarModelID"]);
                if (dst1.Tables[9].Rows[i]["RmBar_BarID"] != DBNull.Value)
                    SyncRmBarInf.RmBar_BarID = (string)(dst1.Tables[9].Rows[i]["RmBar_BarID"]);
                if (dst1.Tables[9].Rows[i]["BarPhyBle_BleAddr"] != DBNull.Value)
                    SyncRmBarInf.BarPhyBle_BleAddr = (string)(dst1.Tables[9].Rows[i]["BarPhyBle_BleAddr"]);
                SyncRmBarInf.Bar_Status = helper_repository.CheckForDBNull(dst1.Tables[9].Rows[i]["RRfDt_Status"]) ? ((Convert.ToInt32(dst1.Tables[9].Rows[i]["RRfDt_Status"]) > 0) ? (RoomRefillDataStatus)Convert.ToInt32(dst1.Tables[9].Rows[i]["RRfDt_Status"]) : null) : null;
                
                //SMR - 01/02/2026 - If no reason picked from SP level, then send default NO_REASON               
                SyncRmBarInf.Bar_RefillReason = helper_repository.CheckForDBNull(dst1.Tables[9].Rows[i]["RRfDt_Reason"]) ? ((Convert.ToInt32(dst1.Tables[9].Rows[i]["RRfDt_Reason"]) > 0) ? (Reason)Convert.ToInt32(dst1.Tables[9].Rows[i]["RRfDt_Reason"]) : Reason.NO_REASON) : Reason.NO_REASON;
                SyncRmBarInf.Bar_Status_Str = helper_repository.CheckForDBNull(dst1.Tables[9].Rows[i]["RRfDt_Status"]) ? ((Convert.ToInt32(dst1.Tables[9].Rows[i]["RRfDt_Status"]) > 0) ? Convert.ToString((RoomRefillDataStatus)Convert.ToInt32(dst1.Tables[9].Rows[i]["RRfDt_Status"])) : null) : null;

                //SMR - 01/02/2026 - If no reason picked from SP level, then send default NO_REASON
                SyncRmBarInf.Bar_RefillReason_Str = helper_repository.CheckForDBNull(dst1.Tables[9].Rows[i]["RRfDt_Reason"]) ? ((Convert.ToInt32(dst1.Tables[9].Rows[i]["RRfDt_Reason"]) > 0) ? Convert.ToString((Reason)Convert.ToInt32(dst1.Tables[9].Rows[i]["RRfDt_Reason"])) : "No Reason") : "No Reason";
                SyncRmBarInf.RmBarLockSts = helper_repository.CheckForDBNull(dst1.Tables[9].Rows[i]["Bar_myLockStatus"]) ? Convert.ToByte(dst1.Tables[9].Rows[i]["Bar_myLockStatus"]) : 0;
                SyncRmBarInf.RmBarLockSts_Str = helper_repository.CheckForDBNull(dst1.Tables[9].Rows[i]["Bar_myLockStatus"]) ? ((Convert.ToInt32(dst1.Tables[9].Rows[i]["Bar_myLockStatus"]) > 0)
                                  ?
                                   Enum.GetName(typeof(BarLockSts), (Convert.ToInt32(dst1.Tables[9].Rows[i]["Bar_myLockStatus"])))
                                 :
                                   "")
                                 :
                                   "";


                LstSyncRmMenuInfo.Add(SyncRmBarInf);

            }
            return LstSyncRmMenuInfo;
        }

        /// <summary>
        /// ANl - 14/09/2022 - Get data from barmenu 
        /// </summary>
        /// <returns>
        /// List[<LstSyncBarMenu>] - return  data from barmenu table
        /// </returns>
        private List<BarMenu> GetSyncBarMenu(DataTable dst1)
        {
            List<BarMenu> LstSyncBarMenu = new();
            for (int i = 0; i < dst1.Rows.Count; i++)
            {
                BarMenu SyncBarMenu = new();
                if (dst1.Rows[i]["BarMenuID"] != DBNull.Value)
                    SyncBarMenu.BarMenuId = Convert.ToInt32(dst1.Rows[i]["BarMenuID"]);
                if (dst1.Rows[i]["BarMenu_BarModelID"] != DBNull.Value)
                    SyncBarMenu.BarModelID = Convert.ToInt32(dst1.Rows[i]["BarMenu_BarModelID"]);
                if (dst1.Rows[i]["BarMenu_MenuID"] != DBNull.Value)
                    SyncBarMenu.MenuID = Convert.ToInt32(dst1.Rows[i]["BarMenu_MenuID"]);
                if (dst1.Rows[i]["BarMenu_Name"] != DBNull.Value)
                    SyncBarMenu.Menu_Name = (string)(dst1.Rows[i]["BarMenu_Name"]);
                if (dst1.Rows[i]["Barmenu_MdlMnudef"] != DBNull.Value)
                    SyncBarMenu.BrMdlMnudef = (JsonConvert.DeserializeObject<BarModelMnuDef>(dst1.Rows[i]["Barmenu_MdlMnudef"].ToString()));

                LstSyncBarMenu.Add(SyncBarMenu);

            }
            return LstSyncBarMenu;
        }


        /// <summary>
        /// GP - 04/27/2023 - New GetSyncBarMenu -Get data from barmenu 
        /// </summary>
        /// <param name="dst1"></param>
        /// <returns>
        /// [List<BarMenu>] - Get A LstSyncBarMenu Bar Menu info for Sync from dataset
        /// </returns>
        private List<BarMenu> GetSyncBarMenu_new(DataTable dst1)
        {
            List<BarMenu> LstSyncBarMenu = new();
            for (int i = 0; i < dst1.Rows.Count; i++)
            {
                BarMenu SyncBarMenu = new();
                if (dst1.Rows[i]["BarMenuID"] != DBNull.Value)
                    SyncBarMenu.BarMenuId = Convert.ToInt32(dst1.Rows[i]["BarMenuID"]);
                if (dst1.Rows[i]["BarMenu_BarModelID"] != DBNull.Value)
                    SyncBarMenu.BarModelID = Convert.ToInt32(dst1.Rows[i]["BarMenu_BarModelID"]);
                if (dst1.Rows[i]["BarMenu_MenuID"] != DBNull.Value)
                    SyncBarMenu.MenuID = Convert.ToInt32(dst1.Rows[i]["BarMenu_MenuID"]);
                if (dst1.Rows[i]["BarMenu_Name"] != DBNull.Value)
                    SyncBarMenu.Menu_Name = (string)(dst1.Rows[i]["BarMenu_Name"]);
                if (dst1.Rows[i]["Barmenu_MdlMnudef"] != DBNull.Value)
                    SyncBarMenu.BrMdlMnudef = (JsonConvert.DeserializeObject<BarModelMnuDef>(dst1.Rows[i]["Barmenu_MdlMnudef"].ToString()));
                if (dst1.Rows[i]["Bar_model"] != DBNull.Value)
                    SyncBarMenu.BarModel_Name = (string)(dst1.Rows[i]["Bar_model"]);

                LstSyncBarMenu.Add(SyncBarMenu);

            }
            return LstSyncBarMenu;
        }
        /// <summary>
        /// ANl - 14/09/2022 - Get data from barmenudtls
        /// </summary>
        /// <returns>
        /// List[<LstSyncBarMenu>] - return  data from barmenudtls table
        /// </returns>
        private List<SyncBarMenuDtls> GetSyncBarMenuDtls(DataTable dst1)
        {
            List<SyncBarMenuDtls> LstSyncBarMenuDtls = new();
            for (int i = 0; i < dst1.Rows.Count; i++)
            {
                SyncBarMenuDtls SyncBarMenuDtls = new();
                if (dst1.Rows[i]["BrMnuDtlsId"] != DBNull.Value)
                    SyncBarMenuDtls.BrMnuDtlsId = Convert.ToInt32(dst1.Rows[i]["BrMnuDtlsId"]);
                if (dst1.Rows[i]["BrMnuDtls_BarMenuId"] != DBNull.Value)
                    SyncBarMenuDtls.BrMnuDtls_BarMenuId = Convert.ToInt32(dst1.Rows[i]["BrMnuDtls_BarMenuId"]);
                if (dst1.Rows[i]["BrMnuDtls_prdId"] != DBNull.Value)
                    SyncBarMenuDtls.BrMnuDtls_prdId = Convert.ToInt32(dst1.Rows[i]["BrMnuDtls_prdId"]);
                if (dst1.Rows[i]["BarMenuId"] != DBNull.Value)
                    SyncBarMenuDtls.BarMenuId = Convert.ToInt32(dst1.Rows[i]["BarMenuId"]);
                if (dst1.Rows[i]["BarMenu_MenuID"] != DBNull.Value)
                    SyncBarMenuDtls.BarMenu_MenuID = Convert.ToInt32(dst1.Rows[i]["BarMenu_MenuID"]);
                if (dst1.Rows[i]["BrMnuDtls_prdPrc"] != DBNull.Value)
                    SyncBarMenuDtls.BrMnuDtls_prdPrc = Convert.ToDecimal(dst1.Rows[i]["BrMnuDtls_prdPrc"]);
                if (dst1.Rows[i]["BarMenu_Name"] != DBNull.Value)
                    SyncBarMenuDtls.BarMenu_Name = (string)(dst1.Rows[i]["BarMenu_Name"]);

                LstSyncBarMenuDtls.Add(SyncBarMenuDtls);

            }
            return LstSyncBarMenuDtls;
        }

        /// <summary>
        /// ANl - 14/09/2022 - Get data from RoomPmsInfo
        /// </summary>
        /// <returns>
        /// List[<LstSyncRoomPmsInfo>] - return  data from roompmsinfo table
        /// </returns>
        private List<RoomPmsInfo> GetSyncRoomPmsInfo(DataSet dst1)
        {
            List<RoomPmsInfo> LstSyncRoomPmsInfo = new();
            for (int i = 0; i < dst1.Tables[7].Rows.Count; i++)
            {
                RoomPmsInfo SyncRmPmsInfo = new();
                if (dst1.Tables[7].Rows[i]["RmPms_RoomID"] != DBNull.Value)
                    SyncRmPmsInfo.RmPmsId = Convert.ToInt32(dst1.Tables[7].Rows[i]["RmPmsId"]);
                if (dst1.Tables[7].Rows[i]["RmPms_RoomID"] != DBNull.Value)
                    SyncRmPmsInfo.RoomId = Convert.ToInt32(dst1.Tables[7].Rows[i]["RmPms_RoomID"]);
                if (dst1.Tables[7].Rows[i]["RmPms_GuestNm"] != DBNull.Value)
                    SyncRmPmsInfo.RmPms_GuestNm = (string)dst1.Tables[7].Rows[i]["RmPms_GuestNm"];
                if (dst1.Tables[7].Rows[i]["RmPms_AccNo"] != DBNull.Value)
                    SyncRmPmsInfo.RmPms_AccNo = (string)dst1.Tables[7].Rows[i]["RmPms_AccNo"];
                if (dst1.Tables[7].Rows[i]["RmPms_CheckIn"] != DBNull.Value)
                    SyncRmPmsInfo.RmPms_CheckIn = Convert.ToDateTime(dst1.Tables[7].Rows[i]["RmPms_CheckIn"]);
                if (dst1.Tables[7].Rows[i]["RmPms_CheckOut"] != DBNull.Value)
                    SyncRmPmsInfo.RmPms_CheckOut = Convert.ToDateTime(dst1.Tables[7].Rows[i]["RmPms_CheckOut"]);

                LstSyncRoomPmsInfo.Add(SyncRmPmsInfo);

            }
            return LstSyncRoomPmsInfo;
        }

        /// <summary>
        /// GP - 9/6/2023 - Gets RoomSet Data for Sync from datatable.
        /// </summary>
        /// <param name="dst1"></param>
        /// <returns>
        /// [List<RoomSetRm>] - Gets List of Room set data for sync from datatable.
        /// </returns>
        private List<RoomSetRm> GetSyncRoomSetRm(DataTable dst1)
        {
            List<RoomSetRm> LstSyncRmStRm = new();
            for (int i = 0; i < dst1.Rows.Count; i++)
            {
                RoomSetRm SyncRmStRm = new();
                if (dst1.Rows[i]["RoomSetRmID"] != DBNull.Value)
                    SyncRmStRm.RoomSetRmID = Convert.ToInt32(dst1.Rows[i]["RoomSetRmID"]);
                if (dst1.Rows[i]["RoomSetRm_RoomID"] != DBNull.Value)
                    SyncRmStRm.RoomId = Convert.ToInt32(dst1.Rows[i]["RoomSetRm_RoomID"]);
                if (dst1.Rows[i]["RoomSetRm_RoomSetID"] != DBNull.Value)
                    SyncRmStRm.RoomSetID = Convert.ToInt32(dst1.Rows[i]["RoomSetRm_RoomSetID"]);
                LstSyncRmStRm.Add(SyncRmStRm);

            }
            return LstSyncRmStRm;
        }

        public SyncRoomSetDtlsWpr GetSyncRoomSetDtls()
        {
            SyncRoomSetDtlsWpr SyncRoomSetDtlsWprObj = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            try
            {
                dst1 = db1.DBTransact("S5NTP.GetRoomSetDtls", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        SyncRoomSetDtlsWprObj = GetRetriveSyncRmStRmData(dst1);
                    }
                    else
                    {
                        SyncRoomSetDtlsWprObj.ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + " | " + dst1.Tables[0].Rows[0][1].ToString();
                    }
                }
                else
                {
                    SyncRoomSetDtlsWprObj.ErrorDesc = "-1 | No data found";

                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - GetSyncRoomSetDtls", this.GetType().Name);
                SyncRoomSetDtlsWprObj.ErrorDesc = helper_repository.strinternalerror + " - GetSyncRoomSetDtls()";
            }
            return SyncRoomSetDtlsWprObj;
        }

        private SyncRoomSetDtlsWpr GetRetriveSyncRmStRmData(DataSet dst)
        {
            SyncRoomSetDtlsWpr SyncRoomSetDtlsWprObj = new();
            SyncRoomSetDtlsWprObj.LstSyncRmStDtls = new();
            SynRoomSetDtls SyncRmStDtls = new();
            for (int i = 0; i < dst.Tables[0].Rows.Count; i++)
            {
                SyncRmStDtls = new();

                if (dst.Tables[0].Rows[i]["RoomSetID"] != DBNull.Value)
                    SyncRmStDtls.RoomSetID = Convert.ToInt32(dst.Tables[0].Rows[i]["RoomSetID"]);
                if (dst.Tables[0].Rows[i]["RoomSet_Name"] != DBNull.Value)
                    SyncRmStDtls.RoomSet_Name = (string)dst.Tables[0].Rows[i]["RoomSet_Name"];
                if (dst.Tables[0].Rows[i]["RoomID"] != DBNull.Value)
                    SyncRmStDtls.RoomID = Convert.ToInt32(dst.Tables[0].Rows[i]["RoomID"]);
                if (dst.Tables[0].Rows[i]["Room_Number"] != DBNull.Value)
                    SyncRmStDtls.Room_Number = (string)(dst.Tables[0].Rows[i]["Room_Number"]);
                if (dst.Tables[0].Rows[i]["Room_NoOfBar"] != DBNull.Value)
                    SyncRmStDtls.Room_NoOfBar = Convert.ToInt32(dst.Tables[0].Rows[i]["Room_NoOfBar"]);
                SyncRoomSetDtlsWprObj.ErrorDesc = "0|Success";


                SyncRoomSetDtlsWprObj.LstSyncRmStDtls.Add(SyncRmStDtls);
            }
            return SyncRoomSetDtlsWprObj;
        }

        /// <summary>
        /// KRTK - 23/12/2022 - Retrieves data from Refill table
        /// CHAI - 04/15/2026 - Changed RefillId from INT to BIGINT
        /// </summary>
        /// <param name="dst1"></param>
        /// <returns>
        /// List[Refill] - List of refill records
        /// </returns>
        private List<Refill> GetSyncRefill(DataTable dst1)
        {
            List<Refill> LstSyncRefill = new();
            for (int i = 0; i < dst1.Rows.Count; i++)
            {
                Refill SyncRefill = new();
                if (dst1.Rows[i]["RefillId"] != DBNull.Value)
                    SyncRefill.RefillId = Convert.ToInt64(dst1.Rows[i]["RefillId"]);
                if (dst1.Rows[i]["Refill_CreatedBy"] != DBNull.Value)
                    SyncRefill.Refill_CreatedBy = Convert.ToInt32(dst1.Rows[i]["Refill_CreatedBy"]);
                if (dst1.Rows[i]["Refill_RefillerId"] != DBNull.Value)
                    SyncRefill.Refill_RefillerId = Convert.ToInt32(dst1.Rows[i]["Refill_RefillerId"]);
                if (dst1.Rows[i]["Refill_CreatedDt"] != DBNull.Value)
                    SyncRefill.Refill_CreatedDt = Convert.ToDateTime(dst1.Rows[i]["Refill_CreatedDt"]);
                if (dst1.Rows[i]["Refill_StartDt"] != DBNull.Value)
                    SyncRefill.Refill_StartDt = Convert.ToDateTime(dst1.Rows[i]["Refill_StartDt"]);
                if (dst1.Rows[i]["Refill_EndDt"] != DBNull.Value)
                    SyncRefill.Refill_EndDt = Convert.ToDateTime(dst1.Rows[i]["Refill_EndDt"]);
                if (dst1.Rows[i]["Refill_IsActive"] != DBNull.Value)
                    SyncRefill.Refill_IsActive = Convert.ToByte(dst1.Rows[i]["Refill_IsActive"]);

                LstSyncRefill.Add(SyncRefill);
            }
            return LstSyncRefill;
        }

        /// <summary>
        /// KRTK - 23/12/2022 - Retrieves data from Refillroom table
        /// CHAI - 04/15/2026 - Changed RflRmID , RflRm_RefillId from INT to BIGINT
        /// </summary>
        /// <param name="dst1"></param>
        /// <returns>
        /// List[Refillroom] - List of refillroom records
        /// </returns>
        private List<Refillroom> GetSyncRefillroom(DataTable dst1)
        {
            List<Refillroom> LstSyncRefillroom = new();
            for (int i = 0; i < dst1.Rows.Count; i++)
            {
                Refillroom SyncRefillroom = new();
                if (dst1.Rows[i]["RflRmID"] != DBNull.Value)
                    SyncRefillroom.RflRmID = Convert.ToInt64(dst1.Rows[i]["RflRmID"]);
                if (dst1.Rows[i]["RflRm_RefillId"] != DBNull.Value)
                    SyncRefillroom.RflRm_RefillId = Convert.ToInt64(dst1.Rows[i]["RflRm_RefillId"]);
                if (dst1.Rows[i]["RflRm_RoomID"] != DBNull.Value)
                    SyncRefillroom.RflRm_RoomID = Convert.ToInt32(dst1.Rows[i]["RflRm_RoomID"]);
                if (dst1.Rows[i]["RflRm_Sts"] != DBNull.Value)
                    SyncRefillroom.RflRm_Sts = Convert.ToByte(dst1.Rows[i]["RflRm_Sts"]);
                if (dst1.Rows[i]["Room_Number"] != DBNull.Value)
                    SyncRefillroom.Room_Number = Convert.ToString(dst1.Rows[i]["Room_Number"]);

                LstSyncRefillroom.Add(SyncRefillroom);
            }
            return LstSyncRefillroom;
        }

        /// <summary>
        /// ADH - 01/12/2023 - This Method is used to save hhuevents from bar
        /// ADH - 04/12/2023 -  Added Paramter as HhuEvnt_Src to check whether refill events are come on Click of Done or From Reverse Sync
        /// ADH - 20/12/2023 -  Added Paramter as Event_DeviceInfo to get tablet deviceID
        /// SMR - 05/08/2025 - added log to print when the method is called from sync and contains a unique callerId to track the calling sequence because this is an async call from controller 
        /// SMR - 09/08/2025 - Added ty_Hhu_EvntPrcssdState to update the actual flag from service
        /// </summary>
        /// <param name="dr"></param>
        /// <returns>
        /// List[HhuEvents] - List of HhuEvents records
        /// </returns>

        public Comretvalues SvHhuEvents(List<HhuEvents> dr, int pClngSrc, string? callerId)
        {
            Comretvalues cmrt = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1;
            S5NTPDBMngt db1 = new(_appDflts);
            BarCommandOps bcops = new(_appDflts);
            string[] arrstrbuld;
            string[] arrspname;
            MySqlCommand[] arrtcmddb;
            int intCount = 0;
            string filecontent = string.Empty;
            //HHUEvntProcsOps hhuPrcOps = new(_appDflts);

            try
            {
                if (callerId != null)
                    helper_repository.WriteToFile($"Date: {DateTime.Now}\r\nHHU Event Log data save method SvHhuEvents called for {callerId}", _appDflts.POSTDATAPATH, _appDflts.LOGFILESIZEMB);
                dictionputassvar.Add("int_Hhu_EvntID", (int)DataTypeId.Int);
                dictionputassvar.Add("var_Hhu_Bar_BarID", (int)DataTypeId.VarChar);
                dictionputassvar.Add("lt_Hhu_Evntstr", (int)DataTypeId.LongText);
                dictionputassvar.Add("var_Hhu_Event_Type", (int)DataTypeId.VarChar);
                dictionputassvar.Add("int_Hhu_Event_Src", (int)DataTypeId.Int);
                dictionputassvar.Add("dt_Hhu_Event_OccTimeStamp", (int)DataTypeId.DateTime);
                dictionputassvar.Add("ty_Hhu_EvntPrcssdState", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("var_Hhu_Event_DeviceInfo", (int)DataTypeId.VarChar);

                arrstrbuld = new string[dr.Count];
                arrspname = new string[dr.Count];
                arrtcmddb = new MySqlCommand[dr.Count];

                foreach (var i in dr)
                {

                    strbuild.Append("1" + helper_repository.colsep + i.EvntID + helper_repository.colsep);
                    strbuild.Append("2" + helper_repository.colsep + i.Bar_ID + helper_repository.colsep);
                    strbuild.Append("3" + helper_repository.colsep + i.Evntstr + helper_repository.colsep);
                    strbuild.Append("4" + helper_repository.colsep + i.Event_Type + helper_repository.colsep);
                    strbuild.Append("5" + helper_repository.colsep + i.Event_Src + helper_repository.colsep);
                    strbuild.Append("6" + helper_repository.colsep + i.Event_OccTimeStamp + helper_repository.colsep);
                    strbuild.Append("7" + helper_repository.colsep + i.EvntPrcssdState + helper_repository.colsep);
                    strbuild.Append("8" + helper_repository.colsep + i.Event_DeviceInfo);

                    cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                    arrstrbuld[intCount] = strbuild.ToString();
                    arrtcmddb[intCount] = cmddb;
                    arrspname[intCount] = "S5NTP.HhuEvents_Save";

                    strbuild = new StringBuilder();
                    cmddb = new MySqlCommand();
                    intCount++;
                }
                dst1 = db1.DBTransact(arrspname, arrstrbuld, arrtcmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

                //if(dr.Any(o=>o.Event_Src==1))
                //{
                //    for (int i = 0; i < dst1.Tables.Count; i++)
                //    {
                //        //if (Convert.ToInt32(dst1.Tables[i].Rows[0][0]) > 0)
                //        //{
                //            dr[i].HhuEvntsID = Convert.ToInt32(dst1.Tables[i].Rows[0][0]);
                //        //}

                //    }
                //}


                if (dst1.Tables.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() != "-1")
                    {
                        filecontent = DateTime.Now.ToString() + "HHU events are saved | Sending the same info to Api Service";
                        helper_repository.WriteToFile(filecontent, _appDflts.POSTDATAPATH, _appDflts.LOGFILESIZEMB);
                        //cmrt.Comm_ErrorDesc = dst1.Tables[(dst1.Tables.Count) - 1].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString();
                        cmrt.Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString();
                        Task.Factory.StartNew(() =>
                        {
                            dr = GetHhuEvents(dr.First().Event_Src);
                            lock (dr)
                            {
                                if (dr.Count > 0 && dr.First().ErrorDesc.Contains("0"))
                                {
                                    //reverse sync
                                    if (pClngSrc == 2)
                                    {
                                        bcops.ExtApicallForHhuEvnts();
                                        //hhuPrcOps.processRefillPostSync();//internal call
                                    }
                                    else
                                    {
                                        //pick distinct bar ids
                                        List<HhuEvents> distinctBridLst = dr.GroupBy(p => p.Bar_ID)
                                                            .Select(g => g.First())
                                                            .ToList();

                                        if (distinctBridLst.Count > 0)
                                        {
                                            foreach (HhuEvents h in distinctBridLst)
                                            {
                                                //pick all distinct refill events for each bar id 
                                                List<HhuEvents> refillevnts = dr.Where(w => w.Bar_ID == h.Bar_ID).GroupBy(g => g.HhuEvntsID).Select(s => s.First()).ToList();

                                                if (refillevnts.Count > 0)
                                                {
                                                    bcops.ExtApicallForHhuRefillEvnts(refillevnts);
                                                    //hhuPrcOps.startHHUEventProcsing(refillevnts);//internal call
                                                }
                                            }
                                        }
                                    }
                                }

                                //if (dr.Count > 0 && dr.First().ErrorDesc.Contains("0"))
                                //{
                                //    //1->On click of Done 2-> Reverse sync
                                //    if (dr.First().Event_Src == 1)
                                //    {
                                //        bcops.ExtApicallForHhuRefillEvnts(dr);
                                //    }
                                //    else
                                //    {
                                //        bcops.ExtApicallForHhuEvnts();
                                //    }
                                //}
                            }
                        }, TaskCreationOptions.DenyChildAttach).ConfigureAwait(false);
                    }
                    else
                    {
                        cmrt.Comm_ErrorDesc = "-1|Failed";
                        filecontent = DateTime.Now.ToString() + "HHU events save is failed | Existing...";
                    }
                }
                else
                {
                    cmrt.Comm_ErrorDesc = "-1|Failed";
                    filecontent = DateTime.Now.ToString() + "HHU events save is failed | Existing...";
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- SvHhuEvents", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- SvHhuEvents" };
            }
            return cmrt;
        }

        public Comretvalues SvHhuEventsFromJSON(ref List<HhuEvents> dr, string? callerId)
        {
            Comretvalues cmrt = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1;
            S5NTPDBMngt db1 = new(_appDflts);
            BarCommandOps bcops = new(_appDflts);
            string[] arrstrbuld;
            string[] arrspname;
            MySqlCommand[] arrtcmddb;
            int intCount = 0;
            string filecontent = string.Empty;
            //HHUEvntProcsOps hhuPrcOps = new(_appDflts);
            try
            {
                if (callerId != null)
                    helper_repository.WriteToFile($"Date: {DateTime.Now} | SvHhuEventsFromJSON | HHU Event Log data save method SvHhuEvents called for {callerId}", _appDflts.POSTDATAPATH, _appDflts.LOGFILESIZEMB);
                dictionputassvar.Add("int_Hhu_EvntID", (int)DataTypeId.Int);
                dictionputassvar.Add("var_Hhu_Bar_BarID", (int)DataTypeId.VarChar);
                dictionputassvar.Add("lt_Hhu_Evntstr", (int)DataTypeId.LongText);
                dictionputassvar.Add("var_Hhu_Event_Type", (int)DataTypeId.VarChar);
                dictionputassvar.Add("int_Hhu_Event_Src", (int)DataTypeId.Int);
                dictionputassvar.Add("dt_Hhu_Event_OccTimeStamp", (int)DataTypeId.DateTime);
                dictionputassvar.Add("ty_Hhu_EvntPrcssdState", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("var_Hhu_Event_DeviceInfo", (int)DataTypeId.VarChar);



                arrstrbuld = new string[dr.Count];
                arrspname = new string[dr.Count];
                arrtcmddb = new MySqlCommand[dr.Count];

                foreach (var i in dr)
                {
                    strbuild.Append("1" + helper_repository.colsep + i.EvntID + helper_repository.colsep);
                    strbuild.Append("2" + helper_repository.colsep + i.Bar_ID + helper_repository.colsep);
                    strbuild.Append("3" + helper_repository.colsep + i.Evntstr + helper_repository.colsep);
                    strbuild.Append("4" + helper_repository.colsep + i.Event_Type + helper_repository.colsep);
                    strbuild.Append("5" + helper_repository.colsep + i.Event_Src + helper_repository.colsep);
                    strbuild.Append("6" + helper_repository.colsep + i.Event_OccTimeStamp + helper_repository.colsep);
                    strbuild.Append("7" + helper_repository.colsep + i.EvntPrcssdState  + helper_repository.colsep);
                    strbuild.Append("8" + helper_repository.colsep + i.Event_DeviceInfo);

                    cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                    arrstrbuld[intCount] = strbuild.ToString();
                    arrtcmddb[intCount] = cmddb;
                    arrspname[intCount] = "S5NTP.HhuEvents_Save";

                    strbuild = new StringBuilder();
                    cmddb = new MySqlCommand();
                    intCount++;
                }
                dst1 = db1.DBTransact(arrspname, arrstrbuld, arrtcmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
                if (dst1.Tables.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() != "-1")
                    {
                        filecontent = DateTime.Now.ToString() + "SvHhuEventsFromJSON | HHU events are saved for CallerID " + callerId;
                        helper_repository.WriteToFile(filecontent, _appDflts.POSTDATAPATH, _appDflts.LOGFILESIZEMB);

                        //int ind = 0;
                        //foreach (DataTable dtb in dst1.Tables)
                        //{
                        //    if (dtb.Rows[0][0].ToString() != "-1")
                        //    {
                        //        dr[ind].HhuEvntsID = Convert.ToInt32(dtb.Rows[0]["intErrorCount"]);
                        //        dr[ind].EvntPrcssdState = Convert.ToByte(dtb.Rows[0]["intPrcsdSte"]);//SMR - 08/20/2025 - get the processstate for each event after save - if this is 1; then the event is already present and being processed as well. SO it will be skipped in the refill adapter.
                        //    }
                        //    ind++;
                        //}

                        cmrt.Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString();
                    }
                    else
                    {
                        cmrt.Comm_ErrorDesc = "-1|Failed";
                        filecontent = DateTime.Now.ToString() + "HHU events save is failed | Exiting...";
                    }
                }
                else
                {
                    cmrt.Comm_ErrorDesc = "-1|Failed";
                    filecontent = DateTime.Now.ToString() + "HHU events save is failed | Exiting...";
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- SvHhuEventsFromJSON", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- SvHhuEventsFromJSON" };
            }
            return cmrt;
        }

        /// <summary>
        /// KRTK - 08/18/2025 - Created to replace original SvHhuEvents
        /// Triggers ExtApicallForHhuEvnts for each Bar separately with a delay
        /// SMR - 09/08/2025
        /// 1. Instead of saving into HHUEvents table; save the entire JSON in HHULogger table
        /// 2. Once saved, pass the same events collections to refill adapter which will be used for processing with 2 sec delay
        /// 3. Collect the logs and print at a time and reduce the file I/O operation
        /// </summary>
        /// <param name="dr"></param>
        /// <returns>
        /// Comretvalues - Success/Fail status
        /// </returns>
        public async Task<Comretvalues> SvHhuEvents_newAsync(List<HhuEvents> dr, int pClngSrc, string? callerId)
        {
            Comretvalues cmrt = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1;
            S5NTPDBMngt db1 = new(_appDflts);
            BarCommandOps bcops = new(_appDflts);
            string[] arrstrbuld;
            string[] arrspname;
            MySqlCommand[] arrtcmddb;
            int intCount = 0;
            string filecontent = string.Empty;
            List<HhuEvents> failedRefillEvtBatch = new List<HhuEvents>();
            StringBuilder logBldr = new();
            try
            {
                if (callerId != null)
                    logBldr.AppendLine($"Date: {DateTime.Now}\r\nHHU Event Log data save method SvHhuEvents called for {callerId}");

                //List<string> BarIds = dr.DistinctBy(w => w.Bar_ID).Select(w => w.Bar_ID).ToList();

                //dictionputassvar.Add("int_Hhu_EvntID", (int)DataTypeId.Int);
                //dictionputassvar.Add("var_Hhu_Bar_BarID", (int)DataTypeId.VarChar);
                //dictionputassvar.Add("lt_Hhu_Evntstr", (int)DataTypeId.LongText);
                //dictionputassvar.Add("var_Hhu_Event_Type", (int)DataTypeId.VarChar);
                //dictionputassvar.Add("int_Hhu_Event_Src", (int)DataTypeId.Int);
                //dictionputassvar.Add("dt_Hhu_Event_OccTimeStamp", (int)DataTypeId.DateTime);
                //dictionputassvar.Add("ty_Hhu_EvntPrcssdState", (int)DataTypeId.TinyInt);
                //dictionputassvar.Add("var_Hhu_Event_DeviceInfo", (int)DataTypeId.VarChar);

                #region PushEventsByBar_Krthk
                //foreach (string barid in BarIds)
                //{

                //    List<HhuEvents> EvntsByBar = dr.Where(w => w.Bar_ID == barid).ToList();

                //    helper_repository.WriteToFile($"Date: {DateTime.Now}\r\nHHU Event Log data save method called with Caller ID {callerId} with Bar Id {barid} ", _appDflts.POSTDATAPATH, _appDflts.LOGFILESIZEMB);

                //    arrstrbuld = new string[EvntsByBar.Count];
                //    arrspname = new string[EvntsByBar.Count];
                //    arrtcmddb = new MySqlCommand[EvntsByBar.Count];

                //    SaveHHUEventPerBar(pClngSrc, cmrt, cmddb, dictionputassvar, strbuild, db1, arrstrbuld, arrspname, arrtcmddb, failedRefillEvtBatch, EvntsByBar).ConfigureAwait(false);

                //    strbuild = new StringBuilder();
                //    cmddb = new MySqlCommand();
                //}
                #endregion

                #region TaskBasedEventPushByBar_SMR
                //var barGroups = dr.GroupBy(e => e.Bar_ID);
                //var tasks = barGroups.Select(barGroup =>
                //            Task.Run(async () =>
                //            {
                //                //To avoid race conditions or unexpected behavior.
                //                Comretvalues localCmrt = new Comretvalues();
                //                MySqlCommand localCmddb = new MySqlCommand();
                //                StringBuilder localStrbuild = new StringBuilder();
                //                try
                //                {
                //                    var result = await SaveHHUEventPerBar(pClngSrc, localCmrt, localCmddb, dictionputassvar, localStrbuild, db1, barGroup.ToList());
                //                    // Fix for CS0019: Operator '!=' cannot be applied to operands of type '(string, List<HhuEvents>)' and '<null>'
                //                    // The issue arises because the tuple `(string, List<HhuEvents>)` cannot be directly compared to `null`.
                //                    // Instead, we should check if the tuple itself is null or if its individual components are null.
                //                    if (result.Item1 != null && result.Item1.Split('|')[0] == "-1")
                //                    {
                //                        lock (failedRefillEvtBatch)
                //                        {
                //                            failedRefillEvtBatch.AddRange(barGroup);
                //                        }
                //                    }
                //                }
                //                catch (Exception ex)
                //                {
                //                    helper_repository.WriteToFile($"Exception in SaveHHUEventPerBar Task: {ex.Message} for caller ID {callerId}", _appDflts.POSTDATAPATH, _appDflts.LOGFILESIZEMB);
                //                }
                //            })
                //        );
                //helper_repository.WriteToFile($"Total tasks created for SaveHHUEventPerBar is {tasks.ToList().Count} for caller ID {callerId}", _appDflts.POSTDATAPATH, _appDflts.LOGFILESIZEMB);
                //await Task.WhenAll(tasks);

                ////var result = await SaveHHUEventPerBar(pClngSrc, cmrt, cmddb, dictionputassvar, strbuild, db1, dr);
                ////// Fix for CS0019: Operator '!=' cannot be applied to operands of type '(string, List<HhuEvents>)' and '<null>'
                ////// The issue arises because the tuple `(string, List<HhuEvents>)` cannot be directly compared to `null`.
                ////// Instead, we should check if the tuple itself is null or if its individual components are null.
                ////if (result.Item1 != null && result.Item1.Split('|')[0] == "-1")
                ////{
                ////    lock (failedRefillEvtBatch)
                ////    {
                ////        failedRefillEvtBatch.AddRange(dr);
                ////    }
                ////}

                //if (failedRefillEvtBatch.Count > 0)
                //{
                //    helper_repository.WriteToFile($"Total failled refill event count is {failedRefillEvtBatch.Count} for caller ID {callerId}", _appDflts.POSTDATAPATH, _appDflts.LOGFILESIZEMB);
                //    List<HhuEvents> failedEvents = failedRefillEvtBatch.OrderBy(o => o.EvntID).ToList();
                //    await SaveHHUEventPerBar(pClngSrc, cmrt, cmddb, dictionputassvar, strbuild, db1, failedEvents);
                //}
                #endregion

                #region SaveJSONInHHULogger
                HHULogger hhuObj = new HHULogger
                {
                    HHULgr_CallerID = callerId,
                    HHULgr_RflEvnts = dr,
                    HHULgr_ReadFlag = 0,
                    HHULgr_InsertTime = DateTime.Now
                };

                Comretvalues cmrtLog = Save_HHULogger(hhuObj);

                if (cmrtLog != null)
                {
                    if (cmrtLog.Comm_ErrorDesc?.Trim().Split('|')[0] != "-1")
                    {
                        logBldr.AppendLine($"{DateTime.Now.ToString()}" + $" - HHU events are saved in JSON Format and | Sending the same info to Api Service for Caller ID {callerId}");
                        await Task.Run(() =>
                        {
                            //reverse sync
                            if (pClngSrc == 2)
                            {
                                //Task.Delay(2000).Wait();
                                bcops.ExtApicallForHhuSyncProcess(hhuObj);
                            }
                        });
                    }
                }
                #endregion

                helper_repository.WriteToFile($"{filecontent}", _appDflts.POSTDATAPATH, _appDflts.LOGFILESIZEMB);
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- SvHhuEvents_new", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- SvHhuEvents_new" };
            }
            return cmrt;
        }

        // CHAI - 04/15/2026 - Changed HhuEvntsID from INT to BIGINT
        public async Task<(string, List<HhuEvents>)> SaveHHUEventPerBar(int pClngSrc, Comretvalues cmrt, MySqlCommand cmddb, Dictionary<string, int> dictionputassvar, StringBuilder strbuild, S5NTPDBMngt db1, List<HhuEvents> EvntsByBar)
        {
            int intCount = 0;
            DataSet dst1;
            string filecontent = string.Empty;
            BarCommandOps bcops = new(_appDflts);
            string[] arrstrbuld;
            string[] arrspname;
            MySqlCommand[] arrtcmddb;
            try
            {
                arrstrbuld = new string[EvntsByBar.Count];
                arrspname = new string[EvntsByBar.Count];
                arrtcmddb = new MySqlCommand[EvntsByBar.Count];
                foreach (var i in EvntsByBar)
                {
                    strbuild.Append("1" + helper_repository.colsep + i.EvntID + helper_repository.colsep);
                    strbuild.Append("2" + helper_repository.colsep + i.Bar_ID + helper_repository.colsep);
                    strbuild.Append("3" + helper_repository.colsep + i.Evntstr + helper_repository.colsep);
                    strbuild.Append("4" + helper_repository.colsep + i.Event_Type + helper_repository.colsep);
                    strbuild.Append("5" + helper_repository.colsep + i.Event_Src + helper_repository.colsep);
                    strbuild.Append("6" + helper_repository.colsep + i.Event_OccTimeStamp + helper_repository.colsep);
                    strbuild.Append("7" + helper_repository.colsep + i.EvntPrcssdState + helper_repository.colsep);
                    strbuild.Append("8" + helper_repository.colsep + i.Event_DeviceInfo);

                    cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                    arrstrbuld[intCount] = strbuild.ToString();
                    arrtcmddb[intCount] = cmddb;
                    arrspname[intCount] = "S5NTP.HhuEvents_Save";

                    strbuild = new StringBuilder();
                    cmddb = new MySqlCommand();
                    intCount++;
                }

                dst1 = db1.DBTransact(arrspname, arrstrbuld, arrtcmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
                if (dst1.Tables.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() != "-1")
                    {
                        filecontent = DateTime.Now.ToString() + $" - HHU events are saved | Sending the same info to Api Service for Bar {EvntsByBar.First().Bar_ID}";

                        int ind = 0;
                        foreach (DataTable dtb in dst1.Tables)
                        {
                            if (dtb.Rows[0][0].ToString() != "-1")
                            {
                                EvntsByBar[ind].HhuEvntsID = Convert.ToInt64(dtb.Rows[0]["intErrorCount"]);
                                EvntsByBar[ind].EvntPrcssdState = Convert.ToByte(dtb.Rows[0]["intPrcsdSte"]);//SMR - 08/20/2025 - get the processstate for each event after save - if this is 1; then the event is already present and being processed as well. SO it will be skipped in the refill adapter.
                            }
                            ind++;
                        }

                        cmrt.Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString();
                        filecontent += $" and the total events count is {EvntsByBar.Count}";
                        helper_repository.WriteToFile(filecontent, _appDflts.POSTDATAPATH, _appDflts.LOGFILESIZEMB);
                        //await Task.Run(() =>
                        //{
                        //    //reverse sync
                        //    if (pClngSrc == 2)
                        //    {
                        //        bcops.ExtApicallForHhuRefillEvnts(EvntsByBar);
                        //    }
                        //});
                    }
                    else
                    {
                        cmrt.Comm_ErrorDesc = "-1|Failed";
                        filecontent = DateTime.Now.ToString() + "HHU events save is failed | Existing...";
                    }
                }
                else
                {
                    cmrt.Comm_ErrorDesc = "-1|Failed";
                    filecontent = DateTime.Now.ToString() + "HHU events save is failed | Existing...";
                }
                Task.Delay(1000).Wait();
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - SaveHHUEventPerBar", this.GetType().Name);
                return (cmrt.Comm_ErrorDesc = "-1|Insert Failed", EvntsByBar);
            }

            return (cmrt.Comm_ErrorDesc, EvntsByBar);
        }

        /// <summary>
        /// KRTK - 14/04/2023 - Gets unprocessed HHU Events from DB
        /// </summary>
        /// <returns>
        /// List<HhuEvents>
        /// </returns>
        public List<HhuEvents> GetHhuEvents(int pClngSrc)
        {
            List<HhuEvents> LstEvnts = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            try
            {
                dictionputassvar.Add("int_IncmingSrc", (int)DataTypeId.Int);

                strbuild.Append("1" + helper_repository.colsep + pClngSrc);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.GetHhuEvents", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

                if (dst1.Tables.Count > 0)
                {
                    if (dst1.Tables[0].Rows.Count > 0)
                    {
                        if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                        {
                            LstEvnts = GetHhuEvntsDt(dst1);
                        }
                        else
                        {
                            LstEvnts = new List<HhuEvents> { new HhuEvents { ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() } };
                        }
                    }
                    else
                    {
                        LstEvnts = new List<HhuEvents> { new HhuEvents { ErrorDesc = "-1|Failed" } };
                    }
                }
                else
                {
                    LstEvnts = new List<HhuEvents> { new HhuEvents { ErrorDesc = "-1|Failed" } };
                }

            }
            catch (Exception execp)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(execp, "Internal Server Error - GetHhuEvents", this.GetType().Name);
                LstEvnts = new List<HhuEvents> { new HhuEvents { ErrorDesc = "-1 | Internal Server Error - GetHhuEvents" } };
            }

            return LstEvnts;
        }

        //CHAI - 04/15/2026 - Changed HhuEvntsID from INT to BIGINT
        private List<HhuEvents> GetHhuEvntsDt(DataSet dst1)
        {
            List<HhuEvents> LstEvnts = new();
            DataTable dt = dst1.Tables[0];
            LstEvnts = (from r in dt.AsEnumerable()
                        select new HhuEvents
                        {
                            HhuEvntsID = helper_repository.CheckForDBNull(r["HhuEvntsID"]) ? Convert.ToInt64(r["HhuEvntsID"]) : 0,
                            //EvntID = helper_repository.CheckForDBNull(r["Hhu_EvntID"]) ? Convert.ToInt32(r["HhuEvntsID"]) : 0,
                            Bar_ID = helper_repository.CheckForDBNull(r["Hhu_Bar_BarID"]) ? Convert.ToString(r["Hhu_Bar_BarID"]) : "",
                            Evntstr = helper_repository.CheckForDBNull(r["Hhu_Evntstr"]) ? Convert.ToString(r["Hhu_Evntstr"]) : "",
                            Event_Type = helper_repository.CheckForDBNull(r["Hhu_Event_Type"]) ? Convert.ToString(r["Hhu_Event_Type"]) : "",
                            EvntPrcssdState = helper_repository.CheckForDBNull(r["Hhu_EvntPrcssdState"]) ? Convert.ToByte(r["Hhu_EvntPrcssdState"]) : (byte)0,
                            Event_Src = helper_repository.CheckForDBNull(r["Hhu_Event_Src"]) ? Convert.ToInt32(r["Hhu_Event_Src"]) : 0,
                            Event_OccTimeStamp = helper_repository.CheckForDBNull(r["Hhu_Event_OccTimeStamp"]) ? Convert.ToDateTime(r["Hhu_Event_OccTimeStamp"]) : helper_repository.datetimedefault(),
                            ErrorDesc = "0|Success"
                        }).ToList();
            return LstEvnts;
        }

        /// <summary>
        /// KRTK - 14/04/2023 - Updates processed state of events in hhuevents using HhuEvntsID
        /// SMR - 08/28/2025 - added EventID, BarID, Occtimestamp 
        /// CHAI - 04/15/2026 - Changed HhuEvntsID from INT to BIGINT
        /// </summary>
        /// <returns>
        /// Comretvalues
        /// </returns>
        public Comretvalues UpdateHhuEventsState(HhuEvents he)
        {
            Comretvalues cmrt = new();
            DataSet dst1 = new();
            Dictionary<string, int> dictionputassvar = new();
            S5NTPDBMngt db1 = new(_appDflts);
            MySqlCommand cmddb = new();
            StringBuilder strbuild = new();
            try
            {

                dictionputassvar.Add("bgntHhuEvntsID", (int)DataTypeId.BigInt);
                dictionputassvar.Add("intEvntsID", (int)DataTypeId.Int);
                dictionputassvar.Add("varBarID", (int)DataTypeId.VarChar);
                dictionputassvar.Add("dtOccrTimeStmp", (int)DataTypeId.DateTime);

                strbuild.Append($"1{helper_repository.colsep}{he.HhuEvntsID}{helper_repository.colsep}");
                strbuild.Append($"2{helper_repository.colsep}{he.EvntID}{helper_repository.colsep}");
                strbuild.Append($"3{helper_repository.colsep}{he.Bar_ID}{helper_repository.colsep}");
                strbuild.Append($"4{helper_repository.colsep}{he.Event_OccTimeStamp}");

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.HhuEvents_Updt", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);

                if (dst1.Tables.Count > 0)
                {
                    cmrt.Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString();
                }
                else
                    cmrt.Comm_ErrorDesc = "-1|Update Failed";
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + " - UpdateHhuEventsState", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + " - UpdateHhuEventsState" };
            }
            return cmrt;
        }


        /// <summary>
        /// ADR - 25/12/2022 - Save HHU Logger related data
        /// SMR - 08/29/2025 - Modified to save refillevents in JSON format
        /// </summary>
        /// <param name="dst1"></param>
        /// <returns>
        /// List[HHULogger] - Saves List of HHU Logger
        /// </returns>
        public Comretvalues Save_HHULogger(HHULogger HHULgerObj)
        {
            Comretvalues cmrt = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1;
            S5NTPDBMngt db1 = new(_appDflts);

            try
            {
                dictionputassvar.Add("int_HHULgr_LgrID", (int)DataTypeId.Int);
                dictionputassvar.Add("var_HHULgr_CallerID", (int)DataTypeId.VarChar);
                dictionputassvar.Add("jsn_HHULgr_RflJSON", (int)DataTypeId.Json);
                dictionputassvar.Add("ty_HHULgr_ReadFlag", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("dt_HHULgr_InsertTime", (int)DataTypeId.DateTime);

                string eventsJson = JsonConvert.SerializeObject(HHULgerObj.HHULgr_RflEvnts);

                strbuild.Append($"1{helper_repository.colsep}{HHULgerObj.HHULgrID}{helper_repository.colsep}");
                strbuild.Append($"2{helper_repository.colsep}{HHULgerObj.HHULgr_CallerID}{helper_repository.colsep}");
                strbuild.Append($"3{helper_repository.colsep}{eventsJson}{helper_repository.colsep}");
                strbuild.Append($"4{helper_repository.colsep}{HHULgerObj.HHULgr_ReadFlag}{helper_repository.colsep}");
                strbuild.Append($"5{helper_repository.colsep}{HHULgerObj.HHULgr_InsertTime}");

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.HHULogger_Save", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);

                if (dst1.Tables.Count > 0)
                {
                    cmrt.Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString();
                }
                else
                    cmrt.Comm_ErrorDesc = "-1|Failed";
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- Save_HHULogger", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- Save_HHULogger" };
            }
            return cmrt;
        }

        /// <summary>
        /// SMR - 08/29/2025 - Update the readFlag for the caller ID with updated JSON
        /// </summary>
        /// <param name="HHULgerObj"></param>
        /// <returns></returns>
        public Comretvalues HHULoggerStsUpdt(HHULogger HHULgerObj)
        {
            Comretvalues cmrt = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1;
            S5NTPDBMngt db1 = new(_appDflts);

            try
            {
                dictionputassvar.Add("int_HHULgr_LgrID", (int)DataTypeId.Int);
                dictionputassvar.Add("var_HHULgr_CallerID", (int)DataTypeId.VarChar);
                dictionputassvar.Add("ty_HHULgr_ReadFlag", (int)DataTypeId.TinyInt);
                dictionputassvar.Add("dt_HHULgr_InsertTime", (int)DataTypeId.DateTime);
                dictionputassvar.Add("jsn_HHULgr_UdptJson", (int)DataTypeId.Json);

                string eventsJson = JsonConvert.SerializeObject(HHULgerObj.HHULgr_RflEvnts);

                strbuild.Append($"1{helper_repository.colsep}{HHULgerObj.HHULgrID}{helper_repository.colsep}");
                strbuild.Append($"2{helper_repository.colsep}{HHULgerObj.HHULgr_CallerID}{helper_repository.colsep}");
                strbuild.Append($"3{helper_repository.colsep}{HHULgerObj.HHULgr_ReadFlag}{helper_repository.colsep}");
                strbuild.Append($"4{helper_repository.colsep}{HHULgerObj.HHULgr_InsertTime}{helper_repository.colsep}");
                strbuild.Append($"5{helper_repository.colsep}{eventsJson}");

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.HHULogger_Updt", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);

                if (dst1.Tables.Count > 0)
                {
                    cmrt.Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString();
                }
                else
                    cmrt.Comm_ErrorDesc = "-1|Failed";
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- HHULoggerStsUpdt", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- HHULoggerStsUpdt" };
            }
            return cmrt;
        }

        /// <summary>
        /// ADR - 14/09/2023 - Save HHU Product Expiration Date in RoomBarInventoryLocation
        /// SMR - 05/08/2025 - added log to print when the method is called from sync and contains a unique callerId to track the calling sequence because this is an async call from controller 
        /// CHAI - 04/15/2026 - Changed RmBrInvLocId from INT to BIGINT
        /// </summary>
        /// <param name="dst1"></param>
        /// <returns>
        /// List[ProductExpiration] - Saves List of Product Expiration
        /// </returns>
        public Comretvalues Save_RmBrInvtoryPrdExp(List<ProductExpiration> LstPrdExp, string? callerId)
        {
            Comretvalues cmrt = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1;
            S5NTPDBMngt db1 = new(_appDflts);
            string[] arrstrbuld;
            string[] arrspname;
            MySqlCommand[] arrtcmddb;
            int intCount = 0;

            try
            {
                if (callerId != null)
                    helper_repository.WriteToFile($"Date: {DateTime.Now}\r\n Product expiration data save method Save_RmBrInvtoryPrdExp called for {callerId}", _appDflts.POSTDATAPATH, _appDflts.LOGFILESIZEMB);
                dictionputassvar.Add("bgnt_RmBrInvLocId", (int)DataTypeId.BigInt);
                dictionputassvar.Add("dt_RmBrInvLoc_ExptnDt", (int)DataTypeId.DateTime);

                arrstrbuld = new string[LstPrdExp.Count];
                arrspname = new string[LstPrdExp.Count];
                arrtcmddb = new MySqlCommand[LstPrdExp.Count];

                foreach (ProductExpiration rm in LstPrdExp)
                {

                    strbuild.Append("1" + helper_repository.colsep + rm.RmBrInvLocId + helper_repository.colsep);
                    strbuild.Append("2" + helper_repository.colsep + rm.RmBrInvLoc_ExptnDt);

                    cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                    arrstrbuld[intCount] = strbuild.ToString();
                    arrtcmddb[intCount] = cmddb;
                    arrspname[intCount] = "S5NTP.RmBrInvLcPrdExpDt_Updt";

                    strbuild = new StringBuilder();
                    cmddb = new MySqlCommand();
                    intCount++;
                }
                dst1 = db1.DBTransact(arrspname, arrstrbuld, arrtcmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

                if (dst1.Tables.Count > 0)
                {
                    cmrt.Comm_ErrorDesc = dst1.Tables[(dst1.Tables.Count) - 1].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString();
                }
                else
                    cmrt.Comm_ErrorDesc = "-1|Failed";
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- Save_RmBrInvtoryPrdExp", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- Save_RmBrInvtoryPrdExp" };
            }
            return cmrt;

        }

        /// <summary>
        /// GP - 04/26/2023 - Get Data to Sync with the HHU
        /// </summary>
        /// <returns>
        /// [SyncWrapper_new] - Get A SyncWrapper_new for sync data if data present else single object with ErrorDesc in list
        /// </returns>
        public SyncWrapper_new GetAllSyncDtls_new()
        {
            SyncWrapper_new SyncWrapperObj = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            try
            {
                dst1 = db1.DBTransact("S5NTP.GetSyncDtls_new", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
                /* if (dst1.Tables[0].Rows.Count > 0)
                 {
                     if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                     {
                         SyncWrapperObj = GetRetriveSyncData_new(dst1);
                     }
                     else
                     {
                         SyncWrapperObj.ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + " | " + dst1.Tables[0].Rows[0][1].ToString();
                     }
                 }
                 else
                 {
                     SyncWrapperObj.ErrorDesc = "-1 | No data found";

                 }*/
                SyncWrapperObj = GetRetriveSyncData_new(dst1);
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - GetAllSyncDtls_new", this.GetType().Name);
                SyncWrapperObj.ErrorDesc = helper_repository.strinternalerror + " - GetAllSyncDtls_new";
            }
            return SyncWrapperObj;
        }

        /// <summary>
        /// GP - 04/27/2023 - Get data from user and Wrap with room and roomset
        /// CHAI - 04/15/2026 - Changed RefillId from INT to BIGINT
        /// </summary>
        /// <param name="dst"></param>
        /// <returns>
        /// [SyncWrapper_new] - Get A List of all Sync info from dataset
        /// </returns>
        private SyncWrapper_new GetRetriveSyncData_new(DataSet dst)
        {
            SyncWrapper_new SyncWrapperObj = new();
            SyncWrapperObj.LstSyncUser = new();
            SyncUser SyncUsr = new();
            if (dst.Tables[1].Rows.Count > 0)
            {
                if (dst.Tables[1].Rows[0][0].ToString() == "0")
                {
                    SyncWrapperObj.LstSyncUser = (from dr in dst.Tables[1].AsEnumerable()
                                                  select new SyncUser
                                                  {
                                                      UserID = helper_repository.CheckForDBNull(dr["UserID"]) ? Convert.ToInt32(dr["UserID"]) : 0,
                                                      User_FirstName = helper_repository.CheckForDBNull(dr["User_FirstName"]) ? Convert.ToString(dr["User_FirstName"]) : "",
                                                      User_HHUPswrd = helper_repository.CheckForDBNull(dr["User_HHUPswrd"]) ? Convert.ToString(dr["User_HHUPswrd"]) : "",
                                                      User_LoginId = helper_repository.CheckForDBNull(dr["User_LoginId"]) ? Convert.ToString(dr["User_LoginId"]) : "",
                                                      UserLog_HHU_LstLgn = helper_repository.CheckForDBNull(dr["UserLog_HHU_LstLgn"]) ? Convert.ToDateTime(dr["UserLog_HHU_LstLgn"]) : helper_repository.datetimedefault(),
                                                      UserLog_HHU_InActivity = helper_repository.CheckForDBNull(dr["UserLog_HHU_InActivity"]) ? Convert.ToByte(dr["UserLog_HHU_InActivity"]) : (byte)0
                                                  }).ToList();

                }
                else
                {
                    /*SyncWrapperObj.LstSyncUser = new List<SyncUser>
                                        { new SyncUser
                                            {
                                                ErrorDesc = dst.Tables[1].Rows[0][0].ToString() + " | " + dst.Tables[1].Rows[0][1].ToString()
                                            }
                                        };*/
                    SyncWrapperObj.LstSyncUser = new(); //new List<SyncUser>{ new SyncUser() }; 
                }
            }

            if (dst.Tables[0].Rows.Count > 0)
            {
                if (dst.Tables[0].Rows[0][0].ToString() == "0")
                {
                    SyncWrapperObj.LstSyncRoomDetails = (from dr in dst.Tables[0].AsEnumerable()
                                                         select new SyncRoomDetails
                                                         {
                                                             RoomId = helper_repository.CheckForDBNull(dr["RoomID"]) ? Convert.ToInt32(dr["RoomID"]) : 0,
                                                             RoomNumber = helper_repository.CheckForDBNull(dr["Room_Number"]) ? Convert.ToString(dr["Room_Number"]) : "",
                                                             RoomSetID = helper_repository.CheckForDBNull(dr["RoomSetID"]) ? Convert.ToInt32(dr["RoomSetID"]) : 0,
                                                             Barid = helper_repository.CheckForDBNull(dr["Barid"]) ? Convert.ToInt32(dr["Barid"]) : 0,
                                                             Bar_barId = helper_repository.CheckForDBNull(dr["Bar_barId"]) ? Convert.ToString(dr["Bar_barId"]) : "",
                                                             Bar_RmBar_BarModelID = helper_repository.CheckForDBNull(dr["Bar_RmBar_BarModelID"]) ? Convert.ToInt32(dr["Bar_RmBar_BarModelID"]) : 0,
                                                             Bar_RmMenu_MenuId = helper_repository.CheckForDBNull(dr["Bar_RmMenu_MenuId"]) ? Convert.ToInt32(dr["Bar_RmMenu_MenuId"]) : 0,
                                                             BarMenuId = helper_repository.CheckForDBNull(dr["BarMenuId"]) ? Convert.ToInt32(dr["BarMenuId"]) : 0,
                                                             BarMenuName = helper_repository.CheckForDBNull(dr["BarMenu_Name"]) ? Convert.ToString(dr["BarMenu_Name"]) : "",
                                                             BrMdlMnudef = helper_repository.CheckForDBNull(dr["BarMenu_MdlMnuDef"]) ? (JsonConvert.DeserializeObject<BarModelMnuDef>(dr["BarMenu_MdlMnuDef"].ToString())) : new BarModelMnuDef(),
                                                             RRfDt_Status = helper_repository.CheckForDBNull(dr["RRfDt_Status"]) ? ((Convert.ToInt32(dr["RRfDt_Status"]) > 0) ? (RoomRefillDataStatus)Convert.ToInt32(dr["RRfDt_Status"]) : null) : null,
                                                             //                                                         RRfDt_Status = (dr["RRfDt_Status"] != DBNull.Value && helper_repository.CheckForDBNull(dr["RRfDt_Status"]) == false)
                                                             //? (Convert.ToInt32(dr["RRfDt_Status"]) > 0
                                                             //    ? (RoomRefillDataStatus)Convert.ToInt32(dr["RRfDt_Status"])
                                                             //    : (RoomRefillDataStatus?)null)
                                                             //: RoomRefillDataStatus.NOT_VISITED,
                                                             RRfDt_Reason = helper_repository.CheckForDBNull(dr["RRfDt_Reason"]) ? ((Convert.ToInt32(dr["RRfDt_Reason"]) > 0) ? (Reason)Convert.ToInt32(dr["RRfDt_Reason"]) : null) : null,
                                                             //                RmBar_Status_Str = (dr["RRfDt_Status"] != DBNull.Value && helper_repository.CheckForDBNull(dr["RRfDt_Status"]) == false)
                                                             //? (Convert.ToInt32(dr["RRfDt_Status"]) > 0
                                                             //    ? Enum.GetName(typeof(RoomRefillDataStatus), Convert.ToInt32(dr["RRfDt_Status"]))
                                                             //    : "")
                                                             //: Enum.GetName(typeof(RoomRefillDataStatus), RoomRefillDataStatus.NOT_VISITED),
                                                             RmBar_Status_Str = helper_repository.CheckForDBNull(dr["RRfDt_Status"]) ? ((Convert.ToInt32(dr["RRfDt_Status"]) > 0)
                     ?
                      Enum.GetName(typeof(RoomRefillDataStatus), (Convert.ToInt32(dr["RRfDt_Status"])))
                    :
                      "")
                    :
                      "",
                                                             RmBar_RefillReason_Str = helper_repository.CheckForDBNull(dr["RRfDt_Reason"]) ? ((Convert.ToInt32(dr["RRfDt_Status"]) > 0)
                                         ?
                                          Enum.GetName(typeof(Reason), (Convert.ToInt32(dr["RRfDt_Reason"])))
                                        :
                                          "")
                                        :
                                          "",
                                                             BarPhyBle_BleAddr = helper_repository.CheckForDBNull(dr["BarPhyBle_BleAddr"]) ? Convert.ToString(dr["BarPhyBle_BleAddr"]) : "",
                                                             RmPms_Sts = helper_repository.CheckForDBNull(dr["RmPms_Sts"]) ? Convert.ToByte(dr["RmPms_Sts"]) : (byte)19,
                                                             RefillId = helper_repository.CheckForDBNull(dr["RefillId"]) ? Convert.ToInt64(dr["RefillId"]) : 0,
                                                             Refill_RefillerId = helper_repository.CheckForDBNull(dr["Refill_RefillerId"]) ? Convert.ToInt32(dr["Refill_RefillerId"]) : 0,
                                                             Refill_IsActive = helper_repository.CheckForDBNull(dr["Refill_IsActive"]) ? Convert.ToByte(dr["Refill_IsActive"]) : (byte)19,

                                                             RmPms_GuestNm = helper_repository.CheckForDBNull(dr["RmPms_GuestNm"]) ? Convert.ToString(dr["RmPms_GuestNm"]) : "",
                                                             RmPms_AccNo = helper_repository.CheckForDBNull(dr["RmPms_AccNo"]) ? Convert.ToString(dr["RmPms_AccNo"]) : "",
                                                             RmPms_CheckIn = helper_repository.CheckForDBNull(dr["RmPms_CheckIn"]) ? Convert.ToDateTime(dr["RmPms_CheckIn"]) : helper_repository.datetimedefault(),
                                                             RmPms_CheckOut = helper_repository.CheckForDBNull(dr["RmPms_CheckOut"]) ? Convert.ToDateTime(dr["RmPms_CheckOut"]) : helper_repository.datetimedefault(),
                                                             Bar_myLockStatus = helper_repository.CheckForDBNull(dr["Bar_myLockStatus"]) ? ((Convert.ToInt32(dr["Bar_myLockStatus"]) > 0) ? (BarLockSts)Convert.ToInt32(dr["Bar_myLockStatus"]) : null) : null,

                                                             Bar_RmMenu_PrfmMenuChng = helper_repository.CheckForDBNull(dr["Bar_RmMenu_PrfmMenuChng"]) ? Convert.ToByte(dr["Bar_RmMenu_PrfmMenuChng"]) : (byte)0,
                                                             Bar_DesiredMenuID = helper_repository.CheckForDBNull(dr["Bar_DesiredMenuID"]) ? Convert.ToInt32(dr["Bar_DesiredMenuID"]) : 0,
                                                             Expctd_BarMenuName = helper_repository.CheckForDBNull(dr["DesiredMenuName"]) ? Convert.ToString(dr["DesiredMenuName"]) : "",
                                                             Expctd_BrMdlMnudef = helper_repository.CheckForDBNull(dr["DesiredMenuDef"]) ? (JsonConvert.DeserializeObject<BarModelMnuDef>(dr["DesiredMenuDef"].ToString())) : new BarModelMnuDef(),
                                                             Bar_refillReason = helper_repository.CheckForDBNull(dr["Bar_refillReason"]) ? ((Convert.ToInt32(dr["Bar_refillReason"]) > 0) ? (Reason)Convert.ToInt32(dr["Bar_refillReason"]) : null) : null,
                                                             ErrorDesc = " 0 | Success",

                                                             //SMR - 02/17/2026 - Added barIP Address
                                                             Bar_ipAddress = helper_repository.CheckForDBNull(dr["Bar_ipAddress"]) ? Convert.ToString(dr["Bar_ipAddress"]) : "",
                                                         }).ToList();



                }
                else
                {
                    /*SyncWrapperObj.LstSyncRoomDetails = new List<SyncRoomDetails>
                                        { new SyncRoomDetails
                                            {
                                                ErrorDesc = dst.Tables[0].Rows[0][0].ToString() + " | " + dst.Tables[0].Rows[0][1].ToString()
                                            }
                                        };*/
                    SyncWrapperObj.LstSyncRoomDetails = new();//new List<SyncRoomDetails>{ new SyncRoomDetails() };
                }
            }

            /* if (dst.Tables[2].Rows.Count > 0)
             {
                 if (dst.Tables[2].Rows[0][0].ToString() == "0")
                 {
                     SyncWrapperObj.LstSyncMenu = new();
                     SyncWrapperObj.LstSyncMenu = GetSyncMenu(dst.Tables[2]);
                 }
                 else
                 {
                     SyncWrapperObj.LstSyncMenu = new List<Menu> { new Menu { ErrorDesc = dst.Tables[2].Rows[0][0].ToString() + "|" + dst.Tables[2].Rows[0][1].ToString() } };
                 }
             }

             if (dst.Tables[3].Rows.Count > 0)
             {
                 if (dst.Tables[3].Rows[0][0].ToString() == "0")
                 {
                     SyncWrapperObj.LstSyncBarModel = new();
                     SyncWrapperObj.LstSyncBarModel = GetSyncBarModel(dst.Tables[3]);
                 }
                 else
                 {
                     SyncWrapperObj.LstSyncBarModel = new List<BarModel> { new BarModel { ErrorDesc = dst.Tables[3].Rows[0][0].ToString() + "|" + dst.Tables[3].Rows[0][1].ToString() } };
                 }
             }*/

            if (dst.Tables[2].Rows.Count > 0)
            {
                if (dst.Tables[2].Rows[0][0].ToString() == "0")
                {
                    SyncWrapperObj.LstSyncProduct = new();
                    SyncWrapperObj.LstSyncProduct = GetSyncProduct(dst.Tables[2]);
                }
                else
                {
                    // SyncWrapperObj.LstSyncProduct = new List<Product> { new Product { ErrorDesc = dst.Tables[2].Rows[0][0].ToString() + "|" + dst.Tables[2].Rows[0][1].ToString() } };
                    SyncWrapperObj.LstSyncProduct = new();//new List<Product> { new Product() };

                }
            }





            if (dst.Tables[3].Rows.Count > 0)
            {
                if (dst.Tables[3].Rows[0][0].ToString() == "0")
                {
                    SyncWrapperObj.LstSyncBarMenuDtls = new();
                    SyncWrapperObj.LstSyncBarMenuDtls = GetSyncBarMenu_new(dst.Tables[3]);
                }
                else
                {
                    //SyncWrapperObj.LstSyncBarMenuDtls = new List<BarMenu> { new BarMenu { ErrorDesc = dst.Tables[3].Rows[0][0].ToString() + "|" + dst.Tables[3].Rows[0][1].ToString() } };
                    SyncWrapperObj.LstSyncBarMenuDtls = new(); //new List<BarMenu> { new BarMenu () };

                }
            }


            if (dst.Tables[4].Rows.Count > 0)
            {
                if (dst.Tables[4].Rows[0][0].ToString() == "0")
                {
                    SyncWrapperObj.LstSyncRmSt = new();
                    SyncWrapperObj.LstSyncRmSt = GetSyncRoomSet(dst.Tables[4]);

                }
                else
                {
                    //SyncWrapperObj.LstSyncRmSt = new List<RoomSet> { new RoomSet { ErrorDesc = dst.Tables[4].Rows[0][0].ToString() + "|" + dst.Tables[4].Rows[0][1].ToString() } };
                    SyncWrapperObj.LstSyncRmSt = new(); //new List<RoomSet> { new RoomSet() };

                }
            }

            if (dst.Tables[5].Rows.Count > 0)
            {
                if (dst.Tables[5].Rows[0][0].ToString() == "0")
                {
                    SyncWrapperObj.LstSyncRmStRm = new();
                    SyncWrapperObj.LstSyncRmStRm = GetSyncRoomSetRm(dst.Tables[5]);
                }
                else
                {
                    //SyncWrapperObj.LstSyncRmStRm = new List<RoomSetRm> { new RoomSetRm { ErrorDesc = dst.Tables[5].Rows[0][0].ToString() + "|" + dst.Tables[5].Rows[0][1].ToString() } };
                    SyncWrapperObj.LstSyncRmStRm = new();//new List<RoomSetRm> { new RoomSetRm ()};

                }
            }

            if (dst.Tables[6].Rows.Count > 0)
            {
                if (dst.Tables[6].Rows[0][0].ToString() == "0")
                {
                    SyncWrapperObj.LstSyncRefill = new();
                    SyncWrapperObj.LstSyncRefill = GetSyncRefill(dst.Tables[6]);
                }
                else
                {
                    //SyncWrapperObj.LstSyncRefill = new List<Refill> { new Refill { ErrorDesc = dst.Tables[6].Rows[0][0].ToString() + "|" + dst.Tables[6].Rows[0][1].ToString() } };
                    SyncWrapperObj.LstSyncRefill = new();//new List<Refill> { new Refill() };

                }
            }
            if (dst.Tables[7].Rows.Count > 0)
            {
                if (dst.Tables[7].Rows[0][0].ToString() == "0")
                {
                    SyncWrapperObj.LstSyncRefillroom = new();
                    SyncWrapperObj.LstSyncRefillroom = GetSyncRefillroom(dst.Tables[7]);
                }
                else
                {
                    //SyncWrapperObj.LstSyncRefillroom = new List<Refillroom> { new Refillroom { ErrorDesc = dst.Tables[7].Rows[0][0].ToString() + "|" + dst.Tables[7].Rows[0][1].ToString() } };
                    SyncWrapperObj.LstSyncRefillroom = new();//new List<Refillroom> { new Refillroom () };

                }
            }

            if (dst.Tables[8].Rows.Count > 0)
            {
                if (dst.Tables[8].Rows[0][0].ToString() == "0")
                {
                    SyncWrapperObj.LstSyncBrLc = new();
                    SyncWrapperObj.LstSyncBrLc = GetSyncBarLocation(dst);
                }
                else
                {
                    SyncWrapperObj.LstSyncBrLc = new();//new List<BarLocation> { new BarLocation { ErrorDesc = dst.Tables[8].Rows[0][0].ToString() + "|" + dst.Tables[8].Rows[0][1].ToString() } };
                }
            }

            if (dst.Tables[9].Rows.Count > 0)
            {
                if (dst.Tables[9].Rows[0][0].ToString() == "0")
                {
                    SyncWrapperObj.LstSyncPrdInfInBr = new();
                    SyncWrapperObj.LstSyncPrdInfInBr = GetSyncPrdInfoInBr(dst);
                }
                else
                {
                    SyncWrapperObj.LstSyncPrdInfInBr = new();//new List<BarLocation> { new BarLocation { ErrorDesc = dst.Tables[8].Rows[0][0].ToString() + "|" + dst.Tables[8].Rows[0][1].ToString() } };
                }
            }

            if (dst.Tables[10].Rows.Count > 0)
            {
                if (dst.Tables[10].Rows[0][0].ToString() == "0")
                {
                    SyncWrapperObj.LstRoomBarInventory = new();
                    SyncWrapperObj.LstRoomBarInventory = GetSyncRoomBarInventory(dst);
                }
                else
                {
                    SyncWrapperObj.LstRoomBarInventory = new();
                }
            }

            if (dst.Tables[11].Rows.Count > 0)
            {
                if (dst.Tables[11].Rows[0][0].ToString() == "0")
                {
                    SyncWrapperObj.LstSyncAddress = new();
                    SyncWrapperObj.LstSyncAddress = (from dr in dst.Tables[11].AsEnumerable()
                                                     select new Addresses
                                                     {
                                                         ADRID = helper_repository.CheckForDBNull(dr["ADRID"]) ? Convert.ToInt32(dr["ADRID"]) : 0,
                                                         ADR_HtlName = helper_repository.CheckForDBNull(dr["ADR_HtlName"]) ? Convert.ToString(dr["ADR_HtlName"]) : "",
                                                         NetworkType = helper_repository.CheckForDBNull(dr["NetworkType"]) ? Convert.ToByte(dr["NetworkType"]) : (byte)0,//Smr - 02/17/2026 - Added this to pass in SYNC to HHU

                                                     }).ToList();
                }
                else
                {
                    SyncWrapperObj.LstRoomBarInventory = new();
                }
            }

            SyncWrapperObj.ErrorDesc = "0|Success";
            return SyncWrapperObj;
        }

        /// <summary>
        /// ADH - 05/17/2024 - Insert to UserLog table for HHULastLogin,Inactivity
        /// ADH - 05/21/2024 - Created the new sp for User HHU Log instead of using same User Log Save Sp
        /// ADH - 11/12/2024 - inactivity status was not saving thats added condition if hhu last login date is greater than or equal to 30 then insert inactive status as 2 else 1
        /// SMR - 05/08/2025 - added log to print when the method is called from sync and contains a unique callerId to track the calling sequence because this is an async call from controller 
        /// </summary>
        /// <param name="LstUsrLog"></param>
        /// <returns></returns>
        public Comretvalues HHUUserLog_Insert(List<SyncUser> LstUsrLog, string? callerId)
        {
            Comretvalues cmrt = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1;
            S5NTPDBMngt db1 = new(_appDflts);
            string[] arrstrbuld;
            string[] arrspname;
            MySqlCommand[] arrtcmddb;
            int intCount = 0;

            try
            {
                if (callerId != null)
                    helper_repository.WriteToFile($"Date: {DateTime.Now}\r\nUser Log data save method HHUUserLog_Insert called for {callerId}", _appDflts.POSTDATAPATH, _appDflts.LOGFILESIZEMB);
                dictionputassvar.Add("intUserID", (int)DataTypeId.Int);
                dictionputassvar.Add("varUserLogBrowser", (int)DataTypeId.VarChar);
                dictionputassvar.Add("dt_UserLog_HHU_LstLgn", (int)DataTypeId.DateTime);
                dictionputassvar.Add("tyint_UserLog_HHU_InActivity", (int)DataTypeId.TinyInt);

                arrstrbuld = new string[LstUsrLog.Count];
                arrspname = new string[LstUsrLog.Count];
                arrtcmddb = new MySqlCommand[LstUsrLog.Count];

                foreach (SyncUser usr in LstUsrLog)
                {

                    strbuild.Append("1" + helper_repository.colsep + usr.UserID + helper_repository.colsep);
                    strbuild.Append("2" + helper_repository.colsep + "HHU" + helper_repository.colsep);
                    strbuild.Append("3" + helper_repository.colsep + usr.UserLog_HHU_LstLgn + helper_repository.colsep);
                    strbuild.Append("4" + helper_repository.colsep + ((DateTime.Now - usr.UserLog_HHU_LstLgn).TotalDays >= 30 ? 2 : 1));

                    cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                    arrstrbuld[intCount] = strbuild.ToString();
                    arrtcmddb[intCount] = cmddb;
                    arrspname[intCount] = "S5NTP.UsrHhuLog_Save";

                    strbuild = new StringBuilder();
                    cmddb = new MySqlCommand();
                    intCount++;
                }
                dst1 = db1.DBTransact(arrspname, arrstrbuld, arrtcmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

                if (dst1.Tables.Count > 0)
                {
                    cmrt.Comm_ErrorDesc = dst1.Tables[(dst1.Tables.Count) - 1].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString();
                }
                else
                    cmrt.Comm_ErrorDesc = "-1|Failed";
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- HHUUserLog_Insert", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- HHUUserLog_Insert" };
            }
            return cmrt;

        }


        /// <summary>
        /// Madhu - 13/Oct/2025 - Get details from hhulogger table
        /// </summary>
        /// <returns>List<HHULogger></returns>
        public List<HHULogger> GetHhuLoggerDetails()
        {
            List<HHULogger> LsthHuLggr = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            try
            {

                dst1 = db1.DBTransact("S5NTP.GetHHULogger", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        LsthHuLggr = GetHhuLoggerDt(dst1);
                    }
                    else
                    {
                        LsthHuLggr = new List<HHULogger> { new HHULogger { ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() } };
                    }
                }
                else
                {
                    LsthHuLggr = new List<HHULogger> { new HHULogger { ErrorDesc = "-1|Failed" } };
                }
            }
            catch (Exception execp)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(execp, "Internal Server Error - GetHhuLoggerDetails", this.GetType().Name);
                LsthHuLggr = new List<HHULogger> { new HHULogger { ErrorDesc = "-1 | Internal Server Error - GetHhuLoggerDetails" } };
            }

            return LsthHuLggr;
        }


        /// <summary>
        /// Madhu - 13/Oct/2025 - Bind the data received from hhulogger table
        /// SMR - 11/28/2025 - MS-1235 Sync reconciliation - Added the list conversion from JSON for refilladapter to process it
        /// SMR -   12/17/2025 - MS-1235 Sync reconciliation - Added the HHULgrID, HHULgr_InsertTime - as during update both the values where passing default values resulting fail update
        /// </summary>
        /// <returns>List<HHULogger></returns>
        private List<HHULogger> GetHhuLoggerDt(DataSet dst1)
        {
            List<HHULogger> LsthHuLggr = new();
            DataTable dt = dst1.Tables[0];
            LsthHuLggr = (from r in dt.AsEnumerable()
                        select new HHULogger
                        {
                            HHULgr_CallerID = helper_repository.CheckForDBNull(r["HHULgr_CallerID"]) ? Convert.ToString(r["HHULgr_CallerID"]) : "",
                            HHULgr_RflJSON = helper_repository.CheckForDBNull(r["HHULgr_RflJSON"]) ? Convert.ToString(r["HHULgr_RflJSON"]) : "",
                            //SMR - 11/28/2025 - MS-1235 Sync reconciliation - Added the list conversion from JSON for refilladapter to process it
                            HHULgr_RflEvnts = helper_repository.CheckForDBNull(r["HHULgr_RflJSON"]) ? 
                                JsonConvert.DeserializeObject<List<HhuEvents>>(Convert.ToString(r["HHULgr_RflJSON"]))
                            : null,
                            HHULgrID = helper_repository.CheckForDBNull(r["HHULgrID"]) ? Convert.ToInt32(r["HHULgrID"]) : 0,
                            HHULgr_InsertTime = helper_repository.CheckForDBNull(r["HHULgr_InsertTime"]) ? Convert.ToDateTime(r["HHULgr_InsertTime"]) : helper_repository.datetimedefault(),
                            ErrorDesc = "0|Success"
                        }).ToList();
            return LsthHuLggr;
        }





    }
}