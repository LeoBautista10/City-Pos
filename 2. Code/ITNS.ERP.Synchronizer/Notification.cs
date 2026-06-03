
using ITNS.ERP.Data;
using ITNS.ERP.Services;
using System;
using System.Linq;
using System.Net.Mail;

namespace ITNS.ERP.Synchronizer
{
    class Notification
    {
        #region Synchronizer

        public bool WarehouseHistorical(bool Result)
        {
            try
            {
                using (var _context = new ERPContext())
                {
                    foreach (var item in _context.User.Where(a => a.UserRole.Any(b => b.Admin_RoleId_FK == 1)))
                    {
                        string body = Result ? "<h5>Sincronización correcta</h5>" : "<h5>Ocurrió un error inesperado y no se sincronizo</h5>";
                        string Email = item.Email;
                        string subject = "Sincronización histórico almacén";
                        SendEmailtoUsers(Email, subject, body);
                    }
                }

                #region Fixed Extra

                string FixedBody = Result ? "<h5>Sincronización correcta</h5>" : "<h5>Ocurrió un error inesperado y no se sincronizo</h5>";
                string FixedBodyEmail = "rene.gomez@itns.com.mx";
                string Fixedsubject = "Sincronización histórico almacén";
                SendEmailtoUsers(FixedBodyEmail, Fixedsubject, FixedBody);

                #endregion
            }
            catch { return false; }

            return true;
        }

        public bool PoitemHistorical(bool Result)
        {
            try
            {
                using (var _context = new ERPContext())
                {
                    foreach (var item in _context.User.Where(a => a.UserRole.Any(b => b.Admin_RoleId_FK == 1)))
                    {
                        string body = Result ? "<h5>Sincronización correcta</h5>" : "<h5>Ocurrió un error inesperado y no se sincronizo</h5>";
                        string Email = item.Email;
                        string subject = "Sincronización inventario en transito";
                        SendEmailtoUsers(Email, subject, body);
                    }
                }

                #region Fixed Extra 
                string FixedBody = Result ? "<h5>Sincronización correcta</h5>" : "<h5>Ocurrió un error inesperado y no se sincronizo</h5>";
                string FixedBodyEmail = "rene.gomez@itns.com.mx";
                string Fixedsubject = "Sincronización inventario en transito";
                SendEmailtoUsers(FixedBodyEmail, Fixedsubject, FixedBody);

                #endregion
            }
            catch { return false; }

            return true;
        }

        public bool SyncPOLPrndyng(bool Result)
        {
            int pending = 0;
            try
            {
                using (var _context = new ERPContext())
                {
                    DateTime Date = DateTime.Now.AddMonths(-6);
                    pending = _context.SyncPOL.Where(a => a.Status == 100 && a.Record_Original_Date>= Date ).Count();
                    foreach (var item in _context.User.Where(a => a.UserRole.Any(b => b.Admin_RoleId_FK == 1)))
                    {
                        string body = "<h5>Se tienen " + pending + " pendientes por sincronizar</h5>";
                        string Email = item.Email;
                        string subject = "Polizas pendientes.";
                        SendEmailtoUsers(Email, subject, body);
                    }
                }

                #region Fixed Extra

                string FixedBody =  "<h5>Se tienen "+pending+" pendientes por sincronizar</h5>"  ;
                string FixedBodyEmail = "tania.alvarez@itns.com.mx";
                string Fixedsubject = "Polizas pendientes.";
                 SendEmailtoUsers(FixedBodyEmail, Fixedsubject, FixedBody); 

                #endregion
            }
            catch { return false; }

            return true;
        }

        #endregion

        #region Private

        private bool SendEmailtoUsers(string to, string subject, string body)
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

                    MailAddress From = new MailAddress(Email, AliasEmailSend);
                    MailAddress TO = new MailAddress(to);
                    MailMessage Message = new MailMessage(From, TO)
                    {
                        Subject = subject,
                        Body = body,
                        IsBodyHtml = true
                    };


                    SmptClient.Send(Message);
                }
            }
            catch { return false; }

            return true;
        }

        #endregion
    }
}
