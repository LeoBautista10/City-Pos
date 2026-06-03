using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Model.System.enums.Sales.POS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Sales.POS.HitBalance
{
    public class HitBalanceItemsVM
    {
        public int? Id { get; set; }
        public string Code { get; set; }
        public string Folio_Authorization { get; set; }
        public DateTime TransactionTime { get; set; }
        public decimal Amount { get; set; }
        public string Sku { get; set; }
        public BalanceItemStatus SStatus { get; set; }
        public string Ticket { get; set; }
        public string StatusName { get; set; }
        public HitBalanceItemsVM() { }
        public HitBalanceItemsVM(SA_POSHitBalanceItems Item)
        {
            this.Id = Item.Id;
            this.Code = Item.Code;
            this.Folio_Authorization = Item.Folio_Authorization;
            this.TransactionTime = Item.TransactionTime;
            this.Amount = Item.Amount;
            this.Sku = Item.Sku;
            this.SStatus = Item.Status;
            this.StatusName = GetStatusName(Item.Status);

            if (Item.SA_POSId_FK!=null)
            {
                this.Ticket = Item.SA_POS.Folio;
            }

        }


        private string GetStatusName(BalanceItemStatus Status)
        {
            switch (Status)
            {
                case BalanceItemStatus.Created:
                    return string.Format("1 {0}", Resource.Created);
                case BalanceItemStatus.Reconciled:
                    return string.Format("2 {0}", Resource.Reconciled);
                case BalanceItemStatus.PriceDifference:

                    return string.Format("3  {0} {1}", Resource.Difference, Resource.Price);
                case BalanceItemStatus.WithoutTicket:
                    return string.Format("4 {0} {1}", Resource.Without, Resource.Ticket);
                case BalanceItemStatus.ToAdjust:
                    return "5 Por ajustar";
                case BalanceItemStatus.NoFound:
                    return "6 No Localizado";
                //string.Format("6 {0}", Resource.NotFound)
                case BalanceItemStatus.InOtherWarehouse:
                    return string.Format("7 IMEI Otro almacen");

                case BalanceItemStatus.DeviceWithOutInvoice:
                    return "8 Equipo sin factura";

                case BalanceItemStatus.BranchWithoutCredentials:
                    return "9 Suc sin credenciales";
                case BalanceItemStatus.Invoiced:
                    return string.Format("10 {0}", Resource.Invoiced);
                case BalanceItemStatus.InTransit:
                    return string.Format("11 {0}", Resource.InTransit);
                default: return "N/A";


            }
        }
    }


}