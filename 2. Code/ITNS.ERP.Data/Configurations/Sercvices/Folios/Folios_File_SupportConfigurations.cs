using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    class Folios_File_SupportConfigurations : EntityTypeConfiguration<Folios_File_Support>
    {
        public Folios_File_SupportConfigurations() 
        {

            this.ToTable("Tb_Sv_Folios_File_Support");
            this.HasKey(m => m.Id);

            this.HasRequired(a => a.Folios)
                .WithMany(a => a.Folios_File_Support)
                .HasForeignKey(a => a.FolioId_FK);

            this.Property(u => u.Name).IsRequired().HasMaxLength(300);
            this.Property(u => u.Comment).IsOptional();
            this.Property(u => u.Active).IsRequired();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }

    }
}
