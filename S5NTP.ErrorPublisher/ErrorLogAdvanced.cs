using System.Data;
namespace S5NTP.ErrorPublisher
{
    #region LogIntoFile_using_Both_Conventional_Log4Net
    /// <summary>
    /// Implements IErrorLogger
    /// Logging in both ways
    /// 1. Log the error using Log4net
    /// 2. Log the error to text file using conventional methods
    /// </summary>
    internal class ErrorLogAdvanced : IErrorLogger
    {
        static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// Logs the error message
        /// accepts Application configuration defaults from main projects
        /// </summary>
        /// <param name="ex"></param>
        /// <param name="configuration"></param>
        /// <returns></returns>
        public DataSet LogMessage(Exception ex, ApplicationDefaults configuration)
        {
            CustomisedErrorHandler errorpublish = new CustomisedErrorHandler();
            DataSet dstErrors = new DataSet();
            DataTable dtbl = errorpublish.Retdttable();
            DataRow drwErrorRow;
            try
            {
                log4net.Config.XmlConfigurator.Configure();
                log.Error(ex.Message);

                dstErrors=errorpublish.Publish(ex.Message, configuration);
            }
            catch (Exception excErr)
            {
                dstErrors = errorpublish.Publish(excErr.Message, configuration);
            }
            return dstErrors;
        }

        /// <summary>
        /// Log the error with method names and entire objects, 
        /// accepts Application configuration defaults from main projects
        /// </summary>
        /// <param name="ex"></param>
        /// <param name="userid"></param>
        /// <param name="objName"></param>
        /// <param name="configuration"></param>
        /// <returns></returns>
        public DataSet LogMessage(Exception ex, string userid, object? objName, ApplicationDefaults configuration)
        {
            CustomisedErrorHandler errorpublish = new CustomisedErrorHandler();
            DataSet dstErrors = new DataSet();
            try
            {
                log4net.Config.XmlConfigurator.Configure();
                log.Error(string.Format(userid, objName), ex);

                dstErrors = errorpublish.Publish(ex, userid, objName, configuration);
            }
            catch (Exception excErr)
            {
                dstErrors = errorpublish.Publish(excErr.Message, configuration);
            }
            return dstErrors;
        }

        /// <summary>
        /// Log the error based on the all the accepting parameters, and email the log based on flag
        /// accepts Application configuration defaults from main projects
        /// </summary>
        /// <param name="excError"></param>
        /// <param name="userid"></param>
        /// <param name="objName"></param>
        /// <param name="blnoeml"></param>
        /// <param name="configuration"></param>
        /// <returns></returns>
        public DataSet LogMessage(Exception excError, string userid, object? objName, bool blnoeml, ApplicationDefaults configuration)
        {
            CustomisedErrorHandler errorpublish = new CustomisedErrorHandler();
            DataSet dstErrors = new DataSet();
            try
            {
                log4net.Config.XmlConfigurator.Configure();
                log.Error(string.Format(userid, objName), excError);

                dstErrors = errorpublish.Publish(excError, userid, objName, blnoeml, configuration);
            }
            catch (Exception excErr)
            {
                dstErrors = errorpublish.Publish(excErr.Message, configuration);
            }
            return dstErrors;
        }
        public void LogMessage(string strmessage, ApplicationDefaults configuration)
        {
            CustomisedErrorHandler errorpublish = new CustomisedErrorHandler();
            DataSet dstErrors = new DataSet();
            try
            {
                dstErrors = errorpublish.Publish(strmessage, configuration);
            }
            catch (Exception excErr)
            {
                dstErrors = errorpublish.Publish(strmessage, configuration);
            }
            //return dstErrors;
        }
    }
    #endregion
}
