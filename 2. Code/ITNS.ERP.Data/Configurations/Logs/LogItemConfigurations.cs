using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
    public class LogItemConfigurations : EntityTypeConfiguration<LogItem>
    {
        public LogItemConfigurations()
        {
            this.ToTable("Tb_LogItem");
            this.HasKey(m => m.Id);

            this.HasRequired(a => a.Log)
               .WithMany(a => a.LogItem)
               .HasForeignKey(a => a.LogId_FK);


            this.Property(c => c.ItemId).HasMaxLength(125);
            this.Property(c => c.SKU).IsOptional().HasMaxLength(250);
            this.Property(c => c.Serie).IsOptional().HasMaxLength(250);
            this.Property(c => c.Extra1).IsOptional().HasMaxLength(250);
            this.Property(c => c.Extra2).IsOptional().HasMaxLength(250);
            this.Property(c => c.OperationSuccessful).IsRequired();
            this.Property(u => u.Comments).IsOptional().HasMaxLength(300);

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
