using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
    class LogisticAcuseFilesConfigurations : EntityTypeConfiguration<LogisticAcuseFiles>
    {
        public LogisticAcuseFilesConfigurations()
        {
            this.ToTable("Tb_SA_LogisticAcuseFiles");
            this.HasKey(a => a.Id);


            this.HasRequired(a => a.SaleItem)
                .WithMany(a => a.LogisticAcuseFiles)
                .HasForeignKey(a => a.SA_SaleItemId_FK);


            this.HasRequired(a => a.User)
                .WithMany(a => a.LogisticAcuseFiles)
                .HasForeignKey(a => a.Created_User);




            this.Property(m => m.FileName).IsRequired().HasMaxLength(250);
            this.Property(m => m.Comments).IsOptional().HasMaxLength(250);

            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }
    }
}
