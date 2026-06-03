using ITNS.ERP.Localization;
using ITNS.ERP.Model.System.enums.Sales.POS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Sales.POS.PayJoyBalance
{
    public class PayJoyBalanceItemsVM
    {
        public int? Id { get; set; }
        public DateTime TransactionTime { get; set; }
        public string MerchantName { get; set; }
        public string Device { get; set; }
        public string TransactionType { get; set; }
        public string DeviceFamily { get; set; }
        public string DeviceModel { get; set; }
        public string Imei { get; set; }
        public string SalesClerkId { get; set; }
        public string SalesClerkName { get; set; }
        public int Months { get; set; }
        public string FinanceProduct { get; set; }
        public decimal OwedByPayJoy { get; set; }
        public decimal OwedByCitycellMX { get; set; }
        public PayJoyBalanceItemStatus Status { get; set; }
        public string StatusName { get; set; }


        public int? PosId { get; set; }
        public int? BranchOfficeId { get; set; }
        public string BranchOffice { get; set; }
        public string BranchOffice_TypeCode { get; set; }
        public string Ticket { get; set; }
        public decimal? PriceSale { get; set; } 
        public decimal? DownPayment { get; set; }//enganche
        public decimal? Credit { get; set; } 
        public decimal? Discount { get; set; }
        public string Customer { get; set; }
        public string Type { get; set; }
        public string LastMovement { get; set; }
        public string TAG { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public decimal? PosTotal { get; set; } = 0;


        public bool ToProcess { get; set; } = false;
        public bool ShowToChecKToProcess { get; set; } = false;
        public int? ItemTypeTaxesId { get; set; }//2 incluido

        public int? SA_POSItemId { get; set; }
        public int? Cat_ItemId { get; set; }
        public string Comments { get; set; }
        public PayJoyBalanceItemsVM() { }
        public PayJoyBalanceItemsVM(Model.SA_POSPayJoyBalanceItems item)
        {
            this.Id = item.Id;
            this.TransactionTime = item.TransactionTime;
            this.MerchantName = item.MerchantName;
            this.Device = item.Device;
            this.TransactionType = item.TransactionType;
            this.DeviceFamily = item.DeviceFamily;
            this.DeviceModel = item.DeviceModel;
            this.Imei = item.Imei;
            this.SalesClerkId = item.SalesClerkId;
            this.SalesClerkName = item.SalesClerkName;
            this.Months = item.Months;
            this.FinanceProduct = item.FinanceProduct;
            this.OwedByPayJoy = item.OwedByPayJoy;
            this.OwedByCitycellMX = item.OwedByCitycellMX;
            this.Status = item.Status;
            this.StatusName = GetStatusName(item.Status);


            this.BranchOfficeId = item.WHS_BranchOfficeId_FK;
            this.BranchOffice = item.Warehouse?.Name;
            this.BranchOffice_TypeCode = item.Warehouse?.BranchType?.Code;

            this.PosId = item.SA_POSId_FK;
            this.SA_POSItemId = item.SA_POSItemId_FK;
            this.Cat_ItemId = item.Cat_ItemId_FK;
            this.ItemTypeTaxesId = item.Article?.Sys_TypeTaxeId_FK;

            if (item.SA_POS != null)
            {
                this.Ticket = item.SA_POS.Folio;
                this.PriceSale = item.SA_POS?.SA_POSCreditPayJoy?.TotalAmount;
                this.DownPayment = item.SA_POS?.SA_POSCreditPayJoy?.DownPaymentAmount;
                this.Credit = PriceSale - DownPayment;
                this.Discount = 0;
                this.Customer = item.SA_POS?.Prospect?.Name;
                this.TAG = item.SA_POS?.SA_POSCreditPayJoy?.TAG;
                this.Email = item.SA_POS?.Prospect?.Email;
                this.PhoneNumber = item.SA_POS?.Prospect?.PhoneNumber;

            


                switch (this.TransactionType)
                {
                    case "purchaseAmount"://Venta Total
                        this.PosTotal = item.SA_POS?.SA_POSCreditPayJoy?.TotalAmount;
                        if (item.Status == PayJoyBalanceItemStatus.InOtherWarehouse)
                            this.Comments = string.Format("{0} ({1})", Resource.TheSerialWasFoundInAnotherBranch,item.DeviceFound_Warehouse?.Name);
                        

                        break;
                    case "purchaseOutOfPocket"://Encganche
                        this.PosTotal = item.SA_POS?.SA_POSCreditPayJoy?.DownPaymentAmount;
                        break;
                    case "purchaseCommission"://Comision de venta 
                        break;
                    default:
                        break;
                }
            
                
            }


            if(this.Status==PayJoyBalanceItemStatus.WithoutTicket || 
                this.Status == PayJoyBalanceItemStatus.NoFound ||
                this.Status==PayJoyBalanceItemStatus.ToAdjust||
                this.Status==PayJoyBalanceItemStatus.InTransit
                )
            {
                if(this.TransactionType== "purchaseAmount" &&(this.BranchOffice_TypeCode=="5" || this.BranchOffice_TypeCode=="6"))
                {
                    this.ShowToChecKToProcess = true;
                }
            }
        }

        private string GetStatusName(PayJoyBalanceItemStatus Status)
        {
            switch (Status)
            {
                case PayJoyBalanceItemStatus.Created:
                    return string.Format("1 {0}", Resource.Created);
                case PayJoyBalanceItemStatus.Reconciled:
                    return string.Format("2 {0}", Resource.Reconciled);
                case PayJoyBalanceItemStatus.PriceDifference:

                    return string.Format("3  {0} {1}", Resource.Difference,Resource.Price);
                case PayJoyBalanceItemStatus.WithoutTicket:
                    return string.Format("4 {0} {1}",Resource.Without, Resource.Ticket);
                case PayJoyBalanceItemStatus.ToAdjust:
                    return "5 Por ajustar";
                case PayJoyBalanceItemStatus.NoFound:
                    return  "6 No Localizado";
                //string.Format("6 {0}", Resource.NotFound)
                case PayJoyBalanceItemStatus.InOtherWarehouse:
                    return string.Format( "7 IMEI Otro almacen");

                case PayJoyBalanceItemStatus.DeviceWithOutInvoice:
                    return "8 Equipo sin factura";

                case PayJoyBalanceItemStatus.BranchWithoutCredentials:
                    return "9 Suc sin credenciales";
                case PayJoyBalanceItemStatus.Invoiced:
                    return string.Format("10 {0}", Resource.Invoiced);
                case PayJoyBalanceItemStatus.InTransit:
                    return string.Format("11 {0}", Resource.InTransit);
                default: return "N/A";


            }
        }
    }
}