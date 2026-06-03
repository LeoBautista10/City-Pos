using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Sales
{
    public class ReportSalesItem
    {
        public int No { get; set; }
        public string Code { get; set; }
        public string Article { get; set; }
        public string Item_English { get; set; }
        public string UnitOfMeasure { get; set; }
        public decimal Amount { get; set; }
        public decimal? Price { get; set; }
        public decimal? SubTotal { get; set; }
        public decimal? TotalTaxes { get; set; }
        public decimal? Total { get; set; }
        public string Observation { get; set; }
        public decimal? Tare { get; set; }
        public decimal? SubTotalWeight { get; set; }
        public decimal? TotalLibras { get; set; }
        public bool TaxesIncluded { get; set; }
        public string UMCode { get; set; }
        public string Type { get; set; }
        public int Cases { get; set; } ///LFI
        public string ArticleName { get; set; }
        public List<ExitNoteItemVM> Lst_ExitNoteItemVM { get; set; }

        public string UM_Base { get; set; }
        public decimal Quantity_UM_Base { get; set; }
        public bool AnyConversion_UM { get; set; }

        public string CodeSat { get; set; }
        public ReportSalesItem(Model.SaleItem i, int? DecimalPrecision)
        {
            this.No = i.Index;
            this.Code = i.Article.Code;
            this.Article = string.Format("{0} | {1}", i.Article.Code, i.Article.Name);
            this.ArticleName = i.Article.Name;
            this.Item_English= string.Format("{0} | {1}", i.Article.Code, i.Article.DescriptionUS);
            this.UnitOfMeasure = string.Format("{0}",  i.UnitOfMeasure.Code);
            this.Amount = i.Quantity;
            this.Price = i.UnitPrice;
            this.SubTotal = DecimalPrecision!=null ?  decimal.Round(
                            (i.Quantity * i.UnitPrice),
                            (int)DecimalPrecision ,
                            MidpointRounding.AwayFromZero
                            ) : i.Quantity * i.UnitPrice;
            this.Observation = i.Comments;
            this.TaxesIncluded = i.Article.Sys_TypeTaxeId_FK == 2;
            this.UMCode = i.UnitOfMeasure.Code;
            this.Type = i.Article.Type.Name;
            decimal impuesto = 0;

            this.UM_Base = i.Article.UnitOfMeasure.Code;

            if (this.TaxesIncluded)
            {
                decimal PrecioSinIVA = this.SubTotal.Value / (i.Sale.ZeroRate ? 0 : 1 + (i.Sale.IVA / 100));
                impuesto += (PrecioSinIVA / 100) * (i.Sale.ZeroRate ? 0 : i.Sale.IVA);

                this.SubTotal -= impuesto;
            }
            else
            {
                impuesto += +(this.SubTotal.Value / 100) * (i.Sale.ZeroRate ? 0 : i.Sale.IVA);

            }

            this.TotalTaxes = impuesto;
            this.Total = this.SubTotal + this.TotalTaxes;


            if (i.Sale.Sys_TypeSaleId_FK == 4 && i.ExitNoteItem != null)
            {
                List<ExitNoteItemVM> lst_exit = new List<ExitNoteItemVM>();
                foreach (var item in i.ExitNoteItem)
                    lst_exit.Add(new ExitNoteItemVM(item));
                this.Lst_ExitNoteItemVM = lst_exit;


                //this.Amount = lst_exit.Sum(a => a.NetWeight);
                this.Tare = lst_exit.Sum(a => a.Tara);
                this.SubTotalWeight = lst_exit.Sum(a => a.TotalWeight);

            }


            this.AnyConversion_UM = i.Article.Cat_UnitOfMeasureId_FK != i.Cat_UnitOfMeasureId_FK;
            decimal UM_ConversionEquivalent = 1;
          

                var UM_ToConvertId = i.Cat_UnitOfMeasureId_FK;//i.Article.Cat_UnitOfMeasureId_FK;

                UnitOfMeasureConversion Um_Conversion = null;
                
                if (i.Article.UnitOfMeasureConversionByItem.Any())
                {
                    var _Um_Conversion = i.Article.UnitOfMeasureConversionByItem.Where(a => a.UnitOfMeasureConversion.UM_Base_UnitOfMeasureId_FK == UM_ToConvertId).FirstOrDefault();
                    if (_Um_Conversion != null)
                    {
                        Um_Conversion = _Um_Conversion.UnitOfMeasureConversion;
                    }
                }

                if(Um_Conversion==null)
                    Um_Conversion = i.UnitOfMeasure.UMC_Convert_UnitOfMeasureConversion.Where(a => a.UM_Base_UnitOfMeasureId_FK == UM_ToConvertId)
                                                                                 .FirstOrDefault();

               
                if (Um_Conversion != null)
                    UM_ConversionEquivalent = Um_Conversion.Equivalent;

            decimal totalBoxes = 0;
            decimal TotalCurrentQuantity = 0;
            decimal? BoxAverangeWeight = null;

            List<Warehouse_LotItem> Lots = new List<Warehouse_LotItem>();
            if (i.PickingListItem.Any() && i.Sale.Company.CompanySystemAlteration.DefaultLanguaje==Model.System.enums.Languages.en_us)
            {
                
                var  _Lots= i.PickingListItem.SelectMany(a => a.PickingListItemLot.Where(b => b.Warehouse_LotItem.BoxAverangeWeight > 0))
                    .ToList();

                TotalCurrentQuantity = i.Quantity;

                //foreach (var item in Lots)
                //{

                ////    TotalCurrentQuantity += item.CurrentQuantity;
                //    totalBoxes += item.CurrentQuantity / (item.BoxAverangeWeight ?? 1);
                //}

                foreach(var item in _Lots)
                {
                    //TotalCurrentQuantity += item.Quantity;
                    totalBoxes += item.Quantity / (item.Warehouse_LotItem.BoxAverangeWeight ?? 1);
                }
                if (!_Lots.Any())
                    BoxAverangeWeight = i.Article.ArtForBox;
            }
            else
            {
                 Lots = i.Article.WarehouseItem.Where(x => x.WHS_WarehouseId_FK == i.Sale.WHS_WarehouseId_FK)
                                  .SelectMany(wi => wi.Warehouse_Lot)
                                  .SelectMany(wl => wl.Warehouse_LotItem)
                                  .Where(wli => wli.Finished == false && wli.BoxAverangeWeight > 0).ToList();
                foreach (var item in Lots)
                {

                    TotalCurrentQuantity += item.CurrentQuantity;
                    totalBoxes += item.CurrentQuantity / (item.BoxAverangeWeight ?? 1);
                }

                if (!Lots.Any())
                    BoxAverangeWeight = i.Article.ArtForBox;
            }

            
          

           
            totalBoxes = decimal.Round((totalBoxes), 0, MidpointRounding.AwayFromZero);
            if (totalBoxes > 0 && TotalCurrentQuantity > 0)
                BoxAverangeWeight = (TotalCurrentQuantity / totalBoxes);


  


            this.CodeSat = i.UnitOfMeasure.CodeSat;


            
                if (i.Cat_UnitOfMeasureId_FK != i.Article.Cat_UnitOfMeasureId_FK)
                {
                    this.Cases = (int)this.Amount;
                    if (BoxAverangeWeight != null && BoxAverangeWeight > 0)
                    {
                        this.Amount = (this.Amount * (decimal)BoxAverangeWeight);//libras
                    }

                    //this.Amount= (int)decimal.Round(this.Amount / (decimal)BoxAverangeWeight, 0, MidpointRounding.AwayFromZero);
                    //this.Quantity_UM_Base = (int)decimal.Round(this.Amount / (decimal)BoxAverangeWeight, 0, MidpointRounding.AwayFromZero);
                }
                else
                {
                    if (BoxAverangeWeight != null && BoxAverangeWeight > 0)
                    {
                        if (i.QuantityCases == null)
                        {
                            this.Cases = (int)decimal.Round(this.Amount / (decimal)BoxAverangeWeight, 0, MidpointRounding.AwayFromZero);
                        }
                        else
                        {
                            this.Cases = (int)i.QuantityCases;

                        }
                    }

                }
            
           
           




        }

        public ReportSalesItem(Model.ExitNoteItem i)
        {
            this.No = i.Index;
            this.Article = string.Format("{0} | {1}", i.SaleItem.Article.Code, i.SaleItem.Article.Name);
            this.Item_English = string.Format("{0} | {1}", i.SaleItem.Article.Code, i.SaleItem.Article.DescriptionUS);
            this.UnitOfMeasure = string.Format("{0}", i.SaleItem.UnitOfMeasure.Name);
            this.Amount = i.NetWeight;
            this.Tare = i.Tara;
            this.Price = i.UnitPrice;
            this.SubTotal = i.TotalWeight * i.UnitPrice;
            this.Observation = i.Comments;
            this.SubTotalWeight = i.TotalWeight;
            this.Observation = i.Comments;
            this.TotalLibras = this.SubTotalWeight * 2.20461m;
            
        }

        public ReportSalesItem() { }
    }
}