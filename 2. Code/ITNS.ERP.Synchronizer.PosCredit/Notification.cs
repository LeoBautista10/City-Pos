
using ITNS.ERP.Data;
using ITNS.ERP.Model;
using ITNS.ERP.Services;
using ITNS.ERP.Synchronizer.Notification.Entities; 
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Web;

namespace ITNS.ERP.Synchronizer.PosCredit
{
    class Notification
    {
        #region Synchronizer

        public bool SendMailRePago(RePagoNotification Data, string Email)
        {
            try
            {
                NotificationTemplate NT = GetTemplate("Credit_RePago"); 
                List<string> to = new List<string>(); 
                string body = BindDataToNotification(Data, NT.Body);
                string subject = BindDataToNotification(Data, NT.Subject);
                to.Add(Email);
                SendEmailtoUsers(to, subject, body);
            }
            catch(Exception e) { return false; }

            return true;
        }

        public bool SendMailProcesoPago(ProcesoPagoNotificacion Data,string body,string subject, string Email)
        {
            try
            {
                List<string> to = new List<string>();
                string emailbody = BindDataToNotification(Data, body);
                to.Add(Email);
                SendEmailtoUsers(to, subject, emailbody);
            }
            catch (Exception e) { return false; }

            return true;
        }

        #endregion

        #region Private

        private string BindDataToNotification<T>(T input, string template)
        {
            var result = string.Empty;
            if (input == null || string.IsNullOrEmpty(template))
            {
                return "";
            }

            try
            {
                var members = input.GetType().GetProperties();
                result = template;

                foreach (var member in members)
                {
                    var attributes = member.GetCustomAttributes(true);
                    foreach (var attribute in attributes)
                    {
                        if (attribute is NotificationEmailFieldAttribute)
                        {
                            var value = member.GetValue(input).ToString();
                            var proprName = string.Format("[{0}]", ((NotificationEmailFieldAttribute)attribute).FieldName);

                            result = result.Replace(proprName, value);
                        }
                    }
                }
            }
            catch { return ""; }

            return result;
        }
        private NotificationTemplate GetTemplate(string TemplaName)
        {
            try
            {
                using (var _context = new ERPContext())
                {
                    return _context.NotificationTemplate.Single(a => a.TemplateName == TemplaName);
                }
            }
            catch { return null; }
        }
        private bool SendEmailtoUsers(List<string> to, string subject, string body)
        {
            try
            {
                using (var _context = new ERPContext())
                {
                    string Server = _context.Parameter.Where(a => a.Category == "Notification" && a.Name == "MailNotificationServer").FirstOrDefault().Value;
                    string Email = _context.Parameter.Where(a => a.Category == "Notification" && a.Name == "MailNotificationUser").FirstOrDefault().Value;


                    string AliasEmailSend = _context.Parameter.Where(a => a.Category == "Notification" && a.Name == "MailNotificationAlias").FirstOrDefault().Value;
                    string Pass = EncryptionService.Decrypt(_context.Parameter.Where(a => a.Category == "Notification" && a.Name == "MailNotificationPassword").FirstOrDefault().Value);
                    int Port = Convert.ToInt32(_context.Parameter.Where(a => a.Category == "Notification" && a.Name == "MailNotificationPort").FirstOrDefault().Value);
                    bool UseSSL = Convert.ToBoolean(_context.Parameter.Where(a => a.Category == "Notification" && a.Name == "MailNotificationSSL").FirstOrDefault().Value);
                    bool SMTPAuthorization = Convert.ToBoolean(_context.Parameter.Where(a => a.Category == "Notification" && a.Name == "MailNotificationExitSMTPAuthorization").FirstOrDefault().Value);

                    if (!SMTPAuthorization)
                    {
                        System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                    }

                    var SmptClient = new SmtpClient(Server, Port)
                    {
                        EnableSsl = UseSSL
                    };

                    if (SMTPAuthorization)
                    {
                        SmptClient.UseDefaultCredentials = false;
                        SmptClient.DeliveryMethod = SmtpDeliveryMethod.Network;
                    }
                    SmptClient.Credentials = new System.Net.NetworkCredential(Email, Pass);


                    MailMessage Message = new MailMessage()
                    {
                        Subject = subject,
                        Body = body,
                        IsBodyHtml = true
                    };

                    Message.From = new MailAddress(Email, AliasEmailSend);
                    
                    foreach (var item in to)
                        Message.To.Add(item);
                     
                    SmptClient.Send(Message);
                    Console.WriteLine("correo enviado");
                }
            }
            catch(Exception e)
            {
                Console.WriteLine(e.Message); 
                return false; 
            }

            return true;
        }


