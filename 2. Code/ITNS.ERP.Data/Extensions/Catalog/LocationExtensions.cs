using ITNS.ERP.Data.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace ITNS.ERP.Data.Extensions.Catalog
{
    public static class LocationExtensions
    {
        public static bool CodeExists(this IEntityBaseRepository<Model.Location> LocationRepository, string Code, int CompanyId, int? TypeId)
        {
            bool _codeExists = false;

            _codeExists = LocationRepository.GetAll()
                .Any(a => a.Code == Code && a.Cat_CompanyId_FK==CompanyId && (TypeId == null || a.Id != TypeId));

            return _codeExists;
        }
    }
}
