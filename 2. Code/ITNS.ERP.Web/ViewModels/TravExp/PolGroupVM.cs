using ITNS.ERP.Model;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM.TravExp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;


namespace ITNS.ERP.Web.ViewModels.TravExp
{
    public class PolGroupVM
    {
        public PolGroupVM() { }
        public int Id { get; set; }
        public string NoAccount { get; set; }
        public string Name { get; set; }
        public string Month { get; set; }
        public string Year { get; set; }
        public int countM { get; set; }
        public decimal Amount { get; set; }
        public DateTime DatePolicy { get; set; }

        public string PolFolio { get; set; }
        public int PolId { get; set; }

        public PolGroupVM(Trav_PolGroup pg, List<SyncPOL> polist)
        {
            this.Id = pg.Id;
            this.NoAccount = pg.Trav_Card.NoAccount;
            this.Name = pg.Trav_Card.Name;
            this.Month = ConstName.GetMount(pg.DatePolicy.Month);
            this.Year = pg.DatePolicy.Year+"";
            this.countM = pg.Trav_PolItem.Count();
            this.Amount = pg.Trav_PolItem.Sum(s => s.Trav_Item.Total);
            this.DatePolicy = pg.DatePolicy;

            var pol = polist.Where(s => s.ReferenceId == pg.Id  ).FirstOrDefault();
            if (pol !=null)
            {
                this.PolFolio = pol.Folio+"";
                this.PolId = pol.Id;
            }
        }
    }
}