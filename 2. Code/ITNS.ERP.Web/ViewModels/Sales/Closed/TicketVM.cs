using ITNS.ERP.Web.ViewModels.Sales.POS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Sales.Closed
{
    public class TicketVM : ArqueoVM
    {
        public string BranchOfficeColony { get; set; }
        public string BranchOfficeAddres { get; set; }
        public string BranchOfficeCity { get; set; }
        public string BranchOfficePhone { get; set; }
        public string BranchOfficeCode { get; set; }
        public string BranchOfficeType { get; set; }
        public string BranchOfficeClasificationCode { get; set; }
        public string BranchOffice { get; set; }

        public string CompanyName { get; set; }
        public string CompanyAddres { get; set; }
        public string CompanyColony { get; set; }
        public string CompanyCity { get; set; }
        public string RFC { get; set; }

        public List<ArqueoItemVM> AI { get; set; }
        public List<WithdrawalBillVM> WB { get; set; }

        public TicketVM(Model.Arqueos a)
        {
            this.Id = a.Id;
            this.WHS_WarehouseId_FK = a.WHS_WarehouseId_FK;
            this.Folio = a.Folio;
            this.Postponed = a.Postponed;
            this.FolioS = "1" + a.Warehouse.Code + a.Folio.ToString("D6");
             
            this.Withdrawal = a.Withdrawal;
            this.Total = a.Total;
            this.TotalSystem = a.TotalSystem; 

            this.Create_User = a.User.FullName;
            this.Create_Date = a.Created_Date.ToString();


            this.BranchOfficeAddres = string.Format("{0} {1}", a.Warehouse.Street, a.Warehouse.OutdoorNumber);
            this.BranchOfficeColony = string.Format("{0} C.P.: {1}", a.Warehouse.Colony, a.Warehouse.PostalCode);
            this.BranchOfficeCity = string.Format("{0}, {1}", a.Warehouse.City.Name, a.Warehouse.City.State.Name);
            this.BranchOfficePhone = a.Warehouse.PhoneNumber;
            this.BranchOfficeCode = a.Warehouse.Code;
            this.BranchOfficeType = a.Warehouse.BranchType?.Name;
            this.BranchOffice = a.Warehouse.Name;
            this.BranchOfficeClasificationCode = string.Format("{0}{1}", 0, a.Warehouse.BranchClassification?.Code);


            this.CompanyName = a.Warehouse.Company.Name;
            this.CompanyAddres = string.Format("{0} {1}", a.Warehouse.Company.Street, a.Warehouse.Company.OutdoorNumber);
            this.CompanyColony = string.Format("{0} C.P.: {1}", a.Warehouse.Colony, a.Warehouse.Company.PostalCode);
            this.CompanyCity = string.Format("{0}, {1}", a.Warehouse.City.Name, a.Warehouse.Company.City.State.Name);
            this.RFC = a.Warehouse.Company.RFC;
            this.AI = new List<ArqueoItemVM>();

            foreach (var b in a.ArqueoItem)
            {
                AI.Add(new ArqueoItemVM(b));
            }


            //if (a.ArqueoItem != null)
            //{
            //    List<ArqueoItemVM> List = new List<ArqueoItemVM>();
            //    foreach (var item in a.ArqueoItem)
            //    {
                   
            //            AI.Add(new ArqueoItemVM(item));
            //    }
            //    this.AI = List;
            //}

        }
        public TicketVM(Model.Withdrawal a)
        {
            this.Id = a.Id;
            this.WHS_WarehouseId_FK = a.WHS_WarehouseId_FK;
            this.Folio = a.Folio;
            this.FolioS = "1"+a.Warehouse.Code + a.Folio.ToString("D6");

            this.Total = a.Total;

            this.Create_User = a.User.FullName;
            this.Create_Date = a.Created_Date.ToString();


            this.BranchOfficeAddres = string.Format("{0} {1}", a.Warehouse.Street, a.Warehouse.OutdoorNumber);
            this.BranchOfficeColony = string.Format("{0} C.P.: {1}", a.Warehouse.Colony, a.Warehouse.PostalCode);
            this.BranchOfficeCity = string.Format("{0}, {1}", a.Warehouse.City.Name, a.Warehouse.City.State.Name);
            this.BranchOfficePhone = a.Warehouse.PhoneNumber;
            this.BranchOfficeCode = a.Warehouse.Code;
            this.BranchOfficeType = a.Warehouse.BranchType?.Name;
            this.BranchOffice = a.Warehouse.Name;
            this.BranchOfficeClasificationCode = string.Format("{0}{1}", 0, a.Warehouse.BranchClassification?.Code);


            this.CompanyName = a.Warehouse.Company.Name;
            this.CompanyAddres = string.Format("{0} {1}", a.Warehouse.Company.Street, a.Warehouse.Company.OutdoorNumber);
            this.CompanyColony = string.Format("{0} C.P.: {1}", a.Warehouse.Colony, a.Warehouse.Company.PostalCode);
            this.CompanyCity = string.Format("{0}, {1}", a.Warehouse.City.Name, a.Warehouse.Company.City.State.Name);
            this.RFC = a.Warehouse.Company.RFC;

            WB = new List<WithdrawalBillVM>();

            foreach (var b in a.WithdrawalBill)
            {
                WB.Add(new WithdrawalBillVM(b));
            }

        }
        public TicketVM() { }
    }
}