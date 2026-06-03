using ITNS.ERP.Model;
using ITNS.ERP.Services.Credit.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.ReportsCredits
{
    public class RCirculoCreditoClientsVM
    {
        public string NombreCliente { get; set; }
        public int? Edad { get; set; }
        public int? CreditoId { get; set; }
        public int NumPagosVencidos_CT { get; set; }
        public string Razones_CC_1 { get; set; }
        public string Razones_CC_2 { get; set; }
        public string Razones_CC_3 { get; set; }
        public string Razones_CC_4 { get; set; }

        public string EstatusCreditoTotal { get; set; }
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public string TipoCredito { get; set; }
        public int CalificacionCirculo { get; set; }
        public int NumCreditoOtorgados { get; set; }
        public int NumCreditoLiquidados { get; set; }
        public int NumCreditoPendientes { get; set; }
        public decimal MontoSaldosPendientes { get; set; }
        public decimal MontoSaldoVencido { get; set; }
        public int NumPagosVencidos_CC { get; set; }
        public RCirculoCreditoClientsVM(){ }
        public RCirculoCreditoClientsVM(CreCredito Credito)
        {
            //var Score = Credito?.Cliente.CirculoCredito.ToList();
            var CirculoCredito = Credito?.Cliente.CirculoCredito
                .OrderByDescending(x => x.Created_Date)
                .FirstOrDefault(x => x.Created_Date.Date <= Credito.Created_Date.Date);


            var Dispositivo = DataDeviceByCredit(Credito.Dispositivos);
            var Score = CirculoCredito?.CC_Score?.FirstOrDefault();
            var CirculoRazones = Score?.CC_Razones;
            var CC_Creditos = CirculoCredito?.CC_Creditos;
            var razonesList = CirculoRazones?.ToList();
            var CC_CreditosLiquidados = CC_Creditos?.Where(x => x.SaldoActual == 0);
            var CC_CreditosPendientes = CC_Creditos?.Where(x => x.SaldoActual > 0);

            this.NombreCliente = Credito?.Cliente?.NombreCompleto;
            this.Edad = Credito?.Cliente?.FechaNacimiento != null ? Utilities.CalculateAge(Credito.Cliente.FechaNacimiento) : 0;
            this.CreditoId = Credito?.Id;
            this.NumPagosVencidos_CT = Credito.Amortizaciones.Where(x => x.Activo && x.FechaVencim <= DateTime.Today).Count();

            if (razonesList != null)
            {
                this.Razones_CC_1 = razonesList.Count > 0 ? razonesList[0]?.CC_Razones?.Razon : null;
                this.Razones_CC_2 = razonesList.Count > 1 ? razonesList[1]?.CC_Razones?.Razon : null;
                this.Razones_CC_3 = razonesList.Count > 2 ? razonesList[2]?.CC_Razones?.Razon : null;
                this.Razones_CC_4 = razonesList.Count > 3 ? razonesList[3]?.CC_Razones?.Razon : null;
            }
            this.EstatusCreditoTotal =Utilities.GetDisplayName(Credito.Estatus);
            this.Marca = Dispositivo?.Marca;
            this.Modelo = Dispositivo?.Modelo;
            this.TipoCredito = Credito?.NombreProducto;
            this.CalificacionCirculo = Score?.valor??0;
            this.NumCreditoOtorgados = CC_Creditos?.Count() ?? 0;
            this.NumCreditoLiquidados = CC_CreditosLiquidados?.Count()??0;
            this.NumCreditoPendientes = CC_CreditosPendientes?.Count() ?? 0;
            this.MontoSaldosPendientes = CC_Creditos?.Sum(x => x.SaldoActual)??0;
            this.MontoSaldoVencido = CC_Creditos?.Sum(x => x.SaldoVencido) ?? 0;
            this.NumPagosVencidos_CC = CC_Creditos?.Sum(x => x.NumeroPagosVencidos) ?? 0;
        }
        private DataDeviceVM DataDeviceByCredit(ICollection<CreDispositivo> Dispositivos)
        {
            string Marca = null;
            string Modelo = null;
            string IMEI = null;
            try
            {
                var device = Dispositivos.Where(a => a.Estatus != EstatusDispositivo.Inactivo)
                    .OrderByDescending(a => a.Created_Date)
                    .FirstOrDefault();

                if (device == null)
                    return null;

                Marca = device.CelMarca;
                Modelo = device.CelModelo;
                if (device != null)
                {
                    IMEI = device.IMEI1.Trim();
                    if (IMEI.Contains(','))
                    {
                        IMEI = IMEI.Split(',')[0].Trim();
                    }
                }

            }
            catch (Exception ex) { return null; }
            return new DataDeviceVM { Marca = Marca, Modelo = Modelo, IMEI = IMEI };
        }

    }
    public class DataDeviceVM
    {
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public string IMEI { get; set; }
    }
}
