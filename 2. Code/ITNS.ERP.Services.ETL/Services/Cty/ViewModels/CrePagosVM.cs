using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.ETL.Services.Cty.ViewModels
{
    public class CrePagosVM
    {

        public CrePagosVM(CrePagos crePagos,DateTime fechaProceso)
        {
            this.Id = crePagos.Id;
            this.FechaPago = crePagos.FechaPago;
            this.MontoPago = crePagos.MontoPago;
            this.CreditoId_FK = crePagos.CreditoId_FK;
            this.Created_User = crePagos.Created_User;
            this.Created_Date = crePagos.Created_Date;
            this.Modified_User = crePagos.Modified_User;
            this.Modified_Date = crePagos.Modified_Date;
            this.FechaProceso = fechaProceso;
        }
        public int Id { get; set; }
        public DateTime FechaPago { get; set; }
        public decimal MontoPago { get; set; }
        public CanalPago CanalPago { get; set; }
        public int CreditoId_FK { get; set; }
        public int Created_User { get; set; }
        public DateTime Created_Date { get; set; }
        public int? Modified_User { get; set; }
        public DateTime? Modified_Date { get; set; }
        public DateTime FechaProceso { get; set; }
    }
}
