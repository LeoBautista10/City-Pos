using ITNS.ERP.Model;
using ITNS.ERP.Web.ViewModels.Purchases.ComInvoice;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Purchases.Reports
{
    public class LastPurchaseCostVM
    {
        public string Warehouse { get; set; }
        public int WarehouseId { get; set; }
        public int ItemId { get; set; }
        public string ItemCode { get; set; }
        public string Item { get; set; }
        public string UM_Code { get; set; }
        public string Description { get; set; }
        public string Brand { get; set; }
        public string Type { get; set; }
        public string Group { get; set; }
        public int GroupId { get; set; }
        public string Class { get; set; }
        public int ClassId { get; set; }
        public string Provider { get; set; }
        public int PoId { get; set; }
        public string PoFolio { get; set; }
        public decimal AverageUnitCost { get; set; }
        public string PO_CodeCurrency { get; set; }
        public decimal ExchangeRate { get; set; }
        public decimal LastPurchaseCost { get; set; } 
        public decimal LastPurchaseCost_MXN { get; set; }
        public decimal IntegratedCost { get; set; }
        public List<PurchaseOrderItemMatrizVM> PurchaseOrderItemMatriz { get; set; }
        public List<ReceptionItemMatrizVM> ReceptionItemMatriz { get; set; }
        public List<InvoiceMatrizVM> InvoiceMatriz { get; set; }

        public DateTime? LastPurchaseOrder { get; set; }
        public LastPurchaseCostVM(Model.Article item, DateTime DateEnd) {

            try
            {
                this.ItemId = item.Id;
                this.ItemCode = item.Code;
                this.Item = item.Name;
                this.UM_Code = item.UnitOfMeasure.Code;
                this.Description = item.Description;
                this.Brand = item.Brand;
                this.Type = item.Type.Code;
                this.Group = item.SubGroup.Group.Name;
                this.GroupId = item.SubGroup.Cat_GroupId_FK;
                this.Class = item.Class.Name;
                this.ClassId = item.Cat_ClassId_FK;


                var PoWitgDate = item.PurchaseOrderItem.Where(a => a.PurchaseOrder.Created_Date <= DateEnd).ToList();

                if (PoWitgDate == null || PoWitgDate.Count<=0)
                    return;

                var MaxFolioPo = PoWitgDate.Max(a => a.PurchaseOrder.Folio);
                //item.PurchaseOrderItem.Max(a => a.PurchaseOrder.Folio  );

                var PO = item.PurchaseOrderItem.Where(a => a.PurchaseOrder.Folio == MaxFolioPo && a.Cat_ArticleId_FK == item.Id).FirstOrDefault(); ;
                this.Warehouse = string.Format("{0} | {1}", PO.PurchaseOrder.Warehouse.Code, PO.PurchaseOrder.Warehouse.Name);
                this.WarehouseId = PO.PurchaseOrder.WHS_WarehouseId_FK.Value;

                this.Provider = PO.PurchaseOrder.Provider.Name;
                this.PoId = PO.PO_PurchaseOrderId_FK;
                this.PoFolio = string.Format("{0}{1}", PO.PurchaseOrder.Company.CompanyStartFolio.PrefixPurchaseOrder, PO.PurchaseOrder.Folio);
                this.AverageUnitCost = item.AverageCost;
                this.LastPurchaseCost = PO.UnitCost;
                this.PO_CodeCurrency = PO.PurchaseOrder.Quotation.Currency.Code;
                this.ExchangeRate = PO.PurchaseOrder.ExchangeRate; ;
                this.LastPurchaseCost_MXN = PO.UnitCost * PO.PurchaseOrder.ExchangeRate;
                this.LastPurchaseOrder = PO.PurchaseOrder.Created_Date;

                var Lst_Reception = PO.PurchaseOrder.Reception.ToList();

                InvoiceMatriz = new List<InvoiceMatrizVM>();
                foreach (var ppinvoice in Lst_Reception.SelectMany(s => s.Complement).Select(s => s.PPInvoice).Distinct())
                    InvoiceMatriz.Add(new InvoiceMatrizVM(ppinvoice));


                ReceptionItemMatriz = new List<ReceptionItemMatrizVM>();
                foreach (var receptionItem in Lst_Reception.SelectMany(s => s.ReceptionItem))
                {
                    ReceptionItemMatrizVM ReItem = new ReceptionItemMatrizVM(receptionItem);
                    ReItem.InvoiceIntegralCost = InvoiceMatriz.Where(w => w.ReceptionId.Contains(ReItem.ReceptionId)).Select(s =>
                    new InvoiceIntegralCostVM
                    {
                        PPInvoiceId = s.PPInvoiceId,
                        IntegralCost = s.IntegralCost * ReItem.Cost
                    }).ToList();

                    if (InvoiceMatriz.Sum(s => s.IntegralCost) != null)
                    {
                        decimal UnitCostCom = InvoiceMatriz.Sum(s => s.IntegralCost).Value;
                        ReItem.UnitCostCom = UnitCostCom / receptionItem.ToReceive;
                    }

                    ReceptionItemMatriz.Add(ReItem);

                }





                PurchaseOrderItemMatriz = new List<PurchaseOrderItemMatrizVM>();

                PurchaseOrderItemMatrizVM PoItem = new PurchaseOrderItemMatrizVM(PO);

                var ReceptionItem = ReceptionItemMatriz.Where(w => w.ArticleId == PoItem.ArticleId);

                PoItem.IntegralCost = ReceptionItem.SelectMany(s => s.InvoiceIntegralCost).Sum(s => s.IntegralCost);
                PurchaseOrderItemMatriz.Add(PoItem);

                this.IntegratedCost = ReceptionItem.SelectMany(s => s.InvoiceIntegralCost).Sum(s => s.IntegralCost) ?? 0;

                if (this.IntegratedCost > 0)
                {
                    this.IntegratedCost /= PoItem.Quantity;
                }


            }
            catch (Exception e)
            {

                
            }
            

        }

        public LastPurchaseCostVM() { }

        
    }
}