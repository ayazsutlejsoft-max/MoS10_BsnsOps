using NTPS5.BsnsOps.Model;
using NTPS5.BsnsOps.Model.Events;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Serialization;

namespace BarModelBsnsOps
{
    public class BarModelXMLRead
    {

        private ApplicationDefaults _appDflts;
        
        public BarModelXMLRead(ApplicationDefaults applicationDefaults)
        {
            _appDflts = applicationDefaults;
        }


        /// <summary>
        /// GP - 9/6/2023 - Gets GipNum, GipAddr, plgnName from description and element type in xml document
        /// </summary>
        /// <param name="description"></param>
        /// <param name="elementType"></param>
        /// <returns>
        /// [List<string>] - Gets GipNum, GipAddr, plgnName as list of string.
        /// </returns>
        public List<string> getGipInfo(string description, string elementType)
        {

            List<string> descstr = description.Split("\n").ToList();
            string gipNum = "";
            string gipAddr = "";
            string plgnName = "";
            string plugin = elementType.ToLower().Replace("plugin", "");
            int start = 0;
            int end = 0;

            if(plugin == "BluetoothComm".ToLower())
            {
                plugin = plugin.ToLower().Replace("comm", "");
            }

            foreach (string i in descstr)
            {
                if (i.ToLower().Contains("physical config:"))
                {
                    start = descstr.IndexOf(i) + 1;
                }
                if (i.ToLower().Contains("logical config:"))
                    end = descstr.IndexOf(i) - 1;
            }
             descstr = descstr.GetRange(start, end - start + 1);
            foreach (string j in descstr)
            {

                if (j.ToLower().Contains(plugin))
                {
                    List<string> tempList = new();
                    tempList = j.Split(":").ToList();
                    List<string> gipNumList = tempList[0].Split(" ").ToList();
                    int op = 0;
                    foreach (var i in gipNumList)
                    {

                        int.TryParse(i, out op);

                    }
                    if (op != 0)
                        gipNum = op.ToString();
                    List<string> tempListAddr = tempList[1].Split(",").ToList();
                    foreach (string k in tempListAddr)
                    {
                        if (k.ToLower().Contains(plugin))
                        {
                            gipAddr = (tempListAddr.IndexOf(k) + 1).ToString();
                            plgnName = k.Trim().Trim('.');
                            break;
                        }
                    }
                    break;
                }
            }

            

             if (plugin == "Bluetooth".ToLower())
            {
                plgnName = elementType.ToLower().Replace("plugin", "");
            }

            descstr.Clear();
            descstr.Add(gipNum);
            descstr.Add(gipAddr);
            descstr.Add(plgnName);

            return descstr;
        }

        public string getDoorDesc(string description, int gipNum, string str)
        {
            List<string> descstr = description.Split("\n").ToList();
            int start = 0;
            int end = 0;
            string desc = "";

            foreach (string i in descstr)
            {
                if (i.ToLower().Contains("physical config:"))
                {
                    start = descstr.IndexOf(i) + 1;
                }
                if (i.ToLower().Contains("logical config:"))
                    end = descstr.IndexOf(i) - 1;
            }
            descstr = descstr.GetRange(start, end - start + 1);
            foreach (string i in descstr)
            {
                string subStr = i.Substring(0, i.IndexOf(":"));
                if (subStr.Contains(gipNum.ToString()) && i.ToLower().Contains(str))
                {
                    start = i.ToLower().IndexOf(str);
                    end = i.Substring(start, (i.Length - start)).Length;
                    desc = i.Substring(start, end).Trim().Trim('.');
                    break;
                }
            }

            return desc;
        }

        /// <summary>
        /// GP - 9/6/2023 - Gets Logical Plugin number from description and name in xml document
        /// </summary>
        /// <param name="description"></param>
        /// <param name="name"></param>
        /// <returns>
        /// [int] - Gets Logical Plugin number 
        /// </returns>
        public int getLogicalPluginNum(string description, string name)
        {
            List<string> descstr = description.Split("\n").ToList();
            if (name.ToLower().Contains("irshelf"))
            {
                string depth ="", width = "", dispname = "";
                if (name.Contains("["))
                {
                    depth = name.Split('x')[0].Split('(')[1];
                    width = name.Split("x")[1].Split(')')[0];
                    dispname = name.Split("[")[1].Split("]")[0].ToLower();
                }
                else if (name.Contains("("))
                {
                    int startIndex = name.IndexOf("(") + 1; // Find the position of '(' and move one character ahead
                    int endIndex = name.IndexOf(")"); // Find the position of ')'                    
                    string pattern = @"\((\d+)x(\d+).*\)";
                    if (startIndex > 0 && endIndex > startIndex)
                    {
                        Match match = Regex.Match(name, pattern);
                        if (match.Success && match.Groups.Count > 2)
                        {
                            depth = match.Groups[1].Value;
                            width = match.Groups[2].Value;
                        }

                        string result = name.Substring(startIndex, endIndex - startIndex);
                        int spaceIndex = result.IndexOf(' '); // Find the first space to remove the "1x4" part
                        result = result.Substring(spaceIndex + 1); // Remove the "1x4" part
                        dispname = result.Trim();
                    }
                }
                name = "irshelf (" +depth+"x"+width+" " +dispname +")";
            }
            List<string> items = name.Replace('(', ' ').Replace(')', ' ').Replace('[', ' ').Replace(']', ' ').Trim().Split(" ").ToList();

            string lu = "";
            int start = 0;
            int end = 0;
            foreach (string i in descstr)
            {
                if (i.ToLower().Contains("logical config:"))
                {
                    start = descstr.IndexOf(i) + 1;


                    for (int x = start; x < descstr.Count; x++)
                    {
                        if (descstr[x].Replace(" ", "") != "") // GP
                        {
                            string s = descstr[x].Contains(":") ? descstr[x].ToLower().Split(":")[1].Replace(" ", "") : descstr[x].ToLower().Replace(" ", "");
                            string p = name.ToLower().Replace(" ", "");
                            if (s.Contains(p))
                            {
                                lu = descstr[x];
                                break;
                            }
                            /*int checker = 0;
                            foreach (string j in items)
                            {
                                string p = descstr[x].ToLower().Split(":")[1];
                                if (descstr[x].ToLower().Split(":")[1].Contains(j.ToLower()))
                                {
                                    checker++;
                                }
                            }
                            if (checker == items.Count)
                            {
                                lu = descstr[x];
                                break;
                            }*/
                        }
                    }

                    
                    }
                
                if (lu != "")
                {
                    break;
                }
            }

            string ln = "";

            for (int x = 0; x < lu.Length;)
            {
                if (!Char.IsDigit(lu[x]))
                {
                    x++;
                }
                else
                {
                    for (int y = x; y < lu.Length; y++)
                    {
                        if (!Char.IsDigit(lu[y]))
                        {
                            break;
                        }
                        ln += lu[y];
                    }
                    break;
                }
            }
            if (ln == "")
            {
                return -1;
            }
            return Convert.ToInt32(ln);
        }

        /*public int getLogicalPluginNumNew(string description, string name)
        {
            List<string> descstr = description.Split("\n").ToList();
            List<string> items = name.Replace('(', ' ').Replace(')', ' ').Replace('[', ' ').Replace(']', ' ').Trim().Split(" ").ToList();
            foreach (string i in descstr)
            {
                int start = 0;
                if(i.ToLower().Contains("logical config:"))
                {
                    start = 1;
                }
                if (start == 1)
                {
                    int p = 0;
                    foreach(string k  in items)
                    {
                        if (i.Contains(k))
                        {

                        }
                    }
                }
            }
                return 0;
        }*/

