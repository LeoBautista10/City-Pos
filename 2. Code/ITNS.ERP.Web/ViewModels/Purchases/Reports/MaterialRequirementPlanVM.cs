using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Purchases.Reports
{
    public class MaterialRequirementPlanVM
    { 
        public string Warehouse { get; set; }
        public int ArticleId { get; set; }
        public string Group { get; set; }
        public string Article { get; set; }
        public decimal Requested { get; set; }
        public decimal SafetyStock { get; set; }
        public decimal Planned { get; set; }
        public string UM { get; set; }
        public decimal AmountMaterial { get; set; }
        public decimal Scheduled { get; set; }
        public decimal Stock { get; set; }
        public decimal StockSRes { get; set; }
        public decimal StockRes { get; set; }
        public decimal Quantity_OV { get; set; }
        public decimal QuantityPurchase { get; set; }
        public int MaterialId { get; set; }
        public string Material { get; set; }
        public int FolioPlanning { get; set; }
        public decimal PurchaseSuggestion { get; set; }
        public decimal Produced { get; set; }

        public decimal QtyPlaning { get; set; }
        public decimal QtyPending { get; set; } 
        public MaterialRequirementPlanVM(PlanningMaterial pm)
        {


            this.FolioPlanning = pm.PlanningHead.Folio;
            this.Planned = pm.PlanningHead.PlanningMachine.FirstOrDefault().QtyPize;
            this.ArticleId = pm.Cat_ArticleId_FK;
            //this.Article = string.Format("{0} | {1} | {2}", pm.Article.Code, pm.Article.Name, pm.Article.UnitOfMeasure.Code);
            this.AmountMaterial = pm.QtyPize;
            this.Scheduled = pm.QtyPize;

            if (pm.PlanningHead.PlanningClose.Any())
                this.Scheduled = 0;
            

            //if (pm.PlanningHead.Close == true)
            //    this.Scheduled = 0;
            

        }

        public MaterialRequirementPlanVM(SaleItem sale)
        {

            this.Article = string.Format("{0} | {1} | {2}", sale.Article.Code, sale.Article.Name, sale.Article.UnitOfMeasure.Code);
            this.ArticleId = sale.Cat_ArticleId_FK;

            this.Group = sale.Article.SubGroup.Group.Name;
            this.UM = string.Format("{0}", sale.UnitOfMeasure.Code);

            if (sale.Sale.Sys_TypeSaleId_FK == 3)
            {

                this.QtyPlaning = sale.PlanningHead.Sum(s => s.QtyPize);
                this.QtyPending = sale.Quantity - QtyPlaning;
                this.Produced = sale.PlanningHead.Sum(b => b.PlanningFinishedProduct.Sum(c => c.Quantity));

                this.QtyPending -= this.Produced;

                decimal programado = this.QtyPlaning - this.Produced;



                if (programado > 0)
                    this.Scheduled = programado;
                else
                    this.Scheduled = 0;


                if (sale.PlanningHead.Any(a => a.PlanningClose.Any()))
                {
                    this.Requested = sale.Quantity - this.Produced;
                }
                else
                    this.Requested = sale.Quantity - sale.QuantityPickingList;

            }
            else
            {
                this.Requested = sale.Quantity - sale.QuantityPickingList;
                this.QtyPlaning = sale.PlanningHead.Sum(s => s.QtyPize);
                this.QtyPending = sale.Quantity - QtyPlaning;
                this.Produced = sale.PlanningHead.Sum(b => b.PlanningFinishedProduct.Sum(c => c.Quantity));

                this.QtyPending -= this.Produced;

                decimal programado = this.QtyPlaning - this.Produced;

                if (programado > 0)
                    this.Scheduled = programado;
                else
                    this.Scheduled = 0;

            }

        }
        //safetyStock
        public MaterialRequirementPlanVM(SaleItem sale, ArticleComponent article)
        {
            this.Article = string.Format("{0} | {1} | {2}", article.SoonArticle.Code, article.SoonArticle.Name, article.SoonArticle.UnitOfMeasure.Code);
            this.ArticleId = article.Soon_ArticleId_FK;
            this.Group = article.SoonArticle.SubGroup.Group.Name;
            this.Requested = 0;
            this.SafetyStock = (article.SoonArticle.SafetyStock_Value == null ? 0 : article.SoonArticle.SafetyStock_Value.Value);
            this.UM = string.Format("{0}", article.SoonArticle.UnitOfMeasure.Code);

            //this.QtyPlaning = 0;
            //this.QtyPending = 0;
            //this.Produced = 0;
            //this.Scheduled = 0; 

            if (sale.Sale.Sys_TypeSaleId_FK == 3)
            {

                this.QtyPlaning = sale.PlanningHead.Sum(s => s.QtyPize);
                this.QtyPending = (sale.Quantity * article.Quantity.Value) - QtyPlaning;
                this.Produced = sale.PlanningHead.Sum(b => b.PlanningFinishedProduct.Sum(c => c.Quantity));

                this.QtyPending -= this.Produced;

                decimal programado = this.QtyPlaning - this.Produced;



                if (programado > 0)
                    this.Scheduled = programado;
                else
                    this.Scheduled = 0;


                if (sale.PlanningHead.Any(a => a.PlanningClose.Any()))
                {
                    this.Requested = (sale.Quantity * article.Quantity.Value) - this.Produced;
                }
                else
                    this.Requested = (sale.Quantity * article.Quantity.Value) - sale.QuantityPickingList;

            }
            else
            {
                this.Requested = (sale.Quantity * article.Quantity.Value) - sale.QuantityPickingList;
                this.QtyPlaning = sale.PlanningHead.Sum(s => s.QtyPize);
                this.QtyPending = (sale.Quantity * article.Quantity.Value) - QtyPlaning;
                this.Produced = sale.PlanningHead.Sum(b => b.PlanningFinishedProduct.Sum(c => c.Quantity));

                this.QtyPending -= this.Produced;

                decimal programado = this.QtyPlaning - this.Produced;

                if (programado > 0)
                    this.Scheduled = programado;
                else
                    this.Scheduled = 0;

            }

        }
        //safetyStock
        public MaterialRequirementPlanVM(Article article)
        {
            this.Article = string.Format("{0} | {1} | {2}", article.Code, article.Name, article.UnitOfMeasure.Code);
            this.ArticleId = article.Id;
            this.Group = article.SubGroup.Group.Name; 
            this.Requested = 0;
            this.SafetyStock = (article.SafetyStock_Value==null?0: article.SafetyStock_Value.Value); 
            this.UM = string.Format("{0}", article.UnitOfMeasure.Code);

            this.QtyPlaning = 0;
            this.QtyPending = 0;
            this.Produced = 0;
            this.Scheduled = 0;

        }

        public MaterialRequirementPlanVM(PurchaseOrderItem purchase)
        {

            //this.Article = string.Format("{0} | {1} | {2}", purchase.Article.Code, purchase.Article.Name, purchase.Article.UnitOfMeasure.Code);
            this.ArticleId = purchase.Cat_ArticleId_FK.Value;
            this.QuantityPurchase = purchase.CurrentQuantity;
            //this.UM = string.Format("{0}", purchase.um UnitOfMeasure.Code);
            //this.Stock = purchase.Article.WarehouseItem.Select(a => a.Quantity).DefaultIfEmpty(0).Sum();// pm.Article.WarehouseItem.Select(a => a.Quantity).DefaultIfEmpty(0).Sum();


        }

        public MaterialRequirementPlanVM(MaterialRequirementPlanVM material) 
        {
            this.ArticleId = material.ArticleId;
            this.Article = material.Article;
            this.Scheduled = material.Scheduled;
            this.Stock = material.Stock;
            this.QuantityPurchase = material.QuantityPurchase;
            this.Requested = material.Requested;
        }


        public MaterialRequirementPlanVM() { }

    }

    public class MRP_RequisitionVM
    {
        public MRP_RequisitionVM() { }
        public string ArticleId { get; set; }
        public string PurchaseSuggestion { get; set; }

    }
}