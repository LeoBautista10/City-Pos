using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System;
using System.Data.Entity;
using System.Linq;

namespace ITNS.ERP.Data.Extensions
{
    public static class PlanningCloseExtensions
    {
        public static IQueryable<PlanningClose> GetPlanningClose(
            this IEntityBaseRepository<PlanningClose> _PlanningCloseRepository
            ,DateTime DateStart
            ,DateTime DateEnd
            ,int CompanyId
            ,int? Customer
            ,int? Article
            ,int? Planning
            )
        {return _PlanningCloseRepository
                    .FindBy(a => a.Created_Date >= DateStart
                        && a.Created_Date < DbFunctions.AddDays(DateEnd, 1)
                        && a.PlanningHead.Cat_CompanyId_FK == CompanyId
                        && (Customer == null || a.PlanningHead.SaleItem.Sale.Cat_CustomerId_FK == Customer)
                        && (Article == null || a.PlanningHead.SaleItem.Cat_ArticleId_FK == Article)
                        && (Planning == null || a.PlanningHead.Folio == Planning)
                    )
                    .OrderByDescending(a => a.Created_Date);
        }
    }
}
