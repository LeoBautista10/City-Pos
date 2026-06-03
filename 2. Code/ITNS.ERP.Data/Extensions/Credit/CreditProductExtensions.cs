using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace ITNS.ERP.Data.Extensions
{
    public static class CreditProductExtensions
    {

        public static IQueryable<CreProducto> FilterBy(
            this IEntityBaseRepository<CreProducto> _CreProductoRepository
            , int CompanyId
            , int? StatusId
            )
        {

            bool _activo = StatusId == null ? false : StatusId == 1 ? true : false;

            return _CreProductoRepository
                    .FindBy(a => a.CompanyId_FK == CompanyId
                        && (StatusId == null || a.Activo == _activo)
                    );
        }
    }
}
