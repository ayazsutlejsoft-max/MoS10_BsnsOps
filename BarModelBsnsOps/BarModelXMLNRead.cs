using System.Xml.Serialization;

namespace BarModelBsnsOps.XMLModel
{
    // using System.Xml.Serialization;
    // XmlSerializer serializer = new XmlSerializer(typeof(BarModel));
    // using (StringReader reader = new StringReader(xml))
    // {
    //    var test = (BarModel)serializer.Deserialize(reader);
    // }

    [XmlRoot(ElementName = "ident")]
    public class Ident
    {

        [XmlElement(ElementName = "description")]
        public string Description { get; set; }

        [XmlAttribute(AttributeName = "modelName")]
        public string ModelName { get; set; }

        [XmlAttribute(AttributeName = "familyName")]
        public string FamilyName { get; set; }

        [XmlAttribute(AttributeName = "chillerType")]
        public string ChillerType { get; set; }

        [XmlText]
        public string Text { get; set; }
    }

    [XmlRoot(ElementName = "directCommPlugin")]
    public class DirectCommPlugin
    {

        [XmlAttribute(AttributeName = "hostCommTimeout")]
        public int HostCommTimeout { get; set; }

        [XmlAttribute(AttributeName = "directConnectTime")]
        public int DirectConnectTime { get; set; }
    }

    [XmlRoot(ElementName = "essentialPlugins")]
    public class EssentialPlugins
    {

        [XmlElement(ElementName = "directCommPlugin")]
        public DirectCommPlugin DirectCommPlugin { get; set; }

        [XmlElement(ElementName = "dataStorePlugin")]
        public object DataStorePlugin { get; set; }

        [XmlElement(ElementName = "configPlugin")]
        public object ConfigPlugin { get; set; }

        [XmlElement(ElementName = "globalPlugin")]
        public object GlobalPlugin { get; set; }

        [XmlElement(ElementName = "powerPlugin")]
        public object PowerPlugin { get; set; }

        [XmlElement(ElementName = "refillPlugin")]
        public object RefillPlugin { get; set; }

        [XmlElement(ElementName = "safePlugin")]
        public object SafePlugin { get; set; }
    }

    [XmlRoot(ElementName = "wiportCommPlugin")]
    public class WiportCommPlugin
    {

        [XmlAttribute(AttributeName = "hostCommTimeout")]
        public int HostCommTimeout { get; set; }

        [XmlAttribute(AttributeName = "hostCommFailTime")]
        public int HostCommFailTime { get; set; }

        [XmlAttribute(AttributeName = "gipNumber")]
        public int GipNumber { get; set; }

        [XmlAttribute(AttributeName = "gipAddress")]
        public int GipAddress { get; set; }
    }

    [XmlRoot(ElementName = "bluetoothCommPlugin")]
    public class BluetoothCommPlugin
    {

        [XmlAttribute(AttributeName = "hostCommTimeout")]
        public int HostCommTimeout { get; set; }

        [XmlAttribute(AttributeName = "gipNumber")]
        public int GipNumber { get; set; }

        [XmlAttribute(AttributeName = "gipAddress")]
        public int GipAddress { get; set; }
    }

    [XmlRoot(ElementName = "doorPlugin")]
    public class DoorPlugin
    {

        [XmlAttribute(AttributeName = "name")]
        public string Name { get; set; }

        [XmlAttribute(AttributeName = "lockType")]
        public string LockType { get; set; }

        [XmlAttribute(AttributeName = "doorCloseDelay")]
        public int DoorCloseDelay { get; set; }

        [XmlAttribute(AttributeName = "maxLockingTime")]
        public int MaxLockingTime { get; set; }

        [XmlAttribute(AttributeName = "maxUnlockingTime")]
        public int MaxUnlockingTime { get; set; }

        [XmlAttribute(AttributeName = "lockOnCommFailTime")]
        public int LockOnCommFailTime { get; set; }

        [XmlAttribute(AttributeName = "lockOnMainsFailTime")]
        public int LockOnMainsFailTime { get; set; }

        [XmlAttribute(AttributeName = "interiorLightLevel")]
        public int InteriorLightLevel { get; set; }

        [XmlAttribute(AttributeName = "exteriorLightLevel")]
        public int ExteriorLightLevel { get; set; }

        [XmlAttribute(AttributeName = "extraLockingTime")]
        public int ExtraLockingTime { get; set; }

        [XmlAttribute(AttributeName = "extraUnlockingTime")]
        public int ExtraUnlockingTime { get; set; }

        [XmlAttribute(AttributeName = "unlockOnOpen")]
        public int UnlockOnOpen { get; set; }

        [XmlAttribute(AttributeName = "gipNumber")]
        public int GipNumber { get; set; }

        [XmlAttribute(AttributeName = "gipAddress")]
        public int GipAddress { get; set; }
    }

    [XmlRoot(ElementName = "irShelfPlugin")]
    public class IrShelfPlugin
    {

        [XmlAttribute(AttributeName = "name")]
        public string Name { get; set; }

        [XmlAttribute(AttributeName = "depth")]
        public int Depth { get; set; }

        [XmlAttribute(AttributeName = "width")]
        public int Width { get; set; }

        [XmlAttribute(AttributeName = "gainAmp1Low")]
        public string GainAmp1Low { get; set; }