        /*private int getRowOrColumnLogicalconfigIrshelf(string description, int lu_no, string IrShelfPosition, string matrix_xory)
        {
            List<string> descstr = description.Split("\n").ToList();
            int start = 0;
            int result = 0;
            string i_position = "";
            foreach (string i in descstr)
            {
                if (i.ToLower().Contains("logical config:"))
                {
                    start = 1;
                }
                if (start == 1)
                {
                    //Just for temporary
                    if (i.ToLower().Contains("irshelf") && i.ToLower().Contains(lu_no.ToString()) && IrShelfPosition != "")
                    {
                        i_position = i.ToLower().Split(":")[1].Split("-")[1].Split("position")[0].Trim();
                    }

                    if (i.ToLower().Contains("irshelf") && i.ToLower().Contains((lu_no.ToString())))
                    {
                         if (IrShelfPosition == "")
                        {
                            string lu = i.ToLower().Split(":")[1];
                            string[] t = lu.Split("x");
                            if (matrix_xory == "row")
                            {
                                string m = t[0].Trim().Split("(")[1];
                                result = int.Parse(m.ToString());
                                break;
                            }
                            else if (matrix_xory == "column")
                            {
                                string m = t[1].Trim().Split(" ")[0];
                                result = int.Parse(m.ToString());
                                break;
                            }
                        }
                        else if(i_position == IrShelfPosition.ToLower())
                        {
                            string lu = i.ToLower().Split(":")[1];
                            string[] t = lu.Split("x");
                            if (matrix_xory == "row")
                            {
                                char m = t[0].Trim()[t[0].Trim().Length - 1];
                                result = int.Parse(m.ToString());
                                break;

                            }
                            else if (matrix_xory == "column")
                            {
                                char m = t[1].Trim()[0];
                                result = int.Parse(m.ToString());
                                break;
                            }
                        }
                        
                    }

                }
            }

            return result;
        } */
        /// <summary>
        /// GP - 9/6/2023 - Inserts Data about bar model from xml document
        /// </summary>
        /// <param name="xmldoc"></param>
        /// <param name="fileName"></param>
        /// <returns>
        /// [Comretvalues] -  Gets successful or fail message when updated or inserted
        /// </returns>
        public Comretvalues XmlImport(XmlDocument xmldoc, string strfileName)
        {
            Comretvalues comretvalues = new();
            string dbError = "-1|Import failed";
            string xmlError = "-1|Incorrect XML format";
            BarModelBarLogicalOps blo = new(_appDflts);
            int unitIndex = 1;
            List<string> LstResult = new();
            int BarModelID =0;
            try
            {
                XmlElement? documentElement = xmldoc.DocumentElement;
                XmlNode ident = documentElement.SelectSingleNode("ident");
                BarModel bm = new BarModel();
                bm.BarModel_Name = ident.Attributes["modelName"].Value;
                bm.BarModel_FmlyNm = ident.Attributes["familyName"].Value;
                bm.BarModel_ChlrTyp = ident.Attributes["chillerType"].Value;
                bm.BarModel_Model = new();
                bm.BarModel_Model.LstDescphyconfg = new();
                bm.BarModel_Model.LstDesclogconfg = new();
                bm.BarModel_Model.Lstessntlconfg = new();
                bm.BarModel_Model.Lstxportcommplgn = new();
                bm.BarModel_Model.Lstbltthcommplgn = new();
                bm.BarModel_Model.Lstdoorplgndtls = new();
                bm.BarModel_Model.Lstirshelfplug = new();

                BarModelStruc BarModel_Model = new();
                BarModel_Model.LstDescphyconfg = new();
                BarModel_Model.LstDesclogconfg = new();
                BarModel_Model.Lstessntlconfg = new();
                BarModel_Model.Lstxportcommplgn = new();
                BarModel_Model.Lstbltthcommplgn = new();
                BarModel_Model.Lstdoorplgndtls = new();
                BarModel_Model.Lstirshelfplug = new();

                string? temp;
                long cubeVolume;
                try
                {
                    temp = ident.Attributes["cubeVolume"]?.Value;
                    if (!(string.IsNullOrEmpty(temp)))
                    {
                        long.TryParse(temp, out cubeVolume);
                    }
                }
                catch
                {
                    cubeVolume = 40;
                }


                comretvalues = SaveXMLData(xmldoc, strfileName);

                if(!comretvalues.Comm_ErrorDesc.Contains("-1"))
                {
                    // FileName Error Check
                    if (bm.BarModel_Name.ToLower() != strfileName.ToLower())
                    {
                        comretvalues.Comm_ErrorDesc = "-1 | FileName Error";
                        return comretvalues;
                    }

                    // Bar Model Save 
                    Comretvalues cmrt = blo.SaveBarmodel(bm);
                    if (cmrt.Comm_ErrorDesc.Split("|")[0] == "-1")
                    {
                        comretvalues.Comm_ErrorDesc = "-1 | " + cmrt.Comm_ErrorDesc.Split("|")[1];
                        return comretvalues;
                    }
                    BarModelID = Convert.ToInt32(cmrt.Comm_ErrorDesc.Split("|")[0]);

                    LstResult.Add("Bar Model - " + cmrt.Comm_ErrorDesc);

                    string description = "";

                    //description code
                    XmlNode desc = ident.SelectSingleNode("description");
                    for (int i = 0; i < desc.ChildNodes.Count; i++)
                    {
                        XmlNode child = desc.ChildNodes[i];
                        description += (child.Value.Trim() + "\n");
                    }

                    BarModelLkup brmdllkupobj = blo.GetBarmodelLkup();

                    LstResult.Add("BarModellkup");




                    //Essential Plugins Code
                    XmlNodeList essentialPlugins = documentElement.SelectSingleNode("essentialPlugins").ChildNodes;
                    for (int i = 0; i < essentialPlugins.Count; i++)
                    {
                        List<BarModelLogicalPlugin> LstBml = new();
                        BarModelLogicalPlugin bml = new();
                        XmlNode child = essentialPlugins[i];
                        if (child.NodeType == XmlNodeType.Element)
                        {
                            XmlElement element = child as XmlElement;
                            string elementType = element.Name;

                            List<string> gipInfo = new();

                            bml.BarModelID = BarModelID;
                            bml.BarLogPlgn_UnitIndex = unitIndex;
                            bml.BarLogPlgn_PluginType = elementType;

                            if (element.HasAttribute("gipNumber"))
                                bml.BarLogPlgn_GipN = Convert.ToInt32(element.GetAttribute("gipNumber"));
                            else
                            {
                                gipInfo = getGipInfo(description, elementType);
                                if (gipInfo[0] == "")
                                {
                                    blo.DltBrLogPlgns(BarModelID);
                                    comretvalues.Comm_ErrorDesc = xmlError;
                                    return comretvalues;

                                }
                                bml.BarLogPlgn_GipN = Convert.ToInt32(gipInfo[0]);
                            }

                            if (element.HasAttribute("gipAddress"))
                                bml.BarLogPlgn_GipAddr = Convert.ToInt32(element.GetAttribute("gipAddress"));
                            else if (gipInfo.Count > 0)
                            {
                                if (gipInfo[1] == "")
                                {
                                    blo.DltBrLogPlgns(BarModelID);
                                    comretvalues.Comm_ErrorDesc = xmlError;
                                    return comretvalues;

                                }
                                bml.BarLogPlgn_GipAddr = Convert.ToInt32(gipInfo[1]);
                            }
                            else
                            {
                                gipInfo = getGipInfo(description, elementType);
                                if (gipInfo[1] == "")
                                {
                                    blo.DltBrLogPlgns(BarModelID);
                                    comretvalues.Comm_ErrorDesc = xmlError;
                                    return comretvalues;

                                }
                                bml.BarLogPlgn_GipAddr = Convert.ToInt32(gipInfo[1]);
                            }

                            if (element.HasAttribute("name"))
                                bml.BarLogPlgn_Name = element.GetAttribute("name");
                            else if (gipInfo.Count > 0)
                            {
                                if (gipInfo[2] == "")
                                {
                                    blo.DltBrLogPlgns(BarModelID);
                                    comretvalues.Comm_ErrorDesc = xmlError;
                                    return comretvalues;

                                }
                                bml.BarLogPlgn_Name = gipInfo[2];
                            }
                            else
                            {
                                gipInfo = getGipInfo(description, elementType);
                                if (gipInfo[2] == "")
                                {
                                    blo.DltBrLogPlgns(BarModelID);
                                    comretvalues.Comm_ErrorDesc = xmlError;
                                    return comretvalues;
                                }
                                bml.BarLogPlgn_Name = gipInfo[2];
                            }


                            LstBml.Add(bml);
                            cmrt = blo.SvBrMdlLgclPlgn(LstBml);

                            if (cmrt.Comm_ErrorDesc.Split("|")[0] == "-1")
                            {
                                LstResult.Add("Bar Model Logical Plugin - " + elementType + " - " + blo.DltBrLogPlgns(BarModelID).Comm_ErrorDesc);
                                blo.DltBrLogPlgns(BarModelID);
                                comretvalues.Comm_ErrorDesc = dbError;
                                return comretvalues;

                            }

                            int BarLogPlgnID = Convert.ToInt32(cmrt.Comm_ErrorDesc.Split("|")[0]);

                            LstResult.Add("Bar Model Logical Plugin - " + elementType + " - " + cmrt.Comm_ErrorDesc);


                            cmrt = blo.GetBarModelLogicalPluginDescInfo(bml);

                            LstResult.Add("descriptnconfg - " + bml.BarLogPlgn_Name + " - " + cmrt.Comm_ErrorDesc);

                            if (BarModel_Model.LstDescphyconfg.Count == 0)
                            {
                                DescriptnPhyConfg dpc = new();

                                dpc.DesPhyCnfg_NameVal = bml.BarLogPlgn_GipN.ToString();
                                dpc.LstDescphyconfgdtls = new();

                                Descprtnphyconfgdtls dpcd = new();

                                if (cmrt.Comm_ErrorDesc.Split("|")[0] != "-1")
                                {
                                    dpcd.Descnfg_Desc = cmrt.Comm_ErrorDesc.Split("|")[1];
                                    dpcd.DesPhyCnfgDtl_DescnfgID = Convert.ToInt32(cmrt.Comm_ErrorDesc.Split("|")[0]);
                                }
                                else
                                {
                                    //dpcd.Descnfg_Desc = bml.BarLogPlgn_Name;
                                    blo.DltBrLogPlgns(BarModelID);

                                    comretvalues.Comm_ErrorDesc = dbError;
                                    return comretvalues;
                                }

                                dpc.LstDescphyconfgdtls.Add(dpcd);

                                BarModel_Model.LstDescphyconfg.Add(dpc);
                            }
                            else
                            {
                                int checker = 0;
                                foreach (var x in BarModel_Model.LstDescphyconfg)
                                {
                                    if (x.DesPhyCnfg_NameVal == bml.BarLogPlgn_GipN.ToString())
                                    {
                                        Descprtnphyconfgdtls dpcd = new();
                                        if (cmrt.Comm_ErrorDesc.Split("|")[0] != "-1")
                                        {
                                            dpcd.Descnfg_Desc = cmrt.Comm_ErrorDesc.Split("|")[1];
                                            dpcd.DesPhyCnfgDtl_DescnfgID = Convert.ToInt32(cmrt.Comm_ErrorDesc.Split("|")[0]);
                                        }
                                        else
                                        {
                                            //dpcd.Descnfg_Desc = bml.BarLogPlgn_Name;
                                            blo.DltBrLogPlgns(BarModelID);
                                            comretvalues.Comm_ErrorDesc = dbError;
                                            return comretvalues;
                                        }
                                        x.LstDescphyconfgdtls.Add(dpcd);
                                        checker++;
                                        break;
                                    }
                                }
                                if (checker == 0)
                                {
                                    Descprtnphyconfgdtls dpcd = new();
                                    DescriptnPhyConfg dpc = new();

                                    dpc.DesPhyCnfg_NameVal = bml.BarLogPlgn_GipN.ToString();
                                    dpc.LstDescphyconfgdtls = new();

                                    if (cmrt.Comm_ErrorDesc.Split("|")[0] != "-1")
                                    {
                                        dpcd.Descnfg_Desc = cmrt.Comm_ErrorDesc.Split("|")[1];
                                        dpcd.DesPhyCnfgDtl_DescnfgID = Convert.ToInt32(cmrt.Comm_ErrorDesc.Split("|")[0]);
                                    }
                                    else
                                    {
                                        //dpcd.Descnfg_Desc = bml.BarLogPlgn_Name;
                                        blo.DltBrLogPlgns(BarModelID);
                                        comretvalues.Comm_ErrorDesc = dbError;
                                        return comretvalues;
                                    }

                                    dpc.LstDescphyconfgdtls.Add(dpcd);

                                    BarModel_Model.LstDescphyconfg.Add(dpc);
                                }
                            }

                            int lognum = getLogicalPluginNum(description, bml.BarLogPlgn_Name);
                            if (lognum > 0)
                            {
                                DescriptnLogConfg dlc = new();

                                dlc.DesLgCnfg_NameVal = lognum.ToString();
                                dlc.LstDesclogconfgdtls = new();

                                Descprtnlogconfgdtls dlcd = new();

                                if (cmrt.Comm_ErrorDesc.Split("|")[0] != "-1")
                                {
                                    dlcd.Descnfg_Desc = cmrt.Comm_ErrorDesc.Split("|")[1];
                                    dlcd.DesLgCnfgDtl_DescnfgID = Convert.ToInt32(cmrt.Comm_ErrorDesc.Split("|")[0]);
                                }
                                else
                                {
                                    //dlcd.Descnfg_Desc = bml.BarLogPlgn_Name;
                                    blo.DltBrLogPlgns(BarModelID);
                                    comretvalues.Comm_ErrorDesc = dbError;
                                    return comretvalues;
                                }

                                dlc.LstDesclogconfgdtls.Add(dlcd);

                                BarModel_Model.LstDesclogconfg.Add(dlc);
                            }
                            else
                            {
                                blo.DltBrLogPlgns(BarModelID);
                                comretvalues.Comm_ErrorDesc = xmlError;
                                return comretvalues;
                            }

                            if (String.IsNullOrEmpty(brmdllkupobj.ErrorDesc))
                            {

                                if (element.HasAttributes)
                                {
                                    essentlconfg esntl = new();
                                    esntl.EssplgnDesc = elementType;
                                    foreach (var esp in brmdllkupobj.LstEssentlplgn)
                                    {
                                        if (esp.EssplgnDesc == elementType)
                                        {
                                            esntl.Esscnfg_EssplgnID = esp.Esscnfg_EssplgnID;
                                            break;
                                        }
                                    }
                                    if (esntl.Esscnfg_EssplgnID == 0)
                                    {
                                        blo.DltBrLogPlgns(BarModelID);
                                        comretvalues.Comm_ErrorDesc = dbError;
                                        return comretvalues;
                                    }

                                    esntl.Lstessplgndtlsdtls = new();
                                    foreach (XmlAttribute attr in element.Attributes)
                                    {
                                        essentlplgndtls plgndtls = new();
                                        plgndtls.EssplgnDesc = attr.Name;
                                        plgndtls.EssplgnDtls_Val = attr.Value;
                                        foreach (var espc in brmdllkupobj.LstEssentlplgn)
                                        {
                                            if (espc.EssplgnDesc == elementType && espc.Esscnfg_Desc == attr.Name)
                                            {
                                                plgndtls.EssplgnDtls_EsscnfgID = espc.EsscnfgID;
                                                esntl.Lstessplgndtlsdtls.Add(plgndtls);
                                                break;
                                            }
                                        }
                                        if (plgndtls.EssplgnDtls_EsscnfgID == 0)
                                        {
                                            blo.DltBrLogPlgns(BarModelID);

                                            comretvalues.Comm_ErrorDesc = dbError;
                                            return comretvalues;
                                        }
                                    }
                                    BarModel_Model.Lstessntlconfg.Add(esntl);
                                }

                            }
                            else
                            {
                                blo.DltBrLogPlgns(BarModelID);
                                comretvalues.Comm_ErrorDesc = dbError;
                                return comretvalues;
                            }

                            if (elementType == "directCommPlugin")
                            {
                                BarModelLogicalPluginDirectcomm dc = new();

                                dc.BarLogPlgnId = BarLogPlgnID;

                                if (element.HasAttribute("hostCommTimeout"))
                                    dc.BarLogPlgnDc_HostCommTimeout = element.GetAttribute("hostCommTimeout");
                                if (element.HasAttribute("directConnectTime"))
                                    dc.BarLogPlgnDc_DirectConnectTime = element.GetAttribute("directConnectTime");

                                cmrt = blo.SvBrLogPlgnDc(dc);
                                LstResult.Add(elementType + " - " + cmrt.Comm_ErrorDesc);
                                if (cmrt.Comm_ErrorDesc.Contains("-1"))
                                {
                                    blo.DltBrLogPlgns(BarModelID);
                                    comretvalues.Comm_ErrorDesc = dbError;
                                    return comretvalues;
                                }
                            }
                            else if (elementType == "dataStorePlugin")
                            {
                                BarModelLogicalPluginDatastore ds = new();
                                ds.BarLogPlgnId = BarLogPlgnID;

                                if (element.HasAttribute("maxEventSpace"))
                                    ds.BarLogPlgnDs_MaxEventSpace = element.GetAttribute("maxEventSpace");

                                cmrt = blo.SvBrLogPlgnDs(ds);
                                LstResult.Add(elementType + " - " + cmrt.Comm_ErrorDesc);
                                if (cmrt.Comm_ErrorDesc.Contains("-1"))
                                {
                                    blo.DltBrLogPlgns(BarModelID);
                                    comretvalues.Comm_ErrorDesc = dbError;
                                    return comretvalues;
                                }

                            }
                            else if (elementType == "globalPlugin")
                            {
                                BarModelLogicalPluginGlobal gbl = new();
                                gbl.BarLogPlgnId = BarLogPlgnID;

                                if (element.HasAttribute("barIdentifier"))
                                    gbl.BarLogPlgnGbl_BarIdentifier = element.GetAttribute("barIdentifier");

                                cmrt = blo.SvBrLogPlgnGbl(gbl);
                                LstResult.Add(elementType + " - " + cmrt.Comm_ErrorDesc);
                                if (cmrt.Comm_ErrorDesc.Contains("-1"))
                                {
                                    blo.DltBrLogPlgns(BarModelID);
                                    comretvalues.Comm_ErrorDesc = dbError;
                                    return comretvalues;
                                }

                            }
                            else if (elementType == "powerPlugin")
                            {

                                BarModelLogicalPluginPower pwr = new();
                                pwr.BarLogPlgnId = BarLogPlgnID;

                                pwr.BarLogPlgnPwr_BatteryThreshold = "29.0";
                                pwr.BarLogPlgnPwr_ShutdownDelay = "0";

                                if (element.HasAttribute("batteryThreshold"))
                                    pwr.BarLogPlgnPwr_BatteryThreshold = element.GetAttribute("batteryThreshold");
                                if (element.HasAttribute("shutdownDelay"))
                                    pwr.BarLogPlgnPwr_ShutdownDelay = element.GetAttribute("shutdownDelay");

                                cmrt = blo.SvBrLogPlgnPwr(pwr);
                                LstResult.Add(elementType + " - " + cmrt.Comm_ErrorDesc);
                                if (cmrt.Comm_ErrorDesc.Contains("-1"))
                                {
                                    blo.DltBrLogPlgns(BarModelID);
                                    comretvalues.Comm_ErrorDesc = dbError;
                                    return comretvalues;
                                }

                            }
                            unitIndex++;
                        }
                    }

                    // Optional Plugins Code
                    XmlNodeList optionalPlugins = documentElement.SelectSingleNode("optionalPlugins").ChildNodes;
                    for (int i = 0; i < optionalPlugins.Count; i++)
                    {
                        List<BarModelLogicalPlugin> LstBml = new();
                        BarModelLogicalPlugin bml = new();
                        XmlNode child = optionalPlugins[i];
                        if (child.NodeType == XmlNodeType.Element)
                        {
                            XmlElement element = child as XmlElement;
                            string elementType = element.Name;

                            List<string> gipInfo = new();

                            bml.BarModelID = BarModelID;
                            bml.BarLogPlgn_UnitIndex = unitIndex;
                            bml.BarLogPlgn_PluginType = elementType;

                            if (element.HasAttribute("gipNumber"))
                                bml.BarLogPlgn_GipN = Convert.ToInt32(element.GetAttribute("gipNumber"));
                            else
                            {
                                gipInfo = getGipInfo(description, elementType);
                                if (gipInfo[0] == "")
                                {
                                    blo.DltBrLogPlgns(BarModelID);
                                    comretvalues.Comm_ErrorDesc = xmlError;
                                    return comretvalues;
                                }
                                bml.BarLogPlgn_GipN = Convert.ToInt32(gipInfo[0]);
                            }

                            if (element.HasAttribute("gipAddress"))
                                bml.BarLogPlgn_GipAddr = Convert.ToInt32(element.GetAttribute("gipAddress"));
                            else if (gipInfo.Count > 0)
                            {
                                if (gipInfo[1] == "")
                                {
                                    blo.DltBrLogPlgns(BarModelID);
                                    comretvalues.Comm_ErrorDesc = xmlError;
                                    return comretvalues;

                                }
                                bml.BarLogPlgn_GipAddr = Convert.ToInt32(gipInfo[1]);
                            }
                            else
                            {
                                gipInfo = getGipInfo(description, elementType);
                                if (gipInfo[1] == "")
                                {
                                    blo.DltBrLogPlgns(BarModelID);
                                    comretvalues.Comm_ErrorDesc = xmlError;
                                    return comretvalues;

                                }
                                bml.BarLogPlgn_GipAddr = Convert.ToInt32(gipInfo[1]);
                            }

                            if (element.HasAttribute("name"))
                                bml.BarLogPlgn_Name = element.GetAttribute("name");
                            else if (gipInfo.Count > 0)
                            {
                                if (gipInfo[2] == "")
                                {
                                    blo.DltBrLogPlgns(BarModelID);
                                    comretvalues.Comm_ErrorDesc = xmlError;
                                    return comretvalues;
                                }
                                bml.BarLogPlgn_Name = gipInfo[2];
                            }
                            else
                            {
                                gipInfo = getGipInfo(description, elementType);
                                if (gipInfo[2] == "")
                                {
                                    blo.DltBrLogPlgns(BarModelID);
                                    comretvalues.Comm_ErrorDesc = xmlError;
                                    return comretvalues;
                                }
                                bml.BarLogPlgn_Name = gipInfo[2];
                            }

                            if (element.HasAttribute("depth"))
                                bml.BarLogPgn_Depth = Convert.ToInt32(element.GetAttribute("depth"));

                            if (element.HasAttribute("width"))
                                bml.BarLogPgn_Width = Convert.ToInt32(element.GetAttribute("width"));


                            LstBml.Add(bml);
                            cmrt = blo.SvBrMdlLgclPlgn(LstBml);

                            if (cmrt.Comm_ErrorDesc.Split("|")[0] == "-1")
                            {
                                LstResult.Add("Bar Model Logical Plugin - " + elementType + " - " + blo.DltBrLogPlgns(BarModelID).Comm_ErrorDesc);
                                blo.DltBrLogPlgns(BarModelID);
                                comretvalues.Comm_ErrorDesc = dbError;
                                return comretvalues;

                            }
                            int BarLogPlgnID = Convert.ToInt32(cmrt.Comm_ErrorDesc.Split("|")[0]);

                            LstResult.Add("Bar Model Logical Plugin - " + elementType + " - " + cmrt.Comm_ErrorDesc);

                            if (elementType != "doorPlugin")
                            {
                                cmrt = blo.GetBarModelLogicalPluginDescInfo(bml);
                                LstResult.Add("descriptnconfg - " + bml.BarLogPlgn_Name + " - " + cmrt.Comm_ErrorDesc);
                            }
                            else
                            {
                                string door_name = " ";
                                string door_lockType = " ";

                                if (element.HasAttributes)
                                {
                                    foreach (XmlAttribute attr in element.Attributes)
                                    {
                                        if (attr.Name == "name")
                                        {
                                            door_name = attr.Value;
                                        }

                                        if (attr.Name == "lockType")
                                        {
                                            door_lockType = attr.Value;
                                        }

                                    }
                                }
                                //if (door_lockType == "NoLock")
                                //{
                                //    bml.BarLogPlgn_Name = "Door (" + door_name.Replace("door", "").ToLower().Trim() + ", no lock)";
                                //}
                                //else
                                //{
                                //    bml.BarLogPlgn_Name = "Door (" + door_name.Replace("door", "").ToLower().Trim() + ", with lock)";

                                //}
                                //bml.BarLogPlgn_Name = getDoorDesc(description, bml.BarLogPlgn_GipN, "door");
                                bml.BarLogPlgn_Name = door_name;
                                if (bml.BarLogPlgn_Name == "")
                                {
                                    blo.DltBrLogPlgns(BarModelID);
                                    comretvalues.Comm_ErrorDesc = xmlError;
                                    return comretvalues;

                                }
                                cmrt = blo.GetBarModelLogicalPluginDescInfo(bml);
                                LstResult.Add("descriptnconfg - " + bml.BarLogPlgn_Name + " - " + cmrt.Comm_ErrorDesc);
                            }


                            if (BarModel_Model.LstDescphyconfg.Count == 0)
                            {

                                DescriptnPhyConfg dpc = new();

                                dpc.DesPhyCnfg_NameVal = bml.BarLogPlgn_GipN.ToString();
                                dpc.LstDescphyconfgdtls = new();

                                Descprtnphyconfgdtls dpcd = new();

                                if (cmrt.Comm_ErrorDesc.Split("|")[0] != "-1")
                                {
                                    dpcd.Descnfg_Desc = cmrt.Comm_ErrorDesc.Split("|")[1];
                                    dpcd.DesPhyCnfgDtl_DescnfgID = Convert.ToInt32(cmrt.Comm_ErrorDesc.Split("|")[0]);
                                }
                                else
                                {
                                    //dpcd.Descnfg_Desc = bml.BarLogPlgn_Name;	
                                    blo.DltBrLogPlgns(BarModelID);
                                    comretvalues.Comm_ErrorDesc = dbError;
                                    return comretvalues;

                                }

                                dpc.LstDescphyconfgdtls.Add(dpcd);

                                BarModel_Model.LstDescphyconfg.Add(dpc);
                            }
                            else
                            {
                                int checker = 0;
                                foreach (var x in BarModel_Model.LstDescphyconfg)
                                {
                                    if (x.DesPhyCnfg_NameVal == bml.BarLogPlgn_GipN.ToString())
                                    {
                                        Descprtnphyconfgdtls dpcd = new();
                                        if (cmrt.Comm_ErrorDesc.Split("|")[0] != "-1")
                                        {
                                            dpcd.Descnfg_Desc = cmrt.Comm_ErrorDesc.Split("|")[1];
                                            dpcd.DesPhyCnfgDtl_DescnfgID = Convert.ToInt32(cmrt.Comm_ErrorDesc.Split("|")[0]);
                                        }
                                        else
                                        {
                                            //dpcd.Descnfg_Desc = bml.BarLogPlgn_Name;	
                                            blo.DltBrLogPlgns(BarModelID);
                                            comretvalues.Comm_ErrorDesc = dbError + " | " + cmrt.Comm_ErrorDesc;
                                            return comretvalues;

                                        }
                                        x.LstDescphyconfgdtls.Add(dpcd);
                                        checker++;
                                        break;
                                    }
                                }
                                if (checker == 0)
                                {
                                    Descprtnphyconfgdtls dpcd = new();
                                    DescriptnPhyConfg dpc = new();

                                    dpc.DesPhyCnfg_NameVal = bml.BarLogPlgn_GipN.ToString();
                                    dpc.LstDescphyconfgdtls = new();

                                    if (cmrt.Comm_ErrorDesc.Split("|")[0] != "-1")
                                    {
                                        dpcd.Descnfg_Desc = cmrt.Comm_ErrorDesc.Split("|")[1];
                                        dpcd.DesPhyCnfgDtl_DescnfgID = Convert.ToInt32(cmrt.Comm_ErrorDesc.Split("|")[0]);
                                    }
                                    else
                                    {
                                        //dpcd.Descnfg_Desc = bml.BarLogPlgn_Name;	
                                        blo.DltBrLogPlgns(BarModelID);
                                        comretvalues.Comm_ErrorDesc = dbError;
                                        return comretvalues;

                                    }

                                    dpc.LstDescphyconfgdtls.Add(dpcd);

                                    BarModel_Model.LstDescphyconfg.Add(dpc);
                                }
                            }
                            //getLogicalPluginNumber New method
                            Comretvalues BarLogPlgn_Name_cmrt = new Comretvalues();
                            BarLogPlgn_Name_cmrt = blo.GetBarModelLogicalPluginDescInfo(bml);
                            string BarLogPlgn_Name_string = BarLogPlgn_Name_cmrt.Comm_ErrorDesc.Split("|")[1];
                            int lognum = getLogicalPluginNum(description, BarLogPlgn_Name_string);
                            if (lognum > 0)
                            {
                                DescriptnLogConfg dlc = new();

                                dlc.DesLgCnfg_NameVal = lognum.ToString();
                                dlc.LstDesclogconfgdtls = new();

                                Descprtnlogconfgdtls dlcd = new();

                                if (cmrt.Comm_ErrorDesc.Split("|")[0] != "-1")
                                {
                                    dlcd.Descnfg_Desc = cmrt.Comm_ErrorDesc.Split("|")[1];
                                    dlcd.DesLgCnfgDtl_DescnfgID = Convert.ToInt32(cmrt.Comm_ErrorDesc.Split("|")[0]);
                                }
                                else
                                {
                                    //dlcd.Descnfg_Desc = bml.BarLogPlgn_Name;	
                                    blo.DltBrLogPlgns(BarModelID);
                                    comretvalues.Comm_ErrorDesc = dbError;
                                    return comretvalues;

                                }

                                dlc.LstDesclogconfgdtls.Add(dlcd);

                                BarModel_Model.LstDesclogconfg.Add(dlc);
                            }
                            else
                            {
                                blo.DltBrLogPlgns(BarModelID);
                                comretvalues.Comm_ErrorDesc = xmlError;
                                return comretvalues;

                            }

                            if (elementType == "bluetoothCommPlugin")
                            {
                                BarModelLogicalPluginBluetooth bt = new();


                                bt.BarLogPlgnId = BarLogPlgnID;
                                bt.BarLogPlgnBle_HostCommTimeout = "200";


                                if (element.HasAttribute("hostCommTimeout"))
                                {
                                    bt.BarLogPlgnBle_HostCommTimeout = element.GetAttribute("hostCommTimeout");
                                }

                                cmrt = blo.SvBrLogPlgnBle(bt);
                                LstResult.Add(elementType + " - " + cmrt.Comm_ErrorDesc);

                                if (cmrt.Comm_ErrorDesc.Contains("-1"))
                                {
                                    blo.DltBrLogPlgns(BarModelID);
                                    comretvalues.Comm_ErrorDesc = dbError;
                                    return comretvalues;

                                }

                                if (element.HasAttributes)
                                {
                                    foreach (XmlAttribute attr in element.Attributes)
                                    {
                                        bltthcommplgn btplgn = new();
                                        btplgn.OptinlplgnDesc = attr.Name;
                                        btplgn.BltCmplgn_Val = attr.Value;
                                        foreach (var esp in brmdllkupobj.LstOptinlplgn)
                                        {
                                            if (esp.OptinlplgnDesc == attr.Name)
                                            {
                                                btplgn.BltCmplgn_OptinlplgnID = esp.OptinlplgnID;
                                                break;
                                            }
                                        }
                                        if (btplgn.BltCmplgn_OptinlplgnID == 0)
                                        {
                                            blo.DltBrLogPlgns(BarModelID);
                                            comretvalues.Comm_ErrorDesc = dbError;
                                            return comretvalues;

                                        }
                                        BarModel_Model.Lstbltthcommplgn.Add(btplgn);
                                    }
                                }
                            }

                            else if (elementType == "xportCommPlugin")
                            {
                                BarModelLogicalPluginXportcomm xp = new();

                                xp.BarLogPlgnId = BarLogPlgnID;
                                xp.BarLogPlgnXp_HostCommTimeout = "200";
                                xp.BarLogPlgnXp_HostCommFailTime = "0";
                                xp.BarLogPlgnXp_EventPollTime = "10";
                                xp.BarLogPlgnXp_HostIPAddress = "0.0.0.0";
                                xp.BarLogPlgnXp_HostPort = "0";
                                xp.BarLogPlgnXp_RegisterPeriod = "10";
                                xp.BarLogPlgnXp_PluginIPAddress = "0.0.0.0";
                                xp.BarLogPlgnXp_HostNBits = "0";
                                xp.BarLogPlgnXp_GatewayIPAddress = "0.0.0.0";
                                xp.BarLogPlgnXp_SecurityEnables = "0";

                                if (element.HasAttribute("hostCommTimeout"))
                                {
                                    xp.BarLogPlgnXp_HostCommTimeout = element.GetAttribute("hostCommTimeout");
                                }
                                if (element.HasAttribute("hostCommFailTime"))
                                {
                                    xp.BarLogPlgnXp_HostCommFailTime = element.GetAttribute("hostCommFailTime");
                                }
                                if (element.HasAttribute("eventPollTime"))
                                {
                                    xp.BarLogPlgnXp_EventPollTime = element.GetAttribute("eventPollTime");
                                }
                                if (element.HasAttribute("hostIPAddress"))
                                {
                                    xp.BarLogPlgnXp_HostIPAddress = element.GetAttribute("hostIPAddress");
                                }
                                if (element.HasAttribute("hostPort"))
                                {
                                    xp.BarLogPlgnXp_HostPort = element.GetAttribute("hostPort");
                                }
                                if (element.HasAttribute("registerPeriod"))
                                {
                                    xp.BarLogPlgnXp_RegisterPeriod = element.GetAttribute("registerPeriod");
                                }
                                if (element.HasAttribute("pluginIPAddress"))
                                {
                                    xp.BarLogPlgnXp_PluginIPAddress = element.GetAttribute("pluginIPAddress");
                                }
                                if (element.HasAttribute("hostNBits"))
                                {
                                    xp.BarLogPlgnXp_HostNBits = element.GetAttribute("hostNBits");
                                }
                                if (element.HasAttribute("gatewayIPAddress"))
                                {
                                    xp.BarLogPlgnXp_GatewayIPAddress = element.GetAttribute("gatewayIPAddress");
                                }
                                if (element.HasAttribute("securityEnables"))
                                {
                                    xp.BarLogPlgnXp_SecurityEnables = element.GetAttribute("securityEnables");
                                }

                                cmrt = blo.SvBrLogPlgnXp(xp);
                                LstResult.Add(elementType + " - " + cmrt.Comm_ErrorDesc);

                                if (cmrt.Comm_ErrorDesc.Contains("-1"))
                                {
                                    blo.DltBrLogPlgns(BarModelID);
                                    comretvalues.Comm_ErrorDesc = dbError;
                                    return comretvalues;

                                }

                                if (element.HasAttributes)
                                {
                                    foreach (XmlAttribute attr in element.Attributes)
                                    {
                                        xportcommplgn xpplgn = new();
                                        xpplgn.OptinlplgnDesc = attr.Name;
                                        xpplgn.XprtCmPlgn_Val = attr.Value;
                                        foreach (var esp in brmdllkupobj.LstOptinlplgn)
                                        {
                                            if (esp.OptinlplgnDesc == attr.Name)
                                            {
                                                xpplgn.XprtCmPlgn_OptinlplgnID = esp.OptinlplgnID;
                                                break;
                                            }
                                        }
                                        if (xpplgn.XprtCmPlgn_OptinlplgnID == 0)
                                        {
                                            blo.DltBrLogPlgns(BarModelID);
                                            comretvalues.Comm_ErrorDesc = dbError;
                                            return comretvalues;

                                        }
                                        BarModel_Model.Lstxportcommplgn.Add(xpplgn);
                                    }
                                }

                            }


                            else if (elementType == "doorPlugin")
                            {
                                BarModelLogicalPluginDoor dr = new();

                                dr.BarLogPlgnId = BarLogPlgnID;
                                dr.BarLogPlgnDr_HasLock = "true";
                                dr.BarLogPlgnDr_HasLights = "true";
                                dr.BarLogPlgnDr_LockType = "";
                                dr.BarLogPlgnDr_DoorCloseDelay = "10";
                                dr.BarLogPlgnDr_MaxLockingTime = "10";
                                dr.BarLogPlgnDr_MaxUnlockingTime = "10";
                                dr.BarLogPlgnDr_ExtraLockingTime = "0";
                                dr.BarLogPlgnDr_ExtraUnlockingTime = "0";
                                dr.BarLogPlgnDr_LockOnMainsFailTime = "0";
                                dr.BarLogPlgnDr_LockOnCommFailTime = "0";
                                dr.BarLogPlgnDr_UnlockOnOpen = "0";
                                dr.BarLogPlgnDr_InteriorLightLevel = "10";
                                dr.BarLogPlgnDr_ExteriorLightLevel = "10";

                                if (element.HasAttribute("hasLock"))
                                {
                                    dr.BarLogPlgnDr_HasLock = element.GetAttribute("hasLock");
                                }
                                if (element.HasAttribute("hasLights"))
                                {
                                    dr.BarLogPlgnDr_HasLights = element.GetAttribute("hasLights");
                                }
                                if (element.HasAttribute("lockType"))
                                {
                                    dr.BarLogPlgnDr_LockType = element.GetAttribute("lockType");
                                }
                                if (element.HasAttribute("doorCloseDelay"))
                                {
                                    dr.BarLogPlgnDr_DoorCloseDelay = element.GetAttribute("doorCloseDelay");
                                }
                                if (element.HasAttribute("maxLockingTime"))
                                {
                                    dr.BarLogPlgnDr_MaxLockingTime = element.GetAttribute("maxLockingTime");
                                }
                                if (element.HasAttribute("maxUnlockingTime"))
                                {
                                    dr.BarLogPlgnDr_MaxUnlockingTime = element.GetAttribute("maxUnlockingTime");
                                }
                                if (element.HasAttribute("extraLockingTime"))
                                {
                                    dr.BarLogPlgnDr_ExtraLockingTime = element.GetAttribute("extraLockingTime");
                                }
                                if (element.HasAttribute("extraUnlockingTime"))
                                {
                                    dr.BarLogPlgnDr_ExtraUnlockingTime = element.GetAttribute("extraUnlockingTime");
                                }
                                if (element.HasAttribute("lockOnMainsFailTime"))
                                {
                                    dr.BarLogPlgnDr_LockOnMainsFailTime = element.GetAttribute("lockOnMainsFailTime");
                                }
                                if (element.HasAttribute("lockOnCommFailTime"))
                                {
                                    dr.BarLogPlgnDr_LockOnCommFailTime = element.GetAttribute("lockOnCommFailTime");
                                }
                                if (element.HasAttribute("unlockOnOpen"))
                                {
                                    dr.BarLogPlgnDr_UnlockOnOpen = element.GetAttribute("unlockOnOpen");
                                }
                                if (element.HasAttribute("interiorLightLevel"))
                                {
                                    dr.BarLogPlgnDr_InteriorLightLevel = element.GetAttribute("interiorLightLevel");
                                }
                                if (element.HasAttribute("exteriorLightLevel"))
                                {
                                    dr.BarLogPlgnDr_ExteriorLightLevel = element.GetAttribute("exteriorLightLevel");
                                }

                                cmrt = blo.SvBrLogPlgnDr(dr);
                                LstResult.Add(elementType + " - " + cmrt.Comm_ErrorDesc);

                                if (cmrt.Comm_ErrorDesc.Contains("-1"))
                                {
                                    blo.DltBrLogPlgns(BarModelID);
                                    comretvalues.Comm_ErrorDesc = dbError;
                                    return comretvalues;

                                }

                                if (element.HasAttributes)
                                {
                                    foreach (XmlAttribute attr in element.Attributes)
                                    {
                                        doorplugindtls drplgn = new();
                                        drplgn.Doorplgn_Desc = attr.Name;
                                        drplgn.DoorplgnDtls_Val = attr.Value;
                                        foreach (var esp in brmdllkupobj.LstDoorplgn)
                                        {
                                            if (esp.Doorplgn_Desc == attr.Name)
                                            {
                                                drplgn.DoorplgnID = esp.DoorplgnID;
                                                break;
                                            }
                                        }
                                        if (drplgn.DoorplgnID == 0)
                                        {
                                            blo.DltBrLogPlgns(BarModelID);
                                            comretvalues.Comm_ErrorDesc = dbError;
                                            return comretvalues;

                                        }
                                        BarModel_Model.Lstdoorplgndtls.Add(drplgn);
                                    }
                                }

                            }
                            else if (elementType == "wiportCommPlugin")
                            {

                                BarModelLogicalPluginWiportcomm wip = new();

                                wip.BarLogPlgnId = BarLogPlgnID;
                                wip.BarLogPlgnWip_HostCommTimeout = "200";
                                wip.BarLogPlgnWip_HostCommFailTime = "0";
                                wip.BarLogPlgnWip_EventPollTime = "10";
                                wip.BarLogPlgnWip_HostIPAddress = "0.0.0.0";
                                wip.BarLogPlgnWip_HostPort = "0";
                                wip.BarLogPlgnWip_RegisterPeriod = "10";
                                wip.BarLogPlgnWip_PluginIPAddress = "0.0.0.0";
                                wip.BarLogPlgnWip_HostNBits = "0";
                                wip.BarLogPlgnWip_GatewayIPAddress = "0.0.0.0";
                                wip.BarLogPlgnWip_SecurityEnables = "0";

                                if (element.HasAttribute("hostCommTimeout"))
                                {
                                    wip.BarLogPlgnWip_HostCommTimeout = element.GetAttribute("hostCommTimeout");
                                }

                                if (element.HasAttribute("hostCommFailTime"))
                                {
                                    wip.BarLogPlgnWip_HostCommFailTime = element.GetAttribute("hostCommFailTime");
                                }
                                if (element.HasAttribute("eventPollTime"))
                                {
                                    wip.BarLogPlgnWip_EventPollTime = element.GetAttribute("eventPollTime");
                                }
                                if (element.HasAttribute("hostIPAddress"))
                                {
                                    wip.BarLogPlgnWip_HostIPAddress = element.GetAttribute("hostIPAddress");
                                }
                                if (element.HasAttribute("hostPort"))
                                {
                                    wip.BarLogPlgnWip_HostPort = element.GetAttribute("hostPort");
                                }
                                if (element.HasAttribute("registerPeriod"))
                                {
                                    wip.BarLogPlgnWip_RegisterPeriod = element.GetAttribute("registerPeriod");
                                }
                                if (element.HasAttribute("pluginIPAddress"))
                                {
                                    wip.BarLogPlgnWip_PluginIPAddress = element.GetAttribute("pluginIPAddress");
                                }
                                if (element.HasAttribute("hostNBits"))
                                {
                                    wip.BarLogPlgnWip_HostNBits = element.GetAttribute("hostNBits");
                                }
                                if (element.HasAttribute("gatewayIPAddress"))
                                {
                                    wip.BarLogPlgnWip_GatewayIPAddress = element.GetAttribute("gatewayIPAddress");
                                }
                                if (element.HasAttribute("securityEnables"))
                                {
                                    wip.BarLogPlgnWip_SecurityEnables = element.GetAttribute("securityEnables");
                                }

                                cmrt = blo.SvBrLogPlgnWip(wip);
                                LstResult.Add(elementType + " - " + cmrt.Comm_ErrorDesc);

                                if (cmrt.Comm_ErrorDesc.Contains("-1"))
                                {
                                    blo.DltBrLogPlgns(BarModelID);
                                    comretvalues.Comm_ErrorDesc = dbError;
                                    return comretvalues;

                                }

                                if (element.HasAttributes)
                                {
                                    foreach (XmlAttribute attr in element.Attributes)
                                    {
                                        xportcommplgn xpplgn = new();
                                        xpplgn.OptinlplgnDesc = attr.Name;
                                        xpplgn.XprtCmPlgn_Val = attr.Value;
                                        foreach (var esp in brmdllkupobj.LstOptinlplgn)
                                        {
                                            if (esp.OptinlplgnDesc == attr.Name)
                                            {
                                                xpplgn.XprtCmPlgn_OptinlplgnID = esp.OptinlplgnID;
                                                break;
                                            }
                                        }
                                        if (xpplgn.XprtCmPlgn_OptinlplgnID == 0)
                                        {
                                            blo.DltBrLogPlgns(BarModelID);
                                            comretvalues.Comm_ErrorDesc = dbError;
                                            return comretvalues;
                                        }
                                        BarModel_Model.Lstxportcommplgn.Add(xpplgn);
                                    }
                                }

                            }
                            else if (elementType == "zigbeeCommPlugin")
                            {

                                BarModelLogicalPluginZigbeecomm Zig = new();

                                Zig.BarLogPlgnId = BarLogPlgnID;
                                Zig.BarLogPlgnZig_HostCommTimeout = "200";
                                Zig.BarLogPlgnZig_HostCommFailTime = "0";
                                Zig.BarLogPlgnZig_EventPollTime = "10";
                                Zig.BarLogPlgnZig_HostIPAddress = "0.0.0.0";
                                Zig.BarLogPlgnZig_HostPort = "0";
                                Zig.BarLogPlgnZig_RegisterPeriod = "10";
                                Zig.BarLogPlgnZig_PluginIPAddress = "0.0.0.0";
                                Zig.BarLogPlgnZig_HostNBits = "0";
                                Zig.BarLogPlgnZig_GatewayIPAddress = "0.0.0.0";
                                Zig.BarLogPlgnZig_SecurityEnables = "0";

                                if (element.HasAttribute("hostCommTimeout"))
                                {
                                    Zig.BarLogPlgnZig_HostCommTimeout = element.GetAttribute("hostCommTimeout");
                                }

                                if (element.HasAttribute("hostCommFailTime"))
                                {
                                    Zig.BarLogPlgnZig_HostCommFailTime = element.GetAttribute("hostCommFailTime");
                                }
                                if (element.HasAttribute("eventPollTime"))
                                {
                                    Zig.BarLogPlgnZig_EventPollTime = element.GetAttribute("eventPollTime");
                                }
                                if (element.HasAttribute("hostIPAddress"))
                                {
                                    Zig.BarLogPlgnZig_HostIPAddress = element.GetAttribute("hostIPAddress");
                                }
                                if (element.HasAttribute("hostPort"))
                                {
                                    Zig.BarLogPlgnZig_HostPort = element.GetAttribute("hostPort");
                                }
                                if (element.HasAttribute("registerPeriod"))
                                {
                                    Zig.BarLogPlgnZig_RegisterPeriod = element.GetAttribute("registerPeriod");
                                }
                                if (element.HasAttribute("pluginIPAddress"))
                                {
                                    Zig.BarLogPlgnZig_PluginIPAddress = element.GetAttribute("pluginIPAddress");
                                }
                                if (element.HasAttribute("hostNBits"))
                                {
                                    Zig.BarLogPlgnZig_HostNBits = element.GetAttribute("hostNBits");
                                }
                                if (element.HasAttribute("gatewayIPAddress"))
                                {
                                    Zig.BarLogPlgnZig_GatewayIPAddress = element.GetAttribute("gatewayIPAddress");
                                }
                                if (element.HasAttribute("securityEnables"))
                                {
                                    Zig.BarLogPlgnZig_SecurityEnables = element.GetAttribute("securityEnables");
                                }

                                cmrt = blo.SvBrLogPlgnZig(Zig);
                                LstResult.Add(elementType + " - " + cmrt.Comm_ErrorDesc);

                                if (cmrt.Comm_ErrorDesc.Contains("-1"))
                                {
                                    blo.DltBrLogPlgns(BarModelID);
                                    comretvalues.Comm_ErrorDesc = dbError;
                                    return comretvalues;

                                }

                                if (element.HasAttributes)
                                {
                                    foreach (XmlAttribute attr in element.Attributes)
                                    {
                                        xportcommplgn xpplgn = new();
                                        xpplgn.OptinlplgnDesc = attr.Name;
                                        xpplgn.XprtCmPlgn_Val = attr.Value;
                                        foreach (var esp in brmdllkupobj.LstOptinlplgn)
                                        {
                                            if (esp.OptinlplgnDesc == attr.Name)
                                            {
                                                xpplgn.XprtCmPlgn_OptinlplgnID = esp.OptinlplgnID;
                                                break;
                                            }
                                        }
                                        if (xpplgn.XprtCmPlgn_OptinlplgnID == 0)
                                        {
                                            blo.DltBrLogPlgns(BarModelID);
                                            comretvalues.Comm_ErrorDesc = dbError;
                                            return comretvalues;
                                        }
                                        BarModel_Model.Lstxportcommplgn.Add(xpplgn);
                                    }
                                }

                            }
                            //irshelfplugin code
                            else if (elementType == "irShelfPlugin" || elementType == "dummyShelf")
                            {
                                List<BarModelLogicalPluginIrShelf> LstIrs = new();
                                BarModelLogicalPluginIrShelf irs = new();

                                irs.BarLogPlgnId = BarLogPlgnID;
                                irs.BarLogPlgnIR_Depth = element.GetAttribute("depth");
                                irs.BarLogPlgnIR_Width = element.GetAttribute("width");

                                //call the function here.



                                irs.BarLogPlgnIR_T0 = "3";
                                if (element.HasAttribute("T0"))
                                {
                                    irs.BarLogPlgnIR_T0 = element.GetAttribute("T0");
                                }
                                irs.BarLogPlgnIR_T1 = "20";
                                if (element.HasAttribute("T1"))
                                {
                                    irs.BarLogPlgnIR_T1 = element.GetAttribute("T1");
                                }
                                irs.BarLogPlgnIR_PgaPower1 = "Mid";
                                if (element.HasAttribute("pgaPower1"))
                                {
                                    irs.BarLogPlgnIR_PgaPower1 = element.GetAttribute("pgaPower1");
                                }
                                irs.BarLogPlgnIR_PgaPower2 = "Mid";
                                if (element.HasAttribute("pgaPower2"))
                                {
                                    irs.BarLogPlgnIR_PgaPower2 = element.GetAttribute("pgaPower2");
                                }

                                irs.BarLogPlgnIR_CmpPower = "Mid";
                                if (element.HasAttribute("pgaPower1"))
                                {
                                    irs.BarLogPlgnIR_PgaPower1 = element.GetAttribute("pgaPower1");
                                }
                                irs.BarLogPlgnIR_Sensitivity = "%0000000000000000";
                                if (element.HasAttribute("sensitivity"))
                                {
                                    irs.BarLogPlgnIR_Sensitivity = element.GetAttribute("sensitivity");
                                }
                                irs.BarLogPlgnIR_InactiveSensors = "%0000000000000000";
                                if (element.HasAttribute("inactiveSensors"))
                                {
                                    irs.BarLogPlgnIR_InactiveSensors = element.GetAttribute("inactiveSensors");
                                }
                                irs.BarLogPlgnIR_InactiveDefaults = "%0000000000000000";
                                if (element.HasAttribute("inactiveDefaults"))
                                {
                                    irs.BarLogPlgnIR_InactiveDefaults = element.GetAttribute("inactiveDefaults");
                                }

                                irs.BarLogPlgnIR_GainAmp1Low = "2.000";
                                if (element.HasAttribute("gainAmp1Low"))
                                {
                                    irs.BarLogPlgnIR_GainAmp1Low = element.GetAttribute("gainAmp1Low");
                                }

                                irs.BarLogPlgnIR_GainAmp1High = "4.000";
                                if (element.HasAttribute("gainAmp1High"))
                                {
                                    irs.BarLogPlgnIR_GainAmp1High = element.GetAttribute("gainAmp1High");
                                }

                                irs.BarLogPlgnIR_GainAmp2Low = "2.286";
                                if (element.HasAttribute("gainAmp2Low"))
                                {
                                    irs.BarLogPlgnIR_GainAmp2Low = element.GetAttribute("gainAmp2Low");
                                }

                                irs.BarLogPlgnIR_GainAmp2High = "4.000";
                                if (element.HasAttribute("gainAmp2High"))
                                {
                                    irs.BarLogPlgnIR_GainAmp2High = element.GetAttribute("gainAmp2High");
                                }

                                irs.BarLogPlgnIR_CmpThresholdLow = "0.5000";
                                if (element.HasAttribute("cmpThresholdLow"))
                                {
                                    irs.BarLogPlgnIR_CmpThresholdLow = element.GetAttribute("cmpThresholdLow");
                                }

                                irs.BarLogPlgnIR_CmpThresholdHigh = "0.5000";
                                if (element.HasAttribute("cmpThresholdHigh"))
                                {
                                    irs.BarLogPlgnIR_CmpThresholdHigh = element.GetAttribute("cmpThresholdHigh");
                                }

                                irs.BarLogPlgnIR_DebounceScans = "2";
                                if (element.HasAttribute("debounceScans"))
                                {
                                    irs.BarLogPlgnIR_DebounceScans = element.GetAttribute("debounceScans");
                                }

                                irs.BarLogPlgnIR_VendTime = "1";
                                if (element.HasAttribute("vendTime"))
                                {
                                    irs.BarLogPlgnIR_VendTime = element.GetAttribute("vendTime");
                                }

                                irs.BarLogPlgnIR_OccludeTime = "20";
                                if (element.HasAttribute("occludeTime"))
                                {
                                    irs.BarLogPlgnIR_OccludeTime = element.GetAttribute("occludeTime");
                                }

                                irs.BarLogPlgnIR_InitialRefillRequired = "false";
                                if (element.HasAttribute("initialRefillRequired"))
                                {
                                    irs.BarLogPlgnIR_InitialRefillRequired = element.GetAttribute("initialRefillRequired");
                                }

                                LstIrs.Add(irs);
                                cmrt = blo.SvBrLogPlgnIRs(LstIrs);
                                LstResult.Add(elementType + " - " + cmrt.Comm_ErrorDesc);

                                if (cmrt.Comm_ErrorDesc.Contains("-1"))
                                {
                                    blo.DltBrLogPlgns(BarModelID);
                                    comretvalues.Comm_ErrorDesc = dbError;
                                    return comretvalues;
                                }

                                if (element.HasAttributes)
                                {

                                    irshelfplugn irsplgn = new();
                                    irsplgn.IrShlfPlgn_Orderno = (BarModel_Model.Lstirshelfplug.Count) + 1;
                                    irsplgn.Lstirshlfplgndtls = new();
                                    string irsplgndtls_name = "";
                                    string irsplgndtls_position = "";
                                    foreach (XmlAttribute attr in element.Attributes)
                                    {
                                        irshelfplugndtls irsplgndtls = new();
                                        irsplgndtls.IrShlfPlgnCnfg_Desc = attr.Name;
                                        irsplgndtls.IrShlfDtl_Val = attr.Value;

                                        /*if(irsplgndtls.IrShlfPlgnCnfg_Desc == "name")
                                        {
                                            if (irsplgndtls.IrShlfDtl_Val.Contains("(") && irsplgndtls.IrShlfDtl_Val.Contains(")"))
                                            {
                                                irsplgndtls_position = irsplgndtls.IrShlfDtl_Val.Split("(")[1].Trim().Split(")")[0].Trim();
                                                irsplgndtls_name = irsplgndtls.IrShlfDtl_Val.Split("(")[0].Trim();
                                            }
                                            else
                                            {
                                                irsplgndtls_name = irsplgndtls.IrShlfDtl_Val;
                                            }
                                        }

                                        if (irsplgndtls.IrShlfPlgnCnfg_Desc == "depth" && irsplgndtls_name!="")
                                        {
                                             if (int.Parse(irsplgndtls.IrShlfDtl_Val) != getRowOrColumnLogicalconfigIrshelf(description, getLogicalPluginNum(description, irsplgndtls_name), irsplgndtls_position, "row"))
                                            {
                                                blo.DltBrLogPlgns(BarModelID);
                                                comretvalues.Comm_ErrorDesc = dbError +" | Depth not matched" ;
                                                return comretvalues;
                                            }
                                        }

                                        if (irsplgndtls.IrShlfPlgnCnfg_Desc == "width" && irsplgndtls_name != "")
                                        {
                                            if (int.Parse(irsplgndtls.IrShlfDtl_Val) != getRowOrColumnLogicalconfigIrshelf(description, getLogicalPluginNum(description, irsplgndtls_name), irsplgndtls_position, "column"))
                                            {
                                                blo.DltBrLogPlgns(BarModelID);
                                                comretvalues.Comm_ErrorDesc = dbError + " | Width not matched";
                                                return comretvalues;
                                            }
                                        }*/


                                        foreach (var esp in brmdllkupobj.Lstirshlfplgn)
                                        {
                                            if (esp.IrShelfPlgnConfg_Desc == attr.Name)
                                            {
                                                irsplgndtls.IrShlfDtl_IrShlfPlgnID = esp.IrShelfPlgnConfgID;
                                                break;
                                            }
                                        }
                                        if (irsplgndtls.IrShlfDtl_IrShlfPlgnID == 0)
                                        {
                                            blo.DltBrLogPlgns(BarModelID);
                                            comretvalues.Comm_ErrorDesc = dbError;
                                            return comretvalues;
                                        }
                                        irsplgn.Lstirshlfplgndtls.Add(irsplgndtls);

                                    }
                                    BarModel_Model.Lstirshelfplug.Add(irsplgn);
                                }
                            }
                            unitIndex++;
                        }
                    }

                    bm.BarModelID = BarModelID;
                    bm.BarModel_Model = BarModel_Model;
                    cmrt = blo.SaveBarmodel(bm);
                    LstResult.Add("Bar Model JSON - " + cmrt.Comm_ErrorDesc);

                    if (cmrt.Comm_ErrorDesc.Contains("-1"))
                    {
                        blo.DltBrLogPlgns(BarModelID);
                        comretvalues.Comm_ErrorDesc = dbError;
                        return comretvalues;
                    }

                    if (BarModelID > 0)
                    {

                        cmrt = blo.GenerateBarLocWhlBarModelSv(BarModelID);
                        LstResult.Add("Bar location - " + cmrt.Comm_ErrorDesc);
                        if (cmrt.Comm_ErrorDesc != null)
                        {
                            blo.DltBrLogPlgns(BarModelID);
                            comretvalues.Comm_ErrorDesc = dbError;
                            return comretvalues;
                        }
                    }
                    comretvalues.Comm_ErrorDesc = "0 | Success |" + BarModelID.ToString();
                    return comretvalues;
                }
                else
                {
                    comretvalues.Comm_ErrorDesc = xmlError;
                    return comretvalues;
                }
            }
            catch
            {
                blo.DltBrLogPlgns(BarModelID);
                comretvalues.Comm_ErrorDesc = xmlError;
                return comretvalues;
                
            }
        }

