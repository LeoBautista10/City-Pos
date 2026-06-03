using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class Cre_DataCultrTabletTransaccionesConfiguration : EntityTypeConfiguration<Cre_DataCultrTabletTransacciones>
    {
        public Cre_DataCultrTabletTransaccionesConfiguration()
        {
            this.ToTable("Tb_Cre_DataCultrTabletTransacciones");

            this.HasKey(m => m.Id);


            this.Property(c => c.Tipo).IsRequired();
            this.Property(c => c.Fecha).IsRequired();
            this.Property(c => c.Referencia1).IsOptional().HasMaxLength(100);
            this.Property(c => c.Referencia2).IsOptional().HasMaxLength(100);
            this.Property(c => c.Referencia3).IsOptional().HasMaxLength(100);
            this.Property(c => c.Referencia4).IsOptional().HasMaxLength(100);


            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }
    }
}
