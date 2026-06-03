using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class TechnicalConfigurations : EntityTypeConfiguration<Technical>
    {
        public TechnicalConfigurations()
        {
            this.ToTable("Tb_Sv_Technical");
            this.HasKey(m => m.Id);

            this.HasRequired(a => a.Company)
                .WithMany(a => a.Technical)
                .HasForeignKey(a => a.CompanyId_FK);

            this.HasRequired(a => a.User)
                .WithMany(a => a.Technical)
                .HasForeignKey(a => a.UserId_Fk);

            this.HasRequired(a => a.ServiceOffice)
                .WithMany(a => a.Technical)
                .HasForeignKey(a => a.ServieOfficeId_FK);

        }
    }
}
