using ITNS.ERP.Model.Credit;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations.Credit
{
    class Cre_InversionistaEnConvenioConfiguration : EntityTypeConfiguration<CreInversionistaEnConvenio>
    {
        public Cre_InversionistaEnConvenioConfiguration()
        {
            this.ToTable("Tb_Cre_InversionistaEnConvenio");

            this.HasKey(m => m.Id);

            this.HasRequired(x => x.Cre_Convenio)
            .WithMany(x => x.Cre_InversionistaEnConvenio)
            .HasForeignKey(x => x.Cre_ConvenioId_FK);

            this.HasRequired(x => x.Cre_Inversionista)
            .WithMany(x => x.Cre_InversionistaEnConvenio)
            .HasForeignKey(x => x.Cre_InversionistaId_FK);

            this.Property(c => c.CapitalInversionista).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.PorcentajeParticipacion).IsRequired().HasPrecision(18, 6);

            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }
    }
}
