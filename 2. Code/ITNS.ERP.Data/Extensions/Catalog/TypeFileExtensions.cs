using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System.Linq;


namespace ITNS.ERP.Data.Extensions.Catalog
{
    public static class TypeFileExtensions
    {

        public static bool CodeExists(this IEntityBaseRepository<TypeFile> TypeFileRepository,int CompanyId, string Code, int? Id)
        {
            bool _CodeExists = false;

            _CodeExists = TypeFileRepository.GetAll()
                .Any(a => a.Code == Code &&a.Cat_CompanyId_FK==CompanyId  && (Id == null || a.Id != Id));

            return _CodeExists;
        }
    }
}
