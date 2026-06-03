using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
    public class LogisticAcuseConfigurations : EntityTypeConfiguration<LogisticAcuse>
    {
        public LogisticAcuseConfigurations()
        {
            this.ToTable("Tb_SA_LogisticAcuse");
            this.HasKey(m => m.Id);

            this.HasRequired(a => a.SaleItem)
                .WithMany(a => a.LogisticAcuse)
                .HasForeignKey(a => a.SA_SaleItemId_FK);


            this.HasRequired(a => a.User)
                .WithMany(a => a.LogisticAcuse)
                .HasForeignKey(a => a.Created_User);


            this.Property(c => c.DateOfReceipt).IsRequired();
            this.Property(c => c.Status).IsRequired();
            this.Property(c => c.PurcharseOrder).IsOptional().HasMaxLength(120); 
            this.Property(c => c.Box).IsOptional().HasPrecision(18, 6);
            this.Property(c => c.Kg).IsOptional().HasPrecision(18, 6);
            this.Property(c => c.UnitCost).IsOptional().HasPrecision(18, 6);
            this.Property(c => c.Cost).IsOptional().HasPrecision(18, 6);
            this.Property(c => c.Folio).IsOptional();



            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
