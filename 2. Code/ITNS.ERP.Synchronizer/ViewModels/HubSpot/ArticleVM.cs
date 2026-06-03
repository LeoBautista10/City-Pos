using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Synchronizer.ViewModels.HubSpot
{
   public class ArticleVM
    {
        public string codigo { get; set; }
        public string Nombre { get; set; }
        public string Marca { get; set; }
        public string Clase { get; set; }
        public string Grupo { get; set; }
        public string Subgrupo { get; set; }
        public ArticleVM() { }
        public ArticleVM(Article a)
        {
            this.codigo = a.Code;
            this.Nombre = a.Name;
            this.Marca = a.Brand == null ? "NA" : a.Brand;
            this.Clase = a.Class.Code == null ? "NA" : string.Format("{0} | {1}", a.Class.Code, a.Class.Name);
            this.Grupo = a.SubGroup.Group.Code == null ? "NA" : string.Format("{0} | {1}", a.SubGroup.Group.Code, a.SubGroup.Group.Name);
            this.Subgrupo = a.SubGroup.Code == null ? "NA" : string.Format("{0} | {1}", a.SubGroup.Code, a.SubGroup.Name);

        }
    }
}
