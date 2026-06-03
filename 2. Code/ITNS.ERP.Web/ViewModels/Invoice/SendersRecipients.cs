using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Invoice
{
    public class SendersRecipients
    {

        public bool IsItSender { get; set; }
        public string Name { get; set; }
        public string RFC { get; set; }
        public int? Distance { get; set; }
        public string Location { get; set; }
        public DateTime? DateEntryExit { get; set; }
        public string Address { get; set; }


        public SendersRecipients()
        {
            //this.IsItSender = IsItSender;
            //this.Name = Name;
            //this.RFC = RFC;
            //this.Distance = Distance;
            //this.Location = Location;
            //this.DateEntryExit = DateEntryExit;
            //this.Address = Address;

        }

        //public SendersRecipients() { }

    }
    
}