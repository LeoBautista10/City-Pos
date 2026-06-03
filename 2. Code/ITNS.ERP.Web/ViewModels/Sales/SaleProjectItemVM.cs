using ITNS.ERP.Model;
using ITNS.ERP.Services.Stamped.Utilities;
using System;
using System.Linq;

namespace ITNS.ERP.Web.ViewModels.Sales
{
    public class SaleProjectItemVM
    {
        public int? Id { get; set; }
        public int? ConcepId { get; set; }
        public int Index { get; set; }
        public bool ArticlefromCatalog { get; set; }
        public int? ArticleId { get; set; }
        public string ArticleName { get; set; }
        public string Name { get; set; }
        public string UnitOfMeasure { get; set; }
        public int? UnitOfMeasureId { get; set; }
        public decimal? Quantity { get; set; }
        public decimal? CurrentQuantity { get; set; }
        public decimal? UnitPrice { get; set; }
        public decimal? SubTotal { get; set; }
        public decimal? Balance { get; set; }
        public decimal? Percentage { get; set; }
        public decimal? Import { get; set; }
        public decimal? ImportContract { get; set; }
        public decimal? LastAmount { get; set; }
        public decimal? EstimateAccumulated { get; set; }
        public decimal? LastAmnountAcomulated { get; set; }
        public decimal? EstimateAccumulatedView { get; set; }
        public decimal? PercentageAccumulated { get; set; }
        public decimal? ImportAccumulated { get; set; }
        public bool AddPicking { get; set; }
        public decimal? SubtotalPicking { get; set; }
        public int? Sale_ProjectGroupItemId { get; set; }
        public int? IIndex { get; set; }
        public string NName { get; set; }
        public string Description { get; set; }

        public SaleProjectItemVM(Sale_ProjectConceptItem p, bool NewPicking=false )
        {
            this.Id = p.Id;
            this.ConcepId = p.SA_ProjectConcepId_FK;
            this.Index = p.Index;
            //this.Group = spgi.Sale_ProjectGroup.Group;//TODO CONCEPTO
            
            this.Name = p.Name;

            this.ArticlefromCatalog = p.ArticlefromCatalog;
            this.ArticleId = p.Cat_ArticleId_FK;
            this.ArticleName = string.Format("{0} | {1}", p.Article?.Code, p.Article?.Name);

            this.Name = (p.ArticlefromCatalog ? this.ArticleName : this.Name);

            this.IIndex = p.Sale_ProjectGroup.Index; 
            this.NName = p.Sale_ProjectGroup.Name;
            this.Description = p.Sale_ProjectGroup.Description;

            this.UnitOfMeasureId = p.Cat_UnitOfMeasureId_FK;
            this.UnitOfMeasure = p.UnitOfMeasure.Code;
            this.Quantity = p.Quantity;
            this.CurrentQuantity = p.CurrentQuantity;
            this.UnitPrice = p.UnitPrice;
            this.SubTotal = p.SubTotal; //Tofixed._Tofixed(p.SubTotal,2);

            this.SubtotalPicking = 0;
            this.ImportContract = Tofixed._Tofixed( (this.Quantity * this.UnitPrice).Value,2);
            this.Balance = p.CurrentQuantity;

            if (NewPicking)
            {
                this.AddPicking = p.CurrentQuantity > 0 ? true : false;
                this.EstimateAccumulated = this.Quantity-this.CurrentQuantity;
                this.EstimateAccumulatedView = this.EstimateAccumulated;
                this.PercentageAccumulated =(this.EstimateAccumulated / this.Quantity) * 100;
                this.ImportAccumulated = this.EstimateAccumulated * this.UnitPrice;
            }
        }

