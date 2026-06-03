using ITNS.ERP.Model;
using System;
using System.Linq;

namespace ITNS.ERP.Web.ViewModels.Warehouses
{
    public class InventoryVM
    {
        public int WarehouseId { get; set; }
        public string CodeWarehouse { get; set; }
        public string Warehouse { get; set; }
        public int TypeWarehouseId { get; set; }
        public string TypeWarehouse { get; set; }
        public int ArticleId { get; set; }
        public string CodeArticle { get; set; }
        public string NameArticle { get; set; }
        public string Description { get; set; }
        public string Article { get; set; }
        public string Group { get; set; }
        public string SubGroup { get; set; }
        public string UM { get; set; }
        public decimal Quantity { get; set; }
        public decimal Reserved { get; set; }
        public decimal TotalQuantity { get; set; }
        public decimal Cost { get; set; }
        public decimal Total { get; set; }
        public string TypeProduct { get; set; }
        public string FullNameArticlePOS { get; set; }
        public string Brand { get; set; }
        public string Division { get; set; }
        public string Zona { get; set; }
        public string Plaza { get; set; }
        public string Estado { get; set; }
        public string Ciudad { get; set; }

        public string Group3 { get; set; }
        public string WarehouseName { get; set; }

        public int CurrentQtyIn_FirstUM_Conversion { get; set; }
        public string Model { get; set; }
        public string Cl4 { get; set; }
        public string Cl5 { get; set; }
        public decimal OnSales { get; set; }
        public decimal AverageWeeklyMovement { get; set; }
        public decimal TotalCases { get; set; }
        public decimal CaseAverangeWeight { get; set; }
        public InventoryVM(WarehouseItem wi)
        {
            this.WarehouseId = wi.WHS_WarehouseId_FK;
            this.Warehouse = string.Format("{0} | {1}", wi.Warehouse.Code, wi.Warehouse.Name);
            this.TypeWarehouseId = wi.Warehouse.Sys_TypeWarehouseId_FK;
            this.TypeWarehouse = string.Format("{0} | {1}", wi.Warehouse.TypeWarehouse.Code, wi.Warehouse.TypeWarehouse.Name);
            this.ArticleId = wi.Cat_ArticleId_FK;
            this.Article = string.Format("{0} | {1}", wi.Article.Code, wi.Article.Name);
            this.Group = string.Format("{0} | {1}", wi.Article.SubGroup.Group.Code, wi.Article.SubGroup.Group.Name);
            this.SubGroup = string.Format("{0} | {1}", wi.Article.SubGroup.Code, wi.Article.SubGroup.Name);
            this.Group3 = wi.Article.ThirdGroup == null ? "" : string.Format("{0} | {1}", wi.Article.ThirdGroup?.Code, wi.Article.ThirdGroup?.Name);
            this.UM = string.Format("{0} | {1}", wi.Article.UnitOfMeasure.Code, wi.Article.UnitOfMeasure.Name);
            this.Quantity = wi.Quantity;
            this.Reserved = wi.Warehouse_Lot.Sum(b => b.Warehouse_LotItem.Where(c => c.Warehouse_Reserved != null).Sum(c => c.Warehouse_Reserved.Quantity));
            this.TotalQuantity = this.Quantity + this.Reserved;
            this.Cost = wi.Article.AverageCost;
            this.Total = wi.Article.AverageCost * this.TotalQuantity;
            if (wi.Warehouse.WarehouseTypeProduct != null)
            {
                var TypeItems = wi.Warehouse.WarehouseTypeProduct.Select(a => a.TypeProduct.Name).ToList();
                this.TypeProduct = string.Join(",", TypeItems);
            }




            this.CodeWarehouse = wi.Warehouse.Code;
            this.CodeArticle = wi.Article.Code;
            this.NameArticle = wi.Article.Name;
            this.Description = wi.Article.Description;
            this.FullNameArticlePOS = string.Format("{0}-{1}-{2}-{3}", wi.Article.Name, wi.Article.Classification_2?.Name, wi.Article.Description, wi.Article.Cat_Brand?.Name);
            this.Brand = wi.Article.Cat_Brand?.Name;
            this.Division = wi.Warehouse.Division?.Name;
            this.Zona = wi.Warehouse.Zone?.Name;
            this.Plaza = wi.Warehouse.Plaza?.Name;
            this.Estado = wi.Warehouse.City?.State?.Name;
            this.Ciudad = wi.Warehouse.City.Name;
            this.Model = wi.Article?.Classification_2?.Name;

            this.WarehouseName = string.Format("{0}", wi.Warehouse.Name);

            if (wi.Article.UnitOfMeasureConversionByItem.Any())
            {
                if (wi.Article.UnitOfMeasureConversionByItem.Any())
                {

                    int UM_BaseId = wi.Article.Cat_UnitOfMeasureId_FK;
                    var Um_Equivalente = wi.Article.UnitOfMeasureConversionByItem
                                        .Where(a => a.UnitOfMeasureConversion.UM_Base_UnitOfMeasureId_FK == UM_BaseId)
                                        .FirstOrDefault()?.UnitOfMeasureConversion.Equivalent;

                    if (Um_Equivalente != null && Um_Equivalente > 0)
                    {
                        CurrentQtyIn_FirstUM_Conversion = (int)decimal.Round(
                            this.TotalQuantity * Um_Equivalente.Value,
                            0,
                            MidpointRounding.AwayFromZero
                        );
                    }

                }
            }


            var lotItemsValidos = wi.Warehouse_Lot.SelectMany(l => l.Warehouse_LotItem)
                                                  .Where(li => li.BoxAverangeWeight != null && 
                                                               li.BoxAverangeWeight > 0     && 
                                                               li.Finished == false || 
                                                               li.Warehouse_Reserved?.Quantity > 0)
                                                  .ToList();

            if (lotItemsValidos.Any() && wi.Warehouse.Company.CompanySystemAlteration.RequiredBoxesAtRecepcion)
            {

                decimal totalCajasEquivalentes = 0;
                decimal totalLibras = 0;

                foreach (var li in lotItemsValidos)
                {
                    totalLibras += (li.CurrentQuantity + (li.Warehouse_Reserved?.Quantity) ?? 0);

                    var cajas = (li.CurrentQuantity + (li.Warehouse_Reserved?.Quantity) ?? 0) / li.BoxAverangeWeight.Value;
                    cajas = decimal.Round(cajas, 0, MidpointRounding.AwayFromZero);

                    totalCajasEquivalentes += cajas;
                }

                decimal TotalCajas = totalCajasEquivalentes;
                TotalCajas = TotalCajas <= 0 ? 1 : TotalCajas;
                decimal pesoPromedioReal = totalLibras / TotalCajas;
                CurrentQtyIn_FirstUM_Conversion = (int)decimal.Round(
                    this.TotalQuantity / (pesoPromedioReal == 0 ? 1 : pesoPromedioReal),
                    0,
                    MidpointRounding.AwayFromZero
                );

            }



            this.Cl4 = wi.Article.Classification_4?.Name;
            this.Cl5 = wi.Article.Classification_5?.Name;

        }

