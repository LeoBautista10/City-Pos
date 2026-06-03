using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.ViewModels.ProviderP
{
    public class PedimentAdministrationVM
    {
        public int Id { get; set; }
        public string Pedimento { get; set; }
        public bool Used { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime? DateFinish { get; set; }
        public string Provider { get; set; }
        public decimal Quantity { get; set; }
        public List<SelectListItem> ReceptionDate { get; set; }
        public List<SelectListItem> InvoiceFileName { get; set; }

        public bool FromPortalP { get; set; }
        public string FromPortalP_URL { get; set; }
        public PedimentAdministrationVM(Model.PPInvoice i, string URL) 
        {
            this.Id = i.Id;
            this.Pedimento = i.InvoiceFolio;
            this.Used = i.UsedPediment==true;
            this.DateFinish = i.DateFinish;
            this.CreateDate = i.Created_Date;
            this.Provider = string.Format("{0} | {1}", i.Provider.Code, i.Provider.Name);
            this.Quantity = i.Tax_Amount * i.Rate;
            this.InvoiceFileName = i.PPInvoiceFile.Select(s => new SelectListItem { Value = s.Id + "", Text = s.Name }).ToList(); 
            this.ReceptionDate = new List<SelectListItem>();
            foreach (var T in i.Receptions.Where(w => w.Cancel !=true))
            {
                ReceptionDate.Add(new SelectListItem
                {
                    Value = T.Id + "",
                    Text = string.Format("{0}{1} - {2}  ", i.Company.CompanyStartFolio.PrefixReception, T.Folio.ToString("00"), T.Created_Date.ToShortDateString())
                });
            }
            this.FromPortalP = i.FromPortalP; 
            if (this.FromPortalP)
            {
                this.FromPortalP_URL = URL + i.ProviderRFC + "/";
            }
        }
        public PedimentAdministrationVM() { }
    }
}