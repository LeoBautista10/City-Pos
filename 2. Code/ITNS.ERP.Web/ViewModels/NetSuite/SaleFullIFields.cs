
using ITNS.ERP.Web.ViewModels.Sale.Sync_SellerCenters;
using ITNS.ERP.Web.ViewModels.Sales;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.NetSuite
{
    public class SaleFullIFields : SaleVM
    {
        public int? CompanyId { get; set; }
        public int? WHS_WarehouseId { get; set; }
        public int? CustomerId { get; set; }
        public int? CustumerShiptoId { get; set; }
        public string PurchaseOrderCustomer { get; set; }  
        public bool ZeroRate { get; set; }
        public List<SaleItemFullFields> ItemsFull { get; set; }
        public  Sale_Invoice_ToVM Sale_Invoice_To { get; set; }
        public Sale_Ship_ToVM Sale_Ship_ToVM { get; set; }
        public SaleFullIFields(SaleVM s)  {
            this.CompanyRFC = s.CompanyRFC;
            this.CustomerRFC = s.CustomerRFC; 
            this.CommitmentDate = s.CommitmentDate;
            this.Observations = s.Observations;
            List<SaleItemFullFields> lst = new List<SaleItemFullFields>();
            foreach (var item in s.SaleItemVM)
                lst.Add(new SaleItemFullFields(item));
            this.ItemsFull = lst;   
    }
        public SaleFullIFields() {
            this.Sale_Invoice_To = new Sale_Invoice_ToVM();
            this.Sale_Ship_ToVM = new Sale_Ship_ToVM();
        }
    }
}