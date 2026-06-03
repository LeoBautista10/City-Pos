using ITNS.ERP.Web.ViewModels.Service.Folios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Service.Reports
{
    public class BreathalyserGralLogVM 
    {
        public string Costumer { get; set; }
        public string Folio { get; set; }
        public DateTime CreatedDate { get; set; }

        public List<Folios_LogBreathalyserVM> Lst_LogBreathalyser { get; set; }

        public BreathalyserGralLogVM(Model.Folios f) {
            this.Folio = string.Format("{0}{1}", f.Company.CompanyStartFolio.PrefixHelpDesk, f.Folio);
            this.Costumer = string.Format("{0} | {1}", f.Customer.Code, f.Customer.Name);
            this.CreatedDate = f.Created_Date;

            var log = new List<Folios_LogBreathalyserVM>();
            

        }
        public BreathalyserGralLogVM() { }
    }

    
}