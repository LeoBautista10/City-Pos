using iTextSharp.text;
using ITNS.ERP.Model;
using System;
using System.Linq;

namespace ITNS.ERP.Web.ViewModels.Warehouses.Labels
{
    public class FinishedProductVM
    {
        public int Id { get; set; }
        public int Lot { get; set; }
        public int LotItemFolio { get; set; }
        public string ArticleCode { get; set; }
        public string ArticleName { get; set; }
        public int StandardPack { get; set; }
        public string Customer { get; set; }
        public string PartNumber { get; set; }
        public decimal Quantity { get; set; }
        public string Sale { get; set; }
        public string SaleArticleCode { get; set; }
        public DateTime Date { get; set; }
        public decimal Residue { get; set; }

        public FinishedProductVM(PlanningFinishedProduct pfp)
        {
            var LotItemOriginal = Helpers.Utilities.GetLotItemParent(pfp.Warehouse_LotItem);

            this.Id = pfp.Id;
            this.Lot = pfp.Warehouse_LotItem.Warehouse_Lot.Lot;
            this.LotItemFolio = LotItemOriginal.Folio;
            this.ArticleCode = pfp.PlanningHead.SaleItem.Article.Code;
            this.ArticleName = pfp.PlanningHead.SaleItem.Article.Name;
            var _Customer = pfp.PlanningHead.SaleItem.Sale.Customer.Name;
            if (_Customer.Count() > 24)
                this.Customer = _Customer.Substring(0, 24);
            else
                this.Customer = _Customer;

            var ProductionData = pfp.PlanningHead.SaleItem.Article.ProductionData.FirstOrDefault();
            if (ProductionData != null)
            {
                this.PartNumber = ProductionData.PartCustomer;
                this.StandardPack = ProductionData.StandardPack;
            }
            else
            {
                this.PartNumber = "N/A";
                this.StandardPack = 1000;
            }

            //this.Quantity = pfp.Quantity;
            this.Quantity = pfp.Quantity;
            this.Sale = string.Format("{0}{1}-{2}"
                ,pfp.PlanningHead.SaleItem.Sale.Company.CompanyStartFolio.PrefixSale
                ,pfp.PlanningHead.SaleItem.Sale.Folio
                ,pfp.PlanningHead.SaleItem.Index
                );
            this.SaleArticleCode = string.Format("{0}-{1}", this.Sale, this.ArticleCode);
            this.Date = pfp.Created_Date;
            //this.Residue = this.Quantity % this.StandardPack;
            this.Residue = Math.Round(this.Quantity % this.StandardPack, 0);
        }

        public FinishedProductVM(PlanningFinishedProduct pfp, int StandardPack, decimal Quantity)
        {
            var LotItemOriginal = Helpers.Utilities.GetLotItemParent(pfp.Warehouse_LotItem);

            this.Id = pfp.Id;
            this.Lot = pfp.Warehouse_LotItem.Warehouse_Lot.Lot;
            this.LotItemFolio = LotItemOriginal.Folio;
            this.ArticleCode = pfp.PlanningHead.SaleItem.Article.Code;
            this.ArticleName = pfp.PlanningHead.SaleItem.Article.Name;
            var _Customer = pfp.PlanningHead.SaleItem.Sale.Customer.Name;
            if (_Customer.Count() > 24)
                this.Customer = _Customer.Substring(0, 24);
            else
                this.Customer = _Customer;

            var ProductionData = pfp.PlanningHead.SaleItem.Article.ProductionData.FirstOrDefault();
            if (ProductionData != null)
            {
                this.PartNumber = ProductionData.PartCustomer;
                this.StandardPack = StandardPack;
            }
            else
            {
                this.PartNumber = "N/A";
                this.StandardPack = 1000;
            }

            //this.Quantity = pfp.Quantity;
            //this.Quantity = pfp.Warehouse_LotItem.CurrentQuantity;
            this.Quantity = Quantity;
            this.Sale = string.Format("{0}{1}-{2}"
                , pfp.PlanningHead.SaleItem.Sale.Company.CompanyStartFolio.PrefixSale
                , pfp.PlanningHead.SaleItem.Sale.Folio
                , pfp.PlanningHead.SaleItem.Index
                );
            this.SaleArticleCode = string.Format("{0}-{1}", this.Sale, this.ArticleCode);
            this.Date = pfp.Created_Date;
            //this.Residue = this.Quantity % this.StandardPack;
            this.Residue = Math.Round(this.Quantity % this.StandardPack, 0);
        }

