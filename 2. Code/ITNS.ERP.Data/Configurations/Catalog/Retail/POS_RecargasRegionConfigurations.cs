using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
    public class POS_RecargasRegionConfigurations : EntityTypeConfiguration<POS_RecargasRegion>
    {
        public POS_RecargasRegionConfigurations()
        {
            this.ToTable("Tb_Sys_POS_RecargasRegion");
            this.HasKey(m => m.Id);
            this.HasIndex(m => new
            {
                m.Code
                ,
                m.Value
            }).IsUnique();
            this.Property(c => c.Code).IsRequired().HasMaxLength(20);
            this.Property(c => c.Value).IsRequired().HasMaxLength(100);
            this.Property(c => c.Active).IsRequired();

            this.HasRequired(m => m.User)
               .WithMany(m => m.POS_RecargasRegion)
               .HasForeignKey(m => m.Created_User);

            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();

        }

    }
}
