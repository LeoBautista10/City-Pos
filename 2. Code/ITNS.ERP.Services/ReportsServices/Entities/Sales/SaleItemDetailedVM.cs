using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.ReportsServices.Entities.Sales
{
    public class SaleItemDetailedVM
    {
        public string StatusSale { get; set; }
        public string FolioNomenclatura { get;  set; }
        public string PursherOrderFolio { get; set; }
        public string WarehouseName { get; set; }
        public string PurchaseOrder { get; set; }
        public string Comments { get; set; }
        public string Custummer { get; set; }
        public string Seller { get; set; }
        public DateTime? DateOrder { get; set; }
        public DateTime? RequiredDate { get; set; }
        public string Code { get; set; }
        public string ArticleName { get; set; }

        public string Type { get; set; }
        public string Class { get; set; }
        public string Group { get; set; }
        public string Subgroup { get; set; }
        public string Brand { get; set; }

        public string UnitOfMeasure { get; set; }
        public decimal? Amount { get; set; }
        public decimal? QuantityPickingList { get; set; }
        public decimal? PendingAmount { get; set; }

        public string Currency { get; set; }
        public decimal? UnitPrice { get; set; }
        public decimal? SubTotal { get; set; }
        public decimal? SubTotal_MXN { get; set; }

        public string ShipToName { get; set; }
        public string ShipToStreet { get; set; }
        public string ShipToReferenceStreet { get; set; }
        public string ShipToAddress { get; set; }
        public string ShipToColony { get; set; }
        public string ShipToPostalCode { get; set; }
        public string ShipToCity { get; set; }
        public string ShipToState { get; set; }
        public string ShipToCountry { get; set; }
        public string ShipToPhones { get; set; }

        public string InvoiceToName { get; set; }
        public string InvoiceToRFC { get; set; }
        public string InvoiceToTaxRegimen { get; set; }
        public string InvoiceToWayToPay { get; set; }
        public string InvoiceToPaymentMethod { get; set; }
        public string InvoiceToUseCfdi { get; set; }
        public string InvoiceToStreet { get; set; }
        public string InvoiceToAddress { get; set; }
        public string InvoiceToColony { get; set; }
        public string InvoiceToPostalCode { get; set; }
        public string InvoiceToCity { get; set; }
        public string InvoiceToState { get; set; }
        public string InvoiceToCountry { get; set; }
        public string InvoiceToPhone { get; set; }

        public SaleItemDetailedVM() { }
    }
}
