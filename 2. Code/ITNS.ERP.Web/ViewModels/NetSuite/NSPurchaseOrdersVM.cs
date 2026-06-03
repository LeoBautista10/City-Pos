using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.NetSuite
{
    public class NSPurchaseOrdersVM
    {
        public NSPurchaseOrdersVM() { rows = new List<PurchaseOrdersVM>(); }
        public List<PurchaseOrdersVM> rows { get; set; }

        public string next_page { get; set; }
        public bool last_page { get; set; }
        public int rows_retrieved { get; set; }
    }
    public class PurchaseOrdersVM
    {
        public PurchaseOrdersVM() { } 
        public string incoterm_name { get; set; }
        public decimal custbody_print_subtotal { get; set; }
        public string terms_name { get; set; }
        public string department_name { get; set; }
        public string custbodyrfc { get; set; }
        public decimal custbody_print_total { get; set; }
        public string status { get; set; }
        public int tranid { get; set; }
        public int internalid { get; set; }
        public string currency_name { get; set; }
        public string memo { get; set; }
        public decimal exchangerate { get; set; }
        public decimal total { get; set; }
        public string location_name { get; set; }
        public DateTime createddate { get; set; }
        public string entity_name { get; set; }
        public string custbody157_internalid { get; set; }
        public string custbody157_name { get; set; }
        public string entity_internalid { get; set; }
    }
     
    public class NSPurchaseOrdersItemVM
    {
        public NSPurchaseOrdersItemVM() { rows = new List<PurchaseOrdersItemVM>(); }
        public List<PurchaseOrdersItemVM> rows { get; set; }

        public string next_page { get; set; }
        public bool last_page { get; set; }
        public int rows_retrieved { get; set; }
    }
    public class PurchaseOrdersItemVM
    {
        public PurchaseOrdersItemVM() { }
        public string custcol_oz_itemtype { get; set; }
        public string custcol_unidadmedida { get; set; }
        public string vendorname { get; set; }
        public decimal rate { get; set; }
        public decimal amount { get; set; }
        public decimal quantity { get; set; }
        public int line { get; set; }
        public string custcol_itemcolcodprove { get; set; }
        public string item_name { get; set; }
        public int fk_internalid { get; set; }
      
    }
}