using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Extensions.Catalog.CartaPorte
{
    public static class VehicleIdentificationExtensions
    {
        public static bool PlacaExists(this IEntityBaseRepository<IdentificacionVehicular> _IdentificacionVehicularRepository, string Placa, int? ID, int CompanyId)
        {
            bool _PlacaExists = false;

            _PlacaExists = _IdentificacionVehicularRepository.GetAll()
                .Any(a => a.Placa == Placa && a.Cat_CompanyId_FK == CompanyId && (ID == null || a.Id != ID));

            return _PlacaExists;
        }

    }
}
