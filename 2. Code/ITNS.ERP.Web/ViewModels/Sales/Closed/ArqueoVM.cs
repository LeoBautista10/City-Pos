using ITNS.ERP.Model;
using ITNS.ERP.Model.System.enums.Retail;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Sales.POS
{
    public class ArqueoVM
    {
        public int Id { get; set; }
        public int WHS_WarehouseId_FK { get; set; }
        public int Folio { get; set; }
        public string FolioS { get; set; }
        public string Warehouse { get; set; }
        public int Postponed { get; set; } 
       
        public decimal Withdrawal { get; set; }
        public decimal Total { get; set; }
        public decimal TotalSystem { get; set; } 
        public bool Complet { get; set; }
        public string Create_Date { get; set; }
        public string Create_User { get; set; }

        public List<ArqueoItemVM> ArqueoItemVM { get; set; }
        public ArqueoVM(Model.Arqueos a)
        {
            this.Id = a.Id;
            this.WHS_WarehouseId_FK = a.WHS_WarehouseId_FK;
            this.Folio = a.Folio;
            this.Postponed = a.Postponed;
            this.FolioS = "1" + a.Warehouse.Code + a.Folio.ToString("D6");
            this.Warehouse = a.Warehouse.Name; 
            this.Withdrawal = a.Withdrawal;
            this.Total = a.Total;
            this.TotalSystem = a.TotalSystem; 
            this.Complet = a.Complet;
            this.Create_User = a.User.FullName;
            this.Create_Date = a.Created_Date.ToString();


            this.ArqueoItemVM = new List<ArqueoItemVM>(); 

            foreach (var i in a.ArqueoItem)
                this.ArqueoItemVM.Add(new POS.ArqueoItemVM(i));
        }
        public ArqueoVM(Model.Withdrawal a)
        {
            this.Id = a.Id;
            this.WHS_WarehouseId_FK = a.WHS_WarehouseId_FK;
            this.Folio = a.Folio;
            this.FolioS = "1" + a.Warehouse.Code + a.Folio.ToString("D6");

            this.Total = a.Total;
            this.Warehouse = a.Warehouse.Name;

            this.Create_User = a.User.FullName;
            this.Create_Date = a.Created_Date.ToString();
        }
        public ArqueoVM()
        {

        }
    }


    public class ArqueoItemVM
    {
        public ArqueoItemVM() { }

        public int RetailPaymentMethodId { get; set; }
        public int CurrencyId { get; set; }
        public string RetailPaymentMethod { get; set; }
        public decimal Total { get; set; }
        public decimal TotalMXN { get; set; }
        public decimal TotalSystem { get; set; }
        public decimal ExchangeRate { get; set; }
        public ArqueoItemVM(ArqueoItem b)
        {
            this.RetailPaymentMethodId = b.Cat_RetailPaymentMethodId_FK;
            this.RetailPaymentMethod = b.RetailPaymentMethod.Name;
            this.Total = b.Total;
            this.TotalSystem = b.TotalSystem;
            this.ExchangeRate = b.ExchangeRate;
            this.TotalMXN = b.Total * b.ExchangeRate;
            this.CurrencyId = b.RetailPaymentMethod.Cat_CurrencyId_FK;
        }
    }
}