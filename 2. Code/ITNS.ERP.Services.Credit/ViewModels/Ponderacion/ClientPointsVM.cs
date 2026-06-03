using ITNS.ERP.Model;
using ITNS.ERP.Model.Credit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.Ponderacion
{
    public class ClientPointsVM
    {
        public int Id { get; set; }
        public string Valor { get; set; }

        public ClientPointsVM(Cre_DinamicoPuntosCliente PuntosCliente)
        {
            this.Id = PuntosCliente.Id;
            this.Valor = PuntosCliente.Valor;
        }
    }

    public class ClientPointsCalculateVM
    {
        public string Valor { get; set; }
        public int? Puntos { get; set; }
        public CriterioEvaluacionCliente TipoCriterio { get; set; }
        public decimal? Ponderacion { get; set; }

        public decimal? PuntosPonderados { get; set; }
        public ClientPointsCalculateVM() { }

        public ClientPointsCalculateVM(Cre_DinamicoPuntosCliente PuntosCliente)
        {
            this.Valor = PuntosCliente.Valor;
            this.Puntos = PuntosCliente.Puntos;
            this.TipoCriterio = PuntosCliente.Cre_PonderacionCliente.Tipo;
            this.Ponderacion = PuntosCliente.Cre_PonderacionCliente.Ponderacion;
            this.PuntosPonderados = Puntos * (Ponderacion / 100m);

        }
    }
    public class ClientPointsResultVM
    {
        public List<ClientPointsCalculateVM> ClientPoints { get; set; } = new List<ClientPointsCalculateVM>();
        public decimal TotalPuntosPonderadosCriterios => ClientPoints.Sum(x => x.PuntosPonderados ?? 0);
        public decimal PonderacionCliente { get; set; }

        public decimal TotalPuntosPonderados { get; set; }

        public void FillMissingCriterios()
        {
            var criteriosObligatorios = Enum.GetValues(typeof(CriterioEvaluacionCliente))
                                            .Cast<CriterioEvaluacionCliente>();

            foreach (var tipo in criteriosObligatorios)
            {
                if (!ClientPoints.Any(x => x.TipoCriterio == tipo))
                {
                    ClientPoints.Add(new ClientPointsCalculateVM
                    {
                        Valor = null,
                        Puntos = 0,
                        TipoCriterio = tipo,
                        Ponderacion = 0,
                        PuntosPonderados = 0
                    });
                }
            }
        }


    }


}

