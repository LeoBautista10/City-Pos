using ITNS.ERP.Localization;
using ITNS.ERP.Model.System.enums.Finance;
using ITNS.ERP.Web.Validations.Finance.PettyCash;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Finance.PettyCashRequests
{
    public class PettyCash_MgrExpenseReportVM: IValidatableObject
    {
        public int?  Id { get; set; }
        public int? Folio { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string UserCreated { get; set; }
        public int? PettyCashId { get; set; }
        public string PettyCash { get; set; }
        public bool ReplenishmentMoney { get; set; }
        public bool? ReplenishmentCompleted { get; set; }

        public decimal? Amount { get; set; }
        public string Comments { get; set; }
        public PettyCashRequestExpense_Status Status { get; set; }
        public string StatusText { get; set; }
        public bool SaveAndSend { get; set; } = false;

        public PettyCashRequestExpense_Status? Authorize { get; set; }
        public string CommentsAuthorization { get; set; }
        public DateTime? DateAuthorization { get; set; }
        public string UserAuthorizer { get; set; }
        public List<PettyCash_MgrExpenseReportItemVM> Items { get; set; }
        public string Folios { get; set; }
        public PettyCash_MgrExpenseReportVM(Model.PettyCash_MgrExpenseReport r) {
            this.Id = r.Id;
            this.Folio = r.Folio;
            this.PettyCashId = r.PettyCashId_FK;
            this.PettyCash = string.Format("{0}|{1}", r.Bank.Code, r.Bank.PettyCash.User.FullName);
            this.ReplenishmentMoney = r.ReplenishmentMoney;
            this.ReplenishmentCompleted = r.ReplenishmentCompleted;
            this.Amount = r.Amount;
            this.Comments = r.Comments;
            this.CreatedDate = r.Created_Date;
            this.Status = r.Status;

            switch (this.Status)
            {
                case PettyCashRequestExpense_Status.Created:
                    this.StatusText = Resource.Created;
                    break;
                case PettyCashRequestExpense_Status.Requested:
                    this.StatusText = Resource.Requested;
                    break;
                case PettyCashRequestExpense_Status.Rejected:
                    this.StatusText = Resource.Rejected;
                    break;
                case PettyCashRequestExpense_Status.Authorized:
                    this.StatusText = Resource.Authorized;
                    break;
                case PettyCashRequestExpense_Status.Cancelled:
                    this.StatusText = Resource.Cancelled;
                    break;

            }

            this.Items = new List<PettyCash_MgrExpenseReportItemVM>();

            r.PettyCashRequest_MgrExpenseReportItems.ToList()
                                                    .ForEach(item => this.Items.Add(new PettyCash_MgrExpenseReportItemVM(item)));

            this.UserCreated = r.UserCreate.FullName;
            this.UserAuthorizer = r.UserAuthorization?.FullName;
            this.DateAuthorization = r.DateAuthorization;
            this.CommentsAuthorization = r.CommentsAuthorization;

            var _Folios = this.Items.Select(a => a.RequestFolio);
            this.Folios = string.Join(",", _Folios);
        }

        public PettyCash_MgrExpenseReportVM() { }

        public IEnumerable<ValidationResult> Validate(ValidationContext validateContext)
        {
            var validator = new PettyCash_MgrExpenseReportVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }

 
}