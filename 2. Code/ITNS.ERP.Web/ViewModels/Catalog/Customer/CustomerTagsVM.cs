using ITNS.ERP.Web.Validations.Catalog;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Catalog
{
    public class CustomerTagsVM: IValidatableObject
    {
        public int? Id { get; set; }
        public int? CustomerId { get; set; }
        public string Customer_Code { get; set; }
        public string Customer_RFC { get; set; }
        public string Customer_Email { get; set; }
        public string Customer_Phone { get; set; }
        public string Customer { get; set; }
        public string Tag { get; set; }
        public bool IsTelcel { get; set; }
        public DateTime? CreateDate { get; set; }
        public bool? CanThisBeDeleted { get; set; }

        public CustomerTagsVM(Model.Customer customer) {
            
            this.CustomerId = customer.Id;
            this.Customer_Code = customer.Code;
            this.Customer = customer.Name;
        }
        public CustomerTagsVM(Model.RetailCustomerTags tag)
        {
            Id = tag.Id;
            Customer = tag.Customer.Name;
            CustomerId = tag.Cat_CustomerId_FK;
            Customer_Code = tag.Customer.Code;
            Customer_Phone = tag.Customer.PhoneNumber;
            Customer_RFC = tag.Customer.RFC;
            Customer_Email = tag.Customer.Email;
            Tag = tag.Tag;
            IsTelcel = tag.IsTelcel;
            CreateDate = tag.Created_Date;
            CanThisBeDeleted = true;// (tag.RetailCustomerTag_PaymentRenference == null || tag.RetailCustomerTag_PaymentRenference.Count == 0);
        }

        public CustomerTagsVM() { }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new CustomerTagsVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }

    }
}
//