using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Production.Dtos
{
    public class DocumentWarehouseVM
    {
        public int Folio { get; set; }
        public List<MaterialVM> Materials { get; set; }
        public DocumentWarehouseVM(DocumentWarehouse dw)
        {
            this.Folio = dw.Folio;

            List<MaterialVM> Lst_Materials = new List<MaterialVM>();
            if (dw.PlanningHead.DocumentWarehouse != null)
                foreach (var item in dw.DocumentWarehouseItem)
                    Lst_Materials.Add(new MaterialVM(item));
            this.Materials = Lst_Materials;
        }
        public DocumentWarehouseVM()
        {

        }
    }
}
