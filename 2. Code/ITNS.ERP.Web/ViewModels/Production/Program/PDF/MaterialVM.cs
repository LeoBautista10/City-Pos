using ITNS.ERP.Model;

namespace ITNS.ERP.Web.ViewModels.Production.Program.PDF
{
    public class MaterialVM
    {
        public string Material { get; set; }
        public decimal Quantity { get; set; }


        public MaterialVM(PlanningMaterial pm)
        {
            this.Material = string.Format("{0} | {1} | {2}"
                ,pm.Article.Code
                ,pm.Article.Name
                ,pm.Article.UnitOfMeasure.Code
                );
            this.Quantity = pm.QtyPize;
        }

        public MaterialVM() { }
    }
}