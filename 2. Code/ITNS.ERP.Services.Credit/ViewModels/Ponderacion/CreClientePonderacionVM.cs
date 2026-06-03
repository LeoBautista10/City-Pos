using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.Ponderacion
{
    public class CreClientePonderacionVM
    {
        public int DinamicoEdadValor { get; set; }
        public int DinamicoOcupacionValor { get; set; }
        public int DinamicoNivelEducativoValor { get; set; }
        public int DinamicoIngresoSemanalValor { get; set; }
        public int DinamicoAntiguedadLaboralValor { get; set; }
        public int DinamicoEstadoCivilValor { get; set; }
        public int DinamicoDependientesEconomicosValor { get; set; }
        public int DinamicoGeneroValor { get; set; }

        public int DinamicoTipoViviendaValor { get; set; }
        public int DinamicoContratoLaboralValor { get; set; }
        public int DinamicoSegundaIdentificacionValor { get; set; }
        public CreClientePonderacionVM(CreCliente  Cliente)
        {
            this.DinamicoEdadValor = Cliente.DinamicoEdadValor ?? 0;
            this.DinamicoOcupacionValor = Cliente.DinamicoOcupacionValor ?? 0;
            this.DinamicoNivelEducativoValor = Cliente.DinamicoNivelEducativoValor ?? 0;
            this.DinamicoIngresoSemanalValor = Cliente.DinamicoIngresoSemanalValor ?? 0;
            this.DinamicoAntiguedadLaboralValor = Cliente.DinamicoAntiguedadLaboralValor ?? 0;
            this.DinamicoEstadoCivilValor = Cliente.DinamicoEstadoCivilValor ?? 0;
            this.DinamicoDependientesEconomicosValor = Cliente.DinamicoDependientesEconomicosValor ?? 0;
            this.DinamicoTipoViviendaValor = Cliente.DinamicoTipoViviendaValor ?? 0;
            this.DinamicoContratoLaboralValor = Cliente.DinamicoContratoLaboralValor ?? 0;
            this.DinamicoSegundaIdentificacionValor = Cliente.DinamicoSegundaIdentificacionValor ?? 0;
            this.DinamicoGeneroValor = Cliente.DinamicoGeneroValor ?? 0;
        }
    }
}
