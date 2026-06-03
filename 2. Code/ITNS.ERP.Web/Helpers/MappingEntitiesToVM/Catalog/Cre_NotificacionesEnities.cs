using ITNS.ERP.Model;
using ITNS.ERP.Web.ViewModels.Catalog.Credit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Helpers.MappingEntitiesToVM.Catalog
{
    public static class Cre_NotificacionesEnities
    {
        public static void updateCre_Notificaciones(this Cre_Notificaciones cr, NotificationCreditVM vm, int UserId, int ComanyId, bool Create)
        {
            
            cr.DiasVencidos = vm.DiasVencidos;
            cr.Email = vm.Email;
            cr.Push = vm.Push;
            cr.SMS = vm.SMS;
            cr.WhatsApp = vm.WhatsApp;
            cr.TemplateEmail =  vm.TemplateEmail;
            cr.TemplatePush = vm.TemplatePush;
            cr.TemplateSMS =  vm.TemplateSMS;
            cr.TemplateWhatsApp = vm.TemplateWhatsApp;
            cr.Cat_CompanyId_FK = ComanyId;

            if (Create)
            {
               
                cr.Created_User = UserId;
                cr.Created_Date = DateTime.Now;
                cr.Active = true;


            }
            else
            {
                cr.Active = vm.Active;
                cr.Modified_User = UserId;
                cr.Modified_Date = DateTime.Now;
            }
        }
    }
}