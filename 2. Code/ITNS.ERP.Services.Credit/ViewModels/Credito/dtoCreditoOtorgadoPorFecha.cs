using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.Credito
{
    public class dtoCreditoOtorgadoPorFecha
    {
        public int CreditoId_FK { get; set; }
        public DateTime Created_Date { get; set; }
        public bool EsRenovacion { get; set; }
        public string DescripcionProductoCredito { get; set; }
        public int WarehouseId_FK { get; set; }
        public string Warehouse_Code { get; set; }
        public string Warehouse_Name { get; set; }
        public int ClienteId_FK { get; set; }
        public string Cliente_NombreCompleto { get; set; }
        public decimal MontoPreAutorizado { get; set; }
    }
}
