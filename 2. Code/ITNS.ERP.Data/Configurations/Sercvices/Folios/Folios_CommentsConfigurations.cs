using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class Folios_CommentsConfigurations : EntityTypeConfiguration<Folios_Comments>
    {
        public Folios_CommentsConfigurations()
        {
            this.ToTable("Tb_Sv_Folios_Comments");
            this.HasKey(m => m.Id);

            this.HasRequired(a => a.Folios)
                .WithMany(a => a.Folio_Comments)
                .HasForeignKey(a => a.FolioId_FK);

            this.HasRequired(a => a.User)
                .WithMany(a => a.FolioComments)
                .HasForeignKey(a => a.UserId_Fk);

            this.Property(u => u.Date).IsRequired();
            this.Property(u => u.Comment).IsOptional();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
