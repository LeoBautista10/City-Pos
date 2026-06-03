using ITNS.ERP.Model.System.enums.Finance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Finance
{
    public class AwaitingRequestsItemsVM: PettyCashRequestsVM
    {

        public string Voucher { get; set; }
        public string VoucherPath { get; set; }
        public HttpPostedFileBase VoucherFile { get; set; }
        public string Observations { get; set; }
        public PettyCashRequestsStatus? Authorization { get; set; }
        public AwaitingRequestsItemsVM(Model.PettyCashRequests Request) {
          

            
             this.Id = Request.Id;
            this.Status = Request.RequestsStatus;
            this.PrefixFolio = string.Format("{0}{1}", Request.PettyCash.Company.CompanyStartFolio.PrefixPettyCashRequests, Request.Folio);
            this.PettyCashId = Request.PettyCashId_FK;
            this.PettyCash = string.Format("{0} | {1}", Request.PettyCash.Code, Request.PettyCash.PettyCash.User.FullName);
            this.RequestDescription = Request.RequestDescription;
            this.AmountRequest = Request.AmountRequest;
            this.CreateDate = Request.Created_Date;
            this.CretedUserId = Request.Created_User;
            this.CreateUser = Request.User.FullName;
            
            
            var Lst_Folios = new List<PettyCashRequestsFoliosVM>();
            Request.PettyCashRequestsFolios.ToList().ForEach(folio => Lst_Folios.Add(new PettyCashRequestsFoliosVM(folio)));
            this.FoliosToAttend = Lst_Folios;
             
        }

        public AwaitingRequestsItemsVM() { }
    }
}