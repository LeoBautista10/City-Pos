using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Finance.PettyCash;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Finance
{
    public class PettyCashRequest_ExpenseReportFoliosVM: PettyCashRequestsFoliosVM
    {
        public int? PettyCashResquestId { get; set; }
        public string Customer { get; set; }
        public string TypeService { get; set; }
        public int? PettyCashRequest_ExpenseReportId { get; set; }
        public decimal? AllocationPercentage { get; set; } = 0;
        public decimal? Amount { get; set; } = 0;

        public PettyCashRequest_ExpenseReportFoliosVM(PettyCashRequest_ExpenseReportFolios folio)
        {
            this.Id = folio.Id;
            this.PettyCashResquestId = folio.PettyCashRequestsFolios.Id;
            this.Customer = string.Format("{0} | {1}",folio.PettyCashRequestsFolios?.Folios?.Contract_Series?.Contract?.Customer?.Code, folio.PettyCashRequestsFolios?.Folios?.Contract_Series?.Contract?.Customer?.Name);
            this.TypeService = string.Format("{0} | {1}", folio.PettyCashRequestsFolios?.Folios?.TypeService.Code, folio.PettyCashRequestsFolios?.Folios?.TypeService.Name);
            this.Description = folio.PettyCashRequestsFolios.PettyCashRequests.RequestDescription;
            this.AllocationPercentage = folio.Percentage;
            this.Amount = folio.Amount; 
        }

        public PettyCashRequest_ExpenseReportFoliosVM(Model.PettyCashRequestsFolios Folio,decimal Percentage)
        {
            this.PettyCashResquestId = Folio.Id;

            this.FolioId = Folio.SVC_FolioId_FK;
            this.Folio = string.Format("{0}{1}", Folio.PettyCashRequests.Company.CompanyStartFolio.PrefixHelpDesk, Folio.Folios.Folio);
            this.Description = Folio.PettyCashRequests.RequestDescription;

            this.Customer = string.Format("{0}|{1}", Folio?.Folios?.Contract_Series?.Contract?.Customer?.Code, Folio?.Folios?.Contract_Series?.Contract?.Customer?.Name);
            
            var City = Folio?.Folios?.Contract_Series?.Warehouse_LotItem?.Warehouse_Lot?.WarehouseItem?.Warehouse?.City;
            this.CustomerCity = City == null ? "" : string.Format("{0} {1}. {2}.", City.Name, City.State.Abbreviated, City.State.Country.Code);
            this.TypeService = string.Format("{0} | {1}", Folio.Folios.TypeService.Code, Folio.Folios.TypeService.Name);
            this.AllocationPercentage =decimal.Round( Percentage,2);
            this.Amount=decimal.Round( ((Percentage*Folio.PettyCashRequests.AmountRequest)/100),2);
        }
       
        public PettyCashRequest_ExpenseReportFoliosVM() { }

    }
}