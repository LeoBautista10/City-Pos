using ITNS.ERP.Model;
using System.Collections.Generic;
using System.Linq;

namespace ITNS.ERP.Web.ViewModels.Production.Program
{
    public class CloseProgrammingVM
    {
        public int HeadId { get; set; }
        public string Planning { get; set; }
        public string Title { get; set; }
        public int Planned { get; set; }
        public int Produced { get; set; }
        public decimal Cost { get; set; }
        public decimal UnitCost { get; set; }
        public string DateClosed { get; set; }
        public string UserClosed { get; set; }
        public List<CloseProgrammingMaterialVM> Material { get; set; }
        public List<CloseProgrammingMachineVM> Machine { get; set; }


        public CloseProgrammingVM(PlanningClose pc)
        {
            this.DateClosed = pc.Created_Date.ToString();
            this.UserClosed = pc.User.FullName;

            this.HeadId = pc.Pln_PlanningHeadId_FK;
            this.Planning = string.Format("{0}{1}"
                ,pc.PlanningHead.Company.CompanyStartFolio.PrefixPlanning
                ,pc.PlanningHead.Folio
                );
            this.Title = string.Format("{0}{1}-{2} -- {3} | {4} -- {5}{6} -- {7} | {8} -- {9}"
                    ,pc.PlanningHead.SaleItem.Sale.Company.CompanyStartFolio.PrefixSale
                    ,pc.PlanningHead.SaleItem.Sale.Folio
                    ,pc.PlanningHead.SaleItem.Index
                    ,pc.PlanningHead.SaleItem.Sale.Customer.Code
                    ,pc.PlanningHead.SaleItem.Sale.Customer.Name
                    ,pc.PlanningHead.Company.CompanyStartFolio.PrefixPlanning
                    ,pc.PlanningHead.Folio
                    ,pc.PlanningHead.SaleItem.Article.Code
                    ,pc.PlanningHead.SaleItem.Article.Name
                    ,pc.PlanningHead.SaleItem.RequiredDate.ToString("yyyy-MM-dd")
                    );
            this.Planned = pc.PlanningHead.PlanningMachine.FirstOrDefault().QtyPize;
            this.Produced = pc.Quantity;
            this.Cost = pc.Total;
            this.UnitCost = pc.UnitCost;

            List<CloseProgrammingMaterialVM> Material = new List<CloseProgrammingMaterialVM>();
            if (pc.PlanningClose_Material.Any())
                foreach (var item in pc.PlanningClose_Material)
                    Material.Add(new CloseProgrammingMaterialVM(item));
            this.Material = Material;

            List<CloseProgrammingMachineVM> Machine = new List<CloseProgrammingMachineVM>();
            if (pc.PlanningClose_Machine.Any())
                foreach (var item in pc.PlanningClose_Machine)
                    Machine.Add(new CloseProgrammingMachineVM(item));
            this.Machine = Machine;
        }

        public CloseProgrammingVM() { }
    }
}