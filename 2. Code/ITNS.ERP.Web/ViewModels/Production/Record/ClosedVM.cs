using ITNS.ERP.Model;
using ITNS.ERP.Web.ViewModels.Production.Program;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ITNS.ERP.Web.ViewModels.Production.Record
{
    public class ClosedVM
    {
        public string Sale { get; set; }
        public string Customer { get; set; }
        public string Planning { get; set; }
        public int PlanningHeadId { get; set; }
        public DateTime Date { get; set; }
        public DateTime RequiredDate { get; set; }
        public DateTime DateSale { get; set; }
        public double Days { get; set; }
        public string Article { get; set; }
        public decimal Quantity { get; set; }
        public decimal Produced { get; set; }
        public int OriginalLot { get; set; }
        public int OriginalID { get; set; }
        public int? NewLot { get; set; }
        public int? NewID { get; set; }
        public decimal UnitCost { get; set; }
        public decimal MaterialCost { get; set; }
        public decimal ManCost { get; set; }
        public decimal MachineCost { get; set; }
        public decimal UnitCostMaterial { get; set; }
        public decimal UnitCostMan { get; set; }
        public decimal UnitCostMachine { get; set; }
        public decimal Total { get; set; }
        public decimal? RealUnitCost { get; set; }
        public decimal? RealUnitCostMaterial { get; set; }
        public decimal? RealUnitCostMan { get; set; }
        public decimal? RealUnitCostMachine { get; set; }
        public decimal? RealTotal { get; set; }

        public List<CloseProgrammingMaterialVM> Lst_Material { get; set; }
        public List<CloseProgrammingMachineVM> Lst_Machine { get; set; }

        public ClosedVM(PlanningClose pc)
        {
            this.Sale = string.Format("{0}{1}-{2}"
                ,pc.PlanningHead.SaleItem.Sale.Company.CompanyStartFolio.PrefixSale
                ,pc.PlanningHead.SaleItem.Sale.Folio
                ,pc.PlanningHead.SaleItem.Index
                );
            this.DateSale = pc.PlanningHead.SaleItem.Sale.Created_Date;
            this.Customer = string.Format("{0} | {1}"
                ,pc.PlanningHead.SaleItem.Sale.Customer.Code
                ,pc.PlanningHead.SaleItem.Sale.Customer.Name
                );
            this.PlanningHeadId = pc.Pln_PlanningHeadId_FK;
            this.Planning = string.Format("{0}{1}"
                ,pc.PlanningHead.Company.CompanyStartFolio.PrefixPlanning
                ,pc.PlanningHead.Folio
                );
            this.Date = pc.Created_Date;
            this.RequiredDate = pc.PlanningHead.SaleItem.RequiredDate;
            this.Article = string.Format("{0} | {1}"
                ,pc.PlanningHead.SaleItem.Article.Code
                ,pc.PlanningHead.SaleItem.Article.Name
                );
            this.Quantity = pc.PlanningHead.PlanningMachine.FirstOrDefault().QtyPize;
            this.Produced = pc.Quantity;
            this.OriginalLot = pc.PlanningHead.PlanningFinishedProduct.FirstOrDefault().Warehouse_LotItem.Warehouse_Lot.Lot;
            this.OriginalID = pc.PlanningHead.PlanningFinishedProduct.FirstOrDefault().Warehouse_LotItem.Folio;
            if (pc.PlanningHead.PlanningFinishedProduct.FirstOrDefault().Warehouse_LotItem.Warehouse_LotItem_Children.Any())
            {
                this.NewLot = pc.PlanningHead.PlanningFinishedProduct.FirstOrDefault().Warehouse_LotItem.Warehouse_LotItem_Children.FirstOrDefault().Warehouse_Lot.Lot;
                this.NewID = Helpers.Utilities.GetFolioParent(pc.PlanningHead.PlanningFinishedProduct.FirstOrDefault().Warehouse_LotItem);//pc.PlanningHead.PlanningFinishedProduct.FirstOrDefault().Warehouse_LotItem.Warehouse_LotItem_Children.FirstOrDefault().Folio;
            }
            this.UnitCost = pc.UnitCost;
            this.MaterialCost = pc.TotalMaterial;
            this.UnitCostMaterial = pc.TotalMaterial / this.Produced;
            this.ManCost = pc.TotalMan;
            this.UnitCostMan = pc.TotalMan / this.Produced;
            this.MachineCost = pc.TotalMachine;
            this.UnitCostMachine = pc.TotalMachine / this.Produced;
            this.Total = pc.Total;

            if (pc.RealUnitCost != null)
            {
                this.RealUnitCost = pc.RealUnitCost;
                this.RealUnitCostMaterial = pc.RealTotalMaterial / pc.Quantity;
                this.RealUnitCostMan = pc.RealTotalMan / pc.Quantity;
                this.RealUnitCostMachine = pc.RealTotalMachine / pc.Quantity;
                this.RealTotal = pc.RealTotal;
            }

            //TimeSpan Efficiency = this.RequiredDate - this.Date;
            TimeSpan Efficiency = new DateTime(this.RequiredDate.Year, this.RequiredDate.Month, this.RequiredDate.Day)
                - new DateTime(this.Date.Year, this.Date.Month, this.Date.Day);
            this.Days = Efficiency.TotalDays;
        }


        public ClosedVM(PlanningClose pc, bool Detail)
        {
            this.Sale = string.Format("{0}{1}-{2}"
                , pc.PlanningHead.SaleItem.Sale.Company.CompanyStartFolio.PrefixSale
                , pc.PlanningHead.SaleItem.Sale.Folio
                , pc.PlanningHead.SaleItem.Index
                );
            this.DateSale = pc.PlanningHead.SaleItem.Sale.Created_Date;
            this.Customer = string.Format("{0} | {1}"
                , pc.PlanningHead.SaleItem.Sale.Customer.Code
                , pc.PlanningHead.SaleItem.Sale.Customer.Name
                );
            this.PlanningHeadId = pc.Pln_PlanningHeadId_FK;
            this.Planning = string.Format("{0}{1}"
                , pc.PlanningHead.Company.CompanyStartFolio.PrefixPlanning
                , pc.PlanningHead.Folio
                );
            this.Date = pc.Created_Date;
            this.RequiredDate = pc.PlanningHead.SaleItem.RequiredDate;
            this.Article = string.Format("{0} | {1}"
                , pc.PlanningHead.SaleItem.Article.Code
                , pc.PlanningHead.SaleItem.Article.Name
                );
            this.Quantity = pc.PlanningHead.PlanningMachine.FirstOrDefault().QtyPize;
            this.Produced = pc.Quantity;
            this.OriginalLot = pc.PlanningHead.PlanningFinishedProduct.FirstOrDefault().Warehouse_LotItem.Warehouse_Lot.Lot;
            this.OriginalID = pc.PlanningHead.PlanningFinishedProduct.FirstOrDefault().Warehouse_LotItem.Folio;
            if (pc.PlanningHead.PlanningFinishedProduct.FirstOrDefault().Warehouse_LotItem.Warehouse_LotItem_Children.Any())
            {
                this.NewLot = pc.PlanningHead.PlanningFinishedProduct.FirstOrDefault().Warehouse_LotItem.Warehouse_LotItem_Children.FirstOrDefault().Warehouse_Lot.Lot;
                this.NewID = pc.PlanningHead.PlanningFinishedProduct.FirstOrDefault().Warehouse_LotItem.Warehouse_LotItem_Children.FirstOrDefault().Folio;
            }
            this.UnitCost = pc.UnitCost;
            this.MaterialCost = pc.TotalMaterial;
            this.UnitCostMaterial = pc.TotalMaterial / this.Produced;
            this.ManCost = pc.TotalMan;
            this.UnitCostMan = pc.TotalMan / this.Produced;
            this.MachineCost = pc.TotalMachine;
            this.UnitCostMachine = pc.TotalMachine / this.Produced;
            this.Total = pc.Total;

            if (pc.RealUnitCost != null)
            {
                this.RealUnitCost = pc.RealUnitCost;
                this.RealUnitCostMaterial = pc.RealTotalMaterial / pc.Quantity;
                this.RealUnitCostMan = pc.RealTotalMan / pc.Quantity;
                this.RealUnitCostMachine = pc.RealTotalMachine / pc.Quantity;
                this.RealTotal = pc.RealTotal;
            }

            //TimeSpan Efficiency = this.RequiredDate - this.Date;
            TimeSpan Efficiency = new DateTime(this.RequiredDate.Year, this.RequiredDate.Month, this.RequiredDate.Day)
                - new DateTime(this.Date.Year, this.Date.Month, this.Date.Day);
            this.Days = Efficiency.TotalDays;



            List<CloseProgrammingMaterialVM> Material = new List<CloseProgrammingMaterialVM>();
            if (pc.PlanningClose_Material.Any())
                foreach (var item in pc.PlanningClose_Material)
                    Material.Add(new CloseProgrammingMaterialVM(item));
            this.Lst_Material = Material;

            List<CloseProgrammingMachineVM> Machine = new List<CloseProgrammingMachineVM>();
            if (pc.PlanningClose_Machine.Any())
                foreach (var item in pc.PlanningClose_Machine)
                    Machine.Add(new CloseProgrammingMachineVM(item));
            this.Lst_Machine = Machine;

        }

        public ClosedVM() { }
    }
}