using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.ReportsServices.Entities.ledger
{
   public class MonitoringReportPOEXVM
    {
        public int Id { get; set; }
        public int Folio { get; set; }
        public string PrefixFolio { get; set; }
        public DateTime RequiredDate { get; set; }
        public DateTime DeliveryDate { get; set; }
        public string Provider { get; set; }
        public string Currency { get; set; }
        public decimal ExchangeRate { get; set; }
        public string UM { get; set; }
        public string UM_Warehouse { get; set; }
        public decimal UnitValue { get; set; }
        public decimal Amount { get; set; }
        public decimal AmountWarehouse { get; set; }
        public decimal AmountTransfer { get; set; }
        public decimal IVA { get; set; }
        public decimal TotalIVA { get; set; }
        public decimal TotalIVA_MXN { get; set; }
        public decimal Subtotal { get; set; }
        public decimal SubtotalMXN { get; set; }
        public decimal Total { get; set; }
        public decimal TotalMXN { get; set; }
        public int? WarehouseId { get; set; }
        public string Warehouse { get; set; }
        public string Group { get; set; }
        public string OrderReference { get; set; }
        public decimal PendingInvoice { get; set; }
        public decimal PendingInvoiceMXN { get; set; }
        public decimal Invoiced { get; set; }
        public decimal InvoicedMXN { get; set; }
        public decimal SoldInvoice { get; set; }
        public decimal SoldInvoiceMXN { get; set; }
        public int ArticleId { get; set; }
        public string Article { get; set; }
        public string Lot { get; set; }
        public List<MonitoringReportPOEXItemVM> Items { get; set; }
        public List<MonitoringReportPOEXByItemVM> ItemsByItem { get; set; }
        public decimal UnitCostMNXKG { get; set; }
        public string Comments { get; set; }

public MonitoringReportPOEXVM(PurchaseOrder po, decimal UM_ConversionVal, int? ArticleId)
        {
            this.Id = po.Id;
            this.Folio = po.Folio;
            this.PrefixFolio = string.Format("{0}", po.Folio);
            this.RequiredDate = po.RequiredDate;
            this.DeliveryDate = po.RequiredDate;
            this.Provider = string.Format("{0} | {1}", po.Provider.Code, po.Provider.Name);
            this.Currency = string.Format("{0}", po.Quotation.Currency.Code);
            //this.ExchangeRate = po.ExchangeRate;

            if (po.PPInvoiceOC.Count > 0 && po.PPInvoiceOC.Any(a => !a.PPInvoice.Complement))
            {
                if (po.PPInvoiceOC.Where(a => !a.PPInvoice.Complement).FirstOrDefault().PPInvoice.WinLostHistoryItem.Count == 0)
                    this.ExchangeRate = po.PPInvoiceOC.Where(a => !a.PPInvoice.Complement).FirstOrDefault().PPInvoice.Rate;
                else
                    this.ExchangeRate = po.PPInvoiceOC.Where(a => !a.PPInvoice.Complement).FirstOrDefault().PPInvoice.WinLostHistoryItem.OrderByDescending(S => S.Created_Date).FirstOrDefault().ExchangeRate_OR;
            }
            else
                this.ExchangeRate = po.ExchangeRate;

            this.IVA = Convert.ToInt32(po.IVA);
            this.TotalIVA = po.TotalIVA;
            this.TotalIVA_MXN = this.TotalIVA * this.ExchangeRate;


            Subtotal = (po.RetentionAmount == null ? po.Total : po.RetentionAmount.Value + po.Total);
            this.Subtotal -= TotalIVA;
            this.SubtotalMXN = this.Subtotal * this.ExchangeRate;


            this.Total = po.Total;
            this.TotalMXN = (po.Total * po.ExchangeRate);
            this.Total *= -1;
            this.TotalIVA *= -1;
            this.TotalIVA_MXN *= -1;

            this.Subtotal *= -1;
            this.TotalMXN *= -1;
            this.SubtotalMXN *= -1;

            this.WarehouseId = po.WHS_WarehouseId_FK;
            this.Warehouse = po.Warehouse == null ? "" : string.Format("{0}", po.Warehouse.Name);
            this.Group = string.Format("{0} | {1}", po.Quotation.Group.Code, po.Quotation.Group.Name);
            this.UnitValue = po.PurchaseOrderItem.FirstOrDefault().UnitCost;


            //this.UnitCostMNXKG = (this.UnitValue * this.ExchangeRate) / UM_ConversionVal;



            List<MonitoringReportPOEXByItemVM> lstByItem = new List<MonitoringReportPOEXByItemVM>();

            if (po.PurchaseOrderItem != null)
            {
                if (ArticleId == null)
                {
                    foreach (var POItem in po.PurchaseOrderItem)
                        lstByItem.Add(new MonitoringReportPOEXByItemVM(POItem, UM_ConversionVal));
                }
                else
                {
                    foreach (var POItem in po.PurchaseOrderItem.Where(a => a.Cat_ArticleId_FK == ArticleId))
                        lstByItem.Add(new MonitoringReportPOEXByItemVM(POItem, UM_ConversionVal));
                }

            }
            this.ItemsByItem = lstByItem;



        }

        public MonitoringReportPOEXVM() { }
    }
}
