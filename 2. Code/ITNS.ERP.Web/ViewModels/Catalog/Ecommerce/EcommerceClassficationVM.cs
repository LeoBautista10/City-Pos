using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Catalog.Ecommerce;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Catalog
{
    public class EcommerceClassficationVM : GenericCatalogVM, IValidatableObject
    {
        public EcommerceClassficationVM(Ecommerce_Classification_1 c)
        {
            this.Id = c.Id;
            this.Code = c.Code;
            this.Name = c.Name;
            this.Active = c.Active;
            this.Description = c.Description;
        }
        public EcommerceClassficationVM(Ecommerce_Classification_2 c)
        {
            this.Id = c.Id;
            this.Code = c.Code;
            this.Name = c.Name;
            this.Active = c.Active;
            this.Description = c.Description;
        }
        public EcommerceClassficationVM(Ecommerce_Classification_3 c)
        {
            this.Id = c.Id;
            this.Code = c.Code;
            this.Name = c.Name;
            this.Active = c.Active;
            this.Description = c.Description;
        }
        public EcommerceClassficationVM(Ecommerce_Classification_4 c)
        {
            this.Id = c.Id;
            this.Code = c.Code;
            this.Name = c.Name;
            this.Active = c.Active;
            this.Description = c.Description;
        }
        public EcommerceClassficationVM(Ecommerce_Classification_5 c)
        {
            this.Id = c.Id;
            this.Code = c.Code;
            this.Name = c.Name;
            this.Active = c.Active;
            this.Description = c.Description;
        }
        public EcommerceClassficationVM(Ecommerce_Classification_6 c)
        {
            this.Id = c.Id;
            this.Code = c.Code;
            this.Name = c.Name;
            this.Active = c.Active;
            this.Description = c.Description;
        }
        public EcommerceClassficationVM(Ecommerce_Classification_7 c)
        {
            this.Id = c.Id;
            this.Code = c.Code;
            this.Name = c.Name;
            this.Active = c.Active;
            this.Description = c.Description;
        }
        public EcommerceClassficationVM(Ecommerce_Classification_8 c)
        {
            this.Id = c.Id;
            this.Code = c.Code;
            this.Name = c.Name;
            this.Active = c.Active;
            this.Description = c.Description;
        }
        public EcommerceClassficationVM(Ecommerce_Classification_9 c)
        {
            this.Id = c.Id;
            this.Code = c.Code;
            this.Name = c.Name;
            this.Active = c.Active;
            this.Description = c.Description;
        }
        public EcommerceClassficationVM(Ecommerce_Classification_10 c)
        {
            this.Id = c.Id;
            this.Code = c.Code;
            this.Name = c.Name;
            this.Active = c.Active;
            this.Description = c.Description;
        }
        public EcommerceClassficationVM(Ecommerce_Classification_11 c)
        {
            this.Id = c.Id;
            this.Code = c.Code;
            this.Name = c.Name;
            this.Active = c.Active;
            this.Description = c.Description;
        }
        public EcommerceClassficationVM(Ecommerce_Classification_12 c)
        {
            this.Id = c.Id;
            this.Code = c.Code;
            this.Name = c.Name;
            this.Active = c.Active;
            this.Description = c.Description;
        }
        public EcommerceClassficationVM(Ecommerce_Classification_13 c)
        {
            this.Id = c.Id;
            this.Code = c.Code;
            this.Name = c.Name;
            this.Active = c.Active;
            this.Description = c.Description;
        }
        public EcommerceClassficationVM(Ecommerce_Classification_14 c)
        {
            this.Id = c.Id;
            this.Code = c.Code;
            this.Name = c.Name;
            this.Active = c.Active;
            this.Description = c.Description;
        }
        public EcommerceClassficationVM(Ecommerce_Classification_15 c)
        {
            this.Id = c.Id;
            this.Code = c.Code;
            this.Name = c.Name;
            this.Active = c.Active;
            this.Description = c.Description;
        }
        public EcommerceClassficationVM() { }
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new EcommerceClassficationVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }
}