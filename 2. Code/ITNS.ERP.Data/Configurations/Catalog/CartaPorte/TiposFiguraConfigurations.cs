using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
   public class TiposFiguraConfigurations : EntityTypeConfiguration<TiposFigura>
    {
        public TiposFiguraConfigurations()
        {
            this.ToTable("Tb_Cat_TiposFigura");
            this.HasKey(m => m.Id);
           

            this.HasRequired(a => a.Company)
                .WithMany(a => a.TiposFigura)
                .HasForeignKey(a => a.Cat_CompanyId_FK);

            this.HasRequired(a => a.SAT_CPorte_TiposFigura)
                .WithMany(a => a.TiposFigura)
                .HasForeignKey(a => a.Sys_TipoFiguraId_FK);

            this.HasRequired(a => a.City)
                .WithMany(a => a.TiposFigura)
                .HasForeignKey(a => a.Cat_CityId_FK);

            this.Property(c => c.RFCFigura).IsRequired().HasMaxLength(15);
            this.Property(u => u.NombreFigura).IsRequired().HasMaxLength(60);
            this.Property(u => u.NumeroLiciencia).IsRequired().HasMaxLength(30);
            this.Property(u => u.Street).IsRequired().HasMaxLength(250);
            this.Property(u => u.OutdoorNumber).IsRequired().HasMaxLength(6);
            this.Property(u => u.InteriorNumber).IsOptional().HasMaxLength(6);
            this.Property(u => u.ReferenceStreet).IsRequired().HasMaxLength(250);
            this.Property(u => u.Colony).IsOptional().HasMaxLength(250);
            this.Property(u => u.PostalCode).IsRequired().HasMaxLength(12);

            this.Property(c => c.Active).IsRequired();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }

    }
}