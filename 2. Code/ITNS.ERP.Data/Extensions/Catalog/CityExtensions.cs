using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Extensions.Catalog
{
    public static class CityExtensions
    {
        public static bool CodeExists(this IEntityBaseRepository<City> CityRepository, string Code, int? CityID, int? StateID)
        {
            bool _codeExists = false;

            _codeExists = CityRepository.GetAll()
                .Any(a => a.Code == Code && a.Cat_StateId_FK == StateID && (CityID == null || a.Id != CityID));

            return _codeExists;
        }
    }
}
