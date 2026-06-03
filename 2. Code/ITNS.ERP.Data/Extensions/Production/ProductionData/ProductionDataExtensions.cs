using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System.Linq;

namespace ITNS.ERP.Data.Extensions
{
    public static class ProductionDataExtensions
    {
        public static int NextFolio(this IEntityBaseRepository<ProductionData> _ProductionDataRepository, int CompanyId)
        {
            return _ProductionDataRepository.FindBy(a => a.Cat_CompanyId_FK == CompanyId).Select(a => a.Folio).DefaultIfEmpty(0).Max() + 1;
        }

        public static IQueryable<ProductionData> GetProductionDatas(
            this IEntityBaseRepository<ProductionData> _ProductionDataRepository
            , int CompanyId
            //,DateTime DateStart
            //,DateTime DateEnd
            ,int? ArticleId
            ,int? CustomerId
            )
        {
            return _ProductionDataRepository
                .FindBy(a =>
                    a.Cat_CompanyId_FK == CompanyId
                    //&& a.Created_Date >= DateStart
                    //&& a.Created_Date < DbFunctions.AddDays(DateEnd, 1)
                    && (ArticleId == null || a.Cat_ArticleId_FK == ArticleId)
                    && (CustomerId == null || a.Cat_CustomerId_FK == CustomerId)
                )
                .OrderByDescending(a => a.Folio);
        }
    }
}
