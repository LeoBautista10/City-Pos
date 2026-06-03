using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
    public class SA_POSHitBalanceConfigurations : EntityTypeConfiguration<SA_POSHitBalance>
    {
         public SA_POSHitBalanceConfigurations()
         {
            this.ToTable("Tb_SA_POSHitBalance");
            this.HasKey(m => m.Id);
            this.HasIndex(m => new
            {
                m.Cat_CompanyId_FK,
                m.Folio,
            }).IsUnique();


            this.HasRequired(a => a.Company)
                .WithMany(a => a.SA_POSHitBalance)
                .HasForeignKey(a => a.Cat_CompanyId_FK);

            this.Property(c => c.Folio).IsRequired();
            this.Property(c => c.TrasanccionDate).IsRequired();
            this.Property(c => c.Status).IsRequired();
            this.Property(c => c.PurchaseAmount).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.QuantityItems).IsRequired();


            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
