
using System.Data;
namespace S5NTP.ErrorPublisher
{
    #region LogIntoFile_in_Log4Net
    /// <summary>
    /// Implements IErrorLogger
    /// Log the error using Log4net
    /// </summary>
    internal class ErrorLog4NetHandler : IErrorLogger
    {
        static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        public DataSet LogMessage(Exception ex, ApplicationDefaults configuration)
        {
            DataSet dstErrors = new DataSet();
            CustomisedErrorHandler errorpublish = new CustomisedErrorHandler();
            try
            {
                log4net.Config.XmlConfigurator.Configure();
                //log.Debug(Environment.NewLine);
                log.Error(ex);
                //log.Debug(Environment.NewLine);
                dstErrors = errorpublish.Publish(ex.Message, configuration);
            }
            catch (Exception excErr)
            {
               
                dstErrors = errorpublish.Publish(excErr.Message, configuration);
            }
            return dstErrors;
        }

        public DataSet LogMessage(Exception ex, string userid, object? objName, ApplicationDefaults configuration)
        {
            CustomisedErrorHandler errorpublish = new CustomisedErrorHandler();
            DataSet dstErrors = new DataSet();
            try
            {
                log4net.Config.XmlConfigurator.Configure();
                log.Error(string.Format(userid, objName), ex);
                dstErrors = errorpublish.Publish(ex, userid, objName,false, configuration);
            }
            catch (Exception excErr)
            {
               
                errorpublish.Publish(excErr.Message, configuration);
            }
            return dstErrors;
        }

        public DataSet LogMessage(Exception excError, string userid, object? objName, bool blnoeml, ApplicationDefaults configuration)
        {
            CustomisedErrorHandler errorpublish = new CustomisedErrorHandler();
            DataSet dstErrors = new DataSet();
            try
            {
                log4net.Config.XmlConfigurator.Configure();
                log.Error(string.Format(userid, objName), excError);
                dstErrors = errorpublish.Publish(excError, userid, objName, configuration);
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