        [XmlAttribute(AttributeName = "gainAmp1High")]
        public string GainAmp1High { get; set; }

        [XmlAttribute(AttributeName = "gainAmp2Low")]
        public string GainAmp2Low { get; set; }

        [XmlAttribute(AttributeName = "gainAmp2High")]
        public string GainAmp2High { get; set; }

        [XmlAttribute(AttributeName = "gipNumber")]
        public int GipNumber { get; set; }

        [XmlAttribute(AttributeName = "gipAddress")]
        public int GipAddress { get; set; }

        [XmlAttribute(AttributeName = "cmpThresholdLow")]
        public double CmpThresholdLow { get; set; }

        [XmlAttribute(AttributeName = "cmpThresholdHigh")]
        public double CmpThresholdHigh { get; set; }

        [XmlAttribute(AttributeName = "sensitivity")]
        public string Sensitivity { get; set; }

        // KRTK - 06/05/2024 - Additional attributes

        [XmlAttribute(AttributeName = "T0")]
        public int T0 { get; set; }
        [XmlAttribute(AttributeName = "T1")]
        public int T1 { get; set; }
        [XmlAttribute(AttributeName = "pgaPower1")]
        public string? PgaPower1 { get; set; }
        [XmlAttribute(AttributeName = "pgaPower2")]
        public string? PgaPower2 { get; set; }
        [XmlAttribute(AttributeName = "cmpPower")]
        public string? CmpPower { get; set; }
        [XmlAttribute(AttributeName = "inactiveSensors")]
        public string? Inactive { get; set; }
        [XmlAttribute(AttributeName = "debounceScans")]
        public int DebounceScans { get; set; }
        [XmlAttribute(AttributeName = "vendTime")]
        public int VendTime { get; set; }
        [XmlAttribute(AttributeName = "occludeTime")]
        public int OccludeTime { get; set; }
        [XmlAttribute(AttributeName = "initialRefillRequired")]
        public bool IntialRefillRequired { get; set; }
    }

    [XmlRoot(ElementName = "optionalPlugins")]
    public class OptionalPlugins
    {

        [XmlElement(ElementName = "wiportCommPlugin")]
        public WiportCommPlugin WiportCommPlugin { get; set; }

        [XmlElement(ElementName = "bluetoothCommPlugin")]
        public BluetoothCommPlugin BluetoothCommPlugin { get; set; }

        [XmlElement(ElementName = "doorPlugin")]
        public DoorPlugin DoorPlugin { get; set; }

        [XmlElement(ElementName = "irShelfPlugin")]
        public List<IrShelfPlugin> IrShelfPlugin { get; set; }

        //KRTK - 06/05/2024 - Added plugins as per requirement
        [XmlElement(ElementName = "xportCommPlugin")]
        public XportCommPlugin xportCommPlugin { get; set; }
        [XmlElement(ElementName = "zigbeeCommPlugin")]
        public ZigbeeCommPlugin zigbeeCommPlugin { get; set; }
    }

    [XmlRoot(ElementName = "barModel")]
    public class BarModel
    {

        [XmlElement(ElementName = "ident")]
        public Ident Ident { get; set; }

        [XmlElement(ElementName = "essentialPlugins")]
        public EssentialPlugins EssentialPlugins { get; set; }

        [XmlElement(ElementName = "optionalPlugins")]
        public OptionalPlugins OptionalPlugins { get; set; }
        [XmlElement(ElementName = "hotelSettings")]
        public HotelSettings HotelSettings { get; set; }

        [XmlAttribute(AttributeName = "xsi")]
        public string Xsi { get; set; }

        [XmlText]
        public string Text { get; set; }
    }

    [XmlRoot(ElementName = "xportCommPlugin")]
    public class XportCommPlugin
    {

        [XmlAttribute(AttributeName = "hostCommTimeout")]
        public int HostCommTimeout { get; set; }

        [XmlAttribute(AttributeName = "hostCommFailTime")]
        public int HostCommFailTime { get; set; }

        [XmlAttribute(AttributeName = "gipNumber")]
        public int GipNumber { get; set; }

        [XmlAttribute(AttributeName = "gipAddress")]
        public int GipAddress { get; set; }
    }

    [XmlRoot(ElementName = "zigbeeCommPlugin")]
    public class ZigbeeCommPlugin
    {

        [XmlAttribute(AttributeName = "hostCommTimeout")]
        public int HostCommTimeout { get; set; }

        [XmlAttribute(AttributeName = "hostCommFailTime")]
        public int HostCommFailTime { get; set; }

        [XmlAttribute(AttributeName = "gipNumber")]
        public int GipNumber { get; set; }

        [XmlAttribute(AttributeName = "gipAddress")]
        public int GipAddress { get; set; }
    }

    [XmlRoot("hotelSettings")]
    public class HotelSettings
    {
        [XmlElement("add")]
        public List<Setting> Settings { get; set; }
        public string GetValue(string key)
        {
            if (Settings != null && Settings.Count > 0)
            {
                return Settings.FirstOrDefault(w => w.Key == key)?.Value ?? string.Empty;
            }
            return string.Empty;
        }
    }

    public class Setting
    {
        [XmlAttribute("key")]
        public string Key { get; set; }

        [XmlAttribute("value")]
        public string Value { get; set; }
    }

}
