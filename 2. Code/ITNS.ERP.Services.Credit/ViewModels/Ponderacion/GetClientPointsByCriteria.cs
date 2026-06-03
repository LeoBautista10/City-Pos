using ITNS.ERP.Model;
using ITNS.ERP.Model.Credit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.Ponderacion
{
    public class GetClientPointsByCriteria
    {
        public CriterioEvaluacionCliente Criterio { get; set; }
        public int CriterioId { get; set; }
        public string CriterioNombre { get; set; }

        public List<ClientPointsVM> Items { get; set; } = new List<ClientPointsVM>();
        public GetClientPointsByCriteria() { }

    }
}
