using ITNS.ERP.Model;
using ITNS.ERP.Web.ViewModels.Purchases.PurchaseOrders;
using ITNS.ERP.Web.ViewModels.Purchases.Quotations;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ITNS.ERP.Web.Helpers.MappingEntitiesToVM
{
    public static class PurchaseOrderEntities
    {
        public static void AddPurchaseOrder(this PurchaseOrder po, DirectQuotationVM vm, int CompanyId, int Folio, int QuotationId, Provider Provider, decimal IVA, decimal ExchangeRate, int UserId)
        {
            po.Cat_CompanyId_FK = CompanyId;
            po.Folio = Folio;
            po.Sys_PurchaseStatusId_FK = 20;
            po.Cat_ProviderId_FK = vm.ProviderId.Value;
            po.Qtn_QuotationId_FK = QuotationId;
            po.Cat_PaymentTermId_FK = Provider.Cat_PaymentTermId_FK;
            po.OpenPurchaseOrder = false;
            po.IVA = 0;
            po.RequiredDate = vm.Item.Where(a => a.Selected).Select(a => a.RequiredDate).Min();
            po.ExchangeRate = ExchangeRate;
            po.DirectPurchase = false;
            po.ArticleService = true;//Article=true Service=false

            po.PO_External = false;

            

            ICollection<PurchaseOrderItem> Items = new List<PurchaseOrderItem>();
            if (vm.Item != null)
            {
                foreach (var item in vm.Item.Where(a => a.Selected).GroupBy(a => new { a.ArticleId, a.UnitCost, a.UnitOfMeasureConversionId } ))
                {
                    Items.Add(new PurchaseOrderItem()
                    {
                        PO_PurchaseOrderId_FK = po.Id
                        ,Cat_ArticleId_FK = item.Key.ArticleId
                        ,Quantity = item.Sum(a => a.Quantity.Value)
                        ,CurrentQuantity = item.Sum(a => a.Quantity.Value)
                        ,UnitCost = item.Key.UnitCost.Value
                        ,SubTotal = item.Sum(a => a.Quantity.Value * a.UnitCost.Value)
                        //,Completed = false
                        ,Created_User = UserId
                        ,Created_Date = DateTime.Now
                        , UnitOfMeasureConversionId_FK=item.Key.UnitOfMeasureConversionId
                    });
                }

                po.PurchaseOrderItem = Items;
            }

            var SubTotal = po.PurchaseOrderItem.Sum(a => a.SubTotal);
            if (Provider.Foreign)
            {
                po.IVA = 0;
                po.TotalIVA = 0;
                po.Total = SubTotal;
            }
            else
            {
                po.IVA = IVA;
                po.TotalIVA = IVA * SubTotal / 100;
                po.Total = po.TotalIVA + SubTotal;
            }




            ////////////
            po.Created_User = UserId;
            po.Created_Date = DateTime.Now;
            po.IsThisPurchaseOnConsignment = false;
        }


        public static void AddPurchaseOrderDirect(this PurchaseOrder po, PurchaseDirectVM vm, int CompanyId, int Folio, int QuotationId, decimal IVA, decimal ExchangeRate, int UserId, decimal? RateRetention, int? DecimalPrecision, bool Create = true)
        {

            
            po.Sys_PurchaseStatusId_FK = 21;
            po.Cat_ProviderId_FK = vm.ProviderId.Value;
            po.Cat_PaymentTermId_FK = vm.PaymentTermsId.Value;
            po.OpenPurchaseOrder = vm.OpenPurchaseOrder.Value;
            po.IVA = 0;
            //po.RequiredDate = vm.RequiredDate.Value;

            po.RequiredDate = vm.ETD_W == true ? vm.ETD_S.Value : vm.ETA_W == true ? vm.ETA_S.Value : vm.RequiredDate.Value;
            po.ExchangeRate = ExchangeRate;
            po.DirectPurchase = true;
            po.WHS_WarehouseId_FK = vm.WarehouseId;
            po.IntegratedCost = vm.TypePurchase == false ? false : vm.IntegratedCost;
            po.ArticleService = vm.TypePurchase;
            po.Cat_IncotermId_FK = vm.IncotermId;
            po.Cat_CityId_FK = vm.CityId;
            po.IsManifiesto = vm.IsManifiesto;
            po.Cat_ProviderReciveFromId_FK = vm.ProviderReciveFromId;
            po.Cat_Region_DestinationId = vm.RegionDestinationId;
            po.Reference = vm.References;
            if(vm.TypePurchase==false)
            {
                po.Cat_TypeInvoiceId_FK = vm.TypeInvoice_Id;

                if (vm.IsManifiesto && vm.POLinkToAnotherPO)
                    po.PO_ParentId_FK = vm.PO_ParentId;

                
            }

            if (vm.PO_External && vm.TypePurchase)
            {
                po.PO_External = vm.PO_External;
                po.PurchaseOrderExternalId_FK = vm.PurchaseOrderExternalId;
                //po.IncPO = vm.IncPO;
            }
            po.EstimatedProfit = vm.EstimatedProfit;
            //po.PO_PurchaseOrderExternalINCId_FK = vm.PO_External ? vm.PO_PurchaseOrderExternalIncId : null;  
            po.IncPO = vm.PO_External ? vm.IncPO:null;

            po.PO_RelatedToAProject = vm.PO_Project;  
            if (vm.ProviderForeign == true)
            {
                po.Cat_Prodvider_CBId_FK = vm.CustomAgentId;
                po.ImportType = vm.ImportType;
            }
            ICollection<PurchaseOrderItem> Items = new List<PurchaseOrderItem>();

            if (vm.Items != null)
            {
                foreach (var item in vm.Items)
                {
                    decimal subTotal = item.Quantity.Value * item.UnitCost.Value;
                    Items.Add(new PurchaseOrderItem()
                    {
                        PO_PurchaseOrderId_FK = po.Id
                        , Cat_ArticleId_FK = item.ArticleId
                        , Quantity = item.Quantity.Value
                        , CurrentQuantity = item.Quantity.Value
                        , UnitCost = item.UnitCost.Value
                        , ActualAverageUnitCost = item.ActualAverageCost
                        , LastPurchaseCost = item.LastPurchaseCost
                        , SubTotal = DecimalPrecision!=null ? Math.Round(subTotal,DecimalPrecision.Value,MidpointRounding.AwayFromZero): subTotal
                        , Created_User = UserId
                        , Created_Date = DateTime.Now
                        , DescriptionService = item.Description
                        , ObservationsProvider = item.Observations
                        , UnitOfMeasureConversionId_FK = item.UnitOfMeasureId
                        , Cat_BrandId_FK = item.BrandId
                        , Cat_BuyerId_FK = item.BuyerId
                        , TotalCases=item.TotalCases

                    });;
                }

                po.PurchaseOrderItem = Items;
            }

            var SubTotal = po.PurchaseOrderItem.Sum(a => a.SubTotal);
            if (vm.ProviderForeign == true)
            {
                po.IVA = 0;
                po.TotalIVA = 0;
                po.Total = SubTotal;
            }
            else
            {
                if (!vm.ZeroRate /*&& !vm.IncludeTaxesItem*/)
                {
                    po.IVA = IVA;
                    po.TotalIVA = IVA * SubTotal / 100;
                    po.Total = po.TotalIVA + SubTotal;
                }
                else
                {
                    po.IVA = 0;
                    po.TotalIVA = 0;
                    po.Total = SubTotal;
                }

                if (vm.Retention && !vm.ZeroRate/* && !vm.IncludeTaxesItem*/)
                {
                    ICollection<PurchaseOrderTaxes> Taxes = new List<PurchaseOrderTaxes>();
                    decimal TotalRetention = 0;
                    foreach(var tax in vm.Taxes)
                    {
                        decimal amountTax = SubTotal * (tax.ValueTax.Value / 100);
                        Taxes.Add(new PurchaseOrderTaxes() {
                            PO_PurchaseOrderId_FK = po.Id,
                            ValueTaxesId_FK = tax.ValueTaxesId.Value,
                            ValueTax = tax.ValueTax.Value,
                            Percentage = tax.Percentage,
                            Total = amountTax,
                            Created_Date=DateTime.Now,
                            Created_User=UserId
                        });
                        TotalRetention += amountTax;
                    }

                    po.Retention = true;
                    //po.RetentionRate = RateRetention;
                    //po.RetentionAmount = (RateRetention * SubTotal) / 100;
                    //po.Cat_ValueTaxesId_FK = vm.TaxeId;
                    po.RetentionAmount = TotalRetention;
                    po.Total -= po.RetentionAmount.Value;
                    po.PurchaseOrderTaxes = Taxes;
                }
            }

            #region Historical
            PurchaseOrderHistorical AddHistorical = new PurchaseOrderHistorical();
            if (vm.SaveAndSend == 1)
            {
                AddHistorical = new PurchaseOrderHistorical
                {
                    PO_PurchaseOrderId_FK = po.Id,
                    Level = 11,
                    Status = true,
                    Comments = "",
                    Created_User = UserId,
                    Created_Date = DateTime.Now
                };
            }
            else
            {
                  AddHistorical = new PurchaseOrderHistorical
                {
                    PO_PurchaseOrderId_FK = po.Id,
                    Level = 5,
                    Status = true,
                    Comments = "",
                    Created_User = UserId,
                    Created_Date = DateTime.Now
                };
            }

            if (po.PurchaseOrderHistorical == null)
            {
                ICollection<PurchaseOrderHistorical> ItemsH = new List<PurchaseOrderHistorical>
                {
                    AddHistorical
                };
                po.PurchaseOrderHistorical = ItemsH;
            }
            else
                po.PurchaseOrderHistorical.Add(AddHistorical);
            #endregion

            if (Create)
            {
                po.Cat_CompanyId_FK = CompanyId;
                po.Folio = Folio;
                po.Qtn_QuotationId_FK = QuotationId;

                po.Created_User = UserId;
                po.Created_Date = DateTime.Now;
            }
            else
            {
                po.Modified_Date = DateTime.Now;
                po.Modified_User = UserId;
            } 

            po.ETD_W = vm.ETD_W;
            po.ETD_S = vm.ETD_S;
            po.ETD_E = vm.ETD_E;

            po.ETA_W = vm.ETA_W;
            po.ETA_S = vm.ETA_S;
            po.ETA_E = vm.ETA_E;
            po.IsThisPurchaseOnConsignment = vm.IsThisPurchaseOnConsignment;

        }
        public static void FinishPurchaseOrder(this PurchaseOrder po, bool Received, int UserId)
        {
            po.Received = Received; 

            po.Modified_User = UserId;
            po.Modified_Date = DateTime.Now;
        }

        public static void UpdateCurrentQuantityPOItem(this PurchaseOrderItem poi, decimal Quantity, int UserId,decimal SurplusQuantity=0)
        {
            if (SurplusQuantity > 0)
            {
               
                poi.Quantity += SurplusQuantity;
                poi.CurrentQuantity += SurplusQuantity;
                poi.SubTotal = poi.Quantity * poi.UnitCost;
            }

            poi.CurrentQuantity -= Quantity;

            if (poi.CurrentQuantity <= 0)
                poi.Completed = true;
            else
                poi.Completed = false;

            
            

            poi.Modified_User = UserId;
            poi.Modified_Date = DateTime.Now;
        }

        public static void EditPurchaseOrder(this PurchaseOrder po, PurchaseOrderVM vm, int UserId,decimal? RateRetention)
        {
            po.OpenPurchaseOrder = vm.OpenPurchaseOrder.Value;
            po.Cat_PaymentTermId_FK = vm.PaymentTermsId.Value;
            po.WHS_WarehouseId_FK = vm.WarehouseId.Value;

            //if (po.Quotation.Direct == true)
            //    po.Sys_PurchaseStatusId_FK = 24;
            //else
            //    po.Sys_PurchaseStatusId_FK = 21;

            po.Sys_PurchaseStatusId_FK = 21;

            //po.RequiredDate = vm.RequiredDate;
            po.RequiredDate = vm.ETD_W == true ? vm.ETD_S.Value : vm.ETA_W == true ? vm.ETA_S.Value : vm.RequiredDate;
            po.IntegratedCost = vm.IntegratedCost;

            if (vm.Foreign == true)
            {
                po.Cat_Prodvider_CBId_FK = vm.CustomAgentId;
                po.ImportType = vm.ImportType;
            }

            if (po.PurchaseOrderItem != null)
            {
                foreach (var item in po.PurchaseOrderItem)
                {
                    var _item = vm.Item.FirstOrDefault(a => a.Id == item.Id);
                    item.UnitCost = _item.UnitCost;
                    item.SubTotal = _item.UnitCost * item.Quantity;
                    item.ActualAverageUnitCost = _item.ActualAverageUnitCost;
                    item.LastPurchaseCost = _item.LastPurchaseCost;
                    item.ObservationsProvider = _item.ObservationsProvider;
                    item.Modified_User = UserId;
                    item.Modified_Date = DateTime.Now;
                }
            }

            ////var SubTotal = po.PurchaseOrderItem.Sum(a => a.SubTotal);
            ////if (vm.Foreign)
            ////{
            ////    po.ImportType = vm.ImportType;
            ////    po.Cat_Prodvider_CBId_FK = vm.CustomAgentId;

            ////    po.Total = SubTotal;
            ////}
            ////else
            ////{
            ////    po.TotalIVA = SubTotal * po.IVA / 100;
            ////    po.Total = SubTotal + po.TotalIVA;

            ////    if (vm.Retention)
            ////    {
            ////        po.Retention = true;
            ////        po.RetentionRate = RateRetention;
            ////        po.RetentionAmount = (RateRetention * SubTotal) / 100;
            ////        po.Cat_ValueTaxesId_FK = vm.TaxeId;
            ////        po.Total -= po.RetentionAmount.Value;
            ////    }
            ////}
            ///
            var SubTotal = po.PurchaseOrderItem.Sum(a => a.SubTotal);
            if (vm.Foreign == true)
            {
                po.IVA = 0;
                po.TotalIVA = 0;
                po.Total = SubTotal;
            }
            else
            {
                if (!vm.ZeroRate)
                {
                    po.IVA =vm.IVA;
                    po.TotalIVA = vm.IVA * SubTotal / 100;
                    po.Total = po.TotalIVA + SubTotal;
                }
                else
                {
                    po.IVA = 0;
                    po.TotalIVA = 0;
                    po.Total = SubTotal;
                }

                if (vm.Retention && !vm.ZeroRate)
                {
                    po.Retention = true;
                    po.RetentionRate = RateRetention;
                    po.RetentionAmount = (RateRetention * SubTotal) / 100;
                    po.Cat_ValueTaxesId_FK = vm.TaxeId;
                    po.Total -= po.RetentionAmount.Value;
                }
            }


            #region Historical
            PurchaseOrderHistorical AddHistorical = new PurchaseOrderHistorical
            {
                PO_PurchaseOrderId_FK = po.Id,
                Level = 0,
                Status = true,
                Comments = "",
                Created_User = UserId,
                Created_Date = DateTime.Now
            };

            if (po.PurchaseOrderHistorical == null)
            {
                ICollection<PurchaseOrderHistorical> Items = new List<PurchaseOrderHistorical>
                {
                    AddHistorical
                };
                po.PurchaseOrderHistorical = Items;
            }
            else
                po.PurchaseOrderHistorical.Add(AddHistorical);
            #endregion

            po.Modified_User = UserId;
            po.Modified_Date = DateTime.Now;
        }

        public static void EditPurchaseOrderUnitCost(this PurchaseOrder po, PurchaseOrderVM vm, int UserId)
        {
            po.Cat_Prodvider_CBId_FK = vm.CustomAgentId;

            po.OpenPurchaseOrder = vm.OpenPurchaseOrder.Value;

            if (po.PurchaseOrderItem != null)
            {
                foreach (var item in po.PurchaseOrderItem)
                {
                    var _item = vm.Item.FirstOrDefault(a => a.Id == item.Id);
                    item.Quantity = _item.Quantity;
                    item.CurrentQuantity = _item.Quantity;
                    item.UnitCost = _item.UnitCost;
                    item.SubTotal = _item.UnitCost * item.Quantity;
                    item.Modified_User = UserId;
                    item.Modified_Date = DateTime.Now;
                }
            }

            var SubTotal = po.PurchaseOrderItem.Sum(a => a.SubTotal);
            if (vm.Foreign)
                po.Total = SubTotal;
            else
            {
                po.TotalIVA = SubTotal * po.IVA / 100;
                po.Total = SubTotal + po.TotalIVA;
            }

            #region Historical
            PurchaseOrderHistorical AddHistorical = new PurchaseOrderHistorical
            {
                PO_PurchaseOrderId_FK = po.Id,
                Level = 4,
                Status = true,
                Comments = "",
                Created_User = UserId,
                Created_Date = DateTime.Now
            };

            if (po.PurchaseOrderHistorical == null)
            {
                ICollection<PurchaseOrderHistorical> Items = new List<PurchaseOrderHistorical>
                {
                    AddHistorical
                };
                po.PurchaseOrderHistorical = Items;
            }
            else
                po.PurchaseOrderHistorical.Add(AddHistorical);
            #endregion
          
            po.Modified_User = UserId;
            po.Modified_Date = DateTime.Now;
        }


        public static void EditPurchaseOrderUnitCostDirect(this PurchaseOrder po, PurchaseDirectVM vm, int UserId, int? DecimalPrecision)
        {
            po.Cat_Prodvider_CBId_FK = vm.CustomAgentId;

            po.OpenPurchaseOrder = vm.OpenPurchaseOrder.Value;
            po.ImportType = vm.ImportType;
            po.PO_ParentId_FK = vm.PO_ParentId;
            po.PO_PurchaseOrderExternalINCId_FK = vm.PO_External ? vm.PO_PurchaseOrderExternalIncId : null;
            po.EstimatedProfit = vm.EstimatedProfit;
            po.Cat_Region_DestinationId = vm.RegionDestinationId;
            po.Cat_CityId_FK = vm.CityId;
            po.Reference = vm.References;
            if (vm.Date!=null)
                po.Created_Date = vm.Date.Value;

            //po.RequiredDate = vm.RequiredDate.Value;
            po.RequiredDate = vm.ETD_W == true ? vm.ETD_S.Value : vm.ETA_W == true ? vm.ETA_S.Value : vm.RequiredDate.Value;

            if (po.PurchaseOrderItem != null)
            {
                foreach (var item in po.PurchaseOrderItem)
                {
                    var _item = vm.Items.FirstOrDefault(a => a.Id == item.Id);
                    decimal _subTotal = _item.Quantity.Value * _item.UnitCost.Value;
                    if (_item!=null)
                    {
                        item.Quantity = _item.Quantity.Value;
                        item.CurrentQuantity = _item.Quantity.Value;
                        item.UnitCost = _item.UnitCost.Value;
                        item.SubTotal = DecimalPrecision != null ? Math.Round(_subTotal, DecimalPrecision.Value, MidpointRounding.AwayFromZero) : _subTotal;
                        item.ObservationsProvider = _item.Observations;
                        item.Modified_User = UserId;
                        item.Modified_Date = DateTime.Now;
                        item.Cat_BuyerId_FK = _item.BuyerId;
                    }
                   
                }
            }

            var SubTotal = po.PurchaseOrderItem.Sum(a => a.SubTotal);
            if (vm.Foreign)
                po.Total = SubTotal;
            else
            {
                po.TotalIVA = SubTotal * po.IVA / 100;
                po.Total = SubTotal + po.TotalIVA;
            }

            #region Historical
            PurchaseOrderHistorical AddHistorical = null; 

            if (vm.SaveAndSend == 1)
            {
                AddHistorical = new PurchaseOrderHistorical
                {
                    PO_PurchaseOrderId_FK = po.Id,
                    Level = 11,
                    Status = true,
                    Comments = "",
                    Created_User = UserId,
                    Created_Date = DateTime.Now
                };
            }
            else
            {
                AddHistorical = new PurchaseOrderHistorical
                {
                    PO_PurchaseOrderId_FK = po.Id,
                    Level = 4,
                    Status = true,
                    Comments = "",
                    Created_User = UserId,
                    Created_Date = DateTime.Now
                };
            }


            if (po.PurchaseOrderHistorical == null)
            {
                ICollection<PurchaseOrderHistorical> Items = new List<PurchaseOrderHistorical>
                {
                    AddHistorical
                };
                po.PurchaseOrderHistorical = Items;
            }
            else
                po.PurchaseOrderHistorical.Add(AddHistorical);
            #endregion
            po.ETD_W = vm.ETD_W;
            po.ETD_S = vm.ETD_S;
            po.ETD_E = vm.ETD_E;

            po.ETA_W = vm.ETA_W;
            po.ETA_S = vm.ETA_S;
            po.ETA_E = vm.ETA_E;
            po.Modified_User = UserId;
            po.Modified_Date = DateTime.Now;
        }


        public static void EditPurchaseOrderxDraft(this PurchaseOrder po, PurchaseDirectVM vm, int UserId, int? DecimalPrecision)
        {
            po.Cat_Prodvider_CBId_FK = vm.CustomAgentId;

            po.OpenPurchaseOrder = vm.OpenPurchaseOrder.Value;
            po.Cat_IncotermId_FK = vm.IncotermId;
            po.ImportType = vm.ImportType;
            po.PO_ParentId_FK = vm.PO_ParentId;
            po.PO_PurchaseOrderExternalINCId_FK = vm.PO_External ? vm.PO_PurchaseOrderExternalIncId : null;
            po.EstimatedProfit = vm.EstimatedProfit;
            po.Reference = vm.References;
            if (vm.Date!=null)
                po.Created_Date = vm.Date.Value;
            po.RequiredDate = vm.ETD_W == true ? vm.ETD_S.Value : vm.ETA_W == true ? vm.ETA_S.Value : vm.RequiredDate.Value;

            if (po.PurchaseOrderItem != null)
            {
                foreach (var item in po.PurchaseOrderItem)
                {
                    var _item = vm.Items.FirstOrDefault(a => a.Id == item.Id);
                    decimal _subTotal = _item.Quantity.Value * _item.UnitCost.Value;
                    if (_item != null)
                    {
                        item.Quantity = _item.Quantity.Value;
                        item.CurrentQuantity = _item.Quantity.Value;
                        item.UnitCost = _item.UnitCost.Value;
                        item.SubTotal = DecimalPrecision != null ? Math.Round(_subTotal, DecimalPrecision.Value, MidpointRounding.AwayFromZero) : _subTotal;
                        item.ObservationsProvider = _item.Observations;
                        item.Modified_User = UserId;
                        item.Modified_Date = DateTime.Now;
                        item.Cat_BuyerId_FK = _item.BuyerId;
                    } 
                }
                if (vm.Items != null)
                {
                    foreach (var item in vm.Items.Where(s=> s.Id==0 || s.Id== null))
                    {
                        decimal subTotal = item.Quantity.Value * item.UnitCost.Value;

                        po.PurchaseOrderItem.Add(new PurchaseOrderItem()
                        { 
                            Cat_ArticleId_FK = item.ArticleId
                            ,
                            Quantity = item.Quantity.Value
                            ,
                            CurrentQuantity = item.Quantity.Value
                            ,
                            UnitCost = item.UnitCost.Value
                            ,
                            ActualAverageUnitCost = item.ActualAverageCost
                            ,
                            LastPurchaseCost = item.LastPurchaseCost
                            ,
                            SubTotal = DecimalPrecision != null ? Math.Round(subTotal, DecimalPrecision.Value, MidpointRounding.AwayFromZero) : subTotal
                            ,
                            Created_User = UserId
                            ,
                            Created_Date = DateTime.Now
                            ,
                            DescriptionService = item.Description
                            ,
                            ObservationsProvider = item.Observations
                            ,
                            UnitOfMeasureConversionId_FK = item.UnitOfMeasureId
                            ,
                            Cat_BrandId_FK = item.BrandId
                            ,
                            Cat_BuyerId_FK = item.BuyerId

                        });
                    } 
                }
            }

            var SubTotal = po.PurchaseOrderItem.Sum(a => a.SubTotal);
            if (vm.Foreign)
                po.Total = SubTotal;
            else
            {
                po.TotalIVA = SubTotal * po.IVA / 100;
                po.Total = SubTotal + po.TotalIVA;
            }

            #region Historical
            PurchaseOrderHistorical AddHistorical = new PurchaseOrderHistorical
            {
                PO_PurchaseOrderId_FK = po.Id,
                Level = vm.SaveAndSend==1? 10: 5,
                Status = true,
                Comments = "",
                Created_User = UserId,
                Created_Date = DateTime.Now
            };

            if (po.PurchaseOrderHistorical == null)
            {
                ICollection<PurchaseOrderHistorical> Items = new List<PurchaseOrderHistorical>
                {
                    AddHistorical
                };
                po.PurchaseOrderHistorical = Items;
            }
            else
                po.PurchaseOrderHistorical.Add(AddHistorical);
            #endregion

            po.ETD_W = vm.ETD_W;
            po.ETD_S = vm.ETD_S;
            po.ETD_E = vm.ETD_E;

            po.ETA_W = vm.ETA_W;
            po.ETA_S = vm.ETA_S;
            po.ETA_E = vm.ETA_E;

            po.Modified_User = UserId;
            po.Modified_Date = DateTime.Now;
        }

        public static void AuthorizationPurchaseOrder(this PurchaseOrder po, CompanyAuthorizationRange AuthorizationRange, decimal Total, int Level, bool Authorize, string Comments, int UserId)
        {
            if (!Authorize)
            {
                po.Sys_PurchaseStatusId_FK = 25;
            }
            else
            {
                switch (Level)
                {
                    case 1:
                        if (Total > AuthorizationRange.End1)
                            po.Sys_PurchaseStatusId_FK = 22;
                        else
                            po.Sys_PurchaseStatusId_FK = 24;
                        break;
                    case 2:
                        if(Total > AuthorizationRange.End2)
                            po.Sys_PurchaseStatusId_FK = 23;
                        else
                            po.Sys_PurchaseStatusId_FK = 24;
                        break;
                    case 3:
                        po.Sys_PurchaseStatusId_FK = 24;
                        break;
                }
            }

            PurchaseOrderHistorical AddHistorical = new PurchaseOrderHistorical
            {
                PO_PurchaseOrderId_FK = po.Id,
                Level = Level,
                Status = Authorize,
                Comments = Comments,
                Created_User = UserId,
                Created_Date = DateTime.Now
            };

            if (po.PurchaseOrderHistorical == null)
            {
                ICollection<PurchaseOrderHistorical> Items = new List<PurchaseOrderHistorical>
                {
                    AddHistorical
                };
                po.PurchaseOrderHistorical = Items;
            }   
            else
                po.PurchaseOrderHistorical.Add(AddHistorical);

            po.Modified_User = UserId;
            po.Modified_Date = DateTime.Now;
        }

        public static void CancelPurchaseOrder(this PurchaseOrder po, int UserId, string CancelComment)
        {
            po.Sys_PurchaseStatusId_FK = 26;
            po.Modified_User = UserId;
            po.Modified_Date = DateTime.Now;


            PurchaseOrderHistorical AddHistorical = new PurchaseOrderHistorical
            { 
                Level = 9,
                Status = true,
                Comments = CancelComment,
                Created_User = UserId,
                Created_Date = DateTime.Now
            };
            po.PurchaseOrderHistorical.Add(AddHistorical);

            if (po.PO_External)
                po.PurchaseOrderExternal.Used = false;
                

            
        }

        public static void NoReceptionsPurchaseOrder(this PurchaseOrder po, int UserId)
        {
            po.Received = true;
            po.Modified_User = UserId;
            po.Modified_Date = DateTime.Now;
        }



        #region Manifiesto

        public static void UpdateCurrentQuantityPOItemManifisto(this PurchaseOrderItem poi, decimal Quantity, int UserId)
        {
            poi.CurrentQuantity -= Quantity;

            if (poi.CurrentQuantity <= 0)
                poi.Completed = true;
            else
                poi.Completed = false;

            poi.Modified_User = UserId;
            poi.Modified_Date = DateTime.Now;
        }
        #endregion
    }
}