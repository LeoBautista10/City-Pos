using ITNS.ERP.Model;
using System;
using System.Collections.Generic;

namespace ITNS.ERP.Web.ViewModels
{
    public class Folios_SparePartsVM
    {
        public int? Id { get; set; }
        public int? FolioId { get; set; }
        public int? SO_Id { get; set; }
        public string Prefix { get; set; }
        public string Warehouse { get; set; }
        public Folios_SparePartsVM() { }
        public Folios_SparePartsVM(Folios_SpareParts fs)
        {
            this.Id = fs.Id;
            this.FolioId = fs.FolioId_Fk;
            this.SO_Id = fs.SaleOrderId_FK;
            this.Prefix= string.Format("{0}{1}", fs.Sale.Company.CompanyStartFolio.PrefixSale, fs.Sale.Folio);
            this.Warehouse= string.Format("{0} | {1}", fs.Sale.Warehouse.Code, fs.Sale.Warehouse.Name);
        }
    }
}