using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.ReportsServices.Entities.Kpi
{
    public class KPI_SaleDetail
    {


        public string Invoice { get; set; }
        public DateTime DateInvoice { get; set; }
        public string Order { get; set; }
        public DateTime? SaleItemRequiredDate { get; set; }
        public string Seller { get; set; }
        public string SellerImagen { get; set; }
        public int SellerId { get; set; }
        public int CustomerId { get; set; }
        public string Customer { get; set; }
        public string ShipTo { get; set; }
        public string Code { get; set; }
        public int ArticleId { get; set; }
        public string Article { get; set; }
        public string UM { get; set; }
        public string CodeProd { get; set; }
        public string Brand { get; set; }
        public string Group { get; set; }
        public string SubGroup { get; set; }
        public string Class { get; set; }
        public string Buyer { get; set; }
        public string WarehouseSale { get; set; }
        public string Provider { get; set; }
        public decimal Amount { get; set; }
        public string Currency { get; set; }
        public decimal ExchangeRate { get; set; }
        public decimal PU { get; set; }
        public decimal PU_MXN { get; set; }
        public decimal Subtotal { get; set; }
        public decimal Subtotal_MX { get; set; }
        public decimal Subtotal_USD { get; set; }
        public decimal IVA { get; set; }
        public decimal IVA_MX { get; set; }
        public decimal Total { get; set; }
        public decimal ToPay { get; set; }
        public decimal UnitCost { get; set; }
        public decimal? Utility { get; set; }
        public decimal? UtilityPercentage { get; set; }
        public int TypeInvoiceId { get; set; }
        public decimal SpecificCost { get; set; }

        public int SaleId { get; set; }
        public int InvoiceId { get; set; }
        public int? TypeOperarion { get; set; }

        public decimal MXN_TotalCost { get; set; }
        public decimal Utility_NetSalesProduct { get; set; }
        public decimal UtilityPercentage_NetSalesProduct { get; set; }
        public decimal TotalUtility_ReportForCustomer { get; set; }
        public decimal UtilityPercentage_ReportForCustomer { get; set; }

        /*
            Factura=1,
            NC_Finaciera = 2,
            NC_Devolucion = 3,
            Anticipio = 4,
            Servicio  = 5,
        */

        public decimal? Real_UnitCost_GIF { get; set; }
        public decimal? Real_UnitCost_Material { get; set; }
        public decimal? Real_UnitCost_MO { get; set; }
        public decimal? CostReal { get; set; }
        public decimal? CostTotalStandar { get; set; }
        public decimal? CostFinal { get; set; }


        public decimal? Real_UnitCost { get; set; }
        public decimal? Standar_Total_Material { get; set; }
        public decimal? Standar_Total_MO { get; set; }
        public decimal? Standar_Total_GIF { get; set; }
        public decimal? Standar_Total { get; set; }
        public decimal? Real_Total_Material { get; set; }
        public decimal? Real_Total_MO { get; set; }
        public decimal? Real_Total_GIF { get; set; }
        public decimal? Real_Total { get; set; }
        public decimal? Quantity { get; set; }
        public decimal AverageCostSale { get; set; }
        public decimal CostSaleAverage { get; set; }

        public string FolioPO { get; set; }
        public int Id_PO { get; set; }
        public List<string> FolioInvoiceProvider { get; set; }
        public decimal FollioInvoiceTotalP { get; set; }
        public decimal Direct_POR { get; set; }
        public string Comments { get; set; }
        // public List<InvoiceReportItemLotVM> Lts_Lots { get; set; }
        //public List<NC_InvoiceAP> Lst_NC_InvociceAP { get; set; }
        public List<CommitionItemVM> Margen { get; set; }
        public bool NewClient { get; set; }

    

        public KPI_SaleDetail()
        {

        }

    }
}
