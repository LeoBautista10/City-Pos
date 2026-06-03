using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
    public class SA_POSHitBalanceItemsConfigurations : EntityTypeConfiguration<SA_POSHitBalanceItems>
    {
        public SA_POSHitBalanceItemsConfigurations()
        {
            this.ToTable("Tb_SA_POSHitBalanceItems");
            this.HasKey(m => m.Id);

            this.HasIndex(a => new { a.Code, a.Folio_Authorization });


            this.HasRequired(a => a.SA_POSHitBalance)
                    .WithMany(a => a.SA_POSHitBalanceItems)
                    .HasForeignKey(a => a.SA_POSHitBalanceId_FK);

            this.HasOptional(a => a.SA_POS)
                .WithMany(a => a.SA_POSHitBalanceItems)
                .HasForeignKey(a => a.SA_POSId_FK);


            this.HasOptional(a => a.SA_POSItems)
                  .WithMany(a => a.SA_POSHitBalanceItems)
                  .HasForeignKey(a => a.SA_POSItemId_FK);


            this.Property(c => c.TransactionTime).IsRequired();
            this.Property(c => c.Code).HasMaxLength(150).IsRequired();
            this.Property(c => c.Folio_Authorization).HasMaxLength(150).IsRequired();
            this.Property(c => c.Amount).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.Sku).IsRequired();
            this.Property(c => c.Status).IsRequired();


            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();

        }
    }
}
