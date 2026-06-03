using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System;
using System.Data.Entity;
using System.Linq;

namespace ITNS.ERP.Data.Extensions
{
    public static class ReceptionExtensions
    {
        public static int NextFolio(
            this IEntityBaseRepository<Reception> _ReceptionRepository
            ,IEntityBaseRepository<Company> _CompanyRepository
            ,int CompanyId
            )
        {
            int Folio = _ReceptionRepository.FindBy(a => a.Cat_CompanyId_FK == CompanyId).Select(a => a.Folio).DefaultIfEmpty(0).Max();
            if (Folio != 0)
                return Folio + 1;
            else
                return _CompanyRepository.GetSingle(a => a.Id == CompanyId).CompanyStartFolio.Reception;
        }

        public static IQueryable<Reception> GetReceptions(
            this IEntityBaseRepository<Reception> _ReceptionRepository
            , DateTime DateStart
            ,DateTime DateEnd
            ,int CompanyId
            ,int? ProviderId
            ,bool ArticleService=true
            , int? FolioOC=null
            )
        {

            if (FolioOC!= null)
                return _ReceptionRepository.FindBy(a => a.PurchaseOrder.Folio == FolioOC);

            return _ReceptionRepository
                .FindBy(a => a.Created_Date >= DateStart
                    && a.Created_Date < DbFunctions.AddDays(DateEnd, 1)
                    && a.Cat_CompanyId_FK == CompanyId
                    && a.PurchaseOrder.ArticleService==ArticleService
                    && (ProviderId == null || a.ReceptionItem.Any(b => b.PurchaseOrderItem.PurchaseOrder.Cat_ProviderId_FK == ProviderId))
                )
                .OrderByDescending(a => a.Folio);
        }

        public static IQueryable<Reception> GetReceptionsService(
            this IEntityBaseRepository<Reception> _ReceptionRepository
            , DateTime DateStart
            , DateTime DateEnd
            , int CompanyId
            , int? ProviderId
            )
        {
            return _ReceptionRepository
                .FindBy(a => a.Created_Date >= DateStart
                    && a.Created_Date < DbFunctions.AddDays(DateEnd, 1)
                    && a.Cat_CompanyId_FK == CompanyId
                    && !a.PurchaseOrder.ArticleService
                    && (ProviderId == null || a.ReceptionItem.Any(b => b.PurchaseOrderItem.PurchaseOrder.Cat_ProviderId_FK == ProviderId))
                )
                .OrderByDescending(a => a.Folio);
        }


        public static IQueryable<Reception> GetReceptionsCom(
            this IEntityBaseRepository<Reception> _ReceptionRepository
            , DateTime DateStart
            , DateTime DateEnd
            , int CompanyId
            , int? ProviderId
            )
        {
            return _ReceptionRepository
                .FindBy(a => a.Created_Date >= DateStart
                    && a.Created_Date < DbFunctions.AddDays(DateEnd, 1)
                    && a.Cat_CompanyId_FK == CompanyId
                    && a.PurchaseOrder.IntegratedCost==true
                    && a.Closed== false
                    && (ProviderId == null || a.ReceptionItem.Any(b => b.PurchaseOrderItem.PurchaseOrder.Cat_ProviderId_FK == ProviderId))
                )
                .OrderByDescending(a => a.Folio);
        }
    }
}
