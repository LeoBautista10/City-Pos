using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class Folios_FileConfigurations : EntityTypeConfiguration<Folios_File>
    {
        public Folios_FileConfigurations()
        {
            this.ToTable("Tb_Sv_Folios_File");
            this.HasKey(m => m.Id);

            this.HasRequired(a => a.Folios)
                .WithMany(a => a.Folio_File)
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
