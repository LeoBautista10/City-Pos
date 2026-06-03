using ITNS.ERP.Model.Credit;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations.Credit
{
    class CreConvenioComisionConfigConfiguration : EntityTypeConfiguration<CreConvenioComisionConfig>
    {
        public CreConvenioComisionConfigConfiguration()
        {

            this.ToTable("Tb_Cre_ConvenioComisionConfig");

            this.HasKey(m => m.Id);

            this.HasRequired(x => x.Cre_Convenio)
            .WithMany(x => x.CreConvenioComisionConfig)
            .HasForeignKey(x => x.Cre_ConvenioId_FK);


            this.HasOptional(x => x.Cre_Socio)
            .WithMany(x => x.CreConvenioComisionConfig)
            .HasForeignKey(x => x.Cre_SocioId_FK);

            this.Property(c => c.TipoOperacion).IsRequired();
            this.Property(c => c.TipoEvento).IsRequired();
            this.Property(c => c.Descripcion).IsRequired().HasMaxLength(100);
            this.Property(c => c.TipoMonto).IsRequired();
            this.Property(c => c.Monto).IsRequired().HasPrecision(18,6);
            this.Property(c => c.Activo).IsRequired();

            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }
    }
}
