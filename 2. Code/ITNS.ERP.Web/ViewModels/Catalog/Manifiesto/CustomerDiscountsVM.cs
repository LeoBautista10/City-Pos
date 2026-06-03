using ITNS.ERP.Model.System.enums.Catalogs;
using ITNS.ERP.Web.Validations.Catalog.Manifiesto;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Catalog.Manifiesto
{
    public class CustomerDiscountsVM: IValidatableObject
    {
        public int? Id { get; set; }
        public string Name { get; set; }
        public int? Cat_CustomerId { get; set; }
        public string Customer { get; set; }
        public bool Active { get; set; } = false;
        public PlaceShipto? ApplyTo { get; set; }
        public List<CustomerDiscountItemsVM> ItemsDiscount { get; set; } = new List<CustomerDiscountItemsVM>();

        public CustomerDiscountsVM(Model.CustomerDiscount d)
        {
            this.Id = d.Id;
            this.Name = d.Name;
            this.Cat_CustomerId = d.Cat_CustomerId_FK;
            this.Customer = string.Format("{0}|{1}", d.Customer.Code, d.Customer.Name);
            this.Active = d.Active;
            this.ApplyTo = d.ApplyTo;

        }

        public CustomerDiscountsVM() { }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new CustomerDiscountsVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }

    public class CustomerDiscountsBuilder
    {
        private CustomerDiscountsVM _CustomerDiscounts;


        public CustomerDiscountsBuilder DataGral(Model.CustomerDiscount d)
        {
            _CustomerDiscounts = new CustomerDiscountsVM(d);
            return this;
        }
        public CustomerDiscountsBuilder WithItems(List< Model.CustomerDiscountItems> i)
        {
            i.ForEach(item => _CustomerDiscounts.ItemsDiscount.Add(new CustomerDiscountItemsVM(item)));
            return this;
        }
        public CustomerDiscountsVM Build()
        {
            return _CustomerDiscounts;
        }

    }
}