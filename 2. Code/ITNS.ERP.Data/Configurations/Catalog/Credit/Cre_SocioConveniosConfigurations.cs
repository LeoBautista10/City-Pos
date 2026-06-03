using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{ 
    public class Cre_SocioConveniosConfigurations: EntityTypeConfiguration<Cre_SocioConvenios>
    {
        public Cre_SocioConveniosConfigurations()
        {
            this.ToTable("Tb_Cre_SocioConvenios");
            this.HasKey(m => m.Id);
            this.HasIndex(m => new { m.Cat_Cre_SocioId_FK, m.Cat_Cre_ConvenioId_FK }).IsUnique();



            this.HasRequired(a => a.Cre_Socio)
                .WithMany(a => a.Cre_SocioConvenios)
                .HasForeignKey(a => a.Cat_Cre_SocioId_FK);

            this.HasRequired(a => a.Cre_Convenio)
                .WithMany(a => a.Cre_SocioConvenios)
                .HasForeignKey(a => a.Cat_Cre_ConvenioId_FK);

          

        }
    }
}
