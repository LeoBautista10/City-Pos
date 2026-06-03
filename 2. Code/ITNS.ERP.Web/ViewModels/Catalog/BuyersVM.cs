using ITNS.ERP.Model; 

namespace ITNS.ERP.Web.ViewModels.Catalog
{
    public class BuyersVM
    {
        public BuyersVM() { }
        public int? Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool Active { get; set; }
        public bool Foreign { get; set; }

        public BuyersVM(Buyers b)
        {
            this.Id = b.Id;
            this.Code = b.Code;
            this.Name = b.Name;
            this.Description = b.Description;
            this.Active = b.Active;
            this.Foreign = b.Foreign; 
        }
    }
}