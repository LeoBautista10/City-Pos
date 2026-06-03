using ITNS.ERP.Localization;
using ITNS.ERP.Web.Validations.Admin.CI;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using static ITNS.ERP.Web.Helpers.Utilities;

namespace ITNS.ERP.Web.ViewModels.Admin.CI
{
    public class ItemSellerCenterVM
    {
        public int Index { get; set; }
        public string SellerCenterName { get; set; }
        public int SellerCenterId { get; set; }
        public string ItemCode { get; set; }
        public int ItemId { get; set; }
        public string SKU { get; set; }
        public decimal? Price { get; set; }
        public string GiftCode { get; set; }
        public int? GiftId { get; set; }
        public string Description { get; set; }
        public ItemSellerCenterVM() { }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new ItemSellerCenterVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }

        public IDictionary<string, string> GetValueName()
        {
            IDictionary<string, string> Dic = new Dictionary<string, string>()
            {
                [MemberInfoGetting.GetMemberName(() => this.SellerCenterId)] = Resource.SellerCenter,
                [MemberInfoGetting.GetMemberName(() => this.ItemId)] = Resource.Article,
                [MemberInfoGetting.GetMemberName(() => this.SKU)] = Resource.SKU,
                [MemberInfoGetting.GetMemberName(() => this.Price)] = Resource.Price,
                [MemberInfoGetting.GetMemberName(() => this.GiftId)] = Resource.Gift,
                [MemberInfoGetting.GetMemberName(() => this.Description)] = Resource.Description
            };

            return Dic;
        }
    }
}