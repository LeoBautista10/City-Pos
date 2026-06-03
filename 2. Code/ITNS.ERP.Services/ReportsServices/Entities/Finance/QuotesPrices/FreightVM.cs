using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.ReportsServices.Entities.Finance.QuotesPrices
{
   public class FreightVM
    {
        public FreightVM() { }
        public int Id { get; set; }
        public int OCityId_FK { get; set; }
        public string OCity { get; set; }
        public int DCityId_FK { get; set; }
        public string DCity { get; set; }
        public decimal Payment { get; set; }
        public bool Outbound { get; set; }

        public string Modified_Date { get; set; }
        public string Created_Date { get; set; }


        public FreightVM(Freight m)
        {
            this.Outbound = m.Outbound;
            this.Id = m.Id;
            this.DCity = m.Destination.State.Country.Name + " | " + m.Destination.State.Name + " | " + m.Destination.Name;
            this.DCityId_FK = m.DCityId_FK;
            this.OCity = m.Origen.State.Country.Name + " | " + m.Origen.State.Name + " | " + m.Origen.Name;
            this.OCityId_FK = m.OCityId_FK;
            this.Payment = m.Payment;
            this.Modified_Date = m.Modified_Date != null ? m.Modified_Date.Value.ToShortDateString() : "";
            this.Created_Date = m.Created_Date != null ? m.Created_Date.ToShortDateString() : "";

        }
    }
}
