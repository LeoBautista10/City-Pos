using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Api.Controllers.Orders.OrderPerItem
{
    public class SaleItemVM
    {
        public string OVFolio { get; set; }
        public string Article { get; set; }
        public string CurrencyCode { get; set; }
        public decimal? Amount { get; set; }
        public decimal? UnitPrice { get; set; }
        public DateTime? ETA { get; set; }
        public string Container { get; set; }
        public decimal? SubTotal { get; set; }


        public SaleItemVM(
              Article A
            , decimal EquivalenteConversion
            , decimal UltimoCosto
            , decimal ValorMoneda
            , decimal ValorMonedaConvertir
            , bool vendido
            , decimal CantidadVendida
            , decimal UMVendida
            )
        {
            string LastCostSTring = "";
            if (vendido)
            {
                decimal valor = (CantidadVendida * EquivalenteConversion);
           

            }
            else
                LastCostSTring = "0";

        }
        public SaleItemVM(SaleItem cr)
        {
            this.OVFolio = string.Format("{0}{1}", cr.Sale.Company.CompanyStartFolio.PrefixSale, cr.Sale.Folio); 
            this.Article = String.Format("{0} | {1}", cr.Article.Code, cr.Article.Name);
            var logistic = cr.Sale.PurchaseOrder_Ref?.Logistic?.FirstOrDefault();
            if (logistic != null)
            {
                this.ETA = logistic.ETA;
                this.Container = logistic.Container;
            }
            this.Amount = cr.Quantity;
            this.UnitPrice = cr.UnitPrice;
            this.SubTotal = cr.Quantity * cr.UnitPrice;
            this.CurrencyCode = cr.Sale.Currency.Code;

        }

      


        public SaleItemVM() { }





    }
}