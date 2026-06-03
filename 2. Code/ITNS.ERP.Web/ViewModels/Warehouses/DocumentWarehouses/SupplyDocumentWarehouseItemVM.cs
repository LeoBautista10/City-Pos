using ITNS.ERP.Model;
using System.Linq;

namespace ITNS.ERP.Web.ViewModels.Warehouses.DocumentWarehouses
{
    public class SupplyDocumentWarehouseItemVM
    {
        public int Id { get; set; }
        public int ArticleId { get; set; }
        public string Article { get; set; }
        public decimal Quantity { get; set; }
        public decimal Available { get; set; }
        public decimal? ToDeliver { get; set; }
        public string Observations { get; set; }
        public string SupplyObservations { get; set; }
        public string JsonLot { get; set; }


        public SupplyDocumentWarehouseItemVM(DocumentWarehouseItem dwi)
        {
            this.Id = dwi.Id;
            this.ArticleId = dwi.Cat_ArticleId_FK;
            this.Article = string.Format("{0} | {1} | {2}", dwi.Article.Code, dwi.Article.Name, dwi.Article.UnitOfMeasure.Code);
            this.Quantity = dwi.Quantity;

            if (dwi.Article.WarehouseItem.Count > 0)
            {
                if (dwi.Article.WarehouseItem.Any(a => a.Cat_ArticleId_FK == dwi.Cat_ArticleId_FK && a.WHS_WarehouseId_FK == dwi.DocumentWarehouse.WHS_WarehouseId_FK))
                {
                    this.Available = dwi.Article.WarehouseItem
                        .FirstOrDefault(a =>
                            a.Cat_ArticleId_FK == dwi.Cat_ArticleId_FK
                            && a.WHS_WarehouseId_FK == dwi.DocumentWarehouse.WHS_WarehouseId_FK
                        )
                        .Quantity;
                }
                else
                    this.Available = 0;
            }
            else
                this.Available = 0;
            
            this.Observations = dwi.Observations;
            this.SupplyObservations = dwi.SupplyObservations;
        }

        public SupplyDocumentWarehouseItemVM() { }
    }
}