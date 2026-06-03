using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
   public class SegurosConfigurations : EntityTypeConfiguration<Seguros>
    {
        public SegurosConfigurations()
        {
            this.ToTable("Tb_Cat_Seguros");
            this.HasKey(m => m.Id);
            

            this.HasRequired(a => a.Company)
                .WithMany(a => a.Seguros)
                .HasForeignKey(a => a.Cat_CompanyId_FK);

     

            this.Property(c => c.AseguraCarga).IsOptional().HasMaxLength(250);
            this.Property(c => c.PolizaCarga).IsOptional().HasMaxLength(120);
            this.Property(c => c.AseguraRespCivil).IsOptional().HasMaxLength(250);
            this.Property(c => c.PolizaRespCivil).IsOptional().HasMaxLength(120);
            this.Property(c => c.AseguraMedAmbiente).IsOptional().HasMaxLength(250);
            this.Property(c => c.PolizaMedAmbiente).IsOptional().HasMaxLength(120);
            this.Property(c => c.PrimaSeguro).IsOptional();

            this.Property(c => c.Active).IsRequired();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }

    }
}
