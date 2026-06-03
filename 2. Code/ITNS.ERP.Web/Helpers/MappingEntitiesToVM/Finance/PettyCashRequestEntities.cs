using ITNS.ERP.Model;
using ITNS.ERP.Model.System.enums.Finance;
using ITNS.ERP.Web.ViewModels.Finance;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Helpers.MappingEntitiesToVM.Finance
{
    public static class PettyCashRequestEntities
    {
        public static void NewOrUpdate(this PettyCashRequests PCR, PettyCashRequestsVM vm, int UserId, int CompanyId, bool Create)
        {
            PCR.PettyCashId_FK = vm.PettyCashId.Value;
            PCR.RequestDescription = vm.RequestDescription;
            PCR.AmountRequest = vm.AmountRequest.Value;

            PCR.RequestsStatus = vm.SaveAndRequest==true?PettyCashRequestsStatus.Requested: PettyCashRequestsStatus.Created;
            

            if (Create)
            {
                PCR.CompanyId_FK = CompanyId;
                PCR.Created_Date = DateTime.Now;
                PCR.Created_User = UserId;
                PCR.Folio = vm.Folio.Value;
                
            }
            else
            {
                PCR.Modified_Date = DateTime.Now;
                PCR.Modified_User = UserId;
            }

            ICollection<PettyCashRequestsFolios> Lst_Foliios = new List<PettyCashRequestsFolios>();

            vm.FoliosToAttend.ForEach(f => Lst_Foliios.Add(new PettyCashRequestsFolios()
            {
                PettyCashRequestId_FK = PCR.Id,
                SVC_FolioId_FK = f.FolioId,
                Created_Date = DateTime.Now,
                Created_User = UserId
            }));

            PCR.PettyCashRequestsFolios = Lst_Foliios;

        }

        public static void PettyCashRequestAuthorization(this PettyCashRequests PCR, PettyCashRequestsVM vm, int UserId, string PathFiles)
        {
            PCR.RequestsStatus = vm.Authorization.Value;
            PCR.CommentsAuthorization = vm.CommentsAuthorization;
            PCR.DateAuthorization = DateTime.Now;
            PCR.UserAuthorizationId_FK = UserId;

            if (vm.VoucherFile != null)
            {
                string FileName = Path.GetFileName(vm.VoucherFile.FileName);
                var physicalPath = Path.Combine(PathFiles, FileName);
                vm.VoucherFile.SaveAs(physicalPath);
                PCR.VoucherFileName = FileName;

            }

        }
    }
}