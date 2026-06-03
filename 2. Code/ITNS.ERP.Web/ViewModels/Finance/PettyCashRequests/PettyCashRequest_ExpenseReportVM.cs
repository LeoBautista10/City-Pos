using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Model.System.enums.Finance;
using ITNS.ERP.Web.Validations.Finance.PettyCash;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Finance
{
    public class PettyCashRequest_ExpenseReportVM: IValidatableObject
    {
        public int? Id { get; set; }
        public int? PettyCashId { get; set; }
        public int? PettyCashRequestId { get; set; }
        public string PettyCashRequest { get; set; }
        public string PettyCash { get; set; }
        public PettyCashRequestExpense_Status? Status { get; set; }
        
        public string StatusText { get; set; }
        public int? Folio { get; set; }
        public string Description { get; set; }
        public decimal? TotalRequest { get; set; }
        public decimal? VerifiedAmount { get; set; }
        public decimal? AmountToVerify { get; set; }
        public decimal? TotalExpenseReport { get; set; }
        public List<PettyCashRequest_ExpenseReportItemsVM> Lst_ExpenseReportItems { get; set; }
        public string UserCreated { get; set; }
        public DateTime? CreatedDate { get; set; }
        public bool SendExpense { get; set; } = false;

        public PettyCashRequestExpense_Status? Authorize { get; set; }
        public string CommentsAuthorization { get; set; }
        public DateTime? DateAuthorization { get; set; }
        public string UserAuthorizer { get; set; }
        public List<PettyCashRequest_ExpenseReportFoliosVM> Lst_ExpenseReportFolios { get; set; }
        public bool? ReturnCash { get; set; }
        public decimal? AmountToBeReturned { get; set; }
        public bool FoliosRequired { get; set; } = true;

        public PettyCashRequest_ExpenseReportVM(PettyCashRequest_ExpenseReport PCR_ER)
        {
            this.Id = PCR_ER.Id;
            this.Folio = PCR_ER.Folio;
            this.PettyCashId = PCR_ER.PettyCashRequests.PettyCashId_FK;
            this.PettyCashRequestId = PCR_ER.PettyCashRequestId_FK;
            this.PettyCashRequest = string.Format("{0}{1}-{2}", PCR_ER.PettyCashRequests.Company.CompanyStartFolio.PrefixPettyCashRequests, PCR_ER.PettyCashRequests.Folio, PCR_ER.PettyCashRequests.RequestDescription);
            this.TotalRequest = PCR_ER.PettyCashRequests.AmountRequest;
            this.Status = PCR_ER.Status;
            this.Authorize = PettyCashRequestExpense_Status.Rejected;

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
                    this.Authorize = PettyCashRequestExpense_Status.Authorized;
                    break;
                case PettyCashRequestExpense_Status.Cancelled:
                    this.StatusText = Resource.Cancelled;
                    break;
            }

            this.PettyCash = string.Format("{0} | {1}", PCR_ER.PettyCashRequests.PettyCash.Code, PCR_ER.PettyCashRequests.PettyCash.PettyCash.User.FullName);
            this.Description = PCR_ER.Description;

            this.TotalExpenseReport = PCR_ER.TotalExpenseReport;
            this.CreatedDate = PCR_ER.Created_Date;
            this.UserCreated = PCR_ER.User.FullName;

            this.Lst_ExpenseReportItems = new List<PettyCashRequest_ExpenseReportItemsVM>();
            PCR_ER.PettyCashRequest_ExpenseReportItems.ToList()
                                                      .ForEach(a => Lst_ExpenseReportItems
                                                      .Add(new PettyCashRequest_ExpenseReportItemsVM(a)));

            this.Lst_ExpenseReportFolios = new List<PettyCashRequest_ExpenseReportFoliosVM>();
            PCR_ER.PettyCashRequest_ExpenseReportFolios.ToList()
                                                        .ForEach(a => Lst_ExpenseReportFolios
                                                        .Add(new PettyCashRequest_ExpenseReportFoliosVM(a)));

            this.CommentsAuthorization = PCR_ER.CommentsAuthorization;
            this.DateAuthorization = PCR_ER.DateAuthorization;
            this.UserAuthorizer = PCR_ER.UserAuthoization?.FullName;

            decimal TotalExpenseReport = PCR_ER.PettyCashRequests.PettyCashRequest_ExpenseReport.Where(a => a.Status == PettyCashRequestExpense_Status.Authorized)
                                                              .ToList().Sum(b => b.TotalExpenseReport);
            decimal RemainingToReport =PCR_ER.PettyCashRequests.AmountRequest - TotalExpenseReport;
            RemainingToReport = RemainingToReport < 0 ? 0 : RemainingToReport;
            this.VerifiedAmount = TotalExpenseReport;
            this.AmountToVerify = RemainingToReport;
            this.ReturnCash = PCR_ER.ReturnCash;
            this.AmountToBeReturned = PCR_ER.AmountToBeReturned;
            this.FoliosRequired = !PCR_ER.Company.CompanySystemAlteration.Branch;
        }
       

        public PettyCashRequest_ExpenseReportVM() {
            this.Lst_ExpenseReportItems = new List<PettyCashRequest_ExpenseReportItemsVM>();
            this.SendExpense = false;
            this.ReturnCash = false;
        }

        public IEnumerable<ValidationResult> Validate(ValidationContext validateContext)
        {
            var validator = new PettyCashRequest_ExpenseReportVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }
}