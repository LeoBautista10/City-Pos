using ITNS.ERP.Model;
using System;
using System.Linq;

namespace ITNS.ERP.Web.ViewModels.Warehouses.Report
{
    public class SlowMovementInventoryVM
    {
        public int WarehouseId { get; set; }
        public string WarehouseName { get; set; }
        public int ArticleId { get; set; }
        public string ArticleCode { get; set; }
        public string ArticleName { get; set; }
        public string UM { get; set; }
        public DateTime ArriveDate { get; set; }
        public DateTime ActualDate { get; set; }
        public double InventoryDays { get; set; }
        public int DW_Outputs { get; set; }
        public double RotationDays { get; set; }

        public SlowMovementInventoryVM(WarehouseItem wi, IQueryable<Warehouse_Historical> whis)
        {
            this.WarehouseId = wi.WHS_WarehouseId_FK;
            this.WarehouseName = string.Format("{0} | {1}", wi.Warehouse.Code, wi.Warehouse.Name);
            this.ArticleId = wi.Cat_ArticleId_FK;
            this.ArticleCode = wi.Article.Code;
            this.ArticleName = wi.Article.Name;
            this.UM = wi.Article.UnitOfMeasure.Code;

            if(wi.Warehouse_Lot.Count > 1)
            {
                foreach(var item in wi.Warehouse_Lot)
                {
                    foreach(var item2 in item.Warehouse_LotItem)
                    {
                        if (item2.ReceptionItem.Any())
                        {
                            foreach(var item3 in item2.ReceptionItem)
                            {
                                this.ArriveDate = item3.Reception.Created_Date;
                            }
                        }
                        else
                        {
                            this.ArriveDate = DateTime.Parse("2019-02-04");//CI Date as default
                        }
                    }
                }
            }
            else
            {
                if (wi.Warehouse_Lot.FirstOrDefault().Warehouse_LotItem.FirstOrDefault().ReceptionItem.Any())
                {
                    foreach (var item in wi.Warehouse_Lot.FirstOrDefault().Warehouse_LotItem.FirstOrDefault().ReceptionItem)
                    {
                        this.ArriveDate = item.Reception.Created_Date;
                    }
                }
                else
                {
                    this.ArriveDate = DateTime.Parse("2019-02-04");//CI Date as default
                }
            }

            this.ActualDate = DateTime.Now;
            TimeSpan DifferenceDay = ActualDate - ArriveDate;
            this.InventoryDays = Convert.ToInt32(DifferenceDay.TotalDays);

            foreach (var item in whis)
            {
                if (item.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK == wi.Cat_ArticleId_FK)
                {
                    this.DW_Outputs++;
                }
            }

            if (DW_Outputs <= 0)
            {
                this.RotationDays = Convert.ToInt32(InventoryDays);
            }
            else
            {
                double CalculateRotation = InventoryDays / DW_Outputs;
                this.RotationDays = Convert.ToInt32(CalculateRotation);
            }
        }

        public SlowMovementInventoryVM() { }
    }
}