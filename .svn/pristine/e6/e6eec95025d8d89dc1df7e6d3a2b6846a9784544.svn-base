using NTPS5.BsnsOps.Model;﻿
using NTPS5.BsnsOps.Model.Events;
using S5NTP.ErrorPublisher;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Net;
using System.Net.Mail;

namespace S5NTP.ResourcesBsnsOps
{
    public class CommChannel
    {
        private static EmailOptions emailOptions;
        public ApplicationDefaults _appDflts = new();
        public CommChannel(ApplicationDefaults applicationDefaults, EmailOptions _emailOptions)
        {
            _appDflts = applicationDefaults;
           
            emailOptions = _emailOptions;
        }

        /// <summary>
        /// GP - 10/6/2023 - Sends Alarm Report Email to enabled email addresses in alarm options 
        /// KRTK - 11/27/2023 - 1.1 - Made changes to deal with alarmreport content and split it into subject and body
        /// </summary>
        /// <param name="alarmreport"></param>
        /// <param name="alarmOption"></param>
        /// <returns>
        /// [Comretvalues] -  Gets successful when sent or Error message 
        /// </returns>
        public void SendMail(string alarmreport, AlarmOptions alarmOption)
        {
            MailMessage msg = new MailMessage();
            string[] alarmcontent = alarmreport.Split(helper_repository.Columnsep);
            Comretvalues cmrt = new();
            try
            {
                var email = new EmailAddressAttribute();
                if (email.IsValid(emailOptions.EmlOptn_Username))
                {
                    msg.From = new MailAddress(emailOptions.EmlOptn_Username);
                    foreach (String s in alarmOption.Alrm_EmlRcptnt.Split(";"))
                    {

                        if (email.IsValid(s))
                        {
                            msg.To.Add(s);
                        }
                    }

                    msg.IsBodyHtml = true;
                    msg.Subject = alarmcontent[0];
                    msg.Body = alarmcontent[1];

                    helper_repository.WriteToFile(DateTime.Now + $"\nMail to be sent \nSubject: {alarmcontent[0]}\nContent: {alarmcontent[1]}\nRecipients: {alarmOption.Alrm_EmlRcptnt}", _appDflts.EMAILLOGPATH, "100");

                    SmtpClient client = new SmtpClient();
                    //client.UseDefaultCredentials = true;
                    client.Host = emailOptions.EmlOptn_SmtpHost;
                    client.Port = emailOptions.EmlOptn_SmtpPort;
                    client.EnableSsl = true;
                    client.UseDefaultCredentials = false;

                    client.Credentials = new NetworkCredential()
                    {
                        UserName = emailOptions.EmlOptn_Username,
                        Password = emailOptions.EmlOptn_Password
                    };
                    client.DeliveryMethod = SmtpDeliveryMethod.Network;

                    // KRTK - 02/26/2024 - To be used in future if need to send email with high priority - working with Outlook
                    if (alarmOption.priority)
                        msg.Priority = MailPriority.High;

                    client.Send(msg);
                    cmrt.Comm_ErrorDesc = "0|Success";

                }
            }
            catch (Exception x)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new DataSet();
                dstDB = ErrorPublish.ErrorPublish(x, helper_repository.strinternalerror + "- SendMail", this.GetType().Name);
                helper_repository.WriteToFile(DateTime.Now + $"\nFailed to send mail \nSubject: {alarmcontent[0]}\nContent: {alarmcontent[1]}\nException: {x.Message}", _appDflts.EMAILLOGPATH, "100");
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- SendMail()" };
            }
            finally
            {
                msg.Dispose();
            }
        

            //return cmrt;

        }

