using ITNS.ERP.Model.Credit;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations.Credit
{
    class Cre_DinamicoConfiguration : EntityTypeConfiguration<Cre_Dinamico>
    {
        public Cre_DinamicoConfiguration()
        {

            this.ToTable("Tb_Cre_Dinamico");

            this.HasKey(m => m.Id);

            this.HasRequired(x => x.Cre_Convenio)
            .WithMany(x => x.CreDinamico)
            .HasForeignKey(x => x.Cre_ConvenioId_FK);


            this.HasRequired(x => x.Cre_Socio)
            .WithMany(x => x.CreDinamico)
            .HasForeignKey(x => x.Cre_SocioId_FK);

            this.Property(c => c.PonderacionCliente).IsRequired().HasPrecision(18, 2);
            this.Property(c => c.PonderacionCredito).IsRequired().HasPrecision(18, 2);
            this.Property(c => c.PonderacionRenovacion).IsRequired().HasPrecision(18, 2);
            this.Property(c => c.DiasRestraso).IsRequired();

            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }

    }
}
