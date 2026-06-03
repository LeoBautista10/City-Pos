using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
   public class RemolquesConfigurations : EntityTypeConfiguration<Remolques>
    {
        public RemolquesConfigurations()
        {
            this.ToTable("Tb_Cat_Remolques");
            this.HasKey(m => m.Id);
            this.HasIndex(a => a.Placa).IsUnique();

            this.HasRequired(a => a.Company)
                .WithMany(a => a.Remolques)
                .HasForeignKey(a => a.Cat_CompanyId_FK);

            this.HasRequired(a => a.SAT_CPorte_SubTipoRemolque)
                .WithMany(a => a.Remolques)
                .HasForeignKey(a => a.Sys_SubTipoRemolqueId_Fk);

            this.Property(c => c.Placa).IsRequired().HasMaxLength(10);
            

            this.Property(u => u.Description).IsOptional().HasMaxLength(300);
            this.Property(c => c.Active).IsRequired();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }

    }
}
