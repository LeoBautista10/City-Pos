using ITNS.ERP.Web.Api.Validations.Sale;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Api.ViewModels.Sale
{
    public class SaleVM : IValidatableObject
    {
        public string CompanyRFC { get; set; }
        public string CustomerRFC { get; set; }
        
        
        public string CustumerName { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string CreatedUserName { get; set; }
        public DateTime? RequiredDate { get; set; }
        public List<SaleItemVM> Items { get; set; }
        


        public SaleVM(Model.Sale sale) 
        {
            this.CustomerRFC = sale.Customer.RFC;
            this.CreatedDate = sale.Created_Date;
            
            //this.CompanyId = sale.Cat_CompanyId_FK;
            //this.Company = sale.Company?.Name;
            //this.Id = sale.Id;
            //this.CustomerId = sale.Cat_CustomerId_FK;
            
        
        }

        public SaleVM() {

            this.Items = new List<SaleItemVM>();
        }
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new SaleVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new List<string> { item.PropertyName }));
        }



    }
}