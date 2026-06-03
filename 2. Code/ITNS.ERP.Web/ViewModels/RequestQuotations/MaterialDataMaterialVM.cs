using ITNS.ERP.Model;

namespace ITNS.ERP.Web.ViewModels.RequestQuotations
{
    public class MaterialDataMaterialVM
    {
        public string Material { get; set; }


        public MaterialDataMaterialVM(RequestQuotationMaterialDataMaterial rqmdm)
        {
            this.Material = string.Format("{0}", rqmdm.Material);
        }

        public MaterialDataMaterialVM() { }
    }
}