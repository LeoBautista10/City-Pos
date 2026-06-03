using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Extensions.PickingList
{
    public static class PickingListExtensions
    {
        public static int NextFolio(this IEntityBaseRepository<Model.PickingList> _PickingListRepository,
     IEntityBaseRepository<CompanyStartFolio> _CompanyStartFolioRepository, int CompanyId)
        {
            var CurrentFolio = _PickingListRepository.GetAll().Where(a => a.Sale.Cat_CompanyId_FK == CompanyId).Max(a => (int?)a.Folio) ?? 0;

            if (CurrentFolio == 0)
                return _CompanyStartFolioRepository.GetSingle(a => a.Cat_CompanyId_FK == CompanyId).PickingList;
            else
                return CurrentFolio + 1;
        }

        public static IEnumerable<Model.PickingList> GetPickingList(
          this IEntityBaseRepository<Model.PickingList> _PickingListRepository
          , DateTime DateStart
          , DateTime DateEnd
          , int? ApplicantId
          , int? Status
          , int CompanyId
          , int? SellerId
          , int? PTermId = null
          )
        {


            var Result =  _PickingListRepository.FindBy( a => a.Created_Date >= DateStart
                                                            && a.Created_Date < DbFunctions.AddDays(DateEnd, 1)
                                                            && (ApplicantId == null || a.Created_User == ApplicantId)
                                                            && (Status == null || a.SA_StatusId_FK == Status)
                                                            && (PTermId == null || a.Sale.Cat_PaymentTermsId_FK == PTermId)
                                                            && (SellerId==null ||a.Sale.SellerId_FK==SellerId) //a.Sale.Customer.Admin_UserManagerId_FK==SellerId)
                                                            && a.Sale.Cat_CompanyId_FK == CompanyId
                                                          ).OrderByDescending(a => a.Folio);
            return Result;
        }

        public static IQueryable<Model.PickingList> GetPickingList(
         this IEntityBaseRepository<Model.PickingList> _PickingListRepository
         , DateTime DateStart
         , DateTime DateEnd
        , int? CustomerId
         , int? ApplicantId
         ,  IEnumerable<int> Status
         , int CompanyId
         , int? SellerId
         , int? PTermId = null
         )
        {

            if (Status == null)
                Status = new List<int>();

            var Result = _PickingListRepository.FindBy(a => a.Created_Date >= DateStart
                                                          && a.Created_Date < DbFunctions.AddDays(DateEnd, 1)
                                                          &&(CustomerId==null || a.Sale.Cat_CustomerId_FK==CustomerId)
                                                          && (ApplicantId == null || a.Created_User == ApplicantId)
                                                          && (Status.Count()==0 || Status.Contains(a.SA_StatusId_FK))
                                                          && (PTermId == null || a.Sale.Cat_PaymentTermsId_FK == PTermId)
                                                          && (SellerId == null || a.Sale.SellerId_FK == SellerId) 
                                                          && a.Sale.Cat_CompanyId_FK == CompanyId
                                                          && !a.PickingListItem.Any(b=>b.CFDI_InvoiceItem.Any(c=>c.Invoice.InvoiceStatusId_FK==9))
                                                          ).OrderByDescending(a => a.Folio);
            return Result;
        }
    }
}
