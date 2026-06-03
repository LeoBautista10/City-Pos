using ITNS.ERP.Model.Credit.apis.OXXOPay;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations.Credit.apis.OXXOPay
{
    public class Cre_OXXOPayTransaccionesConfiguration : EntityTypeConfiguration<Cre_OXXOPayTransacciones>
    {
        public Cre_OXXOPayTransaccionesConfiguration() 
        {

            this.ToTable("Tb_Cre_OXXOPayTransacciones");

            this.HasKey(m => m.Id);

            this.Property(c => c.Tipo).IsRequired();

            this.HasOptional(s => s.Credito)
             .WithMany(c => c.CreOXXOPayTransacciones)
             .HasForeignKey(s => s.CreditoId_FK);

            this.Property(c => c.Referencia1).IsOptional().HasMaxLength(100);
            this.Property(c => c.Referencia2).IsOptional().HasMaxLength(100);
            this.Property(c => c.Referencia3).IsOptional().HasMaxLength(100);
            this.Property(c => c.Referencia4).IsOptional().HasMaxLength(100);
            this.Property(c => c.Monto).IsOptional().HasPrecision(18,6);

            this.Property(c => c.Estatus).IsRequired();
            this.Property(c => c.Activo).IsRequired();


            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }
    }
}
