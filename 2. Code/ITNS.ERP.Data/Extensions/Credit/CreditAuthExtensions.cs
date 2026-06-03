using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace ITNS.ERP.Data.Extensions
{
    public static class CreditAuthExtensions
    {

        public static IQueryable<CreFoliosAutorizacion> FilterBy (
            this IEntityBaseRepository<CreFoliosAutorizacion> _CreFoliosAutorizacionRepository
            , int? StatusId
            , int? AuthType
            , int? SucursalId
            )
        {
            EstatusFolioAutorizacion _statusId = 0;
            if (StatusId != null) {
                _statusId = (EstatusFolioAutorizacion)Enum.ToObject(typeof(EstatusFolioAutorizacion), StatusId);
            }
            TipoFolioAutorizacion _authType = 0;
            if (AuthType != null) {
                _authType = (TipoFolioAutorizacion)Enum.ToObject(typeof(TipoFolioAutorizacion), AuthType);
            }

            return _CreFoliosAutorizacionRepository
                    .FindBy(
                        a => a.Id != 0
                        && (StatusId == null || a.EstatusAprobacion == _statusId)
                        && (AuthType == null || a.Tipo == _authType)
                        && (SucursalId == null) || a.Solicitante.WHS_WarehouseId_FK == SucursalId

                    );
                        
        }

        public static IQueryable<CreFoliosAutorizacion> FilterBy(
            this IEntityBaseRepository<CreFoliosAutorizacion> _CreFoliosAutorizacionRepository
            , int? StatusId
            , int? AuthType
            , List<int> SucursalId
            )
        {

            var Sucursales = SucursalId ?? Enumerable.Empty<int>();

            EstatusFolioAutorizacion _statusId = 0;
            if (StatusId != null)
            {
                _statusId = (EstatusFolioAutorizacion)Enum.ToObject(typeof(EstatusFolioAutorizacion), StatusId);
            }
            TipoFolioAutorizacion _authType = 0;
            if (AuthType != null)
            {
                _authType = (TipoFolioAutorizacion)Enum.ToObject(typeof(TipoFolioAutorizacion), AuthType);
            }

            return _CreFoliosAutorizacionRepository
                    .GetAll().Where(
                        a => a.Id != 0
                        && (StatusId == null || a.EstatusAprobacion == _statusId)
                        && (AuthType == null || a.Tipo == _authType)
                        && (SucursalId == null) || SucursalId.Contains(a.Solicitante.WHS_WarehouseId_FK.Value)

                    );

        }


    }
}
