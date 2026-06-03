using ITNS.ERP.Model;

namespace ITNS.ERP.Web.ViewModels.Finance
{
    public class CXCItemVM
    {
        public string Article { get; set; }
        public decimal Amount { get; set; }
        public string UM { get; set; }
        public decimal AmountMoneyUSD { get; set; }
        public decimal AmountMoneyMNX { get; set; }
        public decimal UnitValue { get; set; }
        public decimal AmounDefault { get; set; }


        //public CXCItemVM(InvoiceItem items, decimal IVA, decimal USD, decimal MNX, string FolioSale)
        //{

        //    //this.UM = items.SaleItem.UnitOfMeasure.Code;
        //    //this.Amount = items.Quantity;
        //    //this.UnitValue = decimal.Parse(string.Format("{0:0.000}", ((items.SaleItem.UnitPrice* items.SaleItem.Sale.ExchangeRate) / items.Invoice.ExchangeRate)));
        //    //this.AmountMoneyMNX = (items.SaleItem.UnitPrice * this.Amount);
        //    //if (!items.SaleItem.Sale.Customer.Foreign)
        //    //    AmountMoneyMNX = (AmountMoneyMNX * IVA) / 100;

            
        //}
    }
}