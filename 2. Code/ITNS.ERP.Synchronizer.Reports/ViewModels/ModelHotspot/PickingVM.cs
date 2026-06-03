using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Synchronizer.Reports.ViewModels.ModelHotspot
{
    class PickingVM
    {
        public string Estatus { get; set; }
        public string FolioPickingList { get; set; }
        public DateTime FechaPicking { get; set; }
        public string Venta { get; set; }
        public string Factura { get; set; }
        public List<PickingListItemVM> ListaPicking { get; set; }

        public PickingVM() { }

        public PickingVM(PickingList s, bool Store)
        {
            this.Estatus = s.Sale_Status.Name;
            //switch (s.SA_StatusId_FK)
            //{
            //    case 100:
            //    this.Estatus = Resource.Created;
            //    break;
            //    case 110:
            //        if (s.Invoiced==true)
            //        {
            //            if (s.Sys_TypeSaleId_FK == 4)
            //            {
            //                if (l.ExitInventoryManual== true)
            //                {
            //                    this.Estatus = Resource.Invoiced+ " "+ Resource.Manual;
            //                }
            //                else
            //                {
            //                    this.Estatus = Resource.Invoiced;
            //                }
            //            }
            //            else
            //            {
            //                switch (s.Sys_TypeSaleId_FK)
            //                {
            //                    case 1:
            //                        this.Estatus = Resource.Assorted;
            //                        break;
            //                    case 2:
            //                        this.Estatus = Resource.Authorized;
            //                        break;
            //                }
            //                this.Estatus = Resource.PendingInvoice;
            //            }
            //        }

            //   break;
            //    case 120:
            //        this.Estatus = Resource.Rejected;
            //        break;
            //    case 130:
            //        this.Estatus = Resource.Cancelled;
            //        break;
            //};
            this.FolioPickingList = string.Format("{0}{1}", s.Sale.Company.CompanyStartFolio.PrefixPickingList, s.Folio);
            this.FechaPicking = s.Created_Date;

            this.Venta = string.Format("{0}{1}", s.Sale.Company.CompanyStartFolio.PrefixSale, s.Sale.Folio);
            //this.Factura = string.Format("{0}",s.Folio);
            //this.Factura = 
            var cont = s.PickingListItem.Select(a => a.CFDI_InvoiceItem.Select(b => b.Invoice.Folio).FirstOrDefault()).FirstOrDefault();

            if (cont == 0)
            {
                this.Factura = null;
            }
            else
            {

                this.Factura = string.Format("{0}{1}", s.Sale.Company.CompanyStartFolio.PrefixInvoice, s.PickingListItem.Select(a => a.CFDI_InvoiceItem.Select(b => b.Invoice.Folio).FirstOrDefault()).FirstOrDefault());
                
            }
            List<PickingListItemVM> Items = new List<PickingListItemVM>();

            if (s.PickingListItem != null)
            {
                if (!Store)
                {
                    foreach (var item in s.PickingListItem)
                        Items.Add(new PickingListItemVM(item));
                    this.ListaPicking = Items;
                }
                else
                {
                    foreach (var item in s.PickingListItem)
                        Items.Add(new PickingListItemVM(item, ""));
                    this.ListaPicking = Items;
                }
            }

        }

    }
}
