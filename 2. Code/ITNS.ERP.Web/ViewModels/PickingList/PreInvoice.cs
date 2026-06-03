using ITNS.ERP.Services.Stamped.Utilities;
using ITNS.ERP.Web.ViewModels.Catalog;
using ITNS.ERP.Web.ViewModels.Sales;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.PickingList
{
    public class PreInvoice
    {
        
        public string FolioSale { get; set; }
        public string Folio { get; set; }
        public string Provider { get; set; }
        public string ProviderN { get; set; }
        public string DescriptionContract { get; set; }
        public string Account { get; set; }
        public string PurchaseOrder { get; set; }
        public string PaymentConditions { get; set; }
        public decimal ContractAmount { get; set; }
        public List<SaleProjectVM> LST_SaleProjectVM { get; set; }
        public CompanyVM _Company { get; set; }
        public string NamePincking { get; set; }
        public decimal? SubtotalContract { get; set; }
        public decimal? SubtotalImport { get; set; }
        public decimal? SubtotalAcumlated { get; set; }
        public string ProjectSale_Terms { get; set; }


        public PreInvoice(Model.PickingList p, string PrefixPil, string PrefixSale)
        {
            this.NamePincking = p.PickingListItem.FirstOrDefault().InvoiceText;
            this.Folio = string.Format("{0}{1}",PrefixPil, p.Folio);
            this.FolioSale= string.Format("{0}{1}", PrefixSale, p.Sale.Folio);
            this._Company =new CompanyVM( p.Sale.Company);
            this.Provider = p.Sale.Company.LegalName;
            this.PurchaseOrder = p.Sale.PurchaseOrder;

            this.ProjectSale_Terms = p.ProjectSale_Terms;




            if (p.PickingListItem_ProjectGroupItem != null)
            {
                List<SaleProjectVM> Lst_Gruop = new List<SaleProjectVM>();

                foreach (var item in p.PickingListItem_ProjectGroupItem.OrderBy(a => a.Sale_ProjectGroupItem.Index))
                {
                    
                    int Index = item.Sale_ProjectGroupItem.Sale_ProjectGroup.Index;
                    if (!Lst_Gruop.Any(a => a.Index == Index))
                    {
                        var lt = p.PickingListItem_ProjectGroupItem.Where(a => a.Sale_ProjectGroupItem.Sale_ProjectGroup.Index == Index);
                        Lst_Gruop.Add(new SaleProjectVM(
                                                               Index,
                                                               item.Sale_ProjectGroupItem.Sale_ProjectGroup.Name,
                                                               item.Sale_ProjectGroupItem.Sale_ProjectGroup.Description,
                                                               lt
                                                               )
                                           );
                    }
                }

                this.LST_SaleProjectVM = Lst_Gruop;
                this.SubtotalContract = Tofixed._Tofixed(Lst_Gruop.Sum(a => a.Item.Sum(b => b.ImportContract)).Value,2);
                this.SubtotalImport= Tofixed._Tofixed(Lst_Gruop.Sum(a => a.Item.Sum(b => b.SubtotalPicking)).Value,2);
                this.SubtotalAcumlated =Tofixed._Tofixed(Lst_Gruop.Sum(a => a.Item.Sum(b => b.ImportAccumulated)).Value ,2);
            }
        }
        public PreInvoice()
        {
        }
    }
}