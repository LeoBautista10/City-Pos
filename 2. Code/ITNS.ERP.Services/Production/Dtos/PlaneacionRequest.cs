using ITNS.ERP.Model;
using ITNS.ERP.Model.System.enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Production.Dtos
{
    public class PlaneacionRequest
    {
        public int Folio_Sale { get; set; }
        public string Code_Customer { get; set; }
        public string Name_Customer { get; set; }
        public string Code_Article { get; set; }
        public string Name_Article { get; set; }
        //public DateTime DateRequired { get; set; }
        public PlaneacionStatus Status { get; set; }
        public decimal Quantity { get; set; }
        public int Folio_Planning { get; set; }
        public int Year { get; set; }
        public int Week { get; set; }
       
        public List<MachineVM> Machines { get; set; }
        public List<DocumentWarehouseVM> Lst_DocumentWarehouse { get; set; }

        public PlaneacionRequest(PlanningHead ph)
        {
            this.Folio_Sale = ph.SaleItem.Sale.Folio;
            this.Code_Customer = ph.SaleItem.Sale.Customer.Code;
            this.Name_Customer = ph.SaleItem.Sale.Customer.Name;
            this.Code_Article = ph.SaleItem.Article.Code;
            this.Name_Article = ph.SaleItem.Article.Name;
            //this.DateRequired = ph.SaleItem.RequiredDate;
            this.Quantity = ph.PlanningMachine.FirstOrDefault().QtyPize;
            this.Folio_Planning = ph.Folio;
            this.Year = ph.PlanningMachine.FirstOrDefault().PlanningWeek.Year;
            this.Week = ph.PlanningMachine.FirstOrDefault().PlanningWeek.Week;

            List<MachineVM> Lst_Machine = new List<MachineVM>();
            if (ph.PlanningMachine != null)
                foreach (var item in ph.PlanningMachine)
                    Lst_Machine.Add(new MachineVM(item));
            this.Machines = Lst_Machine;

            List<DocumentWarehouseVM> Lst_Material = new List<DocumentWarehouseVM>();
            if (ph.PlanningMaterial != null)
                foreach (var item in ph.DocumentWarehouse)
                    Lst_Material.Add(new DocumentWarehouseVM(item));
            this.Lst_DocumentWarehouse = Lst_Material;
        }
        
        public PlaneacionRequest() { }
    }
}
