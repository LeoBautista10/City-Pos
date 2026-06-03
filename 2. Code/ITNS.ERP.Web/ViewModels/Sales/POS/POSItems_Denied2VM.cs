using ITNS.ERP.Web.ViewModels.Catalog.Customer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels
{
    public class POSItems_Denied2VM : POSItems_DeniedVM
    {

        public int CurrentityQuantityWarehouse { get; set; }
        public int Mty_Quantity { get; set; }
        public int Reynosa_Quantity { get;set; }
        public POSItems_Denied2VM() { }

        public POSItems_Denied2VM(Model.POSItems_Denied PID)
        {
            this.Id = PID.Id;
            this.Cat_ItemId = PID.Cat_ItemId_FK;
            this.ItemCode = PID.Article?.Code;
            this.ItemName = PID.Article?.Name;
            this.ItemDescription = PID.Article?.Description;
            this.ItemBrand = PID.Article?.Cat_Brand?.Name;
            this.Cat_CustomerId = PID.Cat_CustomerId_FK == null ? 0 : PID.Cat_CustomerId_FK;
            this.Customer = PID.Customer?.Name;
            this.Brand = PID.Brand?.Name;
            this.Code = PID.Code == null ? PID.Article?.Code : PID.Code;
            this.Name = PID.Name;
            this.Observation = PID.Observation;
            this.Quantity = PID.Quantity;
            this.Price = PID.Price;
            this.ProductLine = PID.ProductLine;
            this.Category = PID.Category;
            this.Model = PID.Model;
            this.Description = PID.Description;
            this.UserCreated = PID.User.FullName;
            this.Date = string.Format("{0:yyyy-MM-dd}", PID.Created_Date);

            this.ContainsArticleFk = PID.Cat_ItemId_FK != null;

            this.WarehouseName = PID.Warehouse.Name;
            this.Cat_WarehouseId = PID.Cat_WarehouseId_FK.Value;

            this.vm = (PID.Customer != null) ? new ProspectVM(PID.Customer) : null;

            this.Cat_BrandId = PID.Cat_BrandId_Fk;
            this.Atributo_CatC1_Id = PID.Atributo_Cat_Classification1Id_FK;
            this.Cat_GrupoId = PID.SubGroup?.Cat_GroupId_FK;
            this.Cat_SubGrupoId = PID.Cat_SubGroupId_FK;
            this.Cat_ThirdgrupoId = PID.Cat_ThirdGroupId_FK;
            this.Model_CatC4_Id = PID.Model_Cat_Classification4Id_FK;

        }
    }
}