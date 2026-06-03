using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Synchronizer.Reports.ViewModels.ModelHotspot
{
    public class ArticlePVM
    {
        public string codigo { get; set; }
        public decimal Cantidad { get; set; }
        public ArticlePVM() { }
        public ArticlePVM(Article a)
        {
            this.codigo = a.Code;
            this.Cantidad = a.AverageCost;

        }
    }
}