        public InventoryVM(WarehouseItem wi, bool LFI)
        {
            this.WarehouseId = wi.WHS_WarehouseId_FK;
            this.Warehouse = string.Format("{0} | {1}", wi.Warehouse.Code, wi.Warehouse.Name);
            this.ArticleId = wi.Cat_ArticleId_FK;
            this.Article = string.Format("{0} | {1}", wi.Article.Code, wi.Article.Name);
            this.Group = string.Format("{0} | {1}", wi.Article.SubGroup.Group.Code, wi.Article.SubGroup.Group.Name);
            this.SubGroup = string.Format("{0} | {1}", wi.Article.SubGroup.Code, wi.Article.SubGroup.Name);
            this.Group3 = wi.Article.ThirdGroup == null ? "" : string.Format("{0} | {1}", wi.Article.ThirdGroup?.Code, wi.Article.ThirdGroup?.Name);
            this.UM = string.Format("{0} | {1}", wi.Article.UnitOfMeasure.Code, wi.Article.UnitOfMeasure.Name);
            this.Quantity = wi.Quantity;
            this.Reserved = wi.Warehouse_Lot.Sum(b => b.Warehouse_LotItem.Where(c => c.Warehouse_Reserved != null).Sum(c => c.Warehouse_Reserved.Quantity));
            this.TotalQuantity = this.Quantity + this.Reserved;
            this.Cost = wi.Article.AverageCost;
            this.Total = wi.Article.AverageCost * this.TotalQuantity;
            this.CodeWarehouse = wi.Warehouse.Code;
            this.CodeArticle = wi.Article.Code;
            this.NameArticle = wi.Article.Name;
            this.Description = wi.Article.Description;
            this.Brand = wi.Article.Cat_Brand?.Name;
            this.WarehouseName = string.Format("{0}", wi.Warehouse.Name);
            var lotItemsValidos = wi.Warehouse_Lot.SelectMany(l => l.Warehouse_LotItem)
                                                  .Where(li => li.BoxAverangeWeight != null && 
                                                               li.BoxAverangeWeight > 0     && 
                                                               li.Finished == false || 
                                                               li.Warehouse_Reserved?.Quantity > 0)
                  .ToList();

            if (lotItemsValidos.Any() && wi.Warehouse.Company.CompanySystemAlteration.RequiredBoxesAtRecepcion)
            {

                decimal totalCajasEquivalentes = 0;
                decimal totalLibras = 0;

                foreach (var li in lotItemsValidos)
                {
                    totalLibras += (li.CurrentQuantity + (li.Warehouse_Reserved?.Quantity) ?? 0);

                    var cajas = (li.CurrentQuantity + (li.Warehouse_Reserved?.Quantity) ?? 0) / li.BoxAverangeWeight.Value;
                    cajas = decimal.Round(cajas, 0, MidpointRounding.AwayFromZero);

                    totalCajasEquivalentes += cajas;
                }

                decimal TotalCajas = totalCajasEquivalentes;
                TotalCajas = TotalCajas <= 0 ? 1 : TotalCajas;
                decimal pesoPromedioReal = totalLibras / TotalCajas;


                CurrentQtyIn_FirstUM_Conversion = (int)decimal.Round(
                    this.TotalQuantity / (pesoPromedioReal == 0 ? 1 : pesoPromedioReal),
                    0,
                    MidpointRounding.AwayFromZero
                );

            }





        }

        public InventoryVM() { }


    }
}