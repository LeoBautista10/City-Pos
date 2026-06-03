using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System;
using System.Data.Entity;
using System.Linq;

namespace ITNS.ERP.Data.Extensions
{
    public static class PlanningFinishedProductExtensions
    {
        public static int NextFolio(
            this IEntityBaseRepository<PlanningFinishedProduct> _PlanningFinishedProductRepository
            ,IEntityBaseRepository<Company> _CompanyRepository
            ,int CompanyId
            )
        {
            int Folio = _PlanningFinishedProductRepository.FindBy(a => a.PlanningHead.Cat_CompanyId_FK == CompanyId).Select(a => a.Folio).DefaultIfEmpty(0).Max();
            if (Folio != 0)
                return Folio + 1;
            else
                return _CompanyRepository.GetSingle(a => a.Id == CompanyId).CompanyStartFolio.FinishedProduct;
        }

        public static IQueryable<PlanningFinishedProduct> GetPlanningFinishedProducts(
            this IEntityBaseRepository<PlanningFinishedProduct> _PlanningFinishedProductRepository
            , DateTime DateStart
            ,DateTime DateEnd
            ,int CompanyId
            ,int? Customer
            ,int? Article
            ,int? Planning
            ,int? Status
            )
        {
            bool? _Status = null;
            switch (Status)
            {
                case 0:
                    _Status = null;
                    break;
                case 1:
                    _Status = true;
                    break;
                case 2:
                    _Status = false;
                    break;
            }

            return _PlanningFinishedProductRepository
                    .FindBy(a => a.Created_Date >= DateStart
                        && a.Created_Date < DbFunctions.AddDays(DateEnd, 1)
                        && a.PlanningHead.Cat_CompanyId_FK == CompanyId
                        && (Customer == null || a.PlanningHead.SaleItem.Sale.Cat_CustomerId_FK == Customer)
                        && (Article == null || a.PlanningHead.SaleItem.Cat_ArticleId_FK == Article)
                        && (Planning == null || a.PlanningHead.Folio == Planning)
                        && (Status == null || a.Authorize == _Status)
                    )
                    .OrderByDescending(a => a.Created_Date);
        }
    }
}
