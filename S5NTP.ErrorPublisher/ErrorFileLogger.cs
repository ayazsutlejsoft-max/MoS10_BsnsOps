using System.Data;

namespace S5NTP.ErrorPublisher
{
    #region LogIntoFile_in_Conventional_Method
    /// <summary>
    /// Implements IErrorLogger
    /// Log the error to text file using conventional methods
    /// </summary>
    internal class ErrorFileLogger : IErrorLogger
    {
        public DataSet LogMessage(Exception excError, ApplicationDefaults configuration)
        {
            CustomisedErrorHandler errorpublsh = new CustomisedErrorHandler();
            DataSet dstErrors = new DataSet();
            DataTable dtbl = errorpublsh.Retdttable();
            DataRow drwErrorRow;
            try
            {
                Random rn = new Random(650);
                dstErrors = errorpublsh.Publish(excError.Message, configuration);
         
            }
            catch (Exception excErr)
            {
                Random rn = new Random(650);
                dstErrors=errorpublsh.Publish(excErr.Message, configuration);
             
            }
            return dstErrors;
        }

        public DataSet LogMessage(Exception ex, string userid, object? objName, ApplicationDefaults configuration)
        {
            CustomisedErrorHandler errorpublsh = new CustomisedErrorHandler();
            DataSet dstErrors = new DataSet();
            try
            {
                dstErrors=errorpublsh.Publish(ex, userid, objName, configuration);
            }
            catch (Exception excErr)
            {
                errorpublsh.Publish(excErr.Message, configuration);
            }
            return dstErrors;
        }

        public DataSet LogMessage(Exception excError, string userid, object? objName, bool blnoeml, ApplicationDefaults configuration)
        {
            CustomisedErrorHandler errorpublish = new CustomisedErrorHandler();
            DataSet dstErrors = new DataSet(); 
            try
            {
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
