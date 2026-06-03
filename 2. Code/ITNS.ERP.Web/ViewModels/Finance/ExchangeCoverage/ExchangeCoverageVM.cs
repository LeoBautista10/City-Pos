using ITNS.ERP.Web.Validations.Finance;
using ITNS.ERP.Web.ViewModels.Purchases.PurchaseOrders;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Finance.ExchangeCoverage
{
    public class ExchangeCoverageVM: IValidatableObject
    {
        public int? Id { get; set; }
        public int? Folio { get; set; }
        public int? CompanyId { get; set; }
        public string Currency { get; set; }
        public int? CurrencyId { get; set; }
        public decimal? ExchangeRate { get; set; }
        public string Contract { get; set; }
        public DateTime? DateContract { get; set; }
        public DateTime? DueDate { get; set; }
        public string Observation { get; set; }
        public bool Active { get; set; }
        public List<PurchaseOrderExternalVM> POs { get; set; }


        public ExchangeCoverageVM(Model.ExchangeCoverage ec)
        {
            this.Id = ec.Id;
            this.Folio = ec.Folio;
            this.CompanyId = ec.CompanyId_FK;
            this.Currency = ec.Currency.Code;
            this.CurrencyId = ec.CurrencyId_FK;
            this.ExchangeRate = ec.ExchangeRate;
            this.Contract = ec.Contract;
            this.DateContract = ec.DateContract;
            this.DueDate = ec.DueDate;
            this.Observation = ec.Observation;
            this.Active = ec.Active;

            if (ec.PurchaseOrderExternal != null)
            {
                List<PurchaseOrderExternalVM> _po = new List<PurchaseOrderExternalVM>();
                foreach (var PO in ec.PurchaseOrderExternal)
                    _po.Add(new PurchaseOrderExternalVM( PO));
                this.POs = _po;           
            }
        }


        public ExchangeCoverageVM()
        {

        }

        public IEnumerable<ValidationResult> Validate(ValidationContext validateContext)
        {
            var validator = new ExchangeCoverageVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }

    }
}