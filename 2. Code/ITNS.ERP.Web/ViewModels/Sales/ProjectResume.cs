using ITNS.ERP.Services.Stamped.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Sales
{
    public class ProjectResume
    {
        public Catalog.CompanyVM _Company { get; set; }
        public string NameProvider { get; set; }
        public string Code { get; set; }
        public string Account { get; set; }
        public string PurchaseOrder { get; set; }
        public string DescriptionProject { get; set; }
        public decimal Import { get; set; }
        public decimal Advance { get; set; }
        public decimal PercentageAadvance { get; set; }
        public decimal AvailableBalance { get; set; }
        public List<ProjectResumeItem> Items { get; set; }
        public string PrefixSale { get; set; }
        public string PrefixInvoice { get; set; }
        
        public ProjectResume(Model.Sale s, decimal IVA)
        {
            this._Company =new Catalog.CompanyVM( s.Company);
            this.NameProvider = s.Company.LegalName;
            this.PurchaseOrder = s.PurchaseOrder;
            this.DescriptionProject = s.ObservationsForCustomer;

            if (s.PickingList.Any())
            {
                List<ProjectResumeItem> lst = new List<ProjectResumeItem>();
                //s.PickingList.Where(a=>a.Invoiced==true)
                
                foreach (var item in s.PickingList )
                    lst.Add(new ProjectResumeItem(item,IVA));

                this.Items = lst;
            }
            this.Import = Tofixed._Tofixed(s.Sale_ProjectConcept.Sum(a => a.Sale_ProjectConceptItem.Sum(b => b.SubTotal)),2);
            this.AvailableBalance = Tofixed._Tofixed(this.Import - this.Items.Sum(a => a.Subtotal),2);
        }

        public ProjectResume() { }
    }
}