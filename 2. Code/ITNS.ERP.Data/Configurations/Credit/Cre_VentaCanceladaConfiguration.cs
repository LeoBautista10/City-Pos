using ITNS.ERP.Model;
using ITNS.ERP.Model.Credit;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations.Credit
{
     class Cre_VentaCanceladaConfiguration : EntityTypeConfiguration<Cre_VentaCancelada>
    {
        public Cre_VentaCanceladaConfiguration()
        {

            this.ToTable("Tb_Cre_VentaCancelada");

            this.HasKey(m => m.Id);

            this.HasRequired(s => s.Credito)
              .WithMany(c => c.CreVentaCancelada)
              .HasForeignKey(s => s.CreditoId_FK);


            this.HasRequired(s => s.Warehouse)
              .WithMany(c => c.CreVentaCancelada)
              .HasForeignKey(s => s.WarehouseId_FK);

            this.HasRequired(s => s.Vendedor)
              .WithMany(c => c.CreVentaCancelada)
              .HasForeignKey(s => s.VendedorId_FK);

            this.HasOptional(s => s.Motivo)
              .WithMany(c => c.VentasCanceladas)
              .HasForeignKey(s => s.CreCatMotivoVentaCanceladaId_FK);

            this.Property(c => c.Marca).IsOptional().HasMaxLength(50);
            this.Property(c => c.Modelo).IsOptional().HasMaxLength(50);
            this.Property(c => c.IMEI).IsRequired().HasMaxLength(50);
            this.Property(c => c.CausaCancelacion).IsOptional().HasMaxLength(500);

            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }

    }
}
