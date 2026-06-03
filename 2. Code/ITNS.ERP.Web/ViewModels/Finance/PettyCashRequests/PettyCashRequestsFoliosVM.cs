using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Finance
{
    public class PettyCashRequestsFoliosVM
    {
        public int Id { get; set; }
        public int FolioId { get; set; }
        public string Folio { get; set; }
        public string Description { get; set; }
        public string CustomerCity { get; set; }



        public PettyCashRequestsFoliosVM(Model.PettyCashRequestsFolios Folio) {
            this.Id = Folio.Id;

            this.FolioId = Folio.SVC_FolioId_FK;
            this.Folio = string.Format("{0}{1}", Folio.PettyCashRequests.Company.CompanyStartFolio.PrefixHelpDesk, Folio.Folios.Folio);
            this.Description = Folio.Folios.TypeService.Name;
            var City = Folio?.Folios?.Contract_Series?.Warehouse_LotItem?.Warehouse_Lot?.WarehouseItem?.Warehouse?.City;
            this.CustomerCity = City == null ? "" : string.Format("{0} {1}. {2}.", City.Name, City.State.Abbreviated, City.State.Country.Code);
        }

        public PettyCashRequestsFoliosVM() { }
    }
}