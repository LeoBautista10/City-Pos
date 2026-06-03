using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace ITNS.ERP.Data.Extensions
{
    public static class CreditCustomerExtensions
    {

        public static IQueryable<CreCliente> FilterBy(
            this IEntityBaseRepository<CreCliente> _CreClienteRepository
            , int CompanyId
            , int? Cat_StateId_FK
            , int? Cat_CityId_FK
            , int? StatusId
            , int? Created_User
            )
        {

            bool _activo = StatusId == null ? false : StatusId == 1 ? true : false;

            return _CreClienteRepository
                    .FindBy(a => a.CompanyId_FK == CompanyId
                        && (Cat_StateId_FK == null || a.City.Cat_StateId_FK == Cat_StateId_FK)
                        && (Cat_CityId_FK == null || a.Cat_CityId_FK == Cat_CityId_FK)
                        && (StatusId == null || a.Activo == _activo)
                    //&& (Created_User == 0 || a.Created_User == Created_User)
                    );
        }
    }
}
