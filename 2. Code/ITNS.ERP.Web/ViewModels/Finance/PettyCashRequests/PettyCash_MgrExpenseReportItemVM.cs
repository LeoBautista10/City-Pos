using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Finance.PettyCashRequests
{
    public class PettyCash_MgrExpenseReportItemVM
    {
        public string PathVoucher { get; set; }
        public decimal Amount { get; set; }
        public string Comments { get; set; }
        public int? RequestId { get; set; }
        public string RequestFolio { get; set; }
        public DateTime? DateAuthorizationRequest { get; set; }
        public bool? Report { get; set; }

        public PettyCash_MgrExpenseReportItemVM(Model.PettyCash_MgrExpenseReportItems item) {
            this.RequestId = item.PettyCashRequestId_FK;
            this.RequestFolio = string.Format("{0}{1}", item.PettyCashRequests.Company.CompanyStartFolio.PrefixPettyCashRequests, item.PettyCashRequests.Folio);
            this.Amount = item.PettyCashRequests.AmountRequest;
           
                this.PathVoucher =  item.PettyCashRequests.VoucherFileName;
            this.DateAuthorizationRequest = item.PettyCashRequests.DateAuthorization;
            this.Report = true;

        }

        public PettyCash_MgrExpenseReportItemVM(Model.PettyCashRequests request)
        {
            this.RequestId = request.Id;
            this.RequestFolio = string.Format("{0}{1}", request.Company.CompanyStartFolio.PrefixPettyCashRequests, request.Folio);
            this.Amount = request.AmountRequest;
           
                this.PathVoucher = request.VoucherFileName;
            this.DateAuthorizationRequest = request.DateAuthorization;
            this.Report = true;
        }
        public PettyCash_MgrExpenseReportItemVM() { }
    }
}