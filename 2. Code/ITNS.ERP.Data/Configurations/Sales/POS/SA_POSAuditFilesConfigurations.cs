using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
   public class SA_POSAuditFilesConfigurations  : EntityTypeConfiguration<SA_POSAuditFiles>
    {
        public SA_POSAuditFilesConfigurations()
        {
            this.ToTable("Tb_SA_POSAuditFiles");
            this.HasKey(m => m.Id);


            this.HasRequired(a => a.SA_POS)
                .WithMany(a => a.SA_POSAuditFiles)
                .HasForeignKey(a => a.SA_POSId_FK);

            this.HasRequired(a => a.RetailTypeFiles)
                .WithMany(a => a.SA_POSAuditFiles)
                .HasForeignKey(a => a.Cat_RetailTypeFileId_FK);

            this.Property(u => u.FileName).IsRequired().HasMaxLength(120);
            
           



            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
