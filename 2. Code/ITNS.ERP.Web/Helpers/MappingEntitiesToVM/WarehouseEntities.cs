using ITNS.ERP.Model;
using ITNS.ERP.Web.ViewModels.Catalog;
using ITNS.ERP.Web.ViewModels.Purchases.Receptions;
using ITNS.ERP.Web.ViewModels.Purchases.ReceptionsManifiesto;
using ITNS.ERP.Web.ViewModels.Warehouses;
using ITNS.ERP.Web.ViewModels.Warehouses.Consolidated;
using ITNS.ERP.Web.ViewModels.Warehouses.DocumentWarehouses;
using ITNS.ERP.Web.ViewModels.Warehouses.MassTransfers;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ITNS.ERP.Web.Helpers.MappingEntitiesToVM
{
    public static class WarehouseEntities
    {
        public static void DoInventoryWarehouse(this Warehouse w, bool DoingInventory, int UserId)
        {
            w.DoingInventory = DoingInventory;

            w.Modified_User = UserId;
            w.Modified_Date = DateTime.Now;
        }

        public static void UpdateWarehouse(this Warehouse w, WarehouseVM vm, int CompanyId, int UserId, bool New)
        {
            w.Cat_CompanyId_FK = CompanyId;
            w.Code = vm.Code;
            w.Name = vm.Name;
            w.Active = vm.Active;
            w.InitialReceipt = vm.InitialReceipt.Value;
            w.InitialLot = vm.InitialLot.Value;
            w.Sys_TypeWarehouseId_FK = vm.TypeWarehouseId.Value;
            w.Cat_AccountId_FK = vm.AccountId.Value;
            w.Cat_AccountCustomerId_FK = vm.AccountCustomerId;
            w.Cat_AccountSaleId_FK = vm.AccountSaleId;
            w.Logistic = vm.Logistic;
            w.Inspection = vm.Inspection;
            w.Expense = vm.Expense;
            w.Cat_ProviderId_FK = vm.ProviderId;
            w.Cat_RegionId_FK = vm.Cat_RegionId;
            w.Ubication = vm.Ubication;
            w.TimeZoneId = vm.TimeZoneId;
            w.QualityCertificate = vm.QualityCertificate;
            w.OriginCertificate = vm.OriginCertificate;
            w.IsABreathalyzer = vm.IsABreathalyzer;
            w.NoEDR = vm.NoEDR;
            w.Cat_CustomerId_Fk = vm.CustomerId;
            #region Address

            w.Cat_CityId_FK = vm.CityId.Value;
            w.Street = vm.Street;
            w.OutdoorNumber = vm.OutdoorNumber;
            w.InteriorNumber = vm.InteriorNumber;
            w.ReferenceStreet = vm.ReferenceStreet;
            w.Colony = vm.Colony;
            w.PostalCode = vm.PostalCode.Value;
            w.PhoneNumber = vm.PhoneNumber;
           

            #endregion

            #region Type Product

            ICollection<WarehouseTypeProduct> NewTypeProducs = new List<WarehouseTypeProduct>();
            foreach (var item in vm.TypeProductIds)
                NewTypeProducs.Add(new WarehouseTypeProduct()
                {
                    WHS_WarehouseId_FK = w.Id
                    ,
                    Sys_TypeProductId_FK = item
                    ,
                    Created_User = UserId
                    ,
                    Created_Date = DateTime.Now
                });

            w.WarehouseTypeProduct = NewTypeProducs;

            #endregion

            #region RolesInCharge
            ICollection<WarehouseRolesInCharge> NewWarehouseRolesInCharge = new List<WarehouseRolesInCharge>();
            if (vm.WarehouseRolesInCharge!=null && vm.WarehouseRolesInCharge.Count()>0)
            {
                foreach (var item in vm.WarehouseRolesInCharge)
                    NewWarehouseRolesInCharge.Add(new WarehouseRolesInCharge()
                    {
                        WHS_WarehouseId_FK = w.Id
                        ,
                        Sys_RoleId_FK = item
                        ,
                        Created_User = UserId
                        ,
                        Created_Date = DateTime.Now
                    });
            }

          

            w.WarehouseRolesInCharge = NewWarehouseRolesInCharge;
            #endregion
            #region Articles

            ICollection<WarehouseItem> Articles = new List<WarehouseItem>();
            if (vm.Item != null)
            {
                foreach (var item in vm.Item)
                {
                    if (w.WarehouseItem != null && w.WarehouseItem.Count() > 0)
                    {
                        if (item.Selected)
                        {
                            var WarehouseItem = w.WarehouseItem.FirstOrDefault(a => a.Cat_ArticleId_FK == item.ArticleId);
                            if (WarehouseItem != null)
                            {
                                WarehouseItem.Active = true;
                                WarehouseItem.Modified_User = UserId;
                                WarehouseItem.Modified_Date = DateTime.Now;
                            }
                            else
                            {
                                w.WarehouseItem.Add(new WarehouseItem()
                                {
                                    WHS_WarehouseId_FK = w.Id
                                    ,
                                    Cat_ArticleId_FK = item.ArticleId
                                    ,
                                    Active = true
                                    ,
                                    Created_User = UserId
                                    ,
                                    Created_Date = DateTime.Now
                                });
                            }
                        }
                    }
                    else
                    {
                        if (item.Selected)
                        {
                            Articles.Add(new WarehouseItem()
                            {
                                WHS_WarehouseId_FK = w.Id
                                ,
                                Cat_ArticleId_FK = item.ArticleId
                                ,
                                Active = true
                                ,
                                Created_User = UserId
                                ,
                                Created_Date = DateTime.Now
                            });
                        }
                    }
                }

            }

            if (w.WarehouseItem != null && w.WarehouseItem.Count() < 1)
                w.WarehouseItem = Articles;

            #endregion

            if (New)
            {
                w.Created_User = UserId;
                w.Created_Date = DateTime.Now;
            }
            else
            {
                w.Modified_User = UserId;
                w.Modified_Date = DateTime.Now;
            }
            w.SalesWithin_Soriana = false;
        }


        public static void UpdateWarehouseBranch(this Warehouse w, WarehouseVM vm, int CompanyId, int UserId, bool New)
        {
            w.Cat_CompanyId_FK = CompanyId;
            w.Code = vm.Code;
            w.Name = vm.Name;
            w.Active = vm.Active;
            w.InitialReceipt = vm.InitialReceipt.Value;
            w.InitialLot = vm.InitialLot.Value;
            w.Sys_TypeWarehouseId_FK = vm.TypeWarehouseId.Value;
            w.Cat_AccountId_FK = vm.AccountId.Value;
            w.Logistic = false;
            w.Inspection = false;
            w.Ubication = false;
            w.TimeZoneId = vm.TimeZoneId;
            w.QualityCertificate = false;
            w.OriginCertificate = false;
            w.IsABreathalyzer = false;
            w.Cat_CustomerId_Fk = vm.CustomerId;
            w.LimitCash = vm.LimitCash;
            w.LimitEqCredential = vm.LimitEqCredential;
            w.Cre_TemplateCredito_FK = vm.Cre_TemplateCredito_FK;

            w.NoEDR = vm.NoEDR;
            #region Address

            w.Cat_CityId_FK = vm.CityId.Value;
            w.Street = vm.Street;
            w.OutdoorNumber = vm.OutdoorNumber;
            w.InteriorNumber = vm.InteriorNumber;
            w.ReferenceStreet = vm.ReferenceStreet;
            w.Colony = vm.Colony;
            w.PostalCode = vm.PostalCode.Value;
            w.PhoneNumber = vm.PhoneNumber;

            w.Latitud = vm.Latitud;
            w.Longitud = vm.Longitud;

            #endregion

            #region Branch

            w.Cat_ZoneId_FK = vm.ZonaId;
            w.Cat_DivisionId_FK = vm.DivisionId;
            w.Cat_PlazaId_FK = vm.PlazaId;
            w.Cat_BranchClassificationId_FK = vm.BranchClassificationId;
            w.Cat_BranchTypeId_FK = vm.BranchTypeId;

            w.ValueTaxesId_Fk = vm.ValueTaxesId;

            w.SalesWithin_Soriana = vm.SalesWithin_Soriana;
            w.SorianaID = vm.SorianaId;
            w.Cat_Cre_ConvenioId_FK = vm.Cre_ConvenioId;
            w.Cre_SocioId_FK = vm.Cre_SocioId;

            w.SecondFiscalAddress = vm.SecondFiscalAddress;
            w.Cat_FiscalAddressId_Fk = vm.Cat_FiscalAddressId;
            w.Limit_TAE = vm.Limit_TAE;

            #endregion

            #region Type Product

            ICollection<WarehouseTypeProduct> NewTypeProducs = new List<WarehouseTypeProduct>();
            foreach (var item in vm.TypeProductIds)
                NewTypeProducs.Add(new WarehouseTypeProduct()
                {
                    WHS_WarehouseId_FK = w.Id
                    ,
                    Sys_TypeProductId_FK = item
                    ,
                    Created_User = UserId
                    ,
                    Created_Date = DateTime.Now
                });

            w.WarehouseTypeProduct = NewTypeProducs;

            #endregion
             
            #region Articles

            //////////////////ICollection<WarehouseItem> Articles = new List<WarehouseItem>();
            //////////////////if (vm.Item != null)
            //////////////////{
            //////////////////    foreach (var item in vm.Item)
            //////////////////    {
            //////////////////        if (w.WarehouseItem != null && w.WarehouseItem.Count() > 0)
            //////////////////        {
            //////////////////            if (item.Selected)
            //////////////////            {
            //////////////////                var WarehouseItem = w.WarehouseItem.FirstOrDefault(a => a.Cat_ArticleId_FK == item.ArticleId);
            //////////////////                if (WarehouseItem != null)
            //////////////////                {
            //////////////////                    WarehouseItem.Active = true;
            //////////////////                    WarehouseItem.Modified_User = UserId;
            //////////////////                    WarehouseItem.Modified_Date = DateTime.Now;
            //////////////////                }
            //////////////////                else
            //////////////////                {
            //////////////////                    w.WarehouseItem.Add(new WarehouseItem()
            //////////////////                    {
            //////////////////                        WHS_WarehouseId_FK = w.Id
            //////////////////                        ,
            //////////////////                        Cat_ArticleId_FK = item.ArticleId
            //////////////////                        ,
            //////////////////                        Active = true
            //////////////////                        ,
            //////////////////                        Created_User = UserId
            //////////////////                        ,
            //////////////////                        Created_Date = DateTime.Now
            //////////////////                    });
            //////////////////                }
            //////////////////            }
            //////////////////        }
            //////////////////        else
            //////////////////        {
            //////////////////            if (item.Selected)
            //////////////////            {
            //////////////////                Articles.Add(new WarehouseItem()
            //////////////////                {
            //////////////////                    WHS_WarehouseId_FK = w.Id
            //////////////////                    ,
            //////////////////                    Cat_ArticleId_FK = item.ArticleId
            //////////////////                    ,
            //////////////////                    Active = true
            //////////////////                    ,
            //////////////////                    Created_User = UserId
            //////////////////                    ,
            //////////////////                    Created_Date = DateTime.Now
            //////////////////                });
            //////////////////            }
            //////////////////        }
            //////////////////    }

            //////////////////}

            //////////////////if (w.WarehouseItem != null && w.WarehouseItem.Count() < 1)
            //////////////////    w.WarehouseItem = Articles;

            #endregion

            if (New)
            {
                string NF = "1" + w.Code + DateTime.Now.ToString("yyMM") + "0001";
                w.POS_NextFolio = Convert.ToDouble(NF);
                w.Created_User = UserId;
                w.Created_Date = DateTime.Now;
            }
            else
            {
                w.Modified_User = UserId;
                w.Modified_Date = DateTime.Now;
            }
        }

        public static void AddWarehousePT(this Warehouse w, CompanyDefaultVM vm, int CompanyId, int AccountId, int UserId)
        {
            w.Cat_CompanyId_FK = CompanyId;
            w.Code = vm.PT_WHS_Code;
            w.Name = vm.PT_WHS_Name;
            w.Active = true;
            w.InitialReceipt = vm.PT_WHS_InitialReceipt.Value;
            w.InitialLot = vm.PT_WHS_InitialLot.Value;
            w.Sys_TypeWarehouseId_FK = 1;
            w.Cat_AccountId_FK = AccountId; 

            #region Address

            w.Cat_CityId_FK = vm.PT_WHS_CityId.Value;
            w.Street = vm.PT_WHS_Street;
            w.OutdoorNumber = vm.PT_WHS_OutdoorNumber;
            w.InteriorNumber = vm.PT_WHS_InteriorNumber;
            w.ReferenceStreet = vm.PT_WHS_ReferenceStreet;
            w.Colony = vm.PT_WHS_Colony;
            w.PostalCode = vm.PT_WHS_PostalCode.Value;
            w.PhoneNumber = vm.PT_WHS_PhoneNumber;

            #endregion

            #region Type Product

            ICollection<WarehouseTypeProduct> NewTypeProducs = new List<WarehouseTypeProduct>
            {
                new WarehouseTypeProduct
                {
                    Sys_TypeProductId_FK = 2
                    ,WHS_WarehouseId_FK = w.Id
                    ,Created_User = UserId
                    ,Created_Date = DateTime.Now
                }
            };

            w.WarehouseTypeProduct = NewTypeProducs;

            #endregion

            w.Created_User = UserId;
            w.Created_Date = DateTime.Now;
        }

        public static void AddWarehouseMP(this Warehouse w, CompanyDefaultVM vm, int CompanyId, int AccountId, int UserId)
        {
            w.Cat_CompanyId_FK = CompanyId;
            w.Code = vm.MP_WHS_Code;
            w.Name = vm.MP_WHS_Name;
            w.Active = true;
            w.InitialReceipt = vm.MP_WHS_InitialReceipt.Value;
            w.InitialLot = vm.MP_WHS_InitialLot.Value;
            w.Sys_TypeWarehouseId_FK = 2;
            w.Cat_AccountId_FK = AccountId; 

            #region Address

            w.Cat_CityId_FK = vm.MP_WHS_CityId.Value;
            w.Street = vm.MP_WHS_Street;
            w.OutdoorNumber = vm.MP_WHS_OutdoorNumber;
            w.InteriorNumber = vm.MP_WHS_InteriorNumber;
            w.ReferenceStreet = vm.MP_WHS_ReferenceStreet;
            w.Colony = vm.MP_WHS_Colony;
            w.PostalCode = vm.MP_WHS_PostalCode.Value;
            w.PhoneNumber = vm.MP_WHS_PhoneNumber;

            #endregion

            #region Type Product

            ICollection<WarehouseTypeProduct> NewTypeProducs = new List<WarehouseTypeProduct>
            {
                new WarehouseTypeProduct
                {
                    Sys_TypeProductId_FK = 1
                    ,WHS_WarehouseId_FK = w.Id
                    ,Created_User = UserId
                    ,Created_Date = DateTime.Now
                }
            };

            w.WarehouseTypeProduct = NewTypeProducs;

            #endregion

            w.Created_User = UserId;
            w.Created_Date = DateTime.Now;
        }

        public static void ActiveWarehouseItem(this WarehouseItem wi, bool Active, int UserId)
        {
            wi.Active = Active;

            wi.Modified_User = UserId;
            wi.Modified_Date = DateTime.Now;
        }

        public static void AddWarehouseItem(this WarehouseItem wi, int WarehouseId, int ArticleId, decimal Quantity, int UserId)
        {
            wi.WHS_WarehouseId_FK = WarehouseId;
            wi.Cat_ArticleId_FK = ArticleId;
            wi.Quantity = Quantity;
            wi.Active = true;

            wi.Created_User = UserId;
            wi.Created_Date = DateTime.Now;
        }

        public static void UpdateWarehouseLotItemValue(this Warehouse_LotItem wli, decimal NewValue, int UserId)
        {
            wli.CurrentQuantity = NewValue;

            if (wli.CurrentQuantity <= 0)
            {
                wli.Finished = true;
                if(wli.Warehouse_Ubication!=null)
                wli.Warehouse_Ubication.In_use = false;
            }
            else
                wli.Finished = false;

            wli.Modified_User = UserId;
            wli.Modified_Date = DateTime.Now;
        }

        public static void UpdateWarehouseLotItemFromClosePlanning(this Warehouse_LotItem wli, decimal NewValue, decimal UnitCost, int UserId)
        {
            wli.CurrentQuantity = NewValue;

            if (NewValue <= 0)
            {
                wli.Finished = true; 
                if (wli.Warehouse_Ubication != null)
                    wli.Warehouse_Ubication.In_use = false;
            }
            else
                wli.Finished = false;

            wli.Warehouse_Lot.IntegratedCost = true;
            wli.Warehouse_Lot.UnitCost = UnitCost;

            wli.Modified_User = UserId;
            wli.Modified_Date = DateTime.Now;
            wli.Warehouse_Lot.Modified_User = UserId;
            wli.Warehouse_Lot.Modified_Date = DateTime.Now;
        }

        public static void ChangeShelfLotItem(this Warehouse_LotItem wli, string Shelf, int UserId)
        {
            wli.Shelf = Shelf;

            wli.Modified_User = UserId;
            wli.Modified_Date = DateTime.Now;
        }

        public static void ConsolidatedLotItem(this Warehouse_LotItem wli, bool? Consolidated, int UserId)
        {
            wli.Consolidated = Consolidated;

            wli.Modified_User = UserId;
            wli.Modified_Date = DateTime.Now;
        }

        public static void ChangeQuantityWarehouseItem(this WarehouseItem wi, decimal NewQuantity, int UserId)
        {
            wi.Quantity = NewQuantity;
            wi.Active = true;
            
            wi.Modified_User = UserId;
            wi.Modified_Date = DateTime.Now;
        }

        public static void AddWarehouseHistorical(this Warehouse_Historical wh, Warehouse_LotItem wli, int TypeMovementId, int OperationId, decimal Initial, decimal Movement, bool Sum, int UserId, int Folio, decimal GeneralInitial, decimal CurrentAverageCost, decimal NewAverageCost, string ExtraInfo="")
        {
            wh.WHS_WarehouseLotItemId_FK = wli.Id;
            wh.Sys_HistoricalTypeMovementId_FK = TypeMovementId;
            wh.OperationId = OperationId;
            wh.Folio = Folio;
            wh.Initial = Initial;
            wh.GeneralInitial = GeneralInitial;
            wh.CurrentAverageCost = CurrentAverageCost;
            wh.NewAverageCost = NewAverageCost;
            wh.Ubication = wli.Warehouse_Ubication == null ? "" : (wli.Warehouse_Ubication.Ubication_X + wli.Warehouse_Ubication.Ubication_Y + wli.Warehouse_Ubication.Ubication_Z);
            wh.ExtraInfo = ExtraInfo;
            
            if (Sum)
            {
                wh.Movement = Movement;
                wh.Balance = Initial + Movement;
                wh.GeneralBalance = GeneralInitial + Movement;
            }
            else
            {
                wh.Movement = -(Movement);
                wh.Balance = Initial - Movement;
                wh.GeneralBalance = GeneralInitial - Movement;
            }

            wh.Created_Date = DateTime.Now;
            wh.Created_User = UserId;
        }

        public static void AddWarehouseHistorical(this Warehouse_Historical wh, WarehouseItem wi, int TypeMovementId, int OperationId, decimal Initial, decimal Movement, bool Sum, int UserId, int Folio, decimal GeneralInitial, decimal CurrentAverageCost, decimal NewAverageCost, string ExtraInfo = "")
        {
            //wh.WHS_WarehouseLotItemId_FK = wi.Id;
            wh.WHS_WarehouseItemId_FK = wi.Id;
            wh.Sys_HistoricalTypeMovementId_FK = TypeMovementId;
            wh.OperationId = OperationId;
            wh.Folio = Folio;
            wh.Initial = Initial;
            wh.GeneralInitial = GeneralInitial;
            wh.CurrentAverageCost = CurrentAverageCost;
            wh.NewAverageCost = NewAverageCost;
            //wh.Ubication = wi.Warehouse_Ubication == null ? "" : (wi.Warehouse_Ubication.Ubication_X + wi.Warehouse_Ubication.Ubication_Y + wi.Warehouse_Ubication.Ubication_Z);
            wh.ExtraInfo = ExtraInfo;

            if (Sum)
            {
                wh.Movement = Movement;
                wh.Balance = Initial + Movement;
                wh.GeneralBalance = GeneralInitial + Movement;
            }
            else
            {
                wh.Movement = -(Movement);
                wh.Balance = Initial - Movement;
                wh.GeneralBalance = GeneralInitial - Movement;
            }

            wh.Created_Date = DateTime.Now;
            wh.Created_User = UserId;
        }
        public static void UpdateWarehouseReserved(this Warehouse_Reserved r, int LotItemId, decimal Movement, decimal Initial, int TypeMovementId, int OperationId, int UserId, bool Create, bool Sum, dynamic Folio)
        {
            if (Sum)
                r.Quantity += Movement;
            else
                r.Quantity -= Movement;

            if (Create)
            {
                r.WHS_WarehouseLotItemId_FK = LotItemId;
                r.Created_Date = DateTime.Now;
                r.Created_User = UserId;
            }
            else
            {
                r.Modified_Date = DateTime.Now;
                r.Modified_User = UserId;
            }

            r.Quantity = r.Quantity < 0 ? 0 : r.Quantity;

            Warehouse_Reserved_Historical _Historical = new Warehouse_Reserved_Historical
            {
                Folio =string.Format("{0}", Folio),
            };

            if (Sum)
            {
                _Historical.Warehouse_ReservedId_FK = r.WHS_WarehouseLotItemId_FK;
                _Historical.Sys_HistoricalTypeMovementId_FK = TypeMovementId;
                _Historical.OperationId = OperationId;
                _Historical.Initial = Initial;
                _Historical.Movement = Movement;
                _Historical.Balance = r.Quantity;
                _Historical.Created_Date = DateTime.Now;
                _Historical.Created_User = UserId;
            }
            else
            {
                _Historical.Warehouse_ReservedId_FK = r.WHS_WarehouseLotItemId_FK;
                _Historical.Sys_HistoricalTypeMovementId_FK = TypeMovementId;
                _Historical.OperationId = OperationId;
                _Historical.Initial = Initial;
                _Historical.Movement = -(Movement);
                _Historical.Balance = r.Quantity;
                _Historical.Created_Date = DateTime.Now;
                _Historical.Created_User = UserId;
            }

            if (r.Warehouse_Reserved_Historical == null || r.Warehouse_Reserved_Historical.Count == 0)
            {
                ICollection<Warehouse_Reserved_Historical> Historicals = new List<Warehouse_Reserved_Historical>
                {
                    _Historical
                };

                r.Warehouse_Reserved_Historical = Historicals;
            }
            else
                r.Warehouse_Reserved_Historical.Add(_Historical);
        }

        public static void UpdateOnlyWarehouseReserved(this Warehouse_Reserved r, int LotItemId, decimal Movement, decimal Initial, int TypeMovementId, int OperationId, int UserId, bool Create, bool Sum, dynamic Folio)
        {
            if (Sum)
                r.Quantity += Movement;
            else
                r.Quantity -= Movement;

            if (Create)
            {
                r.WHS_WarehouseLotItemId_FK = LotItemId;
                r.Created_Date = DateTime.Now;
                r.Created_User = UserId;
            }
            else
            {
                r.Modified_Date = DateTime.Now;
                r.Modified_User = UserId;
            }

           
        }

        public static void AddWarehouseLot(this Warehouse_Lot wl, IEnumerable<ReceptionItemVM> vm, bool? ImportType, bool IntegratedCost, int WarehouseItemId, int Lot, int FolioLotItem, int UserId)
        {
            wl.WHS_WarehouseItemId_FK = WarehouseItemId;
            wl.Lot = Lot;
            wl.UnitCost = vm.FirstOrDefault().UnitCost;

            if (ImportType == true)
                wl.TemporaryImport = true;
            else
                wl.TemporaryImport = false;

            if (IntegratedCost == true)
                wl.IntegratedCost = false;
            else
                wl.IntegratedCost = true;

            ICollection<Warehouse_LotItem> Items = new List<Warehouse_LotItem>();
            foreach (var item in vm)
            {
                //if(item.ItemBarcodeData!=null && item.ItemBarcodeData.Count > 0)
                //{
                //    item.BoxAverageWeight = item.ItemBarcodeData.Sum(a => a.Weight).Value / item.ItemBarcodeData.Count;
                //}
                
                item.NoSerie = item.NoSerie ?? "";
                List<string> ListSerie = item.NoSerie.Split(',').ToList();
                List<string> ListIMEI2 = item.IMEI2 == null ? new List<string>() : item.IMEI2.Split(',').ToList();
                if (ListSerie.Any(a=> string.IsNullOrEmpty(a) || string.IsNullOrWhiteSpace(a)))
                     ListSerie.RemoveAll(a => string.IsNullOrEmpty(a) || string.IsNullOrWhiteSpace(a)); 

                if(ListIMEI2.Any(a => string.IsNullOrEmpty(a) || string.IsNullOrWhiteSpace(a)))
                    ListIMEI2.RemoveAll(a => string.IsNullOrEmpty(a) || string.IsNullOrWhiteSpace(a));

                if (ListSerie.Count != 0)
                {
                    int index = 0;
                    foreach (var serie in ListSerie)
                    {
                        Warehouse_LotItem NewLotItem = new Warehouse_LotItem
                        {
                            WHS_WarehouseLotId_FK = wl.Id
                            ,
                            Folio = FolioLotItem
                            ,
                            Quantity = 1
                            ,
                            CurrentQuantity = 1
                            ,
                            Shelf = item.ArticleService ? item.Shelf ?? "" : "A1"
                            ,
                            Finished = false
                            ,
                            NoSerie = ListIMEI2.Count() == 0 ? serie : (serie + "," + ListIMEI2[index]).Trim().Replace(".", "")
                            ,
                            Serial = null
                            ,
                            ExpireDate = item.ExpireDate
                            ,
                            PackingDate = item.PackingDate
                            ,
                            Created_User = UserId
                            ,
                            Created_Date = DateTime.Now
                        };
                        Items.Add(NewLotItem);
                        FolioLotItem++;
                        index++;

                    }
                }
                else
                {
                    Warehouse_LotItem NewLotItem = new Warehouse_LotItem
                    {
                        WHS_WarehouseLotId_FK = wl.Id
                        ,
                        Folio = FolioLotItem
                        ,
                        Quantity = item.ToReceive.Value
                        ,
                        CurrentQuantity = item.ToReceive.Value
                        ,
                        Shelf = item.ArticleService ? item.Shelf ?? "" : "A1"
                        ,
                        Finished = false
                        ,
                        NoSerie = item.NoSerie
                        ,
                        Serial = null
                        ,
                        ExpireDate = item.ExpireDate
                        ,
                        PackingDate =  item.PackingDate
                        ,
                        Created_User = UserId
                        ,
                        Created_Date = DateTime.Now,
                        BoxAverangeWeight = item.BoxAverageWeight,
                    };
                    Items.Add(NewLotItem);
                    FolioLotItem++;
                }
            }
            wl.Warehouse_LotItem = Items;

            wl.Created_User = UserId;
            wl.Created_Date = DateTime.Now;
        }
        public static void AddWarehouseLot(this Warehouse_Lot wl, Warehouse_LotItem LotItem, int WarehouseItemId, int Lot, int FolioLotItem, int? LotItemParentId, decimal Quantity, string NewShelf, int UserId)
        {
            wl.WHS_WarehouseItemId_FK = WarehouseItemId;
            wl.Lot = LotItem.Warehouse_Lot.Lot;
            wl.TemporaryImport = LotItem.Warehouse_Lot.TemporaryImport;
            wl.IntegratedCost = LotItem.Warehouse_Lot.IntegratedCost;
            wl.UnitCost = LotItem.Warehouse_Lot.UnitCost; 

            ICollection<Warehouse_LotItem> Items = new List<Warehouse_LotItem>
            {
                new Warehouse_LotItem()
                {
                    WHS_WarehouseLotId_FK = wl.Id
                    ,Folio = FolioLotItem
                    ,Quantity = LotItem.Quantity
                    ,CurrentQuantity = Quantity
                    ,Shelf = NewShelf
                    ,Finished = false
                    ,Serial = null
                    ,ExpireDate = LotItem.ExpireDate
                    ,WHS_WarehouseLotItem_ParentId_FK = LotItem.Id
                    ,Created_User = UserId
                    ,Created_Date = DateTime.Now
                    ,NoSerie = LotItem.NoSerie
                }
            };

            wl.Warehouse_LotItem = Items;

            wl.Created_User = UserId;
            wl.Created_Date = DateTime.Now;
        }

        public static void AddWarehouseLot(this Warehouse_Lot wl, int WarehouseItemId, int Lot,bool TemporaryImport,bool IntegratedCost,decimal UnitCost, int UserId)
        {
            wl.WHS_WarehouseItemId_FK = WarehouseItemId;
            wl.Lot = Lot;
            wl.TemporaryImport = TemporaryImport;
            wl.IntegratedCost = IntegratedCost;
            wl.UnitCost = UnitCost;
            wl.Created_User = UserId;
            wl.Created_Date = DateTime.Now;
        }


        public static void AddWarehouseLot(this Warehouse_Lot wl, int WarehouseItemId, int Lot, int FolioLotItem, int UserId, decimal? BoxAverangeWeight = null)
        {
            wl.WHS_WarehouseItemId_FK = WarehouseItemId;
            wl.Lot = Lot;
            wl.TemporaryImport = false;
            wl.UnitCost = 0;
            wl.IntegratedCost = false;

            ICollection<Warehouse_LotItem> Items = new List<Warehouse_LotItem>
            {
                new Warehouse_LotItem()
                {
                    WHS_WarehouseLotId_FK = wl.Id
                    ,Folio = FolioLotItem
                    ,Quantity = 0
                    ,CurrentQuantity = 0
                    ,Shelf = "PTA1"
                    ,Finished = false
                    ,Serial = null
                    ,ExpireDate = DateTime.Now.AddYears(2)
                    ,Created_User = UserId
                    ,Created_Date = DateTime.Now
                    ,BoxAverangeWeight = BoxAverangeWeight
                }
            };

            wl.Warehouse_LotItem = Items;

            wl.Created_User = UserId;
            wl.Created_Date = DateTime.Now;
        }

        public static void WarehouseLotIntegratedCost(this Warehouse_Lot wl, int UserId)
        {
            wl.IntegratedCost = true;

            wl.Modified_User = UserId;
            wl.Modified_Date = DateTime.Now;
        }

        public static void AddAdjust(this Adjust a, int Folio, Warehouse_LotItem vm, bool National, decimal AverageCost, decimal NewQuantity, int CompanyId, int UserId)
        {
            a.Cat_CompanyId_FK = CompanyId;
            a.Folio = Folio;
            a.WHS_WarehouseLotItemId_FK = vm.Id;
            a.National = National;
            a.CurrentQuantity = vm.CurrentQuantity;
            a.NewQuantity = NewQuantity;
            a.AverageCost = AverageCost;

            a.Created_User = UserId;
            a.Created_Date = DateTime.Now;
        }

        public static void AddTransfer(this Transfer t, int Folio, int StartLotItemId, int EndLotItemId, decimal Quantity, int CompanyId, int UserId)
        {
            t.Cat_CompanyId_FK = CompanyId;
            t.Folio = Folio;
            t.WHS_Start_WarehouseLotItemId_FK = StartLotItemId;
            t.WHS_End_WarehouseLotItemId_FK = EndLotItemId;
            t.Admin_UserId_FK = UserId;
            t.Quantity = Quantity;

            t.Created_User = UserId;
            t.Created_Date = DateTime.Now;
        }

        public static void AddConvert(this ConvertMP t, int Folio, int StartLotItemId, int EndLotItemId, decimal Quantity, int CompanyId, int UserId)
        {
            t.Cat_CompanyId_FK = CompanyId;
            t.Folio = Folio;
            t.WHS_Start_WarehouseLotItemId_FK = StartLotItemId;
            t.WHS_End_WarehouseLotItemId_FK = EndLotItemId;
            t.Admin_UserId_FK = UserId;
            t.Quantity = Quantity;

            t.Created_User = UserId;
            t.Created_Date = DateTime.Now;
        }

        #region DocumentWarehouse
        public static void UpdateDocumentWarehouse(this DocumentWarehouse dw, DocumentWarehouseVM vm, int Folio, int CompanyId, int UserId, bool New)
        {
            dw.Cat_LocationId_FK = vm.LocationId.Value;
            dw.Cat_DepartmentId_FK = vm.DepartmentId.Value;
            dw.WHS_WarehouseId_FK = vm.WarehouseId.Value;
            dw.Pln_PlanningHeadId_FK = vm.PlanningHeadId;
            dw.MA_MaintenanceId_FK = vm.MaintenanceId;
            dw.Observations = vm.Observations;

            ICollection<DocumentWarehouseItem> Items = new List<DocumentWarehouseItem>();
            if (vm.Item != null)
            {
                foreach (var item in vm.Item)
                    Items.Add(new DocumentWarehouseItem()
                    {
                        DcW_DocumentWarehouseId_FK = dw.Id
                        ,
                        Cat_ArticleId_FK = item.ArticleId.Value
                        ,
                        Quantity = item.Quantity.Value
                        ,
                        Observations = item.Observations
                        ,
                        Created_User = UserId
                        ,
                        Created_Date = DateTime.Now
                    });

                dw.DocumentWarehouseItem = Items;
            }

            if (New)
            {
                dw.Folio = Folio;
                dw.Sys_DocumentWarehouseStatusId_FK = 1;
                dw.Cat_CompanyId_FK = CompanyId;

                dw.Created_User = UserId;
                dw.Created_Date = DateTime.Now;
            }
            else
            {
                dw.Modified_User = UserId;
                dw.Modified_Date = DateTime.Now;
            }
        }

        public static void AddDocumentWarehouseFromPrgram(this DocumentWarehouse dw, IEnumerable<PlanningMaterial> vm, Location Location, int HeadId, int Folio, int CompanyId, int UserId, bool New)
        {
            dw.Cat_LocationId_FK = Location.Id;
            dw.Cat_DepartmentId_FK = null;
            dw.WHS_WarehouseId_FK = Location.WHS_Warehouse_MPId_FK;
            dw.Pln_PlanningHeadId_FK = HeadId;
            dw.Observations = "";

            ICollection<DocumentWarehouseItem> Items = new List<DocumentWarehouseItem>();
            if (vm != null)
            {
                foreach (var item in vm)
                    Items.Add(new DocumentWarehouseItem()
                    {
                        DcW_DocumentWarehouseId_FK = dw.Id
                        ,
                        Cat_ArticleId_FK = item.Cat_ArticleId_FK
                        ,
                        Quantity = item.QtyPize
                        ,
                        Observations = ""
                        ,
                        Created_User = UserId
                        ,
                        Created_Date = DateTime.Now
                    });

                dw.DocumentWarehouseItem = Items;
            }

            if (New)
            {
                dw.Folio = Folio;
                dw.Sys_DocumentWarehouseStatusId_FK = 1;
                dw.Cat_CompanyId_FK = CompanyId;

                dw.Created_User = UserId;
                dw.Created_Date = DateTime.Now;
            }
            else
            {
                dw.Modified_User = UserId;
                dw.Modified_Date = DateTime.Now;
            }
        }

        public static void AddDocumentWarehouseFromSample(this DocumentWarehouse dw, IEnumerable<SampleApplicationMaterial> vm, Location Location, int HeadId, int Folio, int CompanyId, int UserId, bool New, string Observation, int? Dept)
        {
            dw.Cat_LocationId_FK = Location.Id;
            dw.Cat_DepartmentId_FK = Dept;
            dw.WHS_WarehouseId_FK = Location.WHS_Warehouse_MPId_FK;
            dw.Observations = Observation;
            dw.SA_SampleId_FK = HeadId;

            ICollection<DocumentWarehouseItem> Items = new List<DocumentWarehouseItem>();
            if (vm != null)
            {
                foreach (var item in vm)
                    Items.Add(new DocumentWarehouseItem()
                    {
                        DcW_DocumentWarehouseId_FK = dw.Id
                        ,
                        Cat_ArticleId_FK = item.ArticleId_FK
                        ,
                        Quantity = item.ConsumedAmount.Value
                        ,
                        Observations = ""
                        ,
                        Created_User = UserId
                        ,
                        Created_Date = DateTime.Now
                    });

                dw.DocumentWarehouseItem = Items;
            }

            if (New)
            {
                dw.Folio = Folio;
                dw.Sys_DocumentWarehouseStatusId_FK = 1;
                dw.Cat_CompanyId_FK = CompanyId;

                dw.Created_User = UserId;
                dw.Created_Date = DateTime.Now;
            }
            else
            {
                dw.Modified_User = UserId;
                dw.Modified_Date = DateTime.Now;
            }
        }

        public static void CancelDocumentWarehouse(this DocumentWarehouse dw, int UserId)
        {
            dw.Sys_DocumentWarehouseStatusId_FK = 3;
            dw.Modified_User = UserId;
            dw.Modified_Date = DateTime.Now;
        }

        public static void SupplyDocumentWarehouse(this DocumentWarehouse dw, int UserId)
        {
            dw.Sys_DocumentWarehouseStatusId_FK = 2;
            dw.Modified_User = UserId;
            dw.Modified_Date = DateTime.Now;
        }

        public static void AddDocumentWarehouseItemLot(this DocumentWarehouseItemLot dwil, int DocumentWarehouseId, int LotItemId, decimal Quantity, decimal AverageCost, int UserId)
        {
            dwil.DcW_DocumentWarehouseItemId_FK = DocumentWarehouseId;
            dwil.WHS_WarehouseLotItemId_FK = LotItemId;
            dwil.Quantity = Quantity;
            dwil.AverageCost = AverageCost;

            dwil.Created_User = UserId;
            dwil.Created_Date = DateTime.Now;

        }

        public static void AddReturnDocumentWarehouse(this ReturnDocumentWarehouse rdw, ReturnDocumentWarehouseVM vm, int Folio, int UserId)
        {
            rdw.DcW_DocumentWarehouseId_FK = vm.DocumentWarehouseId;
            rdw.Folio = Folio;

            ICollection<ReturnDocumentWarehouseItem> Items = new List<ReturnDocumentWarehouseItem>();
            foreach (var item in vm.Item.Where(a => a.ToReturn != null && a.ToReturn > 0))
            {
                Items.Add(new ReturnDocumentWarehouseItem()
                {
                    DcW_ReturnDocumentWarehouseId_FK = rdw.Id
                    ,
                    DcW_DocumentWarehouseItemLotId_FK = item.Id
                    ,
                    Quantity = item.ToReturn.Value
                    ,
                    Created_User = UserId
                    ,
                    Created_Date = DateTime.Now
                });
            }
            rdw.ReturnDocumentWarehouseItem = Items;

            rdw.Created_User = UserId;
            rdw.Created_Date = DateTime.Now;
        }
        #endregion

        #region Mass Transfer

        public static void AddMassTransfer(this MassTransfer mt, MassTransferVM vm, int Folio, int CompanyId, int UserId)
        {
            mt.Cat_CompanyId_FK = CompanyId;
            mt.Folio = Folio;
            mt.Sys_MassTransferStatusId_FK = 1;
            mt.WHS_Start_WarehouseId_FK = vm.Warehouse_Start_Id.Value;
            mt.WHS_End_WarehouseId_FK = vm.Warehouse_End_Id.Value;
            mt.Sys_TypeMassTransferId_FK = vm.TypeMassTransferId.Value;
            mt.Created_User = UserId;
            mt.Created_Date = DateTime.Now;
            mt.Cat_TypeInvoiceProviderId_FK = vm.TypeInvoiceId;

            
        }

        public static void ToReceiveMassTransfer(this MassTransfer mt, bool WithDifference, int UserId)
        {
            if (WithDifference)
                mt.Sys_MassTransferStatusId_FK = 3;
            else
                mt.Sys_MassTransferStatusId_FK = 2;

            mt.Modified_User = UserId;
            mt.Modified_Date = DateTime.Now;
        }

        public static void ToReceiveMassTransferItem(this MassTransferItem mti, MassTransferItemVM vm, int LotItemId, int UserId)
        {
            mti.RealQuantity = (vm.ToReceive==null?0: vm.ToReceive.Value);
            mti.Difference = mti.Quantity - mti.RealQuantity;

            mti.WHS_End_WarehouseLotItemId_FK = LotItemId == 0 ? null : (int?)LotItemId;

            mti.Modified_User = UserId;
            mti.Modified_Date = DateTime.Now;
        }

        public static void ReceivedMassTransfer(this MassTransfer mt, bool WithDifference, int UserId)
        {
            if (WithDifference)
                mt.Sys_MassTransferStatusId_FK = 3;
            else
                mt.Sys_MassTransferStatusId_FK = 2;

            mt.Admin_Received_UserId_FK = UserId;
            mt.Received_Date = DateTime.Now;
        }

        public static void ReconcileMassTransfer(this MassTransfer mt, int UserId)
        {
            mt.Sys_MassTransferStatusId_FK = 4;

            mt.Admin_Adjust_UserId_FK = UserId;
            mt.Adjust_Date = DateTime.Now;
        }

        public static void ReconcileMassTransfer(this MassTransferAdjustment mta, MassTransferItemVM vm, int UserId)
        {
            mta.Tran_MassTransferItemId_FK = vm.Id.Value;
            mta.Return = vm.Action.Value;
            mta.Cat_ReasonId_FK = vm.ReasonId;
            mta.Comments = vm.Comments;

            mta.Created_User = UserId;
            mta.Created_Date = DateTime.Now;
        }

        #endregion

        #region Do Inventory

        public static void AddInventory(this Inventory i, IEnumerable<Warehouse_LotItem> wli, int WarehouseId, int Folio, int TypeInventory, int UserId)
        {
            i.Folio = Folio;
            i.WHS_WarehouseId_FK = WarehouseId;
            i.Sys_InventoryStatusId_FK = 1;
            i.Sys_TypeInventoryId_FK = TypeInventory;

            i.Created_User = UserId;
            i.Created_Date = DateTime.Now;

            if (wli != null && wli.Count() > 0)
            {
                ICollection<InventoryItem> Items = new List<InventoryItem>();
                foreach (var item in wli.Where(a => a.CurrentQuantity > 0))
                {
                    var LotItemParent = Utilities.GetLotItemParent(item);

                    Items.Add(new InventoryItem()
                    {
                        Inv_InventoryId_FK = i.Id
                        ,
                        WHS_WarehouseLotItem_OriginalId_FK = item.Id
                        ,
                        WHS_WarehouseLotItem_ParentId_FK = LotItemParent.Id
                        ,
                        CurrentQuantity = item.CurrentQuantity
                        ,
                        Created_User = UserId
                        ,
                        Created_Date = DateTime.Now
                    });
                }

                i.InventoryItem = Items;
            }
        }

        public static void FinalInventory(this Inventory i, int UserId)
        {
            i.Sys_InventoryStatusId_FK = 5;

            i.Modified_User = UserId;
            i.Modified_Date = DateTime.Now;
        }

        public static void UpdateCount(this InventoryCount ic, Warehouse_LotItem wli, int InventoryId, string Shelf, int Count, decimal Quantity, int UserId, decimal? AverageCost, decimal? CurrentQuantity, bool New, decimal? Price)
        {
            if (New)
            {
                ic.Shelf = Shelf;
                ic.Inv_InventoryId_FK = InventoryId;
                ic.WHS_WarehouseLotItemId_FK = wli.Id;

                ic.Created_User = UserId;
                ic.Created_Date = DateTime.Now;

                ic.Price = Price;
            }
            else
            {
                ic.Modified_User = UserId;
                ic.Modified_Date = DateTime.Now;
            }

            switch (Count)
            {
                case 1:
                    ic.Count1 = ic.Count1 == null ? Quantity : ic.Count1 + Quantity;
                    ic.UserId_FK_Count1 = UserId;
                    ic.Date_Count1 = DateTime.Now;
                    break;
                case 2:
                    ic.Count2 = ic.Count2 == null ? Quantity : ic.Count2 + Quantity;
                    ic.UserId_FK_Count2 = UserId;
                    ic.Date_Count2 = DateTime.Now;
                    break;
                case 3:
                    ic.Count3 = ic.Count3 == null ? Quantity : ic.Count3 + Quantity;
                    ic.UserId_FK_Count3 = UserId;
                    ic.Date_Count3 = DateTime.Now;
                    break;
                case 4:
                    ic.CountFinal = Quantity;
                    ic.UserId_FK_CountFinal = UserId;
                    ic.Date_CountFinal = DateTime.Now;
                    ic.AverageCost = AverageCost;
                    ic.CurrentQuantity = CurrentQuantity;
                    break;
                case 5:
                    ic.Count1 =  Quantity;
                    ic.UserId_FK_Count1 = UserId;
                    ic.Date_Count1 = DateTime.Now;
                    break;
            }
        }





        #region pos

        public static void UpdateCountPOS(this InventoryCount ic, int InventoryId, string Shelf, int Count, decimal Quantity, int UserId, decimal? AverageCost, decimal? CurrentQuantity, bool New, decimal? Price, int? WarehouseItem, Warehouse_LotItem wli = null)
        {
            if (New)
            {
                ic.Shelf = Shelf;
                ic.Inv_InventoryId_FK = InventoryId;
                ic.WHS_WarehouseLotItemId_FK = wli?.Id; // Usando el operador de null conditional para acceder a Id si wli no es null

                ic.Created_User = UserId;
                ic.Created_Date = DateTime.Now;

                ic.Price = Price;
                ic.WHS_WarehouseItemId_FK = WarehouseItem;
            }
            else
            {
                ic.Modified_User = UserId;
                ic.Modified_Date = DateTime.Now;
            }


            if (Quantity!=0)
            {

                var QuantityReal = Quantity - (ic.Count1==null?0: ic.Count1);

                switch (Count)
                {
                    case 1:
                        ic.Count1 = ic.Count1 == null ? QuantityReal : ic.Count1 + QuantityReal;
                        ic.UserId_FK_Count1 = UserId;
                        ic.Date_Count1 = DateTime.Now;
                        break;
                    case 2:
                        ic.Count2 = ic.Count2 == null ? QuantityReal : ic.Count2 + QuantityReal;
                        ic.UserId_FK_Count2 = UserId;
                        ic.Date_Count2 = DateTime.Now;
                        break;
                    case 3:
                        ic.Count3 = ic.Count3 == null ? QuantityReal : ic.Count3 + QuantityReal;
                        ic.UserId_FK_Count3 = UserId;
                        ic.Date_Count3 = DateTime.Now;
                        break;
                    case 4:
                        ic.CountFinal = QuantityReal;
                        ic.UserId_FK_CountFinal = UserId;
                        ic.Date_CountFinal = DateTime.Now;
                        ic.AverageCost = AverageCost;
                        ic.CurrentQuantity = CurrentQuantity;
                        break;
                    case 5:
                        ic.Count1 = QuantityReal;
                        ic.UserId_FK_Count1 = UserId;
                        ic.Date_Count1 = DateTime.Now;
                        break;
                }

            }
            else
            {
                ic.Count1 =  Quantity;
            }

          
        }


        #endregion

        public static void FinalCount(this InventoryCount ic, decimal FinalCount, int UserId)
        {
            ic.CountFinal = FinalCount;

            ic.Modified_User = UserId;
            ic.Modified_Date = DateTime.Now;

        }

        public static void CloseCount(this Inventory i, int Count, int UserId)
        {
            i.Modified_User = UserId;
            i.Modified_Date = DateTime.Now;

            switch (Count)
            {
                case 1:
                    i.Sys_InventoryStatusId_FK = 2;
                    break;
                case 2:
                    i.Sys_InventoryStatusId_FK = 3;
                    break;
                case 3:
                    i.Sys_InventoryStatusId_FK = 4;
                    break;
            }
        }


        #region InventoryDifference

        public static void UpdateInventoryDifference( this InventoryDifference id, 
            int InventoryId,
            int? Groupid,
            int? SubGroupId,
            decimal? MissingMoney,
            decimal? SpareMoney,
            decimal ToPay,
            int UserId, 
            bool create,
            int? CatMisingId,
            decimal? Count
            )
        {
            id.Inv_InventoryId_FK = InventoryId;
            id.GroupId_FK = Groupid;
            id.SubGroupId_FK = SubGroupId;
            id.MissingMoney = MissingMoney;
            id.SpareMoney = SpareMoney;
            id.ToPay = ToPay;
            id.Cat_MissingId_FK = CatMisingId;
            id.TotalCountPices = Count;

            if (create)
            {
                id.Created_User = UserId;
                id.Created_Date = DateTime.Now;
            }
            else
            {
                id.Modified_User = UserId;
                id.Modified_Date = DateTime.Now;
            }
        }


        #endregion


        public static void AddInventoryPOS(this Inventory i, IEnumerable<Warehouse_LotItem> wli, int WarehouseId, int Folio, int TypeInventory, int UserId, bool IsAudit, DateTime? TimeByZone)
        {
            i.Folio = Folio;
            i.WHS_WarehouseId_FK = WarehouseId;
            i.Sys_InventoryStatusId_FK = 1;
            i.Sys_TypeInventoryId_FK = TypeInventory;

            i.Created_User = UserId;
            i.Created_Date = DateTime.Now;


            ///unicamente los seriados // inventoryItem
            if (wli != null && wli.Any())
            {
                ICollection<InventoryItem> Items = new List<InventoryItem>();

                foreach (var item in wli)
                {




                    var totalQuantity = item.CurrentQuantity + (item.Warehouse_Reserved?.Quantity ?? 0);

                    // solamenet entraran los 0 que tngan algo reservado
                    if (item.CurrentQuantity > 0 || (item.Warehouse_Reserved?.Quantity ?? 0) > 0)
                    {
                        var LotItemParent = Utilities.GetLotItemParent(item);

                        Items.Add(new InventoryItem()
                        {
                            Inv_InventoryId_FK = i.Id,
                            WHS_WarehouseLotItem_OriginalId_FK = item.Id,
                            WHS_WarehouseLotItem_ParentId_FK = LotItemParent.Id,
                            CurrentQuantity = totalQuantity,
                            Created_User = UserId,
                            Created_Date = DateTime.UtcNow
                        });
                    }
                }

                i.InventoryItem = Items;
            }
   

        }


        #endregion

        #region Consolidated

        public static void AddConsolidated(this Consolidated c, ConsolidatedVM vm, int Folio, int CompanyId, int UserId)
        {
            c.Cat_CompanyId_FK = CompanyId;
            c.Folio = Folio;
            c.WHS_WarehouseId_FK = vm.WarehouseId.Value;
            c.Cat_ArticleId_FK = vm.ArticleId.Value;
            c.Active = true;

            ICollection<ConsolidatedItem> Items = new List<ConsolidatedItem>();
            if (vm.Item != null)
            {
                foreach (var item in vm.Item)
                    Items.Add(new ConsolidatedItem()
                    {
                        WHS_ConsolidatedId_FK = c.Id
                        ,WHS_WarehouseLotItemId_FK = item.LotItemId
                        ,Created_User = UserId
                        ,Created_Date = DateTime.Now
                    });
            }
            c.ConsolidatedItem = Items;

            c.Created_User = UserId;
            c.Created_Date = DateTime.Now;
        }

        public static void CancelConsolidated(this Consolidated c, int UserId)
        {
            c.Active = false;

            c.Modified_User = UserId;
            c.Modified_Date = DateTime.Now;
        }

        #endregion


        #region Manifesto
        public static void AddWarehouseLotManifesto(this Warehouse_Lot wl, IEnumerable<ReceptionItemVM> vm, bool? ImportType, bool IntegratedCost, int WarehouseItemId, int Lot, int FolioLotItem, int UserId, decimal unitCost)
        {
            wl.WHS_WarehouseItemId_FK = WarehouseItemId;
            wl.Lot = Lot;
            wl.UnitCost = unitCost;

            if (ImportType == true)
                wl.TemporaryImport = true;
            else
                wl.TemporaryImport = false;

            if (IntegratedCost == true)
                wl.IntegratedCost = false;
            else
                wl.IntegratedCost = true;

            var itemGroup = GroupItemsById(vm);

            ICollection<Warehouse_LotItem> Items = new List<Warehouse_LotItem>();
            foreach (var item in itemGroup)
            {
                item.NoSerie = item.NoSerie ?? "";
                List<string> ListSerie = item.NoSerie.Split(',').ToList();
                if (ListSerie.Any(w => w == ""))
                { ListSerie.Remove(""); }

                if (ListSerie.Count != 0)
                {
                    foreach (var serie in ListSerie)
                    {
                        Warehouse_LotItem NewLotItem = new Warehouse_LotItem
                        {
                            WHS_WarehouseLotId_FK = wl.Id
                            ,
                            Folio = FolioLotItem
                            ,
                            Quantity = 1
                            ,
                            CurrentQuantity = 1
                            ,
                            Shelf =  item.Shelf == null ? "" : item.Shelf
                            ,
                            Finished = false
                            ,
                            NoSerie = serie
                            ,
                            Serial = null
                            ,
                            ExpireDate = (DateTime.Now).AddMonths(3)
                            ,
                            PackingDate = (DateTime.Now).AddMonths(3)
                            ,
                            Created_User = UserId
                            ,
                            Created_Date = DateTime.Now
                        };
                        Items.Add(NewLotItem);
                        FolioLotItem++;

                    }
                }
                else
                {
                    Warehouse_LotItem NewLotItem = new Warehouse_LotItem
                    {
                        WHS_WarehouseLotId_FK = wl.Id
                        ,
                        Folio = FolioLotItem
                        ,
                        Quantity = 1
                        ,
                        CurrentQuantity = 1
                        ,
                        Shelf =  item.Shelf == null ? "" : item.Shelf 
                        ,
                        Finished = false
                        ,
                        NoSerie = item.NoSerie
                        ,
                        Serial = null
                        ,
                        ExpireDate = (DateTime.Now).AddMonths(3)
                        ,
                        PackingDate = (DateTime.Now).AddMonths(3)
                        ,
                        Created_User = UserId
                        ,
                        Created_Date = DateTime.Now
                    };
                    Items.Add(NewLotItem);
                    FolioLotItem++;
                }
            }
            wl.Warehouse_LotItem = Items;

            wl.Created_User = UserId;
            wl.Created_Date = DateTime.Now;
        }


        //public static IEnumerable<ReceptionsManifiestoItemVM> GroupItemsById(IEnumerable<ReceptionsManifiestoItemVM> items)
        //{
        //    return items
        //        .GroupBy(i => i.ArticleId)
        //        .Select(g => new ReceptionsManifiestoItemVM
        //        {
        //            NumberBox = g.Sum(i => i.NumberBox)
        //        })
        //        .ToList();
        //}


        public static IEnumerable<ReceptionItemVM> GroupItemsById(IEnumerable<ReceptionItemVM> items)
        {

            return items;
        }


        #endregion




    }
}