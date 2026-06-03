using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Purchases.ComInvoice
{
    public class CostMatrizVM
    {
        public CostMatrizVM()
        { }

        public int Id { get; set; }
        public int Folio { get; set; }
        public string PrefixFolio { get; set; }
        public DateTime Date { get; set; }
        public DateTime RequiredDate { get; set; } 
        public string Provider { get; set; } 
        public string Currency { get; set; }
        public int? PaymentTermsId { get; set; } 
        public int? WarehouseId { get; set; } 
        public string Group { get; set; }
        public bool? OpenPurchaseOrder { get; set; } 
        public bool Foreign { get; set; }
        public int? CustomAgentId { get; set; }
        public bool? ImportType { get; set; }
        public bool? IntegratedCost { get; set; }  

        public CostMatrizVM(PurchaseOrder po)
        {
            this.Id = po.Id;
            this.Folio = po.Folio;
            this.PrefixFolio = string.Format("{0}{1}", po.Company.CompanyStartFolio.PrefixPurchaseOrder, po.Folio);
            this.Date = po.Created_Date;
            this.RequiredDate = po.RequiredDate; 
            this.Provider = string.Format("{0} | {1}", po.Provider.Code, po.Provider.Name); 
            this.Currency = string.Format("{0} | {1}", po.Quotation.Currency.Code, po.Quotation.Currency.Name);
            this.PaymentTermsId = po.Cat_PaymentTermId_FK; 
            this.Group = string.Format("{0} | {1}", po.Quotation.Group.Code, po.Quotation.Group.Name);
             
         
            this.OpenPurchaseOrder = po.OpenPurchaseOrder;

            this.Foreign = po.Provider.Foreign;
            this.ImportType = po.ImportType;
            this.IntegratedCost = po.IntegratedCost;

            if (po.IntegratedCost == null)
            {
                if (po.Provider.Foreign)
                    this.IntegratedCost = true;
                else
                    this.IntegratedCost = false;
            } 

            if (po.WHS_WarehouseId_FK != null)
            {
                this.WarehouseId = po.WHS_WarehouseId_FK; 
            }

            if (po.Cat_Prodvider_CBId_FK != null)
                this.CustomAgentId = po.Cat_Prodvider_CBId_FK;
            

            InvoiceMatriz = new List<InvoiceMatrizVM>();
            foreach (var item in po.Reception.SelectMany(s => s.Complement).Select(s=> s.PPInvoice).Distinct())
            {
                var inv = new InvoiceMatrizVM(item); 
                InvoiceMatriz.Add(inv);
            }
             
            ReceptionItemMatriz = new List<ReceptionItemMatrizVM>();
            foreach (var item in po.Reception.SelectMany(s => s.ReceptionItem))
            {
                ReceptionItemMatrizVM ReItem = new ReceptionItemMatrizVM(item);
                ReItem.InvoiceIntegralCost = InvoiceMatriz.Where(w => w.ReceptionId.Contains(ReItem.ReceptionId)).Select(s =>
                new InvoiceIntegralCostVM
                {
                    PPInvoiceId = s.PPInvoiceId,
                    IntegralCost = s.IntegralCost * ReItem.Cost 
                }).ToList();

                if (InvoiceMatriz.Sum(s => s.IntegralCost) != null)
                {
                    decimal UnitCostCom = InvoiceMatriz.Sum(s => s.IntegralCost).Value;
                    ReItem.UnitCostCom = UnitCostCom / item.ToReceive;
                }

                ReceptionItemMatriz.Add(ReItem);
                
            } 

            PurchaseOrderItemMatriz = new List<PurchaseOrderItemMatrizVM>();
            foreach (var item in po.PurchaseOrderItem)
            {
                PurchaseOrderItemMatrizVM PoItem = new PurchaseOrderItemMatrizVM(item);
                PoItem.IntegralCost = ReceptionItemMatriz.Where(w => w.ArticleId == PoItem.ArticleId).SelectMany(s => s.InvoiceIntegralCost).Sum(s => s.IntegralCost);
                PurchaseOrderItemMatriz.Add(PoItem);
            } 

        }

        public List<PurchaseOrderItemMatrizVM> PurchaseOrderItemMatriz { get; set; }
        public List<ReceptionItemMatrizVM> ReceptionItemMatriz { get; set; }
        public List<InvoiceMatrizVM> InvoiceMatriz { get; set; }
    }

    public class PurchaseOrderItemMatrizVM
    {
        public int Id { get; set; }
        public int? ArticleId { get; set; }
        public string Article { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitCost { get; set; }
        public decimal SubTotal { get; set; }
        public string ObservationsProvider { get; set; }
        public decimal? IntegralCost { get; set; }

        public PurchaseOrderItemMatrizVM(PurchaseOrderItem poi)
        {
            this.Id = poi.Id;
            this.ArticleId = poi.Cat_ArticleId_FK;
            this.Article = string.Format("{0} | {1} | {2}", poi.Article.Code, poi.Article.Name, poi.Article.UnitOfMeasure.Code);
            this.Quantity = poi.Quantity;
            this.UnitCost = poi.UnitCost * poi.PurchaseOrder.ExchangeRate;
            this.SubTotal = poi.SubTotal;
            this.ObservationsProvider = poi.ObservationsProvider;
        }

    }

    public class ReceptionItemMatrizVM
    {
        public int ReceptionId { get; set; }
        public int ReceptionItemId { get; set; }
        public int PurchaseOrderItemId { get; set; }
        public decimal UnitCost { get; set; }
        public decimal UnitCostCom { get; set; }
        public int ArticleId { get; set; }
        public string Article { get; set; }
        public decimal Quantity { get; set; }
        public decimal ToDeliver { get; set; }
        public decimal Delivered { get; set; }
        public decimal? ToReceive { get; set; } 
        public decimal? Cost { get; set; }
        public string Folio { get; set; }
        public List<InvoiceIntegralCostVM> InvoiceIntegralCost { get; set; }


        public ReceptionItemMatrizVM(ReceptionItem ri)
        {
            this.ReceptionId = ri.Reception.Id;
            this.ReceptionItemId = ri.Id;
            this.ArticleId = ri.PurchaseOrderItem.Cat_ArticleId_FK.Value;
            this.Article = string.Format("{0} | {1} | {2}", ri.PurchaseOrderItem.Article.Code, ri.PurchaseOrderItem.Article.Name, ri.PurchaseOrderItem.Article.UnitOfMeasure.Code);
            this.Folio = string.Format("{0}{1}", ri.Reception.Company.CompanyStartFolio.PrefixReception, ri.Reception.Folio);

            this.Cost = ri.ToReceive * ri.PurchaseOrderItem.UnitCost * ri.Reception.ExchangeRate;
            this.UnitCost = ri.PurchaseOrderItem.UnitCost * ri.Reception.ExchangeRate;
            this.Quantity = ri.PurchaseOrderItem.Quantity;
            this.ToDeliver = ri.ToDeliver;
            this.Delivered = ri.Delivered;
            this.ToReceive = ri.ToReceive;  
        }
    }

    public class InvoiceIntegralCostVM
    {
        public InvoiceIntegralCostVM()
        { }
        public int PPInvoiceId { get; set; } 
        public decimal? IntegralCost { get; set; }
    }

    public class InvoiceMatrizVM
    { 
        public List<int> ReceptionId { get; set; }
        public int PPInvoiceId { get; set; }
        public string Folio { get; set; }
        public DateTime RequeridDate { get; set; }
        public string RFCProvider { get; set; }
        public decimal? CostReceptions { get; set; }
        public decimal? Total { get; set; }
        public decimal? IntegralCost { get; set; } 
        public string Create_date { get; set; }

        public InvoiceMatrizVM(PPInvoice item)
        {
            this.ReceptionId = item.Complements.Select(s => s.RE_ReceptionId_FK).ToList();
            this.PPInvoiceId = item.Id;
            this.RFCProvider = item.ProviderRFC;
            this.Folio = item.InvoiceFolio;
            //this.Total = item.Amount * (item.Rate == 0 ? 1 : item.Rate);
            this.Total = (item.Amount + item.PPTaxs.Where(w => w.Retention).Sum(s => s.Total) - item.PPTaxs.Where(w => w.IVA).Sum(s => s.Total))* (item.Rate == 0 ? 1 : item.Rate);

            if (item.Tax == true || item.Pedimento==true)
            {
                this.Total = item.Amount - item.IVA; 
            } 

            this.CostReceptions = item.Complements.Select(s => s.Reception)
                                      .SelectMany(s => s.ReceptionItem)
                                      .Sum(s => s.ToReceive
                                                * (s.PurchaseOrderItem.UnitCost
                                                * s.Reception.ExchangeRate));

            this.IntegralCost = Total / CostReceptions;
            this.Create_date = item.Complements.Count() != 0 ? item.Complements.FirstOrDefault().Created_Date.ToShortDateString() : "";

        }
         
    }
}