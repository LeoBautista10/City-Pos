using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Extensions.Catalog
{
    public static class CargoShipExtensions
    {
        public static bool CodeExists(this IEntityBaseRepository<CargoShip> _CargoShipRepository, string Code, int? Id, int CompanyId)
        {
            bool _codeExists = false;
            _codeExists = _CargoShipRepository.GetAll()
                .Any(a =>
                    a.Code == Code
                    && (Id == null || a.Id != Id)
                    && a.Cat_CompanyId_FK == CompanyId
                );

            return _codeExists;
        }
    }
}
