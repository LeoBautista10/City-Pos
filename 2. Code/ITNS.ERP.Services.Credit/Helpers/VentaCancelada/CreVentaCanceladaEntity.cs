using ITNS.ERP.Model;
using ITNS.ERP.Model.Credit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.Helpers.VentaCancelada
{
    public static class CreVentaCanceladaEntity
    {
        public static void AddVentaCancelada(this Cre_VentaCancelada VentaCancelada, int CreditoId, 
            int VendedorId, int SucursalId,string Marca,string Modelo,string IMEI,int UserId)
        {
            VentaCancelada.CreditoId_FK = CreditoId;

            VentaCancelada.Marca = Marca;
            VentaCancelada.Modelo = Modelo;
            VentaCancelada.IMEI = IMEI;

            VentaCancelada.WarehouseId_FK = SucursalId;
            VentaCancelada.VendedorId_FK = VendedorId;

            VentaCancelada.Created_Date = DateTime.Now;
            VentaCancelada.Created_User = UserId;
        }
    }
}