        /// <summary>
        /// KRTK - 11/28/2023 - 1.1 - Moved date format to a string
        /// KRTK - 03/04/2024 - 1.2 - changed format for file name and changed subject
        /// </summary>
        public void SendMail_AutoReprt(Auto_Rprts auto_Rprts, string filename_pdf,string filename_excel)
        {
            MailMessage msg = new MailMessage();
            Comretvalues cmrt = new();
            string dtFrmtFileName = "_MM_dd_yyyy";
            try
            {
                helper_repository.WriteToFile(DateTime.Now + $"\nReceived automated report for {auto_Rprts.Rprts_Name}\nFile Type: {auto_Rprts.auto_File_Type}\nFile(s):\n{filename_pdf}\n{filename_excel}\nTo be sent to: {auto_Rprts.Recipient_Emails.Replace(';', ',')}", _appDflts.EMAILLOGPATH, "100");
                var email = new EmailAddressAttribute();
                if (email.IsValid(emailOptions.EmlOptn_Username))
                {

                    msg.From = new MailAddress(emailOptions.EmlOptn_Username);
                    foreach (String s in auto_Rprts.Recipient_Emails.Split(";"))
                    {
                        if (email.IsValid(s))
                        {
                            msg.To.Add(s);
                        }
                    }
                    msg.IsBodyHtml = true;
                    msg.Subject = "Automated Report " + DateTime.Now.ToString();
                    msg.Body = auto_Rprts.Rprts_Name;
                    if (auto_Rprts.auto_File_Type == File_Type.PDF)
                    {
                        System.Net.Mail.Attachment attach1 = new Attachment($"{_appDflts.AUTOREPORTPATH}{filename_pdf}");
                        attach1.Name = filename_pdf.Split("_")[0].Split("\\")[2] +"_" + Convert.ToDateTime(DateTime.Now).ToString(dtFrmtFileName) +".pdf";
                        msg.Attachments.Add(attach1);
                    }
                    else if (auto_Rprts.auto_File_Type == File_Type.EXCEL)
                    {
                        System.Net.Mail.Attachment attach2 = new Attachment($"{_appDflts.AUTOREPORTPATH}{filename_excel}");
                        attach2.Name = filename_excel.Split("_")[0].Split("\\")[2] + Convert.ToDateTime(DateTime.Now).ToString(dtFrmtFileName) +".xlsx" ;
                        msg.Attachments.Add(attach2);
                    }
                    else if (auto_Rprts.auto_File_Type == File_Type.PDFEXCEL)
                    {
                        System.Net.Mail.Attachment attach1 = new Attachment($"{_appDflts.AUTOREPORTPATH}{filename_pdf}");
                        System.Net.Mail.Attachment attach2 = new Attachment($"{_appDflts.AUTOREPORTPATH}{filename_excel}");
                        attach1.Name = filename_pdf.Split("_")[0].Split("\\")[2] + Convert.ToDateTime(DateTime.Now).ToString(dtFrmtFileName) + ".pdf";
                        attach2.Name = filename_excel.Split("_")[0].Split("\\")[2] + Convert.ToDateTime(DateTime.Now).ToString(dtFrmtFileName) + ".xlsx";
                        msg.Attachments.Add(attach1);
                        msg.Attachments.Add(attach2);
                    }

                    SmtpClient client = new SmtpClient();
                    client.Host = emailOptions.EmlOptn_SmtpHost;
                    client.Port = emailOptions.EmlOptn_SmtpPort;
                    client.EnableSsl = true;
                    client.UseDefaultCredentials = false;

                    client.Credentials = new NetworkCredential()
                    {
                        UserName = emailOptions.EmlOptn_Username,
                        Password = emailOptions.EmlOptn_Password
                    };
                    client.DeliveryMethod = SmtpDeliveryMethod.Network;

                    //using (msg)
                    //{
                    //    client.Send(msg);
                    //    //Task.Delay(5000).Wait();
                    //}
                    client.Send(msg);
                    cmrt.Comm_ErrorDesc = "0|Success";
                    helper_repository.WriteToFile(DateTime.Now + $"\nSuccessfully sent automated report for {auto_Rprts.Rprts_Name}", _appDflts.EMAILLOGPATH, "100");


                }
            }
            catch (Exception x)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new DataSet();
                dstDB = ErrorPublish.ErrorPublish(x, helper_repository.strinternalerror + "- SendMail_AutoReprt", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- SendMail_AutoReprt()" };
                helper_repository.WriteToFile(DateTime.Now + $"\nFailed to send received automated report for {auto_Rprts.Rprts_Name}\nException: {x.Message}", _appDflts.EMAILLOGPATH, "100");
            }
            finally
            {
                msg.Dispose();
            }

            //return cmrt;

        }

