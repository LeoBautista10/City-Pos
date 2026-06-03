using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.ReportsServices.Entities.Finance.QuotesPrices
{
   public class ImportVM
    {

        public ImportVM() { }
        public int Id { get; set; }
        public int CityId_FK { get; set; }
        public string City { get; set; }
        public int GroupId_FK { get; set; }
        public string Group { get; set; }
        public decimal Payment { get; set; }

        public string Modified_Date { get; set; }
        public string Created_Date { get; set; }


        public ImportVM(Import m)
        {
            this.Id = m.Id;
            this.City = m.City.State.Country.Name + " | " + m.City.State.Name + " | " + m.City.Name;
            this.CityId_FK = m.CityId_FK;
            this.Group = m.Group.Name;
            this.GroupId_FK = m.GroupId_FK;
            this.Payment = m.Payment;
            this.Modified_Date = m.Modified_Date != null ? m.Modified_Date.Value.ToShortDateString() : "";
            this.Created_Date = m.Created_Date != null ? m.Created_Date.ToShortDateString() : "";

        }
    }
}