        public bool SendEmailtoUsersWithAttachment(List<string> to, string subject, string body, List<Attachment> attachments, List<string> CC)
        {
            try
            {
                using (var _context = new ERPContext())
                {
                    string PatternEmail = "^([0-9a-zA-Z]([-\\.\\w]*[0-9a-zA-Z])*@([0-9a-zA-Z][-\\w]*[0-9a-zA-Z]\\.)+[a-zA-Z]{2,9})$";
                    string Server = _context.Parameter.Where(a => a.Category == "Notification" && a.Name == "MailNotificationServer").FirstOrDefault().Value;
                    string Email = _context.Parameter.Where(a => a.Category == "Notification" && a.Name == "MailNotificationUser").FirstOrDefault().Value;  
                    string AliasEmailSend = _context.Parameter.Where(a => a.Category == "Notification" && a.Name == "MailNotificationAlias").FirstOrDefault().Value;
                    string Pass = EncryptionService.Decrypt(_context.Parameter.Where(a => a.Category == "Notification" && a.Name == "MailNotificationPassword").FirstOrDefault().Value);
                    int Port = Convert.ToInt32(_context.Parameter.Where(a => a.Category == "Notification" && a.Name == "MailNotificationPort").FirstOrDefault().Value);
                    bool UseSSL = Convert.ToBoolean(_context.Parameter.Where(a => a.Category == "Notification" && a.Name == "MailNotificationSSL").FirstOrDefault().Value);
                    bool SMTPAuthorization = Convert.ToBoolean(_context.Parameter.Where(a => a.Category == "Notification" && a.Name == "MailNotificationExitSMTPAuthorization").FirstOrDefault().Value);

                    if (!SMTPAuthorization)
                    {
                        System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                    }
                    var SmptClient = new SmtpClient(Server, Port)
                    {
                        EnableSsl = UseSSL
                    };

                    if (SMTPAuthorization)
                    {
                        SmptClient.UseDefaultCredentials = false;
                        SmptClient.DeliveryMethod = SmtpDeliveryMethod.Network;
                    }
                    SmptClient.Credentials = new System.Net.NetworkCredential(Email, Pass);

                    MailMessage Message = new MailMessage()
                    {
                        Subject = subject,
                        Body = body,
                        IsBodyHtml = true
                    };

                    Message.From = new MailAddress(Email, AliasEmailSend);

                    //enviar a
                    foreach (var item in to.Distinct().ToList())
                    {
                        if (!string.IsNullOrEmpty(item) && !string.IsNullOrWhiteSpace(item))
                        {
                            if (System.Text.RegularExpressions.Regex.IsMatch(item, PatternEmail))
                                Message.To.Add(item.Trim());
                        } 
                    }


                    //archivos adjuntos
                    if (attachments != null)
                    {
                        if (attachments.Count > 0)
                        {
                            foreach (var item in attachments)
                                Message.Attachments.Add(item);
                        }
                    }

                    //con copia a
                    if (CC != null)
                    {
                        if (CC.Count > 0)
                        {
                            foreach (var item in CC.Distinct().ToList())
                                if (!string.IsNullOrEmpty(item) && !string.IsNullOrWhiteSpace(item))
                                    Message.CC.Add(item.Trim());

                        }
                    }

                    SmptClient.Send(Message);
                }
            }
            catch (Exception E) { return false; }

            return true;
        }
        #endregion
    }
}
