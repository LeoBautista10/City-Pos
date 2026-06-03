using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Model.System.enums.Sales.POS;
using ITNS.ERP.Web.Validations.Sales.POS;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Sales.POS.HitBalance
{
    public class HitBalanceVM
    {
        public int? Id { get; set; }
        public int? Folio { get; set; }
        public DateTime? TrasanccionDate { get; set; }
        public BalanceStatus? Status { get; set; }
        public string StatusName { get; set; }
        public int? QuantityItems { get; set; }
        public decimal? PurchaseAmount { get; set; }
        public DateTime? Created_Date { get; set; }
        public string Action { get; set; }
        public string FileUploadName { get; set; }
        public HttpPostedFileBase FileUpload { get; set; }
        public List<HitBalanceItemsVM> Items { get; set; } = new List<HitBalanceItemsVM>();
        public HitBalanceVM() { }
        public HitBalanceVM(SA_POSHitBalance ph)
        {
            this.Id = ph.Id;
            this.Folio = ph.Folio;
            this.TrasanccionDate = ph.TrasanccionDate;
            this.Status = ph.Status;
            this.StatusName = GetStatusName(ph.Status);
            this.QuantityItems = ph.QuantityItems;
            this.PurchaseAmount = ph.PurchaseAmount;
            this.Created_Date = ph.Created_Date;
        }

        public string GetStatusName(BalanceStatus Status)
        {
            switch (Status)
            {
                case BalanceStatus.Creado:
                    return Resource.Created;
                case BalanceStatus.Conciliando:
                    return Resource.Reconciling;
                case BalanceStatus.Conciliado:
                    return Resource.Reconciled;
                default: return "N/A";
            }
        }

        public IEnumerable<ValidationResult> Validate(ValidationContext validateContext)
        {
            return new HitBalanceVMValidator()
                                        .Validate(this)?
                                        .Errors
                                        .Select(error => new ValidationResult(error.ErrorMessage, new[] { error.PropertyName }));

        }
    }

    public class HitBalanceBuilder
    {
        private readonly HitBalanceVM _balance;
        public HitBalanceBuilder(Model.SA_POSHitBalance balance)
        {
            _balance = new HitBalanceVM(balance);
        }
        public HitBalanceVM Build()
        {
            return _balance;
        }
    }
}