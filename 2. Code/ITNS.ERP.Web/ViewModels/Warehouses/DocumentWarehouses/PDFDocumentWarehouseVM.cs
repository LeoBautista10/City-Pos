using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Purchases.Requisitions;
using ITNS.ERP.Web.ViewModels.Catalog;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace ITNS.ERP.Web.ViewModels.Warehouses.DocumentWarehouses
{
    public class PDFDocumentWarehouseVM
    {
        public string PrefixFolio { get; set; }
        public string User { get; set; }
        public DateTime CreatedDocumentDate { get; set; }
        public string Location_DocumentWarehouse { get; set; }
        public string Department_DocumentWarehouse { get; set; }
        public string Warehouse { get; set; }
        public string Observations { get; set; }
        public string Maintenance { get; set; }
        public string Machine { get; set; }
        public int? MaintenanceId { get; set; }
        public List<PDFDocumentWarehouseItemVM> Items { get; set; }
        public CompanyVM _Company { get; set; }

        public PDFDocumentWarehouseVM(Model.DocumentWarehouse dw, string PrefixDocumentWarehouse)
        {
            this._Company = new CompanyVM(dw.Company);
            this.PrefixFolio = string.Format("{1}{0}", dw.Folio, PrefixDocumentWarehouse);
            this.User = dw.User.FullName;
            this.CreatedDocumentDate = dw.Created_Date;
            this.Location_DocumentWarehouse = string.Format("{0} | {1}", dw.Location.Code, dw.Location.Name);
            this.Department_DocumentWarehouse = string.Format("{0} | {1}", dw.Department.Code, dw.Department.Name);
            this.Warehouse = string.Format("{0} | {1}", dw.Warehouse.Code, dw.Warehouse.Name);
            this.Observations = dw.Observations;

            List<PDFDocumentWarehouseItemVM> Item = new List<PDFDocumentWarehouseItemVM>();

            foreach (var item in dw.DocumentWarehouseItem)
                Item.Add(new PDFDocumentWarehouseItemVM(item));

            this.Items = Item;
            this.MaintenanceId = dw.MA_MaintenanceId_FK;
            if (dw.MA_MaintenanceId_FK != null)
            {
               
                this.Maintenance = string.Format("{0}{1}"
                    , dw.Maintenance.Company.CompanyStartFolio.PrefixMaintenance
                    , dw.Maintenance.Folio
                    );

                this.Machine = dw.Maintenance.Machine.Name;
            }

        }

        public PDFDocumentWarehouseVM() { }
    }
}