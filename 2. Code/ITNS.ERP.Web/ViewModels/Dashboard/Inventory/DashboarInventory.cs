using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Dashboard.Inventory
{
    public class DashboarInventory
    {
        public DashboarInventory() {  
            this.Group = new List<DashListInventory>();
        }
        public List<DashListInventory> Actual { get; set; }
        public List<DashListInventory> Group { get; set; }

        public DashboarInventory(List<WarehouseItem_Historical> I, List<WarehouseItem_Historical> F)
        { 
            this.Group = new List<DashListInventory>();
            foreach (var Item in I)
            {
                var In = new DashListInventory(Item);
                In.Initial = true;
                if (!Group.Any(a => a.Id_LotItem == In.Id_LotItem))
                {
                    Group.Add(In);
                }
                else
                {
                    Group.Where(a => a.Id_LotItem == In.Id_LotItem).FirstOrDefault().Balance += In.Balance; 
                } 
            }
            foreach (var Item in F)
            {
                var In = new DashListInventory(Item);
                In.Initial = false;
                if (!Group.Any(a => a.Id_LotItem == In.Id_LotItem))
                {
                    Group.Add(In);
                }
                else
                {
                    Group.Where(a => a.Id_LotItem == In.Id_LotItem).FirstOrDefault().Balance = In.Balance;
                    Group.Where(a => a.Id_LotItem == In.Id_LotItem).FirstOrDefault().OutQty = 
                        Group.Where(a => a.Id_LotItem == In.Id_LotItem).FirstOrDefault().InitialQty - 
                        Group.Where(a => a.Id_LotItem == In.Id_LotItem).FirstOrDefault().Balance;
                }
            }
        }
        public DashboarInventory(List<WarehouseItem_Historical> I, List<Warehouse_LotItem> F)
        { 
            this.Group = new List<DashListInventory>();
            List<int?> StockLot = new List<int?>();

            foreach (var Item in I)
            {
                var In = new DashListInventory(Item);
                In.Initial = true;
                if (!Group.Any(a => a.Id_LotItem == In.Id_LotItem))
                {
                    Group.Add(In);
                }
                else
                {
                    Group.Where(a => a.Id_LotItem == In.Id_LotItem).FirstOrDefault().Balance = In.Balance;
                    Group.Where(a => a.Id_LotItem == In.Id_LotItem).FirstOrDefault().OutQty =
                        Group.Where(a => a.Id_LotItem == In.Id_LotItem).FirstOrDefault().InitialQty -
                        Group.Where(a => a.Id_LotItem == In.Id_LotItem).FirstOrDefault().Balance;
                }
            }
            foreach (var Item in F)
            {
                var In = new DashListInventory(Item); 
                In.Initial = false;
                StockLot.Add(In.Id_LotItem);
                if (!Group.Any(a => a.Id_LotItem == In.Id_LotItem))
                {
                    Group.Add(In);
                }
                else
                {

                    Group.Where(a => a.Id_LotItem == In.Id_LotItem).FirstOrDefault().Balance = In.Balance;
                    Group.Where(a => a.Id_LotItem == In.Id_LotItem).FirstOrDefault().OutQty = 
                        Group.Where(a => a.Id_LotItem == In.Id_LotItem).FirstOrDefault().InitialQty - 
                        Group.Where(a => a.Id_LotItem == In.Id_LotItem).FirstOrDefault().Balance;
                }
            }

            foreach (var group in Group.Where(a => !StockLot.Contains(a.Id_LotItem) && a.Balance!=0))
            {
                Group.Where(a => a.Id_LotItem == group.Id_LotItem).FirstOrDefault().OutQty += group.Balance;
                Group.Where(a => a.Id_LotItem == group.Id_LotItem).FirstOrDefault().Balance = 0;
            }
        }
        public DashboarInventory( List<Warehouse_LotItem> I)
        { 
            this.Group = new List<DashListInventory>();
            foreach (var Item in I)
            {
                var In = new DashListInventory(Item);
                In.Initial = true;
                Group.Add(In);
            }
        }
    }

    public class DashListInventory
    {
        public DashListInventory() { }
        public int? Id_LotItem { get; set; }
        public string Warehouse { get; set; }
        public string Group { get; set; }
        public string SubGroup { get; set; }
        public string Brand { get; set; } 


        public int? WarehouseId { get; set; }
        public int? GroupId { get; set; }
        public int? SubGroupId { get; set; }
        public int? BrandId { get; set; }

        public decimal Balance { get; set; }
        public decimal InitialQty { get; set; }
        public decimal InQty { get; set; }
        public decimal OutQty { get; set; }
        public bool Initial { get; set; }
        public DateTime Reception { get; set; }
        public int Days { get; set; }

        public DashListInventory( WarehouseItem_Historical I) 
        {
            this.Warehouse = I.WarehouseItem.Warehouse.Name;
            this.WarehouseId = I.WarehouseItem.WHS_WarehouseId_FK;
            this.Group = I.WarehouseItem.Article.SubGroup.Group.Name;
            this.GroupId = I.WarehouseItem.Article.SubGroup.Group.Id;

            this.SubGroup = I.WarehouseItem.Article.SubGroup.Name;
            this.SubGroupId = I.WarehouseItem.Article.SubGroup.Id;

            this.Brand = I.WarehouseItem.Article.Cat_Brand==null?"": I.WarehouseItem.Article.Cat_Brand.Name;
            this.BrandId = I.WarehouseItem.Article.Cat_BrandId_FK;
            this.Balance = I.Total;
            this.InitialQty = I.Total; 
            this.InQty = 0;
            this.OutQty = 0;
            this.Id_LotItem = I.Lot==0?I.ID_Lot: I.WarehouseItem.Warehouse_Lot.Where(w => w.Lot == I.Lot).OrderByDescending(o=> o.Created_Date).FirstOrDefault().Warehouse_LotItem.FirstOrDefault().Id;
            this.Days = 0;
            if (I.PurchaseOrder != null)
            {
                if (I.PurchaseOrder.Reception.Any(w => w.Cancel != true))
                {
                    this.Reception = I.PurchaseOrder.Reception.Where(w => w.Cancel != true).OrderByDescending(o => o.Created_Date).FirstOrDefault().Created_Date;
                    TimeSpan difFechas = DateTime.Now - I.PurchaseOrder.Reception.Where(w => w.Cancel != true).OrderByDescending(o => o.Created_Date).FirstOrDefault().Created_Date;
                    this.Days = difFechas.Days;
                }
            }

        }
        public DashListInventory(Warehouse_LotItem I)
        {
            this.Warehouse = I.Warehouse_Lot.WarehouseItem.Warehouse.Name;
            this.WarehouseId = I.Warehouse_Lot.WarehouseItem.Warehouse.Id;
            this.Group = I.Warehouse_Lot.WarehouseItem.Article.SubGroup.Group.Name;
            this.GroupId = I.Warehouse_Lot.WarehouseItem.Article.SubGroup.Group.Id;

            this.SubGroup = I.Warehouse_Lot.WarehouseItem.Article.SubGroup.Name;
            this.SubGroupId = I.Warehouse_Lot.WarehouseItem.Article.SubGroup.Id;

            this.Brand = I.Warehouse_Lot.WarehouseItem.Article.Cat_Brand ==null?"": I.Warehouse_Lot.WarehouseItem.Article.Cat_Brand.Name;
            this.BrandId = I.Warehouse_Lot.WarehouseItem.Article.Cat_BrandId_FK;
            this.Balance = I.CurrentQuantity+(I.Warehouse_Reserved ==null?0:I.Warehouse_Reserved.Quantity);
            this.InitialQty = I.Quantity;
            this.InQty = I.Quantity;
            this.OutQty = this.InQty - this.Balance;
            this.Id_LotItem = I.Id;
            DateTime CreateDate = new DateTime();
            if (I.Folio < 0)
            {
                Warehouse_LotItem RI = new Warehouse_LotItem();
                RI = I.Warehouse_LotItem_Parent;
                while (RI !=null)
                {
                    if (RI.ReceptionItem.Count != 0)
                    {
                        CreateDate = RI.ReceptionItem.OrderByDescending(o => o.Created_Date).FirstOrDefault().Created_Date; 
                    }
                    RI = RI.Warehouse_LotItem_Parent; 
                }
            }
            else 
            {
                if (I.ReceptionItem.Count != 0)
                    CreateDate = I.ReceptionItem.OrderByDescending(o => o.Created_Date).FirstOrDefault().Created_Date;
                else
                    CreateDate = I.Created_Date;
            }
            this.Reception = CreateDate;
            TimeSpan difFechas = DateTime.Now - CreateDate;
            this.Days = difFechas.Days;
        }
    }

}