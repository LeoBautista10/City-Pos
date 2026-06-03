using ITNS.ERP.Model.System.enums.Retail;
using ITNS.ERP.Web.Validations.Catalog.Retail;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Sales.Coupons
{
    public class CouponVM: IValidatableObject
    {
        public int? Id { get; set; }
        public int Code { get; set; }
        public string CodeEncode { get; set; }
        public decimal? Amount { get; set; }
        public bool Percentage { get; set; }
        public DateTime DateStart { get; set; }
        public DateTime DateEnd { get; set; }
        public bool Used { get; set; }
        public int? SA_POS_OririginId { get; set; }
        public string SA_POS_Origin { get; set; }
        public DateTime CreateDate { get; set; }
        public bool Discount { get; set; }//se usa para los descuentos directos de Payjoy
        public int? SA_POS_UsedInId { get; set; }
        public string SA_POS_UsedIn { get; set; }
        public int? BranchOfficeId { get; set; }
        public string BranchOffice { get; set; }

        public string CreatedBy { get; set; }
        public decimal? AmountPercentage { get; set; }

        public FinancialCompanies? OnlyValidForSaleWithFinancial { get; set; }
        public string OnlyValidForSaleWithFinancial_TXT { get; set; }
        public string CustomerPhoneNumber { get; set; }
        public CouponVM(Model.Coupons c)
        {
            this.Id = c.Id;
            this.BranchOfficeId = c.WHS_WarehouseId_FK;
            this.BranchOffice = string.Format("{0} {1}", c.Warehouse?.Code, c.Warehouse?.Name);
            this.Code = c.Code;
            this.Amount = c.Amount;
            this.DateStart = c.DateStart;
            this.DateEnd = c.DateEnd;
            this.Used = c.Used;
            this.SA_POS_OririginId = c.SA_POS_OririginId_FK;
            this.SA_POS_Origin = c.SA_POS?.Folio;
            this.CreateDate = c.Created_Date;
            this.Discount = c.Discount;
            this.AmountPercentage = c.AmountPercentage;
            this.CreatedBy = c.User.FullName;
            if(c.Used && c.SA_POSPaymentsMethod.Any())
            {
                var POSUsed = c.SA_POSPaymentsMethod?.FirstOrDefault()?.SA_POS;
                this.SA_POS_UsedInId = POSUsed.Id;
                this.SA_POS_UsedIn = POSUsed.Folio;

            }

            this.Percentage = c.Percentage;
            this.OnlyValidForSaleWithFinancial = c.OnlyValidForSaleWithFinancial;
            this.CustomerPhoneNumber = c.CustomerPhoneNumber;

            if (c.OnlyValidForSaleWithFinancial != null)
            {
                this.OnlyValidForSaleWithFinancial_TXT = Helpers.Utilities.GetDisplayName(c.OnlyValidForSaleWithFinancial.Value);
            }
            
        }
        public CouponVM()
        {
            
        }
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {

            return new RetailCouponVMValidator().Validate(this)
                                                 .Errors
                                                 .Select(item =>
                                                                new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));

        }
    }
}