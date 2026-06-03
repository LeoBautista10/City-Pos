using ITNS.ERP.Model;

namespace ITNS.ERP.Web.ViewModels.Sales
{
    public class SaleProjectConceptVM
    {
        public int Id { get; set; }
        public int Index { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }


        public SaleProjectConceptVM(Sale_ProjectConcept spc)
        {
            this.Id = spc.Id;
            this.Index = spc.Index;
            this.Name = spc.Name;
            this.Description = spc.Description;
        }

        public SaleProjectConceptVM() { }
    }
}