        /// <summary>
        /// SMR - 23/05/2024 - SaveXMLData- -Parses the xml into hiearchy class objects so that data can be extracted 
        /// and store into respective tables.       
        /// </summary>
        /// <param name="dst1"></param>
        /// <returns></returns>

        public Comretvalues SaveXMLData(XmlDocument doc, string strflName)
        {
            
            Comretvalues comretvalues = new();
            BarModelBarLogicalOps blo = new(_appDflts);
            string[] lines;
            XmlSerializer serializer = new XmlSerializer(typeof(BarModelBsnsOps.XMLModel.BarModel));
            // Convert XmlDocument to string
            string xmlString = doc.OuterXml;

            // Create a MemoryStream from the string
            MemoryStream memoryStream = new MemoryStream(Encoding.UTF8.GetBytes(xmlString));

            using (StreamReader reader = new StreamReader(memoryStream))// ; "D:\\Temp\\ModelFile _05172024\\" + "SC6009-AW-US-RD.xml"))// file.FileName))
            {
                var test = (BarModelBsnsOps.XMLModel.BarModel)serializer.Deserialize(reader);
                lines = test.Ident.Description.Split(
                   new string[] { "\n" },
                   StringSplitOptions.TrimEntries
               );
                List<string> lstgp = new List<string>();
                foreach (string str1 in lines)
                {
                    if (str1.Contains("Gip") == true)
                    {
                        lstgp.Add(str1);
                    }
                }

                Dictionary<string, List<string>> physicalConfig = new Dictionary<string, List<string>>();

                foreach (string str2 in lstgp)
                {
                    List<string> lst = new List<string>();
                    string[] str3 = str2.Split(':');

                    string gip = str3[0];

                    if (str3[1].Contains(',') && !str3[1].Contains('[') && !str3[1].Contains('('))
                    {
                        lst.AddRange(str3[1].Replace("=", "").Replace("[", "").Replace("]", "").Split(',').Select(s => s.TrimStart().Replace(".", "")).ToList());
                    }
                    else if (str3[1].Contains(',') && str3[1].Contains('['))
                    {
                        string[] str = str3[1].Split('[');

                        string[] str4 = str[0].Split(",");
                        string[] str5 = str[1].Split(",");

                        string firstWord = str5[0];
                        int lastIdx = firstWord.LastIndexOf(" ");
                        string mainWord = str5[0].Replace(firstWord.Substring(lastIdx), "");

                        if (str4.Length == str5.Length)
                        {
                            for (int i = 0; i < str4.Length; i++)
                            {
                                if (i > 0)
                                {
                                    if (str5[i - 1].ToLower().Contains("ambient") && !str5[i].ToLower().Contains("ambient"))
                                    {
                                        str5[i] = "ambient" + str5[i].Trim();
                                    }
                                    else
                                    {
                                        str5[i] = mainWord + " " + str5[i].Trim();
                                    }
                                }

                                string irShlf = str4[i] + " " + str5[i];
                                lst.Add(irShlf.TrimStart().Replace(".", "").Replace("=", "").Replace("[", "").Replace("]", ""));
                            }
                        }
                    }
                    else if (!str3[1].Contains(',') && str3[1].Contains('['))
                    {
                        lst.Add(str3[1].TrimStart().Replace("=", "").Replace("[", "").Replace("]", "").Replace(".", ""));
                    }
                    else if (str3[1].Contains(',') && str3[1].Contains('('))
                    {
                        int openBrckt = str3[1].LastIndexOf('(');

                        string splitBYIndx = str3[1].Substring(openBrckt);

                        string remainingTxt = str3[1].Replace(splitBYIndx, "");

                        string[] str = remainingTxt.Split(',');

                        if (str[str.Length - 1].Trim().ToLower().Contains("door"))
                        {
                            string lastWord = str[str.Length - 1];
                            lastWord = lastWord.Trim() + " " + splitBYIndx;

                            str[str.Length - 1] = lastWord;
                        }


                        lst.AddRange(str.Select(s => s.TrimStart().Replace(".", "")).ToList());
                    }
                    else
                    {
                        lst.Add(str3[1].TrimStart().Replace(".", ""));
                    }
                    physicalConfig[gip] = lst;

                }

                List<string> lstLU = new List<string>();
                foreach (string str1 in lines)
                {
                    if (str1.Contains("LU") == true)
                    {
                        lstLU.Add(str1);
                    }
                }
                Dictionary<string, string> logicalConfig = new Dictionary<string, string>();
                logicalConfig = getLogicalConfig(lstLU);
                List<string> lstdesc = new List<string>();
                List<string> lstdpname = new List<string>();
                foreach (var entry in logicalConfig.Values)
                {
                    if (entry.Contains("IrShelf") == true)
                    {
                        lstdesc.Add(entry);
                    }
                    else
                    {
                        lstdpname.Add(entry);
                    }

                }
                List<Descriptnconfg> lstdscrnconfg = new();
                Descriptnconfg singdesccrcnfg = new();
                for (int i = 0; i < test.OptionalPlugins.IrShelfPlugin.Count; i++)
                {
                    singdesccrcnfg.Descnfg_DispNm = test.OptionalPlugins.IrShelfPlugin[i].Name;
                    singdesccrcnfg.Descnfg_Cols = test.OptionalPlugins.IrShelfPlugin[i].Width;
                    singdesccrcnfg.Descnfg_Rows = test.OptionalPlugins.IrShelfPlugin[i].Depth;
                    singdesccrcnfg.Descnfg_Flag = "P";
                    singdesccrcnfg.ErrorDesc = "I"; //var_Irshelf
                    //if (lstdesc.Contains(test.OptionalPlugins.IrShelfPlugin[i].Name) == true)
                    //{
                    if (lstdesc.FirstOrDefault(stringToCheck => stringToCheck.ToLower().Contains(test.OptionalPlugins.IrShelfPlugin[i].Name.ToLower())) != null)
                    {
                        var match = lstdesc.FirstOrDefault(stringToCheck => stringToCheck.ToLower().Contains
                                    (test.OptionalPlugins.IrShelfPlugin[i].Name.ToLower())).ToLower();
                        singdesccrcnfg.Descnfg_Desc = match.ToString();
                    }

                    if (singdesccrcnfg.Descnfg_Desc == null || singdesccrcnfg.Descnfg_Desc == "")
                        return comretvalues = new Comretvalues { Comm_ErrorDesc = "-1" };

                    lstdscrnconfg.Add(singdesccrcnfg);
                    singdesccrcnfg = new();
                }
                //lstdscrnconfg.Add(new Descriptnconfg { Descnfg_DispNm = test.OptionalPlugins.DoorPlugin.Name,Descnfg_Desc=test.OptionalPlugins.DoorPlugin.Name,Descnfg_Cols=0,Descnfg_Rows=0,Descnfg_Flag="P" });
                foreach(string str in lstdpname)
                {
                    singdesccrcnfg = new();
                    singdesccrcnfg.Descnfg_Desc = str;
                    singdesccrcnfg.ErrorDesc = "O";
                    lstdscrnconfg.Add(singdesccrcnfg);

                }
                comretvalues = blo.SaveDescriptnconfg(lstdscrnconfg, strflName);
            }
            return comretvalues;
        }
        private Dictionary<string, string> getLogicalConfig(List<string> lstgp)
        {
            Dictionary<string, string> logicalConfig = new Dictionary<string, string>();

            foreach (string str2 in lstgp)
            {
                string[] str3 = str2.Split(':');

                string gip = str3[0];

                logicalConfig[gip] = str3[1].TrimStart().Replace(".", "");
            }
            return logicalConfig;

        }
    }
}
