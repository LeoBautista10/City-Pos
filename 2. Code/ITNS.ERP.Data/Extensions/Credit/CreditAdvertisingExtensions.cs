using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace ITNS.ERP.Data.Extensions
{
    public static class CreditAdvertisingExtensions
    {

        public static IQueryable<CrePublicidad> FilterBy (
            this IEntityBaseRepository<CrePublicidad> _CrePublicidadRepository
            , int? StatusId
            , int? ChannelId
            , string ItemName = ""
            )
        {

            bool _StatusId = StatusId == null ? false : StatusId == 1 ? true : false;
            CanalPublicidad _ChannelId = 0;
            if (ChannelId != null)
            {
                _ChannelId = (CanalPublicidad)Enum.ToObject(typeof(CanalPublicidad), ChannelId);
            }

            var items = _CrePublicidadRepository
                    .FindBy(
                        a => a.Id != 0
                        && (StatusId == null || a.Activo == _StatusId)
                        && (ChannelId == null || a.Canal == _ChannelId)
                    );
            if (!string.IsNullOrWhiteSpace(ItemName)) {
                items = items.Where(
                    a=> a.Nombre.Contains(ItemName)
                );
            }

            return items;
        }
    }
}
