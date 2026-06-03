using ITNS.ERP.Model;
using ITNS.ERP.Model.System.enums.Warehouse;
using ITNS.ERP.Web.Validations.Warehouses.MassTransfers;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace ITNS.ERP.Web.ViewModels.Warehouses.MassTransfers
{
    public class MassTransferVM : IValidatableObject
    {
        
        public int? Id { get; set; }
        public string Folio { get; set; }
        public int? StatusId { get; set; }
        public string StatusName { get; set; }
        public int? Warehouse_Start_Id { get; set; }
        public string Warehouse_Start { get; set; }
        public int? Warehouse_End_Id { get; set; }
        public string Warehouse_End { get; set; }
       
        public string Created_User { get; set; }
        public DateTime Created_Date { get; set; }
        public string Received_User { get; set; }
        public DateTime? Received_Date { get; set; }
        public string Adjust_User { get; set; }
        public DateTime? Adjust_Date { get; set; }
        public string Send_User { get; set; }
        public DateTime? Send_Date { get; set; }
       
        public bool Reception { get; set; }
        public bool Send { get; set; }

        public int? TypeInvoiceId { get; set; }
        public List<MassTransferItemVM> Item { get; set; }
        public List<MassTransferSolVM> ItemSol { get; set; }
        public List<MassTransferRetagVM> Retag { get; set; }

        public string Carrier { get; set; }
        public bool IsCarrier { get; set; }
        public bool InterCarrier { get; set; } = false;
        public string TrackingNumber { get; set; }
        public int? TypeMassTransferId { get; set; }
        public Enum_TypeMassTransfer _TypeMassTransfer { get; set; }
        public string TypeMassTransferName { get; set; }
        public bool MaxDay { get; set; }
        public decimal Complete { get; set; }
        public string TypeExpense { get; set; }
        public bool RequireInvoiceTraslate { get; set; }
        public int? Cfdi_InvoiceTransferId { get; set; }
        public bool IsInReception { get; set; }
        public int TotalArt { get; set; }
        public decimal? TotalSurt { get; set; }
        public decimal? TotalRec { get; set; }
        public bool DoingInventory { get; set; }
        public bool AnyItemSerialized { get; set; }
        public bool AnyItemNoSerialized { get; set; }
        public bool AnyItemSerialized_Solicitud { get; set; }
        public bool AnyItemNoSerialized_Solicitud { get; set; }
        public int? POSType { get; set; }
        public MassTransferVM(MassTransfer mt, List<int> WarehouseList = null, bool ToEdit=false)
        {
            this.IsInReception = mt.IsInReception;  
            this.TypeExpense = mt.TypeInvoiceProvider==null?"": mt.TypeInvoiceProvider.Name;
            this.TypeInvoiceId = mt.Cat_TypeInvoiceProviderId_FK;
            this.Id = mt.Id;
            this.Folio = string.Format("{0}{1}",mt.Company.CompanyStartFolio.PrefixMassTransfer,mt.Folio);
            this.StatusId = mt.Sys_MassTransferStatusId_FK;
            this.StatusName = mt.MassTransferStatus.Name;
            this.Warehouse_Start_Id = mt.WHS_Start_WarehouseId_FK;
            this.Warehouse_Start = string.Format("{0} | {1}", mt.Warehouse_Start.Code, mt.Warehouse_Start.Name);
            this.Warehouse_End_Id = mt.WHS_End_WarehouseId_FK;
            this.Warehouse_End = string.Format("{0} | {1}", mt.Warehouse_End.Code, mt.Warehouse_End.Name);
            this.Created_User = mt.User_Created.FullName;
            this.Created_Date = mt.Created_Date;
            this.TypeMassTransferId = mt.TypeMassTransfer.Id;
            this.TypeMassTransferName = mt.TypeMassTransfer.Name;
            
            if (mt.Admin_Received_UserId_FK != null)
            {
                this.Received_User = mt.User_Received.FullName;
                this.Received_Date = mt.Received_Date.Value;
            }

            if (mt.Admin_Adjust_UserId_FK != null)
            {
                this.Adjust_User = mt.User_Adjust.FullName;
                this.Adjust_Date = mt.Adjust_Date.Value;
            }

            if (mt.Admin_Send_UserId_FK != null)
            {
                this.Send_User = mt.User_Send.FullName;
                this.Send_Date = mt.Send_Date.Value;
            }

            if (mt.Cat_ProviderId_FK != null)
            {
                this.Carrier = mt.Provider.Name;
                this.IsCarrier = mt.Provider.Carrier;
                this.InterCarrier = mt.Provider.InterCarrier;
                this.TrackingNumber = mt.TrackingNumber;
                RequireInvoiceTraslate = true;
            }

            List<MassTransferItemVM> Lst_ItemsTransfer = new List<MassTransferItemVM>();
            if (mt.MassTransferItem != null)
            {
                if (mt.Company.CompanySystemAlteration.POSType == 2)
                {
                    foreach (var item in mt.MassTransferItem.OrderByDescending(o => o.Id))
                    {
                        var itemsTrasnfer = new MassTransferItemVM(item, ToEdit);

                        if (Lst_ItemsTransfer.Count() > 0)
                        {
                            var ExistLOT = Lst_ItemsTransfer.Where(a => a.LotItemFolio == itemsTrasnfer.LotItemFolio).FirstOrDefault(); ;
                            if (ExistLOT != null)
                            {
                                ExistLOT.Quantity += itemsTrasnfer.Quantity;
                                ExistLOT.lst_LotItemId.Add(int.Parse(itemsTrasnfer.LotItemId));
                                ExistLOT.LotItemId = JsonConvert.SerializeObject(ExistLOT.lst_LotItemId); //+= string.Format(", {0}", itemsTrasnfer.LotItemId);
                                ExistLOT.LST_Ids_OPs.Add(itemsTrasnfer.LST_Ids_OPs.FirstOrDefault());
                                ExistLOT.Ids_OP = JsonConvert.SerializeObject(ExistLOT.LST_Ids_OPs);
                            }
                            else
                                Lst_ItemsTransfer.Add(itemsTrasnfer);

                        }
                        else
                            Lst_ItemsTransfer.Add(itemsTrasnfer);
                    }
                }
                else
                {
                    foreach (var item in mt.MassTransferItem.OrderBy(o => o.Warehouse_LotItem_Start.Warehouse_Lot.WarehouseItem.Article.Name))
                    {
                        var itemsTrasnfer = new MassTransferItemVM(item, ToEdit);

                        if (Lst_ItemsTransfer.Count() > 0)
                        {
                            var ExistLOT = Lst_ItemsTransfer.Where(a => a.LotItemFolio == itemsTrasnfer.LotItemFolio).FirstOrDefault(); ;
                            if (ExistLOT != null)
                            {
                                ExistLOT.Quantity += itemsTrasnfer.Quantity;
                                ExistLOT.lst_LotItemId.Add(int.Parse(itemsTrasnfer.LotItemId));
                                ExistLOT.LotItemId = JsonConvert.SerializeObject(ExistLOT.lst_LotItemId); //+= string.Format(", {0}", itemsTrasnfer.LotItemId);
                                ExistLOT.LST_Ids_OPs.Add(itemsTrasnfer.LST_Ids_OPs.FirstOrDefault());
                                ExistLOT.Ids_OP = JsonConvert.SerializeObject(ExistLOT.LST_Ids_OPs);
                            }
                            else
                                Lst_ItemsTransfer.Add(itemsTrasnfer);

                        }
                        else
                            Lst_ItemsTransfer.Add(itemsTrasnfer);
                    }
                }
            }
            
            this.Item = Lst_ItemsTransfer;
            this.TotalArt = this.Item.Count();
            this.TotalSurt = this.Item.Sum(s => s.Quantity);
            this.TotalRec = this.Item.Sum(s => s.Received);

            List<MassTransferSolVM> Lst_ItemsTransferSol = new List<MassTransferSolVM>();
            if (mt.MassTransferItemSol != null)
            {
                foreach (var item in mt.MassTransferItemSol.OrderBy(o=> o.Article.Name))
                {
                    var s = new MassTransferSolVM(item);
                    Lst_ItemsTransferSol.Add(s);
                      
                }
            }

            this.ItemSol = Lst_ItemsTransferSol;

            if (this.ItemSol.Count != 0)
                this.Complete = (decimal)((this.Item.Sum(s => s.Quantity) )/ this.ItemSol.Sum(s => s.Quantity));
            else
                this.Complete = 1;

            List<MassTransferRetagVM> Retag = new List<MassTransferRetagVM>();
            if (mt.MassTransferItem != null)
                foreach (var item in mt.MassTransferItem.Where(a => a.WHS_End_WarehouseLotItemId_FK != null))
                    Retag.Add(new MassTransferRetagVM(item));
            this.Retag = Retag;
            int   MassTransferDay = mt.Warehouse_Start.Company.CompanyConfigPOS.MassTransferDay;

            if (MassTransferDay != 0)
            {
                DateTime EndDay = mt.Created_Date.AddDays(MassTransferDay); 
                this.MaxDay = DateTime.Now > EndDay ? true : false;
            }
            if(mt.Sys_MassTransferStatusId_FK == 2 || mt.Sys_MassTransferStatusId_FK == 4|| mt.Sys_MassTransferStatusId_FK == 6 || mt.Sys_MassTransferStatusId_FK == 7)
                this.MaxDay =  false;

            if (WarehouseList != null)
            {
                if (WarehouseList.Contains(this.Warehouse_End_Id.Value))
                    Reception = true;
                if (WarehouseList.Contains(this.Warehouse_Start_Id.Value))
                    Send = true;
            }

            if(mt.RequireInvoiceTraslate && mt.MassTransferInvoiceTraslate != null)
                this.Cfdi_InvoiceTransferId = mt.MassTransferInvoiceTraslate.Cfdi_InvoiceId_FK;


            var Warehouse_End = mt.Warehouse_End.Inventory.Where(w => w.Sys_InventoryStatusId_FK != 6 && w.Sys_InventoryStatusId_FK != 10 && w.Sys_TypeInventoryId_FK ==4).Count();
            var Warehouse_Start = mt.Warehouse_Start.Inventory.Where(w => w.Sys_InventoryStatusId_FK != 6 && w.Sys_InventoryStatusId_FK != 10 && w.Sys_TypeInventoryId_FK == 4).Count();

            if (mt.Warehouse_End.BranchType.Code != "1" && mt.Warehouse_Start.BranchType.Code != "1")
            {
                this.DoingInventory = mt.Warehouse_Start.Company.CompanySystemAlteration.POSType == 2 ? false : (Warehouse_Start != 0 || Warehouse_End != 0 ? true : false);
            }
            else
            {
                this.DoingInventory = false;
            }

        }

        public MassTransferVM(MassTransfer mt, bool index, List<int> WarehouseList = null)
        {
            this.IsInReception = mt.IsInReception;
            this.TypeExpense = mt.TypeInvoiceProvider == null ? "" : mt.TypeInvoiceProvider.Name;
            this.TypeInvoiceId = mt.Cat_TypeInvoiceProviderId_FK;
            this.Id = mt.Id;
            this.Folio = string.Format("{0}{1}", mt.Company.CompanyStartFolio.PrefixMassTransfer, mt.Folio);
            this.StatusId = mt.Sys_MassTransferStatusId_FK;
            this.StatusName = mt.MassTransferStatus.Name;
            this.Warehouse_Start_Id = mt.WHS_Start_WarehouseId_FK;
            this.Warehouse_Start = string.Format("{0} | {1}", mt.Warehouse_Start.Code, mt.Warehouse_Start.Name);
            this.Warehouse_End_Id = mt.WHS_End_WarehouseId_FK;
            this.Warehouse_End = string.Format("{0} | {1}", mt.Warehouse_End.Code, mt.Warehouse_End.Name);
            this.Created_User = mt.User_Created.FullName;
            this.Created_Date = mt.Created_Date;
            this.TypeMassTransferId = mt.TypeMassTransfer.Id;
            this.TypeMassTransferName = mt.TypeMassTransfer.Name;

            if (mt.Admin_Received_UserId_FK != null)
            {
                this.Received_User = mt.User_Received.FullName;
                this.Received_Date = mt.Received_Date.Value;
            }

            if (mt.Admin_Adjust_UserId_FK != null)
            {
                this.Adjust_User = mt.User_Adjust.FullName;
                this.Adjust_Date = mt.Adjust_Date.Value;
            }

            if (mt.Admin_Send_UserId_FK != null)
            {
                this.Send_User = mt.User_Send.FullName;
                this.Send_Date = mt.Send_Date.Value;
            }

            if (mt.Cat_ProviderId_FK != null)
            {
                this.Carrier = mt.Provider.Name;
                this.IsCarrier = mt.Provider.Carrier;
                this.InterCarrier = mt.Provider.InterCarrier;
                this.TrackingNumber = mt.TrackingNumber;
                RequireInvoiceTraslate = true;
            }

          this.AnyItemSerialized=  mt.MassTransferItem.Any(a => a.Warehouse_LotItem_Start.Warehouse_Lot.WarehouseItem.Article.Serialized);
            this.AnyItemNoSerialized = mt.MassTransferItem.Any(a => a.Warehouse_LotItem_Start.Warehouse_Lot.WarehouseItem.Article.Serialized==false);
            this.AnyItemSerialized_Solicitud = mt.MassTransferItemSol.Any(a => a.Article.Serialized);
            this.AnyItemNoSerialized_Solicitud = mt.MassTransferItemSol.Any(a => a.Article.Serialized==false);




            int MassTransferDay = mt.Warehouse_Start.Company.CompanyConfigPOS.MassTransferDay;

            if (MassTransferDay != 0)
            {
                DateTime EndDay = mt.Created_Date.AddDays(MassTransferDay);
                this.MaxDay = DateTime.Now > EndDay ? true : false;
            }
            if (mt.Sys_MassTransferStatusId_FK == 2 || mt.Sys_MassTransferStatusId_FK == 4 || mt.Sys_MassTransferStatusId_FK == 6 || mt.Sys_MassTransferStatusId_FK == 7)
                this.MaxDay = false;

            if (WarehouseList != null)
            {
                if (WarehouseList.Contains(this.Warehouse_End_Id.Value))
                    Reception = true;
                if (WarehouseList.Contains(this.Warehouse_Start_Id.Value))
                    Send = true;
            }

            if (mt.RequireInvoiceTraslate && mt.MassTransferInvoiceTraslate != null)
                this.Cfdi_InvoiceTransferId = mt.MassTransferInvoiceTraslate.Cfdi_InvoiceId_FK;


            var Warehouse_End = mt.Warehouse_End.Inventory.Where(w => w.Sys_InventoryStatusId_FK != 6 && w.Sys_InventoryStatusId_FK != 10 && w.Sys_TypeInventoryId_FK == 4).Count();
            var Warehouse_Start = mt.Warehouse_Start.Inventory.Where(w => w.Sys_InventoryStatusId_FK != 6 && w.Sys_InventoryStatusId_FK != 10 && w.Sys_TypeInventoryId_FK == 4).Count();

            if (mt.Warehouse_End.BranchType.Code != "1" && mt.Warehouse_Start.BranchType.Code != "1")
            {
                this.DoingInventory = mt.Warehouse_Start.Company.CompanySystemAlteration.POSType == 2 ? false : (Warehouse_Start != 0 || Warehouse_End != 0 ? true : false);
            }
            else
            {
                this.DoingInventory = false;
            }

            var Solicitud = mt.MassTransferItemSol.Sum(a => a.Quantity);
            var Entrega = mt.MassTransferItem.Sum(a => a.Quantity);

            if (Solicitud > 0)
                this.Complete = Entrega / Solicitud;
            else
                this.Complete = 1;
        }


        public MassTransferVM(MassTransfer mt, bool Reconcile)
        {
            this.IsInReception = mt.IsInReception;
            this.TypeMassTransferId = mt.TypeMassTransfer.Id;
            this.TypeMassTransferName = mt.TypeMassTransfer.Name;
            this.TypeExpense = mt.TypeInvoiceProvider == null ? "" : mt.TypeInvoiceProvider.Name;
            this.TypeInvoiceId = mt.Cat_TypeInvoiceProviderId_FK;
            this.Id = mt.Id;
            this.Folio = string.Format("{0}{1}"
                , mt.Company.CompanyStartFolio.PrefixMassTransfer
                , mt.Folio
                );
            this.StatusId = mt.Sys_MassTransferStatusId_FK;
            this.Warehouse_Start_Id = mt.WHS_Start_WarehouseId_FK;
            this.Warehouse_Start = string.Format("{0} | {1}", mt.Warehouse_Start.Code, mt.Warehouse_Start.Name);
            this.Warehouse_End_Id = mt.WHS_End_WarehouseId_FK;
            this.Warehouse_End = string.Format("{0} | {1}", mt.Warehouse_End.Code, mt.Warehouse_End.Name);
            this.Created_User = mt.User_Created.FullName;
            this.Created_Date = mt.Created_Date;

            if (mt.Admin_Received_UserId_FK != null)
            {
                this.Received_User = mt.User_Received.FullName;
                this.Received_Date = mt.Received_Date.Value;
            }

            if (mt.Admin_Adjust_UserId_FK != null)
            {
                this.Adjust_User = mt.User_Adjust.FullName;
                this.Adjust_Date = mt.Adjust_Date.Value;
            }

            List<MassTransferItemVM> Lst_ItemsTransfer = new List<MassTransferItemVM>();
            if (mt.MassTransferItem != null)
            {
                if (mt.Company.CompanySystemAlteration.POSType == 2)
                {
                    foreach (var item in mt.MassTransferItem.Where(a => a.Quantity != a.RealQuantity).OrderByDescending(o => o.Id))
                    {
                        MassTransferItemVM itemsTrasnfer = new MassTransferItemVM(item);
                        if (Lst_ItemsTransfer.Count() > 0)
                        {
                            var ExistLOT = Lst_ItemsTransfer.Where(a => a.LotItemFolio == itemsTrasnfer.LotItemFolio).FirstOrDefault(); ;
                            if (ExistLOT != null)
                            {
                                ExistLOT.Quantity += itemsTrasnfer.Quantity;
                                ExistLOT.lst_LotItemId.Add(int.Parse(itemsTrasnfer.LotItemId));
                                ExistLOT.LotItemId = JsonConvert.SerializeObject(ExistLOT.lst_LotItemId); //+= string.Format(", {0}", itemsTrasnfer.LotItemId);
                                ExistLOT.LST_Ids_OPs.Add(itemsTrasnfer.LST_Ids_OPs.FirstOrDefault());
                                ExistLOT.Ids_OP = JsonConvert.SerializeObject(ExistLOT.LST_Ids_OPs);
                            }
                            else
                                Lst_ItemsTransfer.Add(itemsTrasnfer);

                        }
                        else
                            Lst_ItemsTransfer.Add(itemsTrasnfer);

                        //Item.Add();
                    }
                }
                else
                {
                    foreach (var item in mt.MassTransferItem.Where(a => a.Quantity != a.RealQuantity).OrderBy(o => o.Warehouse_LotItem_Start.Warehouse_Lot.WarehouseItem.Article.Name))
                    {
                        MassTransferItemVM itemsTrasnfer = new MassTransferItemVM(item);
                        if (Lst_ItemsTransfer.Count() > 0)
                        {
                            var ExistLOT = Lst_ItemsTransfer.Where(a => a.LotItemFolio == itemsTrasnfer.LotItemFolio).FirstOrDefault(); ;
                            if (ExistLOT != null)
                            {
                                ExistLOT.Quantity += itemsTrasnfer.Quantity;
                                ExistLOT.lst_LotItemId.Add(int.Parse(itemsTrasnfer.LotItemId));
                                ExistLOT.LotItemId = JsonConvert.SerializeObject(ExistLOT.lst_LotItemId); //+= string.Format(", {0}", itemsTrasnfer.LotItemId);
                                ExistLOT.LST_Ids_OPs.Add(itemsTrasnfer.LST_Ids_OPs.FirstOrDefault());
                                ExistLOT.Ids_OP = JsonConvert.SerializeObject(ExistLOT.LST_Ids_OPs);
                            }
                            else
                                Lst_ItemsTransfer.Add(itemsTrasnfer);

                        }
                        else
                            Lst_ItemsTransfer.Add(itemsTrasnfer);

                        //Item.Add();
                    }
                }
            }
            this.Item = Lst_ItemsTransfer;

            this.TotalArt = this.Item.Count();
            this.TotalSurt = this.Item.Sum(s => s.Quantity);
            this.TotalRec = this.Item.Sum(s => s.Received);

            int MassTransferDay = mt.Warehouse_Start.Company.CompanyConfigPOS.MassTransferDay;

            if (MassTransferDay != 0)
            {
                DateTime EndDay = mt.Created_Date.AddDays(MassTransferDay);
                this.MaxDay = DateTime.Now > EndDay ? true : false;
            }

            var Warehouse_End = mt.Warehouse_End.Inventory.Where(w => w.Sys_InventoryStatusId_FK != 6 && w.Sys_InventoryStatusId_FK != 10 && w.Sys_TypeInventoryId_FK == 4).Count();
            var Warehouse_Start = mt.Warehouse_Start.Inventory.Where(w => w.Sys_InventoryStatusId_FK != 6 && w.Sys_InventoryStatusId_FK != 10 && w.Sys_TypeInventoryId_FK == 4).Count();
            if (mt.Warehouse_End.BranchType.Code != "1" && mt.Warehouse_Start.BranchType.Code != "1")
            {
                this.DoingInventory = mt.Warehouse_Start.Company.CompanySystemAlteration.POSType == 2 ? false : (Warehouse_Start != 0 || Warehouse_End != 0 ? true : false);
            }
            else
            {
                this.DoingInventory = false;
            }

        }

        //index
        public MassTransferVM(MassTransfer mt, string Prefix, List<int> WarehouseList = null,int? MassTransferDay=0)
        {
            this.IsInReception = mt.IsInReception;
            this.Id = mt.Id;
            this.StatusId = mt.Sys_MassTransferStatusId_FK;
            this.StatusName = mt.MassTransferStatus.Name;
         
            this.TypeExpense = mt.TypeInvoiceProvider == null ? "" : mt.TypeInvoiceProvider.Name;
            this.TypeInvoiceId = mt.Cat_TypeInvoiceProviderId_FK;
            
            this.Folio = string.Format("{0}{1}", Prefix, mt.Folio);
            
            this.Warehouse_Start_Id = mt.WHS_Start_WarehouseId_FK;
            this.Warehouse_Start = string.Format("{0} | {1}", mt.Warehouse_Start.Code, mt.Warehouse_Start.Name);
            this.Warehouse_End_Id = mt.WHS_End_WarehouseId_FK;
            this.Warehouse_End = string.Format("{0} | {1}", mt.Warehouse_End.Code, mt.Warehouse_End.Name);
            this.Created_User = mt.User_Created.FullName;
            this.Created_Date = mt.Created_Date;
            this.TypeMassTransferId = mt.TypeMassTransfer.Id;
            this.TypeMassTransferName = mt.TypeMassTransfer.Name;

            if (WarehouseList != null)
            {
                if (WarehouseList.Contains(this.Warehouse_End_Id.Value))
                    Reception = true;
                if (WarehouseList.Contains(this.Warehouse_Start_Id.Value))
                    Send = true;
            }

            if (mt.Admin_Received_UserId_FK != null)
            {
                this.Received_User = mt.User_Received.FullName;
                this.Received_Date = mt.Received_Date.Value;
            }

            if (mt.Admin_Adjust_UserId_FK != null)
            {
                this.Adjust_User = mt.User_Adjust.FullName;
                this.Adjust_Date = mt.Adjust_Date.Value;
            }

            if (mt.Admin_Send_UserId_FK != null)
            {
                this.Send_User = mt.User_Send.FullName;
                this.Send_Date = mt.Send_Date.Value;
            }

            if (mt.Cat_ProviderId_FK != null)
            {
                this.Carrier = mt.Provider.Name;
                this.IsCarrier = mt.Provider.Carrier;
                this.InterCarrier = mt.Provider.InterCarrier;
                this.TrackingNumber = mt.TrackingNumber;
                RequireInvoiceTraslate = true;
            }

            List<MassTransferItemVM> Lst_ItemsTransfer = new List<MassTransferItemVM>();
            if (mt.MassTransferItem != null)
            {
                if (mt.Company.CompanySystemAlteration.POSType == 2)
                {
                    foreach (var item in mt.MassTransferItem.OrderByDescending(o => o.Id))
                    {
                        var itemsTrasnfer = new MassTransferItemVM(item);

                        if (Lst_ItemsTransfer.Count() > 0)
                        {
                            var ExistLOT = Lst_ItemsTransfer.Where(a => a.LotItemFolio == itemsTrasnfer.LotItemFolio).FirstOrDefault(); ;
                            if (ExistLOT != null)
                            {
                                ExistLOT.Quantity += itemsTrasnfer.Quantity;
                                ExistLOT.lst_LotItemId.Add(int.Parse(itemsTrasnfer.LotItemId));
                                ExistLOT.LotItemId = JsonConvert.SerializeObject(ExistLOT.lst_LotItemId); //+= string.Format(", {0}", itemsTrasnfer.LotItemId);
                                ExistLOT.LST_Ids_OPs.Add(itemsTrasnfer.LST_Ids_OPs.FirstOrDefault());
                                ExistLOT.Ids_OP = JsonConvert.SerializeObject(ExistLOT.LST_Ids_OPs);
                            }
                            else
                                Lst_ItemsTransfer.Add(itemsTrasnfer);

                        }
                        else
                            Lst_ItemsTransfer.Add(itemsTrasnfer);


                    }
                }
                else
                {
                    foreach (var item in mt.MassTransferItem.OrderBy(o => o.Warehouse_LotItem_Start.Warehouse_Lot.WarehouseItem.Article.Name))
                    {
                        var itemsTrasnfer = new MassTransferItemVM(item);

                        if (Lst_ItemsTransfer.Count() > 0)
                        {
                            var ExistLOT = Lst_ItemsTransfer.Where(a => a.LotItemFolio == itemsTrasnfer.LotItemFolio).FirstOrDefault(); ;
                            if (ExistLOT != null)
                            {
                                ExistLOT.Quantity += itemsTrasnfer.Quantity;
                                ExistLOT.lst_LotItemId.Add(int.Parse(itemsTrasnfer.LotItemId));
                                ExistLOT.LotItemId = JsonConvert.SerializeObject(ExistLOT.lst_LotItemId); //+= string.Format(", {0}", itemsTrasnfer.LotItemId);
                                ExistLOT.LST_Ids_OPs.Add(itemsTrasnfer.LST_Ids_OPs.FirstOrDefault());
                                ExistLOT.Ids_OP = JsonConvert.SerializeObject(ExistLOT.LST_Ids_OPs);
                            }
                            else
                                Lst_ItemsTransfer.Add(itemsTrasnfer);

                        }
                        else
                            Lst_ItemsTransfer.Add(itemsTrasnfer);


                    }
                }
            }

            this.Item = Lst_ItemsTransfer;

            this.TotalArt = this.Item.Count();
            this.TotalSurt = this.Item.Sum(s => s.Quantity);
            this.TotalRec = this.Item.Sum(s => s.Received);

            List<MassTransferSolVM> Lst_ItemsTransferSol = new List<MassTransferSolVM>();
            if (mt.MassTransferItemSol != null)
            {
                foreach (var item in mt.MassTransferItemSol.OrderBy(o => o.Article.Name))
                {
                    var s = new MassTransferSolVM(item);
                    Lst_ItemsTransferSol.Add(s);

                }
            }

           this.ItemSol = Lst_ItemsTransferSol;

            if (this.ItemSol.Count != 0)
                this.Complete = (decimal)((this.Item.Sum(s => s.Quantity)) / this.ItemSol.Sum(s => s.Quantity));
            else
                this.Complete = 1; 

            if (MassTransferDay != 0)
            {
                DateTime EndDay = mt.Created_Date.AddDays(MassTransferDay??0);
                this.MaxDay = DateTime.Now > EndDay ? true : false;
            }
            if (mt.Sys_MassTransferStatusId_FK == 2 || mt.Sys_MassTransferStatusId_FK == 4 || mt.Sys_MassTransferStatusId_FK == 6 || mt.Sys_MassTransferStatusId_FK == 7)
                this.MaxDay = false;

       

            if (mt.RequireInvoiceTraslate && mt.MassTransferInvoiceTraslate != null)
                this.Cfdi_InvoiceTransferId = mt.MassTransferInvoiceTraslate.Cfdi_InvoiceId_FK;


            var Warehouse_End = mt.Warehouse_End.Inventory.Where(w => w.Sys_InventoryStatusId_FK != 6 && w.Sys_InventoryStatusId_FK != 10 && w.Sys_TypeInventoryId_FK == 4).Count();
            var Warehouse_Start = mt.Warehouse_Start.Inventory.Where(w => w.Sys_InventoryStatusId_FK != 6 && w.Sys_InventoryStatusId_FK != 10 && w.Sys_TypeInventoryId_FK == 4).Count();
            if (mt.Warehouse_End.BranchType.Code != "1" && mt.Warehouse_Start.BranchType.Code != "1")
            {
                this.DoingInventory = mt.Warehouse_Start.Company.CompanySystemAlteration.POSType == 2 ? false : (Warehouse_Start != 0 || Warehouse_End != 0 ? true : false);
            }
            else
            {
                this.DoingInventory = false;
            }


        }



        public MassTransferVM(MassTransfer mt,int recepcion)
        {
            this.IsInReception = mt.IsInReception;
            this.Id = mt.Id;
            this.Folio = string.Format("{0}{1}", mt.Company.CompanyStartFolio.PrefixMassTransfer, mt.Folio);
            this.TypeMassTransferId = mt.TypeMassTransfer.Id;
            this.TypeMassTransferName = mt.TypeMassTransfer.Name;
            this.StatusId = mt.Sys_MassTransferStatusId_FK;
            this.StatusName = mt.MassTransferStatus.Name;
            this.Created_User = mt.User_Created.FullName;
            this.Created_Date = mt.Created_Date;


            this.Warehouse_Start_Id = mt.WHS_Start_WarehouseId_FK;
            this.Warehouse_Start = string.Format("{0} {1}", mt.Warehouse_Start.Code, mt.Warehouse_Start.Name);
            this.Warehouse_End_Id = mt.WHS_End_WarehouseId_FK;
            this.Warehouse_End = string.Format("{0} {1}", mt.Warehouse_End.Code, mt.Warehouse_End.Name);

            var Items = new List<MassTransferItemVM>();
            foreach(var item in mt.MassTransferItem)
                Items.Add(new MassTransferItemVM(item));
            this.Item = Items;
             

            this.TotalArt = this.Item.Count();
            this.TotalSurt = this.Item.Sum(s => s.Quantity);
            this.TotalRec = this.Item.Sum(s => s.Received);



            var Warehouse_End = mt.Warehouse_End.Inventory.Where(w => w.Sys_InventoryStatusId_FK != 6 && w.Sys_InventoryStatusId_FK != 10 && w.Sys_TypeInventoryId_FK == 4).Count();
            var Warehouse_Start = mt.Warehouse_Start.Inventory.Where(w => w.Sys_InventoryStatusId_FK != 6 && w.Sys_InventoryStatusId_FK != 10 && w.Sys_TypeInventoryId_FK == 4).Count();
            if (mt.Warehouse_End.BranchType.Code != "1" && mt.Warehouse_Start.BranchType.Code != "1")
            {
                this.DoingInventory = mt.Warehouse_Start.Company.CompanySystemAlteration.POSType == 2 ? false : (Warehouse_Start != 0 || Warehouse_End != 0 ? true : false);
            }
            else
            {
                this.DoingInventory = false;
            }



        }
        public MassTransferVM() { }



        public MassTransferVM(MassTransfer mt, string PrefixMassTransfer)
        {
            this.IsInReception = mt.IsInReception;
            this.TypeExpense = mt.TypeInvoiceProvider == null ? "" : mt.TypeInvoiceProvider.Name;
            this.TypeInvoiceId = mt.Cat_TypeInvoiceProviderId_FK;
            this.Id = mt.Id;
            this.Folio = string.Format("{0}{1}", PrefixMassTransfer, mt.Folio);
            this.StatusId = mt.Sys_MassTransferStatusId_FK;
            this.StatusName = mt.MassTransferStatus.Name;
            this.Warehouse_Start_Id = mt.WHS_Start_WarehouseId_FK;
            this.Warehouse_Start = string.Format("{0} | {1}", mt.Warehouse_Start.Code, mt.Warehouse_Start.Name);
            this.Warehouse_End_Id = mt.WHS_End_WarehouseId_FK;
            this.Warehouse_End = string.Format("{0} | {1}", mt.Warehouse_End.Code, mt.Warehouse_End.Name);
            this.Created_User = mt.User_Created.FullName;
            this.Created_Date = mt.Created_Date;
            this.TypeMassTransferId = mt.TypeMassTransfer.Id;
            this.TypeMassTransferName = mt.TypeMassTransfer.Name;
            if (mt.Admin_Received_UserId_FK != null)
            {
                this.Received_User = mt.User_Received.FullName;
                this.Received_Date = mt.Received_Date.Value;
            }

            if (mt.Admin_Adjust_UserId_FK != null)
            {
                this.Adjust_User = mt.User_Adjust.FullName;
                this.Adjust_Date = mt.Adjust_Date.Value;
            }

            if (mt.Admin_Send_UserId_FK != null)
            {
                this.Send_User = mt.User_Send.FullName;
                this.Send_Date = mt.Send_Date.Value;
            }

            if (mt.Cat_ProviderId_FK != null)
            {
                this.Carrier = mt.Provider.Name;
                this.IsCarrier = mt.Provider.Carrier;
                this.InterCarrier = mt.Provider.InterCarrier;
                this.TrackingNumber = mt.TrackingNumber;
                RequireInvoiceTraslate = true;
            }

            List<MassTransferItemVM> Lst_ItemsTransfer = new List<MassTransferItemVM>();
            if (mt.MassTransferItem != null)
            {
                foreach (var item in mt.MassTransferItem.OrderBy(o => o.Warehouse_LotItem_Start.Warehouse_Lot.WarehouseItem.Article.Name))
                {
                    var itemsTrasnfer = new MassTransferItemVM(item);

                    if (Lst_ItemsTransfer.Count() > 0)
                    {
                        var ExistLOT = Lst_ItemsTransfer.Where(a => a.LotItemFolio == itemsTrasnfer.LotItemFolio).FirstOrDefault(); ;
                        if (ExistLOT != null)
                        {
                            ExistLOT.Quantity += itemsTrasnfer.Quantity;
                            ExistLOT.lst_LotItemId.Add(int.Parse(itemsTrasnfer.LotItemId));
                            ExistLOT.LotItemId = JsonConvert.SerializeObject(ExistLOT.lst_LotItemId); //+= string.Format(", {0}", itemsTrasnfer.LotItemId);
                            ExistLOT.LST_Ids_OPs.Add(itemsTrasnfer.LST_Ids_OPs.FirstOrDefault());
                            ExistLOT.Ids_OP = JsonConvert.SerializeObject(ExistLOT.LST_Ids_OPs);
                        }
                        else
                            Lst_ItemsTransfer.Add(itemsTrasnfer);

                    }
                    else
                        Lst_ItemsTransfer.Add(itemsTrasnfer);


                }
            }

            this.Item = Lst_ItemsTransfer;

            this.TotalArt = this.Item.Count();
            this.TotalSurt = this.Item.Sum(s => s.Quantity);
            this.TotalRec = this.Item.Sum(s => s.Received);

            List<MassTransferSolVM> Lst_ItemsTransferSol = new List<MassTransferSolVM>();
            if (mt.MassTransferItemSol != null)
            {
                foreach (var item in mt.MassTransferItemSol.OrderBy(o => o.Article.Name))
                {
                    var s = new MassTransferSolVM(item);
                    Lst_ItemsTransferSol.Add(s);

                }
            }

            this.ItemSol = Lst_ItemsTransferSol;

            if (this.ItemSol.Count != 0)
                this.Complete = (decimal)((this.Item.Sum(s => s.Quantity)) / this.ItemSol.Sum(s => s.Quantity));
            else
                this.Complete = 1;

            List<MassTransferRetagVM> Retag = new List<MassTransferRetagVM>();
            if (mt.MassTransferItem != null)
                foreach (var item in mt.MassTransferItem.Where(a => a.WHS_End_WarehouseLotItemId_FK != null))
                    Retag.Add(new MassTransferRetagVM(item));
            this.Retag = Retag;
            int MassTransferDay = mt.Warehouse_Start.Company.CompanyConfigPOS.MassTransferDay;

            if (MassTransferDay != 0)
            {
                DateTime EndDay = mt.Created_Date.AddDays(MassTransferDay);
                this.MaxDay = DateTime.Now > EndDay ? true : false;
            }
            if (mt.Sys_MassTransferStatusId_FK == 2 || mt.Sys_MassTransferStatusId_FK == 4 || mt.Sys_MassTransferStatusId_FK == 6 || mt.Sys_MassTransferStatusId_FK == 7)
                this.MaxDay = false;

            var Warehouse_End = mt.Warehouse_End.Inventory.Where(w => w.Sys_InventoryStatusId_FK != 6 && w.Sys_InventoryStatusId_FK != 10 && w.Sys_TypeInventoryId_FK == 4).Count();
            var Warehouse_Start = mt.Warehouse_Start.Inventory.Where(w => w.Sys_InventoryStatusId_FK != 6 && w.Sys_InventoryStatusId_FK != 10 && w.Sys_TypeInventoryId_FK == 4).Count();
            if (mt.Warehouse_End.BranchType.Code != "1" && mt.Warehouse_Start.BranchType.Code != "1")
            {
                this.DoingInventory = mt.Warehouse_Start.Company.CompanySystemAlteration.POSType == 2 ? false : (Warehouse_Start != 0 || Warehouse_End != 0 ? true : false);
            }
            else
            {
                this.DoingInventory = false;
            }


        }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new MassTransferVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }

    public class LoadExcelTM 
    {
        public LoadExcelTM() { }

        public string ArtCode { get; set; }
        public int Qty { get; set; }
        public string NoSerie { get; set; }
    }
}