using ITNS.ERP.Model;
using ITNS.ERP.Model.Credit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Credit
{
    public class CreConvenioeInversionistaVM
    {
        public int Id { get; set; }
        public string NombreInversionista { get; set; }
        public string Capital { get; set; }
        public string Participacion { get; set; }
        public int ConvenioId { get; set; }
        public bool Active { get; set; }
        public string NombreConvenio { get; set; }
        public string CapitalTotalConvenio { get; set; }
        public string CapitalDisponibleConvenio { get; set; }
        public string CapitalConvenioFraude { get; set; }
        public string CapitalConvenioEnCreditos { get; set; }
        public string MontoMaximoDisponibleRetirar { get; set; }


        public CreConvenioeInversionistaVM(CreInversionistaEnConvenio CreConvenio, int ConvenioId)
        {
            decimal MontoMaximoDisponibleRetirar = CreConvenio.Cre_Convenio.CapitalDisponibleConvenio.Value * (CreConvenio.PorcentajeParticipacion / 100);

            this.Id = CreConvenio.Id;
            this.NombreInversionista = CreConvenio.Cre_Inversionista.Name;
            this.Capital = CreConvenio.CapitalInversionista.ToString("C");
            this.Participacion = $"{CreConvenio.PorcentajeParticipacion} %";
            this.ConvenioId = ConvenioId;
            this.NombreConvenio = CreConvenio.Cre_Convenio.Name;
            this.Active = Active;
            this.CapitalTotalConvenio = CreConvenio?.Cre_Convenio?.CapitalTotalConvenio?.ToString("C") ?? "$0.00";
            this.CapitalDisponibleConvenio = CreConvenio?.Cre_Convenio?.CapitalDisponibleConvenio?.ToString("C") ?? "$0.00";
            this.CapitalConvenioFraude = CreConvenio?.Cre_Convenio?.CapitalConvenioFraude?.ToString("C") ?? "$0.00";
            this.CapitalConvenioEnCreditos = CreConvenio?.Cre_Convenio?.CapitalConvenioEnCreditos?.ToString("C") ?? "$0.00";
            this.MontoMaximoDisponibleRetirar = MontoMaximoDisponibleRetirar.ToString("C")??"$0.00";

        }

        public CreConvenioeInversionistaVM() { }
    }

    public class CreConvenioeInversionistaUpdateVM
    {
        public int Id { get; set; }
        public decimal Capital { get; set; }
        public string Descripcion { get; set; }

        public CreConvenioeInversionistaUpdateVM(CreInversionistaEnConvenio CreConvenioInversionista)
        {
            this.Id = CreConvenioInversionista.Id;
            this.Capital = CreConvenioInversionista.CapitalInversionista;
        }

        public CreConvenioeInversionistaUpdateVM(){ }
    }
}