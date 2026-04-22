using NTPS5.BsnsOps.Model;
using NTPS5.BsnsOps.Model.Events;
using S5NTP.ResourcesBsnsOps;
using System.Data;

namespace BarModelBsnsOps
{
    public class GenerateMenuStructure
    {
        private ApplicationDefaults _appDflts;
        int TempSensorVal = 0;
        public GenerateMenuStructure(ApplicationDefaults applicationDefaults)
        {
            _appDflts = applicationDefaults;
        }
        public BarModelMnuDef GtNwBarmdlsensrstrc(BarModel barmdl)
        {
            BarModelOps brmdops = new(_appDflts);
            BarModelMnuDef barmdlmnudefobj = new();
            List<BarModel> lstbrmdlobj = new();
            List<DescriptnPhyConfg> lstdescphycnobj = new();
            List<DescriptnLogConfg> lstdesclogcnobj = new();
            List<BarLocation> lstlocation = new();
            List<irshelfplugn> lstirShlf = new();
            List<BarModelLogicalPlugin> lstLogicalPlugin = new();
            try
            {
                barmdlmnudefobj.LstBrMdlSensStrc = new();
                lstbrmdlobj = brmdops.GetBarmodel(barmdl);
                lstdesclogcnobj = lstbrmdlobj[0].BarModel_Model.LstDesclogconfg;
                lstdescphycnobj = lstbrmdlobj[0].BarModel_Model.LstDescphyconfg;
                lstirShlf = lstbrmdlobj[0].BarModel_Model.Lstirshelfplug;
                lstlocation = brmdops.GtBarLctnData(new BarLocation { BarModelID = barmdl.BarModelID });
                lstLogicalPlugin = brmdops.GetLogicalPluginDtls(barmdl.BarModelID);

                if (lstirShlf.Count > 0 && lstlocation.Count > 0)
                {
                    foreach(irshelfplugn shlfPgn in lstirShlf)
                    {
                        BarModelSensrSturc shlfStruc = new();
                        List<BarLocation> shlfBarLocLst = new();
                        shlfStruc.Descnfg_Rows = Convert.ToInt32(shlfPgn.Lstirshlfplgndtls.FirstOrDefault(f => f.IrShlfPlgnCnfg_Desc == "depth").IrShlfDtl_Val);
                        shlfStruc.Descnfg_Cols = Convert.ToInt32(shlfPgn.Lstirshlfplgndtls.FirstOrDefault(f => f.IrShlfPlgnCnfg_Desc == "width").IrShlfDtl_Val);
                        shlfStruc.Descnfg_GipN = Convert.ToInt32(shlfPgn.Lstirshlfplgndtls.FirstOrDefault(f => f.IrShlfPlgnCnfg_Desc == "gipNumber").IrShlfDtl_Val);
                        shlfStruc.Descnfg_PlgnAddrs = Convert.ToInt32(shlfPgn.Lstirshlfplgndtls.FirstOrDefault(f => f.IrShlfPlgnCnfg_Desc == "gipAddress").IrShlfDtl_Val);
                        shlfStruc.Descnfg_DispNm = shlfPgn.Lstirshlfplgndtls.FirstOrDefault(f => f.IrShlfPlgnCnfg_Desc == "name").IrShlfDtl_Val;
                        shlfStruc.Descnfg_LogNum = lstLogicalPlugin.FirstOrDefault(f => f.BarLogPlgn_Name == shlfStruc.Descnfg_DispNm).BarLogPlgn_UnitIndex.ToString();
                        shlfBarLocLst = lstlocation.Where(w => w.BarLoc_ShelfName == shlfStruc.Descnfg_DispNm).ToList();

                        shlfStruc.LstBrMdlRwStrc = new();
                        for(int i = 0; i < shlfStruc.Descnfg_Rows; i++)
                        {
                            BarModelRow row = new();
                            row.Descnfg_Rowno = i + 1;
                            row.LstBrMdlColStrc = new();
                            for(int k = 0; k < shlfStruc.Descnfg_Cols; k++)
                            {
                                row.LstBrMdlColStrc.Add(BldBarmodelCols(k + 1, shlfStruc.Descnfg_Rows, i + 1, shlfBarLocLst));
                            }
                            if (row.LstBrMdlColStrc.Count > 0)
                                shlfStruc.LstBrMdlRwStrc.Add(row);
                        }
                        barmdlmnudefobj.LstBrMdlSensStrc.Add(shlfStruc);
                    }
                    barmdlmnudefobj.ErrorDesc = "0|Success";
                }
                else
                {
                    barmdlmnudefobj.ErrorDesc = "-1 | No iRShelf found to generate the menu structure";
                }

            }
            catch (Exception ex)
            {
                S5NTP.ErrorPublisher.S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new DataSet();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + " - GtNwBarmdlsensrstrc", this.GetType().Name);
                barmdlmnudefobj.ErrorDesc = helper_repository.strinternalerror + " - GtNwBarmdlsensrstrc";
            }
            return barmdlmnudefobj;
        }

        private BarModelColSturc BldBarmodelCols(int intcolno, int totRowCnt, int RowIndex, List<BarLocation> lstFltrdBrLoc)
        {
            BarModelColSturc brmdlcolstrobj = new BarModelColSturc();
            if (intcolno == 1 && RowIndex == 1)
                TempSensorVal = totRowCnt;
            else if (intcolno == 1 && RowIndex != 1)
                TempSensorVal = RowIndex - 1;
            else
                TempSensorVal += totRowCnt;
            brmdlcolstrobj.PrdId = 0;
            brmdlcolstrobj.Prd_Name = "";
            brmdlcolstrobj.Descnfg_Sensor = 0;
            brmdlcolstrobj.Descnfg_SensorIndex = TempSensorVal;
            brmdlcolstrobj.Descnfg_Colno = intcolno;
            brmdlcolstrobj.Descnfg_BarLocId = lstFltrdBrLoc[TempSensorVal - 1].BarLocId;
            return brmdlcolstrobj ;
        }
    }
}
