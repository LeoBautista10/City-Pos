using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Catalog.Credit;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.ViewModels.Catalog.Credit
{
    public class NotificationCreditVM : IValidatableObject
    {
        public int? Id { get; set; }
        public bool Active { get; set; }
        public decimal DiasVencidos { get; set; }
        public bool Email { get; set; }
        public bool Push { get; set; }
        public bool SMS { get; set; }
        public bool WhatsApp { get; set; }
       
        public string TemplatePush { get; set; }
        public string TemplateSMS { get; set; }
        public string TemplateWhatsApp { get; set; }
        [AllowHtml]
        public string TemplateEmail { get; set; }
        public NotificationCreditVM() { }
        public NotificationCreditVM(Cre_Notificaciones nr)
        {
            this.Id = nr.Id;
            this.Active = nr.Active;
            this.DiasVencidos = nr.DiasVencidos;
            this.Email = nr.Email;
            this.Push = nr.Push;
            this.SMS = nr.SMS;
            this.WhatsApp = nr.WhatsApp;
            this.TemplateEmail = nr.TemplateEmail;
            this.TemplatePush = nr.TemplatePush;
            this.TemplateSMS = nr.TemplateSMS;
            this.TemplateWhatsApp = nr.TemplateWhatsApp;
        }


        public IEnumerable<ValidationResult> Validate(ValidationContext validateContext)
        {
            return new NotificationCreditVMValidator()
                                        .Validate(this)?
                                        .Errors
                                        .Select(error => new ValidationResult(error.ErrorMessage, new[] { error.PropertyName }));

        }


    }
}