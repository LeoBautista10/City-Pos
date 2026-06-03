using ITNS.ERP.Services;
using ITNS.ERP.Web.Validations.Catalog;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Catalog
{
    public class SellerCenterVM:GenericCatalogVM, IValidatableObject
    {
        public string Url { get; set; }
        public string PublicKey { get; set; } //Client ID || User ID || Public Key
        public string PrivateKey { get; set; }//Secret Id || Api key || Private Key
        public int? CustomerId { get; set; }
        public string ApiCode { get; set; }
        public string Operator { get; set; }
        

        public SellerCenterVM(Model.ExternalConnection c)
        {
            this.Id = c.Id;
            this.Url = c.Url;
            this.PublicKey = c.PublicKey;
            this.PrivateKey = EncryptionService.Decrypt(c.PrivateKey); //"";//esta cifrada
            this.Name=c.Name;
            this.Description=c.Description; 
            this.Active = c.Active;
            this.Code = c.Code;
            this.CustomerId = c.CustomerId_FK;
            this.ApiCode = c.ApiCode;
            this.Operator = c.Operator;

        }

        public SellerCenterVM() { }

        public new IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new SellerCenterVMValidations();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }
}