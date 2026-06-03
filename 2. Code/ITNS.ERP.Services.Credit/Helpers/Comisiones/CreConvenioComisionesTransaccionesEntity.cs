using ITNS.ERP.Model;
using ITNS.ERP.Model.Credit;
using ITNS.ERP.Services.Credit.Info;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ITNS.ERP.Services.Credit.Services.ConvenioComisionesService;

namespace ITNS.ERP.Services.Credit.Helpers.Comisiones
{
    public static class CreConvenioComisionesTransaccionesEntity
    {
        public static void AddConvenioComisionesTransacciones(this CreConvenioComisionTransacciones ComisionTransacciones,
        int ConvenioId,
        int SocioId,
        int WarehouseId,
        int? CreditoId,
        CreConvenioComisionConfig ComisionConfig,
        decimal MontoOperado,
        int UserId)
        {
            ComisionTransacciones.Cre_ConvenioId_FK = ConvenioId;
            ComisionTransacciones.Cre_SocioId_FK = SocioId;
            ComisionTransacciones.WarehouseId_FK = WarehouseId;
            ComisionTransacciones.Cre_CreditoId_FK = CreditoId;

            ComisionTransacciones.TipoOperacion = ComisionConfig.TipoOperacion;
            ComisionTransacciones.EntidadDestino = EntidadDestinoConvenioComisiones.Socio;
            ComisionTransacciones.TipoEvento = ComisionConfig.TipoEvento;
            ComisionTransacciones.Descripcion = ComisionConfig.Descripcion;
            ComisionTransacciones.TipoMonto = ComisionConfig.TipoMonto;
            ComisionTransacciones.Monto = ComisionConfig.Monto;
            ComisionTransacciones.MontoOperado = MontoOperado;
            ComisionTransacciones.Conciliado = false;

            ComisionTransacciones.Created_Date = DateTime.Now;
            ComisionTransacciones.Created_User = UserId;
        }

        public static void AddConvenioComisionesTransacciones(this CreConvenioComisionTransacciones ComisionTransacciones,
        CreConvenioComisionConfig ComisionConfig,
        decimal MontoOperado,
        int UserId,
        CreCredito Credito = null,
        DataDeviceVM DataDevice = null)
        {
            ComisionTransacciones.Cre_ConvenioId_FK = Credito.ConvenioId.Value;
            ComisionTransacciones.Cre_SocioId_FK = Credito.SocioId.Value;
            ComisionTransacciones.WarehouseId_FK = Credito.WarehouseId_FK;
            ComisionTransacciones.Cre_CreditoId_FK = Credito.Id;

            ComisionTransacciones.TipoOperacion = ComisionConfig.TipoOperacion;
            ComisionTransacciones.EntidadDestino = EntidadDestinoConvenioComisiones.Socio;
            ComisionTransacciones.TipoEvento = ComisionConfig.TipoEvento;
            ComisionTransacciones.Descripcion = ComisionConfig.Descripcion;
            ComisionTransacciones.TipoMonto = ComisionConfig.TipoMonto;
            ComisionTransacciones.Monto = ComisionConfig.Monto;
            ComisionTransacciones.MontoOperado = MontoOperado;
            ComisionTransacciones.Conciliado = false;
            if (DataDevice != null)
            {
                ComisionTransacciones.Marca = DataDevice.Marca;
                ComisionTransacciones.Modelo = DataDevice.Modelo;
                ComisionTransacciones.IMEI = DataDevice.IMEI;
                ComisionTransacciones.VendedorId_FK = Credito.VendedorId_FK;
                ComisionTransacciones.NombreVendedor = Credito.Vendedor.FullName;
                ComisionTransacciones.Semanalidades = Credito.SemanasPlazo;
                ComisionTransacciones.ProductoCredito = Credito.NombreProducto;
            }

            ComisionTransacciones.Created_Date = DateTime.Now;
            ComisionTransacciones.Created_User = UserId;
        }
    }
}
