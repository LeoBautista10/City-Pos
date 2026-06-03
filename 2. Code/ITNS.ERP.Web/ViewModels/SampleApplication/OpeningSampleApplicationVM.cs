using ITNS.ERP.Web.Validations.SampleApplication;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace ITNS.ERP.Web.ViewModels.SampleApplication
{
    public class OpeningSampleApplicationVM : IValidatableObject
    {
        public int Id { get; set; }
        public int Folio { get; set; }
        public string FolioRelease { get; set; }
        public int? RequestQuotationId { get; set; }
        public string RequestQuotation { get; set; }
        public DateTime DateApplication { get; set; }
        public DateTime? DateRequired { get; set; }
        public int StatusId { get; set; }
        public string Status { get; set; }
        public int TypeRequestId { get; set; }
        public string TypeRequest { get; set; }
        public bool? Tooling { get; set; }
        public string Vouchers { get; set; }

        public OpeningSampleApplicationVM(Model.SampleApplication sa)
        {
            this.Id = sa.Id;
            this.Folio = sa.Folio;
            this.FolioRelease = sa.FolioRelease;
            this.RequestQuotationId = sa.RequestQuotationId_FK;
            if (sa.RequestQuotationId_FK != null)
                this.RequestQuotation = string.Format("{0} | {1}", sa.RequestQuotation.Folio, sa.RequestQuotation.ProyectName);
            else
                this.RequestQuotation = "N/A";
            this.DateApplication = sa.DateApplication;
            this.DateRequired = sa.DateRequired;
            this.StatusId = sa.StatusId_FK;
            this.Status = sa.Status.Status;
            this.TypeRequestId = sa.TypeRequestId_FK;
            this.TypeRequest = sa.TypeRequest.Name;
            this.Tooling = sa.Tooling;
            //this.Vouchers = sa.DocumentWarehouse.Select(x => x.Folio);


            var vouchersList = sa.DocumentWarehouse?
                .Select(x => $"{sa.Company.CompanyStartFolio.PrefixDocumentWarehouse}{x.Folio}")
                .ToList();

            // Convertir la lista a una cadena separada por comas
            this.Vouchers = string.Join(", ", vouchersList);

        }

        public OpeningSampleApplicationVM() { }

   

        public IEnumerable<ValidationResult> Validate(ValidationContext validateContext)
        {
            var validator = new OpeningSampleApplicationVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }
}