
using MySql.Data.MySqlClient;
using Newtonsoft.Json;
using NTPS5.BsnsOps.Model;
using NTPS5.BsnsOps.Model.Events;
using S5NTP.DBManagement;
using S5NTP.ErrorPublisher;
using S5NTP.MySQLCmdPrms;
using S5NTP.ResourcesBsnsOps;
using System.Data;
using System.Text;


namespace BarModelBsnsOps
{
    public class BarModelOps : MySQLCmdRet
    {
        private ApplicationDefaults _appDflts;
        private int TempSensorVal = 0;
        public BarModelOps(ApplicationDefaults applicationDefaults)
        {
            _appDflts = applicationDefaults;
        }

        /// <summary>
        /// RD -- 02/27/2022 -- Save Bar Model
        /// </summary>
        /// <param name="BarModel">int</param>
        /// <returns>
        /// Gets the object required for parameter objSpparam.
        /// Comm ret object with success or failure message
        /// </returns>
        public Comretvalues SaveBarmodel(BarModel barmdl)
        {
            Comretvalues comret = new Comretvalues();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            BarModelStruc brmdlstrc;
            int intnuofrows = 0;
            string strDescnfgID = string.Empty;
            object[] objSpparam = new object[2];
            try
            {
                string stjson2 = JsonConvert.SerializeObject(barmdl.BarModel_Model);

                objSpparam = BldDscphycnfgdtls(JsonConvert.DeserializeObject<BarModelStruc>(stjson2));


                dictionputassvar.Add("int_BarModelID", (int)DataTypeId.Int);
                dictionputassvar.Add("var_BarModel_FmlyNm", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_BarModel_Name", (int)DataTypeId.VarChar);
                dictionputassvar.Add("var_BarModel_ChlrTyp", (int)DataTypeId.VarChar);
                dictionputassvar.Add("json_BarModel", (int)DataTypeId.Json);
                dictionputassvar.Add("varDescnfgID", (int)DataTypeId.VarChar);
                dictionputassvar.Add("intnuofrows", (int)DataTypeId.Int);

                strbuild.Append("1" + helper_repository.colsep + barmdl.BarModelID + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + barmdl.BarModel_FmlyNm + helper_repository.colsep);
                strbuild.Append("3" + helper_repository.colsep + barmdl.BarModel_Name + helper_repository.colsep);
                strbuild.Append("4" + helper_repository.colsep + barmdl.BarModel_ChlrTyp + helper_repository.colsep);
                strbuild.Append("5" + helper_repository.colsep + stjson2 + helper_repository.colsep);
                strbuild.Append("6" + helper_repository.colsep + objSpparam[0] + helper_repository.colsep);
                strbuild.Append("7" + helper_repository.colsep + objSpparam[1]);



                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.Barmodel_Save", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
                if (dst1.Tables[0].Rows.Count > 0)
                {

                    comret.Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString();
                }
                else
                {
                    comret.Comm_ErrorDesc = helper_repository.strinternalerror;
                }
            }
            catch (Exception x)
            {
                S5NTP.ErrorPublisher.S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new DataSet();
                dstDB = ErrorPublish.ErrorPublish(x, helper_repository.strinternalerror + " - SaveBarmodel", this.GetType().Name);
                comret = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- SaveBarmodel()" };

            }

            return comret;
        }

        /// <summary>
        /// RD -- 02/27/2022 -- GetBarmodel
        /// </summary>
        /// <param name="barmdl">BarModel</param>
        /// <returns>
        /// List<BarModel> returns list of bar model records or failure message
        /// </returns>
        public List<BarModel> GetBarmodel(BarModel barmdl)
        {
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            List<BarModel> lstbrmdlobj = new List<BarModel>();
            BarModel SingbrmdlObj;
            bool blncalflr = false;
            try
            {

                dictionputassvar.Add("int_BarModelID", (int)DataTypeId.Int);

                strbuild.Append("1" + helper_repository.colsep + barmdl.BarModelID);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.GetBarModules", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        lstbrmdlobj = GetBarmodeldtls(dst1);
                    }
                    else
                        blncalflr = true;
                }
                else
                    blncalflr = true;

                if (blncalflr == true)
                {
                    SingbrmdlObj = new BarModel();
                    SingbrmdlObj.ErrorDesc = helper_repository.strinternalerror;
                    lstbrmdlobj.Add(SingbrmdlObj);
                }
            }
            catch (Exception x)
            {
                S5NTP.ErrorPublisher.S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new DataSet();
                dstDB = ErrorPublish.ErrorPublish(x, helper_repository.strinternalerror + " - GetBarmodel", this.GetType().Name);
                barmdl.ErrorDesc = helper_repository.strinternalerror + " - BarModelGt()";
                lstbrmdlobj.Add(barmdl);


            }

            return lstbrmdlobj;
        }
        /// <summary>
        /// RD -- 02/27/2022 -- GetBarmodelLkup
        /// </summary>
        /// <param name=""></param>
        /// <returns>
        /// BarModelLkup returns list of all lookups that form a bar model structure or failure message on no records
        /// </returns>
        public BarModelLkup GetBarmodelLkup()
        {
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            BarModelLkup brmdllkupobj = new BarModelLkup();

            bool blncalflr = false;
            try
            {

                dst1 = db1.DBTransact("S5NTP.GetBarModelLkup", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        // var user = JsonConvert.DeserializeObject<BarModelStruc>(dst1.Tables[0].Rows[0][3].ToString());
                        brmdllkupobj = GetBarmodellkupdtls(dst1);
                    }
                    else
                        blncalflr = true;
                }
                else
                    blncalflr = true;
                if (blncalflr == true)
                {
                    brmdllkupobj.ErrorDesc = helper_repository.strinternalerror;
                }
            }
            catch (Exception x)
            {
                S5NTP.ErrorPublisher.S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new DataSet();
                dstDB = ErrorPublish.ErrorPublish(x, helper_repository.strinternalerror + " - GetBarmodelLkup", this.GetType().Name);
                brmdllkupobj.ErrorDesc = helper_repository.strinternalerror + " - GetBarmodelLkup()";

            }

