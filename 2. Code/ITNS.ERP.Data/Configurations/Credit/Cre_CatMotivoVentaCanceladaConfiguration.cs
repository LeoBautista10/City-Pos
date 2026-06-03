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
     class Cre_CatMotivoVentaCanceladaConfiguration : EntityTypeConfiguration<CreCatMotivoVentaCancelada>
    {
        public Cre_CatMotivoVentaCanceladaConfiguration()
        {

            this.ToTable("Tb_Cre_CatMotivoVentaCancelada");

            this.HasKey(m => m.Id);

            this.Property(c => c.Code).IsRequired().HasMaxLength(3);
            this.Property(c => c.CausaCancelacion).IsRequired().HasMaxLength(500);

            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }

    }
}
