global using NTPS5.BsnsOps.Model;
using System.Data;
namespace S5NTP.ErrorPublisher
{
    public class S5NTPErrorPublisher
    {
        readonly IErrorLogger elog;
        private ApplicationDefaults _appDflts;

        //Error Log Mode Selector
        public enum ErrModSelector
        {
            FileLogger = 1,
            Log4Net = 2,
            DualMode = 3
        }

        public enum ErrLogPath
        {
            ERPATH,
            TracePath,
            DataTracePath,
            PMSLog
        }

        /// <summary>
        /// Error publisher constructor which appects ApplicationDefaults 
        /// ApplicationDefaults - has log file related default configuration level values
        /// based on configuration in appsettings.json file, it picks the appropriate error handler
        /// 1. Error file logger
        /// 2. Error Log4net logger
        /// 3. Error Advance logger (both)
        /// </summary>
        /// <param name="applicationDefaults"></param>
        public S5NTPErrorPublisher(ApplicationDefaults applicationDefaults)
        {
            _appDflts = applicationDefaults;

            ErrPath.ErrPathValue = "";

            int LogValue = Convert.ToInt32(_appDflts.LogMode);

            if (LogValue == (int)ErrModSelector.Log4Net)
            {
                elog = new ErrorLog4NetHandler();
            }
            else if (LogValue == (int)ErrModSelector.FileLogger)
            {
                elog = new ErrorFileLogger();
            }
            else
            {
                elog = new ErrorLogAdvanced();
            }
        }

        public S5NTPErrorPublisher(ApplicationDefaults applicationDefaults, ErrLogPath logPath)
        {
            _appDflts = applicationDefaults;

            ErrPath.ErrPathValue = logPath.ToString();

            int LogValue = Convert.ToInt32(_appDflts.LogMode);

            if (LogValue == (int)ErrModSelector.Log4Net)
            {
                elog = new ErrorLog4NetHandler();
            }
            else if (LogValue == (int)ErrModSelector.FileLogger)
            {
                elog = new ErrorFileLogger();
            }
            else
            {
                elog = new ErrorLogAdvanced();
            }
        }

        /// <summary>
        /// Common methods to select the log path with specified object parameters 
        /// </summary>
        /// <param name="Excep">Exception </param>
        /// <param name="ErrObj">Method Object - can be null</param>
        /// <param name="UserId">Specific value or method name</param>
        /// <param name="blnoeml">flag for sending email</param>
        public DataSet ErrorPublish(Exception Excep, object? ErrObj, string UserId, bool blnoeml)
        {
            //Send Error Logs via email
            DataSet dstErrors = new DataSet();
            dstErrors = elog.LogMessage(Excep, UserId, ErrObj, blnoeml, _appDflts);
            return dstErrors;
        }
        public DataSet ErrorPublish(Exception Excep, object? ErrObj, string UserId)
        {
            DataSet dstErrors = new DataSet();
            dstErrors = elog.LogMessage(Excep, UserId, ErrObj, _appDflts);
            return dstErrors;
        }
        public DataSet ErrorPublish(Exception Excep)
        {
            DataSet dstErrors = new DataSet();
            dstErrors = elog.LogMessage(Excep, _appDflts);
            return dstErrors;
        }
        public void ErrorPublish(string strmessage)
        {
            DataSet dstErrors = new DataSet();
            elog.LogMessage(strmessage, _appDflts);
        }
    }

}
