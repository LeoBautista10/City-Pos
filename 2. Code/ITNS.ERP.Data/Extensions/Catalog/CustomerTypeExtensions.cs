using System.Linq;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model.Catalog;

namespace ITNS.ERP.Data.Extensions.Catalog
{
    public static class CustomerTypeExtensions
    {
        public static bool CodeExists(this IEntityBaseRepository<CustomerType> CustomerTypeRepository, string Code, int? TypeId)
        {
            bool _CodeExists = false;

            _CodeExists = CustomerTypeRepository.GetAll()
                .Any(a => a.Code == Code && (TypeId == null || a.Id != TypeId));

            return _CodeExists;
        }
    }
}