        public SaleProjectItemVM(PickingListItem_ProjectGroupItem s,bool Clone=false)
        {
           


            if (Clone)
            {
                this.Id = s.Sale_ProjectGroupItem.Id;
                this.ConcepId = s.Sale_ProjectGroupItem.SA_ProjectConcepId_FK;
                this.Index = s.Sale_ProjectGroupItem.Index;
                //this.Group = spgi.Sale_ProjectGroup.Group;//TODO CONCEPTO

                this.Name = s.Sale_ProjectGroupItem.Name;

                this.IIndex = s.Sale_ProjectGroupItem.Sale_ProjectGroup.Index;
                this.NName = s.Sale_ProjectGroupItem.Sale_ProjectGroup.Name;
                this.Description = s.Sale_ProjectGroupItem.Sale_ProjectGroup.Description;

                this.UnitOfMeasureId = s.Sale_ProjectGroupItem.Cat_UnitOfMeasureId_FK;
                this.UnitOfMeasure = s.Sale_ProjectGroupItem.UnitOfMeasure.Code;
                this.Quantity = s.Sale_ProjectGroupItem.Quantity;
                this.CurrentQuantity = s.Sale_ProjectGroupItem.CurrentQuantity;
                this.UnitPrice = s.Sale_ProjectGroupItem.UnitPrice;
                this.SubTotal = Tofixed._Tofixed(s.Sale_ProjectGroupItem.SubTotal, 2);

                this.SubtotalPicking = 0;
                this.ImportContract = Tofixed._Tofixed((this.Quantity * this.UnitPrice).Value, 2);
                this.Balance = s.Sale_ProjectGroupItem.CurrentQuantity;

                this.AddPicking = s.Sale_ProjectGroupItem.CurrentQuantity > 0 ? true : false;
                this.EstimateAccumulated = s.Sale_ProjectGroupItem.Quantity - s.Sale_ProjectGroupItem.CurrentQuantity;
                this.EstimateAccumulatedView = this.EstimateAccumulated;
                this.PercentageAccumulated = (this.EstimateAccumulated / this.Quantity) * 100;
                this.ImportAccumulated = this.EstimateAccumulated * this.UnitPrice;
            }
            else 
            {
                this.Id = s.Id;
                this.Sale_ProjectGroupItemId = s.SA_ProjectGroupItemId_FK;
                //this.Group = s.Sale_ProjectGroupItem.Sale_ProjectGroup.Group;//TODO CONCEPTO
          

                this.Index = s.Sale_ProjectGroupItem.Index;
                this.Name = s.Sale_ProjectGroupItem.Name;
                this.ArticlefromCatalog = s.Sale_ProjectGroupItem.ArticlefromCatalog;
                
                this.ArticleId = s.Sale_ProjectGroupItem.Cat_ArticleId_FK;
                this.ArticleName = string.Format("{0} | {1}", s.Sale_ProjectGroupItem.Article?.Code, s.Sale_ProjectGroupItem.Article?.Name);

                this.Name = (s.Sale_ProjectGroupItem.ArticlefromCatalog ? this.ArticleName : this.Name);

                this.UnitOfMeasure = s.Sale_ProjectGroupItem.UnitOfMeasure.Code;
                this.Quantity = s.Sale_ProjectGroupItem.Quantity;
                this.CurrentQuantity = s.Sale_ProjectGroupItem.CurrentQuantity;
                this.UnitPrice = s.Sale_ProjectGroupItem.UnitPrice;
                this.SubTotal = Tofixed._Tofixed(s.Sale_ProjectGroupItem.SubTotal, 2);
                this.Import = s.Quantity;
                this.Percentage = (this.Import / this.Quantity) * 100;
                this.LastAmount = s.Quantity;

                this.SubtotalPicking = Tofixed._Tofixed((this.Import * s.Sale_ProjectGroupItem.UnitPrice).Value, 2);
                this.ImportContract = this.Quantity * this.UnitPrice;
                this.Balance = s.Sale_ProjectGroupItem.CurrentQuantity;

                this.AddPicking = false;
                this.EstimateAccumulated = s.CumulativeEstimate;
                this.EstimateAccumulatedView = EstimateAccumulated;
                this.PercentageAccumulated = (this.EstimateAccumulated / this.Quantity) * 100;
                this.ImportAccumulated = this.EstimateAccumulated * this.UnitPrice;


            }

        }

        public SaleProjectItemVM() { }
    }
}