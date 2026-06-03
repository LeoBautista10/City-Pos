using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.RequestQuotations;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace ITNS.ERP.Web.ViewModels.RequestQuotations
{
    public class OpeningQuoteRequestVM : IValidatableObject
    {
        public int? Folio { get; set; }
        public int? Id { get; set; }
        public string ProductName { get; set; }
        public string ProyectName { get; set; }
        public int? CustumerId { get; set; }
        public string Customer { get; set; }
        public string PartCustomer { get; set; }
        public string Contact { get; set; }
        public string Seller { get; set; }
        public DateTime DateApplication { get; set; }
        public int StatusId { get; set; }
        public int StatusIdLog { get; set; }
        public string Status { get; set; }
        public bool Old { get; set; }
        public bool TrafficLight { get; set; }
        public string DateApplicationST { get; set; }
        public int QtyTotal { get; set; }
        public int QtyPlaning { get; set; }
        public int QtyPending { get; set; }
        public string Product { get; set; }

        public bool? ProccesType { get; set; }
        public int? ParentId_Fk { get; set; }
        public bool? Clone { get; set; }
        public int? Version { get; set; }
        public int VersionCount { get; set; }
        public bool IsGeneric { get; set; }

        public OpeningQuoteRequestVM(RequestQuotation rq)
        {
            this.CustumerId = rq.Cat_CustumerId_FK;
            this.Customer = rq.Customer.Name;
            this.Contact = rq.Contact;
            this.DateApplication = rq.DateApplication;
            this.Seller = rq.User.FullName;
            this.ProyectName = rq.ProyectName;
            this.Folio = rq.ParentId_Fk==null? rq.Folio:rq.RequestQuotation_Parent?.Folio;
            this.ProductName = rq.ProductName;
            this.PartCustomer = rq.PartCustomer;
            this.StatusId = rq.Sys_RequestQuotationStatusId_FK;
            this.Status = rq.RequestQuotationStatus.Name;
            this.Old = rq.Old;
            this.Product = rq.Product;
            this.Id = rq.Id;
            if (rq.DateApplication != null)
                this.DateApplicationST = rq.DateApplication.ToShortDateString();

            var Idlog = rq.RequestQuotationLog.OrderByDescending(a => a.Created_Date).FirstOrDefault(a => a.Sys_RequestQuotationStatusId_FK != 15);
            if (Idlog != null)
                this.StatusIdLog = Idlog.Sys_RequestQuotationStatusId_FK;
            else
                this.StatusIdLog = 1;


            this.ProccesType = rq.RequestQuotationProcess?.ProcessType;
            this.Version = rq.Version;
            this.ParentId_Fk = rq.ParentId_Fk;
            var versionCount = rq.ParentId_Fk == null
                ? rq.RequestQuotation_Children.Count() 
                : rq.RequestQuotation_Parent?.RequestQuotation_Children.Count(); 

            // Si no es null, asignar el conteo, de lo contrario, asignar 1 (solo una versión)
            this.VersionCount = versionCount ?? 1;
            this.IsGeneric = rq.Customer.IsGeneric;
        }

        public OpeningQuoteRequestVM() { }


        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new OpeningQuoteRequestVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }
}