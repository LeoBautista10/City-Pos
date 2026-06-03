using ITNS.ERP.Model.Credit;
using ITNS.ERP.Model.Credit.apis.Conekta;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class CreCliente : CommonTableTrackingWithId
    {
        public CreCliente()
        {
            this.Referencias = new HashSet<CreReferencias>();
            this.Comprobantes = new HashSet<CreComprobantes>();
            this.ConsultaBuro = new HashSet<CreConsultaBuro>();
            this.Creditos = new HashSet<CreCredito>();
            this.BuroInternoPersonas = new HashSet<CreBuroInternoPersona>();
            this.BuroInternoCelulares = new HashSet<CreBuroInternoCelular>();
            this.EvaluacionHistorico = new HashSet<CreEvaluacionHistorico>();
            this.SolicitudesCredito = new HashSet<CreSolicitud>();
            this.ApMaterno = string.Empty;
            this.Genero = string.Empty;
        }


        public string Nombre { get; set; }
        public string ApPaterno { get; set; }
        public string ApMaterno { get; set; } = string.Empty;
        public DateTime FechaNacimiento { get; set; }
        public string DirCalle { get; set; }
        public string DirCol { get; set; }
        public string DirCiudad { get; set; }
        public string DirEstado { get; set; }
        public string Email { get; set; }
        public string Telefono { get; set; }
        public string CURP { get; set; }
        public string INE { get; set; }
        public bool Activo { get; set; }


        public string NumeroExterior { get; set; }
        public string NumeroInterior { get; set; }
        public string CalleReferencia { get; set; }
        public string CodigoPostal{ get; set; }

        public decimal? CalificacionBuro { get; set; }
        public DateTime? FechaConsultaBuro { get; set; }

        public decimal? CalifCirculoCredito { get; set; }
        public DateTime? FechaConsultaCirculoCredito { get; set; }

        public decimal? CalifFIS { get; set; }
        public DateTime? FechaConsultaFIS { get; set; }

        // Ponderación

        public int? DinamicoEdadValor { get; set; }
        public string DinamicoOcupacionDescripcion { get; set; }
        public int? DinamicoOcupacionValor { get; set; }
        public string DinamicoNivelEducativoDescripcion { get; set; }
        public int? DinamicoNivelEducativoValor { get; set; }
        public int? DinamicoIngresoSemanalValor { get; set; }
        public int? DinamicoAntiguedadLaboralValor { get; set; }
        public string DinamicoEstadoCivilDescripcion { get; set; }
        public int? DinamicoEstadoCivilValor { get; set; }
        public string DinamicoGeneroDescripcion { get; set; }
        public int? DinamicoGeneroValor { get; set; }
        public int? DinamicoDependientesEconomicosValor { get; set; }
        public string DinamicoTipoViviendaDescripcion { get; set; }
        public int? DinamicoTipoViviendaValor { get; set; }
        public string DinamicoContratoLaboralDescripcion { get; set; }
        public int? DinamicoContratoLaboralValor { get; set; }
        public string DinamicoSegundaIdentificacionDescripcion { get; set; }
        public int? DinamicoSegundaIdentificacionValor { get; set; }

        // TODO
        //public decimal? PonderacionRenovacion { get; set; }
        //public int DiasRetraso { get; set; }

        public string DireccionCompleta {
            get
            {
                return String.Format("{0} {1} {2}, {3} {4}, {5}, {6}", this.DirCalle, this.NumeroExterior, this.NumeroInterior, this.DirCol, this.City?.Name, this.City?.State?.Abbreviated, this.CodigoPostal);
            }
        }

        public string NombreCompleto
        {
            get
            {
                return String.Format("{0} {1} {2}", this.Nombre, this.ApPaterno, string.IsNullOrEmpty(this.ApMaterno) ? string.Empty : this.ApMaterno );
            }
        }

        public decimal? MontoPreAutorizado { get; set; }
        public DateTime? FechaVigenciaPreautorizado { get; set; }

        public string RFC { get; set; }

        public string Genero { get; set; }

        public int CompanyId_FK { get; set; }
        public virtual Company Company { get; set; }

        public int? Cat_CityId_FK { get; set; }
        public virtual City City { get; set; }

        public virtual Cre_ConektaCliente ConektaCliente { get; set; }

        public virtual ICollection<CreReferencias> Referencias { get; set; }
        public virtual ICollection<CreComprobantes> Comprobantes { get; set; }
        public virtual ICollection<CreConsultaBuro> ConsultaBuro { get; set; }
        public virtual ICollection<CreCredito> Creditos { get; set; }
        public virtual ICollection<CreBuroInternoPersona> BuroInternoPersonas { get; set; }
        public virtual ICollection<CreBuroInternoCelular> BuroInternoCelulares { get; set; }
        public virtual ICollection<CreHstoriaConsultaBuro> HistorialBuro { get; set; }
        public virtual ICollection<CreEvaluacionHistorico> EvaluacionHistorico { get; set; }

        public virtual ICollection<CreCliente_MetaMap> CreCliente_MetaMap { get; set; }
        public virtual ICollection<CreCirculoCredito> CirculoCredito { get; set; }

        public virtual ICollection<CreSolicitud> SolicitudesCredito { get; set; }


    }

}
