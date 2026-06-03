using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
    public class IdentificacionVehicularConfigurations : EntityTypeConfiguration<IdentificacionVehicular>
    {
        public IdentificacionVehicularConfigurations()
        {
            this.ToTable("Tb_Cat_IdentificacionVehicular");
            this.HasKey(m => m.Id);
            this.HasIndex(a => a.Placa).IsUnique();

            this.HasRequired(a => a.Company)
                .WithMany(a => a.IdentificacionVehicular)
                .HasForeignKey(a => a.Cat_CompanyId_FK);

            this.HasRequired(a => a.SAT_CPorte_ConfiguracionVehicular)
                .WithMany(a => a.IdentificacionVehicular)
                .HasForeignKey(a => a.Sys_ConfiguracionVehicularId_FK);


            this.HasRequired(a => a.Seguros)
                .WithMany(a => a.IdentificacionVehicular)
                .HasForeignKey(a => a.Cat_SegurosId_FK);


            this.HasOptional(a => a.Region)
                .WithMany(a => a.IdentificacionVehicular)
                .HasForeignKey(a => a.Cat_RegionId_FK);

            this.HasOptional(a => a.TiposFigura)
                .WithMany(a => a.IdentificacionVehicular)
                .HasForeignKey(a => a.TiposFiguraId_FK);

            this.Property(c => c.Placa).IsRequired().HasMaxLength(10);
            this.Property(c => c.AnioModelo).IsRequired().HasMaxLength(120);

            this.Property(u => u.Code).IsOptional().HasMaxLength(50);
            this.Property(u => u.Name).IsOptional().HasMaxLength(300);

            this.Property(u => u.Description).IsOptional().HasMaxLength(300);
            this.Property(c => c.Active).IsRequired();
            this.Property(c => c.Max_Load).IsOptional().HasPrecision(18, 6);

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }

    }
}
