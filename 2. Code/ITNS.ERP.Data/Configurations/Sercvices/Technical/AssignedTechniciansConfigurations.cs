using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class AssignedTechniciansConfigurations : EntityTypeConfiguration<AssignedTechnicians>
    {
        public AssignedTechniciansConfigurations() 
        {
            this.ToTable("Tb_Sv_Assigned_Technicians");
            this.HasKey(m => m.Id);


            this.HasRequired(a => a.Folios)
                .WithMany(a => a.AssignedTechnicians)
                .HasForeignKey(a => a.FolioId_Fk);

            this.HasRequired(a => a.Technical)
                .WithMany(a => a.AssignedTechnicians)
                .HasForeignKey(a => a.TechnicalId_Fk);

            this.HasRequired(a => a.TechnicalStatus)
               .WithMany(a => a.AssignedTechnicians)
               .HasForeignKey(a => a.StatusId_Fk);

            this.HasOptional(a => a.Appoiment)
            .WithMany(a => a.AssignedTechnicians)
            .HasForeignKey(a => a.AppoimentId_Fk);



            this.Property(u => u.Comment).IsOptional();

        }
    }
}
