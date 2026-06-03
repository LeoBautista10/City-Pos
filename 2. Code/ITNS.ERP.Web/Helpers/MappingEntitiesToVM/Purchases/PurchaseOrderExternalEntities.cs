using ITNS.ERP.Model;
using ITNS.ERP.Web.ViewModels.Purchases.PurchaseOrders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Helpers.MappingEntitiesToVM
{
    public static class PurchaseOrderExternalEntities
    {
        public static void AddPurchaseOrderExternal(this PurchaseOrderExternal po, PurchaseOrderExternalVM vm, int CompanyId, int UserId)
        {
            po.Folio = vm.Folio;
            po.FolioOriginal = vm.FolioOriginal;
            po.ContractDate = vm.ContractDate;
            po.BookingsTrafficDepartment = vm.BookingsTrafficDepartment;
            po.PurchasescPrintSymb = vm.PurchasescPrintSymb;
            po.PurchaseIncotermCode = vm.PurchaseIncotermCode;
            po.DealCardLine = vm.DealCardLine;
            po.CasesLoaded = vm.CasesLoaded;
            po.NetWeightLoaded = vm.NetWeightLoaded;
            po.NetWeightLoadedUnit = vm.NetWeightLoadedUnit;
            po.PurchasePrice = vm.PurchasePrice;
            po.PurchasePriceUnit = vm.PurchasePriceUnit;
            po.PurchaseQuantity = vm.PurchaseQuantity;
            po.PurchaseQuantityUnit = vm.PurchaseQuantityUnit;
            po.Used = vm.Used;
            po.Cat_CompanyId_FK = CompanyId;
            po.Active = true;
            po.INC_PO = false; 
            po.Created_User = UserId;
            po.Created_Date = DateTime.Now;
        }
    }
}