namespace NTPS5.BsnsOps.Model
{
    public class AppSettings
    {
        public Logging? Logging { get; set; }
        public string? AllowedHosts { get; set; }        
        public ApplicationDefaults? ApplicationDefaults { get; set; }
    }

    public class Logging
    {
        public LogLevel? LogLevel { get; set; }
    }

    public class ConfigurationModel
    {
        public string? DBConnection { get; set; }
    }

    public class LogLevel
    {
        public string? Default { get; set; }
        public string? Warning { get; set; }
        public string? Error { get; set; }
    }
    public class ApplicationDefaults //: IDisposable
    {
        public ConfigurationModel? ConnectionStrings { get; set; }
        public int TimeOut { get; set; }
        public int LogMode { get; set; }
        public string? ERPATH { get; set; }
        public string? DataTracePath { get; set; }
        public string? PMSTracePath { get; set; }
        public int LOGERROR { get; set; }
        public string? SRVCRPLYPATH { get; set; }
        public List<string> Services { get; set; }
        public string? AUTOREPORTPATH { get; set; }
        public string? AutoReportTemplatesPath { get; set; }
        public string? minibarlogo { get; set; }
        public string? DBType { get; set; }

        public string? POSTDATAPATH { get; set; }
        public string? LOGFILESIZEMB { get; set; }

        public string? BRMDLXMLSVPATH { get; set; }
        public string? EMAILLOGPATH { get; set; }
        public string? RMBRINVLOGPATH { get; set; }
        public int MMSSERVICE { get; set; }
        public string? NONTRNSCPSPS {  get; set; }

        public string? HHUDATAPATH { get; set; }

        //public void Dispose()
        //{
        //    throw new NotImplementedException();
        //}
    }
}