            return brmdllkupobj;
        }
        /// <summary>
        /// RD -- 02/27/2022 -- GetBarmodeldtls
        /// </summary>
        /// <param name="dst1">DataSet</param>
        /// <returns>
        /// GetBarmodeldtls returns list of all bar models or failure message on no records
        /// </returns>
        private List<BarModel> GetBarmodeldtls(DataSet dst1)
        {
            List<BarModel> lstbrmdlobj = new List<BarModel>();
            try
            {
                lstbrmdlobj = (from rw in dst1.Tables[0].AsEnumerable()
                               select new BarModel()
                               {
                                   BarModelID = Convert.ToInt32(rw["BarModelID"]),
                                   BarModel_FmlyNm = Convert.ToString(rw["BarModel_FmlyNm"]),
                                   BarModel_Name = Convert.ToString(rw["BarModel_Name"]),
                                   BarModel_ChlrTyp = Convert.ToString(rw["BarModel_ChlrTyp"]),
                                   BarModel_Model = JsonConvert.DeserializeObject<BarModelStruc>(dst1.Tables[0].Rows[0][3].ToString()),
                               }).ToList();
            }
            catch (Exception x)
            {
                S5NTP.ErrorPublisher.S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new DataSet();
                dstDB = ErrorPublish.ErrorPublish(x, helper_repository.strinternalerror + " - GetBarmodeldtls", this.GetType().Name);
                lstbrmdlobj = new List<BarModel> { new BarModel { ErrorDesc = helper_repository.strinternalerror + "- GetBarmodeldtls()" } };

            }
            return lstbrmdlobj;
        }
        /// <summary>
        /// RD -- 04/24/2022 -- GetBarmodeldtls
        /// </summary>
        /// <param1 name="dst1">DataSet</param1>
        /// <param2 name="strbrslrstrc">string</param2>
        /// <returns>
        /// GetBarmodeldtls overloaded method returns list of bar models or failure message on no records
        /// This method gets the list Bar Model Id's and Bar Model Name. 
        /// </returns>
        private List<BarModel> GetBarmodeldtls(DataSet dst1, string strbrslrstrc)
        {
            List<BarModel> lstbrmdlobj = new List<BarModel>();
            try
            {
                lstbrmdlobj = (from rw in dst1.Tables[0].AsEnumerable()
                               select new BarModel()
                               {
                                   BarModelID = Convert.ToInt32(rw["BarModelID"]),
                                   BarModel_Name = Convert.ToString(rw["BarModel_Name"]),
                               }).ToList();
            }
            catch (Exception x)
            {
                S5NTP.ErrorPublisher.S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new DataSet();
                dstDB = ErrorPublish.ErrorPublish(x, helper_repository.strinternalerror + " - GetBarmodeldtls", this.GetType().Name);
                lstbrmdlobj = new List<BarModel> { new BarModel { ErrorDesc = helper_repository.strinternalerror + "- GetBarmodeldtls()" } };

            }
            return lstbrmdlobj;
        }
        /// <summary>
        /// RD -- 02/27/2022 -- GetBarmodellkupdtls
        /// </summary>
        /// <param name="dst1">DataSet</param>
        /// <returns>
        /// BarModelLkup returns list of all lookups contained in BarModelLkup or failure message on no records
        /// </returns>
        private BarModelLkup GetBarmodellkupdtls(DataSet dst1)
        {
            BarModelLkup brmdllkupobj = new BarModelLkup();
            List<Descriptnconfg> lstDescconfgobj = new List<Descriptnconfg>();
            List<essentlconfg> lstEssentlplgnobj = new List<essentlconfg>();
            List<Optinlplgn> lstOptinlplgnobj = new List<Optinlplgn>();
            List<Doorplgn> lstDoorplgnobj = new List<Doorplgn>();
            List<irshlfplgncnfg> lstirshlfplgnobj = new List<irshlfplgncnfg>();

            try
            {
                lstDescconfgobj = (from rw in dst1.Tables[0].AsEnumerable()
                                   select new Descriptnconfg()
                                   {
                                       DescnfgID = Convert.ToInt32(rw["DescnfgID"]),
                                       Descnfg_Desc = Convert.ToString(rw["Descnfg_Desc"]),
                                       Descnfg_Flag = Convert.ToString(rw["Descnfg_Flag"]),
                                   }).ToList();

                lstEssentlplgnobj = (from rw in dst1.Tables[1].AsEnumerable()
                                     select new essentlconfg()
                                     {
                                         EsscnfgID = Convert.ToInt32(rw["EsscnfgID"]),
                                         Esscnfg_EssplgnID = Convert.ToInt32(rw["EssplgnID"]),
                                         Esscnfg_Desc = Convert.ToString(rw["Esscnfg_Desc"]),
                                         EssplgnDesc = Convert.ToString(rw["EssplgnDesc"]),
                                         /*EssplgnID = Convert.ToInt32(rw["EssplgnID"]), */
                                     }).ToList();

                lstOptinlplgnobj = (from rw in dst1.Tables[2].AsEnumerable()
                                    select new Optinlplgn()
                                    {
                                        OptinlplgnID = Convert.ToInt32(rw["OptinlplgnID"]),
                                        OptinlplgnDesc = Convert.ToString(rw["OptinlplgnDesc"])
                                    }).ToList();


                lstDoorplgnobj = (from rw in dst1.Tables[3].AsEnumerable()
                                  select new Doorplgn()
                                  {
                                      DoorplgnID = Convert.ToInt32(rw["DoorplgnID"]),
                                      Doorplgn_Desc = Convert.ToString(rw["Doorplgn_Desc"]),
                                  }).ToList();

                lstirshlfplgnobj = (from rw in dst1.Tables[4].AsEnumerable()
                                    select new irshlfplgncnfg()
                                    {
                                        IrShelfPlgnConfgID = Convert.ToInt32(rw["IrShlfPlgnCnfgID"]),
                                        IrShelfPlgnConfg_Desc = Convert.ToString(rw["IrShlfPlgnCnfg_Desc"]),
                                    }).ToList();

                brmdllkupobj.LstDescconfg = lstDescconfgobj;
                brmdllkupobj.LstEssentlplgn = lstEssentlplgnobj;
                brmdllkupobj.LstOptinlplgn = lstOptinlplgnobj;
                brmdllkupobj.LstDoorplgn = lstDoorplgnobj;
                brmdllkupobj.Lstirshlfplgn = lstirshlfplgnobj;
            }
            catch (Exception x)
            {
                S5NTP.ErrorPublisher.S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new DataSet();
                dstDB = ErrorPublish.ErrorPublish(x, helper_repository.strinternalerror + " - GetBarmodellkupdtls", this.GetType().Name);
                brmdllkupobj.ErrorDesc = helper_repository.strinternalerror + " - GetBarmodellkupdtls()";

            }

            return brmdllkupobj;
        }

        /// <summary>
        /// RD -- 03/10/2022 -- GetBarmodelDescnfg
        /// </summary>
        /// <param name=""></param>
        /// <returns>
        /// List<Descriptnconfg> returns list of Description Config(lookup) that are part of a Bar Model or failure message on no records
        /// </returns>
        public List<Descriptnconfg> GetBarmodelDescnfg()
        {
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            List<Descriptnconfg> lstDescconfgobj = new List<Descriptnconfg>();
            Descriptnconfg descriptnconfgobj = new Descriptnconfg();

            bool blncalflr = false;
            try
            {
                dictionputassvar.Add("varDesc_Flg", (int)DataTypeId.VarChar);

                strbuild.Append("1" + helper_repository.colsep + "P");

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.GetBarMdlDscCnfg", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        lstDescconfgobj = (from rw in dst1.Tables[0].AsEnumerable()
                                           select new Descriptnconfg()
                                           {
                                               DescnfgID = Convert.ToInt32(rw["DescnfgID"]),
                                               Descnfg_Desc = Convert.ToString(rw["Descnfg_Desc"]),
                                               Descnfg_Flag = Convert.ToString(rw["Descnfg_Flag"]),
                                               Descnfg_Rows = Convert.ToInt32(rw["Descnfg_Rows"]),
                                               Descnfg_Cols = Convert.ToInt32(rw["Descnfg_Cols"]),
                                               Descnfg_DispNm = Convert.ToString(rw["Descnfg_DispNm"]),
                                           }).ToList();
                    }
                    else
                        blncalflr = true;
                }
                else
                    blncalflr = true;
                if (blncalflr == true)
                {
                    descriptnconfgobj.ErrorDesc = helper_repository.strinternalerror;
                    lstDescconfgobj.Add(descriptnconfgobj);
                }
            }
            catch (Exception x)
            {
                S5NTP.ErrorPublisher.S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new DataSet();
                dstDB = ErrorPublish.ErrorPublish(x, helper_repository.strinternalerror + " - GetBarmodelLkup", this.GetType().Name);
                lstDescconfgobj = new List<Descriptnconfg> { new Descriptnconfg { ErrorDesc = helper_repository.strinternalerror + "- GetBarmodelLkup()" } };

            }

            return lstDescconfgobj;
        }

        /// <summary>
        /// SMR - 08/06/2024 - pick all the IRSHELF logical plugin details for a model id
        /// </summary>
        /// <param name="barModelID"></param>
        /// <returns></returns>
        public List<BarModelLogicalPlugin> GetLogicalPluginDtls(int barModelID)
        {
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            List<BarModelLogicalPlugin> lstLogicalObj = new List<BarModelLogicalPlugin>();
            BarModelLogicalPlugin logicalObj = new BarModelLogicalPlugin();

            bool blncalflr = false;
            try
            {
                dictionputassvar.Add("int_BarModelId", (int)DataTypeId.Int);

                strbuild.Append("1" + helper_repository.colsep + barModelID);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.Get_LogicalPluginFrModelId", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        lstLogicalObj = (from rw in dst1.Tables[0].AsEnumerable()
                                           select new BarModelLogicalPlugin()
                                           {
                                               BarLogPlgnId = helper_repository.CheckForDBNull(rw["BarLogPlgnId"]) ? Convert.ToInt32(rw["BarLogPlgnId"]) : 0,
                                               BarModelID = helper_repository.CheckForDBNull(rw["BarLogPlgn_BarModelID"]) ? Convert.ToInt32(rw["BarLogPlgn_BarModelID"]) : 0,
                                               BarLogPlgn_DescnfgID = helper_repository.CheckForDBNull(rw["BarLogPlgn_DescnfgID"]) ? Convert.ToInt32(rw["BarLogPlgn_DescnfgID"]) : 0,
                                               BarLogPlgn_UnitIndex = helper_repository.CheckForDBNull(rw["BarLogPlgn_UnitIndex"]) ? Convert.ToInt32(rw["BarLogPlgn_UnitIndex"]) : 0,
                                               BarLogPlgn_PluginType = helper_repository.CheckForDBNull(rw["BarLogPlgn_PluginType"]) ? Convert.ToString(rw["BarLogPlgn_PluginType"]) : "",
                                               BarLogPlgn_Name = helper_repository.CheckForDBNull(rw["BarLogPlgn_Name"]) ? Convert.ToString(rw["BarLogPlgn_Name"]) : "",
                                               ErrorDesc = "0"
                                           }).ToList();
                    }
                    else
                        blncalflr = true;
                }
                else
                    blncalflr = true;
                if (blncalflr == true)
                {
                    logicalObj.ErrorDesc = helper_repository.strinternalerror;
                    lstLogicalObj.Add(logicalObj);
                }
            }
            catch (Exception x)
            {
                S5NTP.ErrorPublisher.S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new DataSet();
                dstDB = ErrorPublish.ErrorPublish(x, helper_repository.strinternalerror + " - GetBarmodelLkup", this.GetType().Name);
                lstLogicalObj = new List<BarModelLogicalPlugin> { new BarModelLogicalPlugin { ErrorDesc = helper_repository.strinternalerror + "- GetBarmodelLkup()" } };

            }

            return lstLogicalObj;
        }

        /// <summary>
        /// RD --  03/10/2022 -- GtNwBarmdlsensrstrc
        /// </summary>
        /// <param name=""></param>
        /// <returns>
        /// First the bar model data for the selected bar model is got.
        /// Second the description config of all bar model physical configuration items
        /// are got.
        /// Third, both the list objects are sent as input parameters to BldBarmodelsensrstrc. 
        /// The resoponse from this call is sent as return object BarModelMnuDef. 
        /// </returns>
        public BarModelMnuDef GtNwBarmdlsensrstrc(BarModel barmdl)
        {
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            List<BarModel> lstbrmdlobj = new List<BarModel>();
            List<Descriptnconfg> lstDescconfgobj = new List<Descriptnconfg>();
            BarModelMnuDef barmdlmnudefobj = new BarModelMnuDef();
            List<DescriptnPhyConfg> lstdescphycnobj = new List<DescriptnPhyConfg>();
            List<DescriptnLogConfg> lstdesclogcnobj = new List<DescriptnLogConfg>();
            List<BarLocation> lstlocation = new List<BarLocation>();
            try
            {
                lstbrmdlobj = GetBarmodel(barmdl);
                lstdesclogcnobj = lstbrmdlobj[0].BarModel_Model.LstDesclogconfg;
                lstDescconfgobj = GetBarmodelDescnfg();
                lstlocation = GtBarLctnData(new BarLocation { BarModelID = barmdl.BarModelID });

                lstdescphycnobj = lstbrmdlobj[0].BarModel_Model.LstDescphyconfg;

                barmdlmnudefobj = BldBarmodelsensrstrc(lstDescconfgobj, lstdescphycnobj, lstdesclogcnobj, lstlocation, barmdl.BarModelID);

            }
            catch (Exception x)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new DataSet();
                dstDB = ErrorPublish.ErrorPublish(x, helper_repository.strinternalerror + " - GetBarmodelLkup", this.GetType().Name);
                barmdlmnudefobj.ErrorDesc = helper_repository.strinternalerror + " - GetBarmodelLkup()";

            }

            return barmdlmnudefobj;
        }
        // <summary>
        /// RD -- 03/10/2022 -- BldBarmodelsensrstrc
        /// </summary>
        /// <param name="List<Descriptnconfg> , List<DescriptnPhyConfg> "></param>
        /// <returns>
        /// A main for loop is run for list object containning DescriptnConfg. A nested
        /// loop is run for list object containning DescriptnPhyConfg.In the nested loop,
        /// a check is made to see if count of id's matching DesPhyCnfgDtl_DescnfgID & desrtncnfobj.DescnfgID is > 0. 
        /// If it is greater then it enters into the if construct assigns the required data to the BarModelSensrSturc model (properties).
        /// Takes the row and col count and sends it as input parameter to BldBarmodelRows method. This method
        /// returns List bar model row structure. This is added to BarModelSensrSturc. End of the if construct the
        /// added  BarModelSensrSturc is added to the List<BarModelSensrSturc>. 
        /// Once it exits out of the nested loop, the BarModelSensrSturc is assigned to BarModelMnuDef.List<BarModelSensrSturc>         /// 
        /// After iterating through the main & nested loop the final object returned is BarModelMnuDef.
        /// </returns>
        private BarModelMnuDef BldBarmodelsensrstrc(List<Descriptnconfg> lstDescconfgobj, List<DescriptnPhyConfg> lstdescphycnobj, List<DescriptnLogConfg> plstdesclogcnobj, List<BarLocation> lstlocation, int modelId)
        {
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            BarModelMnuDef barmdlmnudefobj = new BarModelMnuDef();
            List<BarModelSensrSturc> lstmdsnstobj = new List<BarModelSensrSturc>();
            List<BarModelRow> lstbmdrwstobj = new List<BarModelRow>();
            List<BarModelColSturc> lstbmdcolstobj = new List<BarModelColSturc>();
            BarModelSensrSturc mdsnstsingobj = new BarModelSensrSturc();
            BarModelRow bmdrwstsingobj = new BarModelRow();
            BarModelColSturc bmdcolstsingobj = new BarModelColSturc();
            List<BarLocation> lstFltdLoctn = new List<BarLocation>();
            List<BarModelLogicalPlugin> lstLogicalPlugin = new();
            int introw = 0;
            int intcol = 0;
            try
            {
                lstLogicalPlugin = GetLogicalPluginDtls(modelId);
                foreach (Descriptnconfg desrtncnfobj in lstDescconfgobj)
                {
                    // desrtncnfobj.DescnfgID

                    //  var selection = lstdescphycnobj.Where(x => x.LstDescphyconfgdtls.Select(y => y.DesPhyCnfgDtl_DescnfgID == desrtncnfobj.DescnfgID)).ToList();
                    foreach (DescriptnPhyConfg desrtncnphyfobj in lstdescphycnobj)
                    {
                        mdsnstsingobj = new BarModelSensrSturc();
                        if (desrtncnphyfobj.LstDescphyconfgdtls.Count(x => x.DesPhyCnfgDtl_DescnfgID == desrtncnfobj.DescnfgID) > 0)
                        {
                            lstFltdLoctn = lstlocation.Where(w => w.DescnfgID == desrtncnfobj.DescnfgID).ToList();
                            mdsnstsingobj.Descnfg_DispNm = desrtncnfobj.Descnfg_DispNm;
                            mdsnstsingobj.Descnfg_Rows = desrtncnfobj.Descnfg_Rows;
                            mdsnstsingobj.Descnfg_Cols = desrtncnfobj.Descnfg_Cols;
                            //mdsnstsingobj.Descnfg_LogNum = getLogicalConfigNumber(desrtncnfobj.DescnfgID, plstdesclogcnobj);
                            mdsnstsingobj.Descnfg_LogNum = getLogicalConfigNumber(desrtncnfobj.DescnfgID, lstLogicalPlugin);
                            mdsnstsingobj.LstBrMdlRwStrc = BldBarmodelRows(desrtncnfobj.Descnfg_Rows, desrtncnfobj.Descnfg_Cols, lstFltdLoctn);

                            //SMR  - 08/06/2024 - if logical number is not picked from BarModelLogicalPlugin table, throw NullRefernceExp to break the loop
                            //if any shelf does not contain LU numbere then, dont allow to create a barmenu. as that is going to create problem during refill operation
                            if (string.IsNullOrEmpty(mdsnstsingobj.Descnfg_LogNum))
                            {
                                throw new NullReferenceException(); 
                            }
                                 
                            lstmdsnstobj.Add(mdsnstsingobj);
                        }
                    }

                    barmdlmnudefobj.LstBrMdlSensStrc = lstmdsnstobj;
                }

            }
            catch (Exception x)
            {
                S5NTP.ErrorPublisher.S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new DataSet();
                dstDB = ErrorPublish.ErrorPublish(x, helper_repository.strinternalerror + " - BldBarmodelsensrstrc", this.GetType().Name);
                barmdlmnudefobj.ErrorDesc = helper_repository.strinternalerror + " - BldBarmodelsensrstrc()";

            }
            return barmdlmnudefobj;

        }

        /// <summary>
        /// SMR - 17/10/2022 -- Get Logical config name value for each irshelf structure
        /// A loop is run for list object containing DescriptnLogConfg. if LstDesclogconfgdtls contains the DescnfgID
        /// then fetch the DesLgCnfg_NameVal for the respective one.
        /// </summary>
        /// <param name="lstDescconfgobj"></param>
        /// <param name="plstdesclogcnobj"></param>
        /// <returns></returns>
        private string getLogicalConfigNumber_old(int pDescnfgID, List<DescriptnLogConfg> plstdesclogcnobj)
        {
            string rLogicalNumber = string.Empty;
            try
            {
                foreach (DescriptnLogConfg lgCnfgObj in plstdesclogcnobj)
                {
                    if (lgCnfgObj.LstDesclogconfgdtls.Count(l => l.DesLgCnfgDtl_DescnfgID == pDescnfgID) > 0)
                    {
                        rLogicalNumber = lgCnfgObj.DesLgCnfg_NameVal;
                    }
                    if (!string.IsNullOrEmpty(rLogicalNumber))
                        break;
                }
            }
            catch (Exception x)
            {
                S5NTP.ErrorPublisher.S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new DataSet();
                dstDB = ErrorPublish.ErrorPublish(x, helper_repository.strinternalerror + " - getLogicalConfigNumber", this.GetType().Name);
                // rLogicalNumber = helper_repository.strinternalerror + " - getLogicalConfigNumber()";
            }
            return rLogicalNumber;
        }

        /// <summary>
        /// SMR - 08/06/2024 -- Get Logical config name value for each irshelf structure
        /// if PLstLogicalPlugin contains the DescnfgID then fetch the BarLogPlgn_UnitIndex for the respective one.
        /// This is done to override the logical unit number mismatch in bar and barmodel file
        /// </summary>
        /// <param name="pDescnfgID"></param>
        /// <param name="PLstLogicalPlugin"></param>
        /// <returns></returns>
        private string getLogicalConfigNumber(int pDescnfgID, List<BarModelLogicalPlugin> PLstLogicalPlugin)
        {
            string rLogicalNumber = string.Empty;
            try
            {
                if (PLstLogicalPlugin.Count > 0 && PLstLogicalPlugin.First().BarLogPlgnId > 0)
                {
                    if (PLstLogicalPlugin.Any(l => l.BarLogPlgn_DescnfgID == pDescnfgID))
                    {
                        rLogicalNumber = PLstLogicalPlugin.FirstOrDefault(s => s.BarLogPlgn_DescnfgID == pDescnfgID).BarLogPlgn_UnitIndex.ToString();
                    }

                    if (string.IsNullOrEmpty(rLogicalNumber))
                        rLogicalNumber = "";
                }                
            }
            catch (Exception x)
            {
                S5NTP.ErrorPublisher.S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new DataSet();
                dstDB = ErrorPublish.ErrorPublish(x, helper_repository.strinternalerror + " - getLogicalConfigNumber", this.GetType().Name);
                // rLogicalNumber = helper_repository.strinternalerror + " - getLogicalConfigNumber()";
            }
            return rLogicalNumber;
        }

        //private List<BarModelRow> BldBarmodelRows(int introws, int intcols)
        //{
        //    List<BarModelRow> lstBrMdlRwstrcobj = new List<BarModelRow>();
        //    List<BarModelColSturc> lstBrMdlClStrcobj = new List<BarModelColSturc>();
        //    BarModelRow brmdlrw = new BarModelRow();
        //    for (int j = 0; j < introws; j++)
        //    {
        //        brmdlrw = new BarModelRow();
        //        lstBrMdlClStrcobj = new List<BarModelColSturc>();
        //        brmdlrw.Descnfg_Rowno = j + 1;
        //        for (int i = 0; i < intcols; i++)
        //        {
        //            lstBrMdlClStrcobj.Add(BldBarmodelCols(i + 1)); ;
        //        }
        //        brmdlrw.LstBrMdlColStrc = lstBrMdlClStrcobj;
        //        lstBrMdlRwstrcobj.Add(brmdlrw);
        //    }


        //    return lstBrMdlRwstrcobj;
        //}

        /// <summary>
        /// RD -- 03/10/2022 -- BldBarmodelRows
        /// </summary>
        /// <param name="introws , intcols "></param>
        /// <returns>
        /// Builds bar model rows and adds it List<BarModelRow>.
        /// The first for loop iteration is through no. of rows.  The nested
        /// is for loop is for the columns.
        /// BldBarmodelCols method is called to build the cols and accepts
        /// the return data into BarModelColSturc. After exiting nested loop
        /// the returnd list of cols is assigned to BarModelRow.List<BarModelColSturc>.
        /// The next thing done is to add the BarModelRow to List<BarModelRow>.
        /// The return object is List<BarModelRow>
        /// 
        /// SMR - 14/12/2022 - generate the sensor number for each row x col position 
        /// while generating the column structure foreach row - pass the total row count and rowno as well
        /// 
        /// Eg: IRShelf Structure is 2x4, the Descnfg_Sensor will have similar values shown below
        /// 2 4 6 8
        /// 1 3 5 7
        /// Ref : LLT system
        /// </returns>
        private List<BarModelRow> BldBarmodelRows(int introws, int intcols, List<BarLocation> lstFltrdBrLoc)
        {
            List<BarModelRow> lstBrMdlRwstrcobj = new List<BarModelRow>();
            List<BarModelColSturc> lstBrMdlClStrcobj = new List<BarModelColSturc>();
            BarModelRow brmdlrw = new BarModelRow();
            TempSensorVal = 0;
            for (int j = 0; j < introws; j++)
            {
                brmdlrw = new BarModelRow();
                lstBrMdlClStrcobj = new List<BarModelColSturc>();
                brmdlrw.Descnfg_Rowno = j + 1;
                for (int i = 0; i < intcols; i++)
                {
                    lstBrMdlClStrcobj.Add(BldBarmodelCols(i + 1, introws, j + 1, lstFltrdBrLoc)); ;
                }
                brmdlrw.LstBrMdlColStrc = lstBrMdlClStrcobj;
                lstBrMdlRwstrcobj.Add(brmdlrw);
            }


            return lstBrMdlRwstrcobj;
        }

        //private BarModelColSturc BldBarmodelCols(int intcolno)
        //{
        //    BarModelColSturc brmdlcolstrobj = new BarModelColSturc();
        //    brmdlcolstrobj.PrdId = 0;
        //    brmdlcolstrobj.Prd_Name = "";
        //    brmdlcolstrobj.Descnfg_Sensor = 0;
        //    brmdlcolstrobj.Descnfg_Colno = intcolno;

        //    return brmdlcolstrobj;
        //}

        /// <summary>
        /// RD -- 03/10/2022 -- BldBarmodelCols
        /// </summary>
        /// <param name="intcolno "></param>
        /// <returns>
        /// Builds bar model cols and assigns prod id and col no. to BarModelCo
        /// The return object is BarModelColSturc.    
        /// 
        /// SMR - 14/12/2022 - caculate the sensor number for each row x col position
        /// Descnfg_SensorIndex will always be (RowIndex + totRowCnt) except the first column, For 1st column -> Descnfg_Sensor = RowIndex
        /// 
        /// SMR - 23/02/2023 - based on above condition the sensor values were swapping row wise for each sensor, 
        /// so to fix that - when ColIndex and RowIndex are 1, then pass the sensor value as RowCount, If ColIndex is 1 not RowIndex, then Sensor Index is RowIndex - 1, else Increment SensorIndex by RowCount for other sensors
        /// </returns>
        private BarModelColSturc BldBarmodelCols(int intcolno, int totRowCnt, int RowIndex, List<BarLocation> lstFltrdBrLoc)
        {
            BarModelColSturc brmdlcolstrobj = new BarModelColSturc();
            if (intcolno == 1 && RowIndex == 1)
                TempSensorVal = totRowCnt;
            else if(intcolno == 1 && RowIndex != 1)
                TempSensorVal = RowIndex - 1;
            else
                TempSensorVal += totRowCnt;
            brmdlcolstrobj.PrdId = 0;
            brmdlcolstrobj.Prd_Name = "";
            brmdlcolstrobj.Descnfg_Sensor = 0;
            brmdlcolstrobj.Descnfg_SensorIndex = TempSensorVal;
            brmdlcolstrobj.Descnfg_Colno = intcolno;
            brmdlcolstrobj.Descnfg_BarLocId = lstFltrdBrLoc[TempSensorVal-1].BarLocId;
            return brmdlcolstrobj;
        }
        // <summary>
        /// RD -- 03/24/2022 -- BldDscphycnfgdtls
        /// </summary>
        /// <param name="intcolno "></param>
        /// <returns>
        /// Loops through LstDescphyconfgdtls and concatenates the DescnfgID with rowsep and
        /// collects it in strDescnfgID. Once it exits from the loop, it assigns strDescnfgID to object[0] and
        /// count of the no. of DescnfgID in object[1]. It returns object[].
        /// </returns>
        private object[] BldDscphycnfgdtls(BarModelStruc brmdlstrcpvt)
        {
            var varlstdsphcfg = brmdlstrcpvt.LstDescphyconfg.SelectMany(q => q.LstDescphyconfgdtls).AsParallel<Descprtnphyconfgdtls>();//.All(Descprtnphyconfgdtls);// ..Wherelstdescphycnobj.Where(x => x.LstDescphyconfgdtls.Select(y => y.DesPhyCnfgDtl_DescnfgID == desrtncnfobj.DescnfgID)).ToList();            
            string strDescnfgID = string.Empty;
            object[] objretary = new object[2];
            if (varlstdsphcfg != null)
            {
                foreach (Descprtnphyconfgdtls sngobjdesphycnfdtl in varlstdsphcfg)
                {

                    if (strDescnfgID == string.Empty)
                        strDescnfgID = sngobjdesphycnfdtl.DesPhyCnfgDtl_DescnfgID.ToString() + helper_repository.Rowsep;
                    else
                        strDescnfgID = strDescnfgID + sngobjdesphycnfdtl.DesPhyCnfgDtl_DescnfgID.ToString() + helper_repository.Rowsep; ;
                }
                objretary[0] = strDescnfgID;
                objretary[1] = varlstdsphcfg.Count();
            }
            else
            {
                objretary[0] = "";
                objretary[1] = 0;
            }

            return objretary;
        }
        /// <summary>
        /// RD -- 3/24/2022 -- GetBarmodel
        /// </summary>
        /// <param name="barmdl">BarModel</param>
        /// <returns>
        /// List<BarModel> returns list of bar model records having similar 
        /// physical configuration 
        /// </returns>
        public List<BarModel> GetBrmdlsmlrstruc(BarModel barmdl)
        {
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            List<BarModel> lstbrmdlobj = new List<BarModel>();
            BarModel SingbrmdlObj;
            bool blncalflr = false;
            try
            {

                dictionputassvar.Add("int_BarModelID", (int)DataTypeId.Int);

                strbuild.Append("1" + helper_repository.colsep + barmdl.BarModelID);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.GetBrMdlSmlrStrc", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
                if (dst1.Tables.Count > 0 && dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        lstbrmdlobj = GetBarmodeldtls(dst1, "Brmdlsmlrstruc");
                    }
                    else
                    {
                        //SMR - 07/04/2022 - passing No data found instead of internal error
                        SingbrmdlObj = new BarModel();
                        SingbrmdlObj.ErrorDesc = "-1|No similar bar model structure found";
                        lstbrmdlobj.Add(SingbrmdlObj);
                    }
                }
                else
                    blncalflr = true;

                if (blncalflr == true)
                {
                    SingbrmdlObj = new BarModel();
                    SingbrmdlObj.ErrorDesc = helper_repository.strinternalerror;
                    lstbrmdlobj.Add(SingbrmdlObj);
                }
            }
            catch (Exception x)
            {
                S5NTP.ErrorPublisher.S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new DataSet();
                dstDB = ErrorPublish.ErrorPublish(x, helper_repository.strinternalerror + " - GetBarmodel", this.GetType().Name);
                lstbrmdlobj = new List<BarModel> { new BarModel { ErrorDesc = helper_repository.strinternalerror + "- GetBarmodel()" } };

            }

            return lstbrmdlobj;
        }

        /// <summary>
        /// RD -- 06/05/2022 -- Copy Bar Model
        /// </summary>
        /// <param name="BarModelID">int</param>
        /// <param name="BarModelName">int</param>
        /// <returns>
        /// Gets the object required for parameter objSpparam.
        /// Comm ret object with success or failure message
        /// </returns>
        public Comretvalues CopyBarmodel(BarModel barmdl)
        {
            Comretvalues comret = new Comretvalues();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            BarModelStruc brmdlstrc;
            int intnuofrows = 0;
            string strDescnfgID = string.Empty;
            object[] objSpparam = new object[2];
            try
            {
                dictionputassvar.Add("int_BarModelID", (int)DataTypeId.Int);
                dictionputassvar.Add("var_BarModel_Name", (int)DataTypeId.VarChar);

                strbuild.Append("1" + helper_repository.colsep + barmdl.BarModelID + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + barmdl.BarModel_Name);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.Barmodel_Copy", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
                if (dst1.Tables[0].Rows.Count > 0)
                {

                    comret.Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString();
                }
                else
                {
                    comret.Comm_ErrorDesc = helper_repository.strinternalerror;
                }
            }
            catch (Exception x)
            {
                S5NTP.ErrorPublisher.S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new DataSet();
                dstDB = ErrorPublish.ErrorPublish(x, helper_repository.strinternalerror + " - SaveBarmodel", this.GetType().Name);
                comret = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- SaveBarmodel()" };

            }

            return comret;
        }

        /// <summary>
        /// SMR - 06/01/2023 - Extract all logical plugin info from bar model structure object
        /// </summary>
        /// <param name="pBrMdlStrc"></param>
        /// <returns>
        /// List<BarModelLogicalPlugin>
        /// </returns>
        public List<BarModelLogicalPlugin> GetAllLogicalPluginInfoFromBarMdlStrc(BarModelStruc pBrMdlStrc, int pMdlId)
        {
            List<BarModelLogicalPlugin> rLstLogPlgn = new();
            string barType = "";
            int unitIndexCount = 1;
            BarModelStruc barModelObj = pBrMdlStrc;
            try
            {
                if (barModelObj != null)
                {
                    if (barModelObj.LstDescphyconfg.Count > 0)
                    {
                        foreach (DescriptnPhyConfg estn in barModelObj.LstDescphyconfg)
                        {
                            if (estn.DesPhyCnfg_NameVal == "1")
                            {
                                foreach (Descprtnphyconfgdtls phy in estn.LstDescphyconfgdtls)
                                {
                                    rLstLogPlgn.Add(new BarModelLogicalPlugin
                                    {
                                        BarLogPlgn_UnitIndex = unitIndexCount++,
                                        BarLogPlgn_PluginType = GetPluginInfo(phy.Descnfg_Desc),
                                        BarLogPlgn_Name = phy.Descnfg_Desc,
                                        BarLogPlgn_GipN = Convert.ToInt32(estn.DesPhyCnfg_NameVal),
                                        BarLogPlgn_GipAddr = (estn.LstDescphyconfgdtls.IndexOf(phy) + 1),
                                        BarModelID = pMdlId
                                    });
                                }
                            }
                        }
                    }

                    //check bar has wiprt or xport
                    if (barModelObj.LstDesclogconfg.Count > 0)
                    {
                        foreach (DescriptnLogConfg des in barModelObj.LstDesclogconfg)
                        {
                            Descprtnlogconfgdtls cnfgDtls1 = des.LstDesclogconfgdtls[0];
                            if (cnfgDtls1 != null)
                            {
                                if (cnfgDtls1.DesLgCnfgDtl_DescnfgID == 12 || cnfgDtls1.DesLgCnfgDtl_DescnfgID == 21)
                                    barType = cnfgDtls1.Descnfg_Desc;
                            }
                        }
                    }

                    //get Wifi / Xport plugin
                    if (barModelObj.Lstxportcommplgn.Count > 0)
                    {
                        BarModelLogicalPlugin log = new();
                        log.BarLogPlgn_PluginType = barType.Contains("Wi") ? "wiportCommPlugin" : "xportCommPlugin";
                        log.BarLogPlgn_Name = barType;
                        log.BarLogPlgn_UnitIndex = unitIndexCount++;
                        log.BarModelID = pMdlId;
                        foreach (xportcommplgn ir in barModelObj.Lstxportcommplgn)
                        {
                            if (ir.OptinlplgnDesc == "gipNumber")
                            {
                                log.BarLogPlgn_GipN = Convert.ToInt32(ir.XprtCmPlgn_Val);
                            }
                            else if (ir.OptinlplgnDesc == "gipAddress")
                            {
                                log.BarLogPlgn_GipAddr = Convert.ToInt32(ir.XprtCmPlgn_Val);
                            }
                            if (log.BarLogPlgn_GipN != 0 && log.BarLogPlgn_GipAddr != 0)
                                rLstLogPlgn.Add(log);
                        }
                    }

                    //Get Bluetooth Plugin
                    if (barModelObj.Lstbltthcommplgn.Count > 0)
                    {
                        BarModelLogicalPlugin log = new();
                        log.BarLogPlgn_PluginType = "bluetoothCommPlugin";
                        log.BarLogPlgn_Name = "bluetooth";
                        log.BarLogPlgn_UnitIndex = unitIndexCount++;
                        log.BarModelID = pMdlId;
                        foreach (bltthcommplgn ir in barModelObj.Lstbltthcommplgn)
                        {
                            if (ir.OptinlplgnDesc == "gipNumber")
                            {
                                log.BarLogPlgn_GipN = Convert.ToInt32(ir.BltCmplgn_Val);
                            }
                            else if (ir.OptinlplgnDesc == "gipAddress")
                            {
                                log.BarLogPlgn_GipAddr = Convert.ToInt32(ir.BltCmplgn_Val);
                            }
                            if (log.BarLogPlgn_GipN != 0 && log.BarLogPlgn_GipAddr != 0)
                                rLstLogPlgn.Add(log);
                        }
                    }

                    //Get Door Plugin
                    if (barModelObj.Lstdoorplgndtls.Count > 0)
                    {
                        BarModelLogicalPlugin log = new();
                        log.BarLogPlgn_PluginType = "doorPlugin";
                        log.BarLogPlgn_UnitIndex = unitIndexCount++;
                        log.BarModelID = pMdlId;
                        foreach (doorplugindtls ir in barModelObj.Lstdoorplgndtls)
                        {
                            if (ir.Doorplgn_Desc == "name")
                            {
                                log.BarLogPlgn_Name = ir.DoorplgnDtls_Val;
                            }
                            else if (ir.Doorplgn_Desc == "gipNumber")
                            {
                                log.BarLogPlgn_GipN = Convert.ToInt32(ir.DoorplgnDtls_Val);
                            }
                            else if (ir.Doorplgn_Desc == "gipAddress")
                            {
                                log.BarLogPlgn_GipAddr = Convert.ToInt32(ir.DoorplgnDtls_Val);
                            }
                            if (log.BarLogPlgn_GipN != 0 && log.BarLogPlgn_GipAddr != 0)
                                rLstLogPlgn.Add(log);
                        }
                    }

                    //Get IR Shelf Plugin info
                    if (barModelObj.Lstirshelfplug.Count > 0)
                    {
                        foreach (irshelfplugn estn in barModelObj.Lstirshelfplug)
                        {
                            if (estn.Lstirshlfplgndtls.Count > 0)
                            {
                                BarModelLogicalPlugin log = new();
                                log.BarLogPlgn_PluginType = "irShelfPlugin";
                                log.BarLogPlgn_UnitIndex = unitIndexCount++;
                                log.BarModelID = pMdlId;
                                foreach (irshelfplugndtls ir in estn.Lstirshlfplgndtls)
                                {
                                    if (ir.IrShlfPlgnCnfg_Desc == "name")
                                    {
                                        log.BarLogPlgn_Name = ir.IrShlfDtl_Val;
                                    }
                                    if (ir.IrShlfPlgnCnfg_Desc == "gipNumber")
                                    {
                                        log.BarLogPlgn_GipN = Convert.ToInt32(ir.IrShlfDtl_Val);
                                    }
                                    if (ir.IrShlfPlgnCnfg_Desc == "gipAddress")
                                    {
                                        log.BarLogPlgn_GipAddr = Convert.ToInt32(ir.IrShlfDtl_Val);
                                    }
                                    if (ir.IrShlfPlgnCnfg_Desc == "depth")
                                    {
                                        log.BarLogPgn_Depth = Convert.ToInt32(ir.IrShlfDtl_Val);
                                    }
                                    if (ir.IrShlfPlgnCnfg_Desc == "width")
                                    {
                                        log.BarLogPgn_Width = Convert.ToInt32(ir.IrShlfDtl_Val);
                                    }
                                }
                                rLstLogPlgn.Add(log);
                            }
                        }
                    }
                }


                if (rLstLogPlgn.Count > 0)
                {
                    rLstLogPlgn.First().ErrorDesc = "0|Success";
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - GetAllLogicalPluginInfoFromJSON", this.GetType().Name);
                rLstLogPlgn = new List<BarModelLogicalPlugin> { new BarModelLogicalPlugin { ErrorDesc = "-1 | Internal Server Error - GetAllLogicalPluginInfoFromJSON" } };
            }
            return rLstLogPlgn;
        }


        private string GetPluginInfo(string plugiType)
        {
            string pluginNm = string.Empty;
            if (plugiType == "DirectComm")
                pluginNm = "directCommPlugin";
            else if (plugiType == "Datastore")
                pluginNm = "dataStorePlugin";
            else if (plugiType == "Config")
                pluginNm = "configPlugin";
            else if (plugiType == "Global")
                pluginNm = "globalPlugin";
            else if (plugiType == "Power")
                pluginNm = "powerPlugin";
            else if (plugiType == "Refill")
                pluginNm = "refillPlugin";
            else//Safe
                pluginNm = "safePlugin";

            return pluginNm;
        }
        /// <summary>
        /// KRTK - 04/01/2023 - Gets all data from barlocation or a particular record using primary key
        /// </summary>
        /// <param name="bl">BarLocation</param>
        /// <returns>
        /// [List<BarLocation>] - List of records or a particular record from barlocation table
        /// </returns>
        public List<BarLocation> GtBarLctnData(BarLocation bl)
        {
            List<BarLocation> LstBrLc = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            try
            {
                dictionputassvar.Add("int_BarLocId", (int)DataTypeId.Int);
                dictionputassvar.Add("int_BarModelId", (int)DataTypeId.Int);

                strbuild.Append("1" + helper_repository.colsep + bl.BarLocId + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + bl.BarModelID);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.GetBarLocData", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        LstBrLc = getBarLocationDt(dst1);
                    }
                    else
                    {
                        LstBrLc = new List<BarLocation> { new BarLocation { ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() } };
                    }
                }
                else
                {
                    LstBrLc = new List<BarLocation> { new BarLocation { ErrorDesc = "-1|Failed" } };
                }
            }
            catch (Exception execp)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(execp, "Internal Server Error - GtBarLctnData", this.GetType().Name);
                LstBrLc = new List<BarLocation> { new BarLocation { ErrorDesc = "-1 | Internal Server Error - GtBarLctnData" } };
            }

            return LstBrLc;
        }

        private List<BarLocation> getBarLocationDt(DataSet dst1)
        {
            List<BarLocation> LstBrLc = new();
            DataTable dt = dst1.Tables[0].AsEnumerable().CopyToDataTable();
            LstBrLc = (from r in dt.AsEnumerable()
                       select new BarLocation
                       {
                           BarLocId = helper_repository.CheckForDBNull(r["BarLocId"]) ? Convert.ToInt32(r["BarLocId"]) : 0,
                           BarModelID = helper_repository.CheckForDBNull(r["BarLoc_BarModelId"]) ? Convert.ToInt32(r["BarLoc_BarModelId"]) : 0,
                           BarLogPlgnId = helper_repository.CheckForDBNull(r["BarLoc_BarLogPlgnId"]) ? Convert.ToInt32(r["BarLoc_BarLogPlgnId"]) : 0,
                           BarLoc_PositionX = helper_repository.CheckForDBNull(r["BarLoc_PositionX"]) ? Convert.ToInt32(r["BarLoc_PositionX"]) : 0,
                           BarLoc_PositionY = helper_repository.CheckForDBNull(r["BarLoc_PositionY"]) ? Convert.ToInt32(r["BarLoc_PositionY"]) : 0,
                           BarLoc_ShelfName = helper_repository.CheckForDBNull(r["BarLoc_ShelfName"]) ? Convert.ToString(r["BarLoc_ShelfName"]) : "",
                           DescnfgID = helper_repository.CheckForDBNull(r["DescnfgID"]) ? Convert.ToInt32(r["DescnfgID"]) : 0,
                           ErrorDesc = "0|Success"
                       }).ToList();
            return LstBrLc;
        }

        /// <summary>
        /// KRTK - 05/01/2022 - Inserts/updates a record in barlocation table using primary key. 0 for insertion, ID for updation
        /// SMR - 09/01/2023 -- Modified to accept multiple inputs as a single transaction
        /// </summary>
        /// <param name="brlc">BarLocation</param>
        /// <returns>
        /// [Comretvalue] - Returns ID in error desc for insertion, 0 for updation, -1 for no matching record to update
        /// </returns>
        public Comretvalues SvBarLocation(List<BarLocation> pLstBrLoc)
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
               // if (!DeleteBarLocDtls(pLstBrLoc.First().BarModelID).Comm_ErrorDesc.Contains("-1"))
                //{
                    dictionputassvar.Add("int_BarLocId", (int)DataTypeId.Int);
                    dictionputassvar.Add("int_BarLoc_BarModelId", (int)DataTypeId.Int);
                    dictionputassvar.Add("int_BarLoc_BarLogPlgnId", (int)DataTypeId.Int);
                    dictionputassvar.Add("int_BarLoc_PositionX", (int)DataTypeId.Int);
                    dictionputassvar.Add("int_BarLoc_PositionY", (int)DataTypeId.Int);
                    dictionputassvar.Add("var_BarLoc_ShelfName", (int)DataTypeId.VarChar);

                    List<string> strlistholder = new List<string>();

                    arrstrbuld = new string[pLstBrLoc.Count];
                    arrspname = new string[pLstBrLoc.Count];
                    arrtcmddb = new MySqlCommand[pLstBrLoc.Count];

                    foreach (BarLocation brlc in pLstBrLoc)
                    {
                        strbuild.Append("1" + helper_repository.colsep + brlc.BarLocId + helper_repository.colsep);
                        strbuild.Append("2" + helper_repository.colsep + brlc.BarModelID + helper_repository.colsep);
                        strbuild.Append("3" + helper_repository.colsep + brlc.BarLogPlgnId + helper_repository.colsep);
                        strbuild.Append("4" + helper_repository.colsep + brlc.BarLoc_PositionX + helper_repository.colsep);
                        strbuild.Append("5" + helper_repository.colsep + brlc.BarLoc_PositionY + helper_repository.colsep);
                        strbuild.Append("6" + helper_repository.colsep + brlc.BarLoc_ShelfName);

                        cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                        arrstrbuld[intCount] = strbuild.ToString();
                        arrtcmddb[intCount] = cmddb;
                        arrspname[intCount] = "S5NTP.BarLocation_Save";

                        strbuild = new StringBuilder();
                        cmddb = new MySqlCommand();

                        intCount++;
                    }

                    dst1 = db1.DBTransact(arrspname, arrstrbuld, arrtcmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

                    if (dst1.Tables.Count > 0)
                    {
                        cmrt.Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString();
                    }
                    else
                        cmrt.Comm_ErrorDesc = "-1|Save Failed";
               // }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "-  SvBarLocation", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "-  SvBarLocation" };
            }
            return cmrt;
        }

        /// <summary>
        /// KRTK -- 11/01/2023 - Delete records from barlocation using Bar model ID
        /// </summary>
        /// <param name="BarModelId"></param>
        /// <returns>cmrt.Comm_ErrorDesc = 0 for success, -1 for no matching data or failure</returns>
        private Comretvalues DeleteBarLocDtls(int BarModelId)
        {
            Comretvalues cmrt = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);

            try
            {
                dictionputassvar.Add("int_BarModelId", (int)DataTypeId.Int);

                strbuild.Append("1" + helper_repository.colsep + BarModelId);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.BarLocation_Dlt", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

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
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - DeleteBarLocDtls", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + " - DeleteBarLocDtls" };
            }
            return cmrt;
        }



        /// <summary>
        /// KRTK - 21/12/2022 - Gets all data from logical plugin or a particular record using primary key
        /// </summary>
        /// <param name="bl">BarModelLogicalPlugin</param>
        /// <returns>
        /// [List<BarModelLogicalPlugin>] - List of records or a particular record from logical plugin table
        /// </returns>
        public List<BarModelLogicalPlugin> GtBrMdlLglPlgnDt(BarModelLogicalPlugin bl)
        {
            List<BarModelLogicalPlugin> LstBmlp = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);
            try
            {
                dictionputassvar.Add("int_BarLogPlgnId", (int)DataTypeId.Int);
                dictionputassvar.Add("int_BarModelID", (int)DataTypeId.Int);

                strbuild.Append("1" + helper_repository.colsep + bl.BarLogPlgnId + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + bl.BarModelID);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.GetBarModelLogicalPluginData", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

                if (dst1.Tables[0].Rows.Count > 0)
                {
                    if (dst1.Tables[0].Rows[0][0].ToString() == "0")
                    {
                        LstBmlp = getBarLogicalPlgnDt(dst1);
                    }
                    else
                    {
                        LstBmlp = new List<BarModelLogicalPlugin> { new BarModelLogicalPlugin { ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() } };
                    }
                }
                else
                {
                    LstBmlp = new List<BarModelLogicalPlugin> { new BarModelLogicalPlugin { ErrorDesc = "-1|Failed" } };
                }
            }
            catch (Exception execp)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(execp, "Internal Server Error - GtBrMdlLglPlgnDt", this.GetType().Name);
                LstBmlp = new List<BarModelLogicalPlugin> { new BarModelLogicalPlugin { ErrorDesc = "-1 | Internal Server Error - GtBrMdlLglPlgnDt" } };
            }

            return LstBmlp;
        }

        public List<BarModelLogicalPlugin> getBarLogicalPlgnDt(DataSet dst1)
        {
            List<BarModelLogicalPlugin> LstBmlp = new();
            DataTable dt = dst1.Tables[0].AsEnumerable().CopyToDataTable();
            LstBmlp = (from r in dt.AsEnumerable()
                       select new BarModelLogicalPlugin
                       {
                           BarLogPlgnId = helper_repository.CheckForDBNull(r["BarLogPlgnId"]) ? Convert.ToInt32(r["BarLogPlgnId"]) : 0,
                           BarLogPlgn_PluginType = helper_repository.CheckForDBNull(r["BarLogPlgn_PluginType"]) ? Convert.ToString(r["BarLogPlgn_PluginType"]) : "",
                           BarLogPlgn_UnitIndex = helper_repository.CheckForDBNull(r["BarLogPlgn_UnitIndex"]) ? Convert.ToInt32(r["BarLogPlgn_UnitIndex"]) : 0,
                           BarLogPlgn_Name = helper_repository.CheckForDBNull(r["BarLogPlgn_Name"]) ? Convert.ToString(r["BarLogPlgn_Name"]) : "",
                           BarLogPlgn_GipN = helper_repository.CheckForDBNull(r["BarLogPlgn_GipN"]) ? Convert.ToInt32(r["BarLogPlgn_GipN"]) : 0,
                           BarLogPlgn_GipAddr = helper_repository.CheckForDBNull(r["BarLogPlgn_GipAddr"]) ? Convert.ToInt32(r["BarLogPlgn_GipAddr"]) : 0,
                           BarLogPgn_Depth = helper_repository.CheckForDBNull(r["BarLogPgn_Depth"]) ? Convert.ToInt32(r["BarLogPgn_Depth"]) : 0,
                           BarLogPgn_Width = helper_repository.CheckForDBNull(r["BarLogPgn_Width"]) ? Convert.ToInt32(r["BarLogPgn_Width"]) : 0,
                           BarModel_Name = helper_repository.CheckForDBNull(r["BarModel_Name"]) ? Convert.ToString(r["BarModel_Name"]) : "",
                           BarModelID = helper_repository.CheckForDBNull(r["BarLogPlgn_BarModelId"]) ? Convert.ToInt32(r["BarLogPlgn_BarModelId"]) : 0,
                           BarLogPgn_LastUptd = helper_repository.CheckForDBNull(r["BarLogPgn_LastUptd"]) ? Convert.ToDateTime(r["BarLogPgn_LastUptd"]) : helper_repository.datetimedefault(),
                           BarLogPlgn_DescnfgID = helper_repository.CheckForDBNull(r["BarLogPlgn_DescnfgID"]) ? Convert.ToInt32(r["BarLogPlgn_DescnfgID"]) : 0,
                           ErrorDesc = "0|Success"
                       }).ToList();
            return LstBmlp;
        }



        /// <summary>
        /// KRTK - 21/12/2022 - Inserts/updates a record in logical plugin using primary key. 0 for insertion, ID for updation
        /// SMR - 09/01/2023 -- Modified to accept multiple inputs as a single transaction
        /// </summary>
        /// <param name="bl">BarModelLogicalPlugin</param>
        /// <returns>
        /// [Comretvalue] - Returns ID in error desc for insertion, 0 for updation, -1 for no matching record to update
        /// </returns>
        public Comretvalues SvBrMdlLgclPlgn(List<BarModelLogicalPlugin> pLstLgclPlgn)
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

              //  if (!DeleteBarModelLgclPlugin(pLstLgclPlgn.First().BarModelID).Comm_ErrorDesc.Contains("-1"))
               // {
                    dictionputassvar.Add("int_BarLogPlgnId", (int)DataTypeId.Int);
                    dictionputassvar.Add("int_BarLogPlgn_BarModelId", (int)DataTypeId.Int);
                    dictionputassvar.Add("var_BarLogPlgn_PluginType", (int)DataTypeId.VarChar);
                    dictionputassvar.Add("int_BarLogPlgn_UnitIndex", (int)DataTypeId.Int);
                    dictionputassvar.Add("var_BarLogPlgn_Name", (int)DataTypeId.VarChar);
                    dictionputassvar.Add("int_BarLogPlgn_GipN", (int)DataTypeId.Int);
                    dictionputassvar.Add("int_BarLogPlgn_GipAddr", (int)DataTypeId.Int);
                    dictionputassvar.Add("int_BarLogPgn_Depth", (int)DataTypeId.Int);
                    dictionputassvar.Add("int_BarLogPgn_Width", (int)DataTypeId.Int);
                    dictionputassvar.Add("dt_BarLogPgn_LastUptd", (int)DataTypeId.DateTime);

                    List<string> strlistholder = new List<string>();

                    arrstrbuld = new string[pLstLgclPlgn.Count];
                    arrspname = new string[pLstLgclPlgn.Count];
                    arrtcmddb = new MySqlCommand[pLstLgclPlgn.Count];

                    foreach (BarModelLogicalPlugin bl in pLstLgclPlgn)
                    {
                        strbuild.Append("1" + helper_repository.colsep + bl.BarLogPlgnId + helper_repository.colsep);
                        strbuild.Append("2" + helper_repository.colsep + bl.BarModelID + helper_repository.colsep);
                        strbuild.Append("3" + helper_repository.colsep + bl.BarLogPlgn_PluginType + helper_repository.colsep);
                        strbuild.Append("4" + helper_repository.colsep + bl.BarLogPlgn_UnitIndex + helper_repository.colsep);
                        strbuild.Append("5" + helper_repository.colsep + bl.BarLogPlgn_Name + helper_repository.colsep);
                        strbuild.Append("6" + helper_repository.colsep + bl.BarLogPlgn_GipN + helper_repository.colsep);
                        strbuild.Append("7" + helper_repository.colsep + bl.BarLogPlgn_GipAddr + helper_repository.colsep);
                        strbuild.Append("8" + helper_repository.colsep + bl.BarLogPgn_Depth + helper_repository.colsep);
                        strbuild.Append("9" + helper_repository.colsep + bl.BarLogPgn_Width + helper_repository.colsep);
                        strbuild.Append("10" + helper_repository.colsep + bl.BarLogPgn_LastUptd);

                        cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                        arrstrbuld[intCount] = strbuild.ToString();
                        arrtcmddb[intCount] = cmddb;
                        arrspname[intCount] = "S5NTP.BarModelLogicalPlugin_Save";

                        strbuild = new StringBuilder();
                        cmddb = new MySqlCommand();

                        intCount++;
                    }

                    dst1 = db1.DBTransact(arrspname, arrstrbuld, arrtcmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

                    if (dst1.Tables.Count > 0)
                    {
                        cmrt.Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString();

                        //save Bar location info once logical info is saved
                        GenerateBarLocWhlBarModelSv(pLstLgclPlgn.First().BarModelID);
                    }
                    else
                        cmrt.Comm_ErrorDesc = "-1|Save Failed";
                //}
                //else
                //{
                //    cmrt.Comm_ErrorDesc = "-1|Save Failed";
                //}

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- SvBrMdlLgclPlgn", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- SvBrMdlLgclPlgn" };
            }
            return cmrt;
        }

        /// <summary>
        /// SMR - 06/01/2023 - Delete bar model logical plugin info for a specific model id
        /// </summary>
        /// <param name="pMdlId"></param>
        /// <returns></returns>
        public Comretvalues DeleteBarModelLgclPlugin(int pMdlId)
        {
            Comretvalues cmrt = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);

            try
            {

                dictionputassvar.Add("int_barMdlId", (int)DataTypeId.Int);

                strbuild.Append("1" + helper_repository.colsep + pMdlId);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.BarModelLogicalPlugin_Del", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT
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
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- DeleteBarModelLgclPlugin", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- DeleteBarModelLgclPlugin" };
            }
            return cmrt;
        }

        /// <summary>
        /// SMR - 09/01/2023
        /// once bar model logical plugin info is saved -- save the bar location details for IR shelf too
        /// Get All Logical Info for BarModel id
        /// get the irshelf plugin list
        /// based on depth and width - calculate position X and Y
        /// construct the barlocation object for each sensor/Position X and Y
        /// Save into barlocation table
        /// </summary>
        /// <param name="modelId"></param>
        /// <returns></returns>
        public Comretvalues GenerateBarLocWhlBarModelSv(int modelId)
        {
            Comretvalues cmrt = new();
            List<BarModelLogicalPlugin> LstBarLgcPlgn = new();
            int depth, width, sensorCount = 0;
            int[] xYpos;
            List<BarLocation> LstBarLoc = new();
            try
            {
                LstBarLgcPlgn = GtBrMdlLglPlgnDt(new BarModelLogicalPlugin { BarModelID = modelId });
                if (LstBarLgcPlgn.Count > 0)
                {
                    if (!LstBarLgcPlgn.First().ErrorDesc.Contains("-1"))
                    {
                        LstBarLgcPlgn = LstBarLgcPlgn.Where(w => w.BarLogPlgn_PluginType == "irShelfPlugin").ToList();
                        if (LstBarLgcPlgn.Count > 0)
                        {
                            foreach (BarModelLogicalPlugin bl in LstBarLgcPlgn)
                            {
                                depth = bl.BarLogPgn_Depth;
                                width = bl.BarLogPgn_Width;

                                sensorCount = depth * width;

                                for (int sensrVal = 1; sensrVal <= sensorCount; sensrVal++)
                                {
                                    xYpos = getSensorXY(sensrVal, bl);
                                    BarLocation barLoc = new BarLocation
                                    {
                                        BarLoc_PositionX = xYpos[0],
                                        BarLoc_PositionY = xYpos[1],
                                        BarLoc_ShelfName = bl.BarLogPlgn_Name,
                                        BarModelID = modelId,
                                        BarLogPlgnId = bl.BarLogPlgnId
                                    };
                                    LstBarLoc.Add(barLoc);
                                }
                            }
                        }

                    }
                }

                if (LstBarLoc.Count > 0)
                {
                    SvBarLocation(LstBarLoc);
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- GenerateBarLocWhlBarModelSv", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- GenerateBarLocWhlBarModelSv" };
            }
            return cmrt;
        }

        // returns an int array of the form [x,y] where x is in range 0..width-1 and and y is in range
        // 0..depth-1
        private int[] getSensorXY(int pSensorN, BarModelLogicalPlugin pIrShlfObj)
        {
            int[] result = new int[] { -1, -1 };
            int width = Convert.ToInt32(pIrShlfObj.BarLogPgn_Width);
            int depth = Convert.ToInt32(pIrShlfObj.BarLogPgn_Depth);
            if (pSensorN <= 0 || pSensorN > width * depth)
            {
                return result;
            }
            int x = (pSensorN - 1) / depth;
            int y = depth - (pSensorN - 1) % depth - 1;
            result[0] = x;
            result[1] = y;
            return result;
        }

        /// <summary>
        /// ADH - 04/03/2024 - Delete bar model for a specific model id
        /// </summary>
        /// <param name="pMdlId"></param>
        /// <returns></returns>
        public Comretvalues Barmodel_Delete(BarModel bm)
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

                strbuild.Append("1" + helper_repository.colsep + bm.BarModelID);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.BarModel_Del", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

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
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + "- BarModel_DeleteDtls", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- BarModel_DeleteDtls" };
            }
            return cmrt;
        }
    }

}