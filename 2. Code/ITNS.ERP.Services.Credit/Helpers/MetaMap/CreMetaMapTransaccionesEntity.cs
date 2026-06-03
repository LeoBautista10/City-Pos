using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.Helpers.MetaMap
{
    public static class CreMetaMapTransaccionesEntity
    {
        public static void AddMetaMapTransaccion(this Cre_MetaMapTransacciones MetaMapTransacciones, int Tipo,DateTime Fecha,string Info,int SucursalId_Fk,
                                                int MetaMapReferenciaId_FK, int CurrentId)
        {
            MetaMapTransacciones.Tipo = Tipo;
            MetaMapTransacciones.Fecha = Fecha;
            MetaMapTransacciones.Info = Info;
            MetaMapTransacciones.SucursalId_FK = SucursalId_Fk;
            MetaMapTransacciones.MetaMapReferenciaId_FK = MetaMapReferenciaId_FK;
            MetaMapTransacciones.Created_User = CurrentId;
            MetaMapTransacciones.Created_Date = DateTime.Now;
        }
    }
}
