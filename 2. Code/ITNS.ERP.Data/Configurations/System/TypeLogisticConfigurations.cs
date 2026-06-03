using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
    class TypeLogisticConfigurations : EntityTypeConfiguration<TypeLogistic>
    {
        public TypeLogisticConfigurations()
        {
            this.ToTable("Tb_Sys_ TypeLogistic");
            this.HasKey(m => m.Id); 

            this.Property(c => c.Code).IsRequired().HasMaxLength(10);
            this.Property(c => c.Name).IsRequired().HasMaxLength(120);
            this.Property(u => u.Description).IsOptional().HasMaxLength(300);
            this.Property(c => c.Active).IsRequired();
            this.Property(c => c.Day).IsRequired();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }

    }
}
