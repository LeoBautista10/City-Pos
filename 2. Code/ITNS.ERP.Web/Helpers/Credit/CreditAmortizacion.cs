using System;
using System.Collections.Generic;
using System.Linq;

namespace ITNS.ERP.Web.Helpers.Credit
{
    public class CreditAmortizacion
    {
        public static List<Pago> Amortizaciones(decimal MontoCredito, decimal Enganche, int Plazo, decimal InteresAnual) {
            var credito = new CreditoSimple(MontoCredito, Enganche, Plazo, InteresAnual);
            credito.CalcularPagos();
            return credito.Pagos;
        }
    }

    public class CreditoSimple
    {
        private decimal _TotalCredito;
        private decimal _InteresAnual;

        public decimal Enganche { get; set; }
        public decimal Credito { get; set; }
        public int Plazo { get; set; }
        public decimal InteresAnual { get { return _InteresAnual * Convert.ToDecimal(.01); } set { _InteresAnual = value; } }
        public decimal InteresDiario { get { return InteresAnual / 365; } }
        public decimal InteresSemanal { get { return Convert.ToDecimal(InteresDiario * 7); } }
        public decimal TotalCredito
        {
            get
            {
                _TotalCredito = 0;
                if (Pagos.Count() > 0)
                {
                    _TotalCredito = Pagos.Sum(a => a.Total) + Enganche;
                }
                return _TotalCredito;
            }
            set { _TotalCredito = value; }
        }
        public List<Pago> Pagos { get; set; }

        public CreditoSimple()
        {
            Pagos = new List<Pago>();
        }

        public CreditoSimple(decimal Credito, decimal Enganche, int Plazo, decimal InteresAnual)
        {
            this.Enganche = Enganche;
            this.Credito = Credito;
            this.Plazo = Plazo;
            this.InteresAnual = InteresAnual;
            Pagos = new List<Pago>();
        }

        public void CalcularPagos()
        {
            DateTime dt = DateTime.Now;
            decimal capital = (Credito / Convert.ToDecimal(Plazo)).NoDecimals();
            decimal interes = (capital * InteresSemanal).NoDecimals();
            decimal total = (capital + interes).NoDecimals();
            for (int i = 1; i <= Plazo; i++)
            {
                Pago pago = new Pago
                {
                    FechaVencimiento = dt.AddDays(7 * i),
                    Id = i,
                    Capital = capital,
                    Intereses = interes,
                    Total = total
                };
                Pagos.Add(pago);
            }
        }

    }

    public class Pago
    {
        public int Id { get; set; }
        public DateTime FechaVencimiento { get; set; }
        public decimal Capital { get; set; }
        public decimal Intereses { get; set; }
        public decimal Total { get; set; }

        public Pago() { }

    }

    public class _Amortizacion
    {
        public int Id { get; set; }
        public DateTime FechaVencimiento { get; set; }
        public decimal PagoSemanal { get; set; }

    }

    public class DatosEquipo
    {
        public int ItemId { get; set; }
        public int WHS_WarehouseLotItemId { get; set; }
        public string IMEI { get; set; }
        public string DescripcionEquipo { get; set; }
        public decimal Subtotal { get; set; }

        public decimal MontoAFinanciar { get; set; }
        public decimal Semanas { get; set; }
        public decimal Enganche { get; set; }
        public decimal PagoAdicional { get; set; }
        public decimal PagoSemanal { get; set; }
        public decimal TotalAPagar { get; set; }
        public decimal Intereses { get; set; }
        public decimal Capital { get; set; }
        public int DiaPago { get; set; }
        public decimal MontoPagoComisiones { get; set; }
        public decimal MontoPagoDiferencial { get; set; }

        public decimal PagoTotalCredito { get; set; }

    }

}