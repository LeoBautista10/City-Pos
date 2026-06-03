using ITNS.ERP.Localization;
using ITNS.ERP.Model.System.enums.Finance;
using ITNS.ERP.Web.Validations.Finance;
using ITNS.ERP.Web.Validations.Finance.PettyCash;
using Org.BouncyCastle.Bcpg.Sig;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Finance
{
    public class PettyCashRequestsVM: IValidatableObject
    {
        public int? Id { get; set; }
        public PettyCashRequestsStatus? Status { get; set; }
        public string StatusText { get; set; }
        public int? Folio { get; set; }
        public string PrefixFolio { get; set; }
        public int? PettyCashId { get; set; }
        public string PettyCash { get; set; }
        public string RequestDescription { get; set; }
        public decimal? AmountRequest { get; set; }
        public DateTime? CreateDate { get; set; }
        public int? CretedUserId { get; set; }
        public string CreateUser { get; set; }
        public bool? SaveAndRequest { get; set; } = false;
        public List<PettyCashRequestsFoliosVM> FoliosToAttend { get; set; } = new List<PettyCashRequestsFoliosVM>();
        public List<PettyCashRequest_ExpenseReportVM> Lst_ExpenseReportVM { get; set; }

        #region Data authorization
        public string Voucher { get; set; }
        public string VoucherPath { get; set; }
        public HttpPostedFileBase VoucherFile { get; set; }
        public string CommentsAuthorization { get; set; }
        public PettyCashRequestsStatus? Authorization { get; set; }
        public DateTime? DateAuthorization { get; set; }
        public string UserAuthorizer { get; set; }
        #endregion

        //Verify data
        public decimal? VerifiedAmount { get; set; } = 0;
        public decimal? AmountToVerify { get; set; } = 0;
        public decimal? PendingDeposit { get;set; }
        public bool FoliosRequired { get; set; } = true;

        public PettyCashRequestsVM(Model.PettyCashRequests Request) {
            this.Id = Request.Id;
            this.Status = Request.RequestsStatus;

            switch (this.Status)
            {
                case PettyCashRequestsStatus.Created:
                    StatusText = Resource.Created;
                    break;
                case PettyCashRequestsStatus.Requested:
                    StatusText = Resource.Requested;
                    break;
                case PettyCashRequestsStatus.Approved:
                    StatusText = Resource.Approved;
                    break;
                case PettyCashRequestsStatus.Rejected:
                    StatusText = Resource.Rejected;
                    break;
                case PettyCashRequestsStatus.PartialChecked:
                    StatusText = Resource.PartialCheck;
                    break;
                case PettyCashRequestsStatus.Checked:
                    StatusText = Resource.CompleteCheck;
                    break;
                case PettyCashRequestsStatus.Canceled:
                    StatusText = Resource.Cancelled;
                    break;
            }

            this.Folio = Request.Folio;
            this.PrefixFolio = string.Format("{0}{1}", Request.PettyCash.Company.CompanyStartFolio.PrefixPettyCashRequests, Request.Folio);
            this.PettyCashId = Request.PettyCashId_FK;
            this.PettyCash = string.Format("{0} | {1}", Request.PettyCash.Code, Request.PettyCash.PettyCash.User.FullName);
            this.RequestDescription = Request.RequestDescription;
            this.AmountRequest = Request.AmountRequest;
            this.CreateDate = Request.Created_Date;
            this.CretedUserId = Request.Created_User;
            this.CreateUser = Request.User.FullName;
            

            var Lst_Folios =new  List<PettyCashRequestsFoliosVM>();
            Request.PettyCashRequestsFolios.ToList().ForEach(folio => Lst_Folios.Add(new PettyCashRequestsFoliosVM(folio)));
            this.FoliosToAttend = Lst_Folios;

            var ExpenseReports = new List<PettyCashRequest_ExpenseReportVM>();
            Request.PettyCashRequest_ExpenseReport.ToList()
                                                  .ForEach(ER => ExpenseReports
                                                  .Add(new PettyCashRequest_ExpenseReportVM(ER)));

            this.Lst_ExpenseReportVM = ExpenseReports;

         this.VerifiedAmount= this.Lst_ExpenseReportVM.Where(a => a.Status == PettyCashRequestExpense_Status.Authorized)
                                                      .ToList()
                                                      .Sum(a => a.TotalExpenseReport);

            this.AmountToVerify = this.AmountRequest - this.VerifiedAmount;
            this.FoliosRequired = !Request.Company.CompanySystemAlteration.Branch;
            
        }

        public  PettyCashRequestsVM() { }

        public IEnumerable<ValidationResult> Validate(ValidationContext validateContext)
        {
            var validator = new PettyCashRequestsVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }
}