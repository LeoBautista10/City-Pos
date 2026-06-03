using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
    public   class LogSyncSellerCenterConfigurations: EntityTypeConfiguration<LogSyncSellerCenter>
    {
        public LogSyncSellerCenterConfigurations()
        {
            this.ToTable("Tb_Log_SyncSellerCenter");
            this.HasKey(m => m.Id);


            this.HasRequired(a => a.Company)
                .WithMany(a => a.LogSyncSellerCenter)
                .HasForeignKey(a => a.Cat_CompanyId_FK);

            this.HasRequired(a => a.ExternalConnection)
                .WithMany(a => a.LogSyncSellerCenter)
                .HasForeignKey(a => a.Cat_SellerCenterId_FK);

            this.Property(a => a.OrderFolio).HasMaxLength(125);
            this.Property(a => a.AddModify).IsRequired();
            this.Property(a => a.OperationSuccessful).IsRequired();
            this.Property(a => a.Comments).HasMaxLength(300);


            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
