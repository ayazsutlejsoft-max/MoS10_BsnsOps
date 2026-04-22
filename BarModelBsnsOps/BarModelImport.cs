using NTPS5.BsnsOps.Model;
using NTPS5.BsnsOps.Model.Events;
using S5NTP.ResourcesBsnsOps;
using System.Data;
using System.Text.RegularExpressions;
using System.Xml;

namespace BarModelBsnsOps
{
    public class BarModelImport
    {
        private ApplicationDefaults _appDflts;

        public BarModelImport(ApplicationDefaults applicationDefaults)
        {
            _appDflts = applicationDefaults;
        }

        /// <summary>
        /// SMR - 11/11/2024
        /// Optimised Bar Model Import method
        /// Steps:
        ///     1. Remove extra spaces and comments from the file
        ///     2. Read the content under node [ident]
        ///     3. Fetch modelName, familyName, chillerType, cubeVolumeString
        ///     4. If file name is equals to XmlImport, then start reading the other content of the file
        ///     5. Extracts and parses configuration data from an XML node titled "description". stores them in two separate lists, LstLU and LstGip
        ///     6. Extract child elements from an XML node named "essentialPlugins" and adding them to a list called essntlXmlLst.
        ///        Specifically look for child nodes that are elements and ensures type(XmlElement) safety by casting them to XmlElement before adding them to the list.
        ///     7. Extract child elements from an XML node named "optionalPlugins" and add them to a list called optnXmlLst.
        ///        This filters out non - element nodes, ensuring that only valid XML elements are included in the final list.
        ///     8. Saving a bar model with specific properties and handling potential errors related to duplicate entries.
        ///     9. Save barmodellogicalplugin info in to table by extracting Essential plugin and optional plugin list
        ///        Add the Gip info and its descriptions to LstDescphyconfg from Physical config: under description tag
        ///    10. Once entire bar model object is genenated; save it to DB
        ///    11. At last save the bar location data for the same
        ///    12. During any step from the above mentioned, if data fetch/save if failed, then call the delete method clear the already saved data
        ///    13. Call the delete method clear the already saved data if there is some exception raised
        /// </summary>
        /// <param name="xmldoc"></param>
        /// <param name="strfileName"></param>
        /// <returns></returns>
        public Comretvalues XmlImport(XmlDocument xmldoc, string strfileName)
        {
            Comretvalues cmrt = new Comretvalues { Comm_ErrorDesc = "0|Imported Successfully" };
            BarModelBarLogicalOps blo = new(_appDflts);
            int BarModelID = 0;
            string importFailed = "-1|Import failed";
            string duplicateError = "-1|Duplicate Model File";
            string xmlError = "-1|Incorrect XML format";
            string fileNameMismatch = "-1|The file name is not matching with model name";

            string modelName = "";
            string familyName = "";
            string chillerType = "";
            string cubeVolumeString = "40";
            long cubeVolume = 40;
            int unitIndex = 1;

            string description = "";
            List<XmlElement> essntlXmlLst = new List<XmlElement>();
            List<XmlElement> optnXmlLst = new List<XmlElement>();

            List<BarModelLogicalPlugin> LstLogicalPlugn = new();
            List<string> LstLU = new List<string>();
            List<string> LstGip = new List<string>();

            BarModel bm = new BarModel();
            bm.BarModel_Model = new();
            bm.BarModel_Model.LstDescphyconfg = new();
            bm.BarModel_Model.LstDesclogconfg = new();
            bm.BarModel_Model.Lstessntlconfg = new();
            bm.BarModel_Model.Lstxportcommplgn = new();
            bm.BarModel_Model.Lstbltthcommplgn = new();
            bm.BarModel_Model.Lstdoorplgndtls = new();
            bm.BarModel_Model.Lstirshelfplug = new();


            DescriptnPhyConfg descPhyCnfg = new();
            descPhyCnfg.LstDescphyconfgdtls = new();
            string pattern = @"\d+";

            try
            {
                RemoveComments(xmldoc);

                XmlElement? root = xmldoc.DocumentElement;
                XmlNode ident = root.SelectSingleNode("ident");
                modelName = ident.Attributes["modelName"].Value;
                familyName = ident.Attributes["familyName"].Value;
                chillerType = ident.Attributes["chillerType"].Value;
                cubeVolumeString = ident.Attributes["cubeVolume"] is null ? cubeVolumeString : ident.Attributes["cubeVolume"].Value;

                if (strfileName == modelName)
                {
                    #region fetch_Volume
                    try
                    {
                        if (!(string.IsNullOrEmpty(cubeVolumeString)))
                        {
                            long.TryParse(cubeVolumeString, out cubeVolume);
                        }
                    }
                    catch
                    {
                        cubeVolume = 40;
                    }
                    #endregion

                    //Extracts and parses configuration data from an XML node titled "description".
                    //The code selectively captures logical and physical configuration values from the child nodes of the "description" XML element, storing them in two separate lists, LstLU and LstGip
                    #region fetch_Description
                    XmlNode desc = ident.SelectSingleNode("description");
                    for (int i = 0; i < desc.ChildNodes.Count; i++)
                    {
                        XmlNode child = desc.ChildNodes[i];
                        description += (child.Value.Trim() + "\n");
                    }
                    if (!string.IsNullOrEmpty(description))
                    {
                        string logicalConfig = description.Split("Logical config:")[1];
                        if (!string.IsNullOrEmpty(logicalConfig))
                        {
                            LstLU = logicalConfig.Split("\n").ToList();
                        }
                        string physicalConfig = description.Split("Logical config:")[0].Split("Physical config:")[1];
                        if (!string.IsNullOrEmpty(physicalConfig))
                        {
                            LstGip = physicalConfig.Split("\n").ToList();
                        }
                    }
                    #endregion

                    // Extract child elements from an XML node named "essentialPlugins" and adding them to a list called essntlXmlLst.
                    // Specifically look for child nodes that are elements and ensures type(XmlElement) safety by casting them to XmlElement before adding them to the list.
                    #region fetch_essentialPlugin
                    XmlNode essentialPlugin = root.SelectSingleNode("essentialPlugins");
                    for (int i = 0; i < essentialPlugin.ChildNodes.Count; i++)
                    {
                        XmlNode child = essentialPlugin.ChildNodes[i];
                        if (child.NodeType == XmlNodeType.Element)
                        {
                            XmlElement element = child as XmlElement;
                            essntlXmlLst.Add(element);
                        }
                    }
                    #endregion

                    //Extract child elements from an XML node named "optionalPlugins" and add them to a list called optnXmlLst.
                    //This filters out non - element nodes, ensuring that only valid XML elements are included in the final list.
                    #region fetch_optionalPlugin
                    XmlNodeList optionalPlugins = root.SelectSingleNode("optionalPlugins").ChildNodes;
                    for (int i = 0; i < optionalPlugins.Count; i++)
                    {
                        XmlNode child = optionalPlugins[i];
                        if (child.NodeType == XmlNodeType.Element)
                        {
                            XmlElement element = child as XmlElement;
                            optnXmlLst.Add(element);
                        }
                    }
                    #endregion

                    //Saving a bar model with specific properties and handling potential errors related to duplicate entries.
                    #region getBarModelID
                    bm.BarModel_Name = modelName;
                    bm.BarModel_FmlyNm = familyName;
                    bm.BarModel_ChlrTyp = chillerType;
                    cmrt = blo.SaveBarmodel(bm);
                    if (cmrt.Comm_ErrorDesc.Contains("Duplicate"))
                    {
                        cmrt = new Comretvalues { Comm_ErrorDesc = duplicateError };
                        return cmrt;
                    }
                    else
                    {
                        BarModelID = Convert.ToInt32(cmrt.Comm_ErrorDesc.Split("|")[0]);
                    }
                    #endregion

                    //Save barmodellogicalplugin info in to table by extracting Essential plugin and optional plugin list
                    //Add the Gip info and its descriptions to LstDescphyconfg from Physical config: under description tag
                    #region save_barmodelLogicalPlugin
                    //Essential Plugin
                    if (essntlXmlLst.Count > 0)
                    {
                        List<Descprtnphyconfgdtls> phyCfgDtlsLst = new();
                        foreach (XmlElement element in essntlXmlLst)
                        {
                            BarModelLogicalPlugin blp = new BarModelLogicalPlugin();
                            BarModelLogicalPluginDatastore ds = null;
                            BarModelLogicalPluginDirectcomm dc = null;
                            BarModelLogicalPluginGlobal gbl = null;
                            BarModelLogicalPluginPower pwr = null;
                            DescriptnLogConfg lgCnfg = new();

                            string pluginType = element.Name;
                            blp.BarModelID = BarModelID;
                            blp.BarLogPlgn_PluginType = pluginType;
                            blp.BarLogPlgn_UnitIndex = unitIndex;

                            descPhyCnfg.DesPhyCnfg_NameVal = "1";

                            if (pluginType.Trim().ToLower().Equals("directcommplugin"))
                            {
                                dc = new();
                                blp.BarLogPlgn_GipN = 1;
                                blp.BarLogPlgn_GipAddr = 1;
                                List<essentlplgndtls> esstnDtlsLst = new();
                                blp.BarLogPlgn_Name = "DirectComm";
                                dc.BarLogPlgnDc_HostCommTimeout = element.HasAttribute("hostCommTimeout") ? element.GetAttribute("hostCommTimeout") : "";
                                dc.BarLogPlgnDc_DirectConnectTime = element.HasAttribute("directConnectTime") ? element.GetAttribute("directConnectTime") : "";

                                if (!String.IsNullOrEmpty(dc.BarLogPlgnDc_HostCommTimeout))
                                    esstnDtlsLst.Add(new essentlplgndtls { EssplgnDesc = "hostCommTimeout", EssplgnDtls_Val = dc.BarLogPlgnDc_HostCommTimeout });
                                if (!String.IsNullOrEmpty(dc.BarLogPlgnDc_DirectConnectTime))
                                    esstnDtlsLst.Add(new essentlplgndtls { EssplgnDesc = "directConnectTime", EssplgnDtls_Val = dc.BarLogPlgnDc_DirectConnectTime });

                                #region Add_to_JSON
                                //physical config
                                descPhyCnfg.LstDescphyconfgdtls.Add(new Descprtnphyconfgdtls
                                {
                                    Descnfg_Desc = blp.BarLogPlgn_Name
                                });
                                //logical config
                                lgCnfg.DesLgCnfg_NameVal = "1";
                                lgCnfg.LstDesclogconfgdtls = new List<Descprtnlogconfgdtls>
                                {
                                    new Descprtnlogconfgdtls
                                    {
                                        Descnfg_Desc = blp.BarLogPlgn_Name
                                    }
                                };
                                //Essential Plugin
                                bm.BarModel_Model.Lstessntlconfg.Add(new essentlconfg
                                {
                                    EssplgnDesc = pluginType,
                                    Lstessplgndtlsdtls = esstnDtlsLst
                                });
                                #endregion
                            }
                            else if (pluginType.Trim().ToLower().Equals("datastoreplugin"))
                            {
                                ds = new();
                                blp.BarLogPlgn_Name = "Datastore";
                                blp.BarLogPlgn_GipN = 1;
                                blp.BarLogPlgn_GipAddr = 2;
                                ds.BarLogPlgnDs_MaxEventSpace = element.HasAttribute("maxEventSpace") ? element.GetAttribute("maxEventSpace") : "";

                                #region Add_to_JSON
                                //physical config
                                descPhyCnfg.LstDescphyconfgdtls.Add(new Descprtnphyconfgdtls
                                {
                                    Descnfg_Desc = blp.BarLogPlgn_Name
                                });
                                //logical config
                                lgCnfg.DesLgCnfg_NameVal = "2";
                                lgCnfg.LstDesclogconfgdtls = new List<Descprtnlogconfgdtls>
                                {
                                    new Descprtnlogconfgdtls
                                    {
                                        Descnfg_Desc = blp.BarLogPlgn_Name
                                    }
                                };
                                #endregion
                            }
                            else if (pluginType.Trim().ToLower().Equals("configplugin"))
                            {
                                blp.BarLogPlgn_Name = "Config";
                                blp.BarLogPlgn_GipN = 1;
                                blp.BarLogPlgn_GipAddr = 3;
                                #region Add_to_JSON
                                //physical config
                                descPhyCnfg.LstDescphyconfgdtls.Add(new Descprtnphyconfgdtls
                                {
                                    Descnfg_Desc = blp.BarLogPlgn_Name
                                });
                                //logical config
                                lgCnfg.DesLgCnfg_NameVal = "3";
                                lgCnfg.LstDesclogconfgdtls = new List<Descprtnlogconfgdtls>
                                {
                                    new Descprtnlogconfgdtls
                                    {
                                        Descnfg_Desc = blp.BarLogPlgn_Name
                                    }
                                };
                                #endregion
                            }
                            else if (pluginType.Trim().ToLower().Equals("globalplugin"))
                            {
                                gbl = new();
                                blp.BarLogPlgn_GipN = 1;
                                blp.BarLogPlgn_GipAddr = 4;
                                blp.BarLogPlgn_Name = "Global";
                                gbl.BarLogPlgnGbl_BarIdentifier = element.HasAttribute("barIdentifier") ? element.GetAttribute("barIdentifier") : "";

                                #region Add_to_JSON
                                //physical config
                                descPhyCnfg.LstDescphyconfgdtls.Add(new Descprtnphyconfgdtls
                                {
                                    Descnfg_Desc = blp.BarLogPlgn_Name
                                });
                                //logical config
                                lgCnfg.DesLgCnfg_NameVal = "4";
                                lgCnfg.LstDesclogconfgdtls = new List<Descprtnlogconfgdtls>
                                {
                                    new Descprtnlogconfgdtls
                                    {
                                        Descnfg_Desc = blp.BarLogPlgn_Name
                                    }
                                };
                                #endregion
                            }
                            else if (pluginType.Trim().ToLower().Equals("powerplugin"))
                            {
                                pwr = new();
                                blp.BarLogPlgn_GipN = 1;
                                blp.BarLogPlgn_GipAddr = 5;
                                blp.BarLogPlgn_Name = "Power";
                                pwr.BarLogPlgnPwr_BatteryThreshold = "29.0";
                                pwr.BarLogPlgnPwr_ShutdownDelay = "0";

                                pwr.BarLogPlgnPwr_BatteryThreshold = element.HasAttribute("batteryThreshold") ? element.GetAttribute("batteryThreshold") : "";
                                pwr.BarLogPlgnPwr_ShutdownDelay = element.HasAttribute("shutdownDelay") ? element.GetAttribute("shutdownDelay") : "";

                                #region Add_to_JSON
                                //physical config
                                descPhyCnfg.LstDescphyconfgdtls.Add(new Descprtnphyconfgdtls
                                {
                                    Descnfg_Desc = blp.BarLogPlgn_Name
                                });
                                //logical config
                                lgCnfg.DesLgCnfg_NameVal = "5";
                                lgCnfg.LstDesclogconfgdtls = new List<Descprtnlogconfgdtls>
                                {
                                    new Descprtnlogconfgdtls
                                    {
                                        Descnfg_Desc = blp.BarLogPlgn_Name
                                    }
                                };
                                #endregion
                            }
                            else if (pluginType.Trim().ToLower().Equals("refillplugin"))
                            {
                                blp.BarLogPlgn_Name = "Refill";
                                blp.BarLogPlgn_GipN = 1;
                                blp.BarLogPlgn_GipAddr = 6;
                                #region Add_to_JSON
                                //physical config
                                descPhyCnfg.LstDescphyconfgdtls.Add(new Descprtnphyconfgdtls
                                {
                                    Descnfg_Desc = blp.BarLogPlgn_Name
                                });
                                //logical config
                                lgCnfg.DesLgCnfg_NameVal = "6";
                                lgCnfg.LstDesclogconfgdtls = new List<Descprtnlogconfgdtls>
                                {
                                    new Descprtnlogconfgdtls
                                    {
                                        Descnfg_Desc = blp.BarLogPlgn_Name
                                    }
                                };
                                #endregion
                            }
                            else if (pluginType.Trim().ToLower().Equals("safeplugin"))
                            {
                                blp.BarLogPlgn_Name = "Safe";
                                blp.BarLogPlgn_GipN = 1;
                                blp.BarLogPlgn_GipAddr = 7;

                                #region Add_to_JSON
                                //physical config
                                descPhyCnfg.LstDescphyconfgdtls.Add(new Descprtnphyconfgdtls
                                {
                                    Descnfg_Desc = blp.BarLogPlgn_Name
                                });
                                //logical config
                                lgCnfg.DesLgCnfg_NameVal = "7";
                                lgCnfg.LstDesclogconfgdtls = new List<Descprtnlogconfgdtls>
                                {
                                    new Descprtnlogconfgdtls
                                    {
                                        Descnfg_Desc = blp.BarLogPlgn_Name
                                    }
                                };
                                #endregion
                            }

                            LstLogicalPlugn.Add(blp);
                            cmrt = blo.SvBrMdlLgclPlgn(new List<BarModelLogicalPlugin> { blp });
                            if (cmrt.Comm_ErrorDesc.Split("|")[0] == "-1")
                            {
                                blo.DltBrLogPlgns(BarModelID, modelName);
                                cmrt.Comm_ErrorDesc = "-1| Logical Plugin info for " + pluginType + " did not save";
                                return cmrt;
                            }
                            int BarLogPlgnID = Convert.ToInt32(cmrt.Comm_ErrorDesc.Split("|")[0]);

                            if (dc != null)
                            {
                                dc.BarLogPlgnId = BarLogPlgnID;
                                cmrt = blo.SvBrLogPlgnDc(dc);
                                if (cmrt.Comm_ErrorDesc.Contains("-1"))
                                {
                                    blo.DltBrLogPlgns(BarModelID, modelName);
                                    cmrt.Comm_ErrorDesc = "-1| Logical Plugin info for " + pluginType + " did not save";
                                    return cmrt;
                                }
                            }
                            else if (ds != null)
                            {
                                ds.BarLogPlgnId = BarLogPlgnID;
                                cmrt = blo.SvBrLogPlgnDs(ds);
                                if (cmrt.Comm_ErrorDesc.Contains("-1"))
                                {
                                    blo.DltBrLogPlgns(BarModelID, modelName);
                                    cmrt.Comm_ErrorDesc = "-1| Logical Plugin info for " + pluginType + " did not save";
                                    return cmrt;
                                }
                            }
                            else if (gbl != null)
                            {
                                gbl.BarLogPlgnId = BarLogPlgnID;
                                cmrt = blo.SvBrLogPlgnGbl(gbl);
                                if (cmrt.Comm_ErrorDesc.Contains("-1"))
                                {
                                    blo.DltBrLogPlgns(BarModelID, modelName);
                                    cmrt.Comm_ErrorDesc = "-1| Logical Plugin info for " + pluginType + " did not save";
                                    return cmrt;
                                }
                            }
                            else if (pwr != null)
                            {
                                pwr.BarLogPlgnId = BarLogPlgnID;
                                cmrt = blo.SvBrLogPlgnPwr(pwr);
                                if (cmrt.Comm_ErrorDesc.Contains("-1"))
                                {
                                    blo.DltBrLogPlgns(BarModelID, modelName);
                                    cmrt.Comm_ErrorDesc = "-1| Logical Plugin info for " + pluginType + " did not save";
                                    return cmrt;
                                }
                            }

                            //Add to JSON
                            if (lgCnfg != null && lgCnfg.DesLgCnfg_NameVal != "")
                                bm.BarModel_Model.LstDesclogconfg.Add(lgCnfg);
                            unitIndex++;
                        }

                        //Add to JSON
                        bm.BarModel_Model.LstDescphyconfg.Add(descPhyCnfg);
                    }

                    //Add other GIP info under physical config
                    if (bm.BarModel_Model.LstDescphyconfg.Count > 0)
                    {
                        for (int i = 0; i < LstGip.Count; i++)
                        {
                            descPhyCnfg = new();
                            descPhyCnfg.LstDescphyconfgdtls = new();
                            Match match = Regex.Match(LstGip[i], pattern);
                            descPhyCnfg.DesPhyCnfg_NameVal = match.Success ? match.Value : "";
                            if (descPhyCnfg.DesPhyCnfg_NameVal != "1")
                            {
                                if (LstGip[i].Contains("Gip"))
                                {
                                    if (string.IsNullOrEmpty(descPhyCnfg.DesPhyCnfg_NameVal))
                                    {
                                        blo.DltBrLogPlgns(BarModelID, modelName);
                                        cmrt.Comm_ErrorDesc = "-1 | Not able to construct the physical config";
                                        return cmrt;
                                    }
                                    descPhyCnfg.LstDescphyconfgdtls.Add(new Descprtnphyconfgdtls
                                    {
                                        Descnfg_Desc = LstGip[i].Split(':')[1]
                                    });

                                    //Add to JSON
                                    if (descPhyCnfg.DesPhyCnfg_NameVal != "")
                                        bm.BarModel_Model.LstDescphyconfg.Add(descPhyCnfg);
                                }
                            }
                            // KRTK - 05/27/2025 - Added to deal with optional plugins on GIP 1
                            else
                            {
                                // To check if there are any additional plugins after Safe
                                if (LstGip[i].Contains("Safe,"))
                                {
                                    // Stores plugins after Safe
                                    string temp = LstGip[i].Split("Safe,", StringSplitOptions.TrimEntries)[1];

                                    // Counter to keep track of paranthesis
                                    int c = 0;
                                    // Keeps track of starting point in the string
                                    int start = 0;

                                    // Fetches the GIP 1 object
                                    DescriptnPhyConfg dp = bm.BarModel_Model.LstDescphyconfg.Where(w => w.DesPhyCnfg_NameVal == "1").First();

                                    // Iterates through each char in stored plugins
                                    for (int j=0; j<temp.Length; j++)
                                    {
                                        // Increases counter if any start paranthesis found
                                        if ("([{".Contains(temp[j]))
                                            c++;

                                        // Decreases counter if any end paranthesis found
                                        if (")]}".Contains(temp[j]))
                                            c--;

                                        // Inside paranthesis, hence continue
                                        if (c > 0)
                                            continue;

                                        // Outside paranthesis and comma found
                                        if(temp[j] == ',')
                                        {
                                            if (dp != null && dp.LstDescphyconfgdtls?.Count > 0)
                                            {
                                                // Separates the plugin name using start and j-1 (before comma), gives plugin name, trims spaces
                                                string plugin = temp[start..j].Trim();

                                                // Add a new object with the new plugin name to GIP 1
                                                dp.LstDescphyconfgdtls.Add(new Descprtnphyconfgdtls
                                                {
                                                    Descnfg_Desc = plugin
                                                });
                                            }
                                            start = j+1;
                                        }

                                        // End of string, no comma to mark the end hence needed to be handled separately 
                                        else if(j+1 == temp.Length)
                                        {
                                            if (dp != null && dp.LstDescphyconfgdtls?.Count > 0)
                                            {
                                                string plugin = temp[start..(j + 1)].Trim();
                                                dp.LstDescphyconfgdtls.Add(new Descprtnphyconfgdtls
                                                {
                                                    Descnfg_Desc = plugin
                                                });
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }

                    //Optional Plugin
                    if (optnXmlLst.Count > 0)
                    {
                        int IRShelfCount = 1;
                        foreach (XmlElement element in optnXmlLst)
                        {
                            int LUIndex = 0;
                            BarModelLogicalPlugin blp = new BarModelLogicalPlugin();
                            BarModelLogicalPluginBluetooth ble = null;
                            BarModelLogicalPluginWiportcomm wip = null;
                            BarModelLogicalPluginXportcomm xp = null;
                            BarModelLogicalPluginZigbeecomm Zig = null;
                            BarModelLogicalPluginDoor dr = null;
                            BarModelLogicalPluginIrShelf irs = null;
                            DescriptnLogConfg lgCnfg = new();

                            string pluginType = element.Name;
                            blp.BarModelID = BarModelID;
                            blp.BarLogPlgn_PluginType = pluginType;
                            blp.BarLogPlgn_UnitIndex = unitIndex;

                            blp.BarLogPlgn_GipN = element.HasAttribute("gipNumber") ? Convert.ToInt32(element.GetAttribute("gipNumber")) : 0;
                            blp.BarLogPlgn_GipAddr = element.HasAttribute("gipAddress") ? Convert.ToInt32(element.GetAttribute("gipAddress")) : 0;

                            if (pluginType.Trim().ToLower().Equals("wiportcommplugin"))
                            {
                                wip = new();
                                blp.BarLogPlgn_Name = "WiPortComm";

                                wip.BarLogPlgnWip_HostCommTimeout = element.HasAttribute("hostCommTimeout") ? element.GetAttribute("hostCommTimeout") : "200";
                                wip.BarLogPlgnWip_HostCommFailTime = element.HasAttribute("hostCommFailTime") ? element.GetAttribute("hostCommFailTime") : "0";
                                wip.BarLogPlgnWip_EventPollTime = element.HasAttribute("eventPollTime") ? element.GetAttribute("eventPollTime") : "10";
                                wip.BarLogPlgnWip_HostIPAddress = element.HasAttribute("hostIPAddress") ? element.GetAttribute("hostIPAddress") : "0.0.0.0";
                                wip.BarLogPlgnWip_HostPort = element.HasAttribute("hostPort") ? element.GetAttribute("hostPort") : "0";
                                wip.BarLogPlgnWip_RegisterPeriod = element.HasAttribute("registerPeriod") ? element.GetAttribute("registerPeriod") : "10";
                                wip.BarLogPlgnWip_PluginIPAddress = element.HasAttribute("pluginIPAddress") ? element.GetAttribute("pluginIPAddress") : "0.0.0.0";
                                wip.BarLogPlgnWip_HostNBits = element.HasAttribute("hostNBits") ? element.GetAttribute("hostNBits") : "0";
                                wip.BarLogPlgnWip_GatewayIPAddress = element.HasAttribute("gatewayIPAddress") ? element.GetAttribute("gatewayIPAddress") : "0.0.0.";
                                wip.BarLogPlgnWip_SecurityEnables = element.HasAttribute("securityEnables") ? element.GetAttribute("securityEnables") : "0";

                                #region Add_To_JSON
                                //logical config
                                lgCnfg.DesLgCnfg_NameVal = findLogicalNumberFromDesc(LstLU, blp.BarLogPlgn_Name, out LUIndex, pluginType, bm.BarModel_Model.LstDesclogconfg);
                                if (string.IsNullOrEmpty(lgCnfg.DesLgCnfg_NameVal))
                                {
                                    blo.DltBrLogPlgns(BarModelID, modelName);
                                    cmrt.Comm_ErrorDesc = "-1| Logical Plugin info for " + pluginType + " did not save";
                                    return cmrt;
                                }
                                lgCnfg.LstDesclogconfgdtls = new List<Descprtnlogconfgdtls>
                                {
                                    new Descprtnlogconfgdtls
                                    {
                                        Descnfg_Desc = LstLU[LUIndex].Split(":")[1].TrimStart().TrimEnd()
                                    }
                                };
                                //Comm Plugin
                                bm.BarModel_Model.Lstxportcommplgn = new List<xportcommplgn>
                                {
                                    new xportcommplgn {OptinlplgnDesc = "hostCommTimeout", XprtCmPlgn_Val = wip.BarLogPlgnWip_HostCommTimeout},
                                    new xportcommplgn {OptinlplgnDesc = "hostCommTimeout", XprtCmPlgn_Val = wip.BarLogPlgnWip_HostCommFailTime},
                                    new xportcommplgn {OptinlplgnDesc = "gipNumber", XprtCmPlgn_Val = blp.BarLogPlgn_GipN.ToString()},
                                    new xportcommplgn {OptinlplgnDesc = "gipAddress", XprtCmPlgn_Val = blp.BarLogPlgn_GipAddr.ToString()}
                                };
                                #endregion
                            }
                            else if (pluginType.Trim().ToLower().Equals("xportcommplugin"))
                            {
                                xp = new();
                                blp.BarLogPlgn_Name = "XPortComm";

                                xp.BarLogPlgnXp_HostCommTimeout = element.HasAttribute("hostCommTimeout") ? element.GetAttribute("hostCommTimeout") : "200";
                                xp.BarLogPlgnXp_HostCommFailTime = element.HasAttribute("hostCommFailTime") ? element.GetAttribute("hostCommFailTime") : "0";
                                xp.BarLogPlgnXp_EventPollTime = element.HasAttribute("eventPollTime") ? element.GetAttribute("eventPollTime") : "10";
                                xp.BarLogPlgnXp_HostIPAddress = element.HasAttribute("hostIPAddress") ? element.GetAttribute("hostIPAddress") : "0.0.0.0";
                                xp.BarLogPlgnXp_HostPort = element.HasAttribute("hostPort") ? element.GetAttribute("hostPort") : "0";
                                xp.BarLogPlgnXp_RegisterPeriod = element.HasAttribute("registerPeriod") ? element.GetAttribute("registerPeriod") : "10";
                                xp.BarLogPlgnXp_PluginIPAddress = element.HasAttribute("pluginIPAddress") ? element.GetAttribute("pluginIPAddress") : "0.0.0.0";
                                xp.BarLogPlgnXp_HostNBits = element.HasAttribute("hostNBits") ? element.GetAttribute("hostNBits") : "0";
                                xp.BarLogPlgnXp_GatewayIPAddress = element.HasAttribute("gatewayIPAddress") ? element.GetAttribute("gatewayIPAddress") : "0.0.0.0";
                                xp.BarLogPlgnXp_SecurityEnables = element.HasAttribute("securityEnables") ? element.GetAttribute("securityEnables") : "0";

                                #region Add_To_JSON
                                //logical config
                                lgCnfg.DesLgCnfg_NameVal = findLogicalNumberFromDesc(LstLU, blp.BarLogPlgn_Name, out LUIndex, pluginType, bm.BarModel_Model.LstDesclogconfg);
                                if (string.IsNullOrEmpty(lgCnfg.DesLgCnfg_NameVal))
                                {
                                    blo.DltBrLogPlgns(BarModelID, modelName);
                                    cmrt.Comm_ErrorDesc = "-1| Logical Plugin info for " + pluginType + " did not save";
                                    return cmrt;
                                }
                                lgCnfg.LstDesclogconfgdtls = new List<Descprtnlogconfgdtls>
                                {
                                    new Descprtnlogconfgdtls
                                    {
                                        Descnfg_Desc = LstLU[LUIndex].Split(":")[1].TrimStart().TrimEnd()
                                    }
                                };
                                //Comm Plugin
                                bm.BarModel_Model.Lstxportcommplgn = new List<xportcommplgn>
                                {
                                    new xportcommplgn {OptinlplgnDesc = "hostCommTimeout", XprtCmPlgn_Val = xp.BarLogPlgnXp_HostCommTimeout},
                                    new xportcommplgn {OptinlplgnDesc = "hostCommTimeout", XprtCmPlgn_Val = xp.BarLogPlgnXp_HostCommTimeout},
                                    new xportcommplgn {OptinlplgnDesc = "gipNumber", XprtCmPlgn_Val = blp.BarLogPlgn_GipN.ToString()},
                                    new xportcommplgn {OptinlplgnDesc = "gipAddress", XprtCmPlgn_Val = blp.BarLogPlgn_GipAddr.ToString()}
                                };
                                #endregion
                            }
                            else if (pluginType.Trim().ToLower().Equals("zigbeecommplugin"))
                            {
                                Zig = new();
                                blp.BarLogPlgn_Name = "ZigbeeComm";

                                Zig.BarLogPlgnZig_HostCommTimeout = element.HasAttribute("hostCommTimeout") ? element.GetAttribute("hostCommTimeout") : "200";
                                Zig.BarLogPlgnZig_HostCommFailTime = element.HasAttribute("hostCommFailTime") ? element.GetAttribute("hostCommFailTime") : "10";
                                Zig.BarLogPlgnZig_EventPollTime = element.HasAttribute("eventPollTime") ? element.GetAttribute("eventPollTime") : "10";
                                Zig.BarLogPlgnZig_HostIPAddress = element.HasAttribute("hostIPAddress") ? element.GetAttribute("hostIPAddress") : "0.0.0.0";
                                Zig.BarLogPlgnZig_HostPort = element.HasAttribute("hostPort") ? element.GetAttribute("hostPort") : "0";
                                Zig.BarLogPlgnZig_RegisterPeriod = element.HasAttribute("registerPeriod") ? element.GetAttribute("registerPeriod") : "10";
                                Zig.BarLogPlgnZig_PluginIPAddress = element.HasAttribute("pluginIPAddress") ? element.GetAttribute("pluginIPAddress") : "0.0.0.0";
                                Zig.BarLogPlgnZig_HostNBits = element.HasAttribute("hostNBits") ? element.GetAttribute("hostNBits") : "0";
                                Zig.BarLogPlgnZig_GatewayIPAddress = element.HasAttribute("gatewayIPAddress") ? element.GetAttribute("gatewayIPAddress") : "0.0.0.0";
                                Zig.BarLogPlgnZig_SecurityEnables = element.HasAttribute("securityEnables") ? element.GetAttribute("securityEnables") : "0";

                                #region Add_To_JSON
                                //logical config
                                lgCnfg.DesLgCnfg_NameVal = findLogicalNumberFromDesc(LstLU, blp.BarLogPlgn_Name, out LUIndex, pluginType, bm.BarModel_Model.LstDesclogconfg);
                                if (string.IsNullOrEmpty(lgCnfg.DesLgCnfg_NameVal))
                                {
                                    blo.DltBrLogPlgns(BarModelID, modelName);
                                    cmrt.Comm_ErrorDesc = "-1| Logical Plugin info for " + pluginType + " did not save";
                                    return cmrt;
                                }
                                lgCnfg.LstDesclogconfgdtls = new List<Descprtnlogconfgdtls>
                                {
                                    new Descprtnlogconfgdtls
                                    {
                                        Descnfg_Desc = LstLU[LUIndex].Split(":")[1].TrimStart().TrimEnd()
                                    }
                                };
                                //Comm Plugin
                                bm.BarModel_Model.Lstxportcommplgn = new List<xportcommplgn>
                                {
                                    new xportcommplgn {OptinlplgnDesc = "hostCommTimeout", XprtCmPlgn_Val = Zig.BarLogPlgnZig_HostCommTimeout},
                                    new xportcommplgn {OptinlplgnDesc = "hostCommTimeout", XprtCmPlgn_Val = Zig.BarLogPlgnZig_HostCommFailTime},
                                    new xportcommplgn {OptinlplgnDesc = "gipNumber", XprtCmPlgn_Val = blp.BarLogPlgn_GipN.ToString()},
                                    new xportcommplgn {OptinlplgnDesc = "gipAddress", XprtCmPlgn_Val = blp.BarLogPlgn_GipAddr.ToString()}
                                };
                                #endregion
                            }
                            else if (pluginType.Trim().ToLower().Equals("bluetoothcommplugin") || pluginType.Trim().ToLower().Equals("bluetoothcomm"))
                            {
                                ble = new();
                                blp.BarLogPlgn_Name = "bluetoothcomm";

                                ble.BarLogPlgnBle_HostCommTimeout = element.HasAttribute("hostCommTimeout") ? element.GetAttribute("hostCommTimeout") : "200";

                                #region Add_To_JSON
                                //logical config
                                lgCnfg.DesLgCnfg_NameVal = findLogicalNumberFromDesc(LstLU, blp.BarLogPlgn_Name, out LUIndex, pluginType, bm.BarModel_Model.LstDesclogconfg);
                                if (string.IsNullOrEmpty(lgCnfg.DesLgCnfg_NameVal))
                                {
                                    blo.DltBrLogPlgns(BarModelID, modelName);
                                    cmrt.Comm_ErrorDesc = "-1| Logical Plugin info for " + pluginType + " did not save";
                                    return cmrt;
                                }
                                lgCnfg.LstDesclogconfgdtls = new List<Descprtnlogconfgdtls>
                                {
                                    new Descprtnlogconfgdtls
                                    {
                                        Descnfg_Desc = LstLU[LUIndex].Split(":")[1].TrimStart().TrimEnd()
                                    }
                                };
                                //Bluetooth Plugin
                                bm.BarModel_Model.Lstbltthcommplgn = new List<bltthcommplgn>
                                {
                                    new bltthcommplgn { OptinlplgnDesc = "hostCommTimeout", BltCmplgn_Val = ble.BarLogPlgnBle_HostCommTimeout},
                                    new bltthcommplgn {OptinlplgnDesc = "gipNumber", BltCmplgn_Val = blp.BarLogPlgn_GipN.ToString() },
                                    new bltthcommplgn {OptinlplgnDesc = "gipAddress", BltCmplgn_Val = blp.BarLogPlgn_GipAddr.ToString() }
                                };
                                #endregion
                            }
                            else if (pluginType.Trim().ToLower().Equals("doorplugin"))
                            {
                                dr = new();
                                blp.BarLogPlgn_Name = element.HasAttribute("name") ? element.GetAttribute("name") : "";
                                dr.BarLogPlgnDr_HasLock = element.HasAttribute("hasLock") ? element.GetAttribute("hasLock") : "true";
                                dr.BarLogPlgnDr_HasLights = element.HasAttribute("hasLights") ? element.GetAttribute("hasLights") : "true";
                                dr.BarLogPlgnDr_LockType = element.HasAttribute("lockType") ? element.GetAttribute("lockType") : "";
                                dr.BarLogPlgnDr_DoorCloseDelay = element.HasAttribute("doorCloseDelay") ? element.GetAttribute("doorCloseDelay") : "10";
                                dr.BarLogPlgnDr_MaxLockingTime = element.HasAttribute("maxLockingTime") ? element.GetAttribute("maxLockingTime") : "10";
                                dr.BarLogPlgnDr_MaxUnlockingTime = element.HasAttribute("maxUnlockingTime") ? element.GetAttribute("maxUnlockingTime") : "10";
                                dr.BarLogPlgnDr_ExtraLockingTime = element.HasAttribute("extraLockingTime") ? element.GetAttribute("extraLockingTime") : "0";
                                dr.BarLogPlgnDr_ExtraUnlockingTime = element.HasAttribute("extraUnlockingTime") ? element.GetAttribute("extraUnlockingTime") : "0";
                                dr.BarLogPlgnDr_LockOnMainsFailTime = element.HasAttribute("lockOnMainsFailTime") ? element.GetAttribute("lockOnMainsFailTime") : "0";
                                dr.BarLogPlgnDr_LockOnCommFailTime = element.HasAttribute("lockOnCommFailTime") ? element.GetAttribute("lockOnCommFailTime") : "0";
                                dr.BarLogPlgnDr_UnlockOnOpen = element.HasAttribute("unlockOnOpen") ? element.GetAttribute("unlockOnOpen") : "0";
                                dr.BarLogPlgnDr_InteriorLightLevel = element.HasAttribute("interiorLightLevel") ? element.GetAttribute("interiorLightLevel") : "10";
                                dr.BarLogPlgnDr_ExteriorLightLevel = element.HasAttribute("exteriorLightLevel") ? element.GetAttribute("exteriorLightLevel") : "10";

                                #region Add_To_JSON
                                //logical config
                                lgCnfg.DesLgCnfg_NameVal = findLogicalNumberFromDesc(LstLU, blp.BarLogPlgn_Name, out LUIndex, pluginType, bm.BarModel_Model.LstDesclogconfg);
                                if (string.IsNullOrEmpty(lgCnfg.DesLgCnfg_NameVal))
                                {
                                    blo.DltBrLogPlgns(BarModelID, modelName);
                                    cmrt.Comm_ErrorDesc = "-1| Logical Plugin info for " + pluginType + " did not save";
                                    return cmrt;
                                }
                                //If same LU number is already present (scenrios where more than 1 door plugin available under optionalplugin) then dont add the duplicate LU value
                                if (bm.BarModel_Model.LstDesclogconfg.Count > 0)
                                {
                                    if ((bm.BarModel_Model.LstDesclogconfg.FindIndex(dp => dp.DesLgCnfg_NameVal == lgCnfg.DesLgCnfg_NameVal) == -1))
                                    {
                                        lgCnfg.LstDesclogconfgdtls = new List<Descprtnlogconfgdtls>
                                        {
                                            new Descprtnlogconfgdtls
                                            {
                                                Descnfg_Desc = LstLU[LUIndex].Split(":")[1].TrimStart().TrimEnd()
                                            }
                                        };
                                    }
                                    else
                                        lgCnfg = null;

                                }
                                //door plugin
                                bm.BarModel_Model.Lstdoorplgndtls.AddRange(new List<doorplugindtls>
                                {
                                    new doorplugindtls {Doorplgn_Desc = "name", DoorplgnDtls_Val = blp.BarLogPlgn_Name},
                                    new doorplugindtls {Doorplgn_Desc = "hasLock", DoorplgnDtls_Val = dr.BarLogPlgnDr_HasLock},
                                    new doorplugindtls {Doorplgn_Desc = "hasLights", DoorplgnDtls_Val = dr.BarLogPlgnDr_HasLights},
                                    new doorplugindtls {Doorplgn_Desc = "lockType", DoorplgnDtls_Val = dr.BarLogPlgnDr_LockType},
                                    new doorplugindtls {Doorplgn_Desc = "doorCloseDelay", DoorplgnDtls_Val = dr.BarLogPlgnDr_DoorCloseDelay},
                                    new doorplugindtls {Doorplgn_Desc = "maxLockingTime", DoorplgnDtls_Val = dr.BarLogPlgnDr_MaxLockingTime},
                                    new doorplugindtls {Doorplgn_Desc = "maxUnlockingTime", DoorplgnDtls_Val = dr.BarLogPlgnDr_MaxUnlockingTime},
                                    new doorplugindtls {Doorplgn_Desc = "extraLockingTime", DoorplgnDtls_Val = dr.BarLogPlgnDr_ExtraLockingTime},
                                    new doorplugindtls {Doorplgn_Desc = "extraUnlockingTime", DoorplgnDtls_Val = dr.BarLogPlgnDr_ExtraUnlockingTime},
                                    new doorplugindtls {Doorplgn_Desc = "lockOnMainsFailTime", DoorplgnDtls_Val = dr.BarLogPlgnDr_LockOnMainsFailTime},
                                    new doorplugindtls {Doorplgn_Desc = "lockOnCommFailTime", DoorplgnDtls_Val = dr.BarLogPlgnDr_LockOnCommFailTime},
                                    new doorplugindtls {Doorplgn_Desc = "unlockOnOpen", DoorplgnDtls_Val = dr.BarLogPlgnDr_UnlockOnOpen},
                                    new doorplugindtls {Doorplgn_Desc = "interiorLightLevel", DoorplgnDtls_Val = dr.BarLogPlgnDr_InteriorLightLevel},
                                    new doorplugindtls {Doorplgn_Desc = "exteriorLightLevel", DoorplgnDtls_Val = dr.BarLogPlgnDr_ExteriorLightLevel},
                                    new doorplugindtls {Doorplgn_Desc = "gipNumber", DoorplgnDtls_Val = blp.BarLogPlgn_GipN.ToString() },
                                    new doorplugindtls {Doorplgn_Desc = "gipAddress", DoorplgnDtls_Val = blp.BarLogPlgn_GipAddr.ToString() }
                                });
                                #endregion
                            }
                            else if (pluginType.Trim().ToLower().Equals("irshelfplugin") || pluginType.Equals("dummyshelf"))
                            {
                                irs = new();
                                blp.BarLogPlgn_Name = element.HasAttribute("name") ? element.GetAttribute("name") : "";
                                irs.BarLogPlgnIR_Depth = element.GetAttribute("depth");
                                irs.BarLogPlgnIR_Width = element.GetAttribute("width");

                                blp.BarLogPgn_Depth = Convert.ToInt32(irs.BarLogPlgnIR_Depth);
                                blp.BarLogPgn_Width = Convert.ToInt32(irs.BarLogPlgnIR_Width);

                                irs.BarLogPlgnIR_T0 = element.HasAttribute("T0") ? element.GetAttribute("T0") : "3";
                                irs.BarLogPlgnIR_T1 = element.HasAttribute("T1") ? element.GetAttribute("T1") : "0";
                                irs.BarLogPlgnIR_PgaPower1 = element.HasAttribute("pgaPower1") ? element.GetAttribute("pgaPower1") : "Mid";
                                irs.BarLogPlgnIR_PgaPower2 = element.HasAttribute("pgaPower2") ? element.GetAttribute("pgaPower2") : "Mid";
                                irs.BarLogPlgnIR_CmpPower = element.HasAttribute("pgaPower2") ? element.GetAttribute("pgaPower2") : "Mid";
                                irs.BarLogPlgnIR_Sensitivity = element.HasAttribute("sensitivity") ? element.GetAttribute("sensitivity") : "%0000000000000000";
                                irs.BarLogPlgnIR_InactiveSensors = element.HasAttribute("inactiveSensors") ? element.GetAttribute("inactiveSensors") : "%0000000000000000";
                                irs.BarLogPlgnIR_InactiveDefaults = element.HasAttribute("inactiveDefaults") ? element.GetAttribute("inactiveSensors") : "%0000000000000000";
                                irs.BarLogPlgnIR_GainAmp1Low = element.HasAttribute("gainAmp1Low") ? element.GetAttribute("gainAmp1Low") : "2.000";
                                irs.BarLogPlgnIR_GainAmp1High = element.HasAttribute("gainAmp1High") ? element.GetAttribute("gainAmp1High") : "4.000";
                                irs.BarLogPlgnIR_GainAmp2Low = element.HasAttribute("gainAmp2Low") ? element.GetAttribute("gainAmp2Low") : "2.286";
                                irs.BarLogPlgnIR_GainAmp2High = element.HasAttribute("gainAmp2High") ? element.GetAttribute("gainAmp2High") : "4.000";
                                irs.BarLogPlgnIR_CmpThresholdLow = element.HasAttribute("cmpThresholdLow") ? element.GetAttribute("cmpThresholdLow") : "0.5000";
                                irs.BarLogPlgnIR_CmpThresholdHigh = element.HasAttribute("cmpThresholdHigh") ? element.GetAttribute("cmpThresholdHigh") : "0.5000";
                                irs.BarLogPlgnIR_DebounceScans = element.HasAttribute("debounceScans") ? element.GetAttribute("debounceScans") : "2";
                                irs.BarLogPlgnIR_VendTime = element.HasAttribute("vendTime") ? element.GetAttribute("vendTime") : "10";
                                irs.BarLogPlgnIR_OccludeTime = element.HasAttribute("occludeTime") ? element.GetAttribute("occludeTime") : "20";
                                irs.BarLogPlgnIR_InitialRefillRequired = element.HasAttribute("initialRefillRequired") ? element.GetAttribute("initialRefillRequired") : "false";

                                if (pluginType.Equals("dummyShelf"))
                                {
                                    blp.BarLogPlgn_PluginType = "dummyShelf";
                                }

                                #region Add_To_JSON
                                //logical config
                                lgCnfg.DesLgCnfg_NameVal = findLogicalNumberFromDesc(LstLU, blp.BarLogPlgn_Name, out LUIndex, pluginType, bm.BarModel_Model.LstDesclogconfg);
                                if (string.IsNullOrEmpty(lgCnfg.DesLgCnfg_NameVal))
                                {
                                    blo.DltBrLogPlgns(BarModelID, modelName);
                                    cmrt.Comm_ErrorDesc = "-1| Logical Plugin info for " + pluginType + " did not save";
                                    return cmrt;
                                }
                                lgCnfg.LstDesclogconfgdtls = new List<Descprtnlogconfgdtls>
                                {
                                    new Descprtnlogconfgdtls
                                    {
                                        Descnfg_Desc = LstLU[LUIndex].Split(":")[1].TrimStart().TrimEnd()
                                    }
                                };
                                //IrShelf Plugin
                                bm.BarModel_Model.Lstirshelfplug.Add(
                                        new irshelfplugn
                                        {
                                            IrShlfPlgn_Orderno = IRShelfCount,
                                            Lstirshlfplgndtls = new List<irshelfplugndtls>
                                            {
                                                new irshelfplugndtls { IrShlfPlgnCnfg_Desc = "name", IrShlfDtl_Val = blp.BarLogPlgn_Name },
                                                new irshelfplugndtls { IrShlfPlgnCnfg_Desc = "gipNumber", IrShlfDtl_Val = blp.BarLogPlgn_GipN.ToString() },
                                                new irshelfplugndtls { IrShlfPlgnCnfg_Desc = "gipAddress", IrShlfDtl_Val = blp.BarLogPlgn_GipAddr.ToString() },
                                                new irshelfplugndtls { IrShlfPlgnCnfg_Desc = "depth", IrShlfDtl_Val = irs.BarLogPlgnIR_Depth },
                                                new irshelfplugndtls { IrShlfPlgnCnfg_Desc = "width", IrShlfDtl_Val = irs.BarLogPlgnIR_Width },
                                                new irshelfplugndtls { IrShlfPlgnCnfg_Desc = "gainAmp1Low", IrShlfDtl_Val = irs.BarLogPlgnIR_GainAmp1Low },
                                                new irshelfplugndtls { IrShlfPlgnCnfg_Desc = "gainAmp1High", IrShlfDtl_Val = irs.BarLogPlgnIR_GainAmp1High },
                                                new irshelfplugndtls { IrShlfPlgnCnfg_Desc = "gainAmp2Low", IrShlfDtl_Val = irs.BarLogPlgnIR_GainAmp2Low },
                                                new irshelfplugndtls { IrShlfPlgnCnfg_Desc = "gainAmp2High", IrShlfDtl_Val = irs.BarLogPlgnIR_GainAmp2High },
                                                new irshelfplugndtls { IrShlfPlgnCnfg_Desc = "T0", IrShlfDtl_Val = irs.BarLogPlgnIR_T0 },
                                                new irshelfplugndtls { IrShlfPlgnCnfg_Desc = "T1", IrShlfDtl_Val = irs.BarLogPlgnIR_T1 },
                                                new irshelfplugndtls { IrShlfPlgnCnfg_Desc = "pgaPower1", IrShlfDtl_Val = irs.BarLogPlgnIR_PgaPower1 },
                                                new irshelfplugndtls { IrShlfPlgnCnfg_Desc = "pgaPower2", IrShlfDtl_Val = irs.BarLogPlgnIR_PgaPower2 },
                                                new irshelfplugndtls { IrShlfPlgnCnfg_Desc = "pgaPower2", IrShlfDtl_Val = irs.BarLogPlgnIR_CmpPower },
                                                new irshelfplugndtls { IrShlfPlgnCnfg_Desc = "sensitivity", IrShlfDtl_Val = irs.BarLogPlgnIR_Sensitivity },
                                                new irshelfplugndtls { IrShlfPlgnCnfg_Desc = "inactiveSensors", IrShlfDtl_Val = irs.BarLogPlgnIR_InactiveSensors },
                                                new irshelfplugndtls { IrShlfPlgnCnfg_Desc = "inactiveDefaults", IrShlfDtl_Val = irs.BarLogPlgnIR_InactiveDefaults },
                                                new irshelfplugndtls { IrShlfPlgnCnfg_Desc = "cmpThresholdLow", IrShlfDtl_Val = irs.BarLogPlgnIR_CmpThresholdLow },
                                                new irshelfplugndtls { IrShlfPlgnCnfg_Desc = "cmpThresholdHigh", IrShlfDtl_Val = irs.BarLogPlgnIR_CmpThresholdHigh },
                                                new irshelfplugndtls { IrShlfPlgnCnfg_Desc = "debounceScans", IrShlfDtl_Val = irs.BarLogPlgnIR_DebounceScans },
                                                new irshelfplugndtls { IrShlfPlgnCnfg_Desc = "vendTime", IrShlfDtl_Val = irs.BarLogPlgnIR_VendTime },
                                                new irshelfplugndtls { IrShlfPlgnCnfg_Desc = "occludeTime", IrShlfDtl_Val = irs.BarLogPlgnIR_OccludeTime },
                                                new irshelfplugndtls { IrShlfPlgnCnfg_Desc = "initialRefillRequired", IrShlfDtl_Val = irs.BarLogPlgnIR_InitialRefillRequired },
                                            }
                                        }
                                    );
                                #endregion
                                IRShelfCount++;
                            }

                            LstLogicalPlugn.Add(blp);
                            cmrt = blo.SvBrMdlLgclPlgn(new List<BarModelLogicalPlugin> { blp });
                            if (cmrt.Comm_ErrorDesc.Split("|")[0] == "-1")
                            {
                                blo.DltBrLogPlgns(BarModelID, modelName);
                                cmrt.Comm_ErrorDesc = "-1| Logical Plugin info for " + pluginType + " did not save";
                                return cmrt;
                            }
                            int BarLogPlgnID = Convert.ToInt32(cmrt.Comm_ErrorDesc.Split("|")[0]);

                            if (ble != null)
                            {
                                ble.BarLogPlgnId = BarLogPlgnID;
                                cmrt = blo.SvBrLogPlgnBle(ble);
                                if (cmrt.Comm_ErrorDesc.Contains("-1"))
                                {
                                    blo.DltBrLogPlgns(BarModelID, modelName);
                                    cmrt.Comm_ErrorDesc = "-1| Logical Plugin info for " + pluginType + " did not save";
                                    return cmrt;
                                }
                            }
                            else if (wip != null)
                            {
                                wip.BarLogPlgnId = BarLogPlgnID;
                                cmrt = blo.SvBrLogPlgnWip(wip);
                                if (cmrt.Comm_ErrorDesc.Contains("-1"))
                                {
                                    blo.DltBrLogPlgns(BarModelID, modelName);
                                    cmrt.Comm_ErrorDesc = "-1| Logical Plugin info for " + pluginType + " did not save";
                                    return cmrt;
                                }
                            }
                            else if (xp != null)
                            {
                                xp.BarLogPlgnId = BarLogPlgnID;
                                cmrt = blo.SvBrLogPlgnXp(xp);
                                if (cmrt.Comm_ErrorDesc.Contains("-1"))
                                {
                                    blo.DltBrLogPlgns(BarModelID, modelName);
                                    cmrt.Comm_ErrorDesc = importFailed;
                                    return cmrt;
                                }
                            }
                            else if (Zig != null)
                            {
                                Zig.BarLogPlgnId = BarLogPlgnID;
                                cmrt = blo.SvBrLogPlgnZig(Zig);
                                if (cmrt.Comm_ErrorDesc.Contains("-1"))
                                {
                                    blo.DltBrLogPlgns(BarModelID, modelName);
                                    cmrt.Comm_ErrorDesc = importFailed;
                                    return cmrt;
                                }
                            }
                            else if (dr != null)
                            {
                                dr.BarLogPlgnId = BarLogPlgnID;
                                cmrt = blo.SvBrLogPlgnDr(dr);
                                if (cmrt.Comm_ErrorDesc.Contains("-1"))
                                {
                                    blo.DltBrLogPlgns(BarModelID, modelName);
                                    cmrt.Comm_ErrorDesc = "-1| Logical Plugin info for " + pluginType + " did not save";
                                    return cmrt;
                                }
                            }
                            else if (irs != null)
                            {
                                irs.BarLogPlgnId = BarLogPlgnID;
                                cmrt = blo.SvBrLogPlgnIRs(new List<BarModelLogicalPluginIrShelf> { irs });
                                if (cmrt.Comm_ErrorDesc.Contains("-1"))
                                {
                                    blo.DltBrLogPlgns(BarModelID, modelName);
                                    cmrt.Comm_ErrorDesc = "-1| Logical Plugin info for " + pluginType + " did not save";
                                    return cmrt;
                                }
                            }

                            if (lgCnfg != null)
                                bm.BarModel_Model.LstDesclogconfg.Add(lgCnfg);
                            unitIndex++;
                        }
                    }
                    #endregion

                    //Once entire bar model object is genenated; save it to DB
                    #region save_barmodel
                    bm.BarModelID = BarModelID;
                    bm.BarModel_Model.LstDesclogconfg = bm.BarModel_Model.LstDesclogconfg.OrderBy(o => Convert.ToInt32(o.DesLgCnfg_NameVal)).ToList();
                    bm.BarModel_Model.LstDescphyconfg = bm.BarModel_Model.LstDescphyconfg.OrderBy(o => Convert.ToInt32(o.DesPhyCnfg_NameVal)).ToList();
                    cmrt = blo.SaveBarmodel(bm);

                    if (cmrt.Comm_ErrorDesc.Contains("-1"))
                    {
                        blo.DltBrLogPlgns(BarModelID, modelName);
                        cmrt.Comm_ErrorDesc = "-1 | Model structure is created; However could not save to the database";
                        return cmrt;
                    }
                    #endregion

                    //At last save the bar location data for the same
                    #region save_barlocation
                    if (BarModelID > 0)
                    {
                        cmrt = blo.GenerateBarLocWhlBarModelSv(BarModelID);
                        if (cmrt.Comm_ErrorDesc != null)
                        {
                            blo.DltBrLogPlgns(BarModelID, modelName);
                            cmrt.Comm_ErrorDesc = "-1 | Model was saved; However barlocation data failed to generate";
                            return cmrt;
                        }
                    }
                    #endregion
                    cmrt = new Comretvalues { Comm_ErrorDesc = "0|Imported Successfully" };
                }
                else
                {
                    blo.DltBrLogPlgns(BarModelID, modelName);
                    cmrt = new Comretvalues { Comm_ErrorDesc = fileNameMismatch };
                }
            }
            catch (Exception ex)
            {
                blo.DltBrLogPlgns(BarModelID, modelName);
                cmrt = new Comretvalues { Comm_ErrorDesc = importFailed };
                S5NTP.ErrorPublisher.S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new DataSet();
                dstDB = ErrorPublish.ErrorPublish(ex, helper_repository.strinternalerror + " - XmlImport", this.GetType().Name);
            }
            return cmrt;
        }

        //Find the LU number and Logical description
        /// <summary>
        /// SMR 
        /// method searches through a list of strings to find a logical number based on a specified search parameter and retrieves the index of the found string within the list. 
        /// It optionally modifies the search approach based on the source of the request.
        /// 1. The method first checks if the provided list pLstLU has any elements. If it is empty, the method immediately returns an empty string. 
        /// 2. It iterates through each string in pLstLU:
        ///    a. If a string contains the psearchParameter, it tries to find a logical number using regular expressions:
        ///        i. It first checks for a number enclosed in square brackets[].
        ///       ii. If that fails, it checks for a number enclosed in parentheses().
        ///    b. If a match is found, 
        ///        i. It searches in logicalConfigLst; if LU number is already existed then continue searches in pLstLU
        ///       ii. finally, the method sets the LUIndex to the index of the matched string and returns the found logical number.
        /// 3. If no logical number is found after the first iteration and pSource equals "doorPlugin", the method performs a second search—this time checking for a specific door name "Door (cold cube,". It follows the same matching criteria as above.
        /// 4. In case of any exceptions occurring during the process, the method catches the exception and sets the result string LU to empty before exiting.
        /// </summary>
        /// <param name="pLstLU">List<string></param>
        /// <param name="psearchParameter">string</param>
        /// <param name="LUIndex">int</param>
        /// <param name="pSource">string</param>
        /// <param name="logicalConfigLst">List<DescriptnLogConfg></param>
        /// <returns></returns>
        private string findLogicalNumberFromDesc(List<string> pLstLU, string psearchParameter, out int LUIndex, string pSource, List<DescriptnLogConfg> logicalConfigLst)
        {
            string LU = string.Empty;
            string pattern = @"\[(\d+)\]";
            string patten2 = @"\((\d+)\)";
            LUIndex = 0;
            string doorName = "Door (cold cube,";
            try
            {
                if (pLstLU.Count > 0)
                {
                    foreach (string s in pLstLU)
                    {
                        if (s.ToLower().Trim().Contains(psearchParameter.ToLower().Trim()))
                        {
                            Match match = Regex.Match(s, pattern);
                            if (match.Success)
                            {
                                LU = match.Groups[1].Value;

                                if(logicalConfigLst.Count > 0)
                                {
                                    if(logicalConfigLst.Any(a => a.DesLgCnfg_NameVal == pLstLU.IndexOf(s).ToString()))
                                        continue;
                                    else
                                    {
                                        LUIndex = pLstLU.IndexOf(s);
                                        break;
                                    }
                                }
                                else
                                {
                                    LUIndex = pLstLU.IndexOf(s);
                                    break;
                                }
                                
                            }
                            else
                            {
                                Match match1 = Regex.Match(s, patten2);
                                if (match1.Success)
                                {
                                    LU = match1.Groups[1].Value;
                                    if (logicalConfigLst.Count > 0)
                                    {
                                        if (logicalConfigLst.Any(a => a.DesLgCnfg_NameVal == pLstLU.IndexOf(s).ToString()))
                                            continue;
                                        else
                                        {
                                            LUIndex = pLstLU.IndexOf(s);
                                            break;
                                        }
                                    }
                                    else
                                    {
                                        LUIndex = pLstLU.IndexOf(s);
                                        break;
                                    }
                                }
                            }
                        }
                    }

                    if (string.IsNullOrEmpty(LU) && pSource == "doorPlugin")
                    {
                        foreach (string s in pLstLU)
                        {
                            if (s.ToLower().Trim().Contains(doorName.ToLower().Trim()))
                            {
                                Match match = Regex.Match(s, pattern);
                                if (match.Success)
                                {
                                    LU = match.Groups[1].Value;
                                    if (logicalConfigLst.Count > 0)
                                    {
                                        if (logicalConfigLst.Any(a => a.DesLgCnfg_NameVal == pLstLU.IndexOf(s).ToString()))
                                            continue;
                                        else
                                        {
                                            LUIndex = pLstLU.IndexOf(s);
                                            break;
                                        }
                                    }
                                    else
                                    {
                                        LUIndex = pLstLU.IndexOf(s);
                                        break;
                                    }
                                }
                                else
                                {
                                    Match match1 = Regex.Match(s, patten2);
                                    if (match1.Success)
                                    {
                                        LU = match1.Groups[1].Value;
                                        if (logicalConfigLst.Count > 0)
                                        {
                                            if (logicalConfigLst.Any(a => a.DesLgCnfg_NameVal == pLstLU.IndexOf(s).ToString()))
                                                continue;
                                            else
                                            {
                                                LUIndex = pLstLU.IndexOf(s);
                                                break;
                                            }
                                        }
                                        else
                                        {
                                            LUIndex = pLstLU.IndexOf(s);
                                            break;
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LU = string.Empty;
            }
            return LU;
        }

        /// <summary>
        /// This method recursively traverses an XML document, starting from a given node, and removes all comment nodes. 
        /// It uses a backward loop to safely remove nodes without skipping any, and recursion to ensure that all nodes in the document are checked
        /// </summary>
        /// <param name="node"></param>
        static void RemoveComments(XmlNode node)
        {
            for (int i = node.ChildNodes.Count - 1; i >= 0; i--)
            {
                XmlNode child = node.ChildNodes[i];
                if (child.NodeType == XmlNodeType.Comment)
                {
                    node.RemoveChild(child);
                }
                else
                {
                    RemoveComments(child);
                }
            }
        }
    }
}
