using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Production.Dtos
{

    public class MaterialVM
    {
        public string Code_Article { get; set; }
        public string Name_Article { get; set; }
        public decimal Quantity { get; set; }
        public MaterialVM (DocumentWarehouseItem dti)
        {
            this.Code_Article = dti.Article.Code;
            this.Name_Article = dti.Article.Name;
            this.Quantity = dti.Quantity;
        }
        public MaterialVM()
        {

        }
    }
}
