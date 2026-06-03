using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.ETL.Services.Cty.ViewModels
{
    public class CreAmortizacionVM
    {
        public CreAmortizacionVM(CreAmortizacion creAmortizacion, DateTime fechaProceso)
        {
            this.Id = creAmortizacion.Id;
            this.FechaVencimientoOriginal = creAmortizacion.FechaVencimientoOriginal;
            this.FechaVencim = creAmortizacion.FechaVencim;
            this.MontoTotal = creAmortizacion.MontoTotal;
            this.Capital = creAmortizacion.Capital;
            this.Intereses = creAmortizacion.Intereses;
            this.Activo = creAmortizacion.Activo;
            this.FechaPago = creAmortizacion.FechaPago;
            this.SaldoPendienteCapital = creAmortizacion.SaldoPendienteCapital;
            this.SaldoPendienteIntereses = creAmortizacion.SaldoPendienteIntereses;
            this.CreditoId_FK = creAmortizacion.CreditoId_FK;
            this.Created_User = creAmortizacion.Created_User;
            this.Created_Date = creAmortizacion.Created_Date;
            this.Modified_User = creAmortizacion.Modified_User;
            this.Modified_Date = creAmortizacion.Modified_Date;
            this.FechaProceso = fechaProceso;
        }
        public int Id { get; set; }
        public int? Idx { get; set; }
        public DateTime? FechaVencimientoOriginal { get; set; }
        public DateTime FechaVencim { get; set; }
        public decimal MontoTotal { get; set; }
        public decimal Capital { get; set; }
        public decimal Intereses { get; set; }
        public bool Activo { get; set; }
        public DateTime? FechaPago { get; set; }
        public decimal SaldoPendienteCapital { get; set; }
        public decimal SaldoPendienteIntereses { get; set; }
        public int CreditoId_FK { get; set; }
        public DateTime FechaProceso { get; set; }
        public int Created_User { get; set; }
        public DateTime Created_Date { get; set; }
        public int? Modified_User { get; set; }
        public DateTime? Modified_Date { get; set; }
    }
}