        /// <summary>
        /// ADH 05/06/2024 This Method is used to send user credientials for every user save 
        /// </summary>
        /// <param name="usr"></param>
        /// <returns>
        /// [Comretvalues] -  Gets successful when sent or Error message 
        /// </returns>
        public void SendMail_UserCredntals(Users usr,Addresses adr, int flag)
        {
            MailMessage msg = new MailMessage();
            Comretvalues cmrt = new();
            string hhuPasswordSection = string.Empty;
            string webPasswordSection = string.Empty;

            // Check if the password is neither null nor empty
            if (!string.IsNullOrEmpty(usr.User_HHUPswrd))
            {
                // Construct the HTML string only if the password is valid
                hhuPasswordSection = "<p><b>HHU Password:</b> " + usr.User_HHUPswrd + "</p>";
            }
            if(!string.IsNullOrEmpty(usr.User_WebPswrd))
            {
                webPasswordSection = "<p><b>Web Password:</b> " + usr.User_WebPswrd + "</p>";
            }
            try
            {
                var email = new EmailAddressAttribute();
                if (email.IsValid(usr.User_EmailID))
                {
                    msg.From = new MailAddress(emailOptions.EmlOptn_Username);
                    msg.To.Add(usr.User_EmailID);
                    msg.IsBodyHtml = true;
                    msg.Subject = flag == 1?"New User Registration":"Update Password";
                    msg.Body = "<html>" +
                    "<head>" +
                    "<style>" +
                    ".bold {" +
                    "    font-weight: bold !important;" + // Use !important to override default styling
                    "}" +
                    "</style>" +
                    "</head>" +
                    "<body>" +
                    "<p>Dear " + usr.User_FirstName + ",</p>" +
                    "<p>Here are your login details</p>" +
                    "<p><span class='bold'>LoginId:</span> " + usr.User_LoginId + "</p>" +
                     "<p><span class='bold'>Email Address:</span> " + usr.User_EmailID + "</p>" +
                    "<p><span class='bold'>Username:</span> " + usr.User_FirstName + "</p>" +
                     webPasswordSection +
                     hhuPasswordSection +
                     "<p>Regards,</p>" +
                    "<p>" + adr.ADR_HtlName + " MoS 10</p>" +
                     "</body>" +
                     "</html>";

                    // Add authentication headers
                    msg.Headers.Add("X-Mailer", "MoS 10");
                    msg.Headers.Add("X-MSMail-Priority", "High");

                    //helper_repository.WriteToFile(DateTime.Now + $"\nMail to be sent \nSubject: {msg.Subject}\nContent: {msg.Body}\nRecipients: {usr.User_EmailID}", _appDflts.EMAILLOGPATH, "100");

                    SmtpClient client = new SmtpClient();
                    //client.UseDefaultCredentials = true;
                    client.Host = emailOptions.EmlOptn_SmtpHost;
                    client.Port = emailOptions.EmlOptn_SmtpPort;
                    client.EnableSsl = true;
                    client.UseDefaultCredentials = false;

                    client.Credentials = new NetworkCredential()
                    {
                        UserName = emailOptions.EmlOptn_Username,
                        Password = emailOptions.EmlOptn_Password
                    };
                    client.DeliveryMethod = SmtpDeliveryMethod.Network;

                    client.Send(msg);
                    cmrt.Comm_ErrorDesc = "0|Success";

                }
            }
            catch (Exception x)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new DataSet();
                dstDB = ErrorPublish.ErrorPublish(x, helper_repository.strinternalerror + "- SendMail_UserCredntals", this.GetType().Name);
                //helper_repository.WriteToFile(DateTime.Now + $"\nFailed to send mail \nSubject: {msg.Subject}\nContent: {msg.Body}\nException: {x.Message}", _appDflts.EMAILLOGPATH, "100");
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + "- SendMail_UserCredntals()" };
            }
            finally
            {
                msg.Dispose();
            }


            //return cmrt;

        }




    }
}
