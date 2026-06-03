using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class Appoiment_FoliosConfigurations : EntityTypeConfiguration<Appoiment_Folios>
    {
        public Appoiment_FoliosConfigurations()
        {
            this.ToTable("Tb_Sv_Appoiment_Folios");
            this.HasKey(m => m.Id);


            this.HasRequired(a => a.Appoiment)
               .WithMany(a => a.Appoiment_Folios)
               .HasForeignKey(a => a.AppoimentId_Fk);

            this.HasRequired(a => a.Folios)
              .WithMany(a => a.Appoiment_Folios)
              .HasForeignKey(a => a.FoliosId_Fk);

            this.Property(u => u.Ubication).IsRequired();


            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();

        }
    }
}

