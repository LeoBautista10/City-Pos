using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System.Linq;


namespace ITNS.ERP.Data.Extensions.Catalog
{
public static  class LaborAndIndirectCostsExtensions
    {

        public static IQueryable<LaborAndIndirectCosts> GetItems(
            this IEntityBaseRepository<LaborAndIndirectCosts> _AccountTypeRepository
            , int CompanyId
            )
        {
            return _AccountTypeRepository
                .FindBy(a =>
                    a.Machine.Cat_CompanyId_FK == CompanyId
                    && (a.Machine.Active==true)
                );
        }

    }
}