        public FinishedProductVM(PlanningFinishedProduct pfp, int LotItemFolio, int Quantity)
        {
            var LotItemOriginal = Helpers.Utilities.GetLotItemParent(pfp.Warehouse_LotItem);

            this.Id = pfp.Id;
            this.Lot = pfp.Warehouse_LotItem.Warehouse_Lot.Lot;
            this.LotItemFolio = LotItemOriginal.Folio;
            this.ArticleCode = pfp.PlanningHead.SaleItem.Article.Code;
            this.ArticleName = pfp.PlanningHead.SaleItem.Article.Name;
            var _Customer = pfp.PlanningHead.SaleItem.Sale.Customer.Name;
            if (_Customer.Count() > 24)
                this.Customer = _Customer.Substring(0, 24);
            else
                this.Customer = _Customer;

            var ProductionData = pfp.PlanningHead.SaleItem.Article.ProductionData.FirstOrDefault();
            if (ProductionData != null)
            {
                this.PartNumber = ProductionData.PartCustomer;
                this.StandardPack = ProductionData.StandardPack;
            }
            else
            {
                this.PartNumber = "N/A";
                this.StandardPack = 1000;
            }

            this.Quantity = Quantity;
            //this.Quantity = pfp.Warehouse_LotItem.CurrentQuantity;
            this.Sale = string.Format("{0}{1}-{2}"
                ,pfp.PlanningHead.SaleItem.Sale.Company.CompanyStartFolio.PrefixSale
                ,pfp.PlanningHead.SaleItem.Sale.Folio
                ,pfp.PlanningHead.SaleItem.Index
                );
            this.SaleArticleCode = string.Format("{0}-{1}", this.Sale, this.ArticleCode);
            this.Date = pfp.Created_Date;
            //this.Residue = this.Quantity % this.StandardPack;
            this.Residue = Math.Round(this.Quantity % this.StandardPack, 0);
        }

        public FinishedProductVM(Warehouse_LotItem wli, int StandardPack = 0)
        {
            var LotItemOriginal = Helpers.Utilities.GetLotItemParent(wli);

            this.Id = wli.Id;
            this.Lot = wli.Warehouse_Lot.Lot;
            this.LotItemFolio = LotItemOriginal.Folio;
            this.ArticleCode = wli.Warehouse_Lot.WarehouseItem.Article.Code;
            this.ArticleName = wli.Warehouse_Lot.WarehouseItem.Article.Code;

            var ProductionData = wli.Warehouse_Lot.WarehouseItem.Article.ProductionData.FirstOrDefault();
            if (ProductionData != null)
            {
                this.PartNumber = ProductionData.PartCustomer;
                if (StandardPack != 0)
                    this.StandardPack = StandardPack;
                else
                    this.StandardPack = ProductionData.StandardPack;

                var _Customer = ProductionData.Customer.Name;
                if (_Customer.Count() > 24)
                    this.Customer = _Customer.Substring(0, 24);
                else
                    this.Customer = _Customer;
            }
            else
            {
                this.PartNumber = "N/A";
                if (StandardPack != 0)
                    this.StandardPack = StandardPack;
                else
                    this.StandardPack = 1000;
            }

            this.Sale = "OV";
            this.SaleArticleCode = "OV-" + this.ArticleCode;
            this.Date = wli.Created_Date;
            this.Quantity = wli.CurrentQuantity;
            this.Residue = Math.Round(this.Quantity % this.StandardPack, 0);
        }

        public FinishedProductVM() { }
    }
}