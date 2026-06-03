using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
   public class DataToSyncLogConfigurations: EntityTypeConfiguration<Model.DataToSyncLog>
    {
        public DataToSyncLogConfigurations()
        {
            this.ToTable("Tb_Data_to_Sync_Log");
            this.HasKey(m => m.Id);

            this.HasRequired(m => m.Company)
                .WithMany(m => m.DataToSyncLog)
                .HasForeignKey(m => m.Cat_CompanyId_FK);

            this.Property(u => u.ModelToSync).IsRequired();
            this.Property(u => u.OperatioId).IsRequired();
            this.Property(u => u.Success).IsRequired();
            this.Property(u => u.Comments).IsOptional();
            this.Property(u => u.Folio).IsOptional();
            this.Property(a => a.Reprocessed).IsRequired();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
