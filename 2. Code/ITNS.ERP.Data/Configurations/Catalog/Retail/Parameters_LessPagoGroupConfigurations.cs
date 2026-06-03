using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
    public class Parameters_LessPagoGroupConfigurations : EntityTypeConfiguration<Parameters_LessPagoGroup>
    {
        public Parameters_LessPagoGroupConfigurations()
        {
            this.ToTable("Tb_Cat_Parameters_LessPagoGroup");
            this.HasKey(m => m.Id);
            this.HasIndex(m => new
            {
                m.Parameters_LessPagoId_Fk,
                m.Cat_BrandId_Fk
            }).IsUnique();

            this.HasRequired(a => a.Parameters_LessPago)
                .WithMany(a => a.Parameters_LessPagoGroup)
                .HasForeignKey(a => a.Parameters_LessPagoId_Fk);

          
            this.HasOptional(a => a.Brand)
                .WithMany(a => a.Parameters_LessPagoGroup)
                .HasForeignKey(a => a.Cat_BrandId_Fk);


            this.Property(c => c.PadlockValue).IsRequired().HasPrecision(18, 6);
            this.Property(x => x.IsDefault).IsRequired();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
