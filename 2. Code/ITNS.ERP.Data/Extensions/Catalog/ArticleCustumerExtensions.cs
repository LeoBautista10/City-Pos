using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System.Linq;


namespace ITNS.ERP.Data.Extensions.Catalog
{
public static  class ArticleCustumerExtensions
    {
        public static IQueryable<ArticleCustomer> GetArticleCustumer(
            this IEntityBaseRepository<ArticleCustomer> _ArticleCustumerRepository
            ,int? CustomerId
            ,int? ArticleId
            )
        {
            return _ArticleCustumerRepository
                .FindBy(a =>
                       (CustomerId == null || a.Cat_CustomerId_FK == CustomerId)
                    && (ArticleId == null || a.ArticlePrice.Cat_ArticleId_FK == ArticleId)
                );
        }
    }
}
