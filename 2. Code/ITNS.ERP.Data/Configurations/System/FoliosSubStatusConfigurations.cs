using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class FoliosSubStatusConfigurations : EntityTypeConfiguration<FoliosSubStatus>
    {
        public FoliosSubStatusConfigurations()
        {
            this.ToTable("Tb_Sys_FoliosSubStatus");
            this.HasKey(m => m.Id);
            this.HasRequired(a => a.FoliosEstatus)
                .WithMany(a => a.Folios_SubEstatus)
                .HasForeignKey(a => a.FoliosEstatusId_FK);

            this.Property(u => u.Name).IsRequired().HasMaxLength(120);
            this.Property(u => u.TypeChange).IsOptional().HasMaxLength(120);

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}