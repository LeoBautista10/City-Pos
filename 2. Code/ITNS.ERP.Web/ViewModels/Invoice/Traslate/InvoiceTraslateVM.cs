using ITNS.ERP.Web.Validations.Sales;
using ITNS.ERP.Web.ViewModels.Catalog;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Invoice.Traslate
{
    public class InvoiceTraslateVM: IValidatableObject
    {
        
        public int? CustomerId { get; set; }
        public int? InvoiceId { get; set; }
        public bool? WithCartaPorte { get; set; }
        public InvoiceTransferInformationVM InvoiceTransferInformationVM { get; set; }
        public bool? FromInvoice { get; set; }
        public CustomerVM CustomerVM { get; set; }//se usa solo en facturas de traslado entre almacenes 
        public string UUID { get; set; }
        public int FolioInvoice { get; set; }
        public string FolioNomenclature { get; set; }
        public string UserCreated { get; set; }
        public DateTime? CreatedDate { get; set; }
        public int? TransferId { get; set; }
        public bool? FromTransfer { get; set; }


        public InvoiceTraslateVM(Model.CFDI_Invoice i)
        {
            this.CustomerId = i.Cat_CustomerId_FK;
            this.WithCartaPorte = i.CFDI_InvoiceTransferInformation?.CFDI_InvoiceTransferInformation_Goods.Any();
            if(i.CFDI_InvoiceTransferInformation!=null)
                this.InvoiceTransferInformationVM=new InvoiceTransferInformationVM(i.CFDI_InvoiceTransferInformation);
            this.UUID = i.UUID;
            this.FolioNomenclature = string.Format("{0}{1}", i.Company.CompanyStartFolio.PrefixInvoiceTraslate, i.Folio);
            this.FolioInvoice = i.Folio;
            this.CreatedDate = i.Created_Date;
            this.UserCreated = i.User.FullName;

            this.FromInvoice = i.ParentCFDI_Invoice != null;
        }
        public InvoiceTraslateVM()
        {

        }
        public IEnumerable<ValidationResult> Validate(ValidationContext validateContext)
        {
            var validator = new InvoiceTraslateVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }
}