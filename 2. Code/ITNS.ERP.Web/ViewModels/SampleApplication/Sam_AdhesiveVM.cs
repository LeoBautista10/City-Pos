using ITNS.ERP.Model;

namespace ITNS.ERP.Web.ViewModels.SampleApplication
{
    public class Sam_AdhesiveVM
    {
        public int AdhesiveTypeId { get; set; }
        public string AdhesiveType { get; set; }
        public string BatchOfAdhesive { get; set; }
        public decimal? ConsumedAmount { get; set; }

        public Sam_AdhesiveVM(SampleApplicationAdhesive saa)
        {
            this.AdhesiveTypeId = saa.AdhesiveTypesId_FK;
            this.AdhesiveType = string.Format("{0}|{1}", saa.AdhesiveType.Code, saa.AdhesiveType.Name);
            this.BatchOfAdhesive = saa.BatchOfAdhesive;
            this.ConsumedAmount = saa.ConsumedAmount;
        }

        public Sam_AdhesiveVM() { }
    }
}