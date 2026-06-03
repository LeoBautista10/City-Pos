using ITNS.ERP.Model;
using System;
using System.Linq;

namespace ITNS.ERP.Web.ViewModels.Production.OfSaleProject
{
    public class SaleProjectVM
    {
        public int Id { get; set; }
        public string Sale { get; set; }
        public bool? Status { get; set; }
        public string Currency { get; set; }
        public DateTime Date { get; set; }
        public DateTime RequiredDate { get; set; }
        public string PurchaseOrder { get; set; }
        public string RequestOffer { get; set; }
        public string ProjectName { get; set; }
        public string Customer { get; set; }
        public string Planning { get; set; }
        public int PlanningId { get; set; }
        public string DocumentWarehouses { get; set; }
        public string Estimates { get; set; }


        public SaleProjectVM(Model.Sale s)
        {
            this.Id = s.Id;
            this.Sale = string.Format("{0}{1}", s.Company.CompanyStartFolio.PrefixSale
                ,s.Folio
                );
            this.Currency = string.Format("{0} | {1}", s.Currency.Code
                , s.Currency.Name
                );
            this.Date = s.Created_Date;
            this.RequiredDate = s.CommitmentDate;
            this.PurchaseOrder = s.PurchaseOrder;
            this.RequestOffer = s.Observations;
            this.ProjectName = s.ObservationsForCustomer;
            this.Customer = string.Format("{0} | {1}",s.Customer.Code
                ,s.Customer.Name
                );
            var _Status = s.SaleItem.Any(a => a.PlanningHead.Any());

            if (!s.SaleItem.Any(a => a.PlanningHead.Any()))
                this.Status = null;
            else
            {
                if (s.Close == true)
                    this.Status = true;
                else
                    this.Status = false;

                foreach (var item in s.PickingList.Where(a => a.SA_StatusId_FK == 110 && a.Invoiced == true))
                    this.Estimates += string.Format("{0}{1}, ", item.Sale.Company.CompanyStartFolio.PrefixPickingList, item.Folio);

                foreach (var SaleItem in s.SaleItem)
                {
                    foreach (var PH in SaleItem.PlanningHead)
                    {
                        this.Planning += string.Format("{0}{1}, "
                            ,PH.Company.CompanyStartFolio.PrefixPlanning
                            ,PH.Folio
                        );
                        this.PlanningId = PH.Id;

                        foreach (var dw in PH.DocumentWarehouse)
                            this.DocumentWarehouses += string.Format("{0}{1}, ", dw.Company.CompanyStartFolio.PrefixDocumentWarehouse, dw.Folio);
                    }
                }
            }
        }
    }
}