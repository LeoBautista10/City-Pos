using ITNS.ERP.Model;
using ITNS.ERP.Model.Credit;
using ITNS.ERP.Web.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Credit
{
    public class CreConvenioComisionConfigVM
    {
        public int Id { get; set; }
        public int ConvenioId { get; set; }
        public int SocioId { get; set; }

        public string TipoOperacion { get; set; }
        public string TipoEvento { get; set; }
        public string Descripcion { get; set; }
        public string TipoMonto { get; set; }
        public string Monto { get; set; }
        public bool Activo { get; set; }
        public CreConvenioComisionConfigVM(CreConvenioComisionConfig ConvenioComision)
        {
            this.Id = ConvenioComision.Id;
            this.ConvenioId = ConvenioComision.Cre_ConvenioId_FK;
            this.TipoOperacion = Utilities.GetDisplayName(ConvenioComision.TipoOperacion);
            this.TipoEvento = Utilities.GetDisplayName(ConvenioComision.TipoEvento);
            this.Descripcion = ConvenioComision.Descripcion;
            this.TipoMonto = Utilities.GetDisplayName(ConvenioComision.TipoMonto);
            this.Monto = ConvenioComision.Monto.ToString();
            this.Activo = ConvenioComision.Activo;
        }
        public CreConvenioComisionConfigVM() { }
    }
    public class CreConvenioComisionConfigCreateVM
    {
        public int Id { get; set; }
        public int ConvenioId { get; set; }
        public int SocioId { get; set; }

        public string NombreConvenio { get; set; }
        public string NombreSocio{ get; set; }

        public TipoOperacionConvenioComisiones TipoOperacion { get; set; }
        public TipoEventoConvenioComisiones TipoEvento { get; set; }
        public string Descripcion { get; set; }
        public TipoMontoConvenioComisiones TipoMonto { get; set; }
        public decimal Monto { get; set; }
        public bool Activo { get; set; }
    }

}