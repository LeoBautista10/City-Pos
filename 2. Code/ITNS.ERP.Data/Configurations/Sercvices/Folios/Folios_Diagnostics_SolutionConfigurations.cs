using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    class Folios_Diagnostics_SolutionConfigurations: EntityTypeConfiguration<Folios_Diagnostics_Solution>
    {
        public Folios_Diagnostics_SolutionConfigurations() 
        {
            this.ToTable("Tb_Sv_Folios_Diagnostics_Solution");
            this.HasKey(m => m.Id);

            this.HasRequired(a => a.Folios)
                .WithMany(a => a.Folios_Diagnostics_Solution)
                .HasForeignKey(a => a.FolioId_FK);

            this.HasRequired(a => a.User)
                .WithMany(a => a.Folios_Diagnostics_Solution)
                .HasForeignKey(a => a.UserId_Fk);

            this.Property(u => u.Date).IsRequired();
            this.Property(u => u.Diagnostic).IsOptional();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }

    }
}
