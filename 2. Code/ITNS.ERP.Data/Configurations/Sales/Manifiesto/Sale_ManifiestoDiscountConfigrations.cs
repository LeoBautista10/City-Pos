using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
   public class Sale_ManifiestoDiscountConfigrations : EntityTypeConfiguration<Sale_ManifiestoDiscount>
    {
        public Sale_ManifiestoDiscountConfigrations()
        {

            this.ToTable("Tb_SA_Sale_ManifiestoDiscount");
            this.HasKey(m => m.SA_SaleId_FK);

            this.Property(c => c.TotalAmountDiscount).IsOptional().HasPrecision(18, 2);
            this.Property(c => c.TotalAmountPersentage).IsOptional().HasPrecision(18, 2);

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
