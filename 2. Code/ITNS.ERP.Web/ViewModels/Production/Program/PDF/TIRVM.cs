using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Production.Program.PDF
{
    public class TIRVM
    {
        public string Order { get; set; }
        public string Custumer { get; set; }
        public string Article { get; set; }
        public DateTime DateRequired { get; set; }
        public decimal Quantity { get; set; }
        public string Planning { get; set; }
        public string DocumentWarehouse { get; set; }
        public int Year { get; set; }
        public int Week { get; set; }
        public int StandarPack { get; set; }
        public List<MachineVM> Lst_Machine { get; set; }
        public List<MaterialVM> Lst_Material { get; set; }

        public TIRVM(PlanningHead ph)
        {
            this.Order = string.Format("{0}{1}-{2}"
                ,ph.SaleItem.Sale.Company.CompanyStartFolio.PrefixSale
                ,ph.SaleItem.Sale.Folio
                ,ph.SaleItem.Index
                );
            this.Custumer = string.Format("{0} | {1}"
                ,ph.SaleItem.Sale.Customer.Code
                ,ph.SaleItem.Sale.Customer.Name
                );
            this.Article = string.Format("{0} | {1}"
                ,ph.SaleItem.Article.Code
                ,ph.SaleItem.Article.Name
                );
            this.DateRequired = ph.SaleItem.RequiredDate;
            this.Quantity = ph.PlanningMachine.FirstOrDefault().QtyPize;
            this.Planning = string.Format("{0}{1}"
                ,ph.Company.CompanyStartFolio.PrefixPlanning
                ,ph.Folio
                );
            this.Year = ph.PlanningMachine.FirstOrDefault().PlanningWeek.Year;
            this.Week = ph.PlanningMachine.FirstOrDefault().PlanningWeek.Week;
            this.StandarPack = 1000;

            if (ph.DocumentWarehouse != null)
                foreach (var item in ph.DocumentWarehouse)
                    this.DocumentWarehouse += string.Format("{0}{1}, "
                        ,item.Company.CompanyStartFolio.PrefixDocumentWarehouse
                        ,item.Folio
                    );

            List<MachineVM> Lst_Machine = new List<MachineVM>();
            if (ph.PlanningMachine != null)
                foreach (var item in ph.PlanningMachine)
                    Lst_Machine.Add(new MachineVM(item));
            this.Lst_Machine = Lst_Machine;

            List<MaterialVM> Lst_Material = new List<MaterialVM>();
            if (ph.PlanningMaterial != null)
                foreach (var item in ph.PlanningMaterial)
                    Lst_Material.Add(new MaterialVM(item));
            this.Lst_Material = Lst_Material;
        }

        public TIRVM() { }
    }
}