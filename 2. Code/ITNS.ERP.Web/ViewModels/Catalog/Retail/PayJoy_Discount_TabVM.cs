using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Catalog.POS;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Catalog.POS
{
    public class PayJoy_Discount_TabVM : IValidatableObject
    {
        public int? Id { get; set; }
        public decimal Min { get; set; }
        public decimal Max { get; set; }
        public bool DiscountPercentage_Amount { get; set; } = true;//True=percentage, False=Amount
        public decimal PercentageDiscount { get; set; }
        public decimal Coupon { get; set; }
        public bool Active { get; set; }
        public bool AnyOfferActive { get; set; } = false;
        public int? DiscountId { get; set; } 
        

        public PayJoy_Discount_TabVM(PayJoy_Discount_Tab  h)
        {
            this.Id = h.Id;
            this.Min = h.Min;
            this.Max = h.Max;
            
            this.PercentageDiscount = h.PercentageDiscount;
            this.Coupon = h.Coupon;
            this.Active = h.Active;
        }

        public PayJoy_Discount_TabVM(Retail_DownPRangeFinancial DownPaymentR)
        {
            
            this.PercentageDiscount = DownPaymentR.PercentageDiscount??0;
            this.Coupon = DownPaymentR.Coupon??0;
        
        }
        public PayJoy_Discount_TabVM()
        {

            this.PercentageDiscount = 0;
            this.Coupon =  0;

        }
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            return new HitchVMValidator()
                                                 .Validate(this)
                                                 .Errors
                                                 .Select(item =>
                                                                new ValidationResult(item.ErrorMessage, new[] { item.PropertyName })
                                                          );
        }
    }
}