using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.Credito
{
    public class dtoCapacidadCrediticia
    {
        public decimal califBuroCredito { get; set; }
        public decimal califBuro { get; set; }
        public decimal CalifCirculoCredito { get; set; }
        public decimal CreditoaOtorgar { get; set; }
        public int EvaluacionHistorico_Id { get; set; }
        public List<string> Error { get; set; }
        public TipoScoring TipoScoring { get; set; }

        public dtoCapacidadCrediticia()
        {
            this.Error = new List<string>();
        }


    }
}
