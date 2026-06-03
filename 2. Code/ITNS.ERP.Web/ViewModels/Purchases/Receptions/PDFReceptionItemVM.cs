using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Purchases.Receptions
{
    public class PDFReceptionItemVM
    {
        public string Article { get; set; }
        public int ArticleId { get; set; }
        public decimal Received { get; set; }
        public decimal? ToReceive { get; set; }
        public int Lot { get; set; }
        public string NoSerie { get; set; }
        public string UnitOfMeasure { get; set; }
        public decimal Quantity { get; set; }
        public string PurchaseOrder { get; set; }
        public int Folio { get; set; }
        public string ArticleCode { get; set; }
        public int Cases { get; set; }//LFI
        public decimal Delivered { get; set; }
        public decimal ToDeliver { get; set; }
        public string Observation { get; set; }
        public decimal OrderQty { get; set; }

        public decimal TotalWeight { get; set; }
        public string ConcatWeigth { get; set; }
        public List<ReceptionItemBarcodeDataVM> ItemBarcodeData { get; set; }
        public PDFReceptionItemVM(Model.ReceptionItem ri)
        {
            this.ArticleId = ri.PurchaseOrderItem.Cat_ArticleId_FK.Value;
            this.Article = string.Format("{0}",ri.PurchaseOrderItem.Article.Name);
            this.ArticleCode = ri.PurchaseOrderItem.Article.Code;
            if (ri.PurchaseOrderItem.PurchaseOrder.Company.CompanySystemAlteration.Branch)
            {
                this.Article = ri.PurchaseOrderItem.Article.GetFullName_POS;
            }
            this.Received = ri.Delivered;
            this.ToReceive = ri.ToReceive;

            decimal? BoxAverangeWeight = 1;
            if (ri.Warehouse_LotItem != null)
            {
                this.Lot = ri.Warehouse_LotItem.Warehouse_Lot.Lot;
                this.Folio = ri.Warehouse_LotItem.Folio;
                BoxAverangeWeight = ri.Warehouse_LotItem.BoxAverangeWeight;
            }
            
            this.Quantity = ri.PurchaseOrderItem.Quantity;
            
            if (!string.IsNullOrEmpty(ri.NoSerialized))
                this.NoSerie = ri.NoSerialized.Trim();
            this.UnitOfMeasure = ri.UnitOfMeasureConversion == null ? ri.PurchaseOrderItem.Article.UnitOfMeasure.Code : ri.UnitOfMeasureConversion.UM_Convert_UnitOfMeasure.Code;

            this.ItemBarcodeData = ri.ReceptionItem_DataLabel?.Select(a => new ReceptionItemBarcodeDataVM(a)).ToList();

            

     


            if (!ItemBarcodeData.Any())
            {
                if (BoxAverangeWeight == null)
                    BoxAverangeWeight = ri.PurchaseOrderItem.Article.ArtForBox;

                ///libras obtenemos las cajas
                if (ri.UnitOfMeasureConversion.UM_Convert_UnitOfMeasureId_FK == ri.PurchaseOrderItem.Article.Cat_UnitOfMeasureId_FK) /// estoy buiscando manera de que no se haga estatico
                {

                    this.Cases = (int)decimal.Round(ri.ToReceive / (decimal)BoxAverangeWeight, 0, MidpointRounding.AwayFromZero);
                    this.TotalWeight = ri.ToReceive;

                }
                else
                {

                    this.Cases = (int)this.Quantity;
                    this.TotalWeight = ri.ToReceive * (decimal)BoxAverangeWeight;
                }
            }
            else
            {
                this.Cases = ItemBarcodeData.Count();
                this.TotalWeight = ri.ToReceive;
            }
           
                

            

            this.Delivered = ri.PurchaseOrderItem.Quantity - ri.PurchaseOrderItem.CurrentQuantity;
            this.ToDeliver = ri.PurchaseOrderItem.CurrentQuantity;
            this.Observation = ri.Observations;
            this.OrderQty = ri.PurchaseOrderItem.Quantity;

            


            if (ri.ReceptionItem_DataLabel != null && ri.ReceptionItem_DataLabel.Any())
            {
                this.ConcatWeigth = string.Join("  ",
                    ri.ReceptionItem_DataLabel
                        .Select(x => (x.Weight).ToString("0.00")));
            }
            else if (this.Cases > 0 && BoxAverangeWeight>1)
            {
                decimal total = this.TotalWeight; 

                decimal porCaja = Math.Round(total / this.Cases, 2);

                List<string> valores = new List<string>();
                decimal acumulado = 0;

                for (int i = 0; i < this.Cases; i++)
                {
                    if (i == this.Cases - 1)
                    {
                        valores.Add((total - acumulado).ToString("0.00"));
                    }
                    else
                    {
                        valores.Add(porCaja.ToString("0.00"));
                        acumulado += porCaja;
                    }
                }

                this.ConcatWeigth = string.Join("  ", valores);
            }
            
        }

        public PDFReceptionItemVM() { }
    }
}