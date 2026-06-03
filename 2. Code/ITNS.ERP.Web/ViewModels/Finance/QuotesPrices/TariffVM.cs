using ITNS.ERP.Model;
 

namespace ITNS.ERP.Web.ViewModels.Finance.QuotesPrices
{
    public class TariffVM
    {
        public TariffVM() { }
        public int Id { get; set; }
        public int ClassId_FK { get; set; }
        public string Class { get; set; } 
        public int GroupId_FK { get; set; }
        public string Group { get; set; }
        public decimal Payment { get; set; }

        public string Modified_Date { get; set; }
        public string Created_Date { get; set; }


        public TariffVM(Tariff m) 
        {
            this.Id = m.Id;
            this.Class = m.Class.Name;
            this.ClassId_FK = m.ClassId_FK;
            this.Group = m.Group.Name;
            this.GroupId_FK = m.GroupId_FK;
            this.Payment = m.Payment;
            this.Modified_Date = m.Modified_Date != null ? m.Modified_Date.Value.ToShortDateString():"";
            this.Created_Date = m.Created_Date != null ? m.Created_Date.ToShortDateString() : "";

        }
    }
}