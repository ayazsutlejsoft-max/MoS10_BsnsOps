using System.Data;

namespace S5NTP.ErrorPublisher
{
    /// <summary>
    /// Interface to enable loose couple coding for error logging
    /// Implemented in Constructor DependencyInjection
    /// </summary>
    internal interface IErrorLogger
    {
        DataSet LogMessage(Exception ex, ApplicationDefaults _ApplicationDefaults);
        DataSet LogMessage(Exception ex, string userid, object? objName, ApplicationDefaults _ApplicationDefaults);
        DataSet LogMessage(Exception excError, string userid, object? objName, bool blnoeml, ApplicationDefaults _ApplicationDefaults);
        void LogMessage(string strmesg, ApplicationDefaults _ApplicationDefaults);
    }
}
