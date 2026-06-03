using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
    public class LogSyncSellerCenterItemConfigurations : EntityTypeConfiguration<LogSyncSellerCenterItem>
    {
        public LogSyncSellerCenterItemConfigurations()
        {
            this.ToTable("Tb_Log_SyncSellerCenterItem");
            this.HasKey(m => m.Id);


            this.HasRequired(a => a.LogSyncSellerCenter)
                .WithMany(a => a.LogSyncSellerCenterItem)
                .HasForeignKey(a => a.LogSellerCenterId_FK);

  

            this.Property(c => c.OrderItemId).HasMaxLength(125);
            this.Property(c => c.SKU).IsRequired().HasMaxLength(250);
            this.Property(c => c.OperationSuccessful).IsRequired();
            this.Property(u => u.Comments).IsOptional().HasMaxLength(300);

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();

        }
    }
}
