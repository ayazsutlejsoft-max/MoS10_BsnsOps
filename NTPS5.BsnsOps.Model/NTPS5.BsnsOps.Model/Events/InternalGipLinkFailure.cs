namespace NTPS5.BsnsOps.Model.Events
{
    public class InternalGipLinkFailure : IInternalGipLinkFailure
    {
        public string IntrnlGF_Bar_BarID { get; set; }
        public int IntrnlGF_GipN { get; set; }
        public int IntrnlGF_PluginN { get; set; }
        public int IntrnlGF_EventTime { get; set; }
        public int IntrnlGF_ErrorCode { get; set; }
        public int IntrnlGF_Data { get; set; }
    }
}
