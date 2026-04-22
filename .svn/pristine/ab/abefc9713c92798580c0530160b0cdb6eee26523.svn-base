using S5NTP.MySQLCmdPrms;
using System.Data;
using System.Text;
using S5NTP.DBManagement;
using MySql.Data.MySqlClient;
using S5NTP.ErrorPublisher;
using NTPS5.BsnsOps.Model;
using S5NTP.ResourcesBsnsOps;
namespace S5NTP.RoomsBsnsOps
{
    /// <summary>
    /// RD -- 03/03/2022 -- RoomsOps
    /// </summary>
    /// <param name="LstRmst">List<RoomSet></param>
    /// <returns>
    /// GetRoomSet returns list of all Room sets with the Rooms underneath them or failure message on no records
    /// </returns>
    public partial class RoomsOps : MySQLCmdRet
    {
       
        public List<RoomSet> GetRoomSet(List<RoomSet> LstRmstobj)
        {
         //   List<RoomSet> LstRmst = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            string strroomsetdata = string.Empty;
            try
            {
                dictionputassvar.Add("varroomsetdata", (int)DataTypeId.VarChar);
                dictionputassvar.Add("intnuofcols", (int)DataTypeId.Int);
                dictionputassvar.Add("intnuofrows", (int)DataTypeId.Int);
                dictionputassvar.Add("introomstgtflg", (int)DataTypeId.Int);

                foreach (RoomSet singrmset in LstRmstobj)
                {
                    if (strroomsetdata != "" )
                        strroomsetdata = strroomsetdata + singrmset.RoomSetID.ToString() + helper_repository.Rowsep;
                    else
                        strroomsetdata = singrmset.RoomSetID.ToString() + helper_repository.Rowsep;

                }
                strbuild.Append("1" + helper_repository.colsep + strroomsetdata + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + "1" + helper_repository.colsep);
                strbuild.Append("3" + helper_repository.colsep + LstRmstobj.Count().ToString() + helper_repository.colsep);
                strbuild.Append("4" + helper_repository.colsep + LstRmstobj[0].RoomsetGtflg.ToString());

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.GetRoomset", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        LstRmstobj = new List<RoomSet>();
                        LstRmstobj = GetRoomSetdtls(dst1);
                        
                        //LstRmstobj.Sort();
                    }
                    else
                    {
                        LstRmstobj = new List<RoomSet>
                                        { new() {
                                                ErrorDesc = "-1|No data found"
                                            }
                                        };
                    }
                }
                else
                {
                    LstRmstobj = new List<RoomSet>
                    {
                        new() { ErrorDesc = "-1|No data found" }
                    };
                }
            }
            catch (Exception x)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new DataSet();
                dstDB = ErrorPublish.ErrorPublish(x, helper_repository.strinternalerror + "- GetRoomSet", this.GetType().Name);
                LstRmstobj = new List<RoomSet>
                                {
                                    new RoomSet { ErrorDesc = helper_repository.strinternalerror +  "- GetRoomSet" }
                                };
            }
            return LstRmstobj;
        }

        /// <summary>
        /// RD -- 03/03/2022 -- GetRoomSetdtls
        /// KRTK - 02/25/2024 - Changed method name in Catch block error desc
        /// KRTK - 02/26/2024 - [MS-939] - Modified code to deal existing roomset in the list to avoid duplication of roomset
        /// </summary>
        /// <param name="dst1">DataSet</param>
        /// <returns>
        /// List<RoomSet> returns list of all Room sets with the Rooms underneath them or failure message on no records
        /// </returns>
        private List<RoomSet> GetRoomSetdtls(DataSet dst1)
        {
            List<RoomSet> lstrmsetobj = new();
            RoomSet rsmsetobj = new();
            List<RoomSetRm> lstrmsetrmobj = new(); 
            RoomSetRm rsmsetrmobj = new();
            int intcurrmsetid = 0;
            bool existing = false;
            try
            {
                for(int i = 0; i < dst1.Tables[0].Rows.Count; i++)
                {
                    int RoomSetID = int.Parse(dst1.Tables[0].Rows[i]["RoomSetID"].ToString());
                    if(intcurrmsetid != RoomSetID)
                    {
                        // KRTK - 06/26/2025 - Added to pick the roomset from the list if it already exists
                        if (!existing && lstrmsetobj.Any(w => w.RoomSetID == RoomSetID))
                        {
                            if (intcurrmsetid != 0)
                            {
                                rsmsetobj.LstRmSetRm = lstrmsetrmobj;
                                lstrmsetobj.Add(rsmsetobj);
                            }
                            rsmsetobj = lstrmsetobj.Where(w => w.RoomSetID == RoomSetID).FirstOrDefault();
                            intcurrmsetid = rsmsetobj.RoomSetID;
                            lstrmsetrmobj = rsmsetobj.LstRmSetRm;
                            existing = true;
                        }
                        else
                        {
                            if (intcurrmsetid != 0)
                            {
                                rsmsetobj.LstRmSetRm = lstrmsetrmobj;
                                lstrmsetobj.Add(rsmsetobj);
                            }
                            rsmsetobj = new();
                            rsmsetobj.RoomSetID = RoomSetID;
                            rsmsetobj.RoomSet_Name = helper_repository.CheckForDBNull(dst1.Tables[0].Rows[i]["RoomSet_Name"]) ? dst1.Tables[0].Rows[i]["RoomSet_Name"].ToString() : "";
                            intcurrmsetid = rsmsetobj.RoomSetID;
                            lstrmsetrmobj = new();
                            existing = false;
                        }
                    }
                    rsmsetrmobj = new();
                    rsmsetrmobj.RoomId = int.Parse(dst1.Tables[0].Rows[i]["RoomID"].ToString());
                    rsmsetrmobj.RoomNumber = dst1.Tables[0].Rows[i]["Room_Number"].ToString();
                    rsmsetrmobj.RmNoofBar = int.Parse(dst1.Tables[0].Rows[i]["Room_NoOfBar"].ToString());
                    //SMR - 01/09/2025 - Added room pms status to the resultset to avoid multiple DB calls below to fetch the same per record and reduce the api response time
                    rsmsetrmobj.RoomSts = int.Parse(dst1.Tables[0].Rows[i]["PMSSTS"].ToString());

                    //get room PMS status for bar commands - SMR - 06/09/2022
                    //Start
                    //if(rsmsetrmobj.RoomId!= 0)
                    //{
                    //   // Room rmObj = new Room { RoomId = rsmsetrmobj.RoomId }; - GP
                    //    Room_new rmObj = new Room_new { RoomId = rsmsetrmobj.RoomId };

                    //    //rmObj = GetIndividualRoomDtls(rmObj); - GP
                    //    rmObj = GetIndividualRoomDtls_new(rmObj);
                    //    if (!rmObj.ErrorDesc.Contains("-1"))
                    //    {
                    //        if (rmObj.PmsInfo != null)
                    //            rsmsetrmobj.RoomSts = Convert.ToInt32( rmObj.PmsInfo.RmPms_Sts);
                    //    }

                    //}
                    //End
                    lstrmsetrmobj.Add(rsmsetrmobj);
                    if (dst1.Tables[0].Rows.Count - 1 == i)
                    {
                        // KRTK - 06/26/2025 - Added to update the rooms list if the roomset already exists in the list
                        if (!existing)
                        {
                            lstrmsetobj.Add(rsmsetobj);
                            rsmsetobj.LstRmSetRm = lstrmsetrmobj;
                        }
                    }
                }
                if(lstrmsetobj.Count > 0)
                    lstrmsetobj.FirstOrDefault().ErrorDesc = "0|Success";
            }
            catch (Exception x)
            {
                S5NTP.ErrorPublisher.S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new DataSet();
                dstDB = ErrorPublish.ErrorPublish(x, helper_repository.strinternalerror + " - GetRoomSetdtls", this.GetType().Name);
                lstrmsetobj = new List<RoomSet>
                                {
                                    new RoomSet { ErrorDesc = helper_repository.strinternalerror +  "- GetRoomSetdtls" }
                                };

            }
            return lstrmsetobj;
        }
        /// <summary>
        /// RD -- 04/03/2022 -- GetRoomSetdtls
        /// </summary>
        /// <param name="Rmstobj">RoomSet</param>
        ///  /// Rmstobj.RoomsetSvflg= 2 for update and Rmstobj.RoomsetSvflg = 1 insert
        /// <returns>
        /// Comretvalues returns Save sucess or failure message 
        /// </returns>
        public Comretvalues RoomSetdtlsSave(RoomSet Rmstobj)
        {
            MySqlCommand cmddb = new MySqlCommand();
            Dictionary<string, int> dictionputassvar = new Dictionary<string, int>();
            StringBuilder strbuild = new StringBuilder();
            DataSet dst1 = new DataSet();
            S5NTPDBMngt db1 = new(_appDflts);
            string[] arrstrbuld;
            string[] arrspname;
            MySqlCommand[] arrtcmddb;
            int intCount = 0;            
            Comretvalues cmret = new Comretvalues();
            try
            {
                Rmstobj.RoomSetID = GetRoomSetSave(Rmstobj.RoomSet_Name, Rmstobj.RoomSetID);

                if (Rmstobj.RoomSetID == -3)
                {
                    cmret.Comm_ErrorDesc = "-1 | Duplicate Room Set Name ";
                    return cmret;
                }

                if (Rmstobj.RoomSetID > 0)
                {
                    if (Rmstobj.RoomsetSvflg == 2)
                        cmret = DelRoomSetSave(Rmstobj.RoomSetID, Rmstobj.RoomsetSvflg);

                    if (Rmstobj.RoomsetSvflg == 1 || (cmret != null && cmret.Comm_ErrorDesc.Contains("-1") == false))
                    {

                        dictionputassvar.Add("@intRoomID", (int)DataTypeId.Int);
                        dictionputassvar.Add("@intRoomSetID", (int)DataTypeId.Int);

                        List<string> strlistholder = new List<string>();

                        arrstrbuld = new string[Rmstobj.LstRmSetRm.Count];
                        arrspname = new string[Rmstobj.LstRmSetRm.Count];
                        arrtcmddb = new MySqlCommand[Rmstobj.LstRmSetRm.Count];

                        foreach (RoomSetRm singrmsetrmobj in Rmstobj.LstRmSetRm)
                        {
                            strbuild.Append("1" + helper_repository.colsep + singrmsetrmobj.RoomId + helper_repository.colsep);
                            strbuild.Append("2" + helper_repository.colsep + Rmstobj.RoomSetID);

                            cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                            arrstrbuld[intCount] = strbuild.ToString();
                            arrtcmddb[intCount] = cmddb;
                            arrspname[intCount] = "S5NTP.roomsetrm_Ins";

                            strbuild = new StringBuilder();
                            cmddb = new MySqlCommand();

                            intCount++;
                        }

                        dst1 = db1.DBTransact(arrspname, arrstrbuld, arrtcmddb, S5NTPDBMngt.IsnLevel.ReadCommited);

                        if (dst1.Tables[0].Rows.Count > 0)
                        {
                            if (dst1.Tables[0].Rows[0][0].ToString() != "-1")
                            {
                                cmret.Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString();
                            }
                            else
                            {
                                cmret.Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString(); ;
                            }
                        }
                        else
                        {
                            //cmret.Comm_ErrorDesc = helper_repository.strinternalerror + "| RoomSetdtls Save Failed";
                            cmret.Comm_ErrorDesc = helper_repository.strinternalerror + "| Save Failed";
                        }
                    }
                    else
                        cmret.Comm_ErrorDesc = helper_repository.strinternalerror + "| Save Failed ";
                    //cmret.Comm_ErrorDesc = helper_repository.strinternalerror + "| RoomSetdtls (Delete) Save Failed ";
                }
                else
                    cmret.Comm_ErrorDesc = helper_repository.strinternalerror + "| Save Failed ";
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new DataSet();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- RoomSetdtlsSave", this.GetType().Name);

                cmret.Comm_ErrorDesc = helper_repository.strinternalerror + "|RoomSetdtlsSave Save Failed";
            }

            return cmret;
        }

        /// <summary>
        /// RD -- 04/03/2022 -- GetRoomSetSave
        /// </summary>
        /// <param name="strRoomSetNm,intRoomSetID">string,int</param>
        /// <returns>
        /// GetRoomSetSave or failure message on no records
        /// </returns>
        private int GetRoomSetSave(string strRoomSetNm,int intRoomSetID)
        {
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            string strroomsetdata = string.Empty;
            int intRoomSetId = 0;
            try
            {
                dictionputassvar.Add("varroomstnm", (int)DataTypeId.VarChar);
                dictionputassvar.Add("intRoomSetID", (int)DataTypeId.VarChar);

                strbuild.Append("1" + helper_repository.colsep + strRoomSetNm + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + intRoomSetID);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.roomset_Save", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() != "-1")
                    {
                        intRoomSetId = int.Parse(dst1.Tables[0].Rows[0][0].ToString()) ;
                    }                    
                }                
            }
            catch (Exception x)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new DataSet();
                dstDB = ErrorPublish.ErrorPublish(x, helper_repository.strinternalerror + "- GetRoomSetSave", this.GetType().Name);                
            }
            return intRoomSetId;
        }


        /// <summary>
        /// RD -- 04/03/2022 -- DelRoomSetSave
        /// 
        /// </summary>
        /// <param name="strRoomSetNm,intRoomSetSvFlg">string,int</param>
        /// intRoomSetSvFlg = 0 for delet of Roomset name and Roomset rm 
        /// <returns>
        /// Comretvalues Delete conformation or failure message 
        /// </returns>
        public Comretvalues DelRoomSetSave(int intRoomSetID, int intRoomSetSvFlg)
        {
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            string strroomsetdata = string.Empty;
            Comretvalues cmret = new Comretvalues();
            int intRoomSetId = 0;
            try
            {
                dictionputassvar.Add("intRoomSetID", (int)DataTypeId.Int);
                dictionputassvar.Add("tyintRoomSetdlFlg", (int)DataTypeId.TinyInt);
                
                strbuild.Append("1" + helper_repository.colsep + intRoomSetID + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + intRoomSetSvFlg);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.roomsetrm_Del", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() != "-1")
                    {
                        cmret.Comm_ErrorDesc = "0|" + dst1.Tables[0].Rows[0][1].ToString();
                    }
                    else
                    {
                        cmret.Comm_ErrorDesc = helper_repository.strinternalerror + "|" + dst1.Tables[0].Rows[0][1].ToString(); ;
                    }
                }
                else
                {
                    cmret.Comm_ErrorDesc = helper_repository.strinternalerror + "| RoomSetdtls Save Failed";
                }
            }
            catch (Exception x)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new DataSet();
                dstDB = ErrorPublish.ErrorPublish(x, helper_repository.strinternalerror + "- GetRoomSetSave", this.GetType().Name);

                cmret.Comm_ErrorDesc = helper_repository.strinternalerror + "|RoomSetdtlsSave Save Failed";
            }
            return cmret;
        }
    }
}
