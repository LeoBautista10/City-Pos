using ITNS.ERP.Model.System.enums.Catalogs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Catalog.Retail
{
    public class CellPhoneMinutesVM
    {
        public string Operator { get; set; }
        public string Category { get; set; }
        public string TRXTYPE { get; set; }
        public string TRXSUBTYPE { get; set; }
        public decimal Value { get; set; }
        public decimal Amount { get; set; }
        public string Description { get; set; }
        public int ValidityInDays { get; set; }
        public bool Active { get; set; }
        public bool TAE { get; set; }//SI tae=true, es una recarga, caso contrario es un pago de algun servicio
        public string Sku { get; set; }
        public SupplierTAE? SupplierTAE { get; set; }
        public CellPhoneMinutesVM(Model.CellPhoneMinutes CPM) {
            this.Operator = CPM.Operator;
            this.Category = CPM.Category;
            this.TRXTYPE = CPM.TRXTYPE;
            this.TRXSUBTYPE = CPM.TRXSUBTYPE;
            this.Value = CPM.Value;
            this.Amount = CPM.Amount;
            this.Description = CPM.Description;
            this.ValidityInDays = CPM.ValidityInDays;
            this.Active = CPM.Active;
            this.SupplierTAE = CPM.SupplierTAE;
        }
        public CellPhoneMinutesVM() { }
    }
}