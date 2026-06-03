using ITNS.ERP.Model;

namespace ITNS.ERP.Web.ViewModels.Catalog
{
    public class CompanyAuthorizationRangeVM
    {
        public decimal? Start1 { get; set; }
        public decimal? End1 { get; set; }
        public int? UserId1 { get; set; }

        public decimal? Start2 { get; set; }
        public decimal? End2 { get; set; }
        public int? UserId2 { get; set; }

        public decimal? Start3 { get; set; }
        public decimal? End3 { get; set; }
        public int? UserId3 { get; set; }


        public CompanyAuthorizationRangeVM(CompanyAuthorizationRange car)
        {
            this.Start1 = car.Start1;
            this.End1 = car.End1;
            this.UserId1 = car.Admin_UserId1_FK;

            this.Start2 = car.Start2;
            this.End2 = car.End2;
            this.UserId2 = car.Admin_UserId2_FK;

            this.Start3 = car.Start3;
            this.End3 = car.End3;
            this.UserId3 = car.Admin_UserId3_FK;
        }

        public CompanyAuthorizationRangeVM()
        {
            this.Start1 = 0;
        }

    }
}