using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Production.Planning
{
    public class PlanningHeadVM
    {
        public string SaleFolio { get; set; }
        public string Observations { get; set; }
        public int Id { get; set; }
        public int Folio { get; set; }
        public string Article { get; set; } 
        public string DateOrder { get; set; }
        public string Custumer { get; set; }
        public string PartCustomer { get; set; }
        public string Contact { get; set; }
        public string Seller { get; set; }
        public decimal Qty { get; set; }
        public decimal QtyRQ { get; set; }
        public decimal QtyPendiente { get; set; }
        public decimal QtySurtido { get; set; }
        public decimal QtyToPlaning { get; set; }
        public string DateAutorice { get; set; }
        public string DateFinishString { get; set; }
        public int ProductionDataId { get; set; }
        public DateTime DateFinish { get; set; }
        public DateTime DateStar { get; set; }
        public DateTime DateOfDelivery { get; set; }

        public int WeekSelection { get; set; }

        public List<PlanningMachineVM> PlanningMachineList { get; set; }
        public List<PlanningMaterialVM> PlanningMaterialList { get; set; }

        public PlanningHeadVM()
        { }
         
        public PlanningHeadVM(SaleItem Si, string PrefixSale)
        {
            this.SaleFolio = string.Format("{0}{1}-{2}", PrefixSale, Si.Sale.Folio, Si.Index);
            this.Observations = string.Format("{0}: {1} \n {2}: {3}", Resource.General, Si.Sale.Observations, Resource.Article, Si.Comments);
            this.Id = Si.Id;
            this.Folio = 0;
            this.Article = string.Format("{0}|{1}", Si.Article.Code,Si.Article.Name); 
            this.DateOrder = Si.Created_Date.ToString();
            this.Custumer = Si.Sale.Customer.Name; 
            this.Seller = Si.Sale.User_Created_User.FullName;
            this.Qty = Si.Quantity;
            this.QtyRQ = Si.Article.ProductionData.FirstOrDefault().MonthlyAmount;
            if (Si.PlanningHead.Count > 0)
                QtySurtido = Si.PlanningHead.Sum(s => s.QtyPize);
            this.QtyPendiente = Qty - QtySurtido;
            this.DateAutorice = Si.Sale.Authorized_Date.Value.ToLongDateString();
            this.DateFinish = Si.RequiredDate;
            this.DateOfDelivery = Si.RequiredDate;
            this.ProductionDataId = Si.Article.ProductionData.FirstOrDefault().Id;

            PlanningMachineList = new List<PlanningMachineVM>();
            PlanningMaterialList = new List<PlanningMaterialVM>();

            foreach (var pr in Si.Article.ProductionData.OrderByDescending(o=> o.Created_Date).FirstOrDefault().ProductionDataMachine)
                PlanningMachineList.Add(new PlanningMachineVM(pr));


            foreach (var pr in Si.Article.ProductionData.OrderByDescending(o => o.Created_Date).FirstOrDefault().ProductionDataArticle)
                PlanningMaterialList.Add(new PlanningMaterialVM(pr));
        }
         
    }
}