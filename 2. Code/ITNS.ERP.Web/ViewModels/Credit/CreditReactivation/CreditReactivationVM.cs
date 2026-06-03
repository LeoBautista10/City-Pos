using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using static ITNS.ERP.Services.Credit.Services.ConvenioComisionesService;

namespace ITNS.ERP.Web.ViewModels.Credit.CreditReactivation
{
    public class CreditReactivationVM
    {
        public string NombreCliente { get; set; }
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public string IMEI { get; set; }
        public decimal TotalPendiente { get; set; }
        public decimal CapitalPendiente { get; set; }
        public decimal InteresPendiente { get; set; }
        public CreditReactivationVM(CreCredito CreCredito, DataDeviceVM DataDevice)
        {
            this.NombreCliente = CreCredito.Cliente.NombreCompleto;
            this.NombreCliente = CreCredito.Cliente.NombreCompleto;

            this.Marca = DataDevice.Marca ?? Resource.NA;
            this.Modelo = DataDevice.Modelo ?? Resource.NA;
            this.IMEI = DataDevice.IMEI?? Resource.NA;


            var AmortizacionesActivas = CreCredito.Amortizaciones
                .Where(x=>x.Activo)
                .ToList();

            decimal CapitalPendiente = AmortizacionesActivas.Sum(x => x.SaldoPendienteCapital);
            decimal InteresPendiente = AmortizacionesActivas.Sum(x => x.SaldoPendienteIntereses);
            decimal TotalPendiente = CapitalPendiente + InteresPendiente;
            this.TotalPendiente = TotalPendiente;
            this.CapitalPendiente = CapitalPendiente;
            this.InteresPendiente = InteresPendiente;
        }

        public CreditReactivationVM( ) { }

    }
}